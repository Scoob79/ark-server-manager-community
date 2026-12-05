using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NLog;
using NLog.Config;
using NLog.Layouts;
using NLog.Targets;
using QueryMaster;
using ServerManagerTool.Common.Enums;
using ServerManagerTool.Common.Lib;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Delegates;
using ServerManagerTool.Enums;
using ServerManagerTool.Plugin.Common;
using ServerManagerTool.Utils;
using WPFSharp.Globalizer;

namespace ServerManagerTool.Lib;

internal class ServerApp
{
	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	private readonly PluginHelper _pluginHelper = PluginHelper.Instance;

	public const int MUTEX_TIMEOUT = 5;

	public const int MUTEX_ATTEMPTDELAY = 5000;

	private const int MAXRETRIES_FILECOPY = 3;

	private const int MAXRETRIES_RCON = 3;

	private const int MAXRETRIES_STEAM = 10;

	private const int DELAY_RCONCONNECTION = 1000;

	private const int DELAY_RCONRETRY = 10000;

	private const int DIRECTORIES_PER_LINE = 200;

	public const int EXITCODE_NORMALEXIT = 0;

	private const int EXITCODE_EXITWITHERRORS = 98;

	public const int EXITCODE_CANCELLED = 99;

	private const int EXITCODE_UNKNOWNERROR = 991;

	private const int EXITCODE_UNKNOWNTHREADERROR = 992;

	private const int EXITCODE_BADPROFILE = 993;

	private const int EXITCODE_PROFILENOTFOUND = 994;

	private const int EXITCODE_BADARGUMENT = 995;

	private const int EXITCODE_AUTOUPDATENOTENABLED = 1001;

	private const int EXITCODE_AUTOSHUTDOWNNOTENABLED = 1002;

	private const int EXITCODE_AUTOBACKUPNOTENABLED = 1003;

	private const int EXITCODE_PROCESSSKIPPED = 1010;

	private const int EXITCODE_PROCESSALREADYRUNNING = 1011;

	private const int EXITCODE_INVALIDDATADIRECTORY = 1012;

	private const int EXITCODE_INVALIDCACHEDIRECTORY = 1013;

	private const int EXITCODE_CACHENOTFOUND = 1005;

	private const int EXITCODE_STEAMCMDNOTFOUND = 1006;

	private const int EXITCODE_CACHESERVERUPDATEFAILED = 2001;

	private const int EXITCODE_CACHEMODUPDATEFAILED = 2101;

	private const int EXITCODE_CACHEMODDETAILSDOWNLOADFAILED = 2102;

	private const int EXITCODE_SERVERUPDATEFAILED = 3001;

	private const int EXITCODE_MODUPDATEFAILED = 3002;

	private const int EXITCODE_SHUTDOWN_GETCMDLINEFAILED = 4001;

	private const int EXITCODE_SHUTDOWN_TIMEOUT = 4002;

	private const int EXITCODE_SHUTDOWN_BADENDPOINT = 4003;

	private const int EXITCODE_SHUTDOWN_SERVERNOTFOUND = 4004;

	private const int EXITCODE_RESTART_FAILED = 5001;

	private const int EXITCODE_RESTART_BADLAUNCHER = 5002;

	private const int EXITCODE_RESTART_NOSTEAMCLIENT = 5003;

	public const string LOGPREFIX_AUTOBACKUP = "#AutoBackupLogs";

	public const string LOGPREFIX_AUTOSHUTDOWN = "#AutoShutdownLogs";

	public const string LOGPREFIX_AUTOUPDATE = "#AutoUpdateLogs";

	private static DateTime _startTime = DateTime.Now;

	private static Dictionary<ServerProfileSnapshot, ServerProfile> _profiles = null;

	private static Logger _loggerManager;

	private Logger _loggerBranch;

	private Logger _loggerProfile;

	private ServerProfileSnapshot _profile;

	private Rcon _rconConsole;

	private bool _serverRunning;

	public bool AllMessagesShowShutdownReason { get; set; } = Config.Default.ServerShutdown_AllMessagesShowReason;

	public bool BackupWorldFile { get; set; } = Config.Default.BackupWorldFile;

	public bool CheckForOnlinePlayers { get; set; } = Config.Default.ServerShutdown_CheckForOnlinePlayers;

	public bool DeleteOldBackupFiles { get; set; } = Config.Default.AutoBackup_DeleteOldFiles;

	public int ExitCode { get; set; }

	public bool OutputLogs { get; set; }

	public bool PerformWorldSave { get; set; } = Config.Default.ServerShutdown_EnableWorldSave;

	public ProgressDelegate ProgressCallback { get; set; }

	public bool RestartIfShutdown { get; set; }

	public bool SendAlerts { get; set; }

	public bool SendEmails { get; set; }

	public bool SendShutdownMessages { get; set; } = Config.Default.ServerShutdown_SendShutdownMessages;

	public ServerProcessType ServerProcess { get; set; }

	public ServerStatusChangeDelegate ServerStatusChangeCallback { get; set; }

	public int ShutdownInterval { get; set; } = Config.Default.ServerShutdown_GracePeriod;

	public string ShutdownReason { get; set; }

	public ProcessWindowStyle SteamCMDProcessWindowStyle { get; set; } = ProcessWindowStyle.Minimized;

	public string UpdateReason { get; set; }

	public ServerApp(bool resetStartTime = false)
	{
		if (resetStartTime)
		{
			_startTime = DateTime.Now;
		}
	}

	private void BackupServer(CancellationToken cancellationToken)
	{
		if (_profile == null || _profile.SotFEnabled)
		{
			ExitCode = 993;
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		LogProfileMessage("------------------------");
		LogProfileMessage("Started server backup...");
		LogProfileMessage("------------------------");
		LogProfileMessage("Server Manager version: " + App.Instance.Version);
		stringBuilder.AppendLine("Server Manager Backup Summary:");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("Server Manager version: " + App.Instance.Version);
		Process serverProcess = GetServerProcess();
		if (serverProcess != null)
		{
			_serverRunning = true;
			LogProfileMessage("");
			LogProfileMessage($"Server process found PID {serverProcess.Id}.");
		}
		if (_serverRunning)
		{
			try
			{
				stringBuilder.AppendLine();
				if (!string.IsNullOrWhiteSpace(Config.Default.ServerBackup_WorldSaveMessage))
				{
					ProcessAlert(AlertType.Backup, Config.Default.ServerBackup_WorldSaveMessage);
					if (SendMessage(Config.Default.RCON_BackupMessageCommand, Config.Default.ServerBackup_WorldSaveMessage, cancellationToken))
					{
						stringBuilder.AppendLine("sent server save message.");
					}
				}
				if (SendCommand(Config.Default.ServerSaveCommand, cancellationToken))
				{
					stringBuilder.AppendLine("sent server save command.");
					Task.Delay(Config.Default.ServerShutdown_WorldSaveDelay * 1000, cancellationToken).Wait(cancellationToken);
				}
			}
			catch (Exception)
			{
			}
		}
		if (ExitCode != 0)
		{
			return;
		}
		if (cancellationToken.IsCancellationRequested)
		{
			ExitCode = 99;
			return;
		}
		CreateProfileBackupArchiveFile(_profile);
		if (ExitCode != 0)
		{
			return;
		}
		if (cancellationToken.IsCancellationRequested)
		{
			ExitCode = 99;
			return;
		}
		CreateServerBackupArchiveFile(stringBuilder, _profile);
		if (ExitCode != 0)
		{
			return;
		}
		if (cancellationToken.IsCancellationRequested)
		{
			ExitCode = 99;
			return;
		}
		if (Config.Default.EmailNotify_AutoBackup)
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("See attached log file more details.");
			SendEmail(_profile.ProfileName + " auto backup finished", stringBuilder.ToString(), includeLogFile: true);
		}
		LogProfileMessage("-----------------------");
		LogProfileMessage("Finished server backup.");
		LogProfileMessage("-----------------------");
		ExitCode = 0;
	}

	private void ShutdownServer(bool restartServer, ServerUpdateType updateType, bool steamCmdRemoveQuit, CancellationToken cancellationToken)
	{
		if (_profile == null)
		{
			ExitCode = 993;
			return;
		}
		if (restartServer)
		{
			LogProfileMessage("-------------------------");
			LogProfileMessage("Started server restart...");
			LogProfileMessage("-------------------------");
		}
		else
		{
			LogProfileMessage("--------------------------");
			LogProfileMessage("Started server shutdown...");
			LogProfileMessage("--------------------------");
		}
		LogProfileMessage("Server Manager version: " + App.Instance.Version);
		LogProfileMessage("");
		StopServer(cancellationToken);
		if (ExitCode != 0)
		{
			return;
		}
		if (cancellationToken.IsCancellationRequested)
		{
			ExitCode = 99;
			return;
		}
		ServerStatusChangeCallback?.Invoke(ServerStatus.Stopped);
		if (ServerProcess != ServerProcessType.Stop)
		{
			CreateProfileBackupArchiveFile(_profile);
			if (ExitCode != 0)
			{
				return;
			}
		}
		if (BackupWorldFile)
		{
			CreateServerBackupArchiveFile(null, _profile);
			if (ExitCode != 0)
			{
				return;
			}
		}
		if (updateType != ServerUpdateType.None)
		{
			try
			{
				LogProfileMessage("");
				ServerStatusChangeCallback?.Invoke(ServerStatus.Updating);
				UpgradeLocal(updateType, validate: true, steamCmdRemoveQuit, cancellationToken);
			}
			finally
			{
				ServerStatusChangeCallback?.Invoke(ServerStatus.Stopped);
			}
			if (ExitCode != 0)
			{
				return;
			}
		}
		if (restartServer)
		{
			LogProfileMessage("");
			StartServer();
			if (ExitCode != 0)
			{
				return;
			}
			LogProfileMessage("------------------------");
			LogProfileMessage("Finished server restart.");
			LogProfileMessage("------------------------");
		}
		else
		{
			LogProfileMessage("-------------------------");
			LogProfileMessage("Finished server shutdown.");
			LogProfileMessage("-------------------------");
		}
		ExitCode = 0;
	}

	private void StartServer()
	{
		if (_profile == null)
		{
			ExitCode = 993;
			return;
		}
		if (!_serverRunning)
		{
			if (!RestartIfShutdown)
			{
				LogProfileMessage("Server was not running, server will not be started.");
				ExitCode = 0;
				return;
			}
			LogProfileMessage("Server was not running, server will be started as the setting to restart if shutdown is TRUE.");
		}
		if (GetServerProcess() == null)
		{
			LogProfileMessage("");
			LogProfileMessage("Starting server...");
			CheckServerWorldFileExists(_profile);
			if (Process.Start(new ProcessStartInfo
			{
				FileName = GetLauncherFile(),
				UseShellExecute = true
			}) == null)
			{
				LogProfileError("Starting server failed.");
				ExitCode = 5001;
				return;
			}
			LogProfileMessage("Started server successfully.");
			LogProfileMessage("");
			_profile.LastStarted = DateTime.Now;
			if (Config.Default.EmailNotify_ShutdownRestart)
			{
				SendEmail(_profile.ProfileName + " server started", Config.Default.Alert_ServerStartedMessage, includeLogFile: false);
			}
			string text = Config.Default.Alert_ServerStartedMessage;
			if (Config.Default.Alert_ServerStartedMessageIncludeIPandPort && !string.IsNullOrWhiteSpace(Config.Default.Alert_ServerStartedMessageIPandPort))
			{
				string text2 = Config.Default.Alert_ServerStartedMessageIPandPort.Replace("{ipaddress}", Config.Default.MachinePublicIP).Replace("{port}", _profile.QueryPort.ToString());
				text = text + " " + text2;
			}
			ProcessAlert(AlertType.Startup, text);
			if (_profile.ForceRespawnDinos)
			{
				ProcessAlert(AlertType.Startup, Config.Default.Alert_ForceRespawnDinos);
			}
		}
		else
		{
			LogProfileMessage("Server start was aborted, server instance already running.");
		}
		ExitCode = 0;
	}

	private void StopServer(CancellationToken cancellationToken)
	{
		_serverRunning = false;
		if (_profile == null)
		{
			ExitCode = 993;
			return;
		}
		Process serverProcess = GetServerProcess();
		if (serverProcess == null)
		{
			LogProfileMessage("Server process not found, server not started.");
			ExitCode = 0;
			return;
		}
		_serverRunning = true;
		ServerStatusChangeCallback?.Invoke(ServerStatus.Stopping);
		LogProfileMessage($"Server process found PID {serverProcess.Id}.");
		QueryMaster.Server server = null;
		bool flag = false;
		try
		{
			IPEndPoint endPoint = new IPEndPoint(_profile.ServerIPAddress, _profile.QueryPort);
			server = ServerQuery.GetServerInstance(EngineType.Source, endPoint, false);
			if (!string.IsNullOrWhiteSpace(ShutdownReason) && !AllMessagesShowShutdownReason)
			{
				LogProfileMessage("Sending shutdown reason...");
				ProcessAlert(AlertType.ShutdownReason, ShutdownReason);
				SendMessage(ShutdownReason, cancellationToken);
			}
			int num = ShutdownInterval;
			if (ServerProcess == ServerProcessType.Stop)
			{
				LogProfileMessage($"Server shutdown type is {ServerProcess}, shutdown timer will be skipped.");
				num = 0;
			}
			else
			{
				LogProfileMessage("Starting shutdown timer...");
				if (!CheckForOnlinePlayers)
				{
					LogProfileMessage("CheckForOnlinePlayers disabled, shutdown timer will not perform online player check.");
				}
			}
			while (num > 0)
			{
				if (cancellationToken.IsCancellationRequested)
				{
					LogProfileMessage("Cancelling shutdown...");
					if (!string.IsNullOrWhiteSpace(Config.Default.ServerShutdown_CancelMessage))
					{
						ProcessAlert(AlertType.Shutdown, Config.Default.ServerShutdown_CancelMessage);
						SendMessage(Config.Default.ServerShutdown_CancelMessage, cancellationToken);
					}
					ExitCode = 99;
					return;
				}
				if (CheckForOnlinePlayers)
				{
					int num2 = -1;
					try
					{
						num2 = (server?.GetPlayers()?.Where((Player p) => !string.IsNullOrWhiteSpace(p.Name?.Trim())))?.Count() ?? (-1);
						LogProfileMessage($"Online players: {num2}.");
					}
					catch (Exception ex)
					{
						LogProfileError("Error getting online players.", includeProgressCallback: false);
						LogProfileError(ex.Message, includeProgressCallback: false);
						LogProfileError("", includeProgressCallback: false);
					}
					if (num2 == 0)
					{
						LogProfileMessage("No online players, shutdown timer cancelled.");
						break;
					}
				}
				string text = string.Empty;
				if (num > 5)
				{
					if (num == ShutdownInterval)
					{
						text = Config.Default.ServerShutdown_GraceMessage1.Replace("{minutes}", num.ToString());
						if (!string.IsNullOrWhiteSpace(UpdateReason))
						{
							text = text + "\n\n" + UpdateReason;
						}
					}
					else
					{
						int shutdownCheckInterval = GetShutdownCheckInterval(num);
						Math.DivRem(num, shutdownCheckInterval, out var result);
						if (result == 0)
						{
							text = Config.Default.ServerShutdown_GraceMessage1.Replace("{minutes}", num.ToString());
							if (!string.IsNullOrWhiteSpace(UpdateReason))
							{
								text = text + "\n\n" + UpdateReason;
							}
						}
					}
				}
				else if (num > 1)
				{
					text = Config.Default.ServerShutdown_GraceMessage1.Replace("{minutes}", num.ToString());
					if (!string.IsNullOrWhiteSpace(UpdateReason))
					{
						text = text + "\n\n" + UpdateReason;
					}
				}
				else
				{
					text = Config.Default.ServerShutdown_GraceMessage2;
					if (!string.IsNullOrWhiteSpace(UpdateReason))
					{
						text = text + "\n\n" + UpdateReason;
					}
				}
				flag = false;
				if (!string.IsNullOrWhiteSpace(text))
				{
					ProcessAlert(AlertType.ShutdownMessage, text);
					if (!string.IsNullOrWhiteSpace(ShutdownReason) && AllMessagesShowShutdownReason)
					{
						ProcessAlert(AlertType.ShutdownReason, ShutdownReason);
						text = text + "\r\n" + ShutdownReason;
					}
					flag = SendMessage(text, cancellationToken);
				}
				num--;
				try
				{
					Task.Delay(flag ? (60000 - Config.Default.SendMessageDelay) : 60000, cancellationToken).Wait(cancellationToken);
				}
				catch
				{
				}
			}
			if (PerformWorldSave && !_profile.SotFEnabled)
			{
				try
				{
					if (!string.IsNullOrWhiteSpace(Config.Default.ServerShutdown_WorldSaveMessage))
					{
						string text2 = Config.Default.ServerShutdown_WorldSaveMessage;
						LogProfileMessage(text2);
						ProcessAlert(AlertType.ShutdownMessage, text2);
						if (!string.IsNullOrWhiteSpace(ShutdownReason) && AllMessagesShowShutdownReason)
						{
							ProcessAlert(AlertType.ShutdownReason, ShutdownReason);
							text2 = text2 + "\r\n" + ShutdownReason;
						}
						SendMessage(text2, cancellationToken);
					}
					if (SendCommand(Config.Default.ServerSaveCommand, cancellationToken))
					{
						try
						{
							Task.Delay(Config.Default.ServerShutdown_WorldSaveDelay * 1000, cancellationToken).Wait(cancellationToken);
						}
						catch
						{
						}
					}
				}
				catch (Exception)
				{
				}
			}
			if (cancellationToken.IsCancellationRequested)
			{
				LogProfileMessage("Cancelling shutdown...");
				if (!string.IsNullOrWhiteSpace(Config.Default.ServerShutdown_CancelMessage))
				{
					ProcessAlert(AlertType.Shutdown, Config.Default.ServerShutdown_CancelMessage);
					SendMessage(Config.Default.ServerShutdown_CancelMessage, cancellationToken);
				}
				ExitCode = 99;
				return;
			}
			if (!string.IsNullOrWhiteSpace(Config.Default.ServerShutdown_GraceMessage3))
			{
				string text3 = Config.Default.ServerShutdown_GraceMessage3;
				ProcessAlert(AlertType.ShutdownMessage, text3);
				if (!string.IsNullOrWhiteSpace(ShutdownReason) && AllMessagesShowShutdownReason)
				{
					ProcessAlert(AlertType.ShutdownReason, ShutdownReason);
					text3 = text3 + "\r\n" + ShutdownReason;
				}
				SendMessage(text3, cancellationToken);
			}
		}
		finally
		{
			server?.Dispose();
			server = null;
		}
		if (cancellationToken.IsCancellationRequested)
		{
			LogProfileMessage("Cancelling shutdown...");
			if (!string.IsNullOrWhiteSpace(Config.Default.ServerShutdown_CancelMessage))
			{
				ProcessAlert(AlertType.Shutdown, Config.Default.ServerShutdown_CancelMessage);
				SendMessage(Config.Default.ServerShutdown_CancelMessage, cancellationToken);
			}
			ExitCode = 99;
			return;
		}
		try
		{
			LogProfileMessage("");
			LogProfileMessage("Stopping server...");
			ProcessAlert(AlertType.Shutdown, Config.Default.Alert_ServerShutdownMessage);
			TaskCompletionSource<bool> ts = new TaskCompletionSource<bool>();
			serverProcess.EnableRaisingEvents = true;
			serverProcess.Exited += handler;
			if (ServerProcess != ServerProcessType.Stop && _profile.RCONEnabled && Config.Default.ServerShutdown_UseShutdownCommand)
			{
				try
				{
					flag = SendCommand(Config.Default.ServerShutdownCommand, cancellationToken);
					if (flag)
					{
						Task.Delay(10000, cancellationToken).Wait(cancellationToken);
					}
				}
				catch (Exception)
				{
				}
				if (flag && !serverProcess.HasExited)
				{
					ts.Task.Wait(60000);
				}
				if (serverProcess.HasExited)
				{
					LogProfileMessage("Exited server successfully.");
					LogProfileMessage("");
					ExitCode = 0;
					return;
				}
				LogProfileMessage("Exiting server timed out, attempting to close the server.");
			}
			if (serverProcess.CloseMainWindow() && !serverProcess.HasExited)
			{
				ts.Task.Wait(60000);
			}
			if (serverProcess.HasExited)
			{
				LogProfileMessage("Closed server successfully.");
				LogProfileMessage("");
				ExitCode = 0;
				return;
			}
			LogProfileMessage("Closing server timed out, attempting to stop the server.");
			ProcessUtils.SendStopAsync(serverProcess).Wait();
			if (ts.Task.Result)
			{
				LogProfileMessage("Stopped server successfully.");
				LogProfileMessage("");
				ExitCode = 0;
				return;
			}
			LogProfileMessage("Stopping server timed out, attempting to kill the server.");
			serverProcess.Kill();
			if (!serverProcess.HasExited)
			{
				ts.Task.Wait(60000);
			}
			if (ts.Task.Result)
			{
				LogProfileMessage("Killed server successfully.");
				LogProfileMessage("");
				ExitCode = 0;
				return;
			}
			void handler(object s, EventArgs e)
			{
				ts.TrySetResult(result: true);
			}
		}
		finally
		{
			if (serverProcess.HasExited)
			{
				serverProcess.Close();
				CheckServerWorldFileExists(_profile);
				if (Config.Default.EmailNotify_ShutdownRestart)
				{
					SendEmail(_profile.ProfileName + " server shutdown", $"The server has been shutdown to perform the {ServerProcess} process.", includeLogFile: false);
				}
			}
		}
		LogProfileError("Killing server timed out.");
		ExitCode = 4002;
	}

	private void UpgradeLocal(ServerUpdateType updateType, bool validate, bool steamCmdRemoveQuit, CancellationToken cancellationToken)
	{
		if (_profile == null)
		{
			ExitCode = 993;
			return;
		}
		bool gotNewVersion;
		bool downloadSuccessful;
		try
		{
			string steamCmdFile = SteamCmdUpdater.GetSteamCmdFile(Config.Default.DataDir);
			if (string.IsNullOrWhiteSpace(steamCmdFile) || !File.Exists(steamCmdFile))
			{
				LogProfileError("SteamCMD could not be found. Expected location is " + steamCmdFile);
				ExitCode = 1006;
				return;
			}
			DateTime startTime = DateTime.Now;
			gotNewVersion = false;
			downloadSuccessful = false;
			bool flag = false;
			string empty = string.Empty;
			string dataDir = Config.Default.DataDir;
			if ((updateType & ServerUpdateType.Server) == ServerUpdateType.Server)
			{
				LogProfileMessage("\r\n");
				LogProfileMessage("Starting server update.");
				LogProfileMessage("Updating server from steam.\r\n");
				downloadSuccessful = !Config.Default.SteamCmdRedirectOutput;
				StringBuilder stringBuilder = new StringBuilder();
				if (!string.IsNullOrWhiteSpace(_profile.BranchName))
				{
					stringBuilder.AppendFormat(Config.Default.SteamCmdInstallServerBetaNameArgsFormat, _profile.BranchName);
					if (!string.IsNullOrWhiteSpace(_profile.BranchPassword))
					{
						stringBuilder.Append(" ");
						stringBuilder.AppendFormat(Config.Default.SteamCmdInstallServerBetaPasswordArgsFormat, _profile.BranchPassword);
					}
				}
				empty = SteamUtils.BuildSteamCmdArguments(steamCmdRemoveQuit, Config.Default.SteamCmdInstallServerArgsFormat, Config.Default.SteamCmd_AnonymousUsername, _profile.InstallDirectory, _profile.AppIdServer, stringBuilder.ToString(), validate ? "validate" : string.Empty);
				if (steamCmdRemoveQuit)
				{
					SteamCMDProcessWindowStyle = ProcessWindowStyle.Normal;
				}
				List<int> exitStatusList = SteamUtils.GetExitStatusList(Config.Default.SteamCmdIgnoreExitStatusCodes);
				flag = ServerUpdater.UpgradeServerAsync(steamCmdFile, empty, dataDir, null, null, _profile.InstallDirectory, exitStatusList, Config.Default.SteamCmdRedirectOutput ? new DataReceivedEventHandler(serverOutputHandler) : null, cancellationToken, SteamCMDProcessWindowStyle).Result;
				if (flag && downloadSuccessful)
				{
					LogProfileMessage("Finished server update.");
					if (Directory.Exists(_profile.InstallDirectory))
					{
						if (!Config.Default.SteamCmdRedirectOutput)
						{
							gotNewVersion = HasNewServerVersion(_profile.InstallDirectory, startTime);
						}
						LogProfileMessage("New server version - " + gotNewVersion.ToString().ToUpperInvariant() + ".");
					}
					LogProfileMessage("\r\n");
				}
				else
				{
					flag = false;
					LogProfileMessage("****************************");
					LogProfileMessage("ERROR: Failed server update.");
					LogProfileMessage("****************************");
					LogProfileMessage("Check steamcmd logs for more information why the server update failed.\r\n");
					if (Config.Default.SteamCmdRedirectOutput)
					{
						LogProfileMessage("If the server update keeps failing try disabling the '" + _globalizer.GetResourceString("GlobalSettings_SteamCmdRedirectOutputLabel") + "' option in the settings window.\r\n");
					}
					ExitCode = 3001;
				}
			}
			else
			{
				flag = true;
			}
			if ((updateType & ServerUpdateType.Mods) == ServerUpdateType.Mods)
			{
				if (flag)
				{
					List<string> list = new List<string>();
					if (!string.IsNullOrWhiteSpace(_profile.ServerMapModId))
					{
						list.Add(_profile.ServerMapModId);
					}
					if (!string.IsNullOrWhiteSpace(_profile.TotalConversionModId))
					{
						list.Add(_profile.TotalConversionModId);
					}
					list.AddRange(_profile.ServerModIds);
					list = ModUtils.ValidateModList(list);
					PublishedFileDetailsResponse publishedFileDetailsResponse = SteamUtils.GetSteamModDetails(list);
					bool flag2 = Config.Default.ServerUpdate_ForceUpdateModsIfNoSteamInfo || string.IsNullOrWhiteSpace(SteamUtils.SteamWebApiKey);
					if (publishedFileDetailsResponse == null && flag2)
					{
						publishedFileDetailsResponse = new PublishedFileDetailsResponse();
					}
					if (publishedFileDetailsResponse != null)
					{
						List<string> list2 = new List<string>(list.Count);
						for (int i = 0; i < list.Count; i++)
						{
							string modId = list[i];
							string text = modId;
							bool flag3 = false;
							gotNewVersion = false;
							downloadSuccessful = false;
							LogProfileMessage($"Started processing mod {i + 1} of {list.Count}.");
							LogProfileMessage("Mod " + modId + ".");
							PublishedFileDetail publishedFileDetail = publishedFileDetailsResponse.publishedfiledetails?.FirstOrDefault((PublishedFileDetail m) => m.publishedfileid.Equals(modId, StringComparison.OrdinalIgnoreCase));
							text = modId + " - " + (publishedFileDetail?.title ?? "<unknown>");
							if (publishedFileDetail != null)
							{
								LogProfileMessage(publishedFileDetail.title + ".\r\n");
							}
							string modCachePath = ModUtils.GetModCachePath(modId, _profile.AppId);
							string latestModCacheTimeFile = ModUtils.GetLatestModCacheTimeFile(modId, _profile.AppId);
							string modPath = ModUtils.GetModPath(_profile.InstallDirectory, modId);
							string latestModTimeFile = ModUtils.GetLatestModTimeFile(_profile.InstallDirectory, modId);
							int num = 0;
							bool flag4 = true;
							bool flag5 = true;
							bool flag6 = false;
							if (flag4)
							{
								if (Config.Default.ServerUpdate_ForceUpdateMods)
								{
									LogProfileMessage("Forcing mod download - Server Manager setting is TRUE.");
								}
								else if (publishedFileDetail == null)
								{
									if (flag2)
									{
										LogProfileMessage("Forcing mod download - Mod details not available and Server Manager setting is TRUE.");
									}
									else
									{
										LogProfileMessage("*******************************************************************");
										LogProfileMessage("ERROR: Mod cannot be updated, unable to download steam information.");
										LogProfileMessage("*******************************************************************");
										LogProfileMessage("If the mod update keeps failing try enabling the '" + _globalizer.GetResourceString("GlobalSettings_ForceUpdateModsIfNoSteamInfoLabel") + "' option in the settings window.\r\n");
										flag4 = false;
										flag5 = false;
										flag6 = true;
									}
								}
								else if (publishedFileDetail.time_updated <= 0)
								{
									LogProfileMessage("Forcing mod download - mod is private.");
								}
								else
								{
									num = ModUtils.GetModLatestTime(latestModCacheTimeFile);
									if (num <= 0)
									{
										LogProfileMessage("Forcing mod download - mod cache is not versioned.");
									}
									else if (publishedFileDetail.time_updated <= num)
									{
										LogProfileMessage("Skipping mod download - mod cache has the latest version.");
										flag4 = false;
									}
								}
								if (flag4)
								{
									downloadSuccessful = !Config.Default.SteamCmdRedirectOutput;
									DataReceivedEventHandler dataReceivedEventHandler = delegate(object s, DataReceivedEventArgs e)
									{
										string text3 = e.Data ?? string.Empty;
										LogProfileMessage(text3);
										if (text3.StartsWith("Success."))
										{
											downloadSuccessful = true;
										}
									};
									LogProfileMessage("Starting mod download.\r\n");
									empty = string.Empty;
									empty = ((!Config.Default.SteamCmd_UseAnonymousCredentials) ? SteamUtils.BuildSteamCmdArguments(steamCmdRemoveQuit, Config.Default.SteamCmdInstallModArgsFormat, Config.Default.SteamCmd_Username, _profile.SotFEnabled ? Config.Default.AppId_SotF : Config.Default.AppId, modId) : SteamUtils.BuildSteamCmdArguments(steamCmdRemoveQuit, Config.Default.SteamCmdInstallModArgsFormat, Config.Default.SteamCmd_AnonymousUsername, _profile.SotFEnabled ? Config.Default.AppId_SotF : Config.Default.AppId, modId));
									List<int> exitStatusList2 = SteamUtils.GetExitStatusList(Config.Default.SteamCmdIgnoreExitStatusCodes);
									flag3 = ServerUpdater.UpgradeModsAsync(steamCmdFile, empty, dataDir, null, null, exitStatusList2, Config.Default.SteamCmdRedirectOutput ? dataReceivedEventHandler : null, cancellationToken, SteamCMDProcessWindowStyle).Result;
									if (flag3 && downloadSuccessful)
									{
										LogProfileMessage("Finished mod download.");
										flag5 = true;
										if (Directory.Exists(modCachePath))
										{
											gotNewVersion = new DirectoryInfo(modCachePath).GetFiles("*.*", SearchOption.AllDirectories).Any((FileInfo file) => file.LastWriteTime >= startTime);
											LogProfileMessage("New mod version - " + gotNewVersion.ToString().ToUpperInvariant() + ".");
											string text2 = publishedFileDetail?.time_updated.ToString() ?? string.Empty;
											if (publishedFileDetail == null || publishedFileDetail.time_updated <= 0)
											{
												text2 = ModUtils.GetSteamWorkshopLatestTime(ModUtils.GetSteamWorkshopFile(_profile.AppId), modId).ToString();
											}
											File.WriteAllText(latestModCacheTimeFile, text2);
											LogProfileMessage("Mod Cache version: " + text2 + "\r\n");
										}
									}
									else
									{
										flag3 = false;
										LogProfileMessage("***************************");
										LogProfileMessage("ERROR: Mod download failed.");
										LogProfileMessage("***************************\r\n");
										LogProfileMessage("Check steamcmd logs for more information why the mod update failed.\r\n");
										if (Config.Default.SteamCmdRedirectOutput)
										{
											LogProfileMessage("If the mod update keeps failing try disabling the '" + _globalizer.GetResourceString("GlobalSettings_SteamCmdRedirectOutputLabel") + "' option in the settings window.\r\n");
										}
										flag5 = false;
										ExitCode = 3002;
									}
								}
								else
								{
									flag3 = !flag6;
								}
							}
							else
							{
								flag3 = !flag6;
							}
							if (flag5)
							{
								if (Config.Default.ServerUpdate_ForceCopyMods)
								{
									LogProfileMessage("Forcing mod copy - Server Manager setting is TRUE.");
								}
								else
								{
									int modLatestTime = ModUtils.GetModLatestTime(latestModTimeFile);
									if (modLatestTime <= 0)
									{
										LogProfileMessage("Forcing mod copy - mod is not versioned.");
									}
									else
									{
										num = ModUtils.GetModLatestTime(latestModCacheTimeFile);
										if (num <= modLatestTime)
										{
											LogProfileMessage("Skipping mod copy - mod has the latest version.");
											LogProfileMessage($"Mod version: {modLatestTime}");
											flag5 = false;
										}
									}
								}
								if (flag5)
								{
									try
									{
										if (Directory.Exists(modCachePath))
										{
											LogProfileMessage("Started mod copy.");
											int count = 0;
											Task.Run(delegate
											{
												ModUtils.CopyMod(modCachePath, modPath, modId, delegate
												{
													count++;
													ProgressCallback?.Invoke(0, ".", count % 200 == 0);
												});
											}, cancellationToken).Wait();
											LogProfileMessage("\r\n");
											LogProfileMessage("Finished mod copy.");
											int modLatestTime2 = ModUtils.GetModLatestTime(latestModTimeFile);
											LogProfileMessage($"Mod version: {modLatestTime2}");
										}
										else
										{
											flag3 = false;
											LogProfileMessage("****************************************************");
											LogProfileMessage("ERROR: Mod cache was not found, mod was not updated.");
											LogProfileMessage("****************************************************");
										}
									}
									catch (Exception ex)
									{
										flag3 = false;
										LogProfileMessage("***********************");
										LogProfileMessage("ERROR: Failed mod copy.\r\n" + ex.Message);
										LogProfileMessage("***********************");
									}
								}
							}
							if (!flag3)
							{
								flag = false;
								list2.Add($"{i + 1} of {list.Count} - {text}");
								ExitCode = 3002;
							}
							LogProfileMessage("Finished processing mod " + modId + ".\r\n");
						}
						if (list2.Count > 0)
						{
							LogProfileMessage("**************************************************************************");
							LogProfileMessage("ERROR: The following mods failed the update, check above for more details.");
							foreach (string item in list2)
							{
								LogProfileMessage(item);
							}
							LogProfileMessage("**************************************************************************");
						}
					}
					else
					{
						flag = false;
						LogProfileMessage("********************************************************************");
						LogProfileMessage("ERROR: Mods cannot be updated, unable to download steam information.");
						LogProfileMessage("********************************************************************\r\n");
						if (!Config.Default.ServerUpdate_ForceUpdateModsIfNoSteamInfo)
						{
							LogProfileMessage("If the mod update keeps failing try enabling the '" + _globalizer.GetResourceString("GlobalSettings_ForceUpdateModsIfNoSteamInfoLabel") + "' option in the settings window.\r\n");
						}
						ExitCode = 3002;
					}
				}
				else
				{
					LogProfileMessage("***********************************************************");
					LogProfileMessage("ERROR: Mods were not processed as server update had errors.");
					LogProfileMessage("***********************************************************\r\n");
					ExitCode = 3001;
				}
			}
			LogProfileMessage("Finished upgrade process.");
		}
		catch (TaskCanceledException)
		{
			ExitCode = 99;
		}
		void serverOutputHandler(object s, DataReceivedEventArgs e)
		{
			string text3 = e.Data ?? string.Empty;
			LogProfileMessage(text3);
			if (!gotNewVersion && text3.Contains("downloading,"))
			{
				gotNewVersion = true;
			}
			if (text3.StartsWith("Success!"))
			{
				downloadSuccessful = true;
			}
		}
	}

	private void UpdateFiles()
	{
		if (_profile == null)
		{
			ExitCode = 993;
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		LogProfileMessage("------------------------");
		LogProfileMessage("Started server update...");
		LogProfileMessage("------------------------");
		LogProfileMessage("Server Manager version: " + App.Instance.Version);
		LogProfileMessage("Server branch: " + GetBranchInfo(_profile.AppIdServer, _profile.BranchName));
		LogProfileMessage("Profile Name: " + _profile.ProfileName);
		DateTime serverLatestTime = GetServerLatestTime(GetServerCacheTimeFile(_profile.AppIdServer, _profile.BranchName));
		DateTime serverLatestTime2 = GetServerLatestTime(GetServerTimeFile());
		bool flag = serverLatestTime > serverLatestTime2;
		List<string> list = new List<string>();
		List<(string, List<string>)> modList = GetModList();
		foreach (var item in modList)
		{
			if (!item.Item1.Equals(_profile.AppId, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			foreach (string item2 in item.Item2)
			{
				int modLatestTime = ModUtils.GetModLatestTime(ModUtils.GetLatestModCacheTimeFile(item2, _profile.AppId));
				int modLatestTime2 = ModUtils.GetModLatestTime(ModUtils.GetLatestModTimeFile(_profile.InstallDirectory, item2));
				if (modLatestTime > modLatestTime2 || modLatestTime2 == 0)
				{
					list.Add(item2);
				}
			}
		}
		if (ExitCode != 0)
		{
			return;
		}
		if (flag || list.Count > 0)
		{
			list = ModUtils.ValidateModList(list);
			PublishedFileDetailsResponse steamModDetails = SteamUtils.GetSteamModDetails(list);
			UpdateReason = string.Empty;
			if (Config.Default.AutoUpdate_ShowUpdateReason)
			{
				string text = string.Empty;
				if (!string.IsNullOrWhiteSpace(Config.Default.AutoUpdate_UpdateReasonPrefix))
				{
					UpdateReason += Config.Default.AutoUpdate_UpdateReasonPrefix.Trim();
					text = " ";
				}
				if (flag)
				{
					UpdateReason = UpdateReason + text + _globalizer.GetResourceString("GlobalSettings_AutoUpdate_GameServerLabel");
					text = ", ";
				}
				if (list.Count > 0)
				{
					for (int i = 0; i < list.Count; i++)
					{
						if (i == 5)
						{
							UpdateReason += "...";
							break;
						}
						string modId = list[i];
						string text2 = steamModDetails?.publishedfiledetails?.FirstOrDefault((PublishedFileDetail m) => m.publishedfileid == modId)?.title ?? string.Empty;
						if (string.IsNullOrWhiteSpace(text2))
						{
							UpdateReason = UpdateReason + text + modId;
						}
						else
						{
							UpdateReason = UpdateReason + text + text2;
						}
						text = ", ";
					}
				}
			}
			LogProfileMessage("");
			StopServer(CancellationToken.None);
			if (ExitCode != 0)
			{
				return;
			}
			ServerStatusChangeCallback?.Invoke(ServerStatus.Stopped);
			stringBuilder2.AppendLine("Update Summary:");
			stringBuilder2.AppendLine();
			stringBuilder2.AppendLine("Server Manager version: " + App.Instance.Version);
			CreateProfileBackupArchiveFile(_profile);
			if (ExitCode != 0)
			{
				return;
			}
			if (BackupWorldFile)
			{
				CreateServerBackupArchiveFile(stringBuilder2, _profile);
				if (ExitCode != 0)
				{
					return;
				}
			}
			Mutex mutex = null;
			bool createdNew = false;
			stringBuilder.AppendLine();
			if (!string.IsNullOrWhiteSpace(Config.Default.Alert_UpdateResults))
			{
				stringBuilder.AppendLine(Config.Default.Alert_UpdateResults);
			}
			LogProfileMessage("");
			if (flag)
			{
				Task.Delay(5000).Wait();
				LogProfileMessage("Updating server from cache...");
				stringBuilder2.AppendLine();
				stringBuilder2.AppendLine("Game Server Update:");
				try
				{
					string serverCacheFolder = GetServerCacheFolder(_profile.AppIdServer, _profile.BranchName);
					if (Directory.Exists(serverCacheFolder))
					{
						LogProfileMessage($"Smart cache copy: {Config.Default.AutoUpdate_UseSmartCopy}.");
						DirectoryCopy(serverCacheFolder, _profile.InstallDirectory, copySubFolders: true, Config.Default.AutoUpdate_UseSmartCopy, null);
						if (Config.Default.AutoUpdate_VerifyServerAfterUpdate)
						{
							LogProfileMessage("Validating server files (*new*).");
							UpgradeLocal(ServerUpdateType.Server, validate: true, steamCmdRemoveQuit: false, CancellationToken.None);
							LogProfileMessage("Validated server files (*new*).");
						}
						_profile.LastInstalledVersion = GetServerVersion(GetServerVersionFile()).ToString();
						LogProfileMessage("Updated server from cache. See patch notes.");
						LogProfileMessage(Config.Default.AppPatchNotesUrl);
						LogProfileMessage(_profile.SotFEnabled ? Config.Default.AppPatchNotesUrlSotF : Config.Default.AppPatchNotesUrl);
						if (!string.IsNullOrWhiteSpace(Config.Default.Alert_ServerUpdate))
						{
							stringBuilder.AppendLine(Config.Default.Alert_ServerUpdate);
						}
						stringBuilder2.AppendLine();
						stringBuilder2.AppendLine("Updated server from cache. See patch notes.");
						stringBuilder2.AppendLine(_profile.SotFEnabled ? Config.Default.AppPatchNotesUrlSotF : Config.Default.AppPatchNotesUrl);
						_profile.ServerUpdated = true;
					}
					else
					{
						LogProfileMessage("Server cache was not found, server was not updated from cache.");
						ExitCode = 3001;
					}
				}
				catch (Exception ex)
				{
					LogProfileError("Unable to update the server from cache.\r\n" + ex.Message);
					ExitCode = 3001;
				}
			}
			else
			{
				LogProfileMessage("Server is already up to date, no update required.");
			}
			string text3 = GetServerVersion(GetServerVersionFile()).ToString();
			LogProfileMessage("Server version: " + text3);
			stringBuilder2.AppendLine("Server version: " + text3);
			if (ExitCode != 0)
			{
				return;
			}
			LogProfileMessage("");
			if (list.Count > 0)
			{
				Task.Delay(5000).Wait();
				LogProfileMessage($"Updating {list.Count} mods from cache...");
				stringBuilder2.AppendLine();
				stringBuilder2.AppendLine("Mod Updates:");
				try
				{
					for (int num = 0; num < list.Count; num++)
					{
						string modId2 = list[num];
						string modCachePath = ModUtils.GetModCachePath(modId2, _profile.AppId);
						string modPath = ModUtils.GetModPath(_profile.InstallDirectory, modId2);
						string text4 = steamModDetails?.publishedfiledetails?.FirstOrDefault((PublishedFileDetail m) => m.publishedfileid == modId2)?.title ?? string.Empty;
						try
						{
							if (Directory.Exists(modCachePath))
							{
								mutex = new Mutex(initiallyOwned: true, GetMutexName(modCachePath), out createdNew);
								if (!createdNew)
								{
									createdNew = mutex.WaitOne(new TimeSpan(0, 5, 0));
								}
								if (createdNew)
								{
									LogProfileMessage($"Started mod update from cache {num + 1} of {list.Count}...");
									LogProfileMessage("Mod Name: " + text4 + " (Mod ID: " + modId2 + ")");
									stringBuilder.AppendLine(text4 + " (" + modId2 + ")");
									stringBuilder2.AppendLine();
									stringBuilder2.AppendLine(text4 + " (" + modId2 + ")");
									ModUtils.CopyMod(modCachePath, modPath, modId2, null);
									int modLatestTime3 = ModUtils.GetModLatestTime(ModUtils.GetLatestModTimeFile(_profile.InstallDirectory, modId2));
									LogProfileMessage($"Mod {modId2} version: {modLatestTime3}.");
									LogProfileMessage("Workshop page: https://steamcommunity.com/sharedfiles/filedetails/?id=" + modId2);
									LogProfileMessage("Change notes: https://steamcommunity.com/sharedfiles/filedetails/changelog/" + modId2);
									stringBuilder2.AppendLine("Workshop page: https://steamcommunity.com/sharedfiles/filedetails/?id=" + modId2);
									stringBuilder2.AppendLine("Change notes: https://steamcommunity.com/sharedfiles/filedetails/changelog/" + modId2);
									LogProfileMessage("Finished mod " + modId2 + " update from cache.");
								}
								else
								{
									ExitCode = 1011;
									LogProfileMessage("Mod not updated, could not lock mod cache.");
								}
							}
							else
							{
								LogProfileError("Mod " + modId2 + " cache was not found, mod was not updated from cache.");
								ExitCode = 3002;
							}
						}
						catch (Exception ex2)
						{
							LogProfileError("Unable to update mod " + modId2 + " from cache.\r\n" + ex2.Message);
							ExitCode = 3002;
						}
						finally
						{
							if (mutex != null)
							{
								if (createdNew)
								{
									mutex.ReleaseMutex();
									mutex.Dispose();
								}
								mutex = null;
							}
						}
					}
					if (ExitCode == 0)
					{
						LogProfileMessage($"Updated {list.Count} mods from cache.");
					}
					else
					{
						LogProfileMessage($"Updated {list.Count} mods from cache BUT there were errors.");
					}
				}
				catch (Exception ex3)
				{
					LogProfileError("Unable to update the mods from cache.\r\n" + ex3.Message);
					ExitCode = 3002;
				}
			}
			else if (modList.Sum<(string, List<string>)>(((string AppId, List<string> ModIdList) m) => m.ModIdList.Count) > 0)
			{
				LogProfileMessage("Mods are already up to date, no updates required.");
			}
			if (ExitCode != 0)
			{
				return;
			}
			LogProfileMessage("");
			if (Config.Default.AutoUpdate_OverrideServerStartup)
			{
				if (_serverRunning)
				{
					LogProfileMessage("The auto-update override server startup option is enabled, server will not be restarted.");
				}
				else
				{
					LogProfileMessage("The auto-update override server startup option is enabled, server will not be started.");
				}
			}
			else
			{
				StartServer();
			}
			if (Config.Default.EmailNotify_AutoUpdate)
			{
				stringBuilder2.AppendLine();
				stringBuilder2.AppendLine("See attached log file more details.");
				SendEmail(_profile.ProfileName + " auto update finished", stringBuilder2.ToString(), includeLogFile: true);
			}
			ProcessAlert(AlertType.UpdateResults, stringBuilder.ToString());
		}
		else
		{
			LogProfileMessage("");
			if (modList.Sum<(string, List<string>)>(((string AppId, List<string> ModIdList) m) => m.ModIdList.Count) > 0)
			{
				LogProfileMessage("The server and mods files are already up to date, no updates required.");
			}
			else
			{
				LogProfileMessage("The server files are already up to date, no updates required.");
			}
			string text5 = GetServerVersion(GetServerVersionFile()).ToString();
			LogProfileMessage("Server version: " + text5);
			_serverRunning = GetServerProcess() != null;
			LogProfileMessage("");
			if (Config.Default.AutoUpdate_OverrideServerStartup)
			{
				if (!_serverRunning)
				{
					LogProfileMessage("The auto-update override server startup option is enabled, server will not be started.");
				}
			}
			else
			{
				StartServer();
			}
		}
		if (ExitCode == 0)
		{
			LogProfileMessage("-----------------------");
			LogProfileMessage("Finished server update.");
			LogProfileMessage("-----------------------");
			ExitCode = 0;
		}
	}

	private void UpdateModCache()
	{
		List<(string, List<string>)> modList = GetModList();
		if (modList.Count == 0 || modList.Sum<(string, List<string>)>(((string AppId, List<string> ModIdList) m) => m.ModIdList.Count) == 0)
		{
			ExitCode = 0;
			return;
		}
		LogMessage("");
		LogMessage("----------------------------");
		LogMessage("Starting mod cache update...");
		LogMessage("----------------------------");
		LogMessage("Server Manager version: " + App.Instance.Version);
		int num = modList.Sum<(string, List<string>)>(((string AppId, List<string> ModIdList) m) => m.ModIdList.Count);
		LogMessage($"Downloading mod information for {num} mods from steam.");
		bool flag = Config.Default.ServerUpdate_ForceUpdateModsIfNoSteamInfo || string.IsNullOrWhiteSpace(SteamUtils.SteamWebApiKey);
		PublishedFileDetailsResponse publishedFileDetailsResponse = SteamUtils.GetSteamModDetails(modList.Select(m => (m.Item1, m.Item2)).ToList());
		if (publishedFileDetailsResponse == null)
		{
			if (!flag)
			{
				LogError("Mods cannot be updated, unable to download steam information.");
				LogMessage("If the mod update keeps failing try enabling the '" + _globalizer.GetResourceString("GlobalSettings_ForceUpdateModsIfNoSteamInfoLabel") + "' option in the settings window.");
				ExitCode = 2102;
				return;
			}
			LogMessage("Unable to download mod information from steam.");
			LogMessage("");
		}
		else
		{
			LogMessage($"Downloaded mod information for {num} mods from steam.");
			LogMessage("");
		}
		List<(string, List<string>)> list = new List<(string, List<string>)>();
		if (publishedFileDetailsResponse == null)
		{
			if (flag)
			{
				LogMessage("All mods will be updated - unable to download steam information and force mod update is TRUE.");
				list = modList;
				publishedFileDetailsResponse = new PublishedFileDetailsResponse();
			}
		}
		else if (Config.Default.ServerUpdate_ForceUpdateMods)
		{
			LogMessage("All mods will be updated - force mod update is TRUE.");
			list = modList;
		}
		else
		{
			LogMessage("Mods will be selectively updated - force mod update is FALSE.");
			foreach (var appMod in modList)
			{
				foreach (string modId in appMod.Item2)
				{
					PublishedFileDetail publishedFileDetail = publishedFileDetailsResponse.publishedfiledetails?.FirstOrDefault((PublishedFileDetail m) => m.publishedfileid.Equals(modId, StringComparison.OrdinalIgnoreCase));
					if (publishedFileDetail == null)
					{
						LogMessage("Mod " + modId + " will not be updated - unable to download steam information.");
						continue;
					}
					(string, List<string>) tuple = list.FirstOrDefault<(string, List<string>)>(((string AppId, List<string> ModIdList) m) => m.AppId.Equals(appMod.Item1, StringComparison.OrdinalIgnoreCase));
					if (publishedFileDetail.time_updated == 0)
					{
						LogMessage("Mod " + modId + " will be updated - mod is private.");
						var (text, list2) = tuple;
						if (text == null && list2 == null)
						{
							list.Add((appMod.Item1, new List<string> { modId }));
						}
						else
						{
							tuple.Item2.Add(modId);
						}
					}
					else if (publishedFileDetail.creator_app_id == null || publishedFileDetail.creator_app_id.Equals(appMod.Item1, StringComparison.OrdinalIgnoreCase))
					{
						string latestModCacheTimeFile = ModUtils.GetLatestModCacheTimeFile(modId, appMod.Item1);
						int time_updated = publishedFileDetail.time_updated;
						int modLatestTime = ModUtils.GetModLatestTime(latestModCacheTimeFile);
						if (time_updated > modLatestTime)
						{
							LogMessage("Mod " + modId + " will be updated - new version found.");
							var (text, list2) = tuple;
							if (text == null && list2 == null)
							{
								list.Add((appMod.Item1, new List<string> { modId }));
							}
							else
							{
								tuple.Item2.Add(modId);
							}
						}
						else if (modLatestTime == 0)
						{
							LogMessage("Mod " + modId + " will be updated - cache not versioned.");
							var (text, list2) = tuple;
							if (text == null && list2 == null)
							{
								list.Add((appMod.Item1, new List<string> { modId }));
							}
							else
							{
								tuple.Item2.Add(modId);
							}
						}
						else
						{
							LogMessage("Mod " + modId + " update skipped - cache contains the latest version.");
						}
					}
					else
					{
						LogMessage("Mod " + modId + " update skipped - mod does not belong to this application.");
					}
				}
			}
		}
		string steamCmdFile = SteamCmdUpdater.GetSteamCmdFile(Config.Default.DataDir);
		if (string.IsNullOrWhiteSpace(steamCmdFile) || !File.Exists(steamCmdFile))
		{
			LogError("SteamCMD could not be found. Expected location is " + steamCmdFile);
			ExitCode = 1006;
			return;
		}
		int num2 = list.Sum<(string, List<string>)>(((string AppId, List<string> ModIdList) m) => m.ModIdList.Count);
		int num3 = 0;
		foreach (var item in list)
		{
			for (int num4 = 0; num4 < item.Item2.Count; num4++)
			{
				string modId2 = item.Item2[num4];
				PublishedFileDetail publishedFileDetail2 = publishedFileDetailsResponse.publishedfiledetails?.FirstOrDefault((PublishedFileDetail m) => m.publishedfileid.Equals(modId2, StringComparison.OrdinalIgnoreCase));
				string latestModCacheTimeFile2 = ModUtils.GetLatestModCacheTimeFile(modId2, item.Item1);
				string modCachePath = ModUtils.GetModCachePath(modId2, item.Item1);
				bool downloadSuccessful = false;
				DataReceivedEventHandler dataReceivedEventHandler = delegate(object s, DataReceivedEventArgs e)
				{
					string obj = e.Data ?? string.Empty;
					LogMessage(obj);
					if (obj.StartsWith("Success."))
					{
						downloadSuccessful = true;
					}
				};
				num3++;
				LogMessage("");
				LogMessage($"Started mod cache update {num3} of {num2}");
				LogMessage(modId2 + " - " + (publishedFileDetail2?.title ?? "<unknown>"));
				int num5 = 0;
				while (true)
				{
					num5++;
					downloadSuccessful = !Config.Default.SteamCmdRedirectOutput;
					string empty = string.Empty;
					empty = ((!Config.Default.SteamCmd_UseAnonymousCredentials) ? SteamUtils.BuildSteamCmdArguments(false, Config.Default.SteamCmdInstallModArgsFormat, Config.Default.SteamCmd_Username, item.Item1, modId2) : SteamUtils.BuildSteamCmdArguments(false, Config.Default.SteamCmdInstallModArgsFormat, Config.Default.SteamCmd_AnonymousUsername, item.Item1, modId2));
					string dataDir = Config.Default.DataDir;
					List<int> exitStatusList = SteamUtils.GetExitStatusList(Config.Default.SteamCmdIgnoreExitStatusCodes);
					if (ServerUpdater.UpgradeModsAsync(steamCmdFile, empty, dataDir, null, null, exitStatusList, Config.Default.SteamCmdRedirectOutput ? dataReceivedEventHandler : null, CancellationToken.None, SteamCMDProcessWindowStyle).Result && downloadSuccessful)
					{
						break;
					}
					string text2 = "Mod " + modId2 + " cache update failed";
					if (Config.Default.AutoUpdate_RetryOnFail)
					{
						text2 += $" - attempt {num5}.";
					}
					LogError(text2);
					if (!Config.Default.AutoUpdate_RetryOnFail || num5 >= 10)
					{
						if (Config.Default.SteamCmdRedirectOutput)
						{
							LogMessage("Check steamcmd logs for more information why the mod cache update failed.\r\n");
							LogMessage("If the mod cache update keeps failing try disabling the '" + _globalizer.GetResourceString("GlobalSettings_SteamCmdRedirectOutputLabel") + "' option in the Server Manager settings window.");
						}
						ExitCode = 2101;
						return;
					}
					Task.Delay(5000).Wait();
				}
				if (Directory.Exists(modCachePath))
				{
					if (new DirectoryInfo(modCachePath).GetFiles("*.*", SearchOption.AllDirectories).Any((FileInfo file) => file.LastWriteTime >= _startTime))
					{
						LogMessage("***** New version downloaded. *****");
					}
					else
					{
						LogMessage("No new version.");
					}
					string text3 = publishedFileDetail2?.time_updated.ToString() ?? string.Empty;
					if (publishedFileDetail2 == null || publishedFileDetail2.time_updated <= 0)
					{
						text3 = ModUtils.GetSteamWorkshopLatestTime(ModUtils.GetSteamWorkshopFile(item.Item1), modId2).ToString();
					}
					File.WriteAllText(latestModCacheTimeFile2, text3);
					LogMessage("Mod " + modId2 + " cache version: " + text3);
				}
				else
				{
					LogMessage("Mod " + modId2 + " cache does not exist.");
				}
				LogMessage("Finished mod " + modId2 + " cache update.");
			}
		}
		LogMessage("---------------------------");
		LogMessage("Finished mod cache update.");
		LogMessage("---------------------------");
		LogMessage("");
		ExitCode = 0;
	}

	private void UpdateServerCache(string appIdServer, string branchName, string branchPassword)
	{
		LogBranchMessage(appIdServer, branchName, "-------------------------------");
		LogBranchMessage(appIdServer, branchName, "Starting server cache update...");
		LogBranchMessage(appIdServer, branchName, "-------------------------------");
		LogBranchMessage(appIdServer, branchName, "Server Manager version: " + App.Instance.Version);
		LogBranchMessage(appIdServer, branchName, "Server branch: " + GetBranchInfo(appIdServer, branchName));
		bool gotNewVersion = false;
		bool downloadSuccessful = false;
		string steamCmdFile = SteamCmdUpdater.GetSteamCmdFile(Config.Default.DataDir);
		if (string.IsNullOrWhiteSpace(steamCmdFile) || !File.Exists(steamCmdFile))
		{
			LogBranchError(appIdServer, branchName, "SteamCMD could not be found. Expected location is " + steamCmdFile);
			ExitCode = 1006;
			return;
		}
		DataReceivedEventHandler dataReceivedEventHandler = delegate(object s, DataReceivedEventArgs e)
		{
			string text3 = e.Data ?? string.Empty;
			LogBranchMessage(appIdServer, branchName, text3);
			if (!gotNewVersion && text3.Contains("downloading,"))
			{
				gotNewVersion = true;
			}
			if (text3.StartsWith("Success!"))
			{
				downloadSuccessful = true;
			}
		};
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrWhiteSpace(branchName))
		{
			stringBuilder.AppendFormat(Config.Default.SteamCmdInstallServerBetaNameArgsFormat, branchName);
			if (!string.IsNullOrWhiteSpace(branchPassword))
			{
				stringBuilder.Append(" ");
				stringBuilder.AppendFormat(Config.Default.SteamCmdInstallServerBetaPasswordArgsFormat, branchPassword);
			}
		}
		string serverCacheFolder = GetServerCacheFolder(appIdServer, branchName);
		LogBranchMessage(appIdServer, branchName, "Server update started.");
		int num = 0;
		while (true)
		{
			num++;
			downloadSuccessful = !Config.Default.SteamCmdRedirectOutput;
			gotNewVersion = false;
			bool autoUpdate_ValidateServerFiles = Config.Default.AutoUpdate_ValidateServerFiles;
			string steamCmdArgs = SteamUtils.BuildSteamCmdArguments(false, Config.Default.SteamCmdInstallServerArgsFormat, Config.Default.SteamCmd_AnonymousUsername, serverCacheFolder, appIdServer, stringBuilder.ToString(), autoUpdate_ValidateServerFiles ? "validate" : string.Empty);
			string dataDir = Config.Default.DataDir;
			List<int> exitStatusList = SteamUtils.GetExitStatusList(Config.Default.SteamCmdIgnoreExitStatusCodes);
			if (ServerUpdater.UpgradeServerAsync(steamCmdFile, steamCmdArgs, dataDir, null, null, serverCacheFolder, exitStatusList, Config.Default.SteamCmdRedirectOutput ? dataReceivedEventHandler : null, CancellationToken.None, SteamCMDProcessWindowStyle).Result && downloadSuccessful)
			{
				break;
			}
			string text = "Server cache update failed";
			if (Config.Default.AutoUpdate_RetryOnFail)
			{
				text += $" - attempt {num}.";
			}
			LogBranchError(appIdServer, branchName, text);
			if (!Config.Default.AutoUpdate_RetryOnFail || num >= 10)
			{
				if (Config.Default.SteamCmdRedirectOutput)
				{
					LogBranchMessage(appIdServer, branchName, "Check steamcmd logs for more information why the server cache update failed.\r\n");
					LogBranchMessage(appIdServer, branchName, "If the server cache update keeps failing try disabling the '" + _globalizer.GetResourceString("GlobalSettings_SteamCmdRedirectOutputLabel") + "' option in the server manager settings window.");
				}
				ExitCode = 2001;
				return;
			}
			Task.Delay(5000).Wait();
		}
		if (Directory.Exists(serverCacheFolder))
		{
			if (!Config.Default.SteamCmdRedirectOutput)
			{
				gotNewVersion = HasNewServerVersion(serverCacheFolder, _startTime);
			}
			if (gotNewVersion)
			{
				LogBranchMessage(appIdServer, branchName, "***** New version downloaded. *****");
				File.WriteAllText(GetServerCacheTimeFile(appIdServer, branchName), _startTime.ToString("o", CultureInfo.CurrentCulture));
			}
			else
			{
				LogBranchMessage(appIdServer, branchName, "No new version.");
			}
		}
		else
		{
			LogBranchMessage(appIdServer, branchName, "Server cache does not exist.");
		}
		string text2 = GetServerVersion(GetServerCacheVersionFile(appIdServer, branchName)).ToString();
		LogBranchMessage(appIdServer, branchName, "Server cache version: " + text2);
		LogBranchMessage(appIdServer, branchName, "-----------------------------");
		LogBranchMessage(appIdServer, branchName, "Finished server cache update.");
		LogBranchMessage(appIdServer, branchName, "-----------------------------");
		LogBranchMessage(appIdServer, branchName, "");
		ExitCode = 0;
	}

	public void CheckServerWorldFileExists(ServerProfileSnapshot profile)
	{
		if (profile == null || profile.SotFEnabled)
		{
			return;
		}
		ServerProfileSnapshot profile2 = _profile;
		try
		{
			_profile = profile;
			if (!Directory.Exists(GetServerSaveFolder()))
			{
				return;
			}
			string serverWorldFile = GetServerWorldFile();
			if (!File.Exists(serverWorldFile))
			{
				string text = Path.ChangeExtension(serverWorldFile, ".tmp");
				if (File.Exists(text))
				{
					File.Move(text, serverWorldFile);
					LogProfileMessage("Server save file restored from temporary file (.tmp).");
				}
			}
		}
		finally
		{
			_profile = profile2;
		}
	}

	public void CreateProfileBackupArchiveFile(ServerProfileSnapshot profile)
	{
		if (profile == null)
		{
			return;
		}
		ServerProfileSnapshot profile2 = _profile;
		try
		{
			_profile = profile;
			try
			{
				LogProfileMessage("");
				LogProfileMessage("Back up profile and config files started...");
				string profileBackupFolder = GetProfileBackupFolder(_profile);
				string path = $"{_startTime:yyyyMMdd_HHmmss}{Config.Default.BackupExtension}";
				string text = IOUtils.NormalizePath(Path.Combine(profileBackupFolder, path));
				string profileFile = GetProfileFile(_profile);
				string text2 = IOUtils.NormalizePath(Path.Combine(GetProfileServerConfigDir(_profile), Config.Default.ServerGameConfigFile));
				string text3 = IOUtils.NormalizePath(Path.Combine(GetProfileServerConfigDir(_profile), Config.Default.ServerGameUserSettingsConfigFile));
				string text4 = IOUtils.NormalizePath(Path.Combine(GetProfileSavedDir(_profile), Config.Default.ServerAdminFile));
				string text5 = IOUtils.NormalizePath(Path.Combine(GetProfileServerBinaryDir(_profile), Config.Default.ServerExclusiveFile));
				string text6 = IOUtils.NormalizePath(Path.Combine(GetProfileServerBinaryDir(_profile), Config.Default.ServerWhitelistFile));
				string launcherFile = GetLauncherFile();
				if (!Directory.Exists(profileBackupFolder))
				{
					Directory.CreateDirectory(profileBackupFolder);
				}
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				List<string> list = new List<string>();
				if (File.Exists(profileFile))
				{
					list.Add(profileFile);
				}
				if (File.Exists(text2))
				{
					list.Add(text2);
				}
				if (File.Exists(text3))
				{
					list.Add(text3);
				}
				if (File.Exists(launcherFile))
				{
					list.Add(launcherFile);
				}
				if (File.Exists(text4))
				{
					list.Add(text4);
				}
				if (File.Exists(text5))
				{
					list.Add(text5);
				}
				if (File.Exists(text6))
				{
					list.Add(text6);
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine($"Windows Platform: {Environment.OSVersion.Platform}");
				stringBuilder.AppendLine("Windows Version: " + Environment.OSVersion.VersionString);
				stringBuilder.AppendLine("Server Manager Version: " + App.Instance.Version);
				stringBuilder.AppendLine("Server Manager Key: " + Config.Default.ServerManagerCode);
				stringBuilder.AppendLine("Config Directory: " + Config.Default.ConfigDirectory);
				stringBuilder.AppendLine("Server Directory: " + _profile.InstallDirectory);
				stringBuilder.AppendLine("Profile Name: " + _profile.ProfileName);
				stringBuilder.AppendLine($"SotF Server: {_profile.SotFEnabled}");
				stringBuilder.AppendLine($"PGM Server: {_profile.PGM_Enabled}");
				stringBuilder.AppendLine($"Process: {ServerProcess}");
				ZipUtils.ZipFiles(text, list, stringBuilder.ToString(), preserveDirHierarchy: false);
				LogProfileMessage("Backup file created - " + text);
			}
			catch (Exception ex)
			{
				LogProfileError("Error backing up profile and config files.\r\n" + ex.Message, includeProgressCallback: false);
			}
			finally
			{
				LogProfileMessage("Back up profile and config files finished.");
			}
			if (!DeleteOldBackupFiles)
			{
				return;
			}
			try
			{
				int autoBackup_DeleteInterval = Config.Default.AutoBackup_DeleteInterval;
				LogProfileMessage("");
				LogProfileMessage("Delete old profile backup files started...");
				string profileBackupFolder2 = GetProfileBackupFolder(_profile);
				if (Directory.Exists(profileBackupFolder2))
				{
					string searchPattern = "*" + Config.Default.BackupExtension;
					DateTime backupDateFilter = DateTime.Now.AddDays(-autoBackup_DeleteInterval);
					foreach (FileInfo item in from f in new DirectoryInfo(profileBackupFolder2).GetFiles(searchPattern)
						where f.LastWriteTime < backupDateFilter
						select f)
					{
						try
						{
							LogProfileMessage($"{item.Name} was deleted, last updated {item.CreationTime}.");
							item.Delete();
						}
						catch
						{
						}
					}
				}
			}
			catch (Exception ex2)
			{
				LogProfileError("Error deleting old profile backup files.\r\n" + ex2.Message, includeProgressCallback: false);
			}
			finally
			{
				LogProfileMessage("Delete old profile backup files finished.");
			}
			try
			{
				string profileBackupFolder3 = GetProfileBackupFolder(_profile);
				if (Directory.Exists(profileBackupFolder3))
				{
					DirectoryInfo[] directories = new DirectoryInfo(profileBackupFolder3).GetDirectories();
					for (int num = 0; num < directories.Length; num++)
					{
						directories[num].Delete(recursive: true);
					}
				}
			}
			catch
			{
			}
		}
		finally
		{
			_profile = profile2;
		}
	}

	public void CreateServerBackupArchiveFile(StringBuilder emailMessage, ServerProfileSnapshot profile)
	{
		if (profile == null || profile.SotFEnabled)
		{
			return;
		}
		ServerProfileSnapshot profile2 = _profile;
		try
		{
			_profile = profile;
			LogProfileMessage("");
			string serverSaveFolder = GetServerSaveFolder();
			if (Directory.Exists(serverSaveFolder))
			{
				string serverWorldFile = GetServerWorldFile();
				if (File.Exists(serverWorldFile))
				{
					try
					{
						LogProfileMessage("Back up world files started...");
						string fileName = Path.GetFileName(serverWorldFile);
						string serverBackupFolder = GetServerBackupFolder(_profile);
						string profileMapFileName = ServerProfile.GetProfileMapFileName(_profile.ServerMap, _profile.PGM_Enabled, _profile.PGM_Name);
						string path = $"{profileMapFileName}_{_startTime:yyyyMMdd_HHmmss}{Config.Default.BackupExtension}";
						string text = IOUtils.NormalizePath(Path.Combine(serverBackupFolder, path));
						LogProfileMessage($"{fileName} last write time: {File.GetLastWriteTime(serverWorldFile):yyyy-MM-dd HH:mm:ss}");
						if (!Directory.Exists(serverBackupFolder))
						{
							Directory.CreateDirectory(serverBackupFolder);
						}
						if (File.Exists(text))
						{
							File.Delete(text);
						}
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.AppendLine($"Windows Platform: {Environment.OSVersion.Platform}");
						stringBuilder.AppendLine("Windows Version: " + Environment.OSVersion.VersionString);
						stringBuilder.AppendLine("Server Manager Version: " + App.Instance.Version);
						stringBuilder.AppendLine("Server Manager Key: " + Config.Default.ServerManagerCode);
						stringBuilder.AppendLine("Config Directory: " + Config.Default.ConfigDirectory);
						stringBuilder.AppendLine("Server Directory: " + _profile.InstallDirectory);
						stringBuilder.AppendLine("Profile Name: " + _profile.ProfileName);
						stringBuilder.AppendLine($"SotF Server: {_profile.SotFEnabled}");
						stringBuilder.AppendLine($"PGM Server: {_profile.PGM_Enabled}");
						stringBuilder.AppendLine($"Process: {ServerProcess}");
						DirectoryInfo directoryInfo = new DirectoryInfo(serverSaveFolder);
						string empty = string.Empty;
						Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>> { 
						{
							empty,
							new List<string> { serverWorldFile }
						} };
						string searchPattern = "*" + Config.Default.PlayerFileExtension;
						FileInfo[] files = directoryInfo.GetFiles(searchPattern, SearchOption.TopDirectoryOnly);
						foreach (FileInfo fileInfo in files)
						{
							dictionary[empty].Add(fileInfo.FullName);
						}
						string searchPattern2 = "*" + Config.Default.TribeFileExtension;
						files = directoryInfo.GetFiles(searchPattern2, SearchOption.TopDirectoryOnly);
						foreach (FileInfo fileInfo2 in files)
						{
							dictionary[empty].Add(fileInfo2.FullName);
						}
						string searchPattern3 = "*" + Config.Default.TributeTribeFileExtension;
						files = directoryInfo.GetFiles(searchPattern3, SearchOption.TopDirectoryOnly);
						foreach (FileInfo fileInfo3 in files)
						{
							dictionary[empty].Add(fileInfo3.FullName);
						}
						if (Config.Default.AutoBackup_IncludeSaveGamesFolder)
						{
							string serverSaveGamesFolder = GetServerSaveGamesFolder();
							if (Directory.Exists(serverSaveGamesFolder))
							{
								DirectoryInfo directoryInfo2 = new DirectoryInfo(serverSaveGamesFolder);
								string searchPattern4 = "*";
								files = directoryInfo2.GetFiles(searchPattern4, SearchOption.AllDirectories);
								foreach (FileInfo fileInfo4 in files)
								{
									empty = fileInfo4.DirectoryName.Replace(serverSaveGamesFolder, Config.Default.SaveGamesRelativePath);
									if (dictionary.ContainsKey(empty))
									{
										dictionary[empty].Add(fileInfo4.FullName);
										continue;
									}
									dictionary.Add(empty, new List<string> { fileInfo4.FullName });
								}
							}
						}
						ZipUtils.ZipFiles(text, dictionary, stringBuilder.ToString());
						LogProfileMessage("Backed up world files - " + serverSaveFolder);
						LogProfileMessage("Backup file created - " + text);
						emailMessage?.AppendLine();
						emailMessage?.AppendLine("Backed up world files.");
						emailMessage?.AppendLine(serverSaveFolder);
						emailMessage?.AppendLine();
						emailMessage?.AppendLine("Backup file created.");
						emailMessage?.AppendLine(text);
					}
					catch (Exception ex)
					{
						LogProfileError("Error backing up world files.\r\n" + ex.Message, includeProgressCallback: false);
						emailMessage?.AppendLine();
						emailMessage?.AppendLine("Error backing up world files.");
						emailMessage?.AppendLine(ex.Message);
					}
					finally
					{
						LogProfileMessage("Back up world files finished.");
					}
				}
				else
				{
					LogProfileMessage("Server save file does not exist or could not be found '" + serverWorldFile + "'.");
					LogProfileMessage("Backup not performed.");
					emailMessage?.AppendLine();
					emailMessage?.AppendLine("Server save file does not exist or could not be found.");
					emailMessage?.AppendLine(serverWorldFile);
					emailMessage?.AppendLine();
					emailMessage?.AppendLine("Backup not performed.");
				}
			}
			else
			{
				LogProfileMessage("Server save folder does not exist or could not be found '" + serverSaveFolder + "'.");
				LogProfileMessage("Backup not performed.");
				emailMessage?.AppendLine();
				emailMessage?.AppendLine("Server save folder does not exist or could not be found.");
				emailMessage?.AppendLine(serverSaveFolder);
				emailMessage?.AppendLine();
				emailMessage?.AppendLine("Backup not performed.");
			}
			if (!DeleteOldBackupFiles)
			{
				return;
			}
			try
			{
				int autoBackup_DeleteInterval = Config.Default.AutoBackup_DeleteInterval;
				LogProfileMessage("");
				LogProfileMessage("Delete old server backup files started...");
				string serverBackupFolder2 = GetServerBackupFolder(_profile);
				if (!Directory.Exists(serverBackupFolder2))
				{
					return;
				}
				string searchPattern5 = ServerProfile.GetProfileMapFileName(_profile.ServerMap, _profile.PGM_Enabled, _profile.PGM_Name) + "_*" + Config.Default.BackupExtension;
				DateTime backupDateFilter = DateTime.Now.AddDays(-autoBackup_DeleteInterval);
				foreach (FileInfo item in from f in new DirectoryInfo(serverBackupFolder2).GetFiles(searchPattern5)
					where f.LastWriteTime < backupDateFilter
					select f)
				{
					try
					{
						LogProfileMessage($"{item.Name} was deleted, last updated {item.CreationTime}.");
						item.Delete();
					}
					catch
					{
					}
				}
			}
			catch (Exception ex2)
			{
				LogProfileError("Error deleting old server backup files.\r\n" + ex2.Message, includeProgressCallback: false);
			}
			finally
			{
				LogProfileMessage("Delete old server backup files finished.");
			}
		}
		finally
		{
			_profile = profile2;
		}
	}

	public static void DirectoryCopy(string sourceFolder, string destinationFolder, bool copySubFolders, bool useSmartCopy, ProgressDelegate progressCallback)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(sourceFolder);
		if (!directoryInfo.Exists)
		{
			return;
		}
		if (!Directory.Exists(destinationFolder))
		{
			Directory.CreateDirectory(destinationFolder);
		}
		if (copySubFolders)
		{
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			foreach (DirectoryInfo directoryInfo2 in directories)
			{
				string destinationFolder2 = Path.Combine(destinationFolder, directoryInfo2.Name);
				DirectoryCopy(directoryInfo2.FullName, destinationFolder2, copySubFolders, useSmartCopy, progressCallback);
			}
		}
		progressCallback?.Invoke(0, directoryInfo.FullName);
		FileInfo[] files = directoryInfo.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			if (!fileInfo.Exists)
			{
				continue;
			}
			FileInfo fileInfo2 = new FileInfo(Path.Combine(destinationFolder, fileInfo.Name));
			if (useSmartCopy && fileInfo2.Exists && fileInfo2.LastWriteTime >= fileInfo.LastWriteTime && fileInfo2.Length == fileInfo.Length)
			{
				continue;
			}
			while (true)
			{
				int num = 0;
				try
				{
					fileInfo.CopyTo(fileInfo2.FullName, overwrite: true);
				}
				catch (IOException)
				{
					num++;
					if (num >= 3)
					{
						throw;
					}
					Task.Delay(5000).Wait();
					continue;
				}
				break;
			}
		}
	}

	public static string GetBranchInfo(string appIdServer, string branchName)
	{
		string text = (string.IsNullOrWhiteSpace(branchName) ? Config.Default.DefaultServerBranchName : branchName);
		if (!string.IsNullOrWhiteSpace(appIdServer) && !appIdServer.Equals(Config.Default.AppIdServer, StringComparison.OrdinalIgnoreCase))
		{
			text = text + "_" + appIdServer;
		}
		return text;
	}

	private string GetLauncherFile()
	{
		return IOUtils.NormalizePath(Path.Combine(GetProfileServerConfigDir(_profile), Config.Default.LauncherFile));
	}

	private static string GetLogFolder(string logType)
	{
		return IOUtils.NormalizePath(Path.Combine(App.GetLogFolder(), logType));
	}

	private static Logger GetLogger(string logFilePath, string logType, string logName)
	{
		return GetLogger(logFilePath, logType, logName ?? string.Empty, LogLevel.Info, LogLevel.Fatal);
	}

	private static Logger GetLogger(string logFilePath, string logType, string logName, LogLevel minLevel, LogLevel maxLevel)
	{
		if (string.IsNullOrWhiteSpace(logFilePath) || string.IsNullOrWhiteSpace(logType) || string.IsNullOrWhiteSpace(logName))
		{
			return null;
		}
		string text = (logType + "_" + logName).Replace(" ", "_");
		if (LogManager.Configuration.FindTargetByName(text) == null)
		{
			FileTarget target = new FileTarget(text)
			{
				FileName = Path.Combine(logFilePath, logName + ".log"),
				Layout = "${time} [${level:uppercase=true}] ${message}",
				ArchiveFileName = Path.Combine(logFilePath, logName + ".{#}.log"),
				ArchiveNumbering = ArchiveNumberingMode.DateAndSequence,
				ArchiveEvery = FileArchivePeriod.Day,
				ArchiveDateFormat = "yyyyMMdd",
				ArchiveOldFileOnStartup = true,
				MaxArchiveFiles = Config.Default.LoggingMaxArchiveFiles,
				MaxArchiveDays = Config.Default.LoggingMaxArchiveDays,
				CreateDirs = true
			};
			LogManager.Configuration.AddTarget(text, target);
			LoggingRule item = new LoggingRule(text, minLevel, maxLevel, target);
			LogManager.Configuration.LoggingRules.Add(item);
			LogManager.ReconfigExistingLoggers();
		}
		return LogManager.GetLogger(text);
	}

	private List<(string AppId, List<string> ModIdList)> GetModList()
	{
		List<(string, List<string>)> list = new List<(string, List<string>)>();
		if (Config.Default.ServerUpdate_UpdateModsWhenUpdatingServer)
		{
			if (_profile == null)
			{
				foreach (ServerProfileSnapshot profile in _profiles.Keys)
				{
					if (profile.EnableAutoUpdate)
					{
						List<string> list2 = new List<string>();
						if (!string.IsNullOrWhiteSpace(profile.ServerMapModId))
						{
							list2.Add(profile.ServerMapModId);
						}
						if (!string.IsNullOrWhiteSpace(profile.TotalConversionModId))
						{
							list2.Add(profile.TotalConversionModId);
						}
						list2.AddRange(profile.ServerModIds);
						(string, List<string>) tuple = list.FirstOrDefault<(string, List<string>)>(((string AppId, List<string> ModIdList) m) => m.AppId.Equals(profile.AppId, StringComparison.OrdinalIgnoreCase));
						var (text, list3) = tuple;
						if (text == null && list3 == null)
						{
							list.Add((profile.AppId, list2));
						}
						else
						{
							tuple.Item2.AddRange(list2);
						}
					}
				}
			}
			else
			{
				List<string> list4 = new List<string>();
				if (!string.IsNullOrWhiteSpace(_profile.ServerMapModId))
				{
					list4.Add(_profile.ServerMapModId);
				}
				if (!string.IsNullOrWhiteSpace(_profile.TotalConversionModId))
				{
					list4.Add(_profile.TotalConversionModId);
				}
				list4.AddRange(_profile.ServerModIds);
				list.Add((_profile.AppId, list4));
			}
		}
		for (int num = 0; num < list.Count; num++)
		{
			List<string> collection = ModUtils.ValidateModList(list[num].Item2);
			list[num].Item2.Clear();
			list[num].Item2.AddRange(collection);
		}
		return list;
	}

	public static string GetMutexName(string directory)
	{
		using MD5 mD = MD5.Create();
		StringBuilder stringBuilder = new StringBuilder();
		byte[] bytes = Encoding.UTF8.GetBytes(directory ?? Assembly.GetExecutingAssembly().Location);
		byte[] array = mD.ComputeHash(bytes);
		foreach (byte b in array)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	private static string GetProfileBackupFolder(ServerProfileSnapshot profile)
	{
		if (string.IsNullOrWhiteSpace(Config.Default.BackupPath))
		{
			return IOUtils.NormalizePath(Path.Combine(Config.Default.ConfigDirectory, Config.Default.BackupDir, profile.ProfileId.ToLower()));
		}
		return IOUtils.NormalizePath(Path.Combine(Config.Default.BackupPath, Config.Default.ProfilesDir, profile.ProfileId.ToLower()));
	}

	private static string GetProfileFile(ServerProfileSnapshot profile)
	{
		return IOUtils.NormalizePath(Path.Combine(Config.Default.ConfigDirectory, profile.ProfileId.ToLower() + Config.Default.ProfileExtension));
	}

	private string GetProfileLogFolder(string profileId, string logType)
	{
		return IOUtils.NormalizePath(Path.Combine(App.GetProfileLogFolder(profileId), logType));
	}

	public static string GetProfileServerConfigDir(ServerProfile profile)
	{
		return Path.Combine(profile.InstallDirectory, Config.Default.ServerConfigRelativePath);
	}

	public static string GetProfileServerConfigDir(ServerProfileSnapshot profile)
	{
		return Path.Combine(profile.InstallDirectory, Config.Default.ServerConfigRelativePath);
	}

	public static string GetProfileSavedDir(ServerProfileSnapshot profile)
	{
		return Path.Combine(profile.InstallDirectory, Config.Default.SavedRelativePath);
	}

	public static string GetProfileServerBinaryDir(ServerProfileSnapshot profile)
	{
		return Path.Combine(profile.InstallDirectory, Config.Default.ServerBinaryRelativePath);
	}

	private static string GetRconMessageCommand(string commandValue)
	{
		if (commandValue.ToLower() == "global")
		{
			return "serverchat";
		}
		return commandValue.ToLower();
	}

	public static string GetServerBackupFolder(ServerProfile profile)
	{
		if (string.IsNullOrWhiteSpace(Config.Default.BackupPath))
		{
			return IOUtils.NormalizePath(Path.Combine(Config.Default.DataDir, Config.Default.ServersInstallDir, Config.Default.BackupDir, profile.ProfileID.ToLower()));
		}
		return IOUtils.NormalizePath(Path.Combine(Config.Default.BackupPath, Config.Default.ServersInstallDir, profile.ProfileID.ToLower()));
	}

	public static string GetServerBackupFolder(ServerProfileSnapshot profile)
	{
		if (string.IsNullOrWhiteSpace(Config.Default.BackupPath))
		{
			return IOUtils.NormalizePath(Path.Combine(Config.Default.DataDir, Config.Default.ServersInstallDir, Config.Default.BackupDir, profile.ProfileId.ToLower()));
		}
		return IOUtils.NormalizePath(Path.Combine(Config.Default.BackupPath, Config.Default.ServersInstallDir, profile.ProfileId.ToLower()));
	}

	public static string GetServerCacheFolder(string appIdServer, string branchName)
	{
		string text = GetBranchInfo(appIdServer, branchName) ?? "unknown";
		return IOUtils.NormalizePath(Path.Combine(Config.Default.AutoUpdate_CacheDir, Config.Default.ServerBranchFolderPrefix + text));
	}

	private static string GetServerCacheTimeFile(string appIdServer, string branchName)
	{
		return IOUtils.NormalizePath(Path.Combine(GetServerCacheFolder(appIdServer, branchName), Config.Default.LastUpdatedTimeFile));
	}

	private static string GetServerCacheVersionFile(string appIdServer, string branchName)
	{
		return IOUtils.NormalizePath(Path.Combine(GetServerCacheFolder(appIdServer, branchName), Config.Default.VersionFile));
	}

	private string GetServerExecutableFile()
	{
		return IOUtils.NormalizePath(Path.Combine(_profile.InstallDirectory, Config.Default.ServerBinaryRelativePath, Config.Default.ServerExe));
	}

	private DateTime GetServerLatestTime(string timeFile)
	{
		try
		{
			if (!File.Exists(timeFile))
			{
				return DateTime.MinValue;
			}
			return DateTime.Parse(File.ReadAllText(timeFile), CultureInfo.CurrentCulture, DateTimeStyles.RoundtripKind);
		}
		catch
		{
			return DateTime.MinValue;
		}
	}

	private Process GetServerProcess()
	{
		string serverExecutableFile = GetServerExecutableFile();
		Process[] processesByName = Process.GetProcessesByName(Config.Default.ServerProcessName);
		Process result = null;
		Process[] array = processesByName;
		foreach (Process process in array)
		{
			string mainModuleFilepath = ProcessUtils.GetMainModuleFilepath(process.Id);
			if (string.Equals(serverExecutableFile, mainModuleFilepath, StringComparison.OrdinalIgnoreCase))
			{
				result = process;
				break;
			}
		}
		return result;
	}

	private string GetServerTimeFile()
	{
		return IOUtils.NormalizePath(Path.Combine(_profile.InstallDirectory, Config.Default.LastUpdatedTimeFile));
	}

	private string GetServerSaveFolder()
	{
		return IOUtils.NormalizePath(ServerProfile.GetProfileSavePath(_profile.InstallDirectory, _profile.AltSaveDirectoryName, _profile.PGM_Enabled, _profile.PGM_Name));
	}

	private string GetServerSaveGamesFolder()
	{
		return IOUtils.NormalizePath(ServerProfile.GetProfileSaveGamesPath(_profile.InstallDirectory));
	}

	private string GetServerVersionFile()
	{
		return IOUtils.NormalizePath(Path.Combine(_profile.InstallDirectory, Config.Default.VersionFile));
	}

	public static Version GetServerVersion(string versionFile)
	{
		if (!string.IsNullOrWhiteSpace(versionFile) && File.Exists(versionFile))
		{
			try
			{
				string text = File.ReadAllText(versionFile);
				if (!string.IsNullOrWhiteSpace(text))
				{
					string text2 = text.ToString();
					if (text2.IndexOf('.') == -1)
					{
						text2 += ".0";
					}
					if (Version.TryParse(text2, out var result))
					{
						return result;
					}
				}
			}
			catch (Exception)
			{
			}
		}
		return new Version(0, 0);
	}

	private string GetServerWorldFile()
	{
		string serverSaveFolder = GetServerSaveFolder();
		string profileMapFileName = ServerProfile.GetProfileMapFileName(_profile.ServerMap, _profile.PGM_Enabled, _profile.PGM_Name);
		return IOUtils.NormalizePath(Path.Combine(serverSaveFolder, profileMapFileName + Config.Default.MapExtension));
	}

	private int GetShutdownCheckInterval(int minutesLeft)
	{
		if (minutesLeft >= 30)
		{
			return 30;
		}
		if (minutesLeft >= 15)
		{
			return 15;
		}
		if (minutesLeft >= 5)
		{
			return 5;
		}
		return 1;
	}

	public static bool HasNewServerVersion(string directory, DateTime checkTime)
	{
		if (string.IsNullOrWhiteSpace(directory) || !Directory.Exists(directory))
		{
			return false;
		}
		bool flag = new DirectoryInfo(directory).GetFiles("*.*", SearchOption.TopDirectoryOnly).Any((FileInfo file) => file.LastWriteTime >= checkTime);
		if (!flag)
		{
			DirectoryInfo[] directories = new DirectoryInfo(directory).GetDirectories();
			foreach (DirectoryInfo directoryInfo in directories)
			{
				if (!directoryInfo.Name.Equals("steamapps", StringComparison.OrdinalIgnoreCase))
				{
					flag = directoryInfo.GetFiles("*.*", SearchOption.AllDirectories).Any((FileInfo file) => file.LastWriteTime >= checkTime);
					if (flag)
					{
						break;
					}
				}
			}
		}
		return flag;
	}

	private static void LoadProfiles()
	{
		if (_profiles != null)
		{
			_profiles.Clear();
			_profiles = null;
		}
		Dictionary<ServerProfileSnapshot, ServerProfile> dictionary = new Dictionary<ServerProfileSnapshot, ServerProfile>();
		ServerRuntime.EnableUpdateModStatus = false;
		ServerProfile.EnableServerFilesWatcher = false;
		foreach (string item in Directory.EnumerateFiles(Config.Default.ConfigDirectory, "*" + Config.Default.ProfileExtension))
		{
			try
			{
				ServerProfile serverProfile = ServerProfile.LoadFromProfileFileBasic(item, null);
				dictionary.Add(ServerProfileSnapshot.Create(serverProfile), serverProfile);
			}
			catch (Exception ex)
			{
				LogMessage("The profile at " + item + " failed to load.\r\n" + ex.Message + "\r\n" + ex.StackTrace);
			}
		}
		_profiles = dictionary.OrderBy((KeyValuePair<ServerProfileSnapshot, ServerProfile> p) => p.Value?.SortKey).ToDictionary((KeyValuePair<ServerProfileSnapshot, ServerProfile> i) => i.Key, (KeyValuePair<ServerProfileSnapshot, ServerProfile> v) => v.Value);
	}

	private static void LogError(string error)
	{
		if (!string.IsNullOrWhiteSpace(error))
		{
			_loggerManager?.Error(error);
		}
	}

	private static void LogMessage(string message)
	{
		message = message ?? string.Empty;
		_loggerManager?.Info(message);
	}

	private void LogBranchError(string appIdServer, string branchName, string error, bool includeProgressCallback = true)
	{
		if (!string.IsNullOrWhiteSpace(error))
		{
			_loggerBranch?.Error(error);
			if (includeProgressCallback)
			{
				ProgressCallback?.Invoke(0, "[ERROR] " + error);
			}
			GetBranchInfo(appIdServer, branchName);
		}
	}

	private void LogBranchMessage(string appIdServer, string branchName, string message, bool includeProgressCallback = true)
	{
		message = message ?? string.Empty;
		_loggerBranch?.Info(message);
		if (includeProgressCallback)
		{
			ProgressCallback?.Invoke(0, message ?? "");
		}
		GetBranchInfo(appIdServer, branchName);
	}

	private void LogProfileDebug(string message, bool includeProgressCallback = true)
	{
		message = message ?? string.Empty;
		_loggerProfile?.Debug(message);
		if (includeProgressCallback)
		{
			ProgressCallback?.Invoke(0, message ?? "");
		}
	}

	private void LogProfileError(string error, bool includeProgressCallback = true)
	{
		if (!string.IsNullOrWhiteSpace(error))
		{
			_loggerProfile?.Error(error);
			if (includeProgressCallback)
			{
				ProgressCallback?.Invoke(0, "[ERROR] " + error);
			}
		}
	}

	private void LogProfileMessage(string message, bool includeProgressCallback = true)
	{
		message = message ?? string.Empty;
		_loggerProfile?.Info(message);
		if (includeProgressCallback)
		{
			ProgressCallback?.Invoke(0, message ?? "");
		}
	}

	private void ProcessAlert(AlertType alertType, string alertMessage)
	{
		if (_pluginHelper != null && SendAlerts && !string.IsNullOrWhiteSpace(alertMessage) && _pluginHelper.ProcessAlert(alertType, _profile?.ProfileName ?? string.Empty, alertMessage))
		{
			LogProfileMessage($"Alert message sent - {alertType}: {alertMessage}", includeProgressCallback: false);
		}
	}

	private bool SendCommand(string command, CancellationToken token)
	{
		if (_profile == null || !_profile.RCONEnabled)
		{
			return false;
		}
		if (string.IsNullOrWhiteSpace(command))
		{
			return false;
		}
		int num = 3;
		try
		{
			while (num > 0 && !token.IsCancellationRequested)
			{
				SetupRconConsole();
				LogProfileMessage("RCON> " + command);
				if (_rconConsole == null)
				{
					LogProfileError("RCON connection could not be created.", includeProgressCallback: false);
				}
				else
				{
					try
					{
						_rconConsole.SendCommand(command);
						return true;
					}
					catch (Exception ex)
					{
						LogProfileError(ex.Message, includeProgressCallback: false);
						LogProfileError(ex.StackTrace, includeProgressCallback: false);
					}
				}
				num--;
				Task.Delay(10000).Wait();
			}
		}
		finally
		{
			CloseRconConsole();
		}
		return false;
	}

	private bool SendMessage(string message, CancellationToken token)
	{
		if (!SendShutdownMessages)
		{
			return false;
		}
		return SendMessage(Config.Default.RCON_MessageCommand, message, token);
	}

	private bool SendMessage(string mode, string message, CancellationToken token)
	{
		if (string.IsNullOrWhiteSpace(message))
		{
			return false;
		}
		bool flag = SendCommand(GetRconMessageCommand(mode) + " " + message, token);
		if (flag)
		{
			try
			{
				Task.Delay(Config.Default.SendMessageDelay, token).Wait(token);
			}
			catch
			{
			}
		}
		return flag;
	}

	private void SendEmail(string subject, string body, bool includeLogFile, bool isBodyHtml = false)
	{
		if (!SendEmails)
		{
			return;
		}
		try
		{
			EmailUtil obj = new EmailUtil
			{
				EnableSsl = Config.Default.Email_UseSSL,
				MailServer = Config.Default.Email_Host,
				Port = Config.Default.Email_Port,
				UseDefaultCredentials = Config.Default.Email_UseDetaultCredentials,
				Credentials = (Config.Default.Email_UseDetaultCredentials ? null : new NetworkCredential(Config.Default.Email_Username, Config.Default.Email_Password))
			};
			StringBuilder stringBuilder = new StringBuilder(body);
			Attachment attachment = null;
			if (includeLogFile && _loggerProfile != null)
			{
				string text = ((LogManager.Configuration.FindTargetByName(_loggerProfile.Name) as FileTarget)?.FileName as SimpleLayout)?.Text ?? string.Empty;
				if (!string.IsNullOrWhiteSpace(text) && File.Exists(text))
				{
					attachment = new Attachment(text);
				}
			}
			obj.SendEmail(Config.Default.Email_From, Config.Default.Email_To?.Split(','), subject, stringBuilder.ToString(), isBodyHtml, new Attachment[1] { attachment });
			LogProfileMessage("Email Sent - " + subject + "\r\n" + body);
		}
		catch (Exception ex)
		{
			LogProfileError("Unable to send email.\r\n" + ex.Message, includeProgressCallback: false);
		}
	}

	private void CloseRconConsole()
	{
		if (_rconConsole != null)
		{
			LogProfileMessage($"Closing RCON connection to server ({_profile.ServerIPAddress}:{_profile.RCONPort}).", includeProgressCallback: false);
			_rconConsole.Dispose();
			_rconConsole = null;
			Task.Delay(1000).Wait();
		}
	}

	private void SetupRconConsole()
	{
		CloseRconConsole();
		if (_profile == null || !_profile.RCONEnabled)
		{
			return;
		}
		try
		{
			LogProfileMessage("");
			LogProfileMessage($"Creating RCON connection to server ({_profile.ServerIPAddress}:{_profile.RCONPort}).", includeProgressCallback: false);
			IPEndPoint endPoint = new IPEndPoint(_profile.ServerIPAddress, _profile.RCONPort);
			QueryMaster.Server serverInstance = ServerQuery.GetServerInstance(EngineType.Source, endPoint, false, 30000, 30000);
			if (serverInstance == null)
			{
				LogProfileDebug("FAILED: SetupRconConsole - ServerQuery could not be created.", includeProgressCallback: false);
				return;
			}
			LogProfileDebug("SUCCESS: SetupRconConsole - ServerQuery was created.", includeProgressCallback: false);
			Task.Delay(1000).Wait();
			LogProfileMessage($"Opening RCON connection to server ({_profile.ServerIPAddress}:{_profile.RCONPort}).", includeProgressCallback: false);
			_rconConsole = serverInstance.GetControl(_profile.RCONPassword);
			if (_rconConsole == null)
			{
				LogProfileDebug("FAILED: SetupRconConsole - RconConsole could not be created (" + _profile.RCONPassword + ").", includeProgressCallback: false);
			}
			else
			{
				LogProfileDebug("SUCCESS: SetupRconConsole - RconConsole was created (" + _profile.RCONPassword + ").", includeProgressCallback: false);
			}
		}
		catch (Exception ex)
		{
			LogProfileDebug("ERROR: SetupRconConsole\r\n" + ex.Message, includeProgressCallback: false);
			LogProfileDebug("ERROR: SetupRconConsole\r\n" + ex.StackTrace, includeProgressCallback: false);
		}
	}

	public int PerformProfileBackup(ServerProfileSnapshot profile, CancellationToken cancellationToken)
	{
		_profile = profile;
		if (_profile == null || _profile.SotFEnabled)
		{
			return 0;
		}
		ExitCode = 0;
		Mutex mutex = null;
		bool createdNew = false;
		if (OutputLogs)
		{
			_loggerProfile = GetLogger(GetProfileLogFolder(profile.ProfileId, "#AutoBackupLogs"), "#AutoBackupLogs_" + profile.ProfileId, "Backup");
		}
		try
		{
			string mutexName = GetMutexName(_profile.InstallDirectory);
			LogProfileMessage("Attempting to establish a lock on the server (" + mutexName + ")");
			mutex = new Mutex(initiallyOwned: true, mutexName, out createdNew);
			if (!createdNew)
			{
				TimeSpan timeSpan = new TimeSpan(0, 5, 0);
				LogProfileMessage($"Could not lock server, waiting for server to unlock - timeout set to {timeSpan}.");
				createdNew = mutex.WaitOne(timeSpan);
			}
			if (createdNew)
			{
				LogProfileMessage("Server lock established.\r\n");
				BackupServer(cancellationToken);
				if (ExitCode != 0)
				{
					if (Config.Default.EmailNotify_AutoBackup)
					{
						SendEmail(_profile.ProfileName + " server backup", Config.Default.Alert_BackupProcessError, includeLogFile: true);
					}
					ProcessAlert(AlertType.Error, Config.Default.Alert_BackupProcessError);
				}
			}
			else
			{
				ExitCode = 1011;
				LogProfileMessage("Cancelled server backup process, could not lock server.");
			}
		}
		catch (Exception ex)
		{
			LogProfileError(ex.Message);
			if (ex.InnerException != null)
			{
				LogProfileMessage("InnerException - " + ex.InnerException.Message);
			}
			LogProfileMessage("StackTrace\r\n" + ex.StackTrace);
			if (Config.Default.EmailNotify_AutoBackup)
			{
				SendEmail(_profile.ProfileName + " server update", Config.Default.Alert_BackupProcessError, includeLogFile: true);
			}
			ProcessAlert(AlertType.Error, Config.Default.Alert_BackupProcessError);
			ExitCode = 992;
		}
		finally
		{
			if (mutex != null && createdNew)
			{
				mutex.ReleaseMutex();
				mutex.Dispose();
			}
		}
		ServerStatusChangeCallback?.Invoke(ServerStatus.Unknown);
		LogProfileMessage("");
		LogProfileMessage($"Exitcode = {ExitCode}");
		return ExitCode;
	}

	public int PerformProfileShutdown(ServerProfileSnapshot profile, bool performRestart, ServerUpdateType updateType, bool checkGracePeriod, bool steamCmdRemoveQuit, CancellationToken cancellationToken)
	{
		_profile = profile;
		if (_profile == null)
		{
			return 0;
		}
		ExitCode = 0;
		Mutex mutex = null;
		bool createdNew = false;
		if (OutputLogs)
		{
			_loggerProfile = GetLogger(GetProfileLogFolder(profile.ProfileId, "#AutoShutdownLogs"), "#AutoShutdownLogs_" + profile.ProfileId, "Shutdown");
		}
		try
		{
			if (performRestart && checkGracePeriod && Config.Default.AutoRestart_EnabledGracePeriod && profile.LastStarted.AddMinutes(Config.Default.AutoRestart_GracePeriod) > DateTime.Now)
			{
				ExitCode = 1010;
				LogProfileMessage($"Cancelled server restart process, server was last started at ({profile.LastStarted:yyyy-MM-dd HH:mm:ss}) and is within the grace period ({Config.Default.AutoRestart_GracePeriod} minutes).");
			}
			else
			{
				string mutexName = GetMutexName(_profile.InstallDirectory);
				LogProfileMessage("Attempting to establish a lock on the server (" + mutexName + ")");
				mutex = new Mutex(initiallyOwned: true, mutexName, out createdNew);
				if (!createdNew)
				{
					TimeSpan timeSpan = new TimeSpan(0, 5, 0);
					LogProfileMessage($"Could not lock server, waiting for server to unlock - timeout set to {timeSpan}.");
					createdNew = mutex.WaitOne(timeSpan);
				}
				if (createdNew)
				{
					LogProfileMessage("Server lock established.\r\n");
					ShutdownServer(performRestart, updateType, steamCmdRemoveQuit, cancellationToken);
					if (ExitCode != 0)
					{
						if (Config.Default.EmailNotify_AutoRestart)
						{
							if (performRestart)
							{
								SendEmail(_profile.ProfileName + " server restart", Config.Default.Alert_RestartProcessError, includeLogFile: true);
							}
							else
							{
								SendEmail(_profile.ProfileName + " server shutdown", Config.Default.Alert_ShutdownProcessError, includeLogFile: true);
							}
						}
						if (performRestart)
						{
							ProcessAlert(AlertType.Error, Config.Default.Alert_RestartProcessError);
						}
						else
						{
							ProcessAlert(AlertType.Error, Config.Default.Alert_ShutdownProcessError);
						}
					}
				}
				else
				{
					ExitCode = 1011;
					if (performRestart)
					{
						LogProfileMessage("Cancelled server restart process, could not lock server.");
					}
					else
					{
						LogProfileMessage("Cancelled server shutdown process, could not lock server.");
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogProfileError(ex.Message);
			if (ex.InnerException != null)
			{
				LogProfileMessage("InnerException - " + ex.InnerException.Message);
			}
			LogProfileMessage("StackTrace\r\n" + ex.StackTrace);
			if (Config.Default.EmailNotify_AutoRestart)
			{
				if (performRestart)
				{
					SendEmail(_profile.ProfileName + " server restart", Config.Default.Alert_RestartProcessError, includeLogFile: true);
				}
				else
				{
					SendEmail(_profile.ProfileName + " server shutdown", Config.Default.Alert_ShutdownProcessError, includeLogFile: true);
				}
			}
			if (performRestart)
			{
				ProcessAlert(AlertType.Error, Config.Default.Alert_RestartProcessError);
			}
			else
			{
				ProcessAlert(AlertType.Error, Config.Default.Alert_ShutdownProcessError);
			}
			ExitCode = 992;
		}
		finally
		{
			if (mutex != null && createdNew)
			{
				mutex.ReleaseMutex();
				mutex.Dispose();
			}
		}
		ServerStatusChangeCallback?.Invoke(ServerStatus.Unknown);
		LogProfileMessage("");
		LogProfileMessage($"Exitcode = {ExitCode}");
		return ExitCode;
	}

	public int PerformProfileUpdate(BranchSnapshot branch, ServerProfileSnapshot profile)
	{
		_profile = profile;
		if (_profile == null || _profile.SotFEnabled)
		{
			return 0;
		}
		ExitCode = 0;
		Mutex mutex = null;
		bool createdNew = false;
		string text = GetBranchInfo(branch.AppIdServer, branch.BranchName) ?? "unknown";
		if (OutputLogs)
		{
			_loggerBranch = GetLogger(GetLogFolder("#AutoUpdateLogs"), "#AutoUpdateLogs", "BranchUpdate_" + text);
			_loggerProfile = GetLogger(GetProfileLogFolder(profile.ProfileId, "#AutoUpdateLogs"), "#AutoUpdateLogs_" + profile.ProfileId, "Update");
		}
		try
		{
			LogBranchMessage(branch.AppIdServer, branch.BranchName, "[" + _profile.ProfileName + "] Started server update process.");
			string mutexName = GetMutexName(_profile.InstallDirectory);
			LogProfileMessage("Attempting to establish a lock on the server (" + mutexName + ")");
			mutex = new Mutex(initiallyOwned: true, mutexName, out createdNew);
			if (!createdNew)
			{
				TimeSpan timeSpan = new TimeSpan(0, 5, 0);
				LogProfileMessage($"Could not lock server, waiting for server to unlock - timeout set to {timeSpan}.");
				createdNew = mutex.WaitOne(timeSpan);
			}
			if (createdNew)
			{
				LogProfileMessage("Server lock established.\r\n");
				UpdateFiles();
				LogBranchMessage(branch.AppIdServer, branch.BranchName, "[" + _profile.ProfileName + "] Finished server update process.");
				if (ExitCode != 0)
				{
					if (Config.Default.EmailNotify_AutoUpdate)
					{
						SendEmail(_profile.ProfileName + " server update", Config.Default.Alert_UpdateProcessError, includeLogFile: true);
					}
					ProcessAlert(AlertType.Error, Config.Default.Alert_UpdateProcessError);
				}
			}
			else
			{
				ExitCode = 1011;
				LogProfileMessage("Cancelled server update process, could not lock server.");
				LogBranchMessage(branch.AppIdServer, branch.BranchName, "[" + _profile.ProfileName + "] Cancelled server update process, could not lock server.");
			}
		}
		catch (Exception ex)
		{
			LogProfileError(ex.Message);
			LogProfileError(ex.GetType().ToString());
			if (ex.InnerException != null)
			{
				LogProfileMessage("InnerException - " + ex.InnerException.Message);
				LogProfileMessage(ex.InnerException.GetType().ToString());
			}
			LogProfileMessage("StackTrace\r\n" + ex.StackTrace);
			if (Config.Default.EmailNotify_AutoUpdate)
			{
				SendEmail(_profile.ProfileName + " server update", Config.Default.Alert_UpdateProcessError, includeLogFile: true);
			}
			ProcessAlert(AlertType.Error, Config.Default.Alert_UpdateProcessError);
			ExitCode = 992;
		}
		finally
		{
			if (mutex != null && createdNew)
			{
				mutex.ReleaseMutex();
				mutex.Dispose();
			}
		}
		ServerStatusChangeCallback?.Invoke(ServerStatus.Unknown);
		LogProfileMessage("");
		LogProfileMessage($"Exitcode = {ExitCode}");
		return ExitCode;
	}

	public int PerformServerBranchUpdate(BranchSnapshot branch)
	{
		if (branch == null)
		{
			return 0;
		}
		ExitCode = 0;
		Mutex mutex = null;
		bool createdNew = false;
		string text = GetBranchInfo(branch.AppIdServer, branch.BranchName) ?? "unknown";
		if (OutputLogs)
		{
			_loggerBranch = GetLogger(GetLogFolder("#AutoUpdateLogs"), "#AutoUpdateLogs", "BranchUpdate_" + text);
		}
		try
		{
			LogMessage("[" + text + "] Started branch update process.");
			string mutexName = GetMutexName(GetServerCacheFolder(branch.AppIdServer, branch.BranchName));
			LogBranchMessage(branch.AppIdServer, branch.BranchName, "Attempting to establish a lock on the cache (" + mutexName + ")");
			mutex = new Mutex(initiallyOwned: true, mutexName, out createdNew);
			if (!createdNew)
			{
				TimeSpan timeSpan = new TimeSpan(0, 5, 0);
				LogBranchMessage(branch.AppIdServer, branch.BranchName, $"Could not lock cache, waiting for cache to unlock - timeout set to {timeSpan}.");
				createdNew = mutex.WaitOne(timeSpan);
			}
			if (createdNew)
			{
				LogBranchMessage(branch.AppIdServer, branch.BranchName, "Cache lock established.\r\n");
				UpdateServerCache(branch.AppIdServer, branch.BranchName, branch.BranchPassword);
				if (ExitCode != 0)
				{
					if (Config.Default.EmailNotify_AutoUpdate)
					{
						SendEmail(text + " branch update", Config.Default.Alert_UpdateProcessError, includeLogFile: true);
					}
					ProcessAlert(AlertType.Error, Config.Default.Alert_UpdateProcessError);
				}
				if (ExitCode == 0)
				{
					IEnumerable<ServerProfileSnapshot> enumerable = _profiles.Keys.Where((ServerProfileSnapshot p) => p.EnableAutoUpdate && string.Equals(p.AppIdServer, branch.AppIdServer, StringComparison.OrdinalIgnoreCase) && string.Equals(p.BranchName, branch.BranchName, StringComparison.OrdinalIgnoreCase));
					ConcurrentDictionary<ServerProfileSnapshot, int> profileExitCodes = new ConcurrentDictionary<ServerProfileSnapshot, int>();
					if (Config.Default.AutoUpdate_ParallelUpdate)
					{
						Parallel.ForEach(enumerable, delegate(ServerProfileSnapshot profile)
						{
							ServerApp serverApp2 = new ServerApp
							{
								OutputLogs = OutputLogs,
								SendAlerts = SendAlerts,
								SendEmails = SendEmails,
								ServerProcess = ServerProcess,
								SteamCMDProcessWindowStyle = ProcessWindowStyle.Hidden,
								RestartIfShutdown = profile.AutoRestartIfShutdown
							};
							serverApp2.PerformProfileUpdate(branch, profile);
							profileExitCodes.TryAdd(profile, serverApp2.ExitCode);
						});
					}
					else
					{
						int num = 0;
						foreach (ServerProfileSnapshot item in enumerable)
						{
							if (num > 0)
							{
								Task.Delay(num * 1000).Wait();
							}
							num = Math.Max(0, Config.Default.AutoUpdate_SequencialDelayPeriod);
							ServerApp serverApp = new ServerApp
							{
								OutputLogs = OutputLogs,
								SendAlerts = SendAlerts,
								SendEmails = SendEmails,
								ServerProcess = ServerProcess,
								SteamCMDProcessWindowStyle = ProcessWindowStyle.Hidden,
								RestartIfShutdown = item.AutoRestartIfShutdown
							};
							serverApp.PerformProfileUpdate(branch, item);
							profileExitCodes.TryAdd(item, serverApp.ExitCode);
						}
					}
					if (profileExitCodes.Any((KeyValuePair<ServerProfileSnapshot, int> c) => !c.Value.Equals(0)))
					{
						ExitCode = 98;
					}
				}
				LogMessage("[" + text + "] Finished branch update process.");
			}
			else
			{
				ExitCode = 1011;
				LogMessage("[" + text + "] Cancelled branch update process, could not lock cache.");
			}
		}
		catch (Exception ex)
		{
			LogBranchError(branch.AppIdServer, branch.BranchName, ex.Message);
			LogBranchError(branch.AppIdServer, branch.BranchName, ex.GetType().ToString());
			if (ex.InnerException != null)
			{
				LogBranchMessage(branch.AppIdServer, branch.BranchName, "InnerException - " + ex.InnerException.Message);
				LogBranchMessage(branch.AppIdServer, branch.BranchName, ex.InnerException.GetType().ToString());
			}
			LogBranchMessage(branch.AppIdServer, branch.BranchName, "StackTrace\r\n" + ex.StackTrace);
			if (Config.Default.EmailNotify_AutoUpdate)
			{
				SendEmail(text + " branch update", Config.Default.Alert_UpdateProcessError, includeLogFile: true);
			}
			ProcessAlert(AlertType.Error, Config.Default.Alert_UpdateProcessError);
			ExitCode = 992;
		}
		finally
		{
			if (mutex != null)
			{
				if (createdNew)
				{
					mutex.ReleaseMutex();
					mutex.Dispose();
				}
				mutex = null;
			}
		}
		LogBranchMessage(branch.AppIdServer, branch.BranchName, "");
		LogBranchMessage(branch.AppIdServer, branch.BranchName, $"Exitcode = {ExitCode}");
		return ExitCode;
	}

	public static int PerformAutoBackup()
	{
		int result = 0;
		_loggerManager = GetLogger(GetLogFolder("#AutoBackupLogs"), "#AutoBackupLogs", "AutoBackup");
		try
		{
			if (string.IsNullOrWhiteSpace(Config.Default.DataDir))
			{
				return 1012;
			}
			LoadProfiles();
			IEnumerable<ServerProfileSnapshot> enumerable = _profiles.Keys.Where((ServerProfileSnapshot p) => p.EnableAutoBackup);
			ConcurrentDictionary<ServerProfileSnapshot, int> exitCodes = new ConcurrentDictionary<ServerProfileSnapshot, int>();
			if (Config.Default.AutoBackup_ParallelBackup)
			{
				Parallel.ForEach(enumerable, delegate(ServerProfileSnapshot profile)
				{
					ServerApp serverApp2 = new ServerApp
					{
						DeleteOldBackupFiles = Config.Default.AutoBackup_DeleteOldFiles,
						OutputLogs = true,
						SendAlerts = true,
						SendEmails = true,
						ServerProcess = ServerProcessType.AutoBackup
					};
					serverApp2.PerformProfileBackup(profile, CancellationToken.None);
					exitCodes.TryAdd(profile, serverApp2.ExitCode);
				});
			}
			else
			{
				int num = 0;
				foreach (ServerProfileSnapshot item in enumerable)
				{
					if (num > 0)
					{
						Task.Delay(num * 1000).Wait();
					}
					num = Math.Max(0, Config.Default.AutoBackup_SequencialDelayPeriod);
					ServerApp serverApp = new ServerApp
					{
						DeleteOldBackupFiles = Config.Default.AutoBackup_DeleteOldFiles,
						OutputLogs = true,
						SendAlerts = true,
						SendEmails = true,
						ServerProcess = ServerProcessType.AutoBackup
					};
					serverApp.PerformProfileBackup(item, CancellationToken.None);
					exitCodes.TryAdd(item, serverApp.ExitCode);
				}
			}
			foreach (ServerProfileSnapshot key in _profiles.Keys)
			{
				if (key.ServerUpdated)
				{
					key.Update(_profiles[key]);
					_profiles[key].SaveProfile();
				}
			}
			if (exitCodes.Any((KeyValuePair<ServerProfileSnapshot, int> c) => !c.Value.Equals(0)))
			{
				result = 98;
			}
		}
		catch (Exception)
		{
			result = 991;
		}
		return result;
	}

	public static int PerformAutoShutdown(string argument, ServerProcessType type)
	{
		int num = 0;
		_loggerManager = GetLogger(GetLogFolder("#AutoShutdownLogs"), "#AutoShutdownLogs", "AutoShutdown");
		try
		{
			if (string.IsNullOrWhiteSpace(Config.Default.DataDir))
			{
				return 1012;
			}
			if (string.IsNullOrWhiteSpace(argument) || (!argument.StartsWith("-as1") && !argument.StartsWith("-as2")))
			{
				return 995;
			}
			LoadProfiles();
			string profileKey = string.Empty;
			switch (type)
			{
			case ServerProcessType.AutoShutdown1:
				profileKey = argument?.Substring("-as1".Length) ?? string.Empty;
				break;
			case ServerProcessType.AutoShutdown2:
				profileKey = argument?.Substring("-as2".Length) ?? string.Empty;
				break;
			default:
				return 995;
			}
			ServerProfileSnapshot serverProfileSnapshot = _profiles?.Keys.FirstOrDefault((ServerProfileSnapshot p) => p.SchedulerKey.Equals(profileKey, StringComparison.Ordinal));
			if (serverProfileSnapshot == null)
			{
				return 994;
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			switch (type)
			{
			case ServerProcessType.AutoShutdown1:
				flag = serverProfileSnapshot.EnableAutoShutdown1;
				flag2 = serverProfileSnapshot.RestartAfterShutdown1;
				flag3 = serverProfileSnapshot.UpdateAfterShutdown1;
				break;
			case ServerProcessType.AutoShutdown2:
				flag = serverProfileSnapshot.EnableAutoShutdown2;
				flag2 = serverProfileSnapshot.RestartAfterShutdown2;
				flag3 = serverProfileSnapshot.UpdateAfterShutdown2;
				break;
			default:
				return 995;
			}
			if (!flag)
			{
				return 1002;
			}
			num = new ServerApp
			{
				OutputLogs = true,
				SendAlerts = true,
				SendEmails = true,
				ServerProcess = type,
				SteamCMDProcessWindowStyle = ProcessWindowStyle.Hidden,
				RestartIfShutdown = flag2
			}.PerformProfileShutdown(serverProfileSnapshot, flag2, flag3 ? ServerUpdateType.ServerAndMods : ServerUpdateType.None, checkGracePeriod: true, steamCmdRemoveQuit: false, CancellationToken.None);
			if (serverProfileSnapshot.ServerUpdated)
			{
				serverProfileSnapshot.Update(_profiles[serverProfileSnapshot]);
				_profiles[serverProfileSnapshot].SaveProfile();
			}
		}
		catch (Exception)
		{
			num = 991;
		}
		return num;
	}

	public static int PerformAutoUpdate()
	{
		int num = 0;
		Mutex mutex = null;
		bool createdNew = false;
		_loggerManager = GetLogger(GetLogFolder("#AutoUpdateLogs"), "#AutoUpdateLogs", "AutoUpdate");
		try
		{
			if (string.IsNullOrWhiteSpace(Config.Default.DataDir))
			{
				return 1012;
			}
			if (string.IsNullOrWhiteSpace(Config.Default.AutoUpdate_CacheDir))
			{
				return 1013;
			}
			mutex = new Mutex(initiallyOwned: true, GetMutexName(Config.Default.DataDir), out createdNew);
			if (!createdNew)
			{
				createdNew = mutex.WaitOne(new TimeSpan(0, 5, 0));
			}
			if (!createdNew)
			{
				LogMessage("Cancelled auto update process, could not lock application.");
				return 1011;
			}
			LoadProfiles();
			ServerApp app = new ServerApp
			{
				ServerProcess = ServerProcessType.AutoUpdate,
				SteamCMDProcessWindowStyle = ProcessWindowStyle.Hidden
			};
			app.UpdateModCache();
			num = app.ExitCode;
			if (num == 0)
			{
				IEnumerable<BranchSnapshot> enumerable = (from p in _profiles.Keys
					where p.EnableAutoUpdate
					select BranchSnapshot.Create(p)).Distinct(new BranchSnapshotComparer());
				ConcurrentDictionary<BranchSnapshot, int> exitCodes = new ConcurrentDictionary<BranchSnapshot, int>();
				if (Config.Default.AutoUpdate_ParallelUpdate)
				{
					Parallel.ForEach(enumerable, delegate(BranchSnapshot branch)
					{
						app = new ServerApp
						{
							OutputLogs = true,
							SendAlerts = true,
							SendEmails = true,
							ServerProcess = ServerProcessType.AutoUpdate,
							SteamCMDProcessWindowStyle = ProcessWindowStyle.Hidden
						};
						app.PerformServerBranchUpdate(branch);
						exitCodes.TryAdd(branch, app.ExitCode);
					});
				}
				else
				{
					int num2 = 0;
					foreach (BranchSnapshot item in enumerable)
					{
						if (num2 > 0)
						{
							Task.Delay(num2 * 1000).Wait();
						}
						num2 = Math.Max(0, Config.Default.AutoUpdate_SequencialDelayPeriod);
						app = new ServerApp
						{
							OutputLogs = true,
							SendAlerts = true,
							SendEmails = true,
							ServerProcess = ServerProcessType.AutoUpdate,
							SteamCMDProcessWindowStyle = ProcessWindowStyle.Hidden
						};
						app.PerformServerBranchUpdate(item);
						exitCodes.TryAdd(item, app.ExitCode);
					}
				}
				foreach (ServerProfileSnapshot key in _profiles.Keys)
				{
					if (key.ServerUpdated)
					{
						key.Update(_profiles[key]);
						_profiles[key].SaveProfile();
					}
				}
				if (exitCodes.Any((KeyValuePair<BranchSnapshot, int> c) => !c.Value.Equals(0)))
				{
					num = 98;
				}
			}
		}
		catch (Exception ex)
		{
			LogError(ex.Message);
			LogError(ex.GetType().ToString());
			if (ex.InnerException != null)
			{
				LogMessage("InnerException - " + ex.InnerException.Message);
				LogMessage(ex.InnerException.GetType().ToString());
			}
			LogMessage("StackTrace\r\n" + ex.StackTrace);
			num = 991;
		}
		finally
		{
			if (mutex != null)
			{
				if (createdNew)
				{
					mutex.ReleaseMutex();
					mutex.Dispose();
				}
				mutex = null;
			}
		}
		LogMessage("");
		LogMessage($"Exitcode = {num}");
		return num;
	}
}
