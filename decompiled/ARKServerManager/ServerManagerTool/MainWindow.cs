using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using EO.Wpf;
using Microsoft.Win32.TaskScheduler;
using NLog;
using ServerManagerTool.Common;
using ServerManagerTool.Common.Enums;
using ServerManagerTool.Common.Lib;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.DiscordBot.Enums;
using ServerManagerTool.Lib;
using ServerManagerTool.Plugin.Common;
using ServerManagerTool.Utils;
using ServerManagerTool.Windows;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class MainWindow : Window, IComponentConnector
{
	private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	private readonly ActionQueue versionChecker;

	private readonly ActionQueue scheduledTaskChecker;

	private readonly ActionQueue discordBotChecker;

	private bool discordBotStateClicked;

	public static readonly DependencyProperty AppInstanceProperty = DependencyProperty.Register("AppInstance", typeof(App), typeof(MainWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty ConfigProperty = DependencyProperty.Register("Config", typeof(Config), typeof(MainWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty CommonConfigProperty = DependencyProperty.Register("CommonConfig", typeof(CommonConfig), typeof(MainWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty ServerManagerProperty = DependencyProperty.Register("ServerManager", typeof(ServerManager), typeof(MainWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty AutoBackupStateProperty = DependencyProperty.Register("AutoBackupState", typeof(TaskState), typeof(MainWindow), new PropertyMetadata(TaskState.Unknown));

	public static readonly DependencyProperty AutoBackupStateStringProperty = DependencyProperty.Register("AutoBackupStateString", typeof(string), typeof(MainWindow), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty AutoBackupNextRunTimeProperty = DependencyProperty.Register("AutoBackupNextRunTime", typeof(string), typeof(MainWindow), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty AutoUpdateStateProperty = DependencyProperty.Register("AutoUpdateState", typeof(TaskState), typeof(MainWindow), new PropertyMetadata(TaskState.Unknown));

	public static readonly DependencyProperty AutoUpdateStateStringProperty = DependencyProperty.Register("AutoUpdateStateString", typeof(string), typeof(MainWindow), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty AutoUpdateNextRunTimeProperty = DependencyProperty.Register("AutoUpdateNextRunTime", typeof(string), typeof(MainWindow), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty DiscordBotStateProperty = DependencyProperty.Register("DiscordBotState", typeof(BotState), typeof(MainWindow), new PropertyMetadata(BotState.Unknown));

	public static readonly DependencyProperty DiscordBotStateStringProperty = DependencyProperty.Register("DiscordBotStateString", typeof(string), typeof(MainWindow), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty IsIpValidProperty = DependencyProperty.Register("IsIpValid", typeof(bool), typeof(MainWindow), new PropertyMetadata(false));

	public static readonly DependencyProperty LatestServerManagerVersionProperty = DependencyProperty.Register("LatestServerManagerVersion", typeof(Version), typeof(MainWindow), new PropertyMetadata(new Version()));

	public static readonly DependencyProperty NewServerManagerAvailableProperty = DependencyProperty.Register("NewServerManagerAvailable", typeof(bool), typeof(MainWindow), new PropertyMetadata(false));

	internal MainWindow Main;

	internal DockPanel dockPanel;

	internal TextBox MachinePublicIPTextBox;

	internal EO.Wpf.TabControl Tabs;

	internal Grid OverlayGrid;

	internal Label OverlayMessage;

	private bool _contentLoaded;

	public App AppInstance
	{
		get
		{
			return GetValue(AppInstanceProperty) as App;
		}
		set
		{
			SetValue(AppInstanceProperty, value);
		}
	}

	public Config Config
	{
		get
		{
			return GetValue(ConfigProperty) as Config;
		}
		set
		{
			SetValue(ConfigProperty, value);
		}
	}

	public CommonConfig CommonConfig
	{
		get
		{
			return GetValue(CommonConfigProperty) as CommonConfig;
		}
		set
		{
			SetValue(CommonConfigProperty, value);
		}
	}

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

	public TaskState AutoBackupState
	{
		get
		{
			return (TaskState)GetValue(AutoBackupStateProperty);
		}
		set
		{
			SetValue(AutoBackupStateProperty, value);
		}
	}

	public string AutoBackupStateString
	{
		get
		{
			return (string)GetValue(AutoBackupStateStringProperty);
		}
		set
		{
			SetValue(AutoBackupStateStringProperty, value);
		}
	}

	public string AutoBackupNextRunTime
	{
		get
		{
			return (string)GetValue(AutoBackupNextRunTimeProperty);
		}
		set
		{
			SetValue(AutoBackupNextRunTimeProperty, value);
		}
	}

	public TaskState AutoUpdateState
	{
		get
		{
			return (TaskState)GetValue(AutoUpdateStateProperty);
		}
		set
		{
			SetValue(AutoUpdateStateProperty, value);
		}
	}

	public string AutoUpdateStateString
	{
		get
		{
			return (string)GetValue(AutoUpdateStateStringProperty);
		}
		set
		{
			SetValue(AutoUpdateStateStringProperty, value);
		}
	}

	public string AutoUpdateNextRunTime
	{
		get
		{
			return (string)GetValue(AutoUpdateNextRunTimeProperty);
		}
		set
		{
			SetValue(AutoUpdateNextRunTimeProperty, value);
		}
	}

	public BotState DiscordBotState
	{
		get
		{
			return (BotState)GetValue(DiscordBotStateProperty);
		}
		set
		{
			SetValue(DiscordBotStateProperty, value);
		}
	}

	public string DiscordBotStateString
	{
		get
		{
			return (string)GetValue(DiscordBotStateStringProperty);
		}
		set
		{
			SetValue(DiscordBotStateStringProperty, value);
		}
	}

	public bool IsAdministrator { get; set; }

	public bool IsIpValid
	{
		get
		{
			return (bool)GetValue(IsIpValidProperty);
		}
		set
		{
			SetValue(IsIpValidProperty, value);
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

	public bool NewServerManagerAvailable
	{
		get
		{
			return (bool)GetValue(NewServerManagerAvailableProperty);
		}
		set
		{
			SetValue(NewServerManagerAvailableProperty, value);
		}
	}

	public ICommand ShowWindowCommand => new RelayCommand<object>(delegate
	{
		Show();
		base.WindowState = WindowState.Normal;
		Activate();
	}, (object parameter) => true);

	public ICommand StatusButtonCommand => new RelayCommand<Server>(delegate(Server server)
	{
		if (Config.Default.ServerStatus_EnableActions)
		{
			switch (server.Runtime.Status)
			{
			case ServerStatus.Stopped:
				if (!Config.Default.ServerStatus_ShowActionConfirmation || MessageBox.Show(_globalizer.GetResourceString("MainWindow_ServerStatus_StartServerActionLabel"), _globalizer.GetResourceString("MainWindow_ServerStatus_StartServerActionTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
				{
					StartServerAsync(server).DoNotWait();
				}
				break;
			case ServerStatus.Running:
				if (!Config.Default.ServerStatus_ShowActionConfirmation || MessageBox.Show(_globalizer.GetResourceString("MainWindow_ServerStatus_ShutdownServerActionLabel"), _globalizer.GetResourceString("MainWindow_ServerStatus_ShutdownServerActionTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
				{
					ShutdownServerAsync(server).DoNotWait();
				}
				break;
			}
		}
	}, (Server server) => server != null && server.Profile != null && server.Runtime != null);

	public MainWindow()
	{
		AppInstance = App.Instance;
		Config = Config.Default;
		CommonConfig = CommonConfig.Default;
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		ServerManager = ServerManager.Instance;
		base.DataContext = this;
		versionChecker = new ActionQueue();
		scheduledTaskChecker = new ActionQueue();
		discordBotChecker = new ActionQueue();
		IsAdministrator = SecurityUtils.IsAdministrator();
		if (!string.IsNullOrWhiteSpace(App.Instance.Title))
		{
			base.Title = App.Instance.Title;
		}
		else if (IsAdministrator)
		{
			base.Title = _globalizer.GetResourceString("MainWindow_TitleWithAdmin");
		}
		else
		{
			base.Title = _globalizer.GetResourceString("MainWindow_Title");
		}
		base.Left = Config.Default.MainWindow_Left;
		base.Top = Config.Default.MainWindow_Top;
		base.Height = Config.Default.MainWindow_Height;
		base.Width = Config.Default.MainWindow_Width;
		base.WindowState = Config.Default.MainWindow_WindowState;
		GlobalizedApplication.Instance.GlobalizationManager.ResourceDictionaryChangedEvent += ResourceDictionaryChangedEvent;
	}

	private void MainWindow_Loaded(object sender, RoutedEventArgs e)
	{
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
			Tabs.SelectedIndex = 0;
		}).DoNotWait();
		versionChecker.PostAction((Func<System.Threading.Tasks.Task>)CheckForUpdates).DoNotWait();
		scheduledTaskChecker.PostAction((Func<System.Threading.Tasks.Task>)CheckForScheduledTasks).DoNotWait();
		discordBotChecker.PostAction((Func<System.Threading.Tasks.Task>)CheckForDiscordBot).DoNotWait();
	}

	private void MainWindow_LocationChanged(object sender, EventArgs e)
	{
		if (base.WindowState == WindowState.Normal)
		{
			Config.Default.MainWindow_Left = Math.Max(0.0, base.Left);
			Config.Default.MainWindow_Top = Math.Max(0.0, base.Top);
		}
	}

	private void MainWindow_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (base.WindowState == WindowState.Normal)
		{
			Config.Default.MainWindow_Height = e.NewSize.Height;
			Config.Default.MainWindow_Width = e.NewSize.Width;
		}
	}

	private void MainWindow_StateChanged(object sender, EventArgs e)
	{
		if (Config.Default.MainWindow_MinimizeToTray && base.WindowState == WindowState.Minimized)
		{
			Hide();
		}
	}

	private void Window_Closed(object sender, EventArgs e)
	{
		if (sender is Window window)
		{
			window.Closed -= Window_Closed;
		}
		Activate();
	}

	protected override void OnClosed(EventArgs e)
	{
		GlobalizedApplication.Instance.GlobalizationManager.ResourceDictionaryChangedEvent -= ResourceDictionaryChangedEvent;
		base.OnClosed(e);
	}

	protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
	{
		if (DiscordBotHelper.HasRunningCommands && MessageBox.Show(_globalizer.GetResourceString("MainWindow_DiscordBot_RunningCommandsLabel"), _globalizer.GetResourceString("MainWindow_DiscordBot_RunningCommandsTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
		{
			e.Cancel = true;
			return;
		}
		base.OnClosing(e);
		RCONWindow.CloseAllWindows();
		PlayerListWindow.CloseAllWindows();
		ServerMonitorWindow.CloseAllWindows();
		versionChecker.DisposeAsync().DoNotWait();
	}

	private void ResourceDictionaryChangedEvent(object source, ResourceDictionaryChangedEventArgs e)
	{
		if (IsAdministrator)
		{
			base.Title = _globalizer.GetResourceString("MainWindow_TitleWithAdmin");
		}
		else
		{
			base.Title = _globalizer.GetResourceString("MainWindow_Title");
		}
		versionChecker.PostAction((Func<System.Threading.Tasks.Task>)CheckForUpdates).DoNotWait();
		scheduledTaskChecker.PostAction((Func<System.Threading.Tasks.Task>)CheckForScheduledTasks).DoNotWait();
		discordBotChecker.PostAction((Func<System.Threading.Tasks.Task>)CheckForDiscordBot).DoNotWait();
	}

	private void PatchNotes_Click(object sender, RoutedEventArgs e)
	{
		string empty = string.Empty;
		empty = ((!AppInstance.BetaVersion) ? Config.Default.ServerManagerVersionFeedUrl : Config.Default.ServerManagerVersionBetaFeedUrl);
		if (!string.IsNullOrWhiteSpace(empty))
		{
			VersionFeedWindow versionFeedWindow = new VersionFeedWindow(empty);
			versionFeedWindow.Closed += Window_Closed;
			versionFeedWindow.Owner = this;
			versionFeedWindow.ShowDialog();
		}
		else
		{
			empty = ((!AppInstance.BetaVersion) ? Config.Default.LatestASMPatchNotesUrl : Config.Default.LatestASMBetaPatchNotesUrl);
			if (!string.IsNullOrWhiteSpace(empty))
			{
				Process.Start(empty);
			}
		}
	}

	private void Donate_Click(object sender, RoutedEventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(Config.Default.DonationUrl) && MessageBox.Show(_globalizer.GetResourceString("MainWindow_Donate_Label"), _globalizer.GetResourceString("MainWindow_Donate_Title"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Process.Start(Config.Default.DonationUrl);
		}
	}

	private void Help_Click(object sender, RoutedEventArgs args)
	{
		if (!string.IsNullOrWhiteSpace(Config.Default.HelpUrl))
		{
			Process.Start(Config.Default.HelpUrl);
		}
	}

	private void OpenLogFolder_Click(object sender, RoutedEventArgs e)
	{
		string text = App.GetLogFolder();
		if (!Directory.Exists(text))
		{
			text = Config.Default.DataDir;
		}
		Process.Start("explorer.exe", text);
	}

	private void RCON_Click(object sender, RoutedEventArgs e)
	{
		OpenRCONWindow openRCONWindow = new OpenRCONWindow();
		openRCONWindow.Closed += Window_Closed;
		openRCONWindow.Owner = this;
		openRCONWindow.ShowDialog();
	}

	private async void RefreshPublicIP_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await App.DiscoverMachinePublicIPAsync(forceOverride: true);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Refresh Public IP Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void Settings_Click(object sender, RoutedEventArgs args)
	{
		SettingsWindow settingsWindow = new SettingsWindow();
		settingsWindow.Closed += Window_Closed;
		settingsWindow.Owner = this;
		settingsWindow.ShowDialog();
	}

	private void GameData_Click(object sender, RoutedEventArgs e)
	{
		GameDataWindow gameDataWindow = new GameDataWindow();
		gameDataWindow.Closed += Window_Closed;
		gameDataWindow.Owner = this;
		gameDataWindow.ShowDialog();
	}

	private void Plugins_Click(object sender, RoutedEventArgs e)
	{
		PluginsWindow pluginsWindow = new PluginsWindow();
		pluginsWindow.Closed += Window_Closed;
		pluginsWindow.Owner = this;
		pluginsWindow.ShowDialog();
	}

	private void ServerMonitor_Click(object sender, RoutedEventArgs e)
	{
		ServerMonitorWindow window = ServerMonitorWindow.GetWindow(ServerManager);
		window.Closed += Window_Closed;
		window.Show();
		if (window.WindowState == WindowState.Minimized)
		{
			window.WindowState = WindowState.Normal;
		}
		window.Focus();
	}

	private async void SteamCMD_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("MainWindow_SteamCmd_Label"), _globalizer.GetResourceString("MainWindow_SteamCmd_Title"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		ProgressWindow window = null;
		try
		{
			SteamCmdUpdater updater = new SteamCmdUpdater();
			CancellationTokenSource cancelSource = new CancellationTokenSource();
			window = new ProgressWindow(_globalizer.GetResourceString("Progress_ReinstallSteamCmd_WindowTitle"));
			window.Closed += Window_Closed;
			window.Owner = this;
			window.Show();
			await System.Threading.Tasks.Task.Delay(1000);
			await updater.ReinstallSteamCmdAsync(Config.Default.DataDir, new Progress<SteamCmdUpdater.Update>(delegate(SteamCmdUpdater.Update u)
			{
				string text2 = (string.IsNullOrWhiteSpace(u.StatusKey) ? null : _globalizer.GetResourceString(u.StatusKey));
				string message = ((text2 != null) ? ("[UPDATER] " + text2) : u.StatusKey);
				window?.AddMessage(message);
				if (u.FailureText != null)
				{
					message = string.Format(_globalizer.GetResourceString("MainWindow_SteamCmd_FailedLabel"), u.FailureText);
					window?.AddMessage(message);
					MessageBox.Show(message, _globalizer.GetResourceString("MainWindow_SteamCmd_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
				}
			}), cancelSource.Token);
		}
		catch (Exception ex)
		{
			string text = string.Format(_globalizer.GetResourceString("MainWindow_SteamCmd_FailedLabel"), ex.Message);
			window?.AddMessage(text);
			MessageBox.Show(text, _globalizer.GetResourceString("MainWindow_SteamCmd_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			if (window != null)
			{
				window.CloseWindow();
			}
		}
	}

	private async void Upgrade_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(string.Format(_globalizer.GetResourceString("MainWindow_Upgrade_Label"), LatestServerManagerVersion), _globalizer.GetResourceString("MainWindow_Upgrade_Title"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			OverlayMessage.Content = _globalizer.GetResourceString("MainWindow_OverlayMessage_UpgradeLabel");
			OverlayGrid.Visibility = Visibility.Visible;
			await System.Threading.Tasks.Task.Delay(500);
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
					await System.Threading.Tasks.Task.Delay(1000);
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

	private void Discord_Click(object sender, RoutedEventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(Config.Default.DiscordUrl))
		{
			Process.Start(Config.Default.DiscordUrl);
		}
	}

	public void Servers_AddNew(object sender, NewItemRequestedEventArgs e)
	{
		int selectedIndex = ServerManager.AddNew();
		((EO.Wpf.TabControl)e.Source).SelectedIndex = selectedIndex;
	}

	public void Servers_Remove(object sender, TabItemCloseEventArgs args)
	{
		args.Canceled = true;
		Server server = ServerManager.Instance.Servers[args.ItemIndex];
		if (MessageBox.Show(_globalizer.GetResourceString("MainWindow_ProfileDelete_Label"), string.Format(_globalizer.GetResourceString("MainWindow_ProfileDelete_Title"), server.Profile.ProfileName), MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
		{
			ServerManager.Instance.Remove(server, deleteProfile: true);
			args.Canceled = false;
		}
	}

	private void AutoBackupTaskRun_Click(object sender, RoutedEventArgs e)
	{
		string taskKey = TaskSchedulerUtils.ComputeKey(Config.Default.DataDir);
		try
		{
			TaskSchedulerUtils.RunAutoBackup(taskKey, null);
		}
		catch (Exception)
		{
		}
	}

	private void AutoBackupTaskState_Click(object sender, RoutedEventArgs e)
	{
		if (!IsAdministrator)
		{
			MessageBox.Show(_globalizer.GetResourceString("MainWindow_TaskAdminErrorLabel"), _globalizer.GetResourceString("MainWindow_TaskAdminErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			return;
		}
		string taskKey = TaskSchedulerUtils.ComputeKey(Config.Default.DataDir);
		try
		{
			TaskSchedulerUtils.SetAutoBackupState(taskKey, null, null);
		}
		catch (Exception)
		{
		}
	}

	private void AutoUpdateTaskRun_Click(object sender, RoutedEventArgs e)
	{
		string taskKey = TaskSchedulerUtils.ComputeKey(Config.Default.DataDir);
		try
		{
			TaskSchedulerUtils.RunAutoUpdate(taskKey, null);
		}
		catch (Exception)
		{
		}
	}

	private void AutoUpdateTaskState_Click(object sender, RoutedEventArgs e)
	{
		if (!IsAdministrator)
		{
			MessageBox.Show(_globalizer.GetResourceString("MainWindow_TaskAdminErrorLabel"), _globalizer.GetResourceString("MainWindow_TaskAdminErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			return;
		}
		string taskKey = TaskSchedulerUtils.ComputeKey(Config.Default.DataDir);
		try
		{
			TaskSchedulerUtils.SetAutoUpdateState(taskKey, null, null);
		}
		catch (Exception)
		{
		}
	}

	private async void DiscordBotTaskState_Click(object sender, RoutedEventArgs e)
	{
		if (discordBotStateClicked)
		{
			return;
		}
		discordBotStateClicked = true;
		try
		{
			switch (DiscordBotState)
			{
			case BotState.Stopped:
				AppInstance.StartDiscordBot();
				break;
			case BotState.Running:
				AppInstance.StopDiscordBot();
				break;
			}
			await System.Threading.Tasks.Task.Delay(5000);
		}
		catch (Exception)
		{
		}
		finally
		{
			discordBotStateClicked = false;
		}
	}

	private async System.Threading.Tasks.Task CheckForUpdates()
	{
		Version newVersion = await NetworkUtils.GetLatestServerManagerVersion(App.Instance.BetaVersion ? Config.Default.LatestASMBetaVersionUrl : Config.Default.LatestASMVersionUrl);
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			try
			{
				Version result = new Version();
				Version.TryParse(App.Instance.Version, out result);
				LatestServerManagerVersion = newVersion;
				NewServerManagerAvailable = result < newVersion;
				Logger.Info("CheckForUpdates performed");
			}
			catch (Exception)
			{
			}
		}).DoNotWait();
		await System.Threading.Tasks.Task.Delay(Config.Default.UpdateCheckTime * 60 * 1000);
		versionChecker.PostAction((Func<System.Threading.Tasks.Task>)CheckForUpdates).DoNotWait();
	}

	private async System.Threading.Tasks.Task CheckForScheduledTasks()
	{
		string taskKey = TaskSchedulerUtils.ComputeKey(Config.Default.DataDir);
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			try
			{
				DateTime nextRunTime;
				TaskState autoBackupState = TaskSchedulerUtils.TaskStateAutoBackup(taskKey, null, out nextRunTime);
				DateTime nextRunTime2;
				TaskState autoUpdateState = TaskSchedulerUtils.TaskStateAutoUpdate(taskKey, null, out nextRunTime2);
				AutoBackupState = autoBackupState;
				AutoUpdateState = autoUpdateState;
				AutoBackupStateString = GetTaskSchedulerStateString(AutoBackupState);
				AutoUpdateStateString = GetTaskSchedulerStateString(AutoUpdateState);
				AutoBackupNextRunTime = ((nextRunTime == DateTime.MinValue) ? string.Empty : string.Format("{0} {1:G}", _globalizer.GetResourceString("MainWindow_TaskRunTimeLabel"), nextRunTime));
				AutoUpdateNextRunTime = ((nextRunTime2 == DateTime.MinValue) ? string.Empty : string.Format("{0} {1:G}", _globalizer.GetResourceString("MainWindow_TaskRunTimeLabel"), nextRunTime2));
				Logger.Info("CheckForScheduledTasks performed");
			}
			catch (Exception)
			{
			}
		}).DoNotWait();
		await System.Threading.Tasks.Task.Delay(Config.Default.ScheduledTasksCheckTime * 1000);
		scheduledTaskChecker.PostAction((Func<System.Threading.Tasks.Task>)CheckForScheduledTasks).DoNotWait();
	}

	private async System.Threading.Tasks.Task CheckForDiscordBot()
	{
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			try
			{
				BotState botState = BotState.Unknown;
				botState = (DiscordBotState = (AppInstance.DiscordBotStarted ? BotState.Running : ((!Config.DiscordBotEnabled) ? BotState.Disabled : BotState.Stopped)));
				DiscordBotStateString = GetDiscordBotStateString(botState);
				Logger.Info("CheckForDiscordBot performed");
			}
			catch (Exception)
			{
			}
		}).DoNotWait();
		await System.Threading.Tasks.Task.Delay(Config.Default.DiscordBotStatusCheckTime * 1000);
		discordBotChecker.PostAction((Func<System.Threading.Tasks.Task>)CheckForDiscordBot).DoNotWait();
	}

	private string GetTaskSchedulerStateString(TaskState taskState)
	{
		return taskState switch
		{
			TaskState.Disabled => _globalizer.GetResourceString("MainWindow_TaskStateDisabledLabel"), 
			TaskState.Queued => _globalizer.GetResourceString("MainWindow_TaskStateQueuedLabel"), 
			TaskState.Ready => _globalizer.GetResourceString("MainWindow_TaskStateReadyLabel"), 
			TaskState.Running => _globalizer.GetResourceString("MainWindow_TaskStateRunningLabel"), 
			TaskState.Unknown => _globalizer.GetResourceString("MainWindow_TaskStateUnknownLabel"), 
			_ => _globalizer.GetResourceString("MainWindow_TaskStateUnknownLabel"), 
		};
	}

	private string GetDiscordBotStateString(BotState botState)
	{
		return botState switch
		{
			BotState.Disabled => _globalizer.GetResourceString("MainWindow_TaskStateDisabledLabel"), 
			BotState.Running => _globalizer.GetResourceString("MainWindow_TaskStateRunningLabel"), 
			BotState.Stopped => _globalizer.GetResourceString("MainWindow_TaskStateStoppedLabel"), 
			_ => _globalizer.GetResourceString("MainWindow_TaskStateUnknownLabel"), 
		};
	}

	private async System.Threading.Tasks.Task StartServerAsync(Server server)
	{
		if (server == null || server.Profile == null || server.Runtime == null || server.Runtime.Status != ServerStatus.Stopped)
		{
			return;
		}
		Mutex mutex = null;
		bool createdNew = false;
		try
		{
			mutex = new Mutex(initiallyOwned: true, ServerApp.GetMutexName(server.Profile.InstallDirectory), out createdNew);
			if (createdNew)
			{
				server.Profile.Save(updateFolderPermissions: false, updateSchedules: false, null);
				if (server.Profile.Validate(forceValidate: false, out var validationMessage) || MessageBox.Show(_globalizer.GetResourceString("ProfileValidation_WarningLabel").Replace("{validateMessage}", validationMessage), _globalizer.GetResourceString("ProfileValidation_Title"), MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
				{
					await server.StartAsync();
					string text = Config.Default.Alert_ServerStartedMessage;
					if (Config.Default.Alert_ServerStartedMessageIncludeIPandPort && !string.IsNullOrWhiteSpace(Config.Default.Alert_ServerStartedMessageIPandPort))
					{
						string text2 = Config.Default.Alert_ServerStartedMessageIPandPort.Replace("{ipaddress}", Config.Default.MachinePublicIP).Replace("{port}", server.Profile.QueryPort.ToString());
						text = text + " " + text2;
					}
					PluginHelper.Instance.ProcessAlert(AlertType.Startup, server.Profile.ProfileName, text);
					await System.Threading.Tasks.Task.Delay(2000);
				}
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
	}

	private async System.Threading.Tasks.Task ShutdownServerAsync(Server server)
	{
		if (server == null || server.Profile == null || server.Runtime == null || server.Runtime.Status != ServerStatus.Running)
		{
			return;
		}
		try
		{
			ShutdownWindow shutdownWindow = ShutdownWindow.OpenShutdownWindow(server);
			if (shutdownWindow == null)
			{
				MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ShutdownServer_AlreadyOpenLabel"), _globalizer.GetResourceString("ServerSettings_ShutdownServer_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			server.Runtime.UpdateServerStatus(ServerStatus.Stopping, AvailabilityStatus.Unavailable, sendAlert: false);
			shutdownWindow.CloseShutdownWindowWhenFinished = true;
			shutdownWindow.Owner = this;
			shutdownWindow.Closed += Window_Closed;
			shutdownWindow.Show();
			await shutdownWindow.StartShutdownAsync();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_ShutdownServer_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/mainwindow.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			Main = (MainWindow)target;
			Main.Loaded += MainWindow_Loaded;
			Main.SizeChanged += MainWindow_SizeChanged;
			Main.StateChanged += MainWindow_StateChanged;
			Main.LocationChanged += MainWindow_LocationChanged;
			break;
		case 2:
			dockPanel = (DockPanel)target;
			break;
		case 3:
			((System.Windows.Controls.Button)target).Click += PatchNotes_Click;
			break;
		case 4:
			((System.Windows.Controls.Button)target).Click += Upgrade_Click;
			break;
		case 5:
			((System.Windows.Controls.Button)target).Click += Donate_Click;
			break;
		case 6:
			((System.Windows.Controls.Button)target).Click += Help_Click;
			break;
		case 7:
			((System.Windows.Controls.Button)target).Click += Discord_Click;
			break;
		case 8:
			((System.Windows.Controls.Button)target).Click += GameData_Click;
			break;
		case 9:
			((System.Windows.Controls.Button)target).Click += Plugins_Click;
			break;
		case 10:
			((System.Windows.Controls.Button)target).Click += OpenLogFolder_Click;
			break;
		case 11:
			((System.Windows.Controls.Button)target).Click += RCON_Click;
			break;
		case 12:
			((System.Windows.Controls.Button)target).Click += SteamCMD_Click;
			break;
		case 13:
			((System.Windows.Controls.Button)target).Click += Settings_Click;
			break;
		case 14:
			((System.Windows.Controls.Button)target).Click += AutoBackupTaskRun_Click;
			break;
		case 15:
			((System.Windows.Controls.Button)target).Click += AutoBackupTaskState_Click;
			break;
		case 16:
			((System.Windows.Controls.Button)target).Click += AutoUpdateTaskRun_Click;
			break;
		case 17:
			((System.Windows.Controls.Button)target).Click += AutoUpdateTaskState_Click;
			break;
		case 18:
			((System.Windows.Controls.Button)target).Click += DiscordBotTaskState_Click;
			break;
		case 19:
			MachinePublicIPTextBox = (TextBox)target;
			break;
		case 20:
			((System.Windows.Controls.Button)target).Click += RefreshPublicIP_Click;
			break;
		case 21:
			((System.Windows.Controls.Button)target).Click += ServerMonitor_Click;
			break;
		case 22:
			Tabs = (EO.Wpf.TabControl)target;
			Tabs.NewItemRequested += Servers_AddNew;
			Tabs.PreviewItemClose += Servers_Remove;
			break;
		case 23:
			OverlayGrid = (Grid)target;
			break;
		case 24:
			OverlayMessage = (Label)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
