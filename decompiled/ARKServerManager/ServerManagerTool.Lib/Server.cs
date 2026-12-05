using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using ServerManagerTool.Common.Lib;

namespace ServerManagerTool.Lib;

public class Server : DependencyObject, IDisposable
{
	public static readonly DependencyProperty ProfileProperty = DependencyProperty.Register("Profile", typeof(ServerProfile), typeof(Server), new PropertyMetadata((object)null));

	public static readonly DependencyProperty RuntimeProperty = DependencyProperty.Register("Runtime", typeof(ServerRuntime), typeof(Server), new PropertyMetadata((object)null));

	public static readonly DependencyProperty SelectedProperty = DependencyProperty.Register("Selected", typeof(bool), typeof(Server), new PropertyMetadata(false));

	public ServerProfile Profile
	{
		get
		{
			return (ServerProfile)GetValue(ProfileProperty);
		}
		protected set
		{
			SetValue(ProfileProperty, value);
		}
	}

	public ServerRuntime Runtime
	{
		get
		{
			return (ServerRuntime)GetValue(RuntimeProperty);
		}
		protected set
		{
			SetValue(RuntimeProperty, value);
		}
	}

	public bool Selected
	{
		get
		{
			return (bool)GetValue(SelectedProperty);
		}
		set
		{
			SetValue(SelectedProperty, value);
		}
	}

	private Server(ServerProfile profile)
	{
		InitializeFromProfile(profile);
	}

	public void Dispose()
	{
		Profile.DestroyServerFilesWatcher();
		Runtime.StatusUpdate -= Runtime_StatusUpdate;
		Runtime.Dispose();
	}

	private void Runtime_StatusUpdate(object sender, EventArgs eventArgs)
	{
		Profile.LastInstalledVersion = Runtime.Version.ToString();
	}

	public void ImportFromPath(string path, ServerProfile profile = null)
	{
		ServerProfile serverProfile = ServerProfile.LoadFrom(path, profile);
		if (serverProfile != null)
		{
			InitializeFromProfile(serverProfile);
		}
	}

	private void InitializeFromProfile(ServerProfile profile)
	{
		if (profile != null)
		{
			Profile = profile;
			Runtime = new ServerRuntime();
			Runtime.AttachToProfile(Profile).Wait();
			Runtime.StatusUpdate += Runtime_StatusUpdate;
		}
	}

	public static Server FromPath(string path)
	{
		ServerProfile serverProfile = ServerProfile.LoadFrom(path);
		if (serverProfile == null)
		{
			return null;
		}
		return new Server(serverProfile);
	}

	public static Server FromDefaults()
	{
		ServerProfile serverProfile = ServerProfile.FromDefaults();
		if (serverProfile == null)
		{
			return null;
		}
		return new Server(serverProfile);
	}

	public async Task StartAsync()
	{
		await Runtime.AttachToProfile(Profile);
		await Runtime.StartAsync();
	}

	public async Task StopAsync()
	{
		await Runtime.StopAsync();
	}

	public async Task<bool> UpgradeAsync(CancellationToken cancellationToken, bool updateServer, BranchSnapshot branch, bool validate, bool updateMods, ProgressDelegate progressCallback)
	{
		await Runtime.AttachToProfile(Profile);
		bool result = await Runtime.UpgradeAsync(cancellationToken, updateServer, branch, validate, updateMods, progressCallback);
		Profile.LastInstalledVersion = Runtime.Version.ToString();
		return result;
	}

	public async Task ResetAsync()
	{
		string saveFolder = ServerProfile.GetProfileSavePath(Profile);
		if (Directory.Exists(saveFolder))
		{
			await Task.Run(delegate
			{
				string[] files = Directory.GetFiles(saveFolder, "*.*", SearchOption.TopDirectoryOnly);
				for (int i = 0; i < files.Length; i++)
				{
					File.Delete(files[i]);
				}
			});
		}
		string saveGamesFolder = ServerProfile.GetProfileSaveGamesPath(Profile);
		if (Directory.Exists(saveGamesFolder))
		{
			await Task.Run(delegate
			{
				Directory.Delete(saveGamesFolder, recursive: true);
			});
		}
		string logsFolder = Path.Combine(Profile.InstallDirectory, Config.Default.SavedRelativePath, Config.Default.LogsDir);
		if (Directory.Exists(logsFolder))
		{
			await Task.Run(delegate
			{
				Directory.Delete(logsFolder, recursive: true);
			});
		}
	}
}
