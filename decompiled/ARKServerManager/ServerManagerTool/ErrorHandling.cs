using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows;
using ServerManagerTool.Common.Utils;

namespace ServerManagerTool;

public static class ErrorHandling
{
	public static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		string tempFileName = Path.GetTempFileName();
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Server Manager Crash Report");
			stringBuilder.AppendLine("Please report this crash to the Server Manager discord - " + Config.Default.DiscordUrl);
			stringBuilder.AppendLine();
			stringBuilder.AppendLine($"Assembly: {Assembly.GetExecutingAssembly()}");
			stringBuilder.AppendLine("Version: " + App.Instance.Version);
			stringBuilder.AppendLine("Code: " + Config.Default.ServerManagerCode);
			stringBuilder.AppendLine($"IsAdministrator: {SecurityUtils.IsAdministrator()}");
			stringBuilder.AppendLine();
			stringBuilder.AppendLine($"Windows Platform: {Environment.OSVersion.Platform}");
			stringBuilder.AppendLine("Windows Version: " + Environment.OSVersion.VersionString);
			stringBuilder.AppendLine();
			if (e.ExceptionObject is Exception ex)
			{
				stringBuilder.AppendLine("Exception Message:");
				stringBuilder.AppendLine(ex.Message);
				stringBuilder.AppendLine();
				stringBuilder.AppendLine("Stack Trace:");
				stringBuilder.AppendLine(ex.StackTrace);
			}
			File.WriteAllText(tempFileName, stringBuilder.ToString());
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.AppendLine("OOPS! ARK Server Manager has suffered from an internal error and must shut down, this is probably a bug and should be reported. The error files are:");
			stringBuilder2.AppendLine("Error File: " + tempFileName);
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder2.AppendLine("Please report this crash to the Server Manager discord - " + Config.Default.DiscordUrl);
			stringBuilder2.AppendLine("The crash log will now be opened in notepad.");
			if (MessageBox.Show(stringBuilder2.ToString(), "Server Manager crashed", MessageBoxButton.OK, MessageBoxImage.Exclamation) == MessageBoxResult.OK)
			{
				Process.Start("notepad.exe", tempFileName);
			}
		}
		catch (Exception ex2)
		{
			try
			{
				File.WriteAllText(tempFileName, "Exception trying to write exception: " + ex2.Message + "\r\nStacktrace: " + ex2.StackTrace);
			}
			catch
			{
			}
		}
	}
}
