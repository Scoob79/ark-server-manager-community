using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using ServerManagerTool.Common;
using ServerManagerTool.Common.Enums;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Enums;
using ServerManagerTool.Lib;
using ServerManagerTool.Plugin.Common;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class ShutdownWindow : Window, IComponentConnector
{
	private static readonly List<Server> Instances = new List<Server>();

	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	private CancellationTokenSource _shutdownCancellationSource;

	public static readonly DependencyProperty CheckForOnlinePlayersProperty = DependencyProperty.Register("CheckForOnlinePlayers", typeof(bool), typeof(ShutdownWindow), new PropertyMetadata(Config.Default.ServerShutdown_CheckForOnlinePlayers));

	public static readonly DependencyProperty SendShutdownMessagesProperty = DependencyProperty.Register("SendShutdownMessages", typeof(bool), typeof(ShutdownWindow), new PropertyMetadata(Config.Default.ServerShutdown_SendShutdownMessages));

	public static readonly DependencyProperty BackupWorldFileProperty = DependencyProperty.Register("BackupWorldFile", typeof(bool), typeof(ShutdownWindow), new PropertyMetadata(Config.Default.BackupWorldFile));

	public static readonly DependencyProperty RestartServerProperty = DependencyProperty.Register("RestartServer", typeof(bool), typeof(ShutdownWindow), new PropertyMetadata(false));

	public static readonly DependencyProperty ShowMessageOutputProperty = DependencyProperty.Register("ShowMessageOutput", typeof(bool), typeof(ShutdownWindow), new PropertyMetadata(false));

	public static readonly DependencyProperty ShutdownIntervalProperty = DependencyProperty.Register("ShutdownInterval", typeof(int), typeof(ShutdownWindow), new PropertyMetadata(Config.Default.ServerShutdown_GracePeriod));

	public static readonly DependencyProperty ShutdownStartedProperty = DependencyProperty.Register("ShutdownStarted", typeof(bool), typeof(ShutdownWindow), new PropertyMetadata(false));

	public static readonly DependencyProperty ShutdownTypeProperty = DependencyProperty.Register("ShutdownType", typeof(int), typeof(ShutdownWindow), new PropertyMetadata(0));

	public static readonly DependencyProperty ServerProperty = DependencyProperty.Register("Server", typeof(Server), typeof(ShutdownWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty ShutdownReasonProperty = DependencyProperty.Register("ShutdownReason", typeof(string), typeof(ShutdownWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty UpdateServerProperty = DependencyProperty.Register("UpdateServer", typeof(bool), typeof(ShutdownWindow), new PropertyMetadata(false));

	public static readonly DependencyProperty CloseShutdownWindowWhenFinishedProperty = DependencyProperty.Register("CloseShutdownWindowWhenFinished", typeof(bool), typeof(ShutdownWindow), new PropertyMetadata(false));

	internal TextBox ShutdownReasonTextBox;

	internal TextBox MessageOutput;

	internal Button CancelShutdownButton;

	private bool _contentLoaded;

	public bool CheckForOnlinePlayers
	{
		get
		{
			return (bool)GetValue(CheckForOnlinePlayersProperty);
		}
		set
		{
			SetValue(CheckForOnlinePlayersProperty, value);
		}
	}

	public bool SendShutdownMessages
	{
		get
		{
			return (bool)GetValue(SendShutdownMessagesProperty);
		}
		set
		{
			SetValue(SendShutdownMessagesProperty, value);
		}
	}

	public bool BackupWorldFile
	{
		get
		{
			return (bool)GetValue(BackupWorldFileProperty);
		}
		set
		{
			SetValue(BackupWorldFileProperty, value);
		}
	}

	public bool RestartServer
	{
		get
		{
			return (bool)GetValue(RestartServerProperty);
		}
		set
		{
			SetValue(RestartServerProperty, value);
		}
	}

	public bool ShowMessageOutput
	{
		get
		{
			return (bool)GetValue(ShowMessageOutputProperty);
		}
		set
		{
			SetValue(ShowMessageOutputProperty, value);
		}
	}

	public int ShutdownInterval
	{
		get
		{
			return (int)GetValue(ShutdownIntervalProperty);
		}
		set
		{
			SetValue(ShutdownIntervalProperty, value);
		}
	}

	public bool ShutdownStarted
	{
		get
		{
			return (bool)GetValue(ShutdownStartedProperty);
		}
		set
		{
			SetValue(ShutdownStartedProperty, value);
		}
	}

	public int ShutdownType
	{
		get
		{
			return (int)GetValue(ShutdownTypeProperty);
		}
		set
		{
			SetValue(ShutdownTypeProperty, value);
			ShowMessageOutput = value == 1;
			ShutdownStarted = value > 0;
		}
	}

	public Server Server
	{
		get
		{
			return (Server)GetValue(ServerProperty);
		}
		set
		{
			SetValue(ServerProperty, value);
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

	public bool UpdateServer
	{
		get
		{
			return (bool)GetValue(UpdateServerProperty);
		}
		set
		{
			SetValue(UpdateServerProperty, value);
		}
	}

	public bool CloseShutdownWindowWhenFinished
	{
		get
		{
			return (bool)GetValue(CloseShutdownWindowWhenFinishedProperty);
		}
		set
		{
			SetValue(CloseShutdownWindowWhenFinishedProperty, value);
		}
	}

	protected ShutdownWindow(Server server)
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		Server = server;
		if (server?.Profile?.SOTF_Enabled == true)
		{
			BackupWorldFile = false;
		}
		else
		{
			BackupWorldFile = Config.Default.BackupWorldFile;
		}
		base.Title = string.Format(_globalizer.GetResourceString("ShutdownWindow_ProfileTitle"), server?.Profile?.ProfileName);
		CloseShutdownWindowWhenFinished = Config.Default.CloseShutdownWindowWhenFinished;
		base.DataContext = this;
	}

	private void Window_Closing(object sender, CancelEventArgs e)
	{
		if (ShutdownStarted)
		{
			e.Cancel = true;
		}
	}

	private void Window_Closed(object sender, EventArgs e)
	{
		Instances.Remove(Server);
		Server = null;
	}

	private void Cancel_Click(object sender, RoutedEventArgs e)
	{
		if (!ShutdownStarted)
		{
			Close();
		}
	}

	private void CancelShutdown_Click(object sender, RoutedEventArgs e)
	{
		if (_shutdownCancellationSource != null && !_shutdownCancellationSource.IsCancellationRequested)
		{
			_shutdownCancellationSource.Cancel();
		}
	}

	private async void Shutdown_Click(object sender, RoutedEventArgs e)
	{
		await StartShutdownAsync();
	}

	private async void Stop_Click(object sender, RoutedEventArgs e)
	{
		if (ShutdownStarted || MessageBox.Show(_globalizer.GetResourceString("ServerSettings_StartServer_StartingLabel"), _globalizer.GetResourceString("ServerSettings_StartServer_StartingTitle"), MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.No)
		{
			return;
		}
		try
		{
			ShutdownType = 2;
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			PluginHelper.Instance.ProcessAlert(AlertType.Shutdown, Server.Profile.ProfileName, Config.Default.Alert_ServerStopMessage);
			await Task.Delay(2000);
			await Server.StopAsync();
			ShutdownType = 0;
			Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_StopServer_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			ShutdownType = 0;
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = null);
		}
	}

	public void AddMessage(string message, bool includeNewLine = true)
	{
		MessageOutput.AppendText(message);
		if (includeNewLine)
		{
			MessageOutput.AppendText(Environment.NewLine);
		}
		MessageOutput.ScrollToEnd();
	}

	public static bool HasInstance(Server server)
	{
		return Instances.Contains(server);
	}

	public static ShutdownWindow OpenShutdownWindow(Server server)
	{
		if (HasInstance(server))
		{
			return null;
		}
		Instances.Add(server);
		return new ShutdownWindow(server);
	}

	public async Task StartShutdownAsync()
	{
		if (ShutdownStarted)
		{
			return;
		}
		try
		{
			MessageOutput.Clear();
			ShutdownType = 1;
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			Application.Current.Dispatcher.Invoke(() => CancelShutdownButton.Cursor = Cursors.Arrow);
			ServerApp app = new ServerApp(resetStartTime: true)
			{
				CheckForOnlinePlayers = CheckForOnlinePlayers,
				SendShutdownMessages = SendShutdownMessages,
				BackupWorldFile = BackupWorldFile,
				ShutdownInterval = ShutdownInterval,
				ShutdownReason = ShutdownReason,
				OutputLogs = false,
				SendAlerts = true,
				ServerProcess = (RestartServer ? ServerProcessType.Restart : ServerProcessType.Shutdown),
				ProgressCallback = delegate(int p, string m, bool n)
				{
					TaskUtils.RunOnUIThreadAsync(delegate
					{
						AddMessage(m, n);
					}).DoNotWait();
				},
				ServerStatusChangeCallback = delegate(ServerStatus serverStatus)
				{
					TaskUtils.RunOnUIThreadAsync(delegate
					{
						Server.Runtime.UpdateServerStatus(serverStatus, serverStatus != ServerStatus.Unknown);
					}).Wait();
				}
			};
			if (RestartServer && Config.Default.ManagePublicIPAutomatically)
			{
				await App.DiscoverMachinePublicIPAsync(forceOverride: false);
			}
			ServerProfileSnapshot profile = ServerProfileSnapshot.Create(Server.Profile);
			bool restartServer = RestartServer;
			bool updateServer = UpdateServer;
			_shutdownCancellationSource = new CancellationTokenSource();
			int num = await Task.Run(() => app.PerformProfileShutdown(profile, restartServer, updateServer ? ServerUpdateType.ServerAndMods : ServerUpdateType.None, checkGracePeriod: false, CommonConfig.Default.SteamCmdRemoveQuit, _shutdownCancellationSource.Token));
			if (num != 0 && num != 99)
			{
				throw new ApplicationException($"An error occured during the shutdown process - ExitCode: {num}");
			}
			if (restartServer)
			{
				profile.Update(Server.Profile);
				Server.Profile.SaveProfile();
			}
			ShutdownType = 0;
			if (restartServer || updateServer)
			{
				await Task.Delay(5000);
			}
			if (CloseShutdownWindowWhenFinished)
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_ShutdownServer_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			ShutdownType = 0;
		}
		finally
		{
			_shutdownCancellationSource = null;
			Application.Current.Dispatcher.Invoke(() => base.Cursor = null);
			Application.Current.Dispatcher.Invoke(() => CancelShutdownButton.Cursor = null);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/shutdownwindow.xaml", UriKind.Relative);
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
			((ShutdownWindow)target).Closing += Window_Closing;
			((ShutdownWindow)target).Closed += Window_Closed;
			break;
		case 2:
			ShutdownReasonTextBox = (TextBox)target;
			break;
		case 3:
			MessageOutput = (TextBox)target;
			break;
		case 4:
			((Button)target).Click += Shutdown_Click;
			break;
		case 5:
			CancelShutdownButton = (Button)target;
			CancelShutdownButton.Click += CancelShutdown_Click;
			break;
		case 6:
			((Button)target).Click += Stop_Click;
			break;
		case 7:
			((Button)target).Click += Cancel_Click;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
