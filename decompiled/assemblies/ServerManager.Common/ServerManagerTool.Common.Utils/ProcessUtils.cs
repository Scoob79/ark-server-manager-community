using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using System.Threading.Tasks;
using NLog;

namespace ServerManagerTool.Common.Utils;

public static class ProcessUtils
{
	private delegate bool ConsoleCtrlDelegate(CtrlTypes CtrlType);

	private enum CtrlTypes : uint
	{
		CTRL_C_EVENT = 0u,
		CTRL_BREAK_EVENT = 1u,
		CTRL_CLOSE_EVENT = 2u,
		CTRL_LOGOFF_EVENT = 5u,
		CTRL_SHUTDOWN_EVENT = 6u
	}

	private static readonly Logger _logger = LogManager.GetCurrentClassLogger();

	public static string FIELD_COMMANDLINE = "CommandLine";

	public static string FIELD_EXECUTABLEPATH = "ExecutablePath";

	public static string FIELD_PROCESSID = "ProcessId";

	private const int SW_RESTORE = 9;

	private static Mutex _mutex;

	public static int ProcessorCount => Environment.ProcessorCount;

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool AttachConsole(uint dwProcessId);

	[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
	private static extern bool FreeConsole();

	[DllImport("kernel32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GenerateConsoleCtrlEvent(CtrlTypes dwCtrlEvent, uint dwProcessGroupId);

	[DllImport("kernel32.dll")]
	private static extern bool SetConsoleCtrlHandler(ConsoleCtrlDelegate HandlerRoutine, bool Add);

	[DllImport("user32.dll")]
	private static extern int ShowWindow(IntPtr hWnd, int nCmdShow);

	[DllImport("user32.dll")]
	private static extern int SetForegroundWindow(IntPtr hWnd);

	[DllImport("user32.dll")]
	private static extern int IsIconic(IntPtr hWnd);

	public static string GetCommandLineForProcess(int processId)
	{
		using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher($"SELECT {FIELD_COMMANDLINE} FROM Win32_Process WHERE {FIELD_PROCESSID} = {processId}"))
		{
			using ManagementObjectCollection source = managementObjectSearcher.Get();
			ManagementObject managementObject = source.Cast<ManagementObject>().FirstOrDefault();
			if (managementObject != null)
			{
				return (string)managementObject[FIELD_COMMANDLINE];
			}
		}
		return null;
	}

	public static string GetMainModuleFilepath(int processId)
	{
		using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher($"SELECT {FIELD_EXECUTABLEPATH} FROM Win32_Process WHERE {FIELD_PROCESSID} = {processId}"))
		{
			using ManagementObjectCollection source = managementObjectSearcher.Get();
			ManagementObject managementObject = source.Cast<ManagementObject>().FirstOrDefault();
			if (managementObject != null)
			{
				return (string)managementObject[FIELD_EXECUTABLEPATH];
			}
		}
		return null;
	}

	public static async Task SendStopAsync(Process process)
	{
		if (process == null)
		{
			return;
		}
		TaskCompletionSource<bool> ts = new TaskCompletionSource<bool>();
		EventHandler value = delegate
		{
			ts.TrySetResult(result: true);
		};
		try
		{
			process.Exited += value;
			bool flag = AttachConsole((uint)process.Id);
			if (flag)
			{
				flag = SetConsoleCtrlHandler(null, Add: true);
				if (flag)
				{
					flag = GenerateConsoleCtrlEvent(CtrlTypes.CTRL_C_EVENT, 0u);
					if (flag)
					{
						FreeConsole();
						try
						{
							ts.Task.Wait(10000);
							flag = true;
						}
						catch (Exception)
						{
							flag = false;
						}
						SetConsoleCtrlHandler(null, Add: false);
					}
					else
					{
						SetConsoleCtrlHandler(null, Add: false);
						FreeConsole();
					}
				}
				else
				{
					FreeConsole();
				}
			}
			if (!flag && !process.HasExited)
			{
				process.Kill();
			}
		}
		finally
		{
			process.Exited -= value;
		}
	}

	public static Task<bool> RunProcessAsync(string file, string arguments, string verb, string workingDirectory, string username, SecureString password, List<int> SteamCmdIgnoreExitStatusCodes, DataReceivedEventHandler outputHandler, CancellationToken cancellationToken, ProcessWindowStyle windowStyle = ProcessWindowStyle.Normal)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(file) || !File.Exists(file))
			{
				throw new FileNotFoundException("The specified file does not exist or could not be found.", file);
			}
			string fileName = Path.GetFileName(file);
			ProcessStartInfo processStartInfo = new ProcessStartInfo
			{
				FileName = file,
				Arguments = arguments,
				Verb = verb,
				UseShellExecute = (outputHandler == null && windowStyle == ProcessWindowStyle.Minimized && string.IsNullOrWhiteSpace(username)),
				RedirectStandardOutput = (outputHandler != null),
				CreateNoWindow = (outputHandler != null || windowStyle == ProcessWindowStyle.Hidden),
				WindowStyle = windowStyle,
				UserName = (string.IsNullOrWhiteSpace(username) ? null : username),
				Password = (string.IsNullOrWhiteSpace(username) ? null : password),
				WorkingDirectory = ((string.IsNullOrWhiteSpace(workingDirectory) || !Directory.Exists(workingDirectory)) ? Path.GetDirectoryName(file) : workingDirectory)
			};
			Process process = Process.Start(processStartInfo);
			process.EnableRaisingEvents = true;
			if (processStartInfo.RedirectStandardOutput && outputHandler != null)
			{
				process.OutputDataReceived += outputHandler;
				process.BeginOutputReadLine();
			}
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			using (cancellationToken.Register(delegate
			{
				try
				{
					process.Kill();
				}
				finally
				{
					tcs.TrySetCanceled();
				}
			}))
			{
				process.Exited += delegate
				{
					int num = process.ExitCode;
					_logger.Debug(string.Format("{0}: filename {1}; exitcode = {2}", "RunProcessAsync", fileName, num));
					if (num != 0)
					{
						_logger.Error(string.Format("{0}: filename {1}; exitcode = {2}", "RunProcessAsync", fileName, num));
						if (SteamCmdIgnoreExitStatusCodes.Contains(num))
						{
							num = 0;
						}
					}
					tcs.TrySetResult(num == 0);
					process.Close();
				};
				return tcs.Task;
			}
		}
		catch (Exception ex)
		{
			_logger.Error("RunProcessAsync. " + ex.Message + "\r\n" + ex.StackTrace);
			throw;
		}
	}

	private static IntPtr GetCurrentInstanceWindowHandle()
	{
		IntPtr result = IntPtr.Zero;
		Process currentProcess = Process.GetCurrentProcess();
		Process[] processesByName = Process.GetProcessesByName(currentProcess.ProcessName);
		foreach (Process process in processesByName)
		{
			if (process.Id != currentProcess.Id && process.MainModule.FileName == currentProcess.MainModule.FileName && process.MainWindowHandle != IntPtr.Zero)
			{
				result = process.MainWindowHandle;
				break;
			}
		}
		return result;
	}

	public static bool IsAlreadyRunning()
	{
		string location = Assembly.GetEntryAssembly().Location;
		string name = "Global::" + Path.GetFileName(location);
		_mutex = new Mutex(initiallyOwned: true, name, out var createdNew);
		if (createdNew)
		{
			_mutex.ReleaseMutex();
		}
		return !createdNew;
	}

	public static bool SwitchToCurrentInstance()
	{
		IntPtr currentInstanceWindowHandle = GetCurrentInstanceWindowHandle();
		if (currentInstanceWindowHandle == IntPtr.Zero)
		{
			return false;
		}
		if (IsIconic(currentInstanceWindowHandle) != 0)
		{
			ShowWindow(currentInstanceWindowHandle, 9);
		}
		SetForegroundWindow(currentInstanceWindowHandle);
		return true;
	}

	public static IEnumerable<BigInteger> GetProcessorAffinityList()
	{
		int processorCount = ProcessorCount;
		List<BigInteger> list = new List<BigInteger>(processorCount + 1);
		list.Add(BigInteger.Zero);
		for (int i = 0; i < processorCount; i++)
		{
			list.Add((BigInteger)Math.Pow(2.0, i));
		}
		return list;
	}

	public static string[] GetProcessPriorityList()
	{
		return new string[5] { "low", "belownormal", "normal", "abovenormal", "high" };
	}

	public static bool IsProcessorAffinityValid(BigInteger affinityValue)
	{
		if (affinityValue == BigInteger.Zero)
		{
			return true;
		}
		BigInteger bigInteger = (BigInteger)Math.Pow(2.0, ProcessorCount);
		if (affinityValue < BigInteger.Zero || affinityValue > bigInteger)
		{
			return false;
		}
		return true;
	}

	public static bool IsProcessPriorityValid(string priorityValue)
	{
		if (string.IsNullOrWhiteSpace(priorityValue))
		{
			return false;
		}
		if (!GetProcessPriorityList().Contains(priorityValue))
		{
			return false;
		}
		return true;
	}
}
