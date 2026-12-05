using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using ServerManagerTool.Common.Utils;

namespace ServerManagerTool.Common.Lib;

public class SteamCmdUpdater
{
	public struct Update
	{
		public string StatusKey;

		public float CompletionPercent;

		public bool Cancelled;

		public Exception Failure;

		public string FailureText;

		public Update(string statusKey, float completionPercent)
		{
			StatusKey = statusKey;
			CompletionPercent = completionPercent;
			Cancelled = false;
			Failure = null;
			FailureText = null;
		}

		public static Update AsCompleted(string statusKey)
		{
			return new Update
			{
				StatusKey = statusKey,
				CompletionPercent = 100f,
				Cancelled = false
			};
		}

		public static Update AsCancelled(string statusKey)
		{
			return new Update
			{
				StatusKey = statusKey,
				CompletionPercent = 100f,
				Cancelled = true
			};
		}

		public Update SetFailed(Exception ex)
		{
			Failure = ex;
			FailureText = ex.Message;
			return this;
		}
	}

	private enum Status
	{
		CleaningSteamCmd,
		DownloadingSteamCmd,
		UnzippingSteamCmd,
		RunningSteamCmd,
		InstallSteamCmdComplete,
		Complete,
		Cancelled,
		Failed
	}

	public const string OUTPUT_PREFIX = "[UPDATER]";

	private readonly Dictionary<Status, Update> statuses = new Dictionary<Status, Update>
	{
		{
			Status.CleaningSteamCmd,
			new Update("AutoUpdater_Status_CleaningSteamCmd", 0f)
		},
		{
			Status.DownloadingSteamCmd,
			new Update("AutoUpdater_Status_DownloadingSteamCmd", 10f)
		},
		{
			Status.UnzippingSteamCmd,
			new Update("AutoUpdater_Status_UnzippingSteamCmd", 30f)
		},
		{
			Status.RunningSteamCmd,
			new Update("AutoUpdater_Status_RunningSteamCmd", 50f)
		},
		{
			Status.InstallSteamCmdComplete,
			new Update("AutoUpdater_Status_InstallSteamCmdComplete", 80f)
		},
		{
			Status.Complete,
			Update.AsCompleted("AutoUpdater_Status_Complete")
		},
		{
			Status.Cancelled,
			Update.AsCancelled("AutoUpdater_Status_Cancelled")
		},
		{
			Status.Failed,
			Update.AsCancelled("AutoUpdater_Status_Failed")
		}
	};

	public static string GetSteamCmdFile(string dataPath)
	{
		return IOUtils.NormalizePath(Path.Combine(dataPath, CommonConfig.Default.SteamCmdRelativePath, CommonConfig.Default.SteamCmdExeFile));
	}

	public async Task ReinstallSteamCmdAsync(string dataPath, IProgress<Update> reporter, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(dataPath))
		{
			return;
		}
		try
		{
			reporter?.Report(statuses[Status.CleaningSteamCmd]);
			string path = Path.Combine(dataPath, CommonConfig.Default.SteamCmdRelativePath);
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
			}
			await Task.Delay(5000);
			await InstallSteamCmdAsync(dataPath, reporter, cancellationToken);
			reporter?.Report(statuses[Status.InstallSteamCmdComplete]);
			reporter?.Report(statuses[Status.Complete]);
		}
		catch (TaskCanceledException)
		{
			reporter?.Report(statuses[Status.Cancelled]);
		}
		catch (Exception failed)
		{
			reporter?.Report(statuses[Status.Failed].SetFailed(failed));
		}
	}

	private async Task InstallSteamCmdAsync(string dataPath, IProgress<Update> reporter, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(dataPath))
		{
			return;
		}
		string steamCmdDirectory = Path.Combine(dataPath, CommonConfig.Default.SteamCmdRelativePath);
		if (!Directory.Exists(steamCmdDirectory))
		{
			Directory.CreateDirectory(steamCmdDirectory);
		}
		reporter?.Report(statuses[Status.DownloadingSteamCmd]);
		string steamCmdPath = Path.Combine(steamCmdDirectory, CommonConfig.Default.SteamCmdExeFile);
		if (File.Exists(steamCmdPath))
		{
			return;
		}
		string steamZipPath = Path.Combine(steamCmdDirectory, CommonConfig.Default.SteamCmdZipFile);
		using (WebClient webClient = new WebClient())
		{
			using (cancellationToken.Register(webClient.CancelAsync))
			{
				await webClient.DownloadFileTaskAsync(CommonConfig.Default.SteamCmdUrl, steamZipPath);
			}
		}
		reporter?.Report(statuses[Status.UnzippingSteamCmd]);
		ZipFile.ExtractToDirectory(steamZipPath, steamCmdDirectory);
		File.Delete(steamZipPath);
		reporter?.Report(statuses[Status.RunningSteamCmd]);
		string arguments = SteamUtils.BuildSteamCmdArguments(removeQuit: false, CommonConfig.Default.SteamCmdInstallArgs);
		ProcessStartInfo startInfo = new ProcessStartInfo
		{
			FileName = steamCmdPath,
			Arguments = arguments,
			UseShellExecute = false
		};
		Process process = Process.Start(startInfo);
		process.EnableRaisingEvents = true;
		TaskCompletionSource<bool> ts = new TaskCompletionSource<bool>();
		using (cancellationToken.Register(delegate
		{
			try
			{
				process.Kill();
			}
			finally
			{
				ts.TrySetCanceled();
			}
		}))
		{
			process.Exited += delegate
			{
				ts.TrySetResult(process.ExitCode == 0);
			};
			await ts.Task;
		}
	}

	public async void UpdateSteamCmdAsync(string dataPath, IProgress<Update> reporter, CancellationToken cancellationToken)
	{
		try
		{
			await InstallSteamCmdAsync(dataPath, reporter, cancellationToken);
			reporter?.Report(statuses[Status.InstallSteamCmdComplete]);
			reporter?.Report(statuses[Status.Complete]);
		}
		catch (TaskCanceledException)
		{
			reporter?.Report(statuses[Status.Cancelled]);
		}
		catch (Exception failed)
		{
			reporter?.Report(statuses[Status.Failed].SetFailed(failed));
		}
	}
}
