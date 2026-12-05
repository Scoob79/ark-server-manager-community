using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using IWshRuntimeLibrary;
using NLog;
using ServerManagerTool.Common.Enums;
using ServerManagerTool.Common.Lib;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.DiscordBot.Enums;
using ServerManagerTool.Enums;
using ServerManagerTool.Lib;
using ServerManagerTool.Plugin.Common;
using WPFSharp.Globalizer;

namespace ServerManagerTool.Windows;

public class ServerMonitorWindow : Window, IComponentConnector, IStyleConnector
{
	public class ServerMonitorOutput_Critical : Run
	{
		public ServerMonitorOutput_Critical(string value)
			: base(value)
		{
			base.Foreground = Brushes.Red;
			base.FontWeight = FontWeights.Bold;
			base.FontSize += 2.0;
		}
	}

	public class ServerMonitorOutput_Error : Run
	{
		public ServerMonitorOutput_Error(string value)
			: base(value)
		{
			base.Foreground = Brushes.Red;
		}
	}

	public class ServerMonitorOutput_Success : Run
	{
		public ServerMonitorOutput_Success(string value)
			: base(value)
		{
			base.Foreground = Brushes.Green;
		}
	}

	public class ServerMonitorOutput_Warning : Run
	{
		public ServerMonitorOutput_Warning(string value)
			: base(value)
		{
			base.Foreground = Brushes.Orange;
			base.FontWeight = FontWeights.Bold;
		}
	}

	private const int DELAY_PROCESSCOMPLETE = 5000;

	private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

	private static readonly List<ServerMonitorWindow> Windows = new List<ServerMonitorWindow>();

	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	private CancellationTokenSource _upgradeCancellationSource;

	private ActionQueue _versionChecker;

	private ActionQueue _canExecuteChecker;

	private readonly Dictionary<string, CommandType> _currentProfileCommands = new Dictionary<string, CommandType>();

	public static readonly DependencyProperty ServerManagerProperty = DependencyProperty.Register("ServerManager", typeof(ServerManager), typeof(ServerMonitorWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty LatestServerManagerVersionProperty = DependencyProperty.Register("LatestServerManagerVersion", typeof(Version), typeof(ServerMonitorWindow), new PropertyMetadata(new Version()));

	public static readonly DependencyProperty ShowUpdateButtonProperty = DependencyProperty.Register("ShowUpdateButton", typeof(bool), typeof(ServerMonitorWindow), new PropertyMetadata(false));

	public static readonly DependencyProperty IsStandAloneWindowProperty = DependencyProperty.Register("IsStandAloneWindow", typeof(bool), typeof(ServerMonitorWindow), new PropertyMetadata(false));

	public static readonly DependencyProperty CancellationTokenSourceProperty = DependencyProperty.Register("CancellationTokenSource", typeof(CancellationTokenSource), typeof(ServerMonitorWindow));

	public static readonly DependencyProperty ProcessServersSequentiallyProperty = DependencyProperty.Register("ProcessServersSequentially", typeof(bool), typeof(ServerMonitorWindow), new PropertyMetadata(false));

	public static readonly DependencyProperty SequentialProcessDelayProperty = DependencyProperty.Register("SequentialProcessDelay", typeof(int), typeof(ServerMonitorWindow), new PropertyMetadata(10));

	public static readonly DependencyProperty ShutdownReasonProperty = DependencyProperty.Register("ShutdownReason", typeof(string), typeof(ServerMonitorWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty DraggedItemProperty = DependencyProperty.Register("DraggedItem", typeof(Server), typeof(ServerMonitorWindow), new PropertyMetadata(null));

	internal ServerMonitorWindow ServerMonitorUI;

	internal DockPanel dockPanel;

	internal TextBox ShutdownReasonTextBox;

	internal DataGrid ServersGrid;

	internal FlowDocument ConsoleContent;

	internal Popup popup;

	internal Grid OverlayGrid;

	internal Label OverlayMessage;

	private bool _contentLoaded;

	private bool HasRunningCommands => _currentProfileCommands.Count > 0;

	public ServerManager ServerManager
	{
		get
		{
			return (ServerManager)GetValue(ServerManagerProperty);
		}
		set
		{
			SetValue(ServerManagerProperty, value);
		}
	}

	public Version LatestServerManagerVersion
	{
		get
		{
			return (Version)GetValue(LatestServerManagerVersionProperty);
		}
		set
		{
			SetValue(LatestServerManagerVersionProperty, value);
		}
	}

	public bool ShowUpdateButton
	{
		get
		{
			return (bool)GetValue(ShowUpdateButtonProperty);
		}
		set
		{
			SetValue(ShowUpdateButtonProperty, value);
		}
	}

	public bool IsStandAloneWindow
	{
		get
		{
			return (bool)GetValue(IsStandAloneWindowProperty);
		}
		set
		{
			SetValue(IsStandAloneWindowProperty, value);
		}
	}

	public CancellationTokenSource CancellationTokenSource
	{
		get
		{
			return (CancellationTokenSource)GetValue(CancellationTokenSourceProperty);
		}
		set
		{
			SetValue(CancellationTokenSourceProperty, value);
		}
	}

	public bool ProcessServersSequentially
	{
		get
		{
			return (bool)GetValue(ProcessServersSequentiallyProperty);
		}
		set
		{
			SetValue(ProcessServersSequentiallyProperty, value);
		}
	}

	public int SequentialProcessDelay
	{
		get
		{
			return (int)GetValue(SequentialProcessDelayProperty);
		}
		set
		{
			SetValue(SequentialProcessDelayProperty, value);
		}
	}

	public string ShutdownReason
	{
		get
		{
			return (string)GetValue(ShutdownReasonProperty);
		}
		set
		{
			SetValue(ShutdownReasonProperty, value);
		}
	}

	public ICommand ShowWindowCommand => new RelayCommand<object>(delegate
	{
		Show();
		base.WindowState = WindowState.Normal;
		Activate();
	}, (object parameter) => true);

	public ICommand BackupServersCommand => new RelayCommand<object>(async delegate
	{
		bool processServersSequentially = ProcessServersSequentially;
		int sequentialProcessDelay = SequentialProcessDelay;
		await BackupSelectedServersAsync(processServersSequentially, sequentialProcessDelay);
	}, (object _) => ServerManager?.Servers != null && ServerManager.Servers.Count > 0 && ServerManager.Servers.Any((Server s) => s.Selected) && ServerManager.Servers.All((Server s) => s.Runtime.Status != ServerStatus.Unknown) && CancellationTokenSource == null);

	public ICommand CancelServersCommand => new RelayCommand<object>(delegate
	{
		CancellationTokenSource.Cancel();
		AddWarningBlockContent(_globalizer.GetResourceString("ServerMonitor_ProcessServer_CancelRequestedLabel"));
	}, (object _) => CancellationTokenSource != null && !CancellationTokenSource.IsCancellationRequested);

	public ICommand RestartServersCommand => new RelayCommand<object>(async delegate
	{
		bool processServersSequentially = ProcessServersSequentially;
		int sequentialProcessDelay = SequentialProcessDelay;
		string shutdownReason = ShutdownReason;
		await StartSelectedServersAsync(restart: true, processServersSequentially, sequentialProcessDelay, shutdownReason);
	}, (object _) => ServerManager?.Servers != null && ServerManager.Servers.Count > 0 && ServerManager.Servers.Any((Server s) => s.Selected) && ServerManager.Servers.All((Server s) => s.Runtime.Status != ServerStatus.Unknown) && CancellationTokenSource == null);

	public ICommand ShutdownServersCommand => new RelayCommand<object>(async delegate
	{
		bool processServersSequentially = ProcessServersSequentially;
		int sequentialProcessDelay = SequentialProcessDelay;
		string shutdownReason = ShutdownReason;
		await StopSelectedServersAsync(shutdown: true, processServersSequentially, sequentialProcessDelay, shutdownReason);
	}, (object _) => ServerManager?.Servers != null && ServerManager.Servers.Count > 0 && ServerManager.Servers.Any((Server s) => s.Selected) && ServerManager.Servers.All((Server s) => s.Runtime.Status != ServerStatus.Unknown) && CancellationTokenSource == null);

	public ICommand StartServersCommand => new RelayCommand<object>(async delegate
	{
		bool processServersSequentially = ProcessServersSequentially;
		int sequentialProcessDelay = SequentialProcessDelay;
		await StartSelectedServersAsync(restart: false, processServersSequentially, sequentialProcessDelay, null);
	}, (object _) => ServerManager?.Servers != null && ServerManager.Servers.Count > 0 && ServerManager.Servers.Any((Server s) => s.Selected) && ServerManager.Servers.All((Server s) => s.Runtime.Status != ServerStatus.Unknown) && CancellationTokenSource == null);

	public ICommand StopServersCommand => new RelayCommand<object>(async delegate
	{
		bool processServersSequentially = ProcessServersSequentially;
		int sequentialProcessDelay = SequentialProcessDelay;
		string shutdownReason = ShutdownReason;
		await StopSelectedServersAsync(shutdown: false, processServersSequentially, sequentialProcessDelay, shutdownReason);
	}, (object _) => ServerManager?.Servers != null && ServerManager.Servers.Count > 0 && ServerManager.Servers.Any((Server s) => s.Selected) && ServerManager.Servers.All((Server s) => s.Runtime.Status != ServerStatus.Unknown) && CancellationTokenSource == null);

	public ICommand UpdateModsCommand => new RelayCommand<object>(async delegate
	{
		bool processServersSequentially = ProcessServersSequentially;
		int sequentialProcessDelay = SequentialProcessDelay;
		string shutdownReason = ShutdownReason;
		await UpdateSelectedServersAsync(updateModsOnly: true, processServersSequentially, sequentialProcessDelay, shutdownReason);
	}, (object _) => ServerManager?.Servers != null && ServerManager.Servers.Count > 0 && ServerManager.Servers.Any((Server s) => s.Selected) && ServerManager.Servers.All((Server s) => s.Runtime.Status != ServerStatus.Unknown) && CancellationTokenSource == null);

	public ICommand UpdateServersCommand => new RelayCommand<object>(async delegate
	{
		bool processServersSequentially = ProcessServersSequentially;
		int sequentialProcessDelay = SequentialProcessDelay;
		string shutdownReason = ShutdownReason;
		await UpdateSelectedServersAsync(updateModsOnly: false, processServersSequentially, sequentialProcessDelay, shutdownReason);
	}, (object _) => ServerManager?.Servers != null && ServerManager.Servers.Count > 0 && ServerManager.Servers.Any((Server s) => s.Selected) && ServerManager.Servers.All((Server s) => s.Runtime.Status != ServerStatus.Unknown) && CancellationTokenSource == null);

	public Server DraggedItem
	{
		get
		{
			return (Server)GetValue(DraggedItemProperty);
		}
		set
		{
			SetValue(DraggedItemProperty, value);
		}
	}

	public bool IsDragging { get; set; }

	public ServerMonitorWindow()
		: this(null)
	{
	}

	public ServerMonitorWindow(ServerManager serverManager)
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		ServerManager = serverManager;
		IsStandAloneWindow = serverManager == null;
		base.DataContext = this;
		SetWindowTitle();
		base.Left = Config.Default.ServerMonitorWindow_Left;
		base.Top = Config.Default.ServerMonitorWindow_Top;
		base.Height = Config.Default.ServerMonitorWindow_Height;
		base.Width = Config.Default.ServerMonitorWindow_Width;
		base.WindowState = Config.Default.ServerMonitorWindow_WindowState;
		GlobalizedApplication.Instance.GlobalizationManager.ResourceDictionaryChangedEvent += ResourceDictionaryChangedEvent;
		Windows.Add(this);
	}

	private void ServerMonitorWindow_Loaded(object sender, RoutedEventArgs e)
	{
		if (ServerManager == null)
		{
			ServerManager = ServerManager.Instance;
			TaskUtils.RunOnUIThreadAsync(delegate
			{
				foreach (string item in Directory.EnumerateFiles(Config.Default.ConfigDirectory, "*" + Config.Default.ProfileExtension))
				{
					try
					{
						ServerManager.Instance.AddFromPath(item);
					}
					catch (Exception ex)
					{
						MessageBox.Show(string.Format(_globalizer.GetResourceString("MainWindow_ProfileLoad_FailedLabel"), item, ex.Message, ex.StackTrace), _globalizer.GetResourceString("MainWindow_ProfileLoad_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Exclamation);
					}
				}
				ServerManager.Instance.SortServers();
				ServerManager.Instance.CheckProfiles();
			}).DoNotWait();
		}
		if (IsStandAloneWindow)
		{
			_versionChecker = new ActionQueue();
			_versionChecker.PostAction((Func<Task>)CheckForUpdates).DoNotWait();
		}
		_canExecuteChecker = new ActionQueue();
		_canExecuteChecker.PostAction((Func<Task>)RaiseCanExecuteChanged).DoNotWait();
	}

	private void ServerMonitorWindow_LocationChanged(object sender, EventArgs e)
	{
		if (base.WindowState == WindowState.Normal)
		{
			Config.Default.ServerMonitorWindow_Left = Math.Max(0.0, base.Left);
			Config.Default.ServerMonitorWindow_Top = Math.Max(0.0, base.Top);
		}
	}

	private void ServerMonitorWindow_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (base.WindowState != WindowState.Minimized)
		{
			Config.Default.ServerMonitorWindow_Height = e.NewSize.Height;
			Config.Default.ServerMonitorWindow_Width = e.NewSize.Width;
		}
	}

	private void ServerMonitorWindow_StateChanged(object sender, EventArgs e)
	{
		if (IsStandAloneWindow && Config.Default.MainWindow_MinimizeToTray && base.WindowState == WindowState.Minimized)
		{
			Hide();
		}
	}

	private void Window_Closed(object sender, EventArgs e)
	{
		Activate();
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		if (HasRunningCommands)
		{
			MessageBox.Show(_globalizer.GetResourceString("ServerMonitor_RunningProcesses_ConfirmLabel"), _globalizer.GetResourceString("ServerMonitor_RunningProcesses_ConfirmTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			e.Cancel = true;
			return;
		}
		if (base.OwnedWindows.OfType<ProgressWindow>().Any() && MessageBox.Show(_globalizer.GetResourceString("ServerMonitor_CloseWindow_ConfirmLabel"), _globalizer.GetResourceString("ServerMonitor_CloseWindow_ConfirmTitle"), MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
		{
			e.Cancel = true;
			return;
		}
		Windows.Remove(this);
		_versionChecker?.DisposeAsync().DoNotWait();
		_canExecuteChecker?.DisposeAsync().DoNotWait();
		base.OnClosing(e);
	}

	private void ResourceDictionaryChangedEvent(object source, ResourceDictionaryChangedEventArgs e)
	{
		SetWindowTitle();
	}

	private async void BackupServer_Click(object sender, RoutedEventArgs e)
	{
		Server server = (Server)((Button)e.Source).DataContext;
		if (server == null)
		{
			return;
		}
		try
		{
			ServerApp app = new ServerApp(resetStartTime: true)
			{
				DeleteOldBackupFiles = !Config.Default.AutoBackup_EnableBackup,
				SendEmails = false,
				OutputLogs = false,
				ServerProcess = ServerProcessType.Backup
			};
			ServerProfileSnapshot profile = ServerProfileSnapshot.Create(server.Profile);
			int num = await Task.Run(() => app.PerformProfileBackup(profile, CancellationToken.None));
			if (num != 0 && num != 99)
			{
				throw new ApplicationException($"An error occured during the backup process - ExitCode: {num}");
			}
			MessageBox.Show(_globalizer.GetResourceString("ServerSettings_BackupServer_SuccessfulLabel"), _globalizer.GetResourceString("ServerSettings_BackupServer_Title"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_BackupServer_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void CreateShortcut_Click(object sender, RoutedEventArgs e)
	{
		List<char> list = Path.GetInvalidFileNameChars().ToList();
		string name = _globalizer.GetResourceString("MainWindow_Title") + " - " + _globalizer.GetResourceString("ServerMonitor_Title");
		list.ForEach(delegate(char c)
		{
			name = name.Replace(c.ToString(), "");
		});
		string pathLink = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), name + ".lnk");
		string location = Assembly.GetExecutingAssembly().Location;
		WshShell wshShell = (WshShell)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("72C24DD5-D70A-438B-8A42-98424B88AFB8")));
		IWshShortcut obj = (IWshShortcut)(dynamic)wshShell.CreateShortcut(pathLink);
		obj.Description = name;
		obj.Arguments = "-sm";
		obj.IconLocation = location;
		obj.TargetPath = location;
		obj.WorkingDirectory = Path.GetDirectoryName(location);
		obj.Save();
	}

	private void OpenPlayerList_Click(object sender, RoutedEventArgs e)
	{
		Server server = (Server)((Button)e.Source).DataContext;
		if (server != null)
		{
			Window window = null;
			window = ((!server.Profile.RCONEnabled) ? ((Window)PlayerListWindow.GetWindowForServer(server)) : ((Window)RCONWindow.GetRCONForServer(server)));
			window.Closed += Window_Closed;
			window.Show();
			if (window.WindowState == WindowState.Minimized)
			{
				window.WindowState = WindowState.Normal;
			}
			window.Focus();
		}
	}

	private void OpenServerFolder_Click(object sender, RoutedEventArgs e)
	{
		Server server = (Server)((Button)e.Source).DataContext;
		if (server != null)
		{
			Process.Start("explorer.exe", server.Profile.InstallDirectory);
		}
	}

	private void PatchNotes_Click(object sender, RoutedEventArgs e)
	{
		string empty = string.Empty;
		empty = ((!App.Instance.BetaVersion) ? Config.Default.ServerManagerVersionFeedUrl : Config.Default.ServerManagerVersionBetaFeedUrl);
		if (!string.IsNullOrWhiteSpace(empty))
		{
			VersionFeedWindow versionFeedWindow = new VersionFeedWindow(empty);
			versionFeedWindow.Closed += Window_Closed;
			versionFeedWindow.Owner = this;
			versionFeedWindow.ShowDialog();
		}
		else
		{
			empty = ((!App.Instance.BetaVersion) ? Config.Default.LatestASMPatchNotesUrl : Config.Default.LatestASMBetaPatchNotesUrl);
			if (!string.IsNullOrWhiteSpace(empty))
			{
				Process.Start(empty);
			}
		}
	}

	private async void StartStopServer_Click(object sender, RoutedEventArgs e)
	{
		Server server = (Server)((Button)e.Source).DataContext;
		if (server != null)
		{
			await StartStopServerAsync(server);
		}
	}

	private async void UpdateServer_Click(object sender, RoutedEventArgs e)
	{
		Server server = (Server)((Button)e.Source).DataContext;
		if (server == null)
		{
			return;
		}
		switch (server.Runtime.Status)
		{
		case ServerStatus.Initializing:
		case ServerStatus.Running:
			if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_UpgradeServer_RunningLabel"), _globalizer.GetResourceString("ServerSettings_UpgradeServer_RunningTitle"), MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.No)
			{
				return;
			}
			break;
		case ServerStatus.Updating:
			return;
		}
		try
		{
			server.Profile.Save(updateFolderPermissions: false, updateSchedules: false, null);
			await UpdateServerAsync(server, establishLock: true, updateServer: true, Config.Default.ServerUpdate_UpdateModsWhenUpdatingServer, closeProgressWindow: false);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_UpdateServer_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private async void UpgradeApplication_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(string.Format(_globalizer.GetResourceString("MainWindow_Upgrade_Label"), LatestServerManagerVersion), _globalizer.GetResourceString("MainWindow_Upgrade_Title"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			OverlayMessage.Content = _globalizer.GetResourceString("MainWindow_OverlayMessage_UpgradeLabel");
			OverlayGrid.Visibility = Visibility.Visible;
			await Task.Delay(500);
			Process process = Process.GetCurrentProcess();
			if (process == null || process.HasExited)
			{
				throw new Exception("Application process could not be found or does not exist.");
			}
			string location = Assembly.GetEntryAssembly().Location;
			string updaterFile = Path.Combine(Path.GetDirectoryName(location), Config.Default.UpdaterFile);
			string newUpdaterFile = Path.Combine(Path.GetDirectoryName(location), "New" + Config.Default.UpdaterFile);
			if (File.Exists(newUpdaterFile))
			{
				try
				{
					File.Copy(newUpdaterFile, updaterFile, overwrite: true);
					await Task.Delay(1000);
					File.Delete(newUpdaterFile);
				}
				catch (Exception ex)
				{
					Logger.Debug("An error occurred trying to update the server manager updater. " + ex.Message);
				}
			}
			if (!File.Exists(updaterFile))
			{
				throw new FileNotFoundException("The updater application could not be found or does not exist.");
			}
			string[] value = new string[3]
			{
				process.Id.ToString().AsQuoted(),
				App.Instance.BetaVersion ? Config.Default.LatestASMBetaDownloadUrl.AsQuoted() : Config.Default.LatestASMDownloadUrl.AsQuoted(),
				Config.Default.UpdaterPrefix.AsQuoted()
			};
			if (Process.Start(new ProcessStartInfo
			{
				FileName = updaterFile.AsQuoted(),
				Arguments = string.Join(" ", value),
				UseShellExecute = true,
				CreateNoWindow = true
			}) == null)
			{
				throw new Exception("Could not restart application.");
			}
		}
		catch (Exception ex2)
		{
			MessageBox.Show(string.Format(_globalizer.GetResourceString("MainWindow_Upgrade_FailedLabel"), ex2.Message, ex2.StackTrace), _globalizer.GetResourceString("MainWindow_Upgrade_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			OverlayGrid.Visibility = Visibility.Collapsed;
		}
	}

	public void AddCriticalBlockContent(string message)
	{
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			Paragraph item = new Paragraph
			{
				Inlines = { (Inline)new ServerMonitorOutput_Critical(message) }
			};
			ConsoleContent.Blocks.Add(item);
		}).DoNotWait();
	}

	public void AddErrorBlockContent(string message)
	{
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			Paragraph item = new Paragraph
			{
				Inlines = { (Inline)new ServerMonitorOutput_Error(message) }
			};
			ConsoleContent.Blocks.Add(item);
		}).DoNotWait();
	}

	public void AddMessageBlockContent(string message)
	{
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			Paragraph item = new Paragraph
			{
				Inlines = { (Inline)new ServerMonitorOutput_Success(message) }
			};
			ConsoleContent.Blocks.Add(item);
		}).DoNotWait();
	}

	public void AddWarningBlockContent(string message)
	{
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			Paragraph item = new Paragraph
			{
				Inlines = { (Inline)new ServerMonitorOutput_Warning(message) }
			};
			ConsoleContent.Blocks.Add(item);
		}).DoNotWait();
	}

	public void ClearBlockContents()
	{
		ConsoleContent.Blocks.Clear();
	}

	private async Task CheckForUpdates()
	{
		Version newVersion = await NetworkUtils.GetLatestServerManagerVersion(App.Instance.BetaVersion ? Config.Default.LatestASMBetaVersionUrl : Config.Default.LatestASMVersionUrl);
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			try
			{
				Version result = new Version();
				Version.TryParse(App.Instance.Version, out result);
				LatestServerManagerVersion = newVersion;
				ShowUpdateButton = result < newVersion;
				Logger.Info("CheckForUpdates performed.");
			}
			catch (Exception)
			{
			}
		}).DoNotWait();
		await Task.Delay(Config.Default.UpdateCheckTime * 60 * 1000);
		_versionChecker?.PostAction((Func<Task>)CheckForUpdates).DoNotWait();
	}

	public static void CloseAllWindows()
	{
		ServerMonitorWindow[] array = Windows.ToArray();
		foreach (ServerMonitorWindow serverMonitorWindow in array)
		{
			if (serverMonitorWindow.IsLoaded)
			{
				serverMonitorWindow.Close();
			}
		}
		Windows.Clear();
	}

	public static ServerMonitorWindow GetWindow(ServerManager serverManager)
	{
		if (Windows.Count > 0)
		{
			return Windows[0];
		}
		return new ServerMonitorWindow(serverManager);
	}

	public async Task RaiseCanExecuteChanged()
	{
		await TaskUtils.RunOnUIThreadAsync(delegate
		{
			CommandManager.InvalidateRequerySuggested();
		});
		await Task.Delay(5000);
		_canExecuteChecker?.PostAction((Func<Task>)RaiseCanExecuteChanged).DoNotWait();
	}

	private void SetWindowTitle()
	{
		if (!string.IsNullOrWhiteSpace(App.Instance.Title))
		{
			base.Title = App.Instance.Title;
		}
		else
		{
			base.Title = _globalizer.GetResourceString("MainWindow_Title");
		}
		base.Title = base.Title + " - " + _globalizer.GetResourceString("ServerMonitor_Title");
		if (IsStandAloneWindow)
		{
			base.Title = base.Title + " - " + App.Instance.Version;
		}
	}

	private async Task StartStopServerAsync(Server server)
	{
		if (server == null)
		{
			return;
		}
		ServerRuntime runtime = server.Runtime;
		ServerProfile serverProfile = server.Profile;
		switch (server.Runtime.Status)
		{
		case ServerStatus.Initializing:
		case ServerStatus.Running:
			if (runtime.Status == ServerStatus.Initializing)
			{
				if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_StartServer_StartingLabel"), _globalizer.GetResourceString("ServerSettings_StartServer_StartingTitle"), MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.No)
				{
					try
					{
						PluginHelper.Instance.ProcessAlert(AlertType.Shutdown, serverProfile.ProfileName, Config.Default.Alert_ServerStopMessage);
						await Task.Delay(2000);
						await server.StopAsync();
					}
					catch (Exception ex2)
					{
						MessageBox.Show(ex2.Message, _globalizer.GetResourceString("ServerSettings_StopServer_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
					}
				}
				break;
			}
			try
			{
				ShutdownWindow shutdownWindow = ShutdownWindow.OpenShutdownWindow(server);
				if (shutdownWindow == null)
				{
					MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ShutdownServer_AlreadyOpenLabel"), _globalizer.GetResourceString("ServerSettings_ShutdownServer_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
					break;
				}
				shutdownWindow.Owner = Window.GetWindow(this);
				shutdownWindow.Closed += Window_Closed;
				shutdownWindow.Show();
			}
			catch (Exception ex3)
			{
				MessageBox.Show(ex3.Message, _globalizer.GetResourceString("ServerSettings_ShutdownServer_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			break;
		case ServerStatus.Stopped:
		{
			Mutex mutex = null;
			bool createdNew = false;
			try
			{
				mutex = new Mutex(initiallyOwned: true, ServerApp.GetMutexName(serverProfile.InstallDirectory), out createdNew);
				if (createdNew)
				{
					serverProfile.Save(updateFolderPermissions: false, updateSchedules: false, null);
					if ((Config.Default.ServerUpdate_OnServerStart && !(await UpdateServerAsync(server, establishLock: false, updateServer: true, Config.Default.ServerUpdate_UpdateModsWhenUpdatingServer, closeProgressWindow: true)) && MessageBox.Show(_globalizer.GetResourceString("ServerUpdate_WarningLabel"), _globalizer.GetResourceString("ServerUpdate_Title"), MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes) || (!serverProfile.Validate(forceValidate: false, out var validationMessage) && MessageBox.Show(_globalizer.GetResourceString("ProfileValidation_WarningLabel").Replace("{validateMessage}", validationMessage), _globalizer.GetResourceString("ProfileValidation_Title"), MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes))
					{
						break;
					}
					await server.StartAsync();
					string text = Config.Default.Alert_ServerStartedMessage;
					if (Config.Default.Alert_ServerStartedMessageIncludeIPandPort && !string.IsNullOrWhiteSpace(Config.Default.Alert_ServerStartedMessageIPandPort))
					{
						string text2 = Config.Default.Alert_ServerStartedMessageIPandPort.Replace("{ipaddress}", Config.Default.MachinePublicIP).Replace("{port}", serverProfile.QueryPort.ToString());
						text = text + " " + text2;
					}
					PluginHelper.Instance.ProcessAlert(AlertType.Startup, serverProfile.ProfileName, text);
					if (serverProfile.ForceRespawnDinos)
					{
						PluginHelper.Instance.ProcessAlert(AlertType.Startup, serverProfile.ProfileName, Config.Default.Alert_ForceRespawnDinos);
					}
					await Task.Delay(2000);
				}
				else
				{
					MessageBox.Show(_globalizer.GetResourceString("ServerSettings_StartServer_MutexFailedLabel"), _globalizer.GetResourceString("ServerSettings_StartServer_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_StartServer_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			finally
			{
				if (mutex != null && createdNew)
				{
					mutex.ReleaseMutex();
					mutex.Dispose();
				}
			}
			break;
		}
		}
	}

	private async Task<bool> UpdateServerAsync(Server server, bool establishLock, bool updateServer, bool updateMods, bool closeProgressWindow)
	{
		if (server == null)
		{
			return false;
		}
		if (_upgradeCancellationSource != null)
		{
			MessageBox.Show(_globalizer.GetResourceString("ServerMonitor_UpgradeServer_FailedLabel"), _globalizer.GetResourceString("ServerMonitor_UpgradeServer_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return false;
		}
		ProgressWindow window = null;
		Mutex mutex = null;
		bool createdNew = !establishLock;
		ServerProfile serverProfile = server.Profile;
		try
		{
			if (establishLock)
			{
				mutex = new Mutex(initiallyOwned: true, ServerApp.GetMutexName(serverProfile.InstallDirectory), out createdNew);
			}
			if (createdNew)
			{
				_upgradeCancellationSource = new CancellationTokenSource();
				window = new ProgressWindow(string.Format(_globalizer.GetResourceString("Progress_UpgradeServer_WindowTitle"), serverProfile.ProfileName))
				{
					Owner = Window.GetWindow(this)
				};
				window.Closed += Window_Closed;
				window.Show();
				await Task.Delay(1000);
				BranchSnapshot branch = BranchSnapshot.Create(serverProfile);
				return await server.UpgradeAsync(_upgradeCancellationSource.Token, updateServer, branch, validate: true, updateMods, delegate(int p, string m, bool n)
				{
					TaskUtils.RunOnUIThreadAsync(delegate
					{
						window?.AddMessage(m, n);
					}).DoNotWait();
				});
			}
			MessageBox.Show(_globalizer.GetResourceString("ServerSettings_UpgradeServer_MutexFailedLabel"), _globalizer.GetResourceString("ServerSettings_UpgradeServer_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return false;
		}
		catch (Exception ex)
		{
			if (window != null)
			{
				window.AddMessage(ex.Message);
				window.AddMessage(ex.StackTrace);
			}
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_UpgradeServer_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			return false;
		}
		finally
		{
			_upgradeCancellationSource = null;
			if (window != null)
			{
				window.CloseWindow();
				if (closeProgressWindow)
				{
					window.Close();
				}
			}
			if (mutex != null && createdNew)
			{
				mutex.ReleaseMutex();
				mutex.Dispose();
			}
		}
	}

	private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		ResetDragDrop();
		if (WindowUtils.TryFindFromPoint<DataGridCell>((UIElement)sender, e.GetPosition(ServersGrid)) == null)
		{
			DataGridRow dataGridRow = WindowUtils.TryFindFromPoint<DataGridRow>((UIElement)sender, e.GetPosition(ServersGrid));
			if (dataGridRow != null)
			{
				IsDragging = true;
				DraggedItem = (Server)dataGridRow.Item;
			}
		}
	}

	private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (!IsDragging)
		{
			if (popup.IsOpen)
			{
				popup.IsOpen = false;
			}
			return;
		}
		Server server = (Server)ServersGrid.SelectedItem;
		if (server == null || DraggedItem != server)
		{
			int newIndex = ServerManager.Servers.IndexOf(server);
			Move(DraggedItem, newIndex);
			ServersGrid.SelectedItem = DraggedItem;
		}
		ResetDragDrop();
	}

	private void OnMouseMove(object sender, MouseEventArgs e)
	{
		if (!IsDragging || e.LeftButton != MouseButtonState.Pressed)
		{
			if (popup.IsOpen)
			{
				popup.IsOpen = false;
			}
			return;
		}
		if (!popup.IsOpen)
		{
			ServersGrid.IsReadOnly = true;
			popup.IsOpen = true;
		}
		Size size = new Size(popup.ActualWidth, popup.ActualHeight);
		popup.PlacementRectangle = new Rect(e.GetPosition(this), size);
		Point position = e.GetPosition(ServersGrid);
		DataGridRow dataGridRow = WindowUtils.TryFindFromPoint<DataGridRow>(ServersGrid, position);
		if (dataGridRow != null)
		{
			ServersGrid.SelectedItem = dataGridRow.Item;
		}
	}

	public void Move(Server draggedItem, int newIndex)
	{
		if (draggedItem != null)
		{
			int num = ServerManager.Servers.IndexOf(draggedItem);
			if (num >= 0)
			{
				ServerManager.Servers.Move(num, newIndex);
				UpdateSequence();
			}
		}
	}

	private void ResetDragDrop()
	{
		IsDragging = false;
		popup.IsOpen = false;
		ServersGrid.IsReadOnly = false;
	}

	public void UpdateSequence()
	{
		foreach (Server server in ServerManager.Servers)
		{
			server.Profile.Sequence = ServerManager.Servers.IndexOf(server) + 1;
		}
	}

	private void SelectAllServers_Click(object sender, RoutedEventArgs e)
	{
		foreach (Server server in ServerManager.Servers)
		{
			server.Selected = true;
		}
	}

	private void UnselectAllServers_Click(object sender, RoutedEventArgs e)
	{
		foreach (Server server in ServerManager.Servers)
		{
			server.Selected = false;
		}
	}

	private async Task BackupSelectedServersAsync(bool processServersSequentially, int sequentialProcessDelay)
	{
		if (CancellationTokenSource != null)
		{
			return;
		}
		IEnumerable<Server> enumerable = ServerManager.Servers.Where((Server s) => s.Selected);
		if (enumerable.IsEmpty())
		{
			MessageBox.Show(_globalizer.GetResourceString("ServerMonitor_NoServersSelected_ErrorLabel"), _globalizer.GetResourceString("ServerMonitor_NoServersSelected_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		else
		{
			if (MessageBox.Show(_globalizer.GetResourceString("ServerMonitor_BackupServers_ConfirmLabel"), _globalizer.GetResourceString("ServerMonitor_BackupServers_ConfirmTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
			ClearBlockContents();
			List<ServerProfileSnapshot> list = new List<ServerProfileSnapshot>();
			foreach (Server item2 in enumerable)
			{
				if (_currentProfileCommands.ContainsKey(item2.Profile.ProfileID))
				{
					AddErrorBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_CommandRunningProfile"), _currentProfileCommands[item2.Profile.ProfileID], item2.Profile.ServerName));
					continue;
				}
				switch (item2.Runtime.Status)
				{
				case ServerStatus.Unknown:
				case ServerStatus.Stopping:
				case ServerStatus.Initializing:
				case ServerStatus.Updating:
				case ServerStatus.Uninstalled:
					AddErrorBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileBadStatus"), item2.Profile.ProfileName, item2.Runtime.StatusString));
					break;
				default:
					_currentProfileCommands.Add(item2.Profile.ProfileID, CommandType.Backup);
					list.Add(ServerProfileSnapshot.Create(item2.Profile));
					break;
				}
			}
			CancellationTokenSource = new CancellationTokenSource();
			CancellationToken token = CancellationTokenSource.Token;
			List<Task> list2 = new List<Task>();
			foreach (ServerProfileSnapshot profile in list)
			{
				ServerApp app = new ServerApp(resetStartTime: true)
				{
					OutputLogs = false,
					SendAlerts = true,
					SendEmails = false,
					ServerProcess = ServerProcessType.Backup,
					ServerStatusChangeCallback = delegate(ServerStatus serverStatus)
					{
						TaskUtils.RunOnUIThreadAsync(delegate
						{
							ServerManager.Instance.Servers.FirstOrDefault((Server s) => string.Equals(profile.ProfileId, s.Profile.ProfileID, StringComparison.OrdinalIgnoreCase))?.Runtime.UpdateServerStatus(serverStatus, serverStatus != ServerStatus.Unknown);
						}).Wait(token);
					}
				};
				Task item = new Task(delegate
				{
					AddMessageBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_BackupRequested"), profile.ServerName));
					app.PerformProfileBackup(profile, token);
					Task.Delay(5000).Wait();
					AddMessageBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_CommandComplete"), profile.ServerName));
					_currentProfileCommands.Remove(profile.ProfileId);
				}, token);
				list2.Add(item);
			}
			try
			{
				if (processServersSequentially)
				{
					foreach (Task item3 in list2)
					{
						token.ThrowIfCancellationRequested();
						item3.Start();
						await item3;
						await Task.Delay(sequentialProcessDelay * 1000, token);
					}
					return;
				}
				foreach (Task item4 in list2)
				{
					token.ThrowIfCancellationRequested();
					item4.Start();
				}
				await Task.WhenAll(list2);
			}
			catch (OperationCanceledException)
			{
				AddCriticalBlockContent(_globalizer.GetResourceString("ServerMonitor_ProcessServer_CancelledLabel"));
			}
			catch (Exception)
			{
			}
			finally
			{
				_currentProfileCommands.Clear();
				CancellationTokenSource?.Dispose();
				CancellationTokenSource = null;
			}
		}
	}

	private async Task StartSelectedServersAsync(bool restart, bool processServersSequentially, int sequentialProcessDelay, string shutdownReason)
	{
		if (CancellationTokenSource != null)
		{
			return;
		}
		IEnumerable<Server> enumerable = ServerManager.Servers.Where((Server s) => s.Selected);
		if (enumerable.IsEmpty())
		{
			MessageBox.Show(_globalizer.GetResourceString("ServerMonitor_NoServersSelected_ErrorLabel"), _globalizer.GetResourceString("ServerMonitor_NoServersSelected_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		else
		{
			if (MessageBox.Show(_globalizer.GetResourceString("ServerMonitor_StartServers_ConfirmLabel"), _globalizer.GetResourceString("ServerMonitor_StartServers_ConfirmTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
			ClearBlockContents();
			List<ServerProfileSnapshot> list = new List<ServerProfileSnapshot>();
			foreach (Server item3 in enumerable)
			{
				if (_currentProfileCommands.ContainsKey(item3.Profile.ProfileID))
				{
					AddErrorBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_CommandRunningProfile"), _currentProfileCommands[item3.Profile.ProfileID], item3.Profile.ServerName));
					continue;
				}
				switch (item3.Runtime.Status)
				{
				case ServerStatus.Unknown:
				case ServerStatus.Stopping:
				case ServerStatus.Initializing:
				case ServerStatus.Uninstalled:
					AddErrorBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileBadStatus"), item3.Profile.ProfileName, item3.Runtime.StatusString));
					continue;
				case ServerStatus.Running:
					if (!restart)
					{
						AddErrorBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileBadStatus"), item3.Profile.ProfileName, item3.Runtime.StatusString));
						continue;
					}
					break;
				case ServerStatus.Updating:
					AddErrorBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileUpdating"), item3.Profile.ProfileName));
					continue;
				}
				_currentProfileCommands.Add(item3.Profile.ProfileID, restart ? CommandType.Restart : CommandType.Start);
				ServerProfileSnapshot item = ServerProfileSnapshot.Create(item3.Profile);
				list.Add(item);
			}
			CancellationTokenSource = new CancellationTokenSource();
			CancellationToken token = CancellationTokenSource.Token;
			List<Task> list2 = new List<Task>();
			foreach (ServerProfileSnapshot profile in list)
			{
				ServerApp app = new ServerApp(resetStartTime: true)
				{
					OutputLogs = false,
					SendAlerts = true,
					SendEmails = false,
					ShutdownReason = shutdownReason,
					ServerProcess = ServerProcessType.Restart,
					RestartIfShutdown = true,
					ServerStatusChangeCallback = delegate(ServerStatus serverStatus)
					{
						TaskUtils.RunOnUIThreadAsync(delegate
						{
							ServerManager.Instance.Servers.FirstOrDefault((Server s) => string.Equals(profile.ProfileId, s.Profile.ProfileID, StringComparison.OrdinalIgnoreCase))?.Runtime.UpdateServerStatus(serverStatus, serverStatus != ServerStatus.Unknown);
						}).Wait(token);
					}
				};
				Task item2 = new Task(delegate
				{
					if (restart)
					{
						AddMessageBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_RestartRequested"), profile.ServerName));
					}
					else
					{
						AddMessageBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_StartRequested"), profile.ServerName));
					}
					app.PerformProfileShutdown(profile, performRestart: true, ServerUpdateType.None, checkGracePeriod: false, steamCmdRemoveQuit: false, token);
					Task.Delay(5000).Wait();
					AddMessageBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_CommandComplete"), profile.ServerName));
					_currentProfileCommands.Remove(profile.ProfileId);
				}, token);
				list2.Add(item2);
			}
			try
			{
				if (processServersSequentially)
				{
					foreach (Task item4 in list2)
					{
						token.ThrowIfCancellationRequested();
						item4.Start();
						await item4;
						await Task.Delay(sequentialProcessDelay * 1000, token);
					}
					return;
				}
				foreach (Task item5 in list2)
				{
					token.ThrowIfCancellationRequested();
					item5.Start();
				}
				await Task.WhenAll(list2);
			}
			catch (OperationCanceledException)
			{
				AddCriticalBlockContent(_globalizer.GetResourceString("ServerMonitor_ProcessServer_CancelledLabel"));
			}
			catch (Exception)
			{
			}
			finally
			{
				_currentProfileCommands.Clear();
				CancellationTokenSource?.Dispose();
				CancellationTokenSource = null;
			}
		}
	}

	private async Task StopSelectedServersAsync(bool shutdown, bool processServersSequentially, int sequentialProcessDelay, string shutdownReason)
	{
		if (CancellationTokenSource != null)
		{
			return;
		}
		IEnumerable<Server> enumerable = ServerManager.Servers.Where((Server s) => s.Selected);
		if (enumerable.IsEmpty())
		{
			MessageBox.Show(_globalizer.GetResourceString("ServerMonitor_NoServersSelected_ErrorLabel"), _globalizer.GetResourceString("ServerMonitor_NoServersSelected_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		else
		{
			if ((shutdown ? MessageBox.Show(_globalizer.GetResourceString("ServerMonitor_ShutdownServers_ConfirmLabel"), _globalizer.GetResourceString("ServerMonitor_ShutdownServers_ConfirmTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) : MessageBox.Show(_globalizer.GetResourceString("ServerMonitor_StopServers_ConfirmLabel"), _globalizer.GetResourceString("ServerMonitor_StopServers_ConfirmTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question)) != MessageBoxResult.Yes)
			{
				return;
			}
			ClearBlockContents();
			List<ServerProfileSnapshot> list = new List<ServerProfileSnapshot>();
			foreach (Server item2 in enumerable)
			{
				if (_currentProfileCommands.ContainsKey(item2.Profile.ProfileID))
				{
					AddErrorBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_CommandRunningProfile"), _currentProfileCommands[item2.Profile.ProfileID], item2.Profile.ServerName));
					continue;
				}
				switch (item2.Runtime.Status)
				{
				case ServerStatus.Unknown:
				case ServerStatus.Stopping:
				case ServerStatus.Stopped:
				case ServerStatus.Uninstalled:
					AddErrorBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileBadStatus"), item2.Profile.ProfileName, item2.Runtime.StatusString));
					continue;
				case ServerStatus.Initializing:
					if (shutdown)
					{
						AddErrorBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileBadStatus"), item2.Profile.ProfileName, item2.Runtime.StatusString));
						continue;
					}
					break;
				case ServerStatus.Updating:
					AddErrorBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileUpdating"), item2.Profile.ProfileName));
					continue;
				}
				_currentProfileCommands.Add(item2.Profile.ProfileID, CommandType.Stop);
				list.Add(ServerProfileSnapshot.Create(item2.Profile));
			}
			CancellationTokenSource = new CancellationTokenSource();
			CancellationToken token = CancellationTokenSource.Token;
			List<Task> list2 = new List<Task>();
			foreach (ServerProfileSnapshot profile in list)
			{
				ServerApp app = new ServerApp(resetStartTime: true)
				{
					BackupWorldFile = shutdown,
					OutputLogs = false,
					PerformWorldSave = shutdown,
					SendAlerts = true,
					SendEmails = false,
					ShutdownReason = shutdownReason,
					ServerProcess = (shutdown ? ServerProcessType.Shutdown : ServerProcessType.Stop),
					RestartIfShutdown = false,
					ServerStatusChangeCallback = delegate(ServerStatus serverStatus)
					{
						TaskUtils.RunOnUIThreadAsync(delegate
						{
							ServerManager.Instance.Servers.FirstOrDefault((Server s) => string.Equals(profile.ProfileId, s.Profile.ProfileID, StringComparison.OrdinalIgnoreCase))?.Runtime.UpdateServerStatus(serverStatus, serverStatus != ServerStatus.Unknown);
						}).Wait(token);
					}
				};
				if (!shutdown)
				{
					app.ShutdownInterval = 0;
				}
				Task item = new Task(delegate
				{
					if (shutdown)
					{
						AddMessageBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_ShutdownRequested"), profile.ServerName));
					}
					else
					{
						AddMessageBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_StopRequested"), profile.ServerName));
					}
					app.PerformProfileShutdown(profile, performRestart: false, ServerUpdateType.None, checkGracePeriod: false, steamCmdRemoveQuit: false, token);
					Task.Delay(5000).Wait();
					AddMessageBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_CommandComplete"), profile.ServerName));
					_currentProfileCommands.Remove(profile.ProfileId);
				}, token);
				list2.Add(item);
			}
			try
			{
				if (processServersSequentially)
				{
					foreach (Task item3 in list2)
					{
						token.ThrowIfCancellationRequested();
						item3.Start();
						await item3;
						await Task.Delay(sequentialProcessDelay * 1000, token);
					}
					return;
				}
				foreach (Task item4 in list2)
				{
					token.ThrowIfCancellationRequested();
					item4.Start();
				}
				await Task.WhenAll(list2);
			}
			catch (OperationCanceledException)
			{
				AddCriticalBlockContent(_globalizer.GetResourceString("ServerMonitor_ProcessServer_CancelledLabel"));
			}
			catch (Exception)
			{
			}
			finally
			{
				_currentProfileCommands.Clear();
				CancellationTokenSource?.Dispose();
				CancellationTokenSource = null;
			}
		}
	}

	private async Task UpdateSelectedServersAsync(bool updateModsOnly, bool processServersSequentially, int sequentialProcessDelay, string shutdownReason)
	{
		if (CancellationTokenSource != null)
		{
			return;
		}
		IEnumerable<Server> enumerable = ServerManager.Servers.Where((Server s) => s.Selected);
		if (enumerable.IsEmpty())
		{
			MessageBox.Show(_globalizer.GetResourceString("ServerMonitor_NoServersSelected_ErrorLabel"), _globalizer.GetResourceString("ServerMonitor_NoServersSelected_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		else
		{
			if (MessageBox.Show(_globalizer.GetResourceString("ServerMonitor_UpdateServers_ConfirmLabel"), _globalizer.GetResourceString("ServerMonitor_UpdateServers_ConfirmTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
			ClearBlockContents();
			List<ServerProfileSnapshot> list = new List<ServerProfileSnapshot>();
			foreach (Server item3 in enumerable)
			{
				if (_currentProfileCommands.ContainsKey(item3.Profile.ProfileID))
				{
					AddErrorBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_CommandRunningProfile"), _currentProfileCommands[item3.Profile.ProfileID], item3.Profile.ServerName));
					continue;
				}
				switch (item3.Runtime.Status)
				{
				case ServerStatus.Unknown:
				case ServerStatus.Stopping:
				case ServerStatus.Initializing:
					AddErrorBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileBadStatus"), item3.Profile.ProfileName, item3.Runtime.StatusString));
					continue;
				case ServerStatus.Updating:
					AddErrorBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileUpdating"), item3.Profile.ProfileName));
					continue;
				}
				_currentProfileCommands.Add(item3.Profile.ProfileID, CommandType.Update);
				ServerProfileSnapshot item = ServerProfileSnapshot.Create(item3.Profile);
				list.Add(item);
			}
			CancellationTokenSource = new CancellationTokenSource();
			CancellationToken token = CancellationTokenSource.Token;
			List<Task> list2 = new List<Task>();
			foreach (ServerProfileSnapshot profile in list)
			{
				ServerApp app = new ServerApp(resetStartTime: true)
				{
					OutputLogs = false,
					SendAlerts = true,
					SendEmails = false,
					ShutdownReason = shutdownReason,
					ServerProcess = ServerProcessType.Update,
					RestartIfShutdown = false,
					ServerStatusChangeCallback = delegate(ServerStatus serverStatus)
					{
						TaskUtils.RunOnUIThreadAsync(delegate
						{
							ServerManager.Instance.Servers.FirstOrDefault((Server s) => string.Equals(profile.ProfileId, s.Profile.ProfileID, StringComparison.OrdinalIgnoreCase))?.Runtime.UpdateServerStatus(serverStatus, serverStatus != ServerStatus.Unknown);
						}).Wait(token);
					}
				};
				Task item2 = new Task(delegate
				{
					AddMessageBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_UpdateRequested"), profile.ServerName));
					app.PerformProfileShutdown(profile, performRestart: true, updateModsOnly ? ServerUpdateType.Mods : ServerUpdateType.ServerAndMods, checkGracePeriod: false, steamCmdRemoveQuit: false, token);
					Task.Delay(5000).Wait();
					AddMessageBlockContent(string.Format(_globalizer.GetResourceString("DiscordBot_CommandComplete"), profile.ServerName));
					_currentProfileCommands.Remove(profile.ProfileId);
				}, token);
				list2.Add(item2);
			}
			try
			{
				if (processServersSequentially)
				{
					foreach (Task item4 in list2)
					{
						token.ThrowIfCancellationRequested();
						item4.Start();
						await item4;
						await Task.Delay(sequentialProcessDelay * 1000, token);
					}
					return;
				}
				foreach (Task item5 in list2)
				{
					token.ThrowIfCancellationRequested();
					item5.Start();
				}
				await Task.WhenAll(list2);
			}
			catch (OperationCanceledException)
			{
				AddCriticalBlockContent(_globalizer.GetResourceString("ServerMonitor_ProcessServer_CancelledLabel"));
			}
			catch (Exception)
			{
			}
			finally
			{
				_currentProfileCommands.Clear();
				CancellationTokenSource?.Dispose();
				CancellationTokenSource = null;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/servermonitorwindow.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			ServerMonitorUI = (ServerMonitorWindow)target;
			ServerMonitorUI.Loaded += ServerMonitorWindow_Loaded;
			ServerMonitorUI.SizeChanged += ServerMonitorWindow_SizeChanged;
			ServerMonitorUI.StateChanged += ServerMonitorWindow_StateChanged;
			ServerMonitorUI.LocationChanged += ServerMonitorWindow_LocationChanged;
			break;
		case 2:
			((Grid)target).MouseLeftButtonUp += OnMouseLeftButtonUp;
			((Grid)target).MouseMove += OnMouseMove;
			break;
		case 3:
			dockPanel = (DockPanel)target;
			break;
		case 4:
			((Button)target).Click += CreateShortcut_Click;
			break;
		case 5:
			((Button)target).Click += SelectAllServers_Click;
			break;
		case 6:
			((Button)target).Click += UnselectAllServers_Click;
			break;
		case 7:
			((Button)target).Click += UpgradeApplication_Click;
			break;
		case 8:
			((Button)target).Click += PatchNotes_Click;
			break;
		case 9:
			ShutdownReasonTextBox = (TextBox)target;
			break;
		case 10:
			ServersGrid = (DataGrid)target;
			ServersGrid.PreviewMouseLeftButtonDown += OnMouseLeftButtonDown;
			break;
		case 16:
			ConsoleContent = (FlowDocument)target;
			break;
		case 17:
			popup = (Popup)target;
			break;
		case 18:
			OverlayGrid = (Grid)target;
			break;
		case 19:
			OverlayMessage = (Label)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IStyleConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 11:
			((Button)target).Click += StartStopServer_Click;
			break;
		case 12:
			((Button)target).Click += UpdateServer_Click;
			break;
		case 13:
			((Button)target).Click += OpenPlayerList_Click;
			break;
		case 14:
			((Button)target).Click += BackupServer_Click;
			break;
		case 15:
			((Button)target).Click += OpenServerFolder_Click;
			break;
		}
	}
}
