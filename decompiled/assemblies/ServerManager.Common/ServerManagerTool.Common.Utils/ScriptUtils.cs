using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using NLog;

namespace ServerManagerTool.Common.Utils;

public static class ScriptUtils
{
	public static Logger _logger = LogManager.GetCurrentClassLogger();

	private static int NextScriptId = 0;

	public static bool RunElevatedShellScript(string scriptName, string script)
	{
		return RunShellScript(scriptName, script, withElevation: true);
	}

	public static bool RunShellScript(string scriptName, string script, bool withElevation = false, bool waitForExit = true, bool deleteOnExit = true, bool includePID = false)
	{
		string text = (includePID ? $"{scriptName}_{Process.GetCurrentProcess().Id}" : scriptName);
		string text2 = Path.Combine(Path.GetTempPath(), text + ".cmd");
		string text3 = Path.Combine(Path.GetTempPath(), text + "_wrapper.cmd");
		string text4 = null;
		text4 = Path.ChangeExtension(text2, ".out");
		_logger.Debug($"Running Script (Elevation {withElevation}) : {script}");
		int num = NextScriptId++;
		try
		{
			WriteCommandScript(text2, script);
			WriteCommandScript(text3, "CMD /C " + text2.AsQuoted() + " > " + text4.AsQuoted() + " 2>&1");
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = (text3.AsQuoted() ?? ""),
				Verb = (withElevation ? "runas" : string.Empty),
				UseShellExecute = true,
				CreateNoWindow = true
			};
			Process process = new Process
			{
				EnableRaisingEvents = true,
				StartInfo = startInfo
			};
			process.Start();
			if (waitForExit)
			{
				process.WaitForExit();
				try
				{
					_logger.Debug($"SCRIPT {num} OUTPUT: {File.ReadAllText(text4)}");
				}
				catch
				{
				}
				return process.ExitCode == 0;
			}
			return true;
		}
		catch (Exception ex)
		{
			_logger.Error("RunShellScript - Failed to run elevated script. " + ex.Message + "\r\n" + ex.StackTrace);
			Debugger.Break();
			return false;
		}
		finally
		{
			if (waitForExit && deleteOnExit)
			{
				File.Delete(text2);
				File.Delete(text3);
				File.Delete(text4);
			}
		}
	}

	public static void WriteCommandScript(string destinationPath, string script)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("chcp 65001");
		stringBuilder.Append(script);
		File.WriteAllText(destinationPath, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	public static string AsQuoted(this string parameter)
	{
		string text = parameter;
		if (!text.StartsWith("\""))
		{
			text = "\"" + text;
		}
		if (!text.EndsWith("\""))
		{
			text += "\"";
		}
		return text;
	}
}
