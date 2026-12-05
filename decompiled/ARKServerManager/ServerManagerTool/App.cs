using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using ArkData;
using NLog;
using NLog.Config;
using NLog.Targets;
using ServerManagerTool.Common;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.DiscordBot;
using ServerManagerTool.DiscordBot.Models;
using ServerManagerTool.Enums;
using ServerManagerTool.Lib;
using ServerManagerTool.Plugin.Common;
using ServerManagerTool.Utils;
using ServerManagerTool.Windows;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class App : GlobalizedApplication, INotifyPropertyChanged
{
	private CancellationTokenSource _tokenSourceDiscordBot;

	private GlobalizedApplication _globalizer;

	private bool _applicationStarted;

	private string _args;

	private bool _betaVersion;

	private string _title;

	private string _version;

	public new static App Instance { get; private set; }

	public bool ApplicationStarted
	{
		get
		{
			return _applicationStarted;
		}
		set
		{
			if (!object.Equals(value, _applicationStarted))
			{
				_applicationStarted = value;
				OnPropertyChanged("ApplicationStarted");
			}
		}
	}

	public string Args
	{
		get
		{
			return _args;
		}
		set
		{
			if (!object.Equals(value, _args))
			{
				_args = value;
				OnPropertyChanged("Args");
			}
		}
	}

	public bool BetaVersion
	{
		get
		{
			return _betaVersion;
		}
		set
		{
			if (!object.Equals(value, _betaVersion))
			{
				_betaVersion = value;
				OnPropertyChanged("BetaVersion");
			}
		}
	}

	public bool DiscordBotStarted
	{
		get
		{
			return _tokenSourceDiscordBot != null;
		}
		set
		{
			OnPropertyChanged("DiscordBotStarted");
		}
	}

	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			if (!object.Equals(value, _title))
			{
				_title = value;
				OnPropertyChanged("Title");
			}
		}
	}

	public string Version
	{
		get
		{
			return _version;
		}
		set
		{
			if (!object.Equals(value, _version))
			{
				_version = value;
				OnPropertyChanged("Version");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public App()
	{
		Instance = this;
		ApplicationStarted = false;
		Args = string.Empty;
		BetaVersion = false;
		Title = string.Empty;
		Version = AppUtils.GetDeployedVersion(Assembly.GetEntryAssembly());
	}

	private async Task CallHomeAsync()
	{
		_ = 1;
		try
		{
			string arg = await NetworkUtils.DiscoverPublicIPAsync();
			await NetworkUtils.PerformCallToAPIAsync(new Uri(string.Format(Config.Default.ServerCallUrlFormat, Config.Default.ServerManagerCode, arg)));
		}
		catch (Exception)
		{
		}
	}

	private void CheckForValidSettings()
	{
		try
		{
			_ = Config.Default.UpgradeConfig;
			_ = CommonConfig.Default.UpgradeConfig;
		}
		catch (ConfigurationErrorsException ex)
		{
			while (ex != null)
			{
				if (!string.IsNullOrWhiteSpace(ex.Filename) && ex.Filename.EndsWith("user.config"))
				{
					File.Delete(ex.Filename);
				}
				ex = ex.InnerException as ConfigurationErrorsException;
			}
			throw;
		}
	}

	public static void DiscoverMachinePublicIP(bool forceOverride)
	{
		if (forceOverride || string.IsNullOrWhiteSpace(Config.Default.MachinePublicIP))
		{
			string text = NetworkUtils.DiscoverPublicIP();
			if (!string.IsNullOrWhiteSpace(text) && !Config.Default.MachinePublicIP.Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				Config.Default.MachinePublicIP = text;
			}
		}
	}

	public static async Task DiscoverMachinePublicIPAsync(bool forceOverride)
	{
		if (!forceOverride && !string.IsNullOrWhiteSpace(Config.Default.MachinePublicIP))
		{
			return;
		}
		string publicIP = await NetworkUtils.DiscoverPublicIPAsync();
		if (!string.IsNullOrWhiteSpace(publicIP) && !Config.Default.MachinePublicIP.Equals(publicIP, StringComparison.OrdinalIgnoreCase))
		{
			await Application.Current.Dispatcher.BeginInvoke((Action)delegate
			{
				Config.Default.MachinePublicIP = publicIP;
			});
		}
	}

	public static string GetLogFolder()
	{
		return IOUtils.NormalizePath(Path.Combine(Config.Default.DataDir, Config.Default.LogsDir));
	}

	public static string GetProfileLogFolder(string profileId)
	{
		return IOUtils.NormalizePath(Path.Combine(Config.Default.DataDir, Config.Default.LogsDir, profileId.ToLower()));
	}

	public static Logger GetProfileLogger(string profileId, string logName, LogLevel minLevel, LogLevel maxLevel)
	{
		if (string.IsNullOrWhiteSpace(profileId) || string.IsNullOrWhiteSpace(logName))
		{
			return null;
		}
		string text = (profileId.ToLower() + "_" + logName).Replace(" ", "_");
		if (LogManager.Configuration.FindTargetByName(text) == null)
		{
			string profileLogFolder = GetProfileLogFolder(profileId);
			FileTarget target = new FileTarget(text)
			{
				FileName = Path.Combine(profileLogFolder, logName + ".log"),
				Layout = "${time} [${level:uppercase=true}] ${message}",
				ArchiveFileName = Path.Combine(profileLogFolder, logName + ".{#}.log"),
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

	private static void MigrateSettings()
	{
		string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		if (CommonConfig.Default.UpgradeConfig)
		{
			string settingsFile = IOUtils.NormalizePath(Path.Combine(directoryName, "commonconfig.json"));
			CommonConfig.Default.Upgrade();
			CommonConfig.Default.Reload();
			SettingsUtils.MigrateSettings(CommonConfig.Default, settingsFile);
			CommonConfig.Default.UpgradeConfig = false;
			CommonConfig.Default.Save();
		}
		if (Config.Default.UpgradeConfig)
		{
			string settingsFile2 = IOUtils.NormalizePath(Path.Combine(directoryName, "userconfig.json"));
			Config.Default.Upgrade();
			Config.Default.Reload();
			SettingsUtils.MigrateSettings(Config.Default, settingsFile2);
			Config.Default.UpgradeConfig = false;
			Config.Default.Save();
		}
		if (!Config.Default.DiscordBotPrefixFixed)
		{
			if (!Config.Default.DiscordBotPrefix.EndsWith("!"))
			{
				Config.Default.DiscordBotPrefix += "!";
			}
			Config.Default.DiscordBotPrefixFixed = true;
			Config.Default.Save();
			Config.Default.Reload();
		}
		Config.Default.SteamCmdRedirectOutput = false;
	}

	protected override void OnStartup(StartupEventArgs e)
	{
		base.OnStartup(e);
		try
		{
			CheckForValidSettings();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message + "\r\n\r\nTry restarting the server manager, if this keeps happening please report this crash to the Server Manager discord.", "Server Manager crashed", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			Environment.Exit(1);
		}
		MigrateSettings();
		if (string.IsNullOrWhiteSpace(Config.Default.ServerManagerUniqueKey))
		{
			Config.Default.ServerManagerUniqueKey = Guid.NewGuid().ToString();
		}
		if (!string.IsNullOrWhiteSpace(Config.Default.DataDir))
		{
			Config.Default.DataDir = IOUtils.NormalizeFolder(Config.Default.DataDir);
		}
		if (!string.IsNullOrWhiteSpace(Config.Default.ConfigDirectory))
		{
			Config.Default.ConfigDirectory = IOUtils.NormalizeFolder(Config.Default.ConfigDirectory);
		}
		if (!string.IsNullOrWhiteSpace(Config.Default.BackupPath))
		{
			Config.Default.BackupPath = IOUtils.NormalizeFolder(Config.Default.BackupPath);
		}
		if (!string.IsNullOrWhiteSpace(Config.Default.AutoUpdate_CacheDir))
		{
			Config.Default.AutoUpdate_CacheDir = IOUtils.NormalizeFolder(Config.Default.AutoUpdate_CacheDir);
		}
		ServicePointManager.SecurityProtocol = SecurityUtils.GetSecurityProtocol(Config.Default.ServicePointManager_SecurityProtocol);
		AppDomain.CurrentDomain.UnhandledException += ErrorHandling.CurrentDomain_UnhandledException;
		ReconfigureLogging();
		_globalizer = GlobalizedApplication.Instance;
		try
		{
			string inFiveCharLang = "en-US";
			if (string.IsNullOrWhiteSpace(Config.Default.DataDir))
			{
				inFiveCharLang = CultureInfo.CurrentCulture.Name;
			}
			else if (!string.IsNullOrWhiteSpace(Config.Default.CultureName))
			{
				inFiveCharLang = Config.Default.CultureName;
			}
			_globalizer.GlobalizationManager.SwitchLanguage(inFiveCharLang, inForceSwitch: true);
		}
		catch (Exception)
		{
		}
		try
		{
			if (!string.IsNullOrWhiteSpace(Config.Default.StyleName))
			{
				_globalizer.StyleManager.SwitchStyle(Config.Default.StyleName, inForceSwitch: true);
			}
		}
		catch (Exception)
		{
		}
		TaskSchedulerUtils.TaskFolder = Config.Default.ScheduledTaskFolder;
		Args = string.Join(" ", e.Args);
		if (e.Args.Any((string a) => a.Equals("-beta", StringComparison.OrdinalIgnoreCase) || a.Equals("-test", StringComparison.OrdinalIgnoreCase)))
		{
			BetaVersion = true;
		}
		if (e.Args.Any((string a) => a.Equals("-title", StringComparison.OrdinalIgnoreCase)))
		{
			for (int num = 0; num < e.Args.Length - 1; num++)
			{
				if (e.Args[num].Equals("-title", StringComparison.OrdinalIgnoreCase) && num < e.Args.Length - 1 && !e.Args[num + 1].StartsWith("-"))
				{
					Title = e.Args[num + 1].Trim();
				}
			}
		}
		DiscoverMachinePublicIP(Config.Default.ManagePublicIPAutomatically);
		if (string.IsNullOrWhiteSpace(Config.Default.RCON_BackupMessageCommand))
		{
			Config.Default.RCON_BackupMessageCommand = Config.Default.RCON_MessageCommand;
		}
		string directoryName = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
		PluginHelper.Instance.BetaEnabled = BetaVersion;
		PluginHelper.Instance.LoadPlugins(directoryName, ClearExisting: true);
		PluginHelper.Instance.SetFetchProfileCallback(DiscordPluginHelper.FetchProfiles);
		OnResourceDictionaryChanged(Thread.CurrentThread.CurrentCulture.Name);
		if (e.Args.Any((string a) => a.StartsWith("-ar", StringComparison.OrdinalIgnoreCase)))
		{
			Environment.Exit(0);
		}
		if (e.Args.Any((string a) => a.StartsWith("-as1", StringComparison.OrdinalIgnoreCase)))
		{
			Environment.Exit(ServerApp.PerformAutoShutdown(e.Args.FirstOrDefault((string a) => a.StartsWith("-as1", StringComparison.OrdinalIgnoreCase)), ServerProcessType.AutoShutdown1));
		}
		if (e.Args.Any((string a) => a.StartsWith("-as2", StringComparison.OrdinalIgnoreCase)))
		{
			Environment.Exit(ServerApp.PerformAutoShutdown(e.Args.FirstOrDefault((string a) => a.StartsWith("-as2", StringComparison.OrdinalIgnoreCase)), ServerProcessType.AutoShutdown2));
		}
		if (e.Args.Any((string a) => a.Equals("-au", StringComparison.OrdinalIgnoreCase)))
		{
			Environment.Exit(ServerApp.PerformAutoUpdate());
		}
		if (e.Args.Any((string a) => a.Equals("-ab", StringComparison.OrdinalIgnoreCase)))
		{
			Environment.Exit(ServerApp.PerformAutoBackup());
		}
		if (Config.Default.RunAsAdministratorPrompt && !SecurityUtils.IsAdministrator() && MessageBox.Show(_globalizer.GetResourceString("Application_RunAsAdministratorLabel"), _globalizer.GetResourceString("Application_RunAsAdministratorTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			ProcessStartInfo startInfo = new ProcessStartInfo(Assembly.GetExecutingAssembly().CodeBase)
			{
				UseShellExecute = true,
				Verb = "runas",
				Arguments = string.Join(" ", e.Args)
			};
			try
			{
				Process.Start(startInfo);
				Application.Current.Shutdown(0);
				return;
			}
			catch (Exception)
			{
				MessageBox.Show(_globalizer.GetResourceString("Application_RunAsAdministrator_FailedLabel"), _globalizer.GetResourceString("Application_RunAsAdministrator_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
		if (Config.Default.CheckIfServerManagerRunningOnStartup && ProcessUtils.IsAlreadyRunning() && MessageBox.Show(_globalizer.GetResourceString("Application_SingleInstanceLabel"), _globalizer.GetResourceString("Application_SingleInstanceTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			if (ProcessUtils.SwitchToCurrentInstance())
			{
				Application.Current.Shutdown(0);
				return;
			}
			MessageBox.Show(_globalizer.GetResourceString("Application_SingleInstance_FailedLabel"), _globalizer.GetResourceString("Application_SingleInstance_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		ApplicationStarted = true;
		bool flag = false;
		if (string.IsNullOrWhiteSpace(Config.Default.DataDir))
		{
			bool? flag2 = new DataDirectoryWindow
			{
				WindowStartupLocation = WindowStartupLocation.CenterScreen
			}.ShowDialog();
			if (!flag2.HasValue || !flag2.Value)
			{
				Environment.Exit(0);
			}
			flag = true;
		}
		Config.Default.ConfigDirectory = Path.Combine(Config.Default.DataDir, Config.Default.ProfilesDir);
		System.IO.Directory.CreateDirectory(Config.Default.ConfigDirectory);
		SaveConfigFiles();
		if (flag)
		{
			Environment.Exit(0);
		}
		DataFileDetails.PlayerFileExtension = Config.Default.PlayerFileExtension;
		DataFileDetails.TribeFileExtension = Config.Default.TribeFileExtension;
		if (e.Args.Any((string a) => a.StartsWith("-sm", StringComparison.OrdinalIgnoreCase)))
		{
			ServerRuntime.EnableUpdateModStatus = false;
			ServerProfile.EnableServerFilesWatcher = false;
			base.StartupUri = new Uri("Windows/ServerMonitorWindow.xaml", UriKind.RelativeOrAbsolute);
		}
		else
		{
			GameData.Initialize();
			base.StartupUri = new Uri("Windows/AutoUpdateWindow.xaml", UriKind.RelativeOrAbsolute);
		}
		if (Config.Default.DiscordBotEnabled)
		{
			StartDiscordBot();
		}
		if (Config.Default.ServerCallUrlLast.AddHours(Config.Default.ServerCallUrlDelay) < DateTime.Now)
		{
			CallHomeAsync().DoNotWait();
			Config.Default.ServerCallUrlLast = DateTime.Now;
			Config.Default.Save();
		}
	}

	protected override void OnExit(ExitEventArgs e)
	{
		ShutDownApplication();
		base.OnExit(e);
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public void OnResourceDictionaryChanged(string languageCode)
	{
		PluginHelper.Instance.OnResourceDictionaryChanged(languageCode);
	}

	public static void ReconfigureLogging()
	{
		if (string.IsNullOrWhiteSpace(Config.Default.DataDir))
		{
			return;
		}
		UpdateLoggingStatus();
		string text = Path.Combine(Config.Default.DataDir, Config.Default.LogsDir);
		if (!System.IO.Directory.Exists(text))
		{
			System.IO.Directory.CreateDirectory(text);
		}
		LogManager.Configuration.Variables["logDir"] = text;
		foreach (FileTarget item in LogManager.Configuration.AllTargets.OfType<FileTarget>())
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item.FileName.ToString());
			item.FileName = Path.Combine(text, fileNameWithoutExtension + ".log");
			item.ArchiveFileName = Path.Combine(text, fileNameWithoutExtension + ".{#}.log");
			item.MaxArchiveFiles = Config.Default.LoggingMaxArchiveFiles;
			item.MaxArchiveDays = Config.Default.LoggingMaxArchiveDays;
			item.CreateDirs = true;
		}
		LogManager.ReconfigExistingLoggers();
	}

	public static void SaveConfigFiles(bool includeBackup = true)
	{
		Config.Default.Save();
		CommonConfig.Default.Save();
		Config.Default.Reload();
		CommonConfig.Default.Reload();
		string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		string text = (string.IsNullOrWhiteSpace(Config.Default.BackupPath) ? Path.Combine(Config.Default.DataDir, Config.Default.BackupDir) : Path.Combine(Config.Default.BackupPath));
		SettingsUtils.BackupUserConfigSettings(Config.Default, "userconfig.json", directoryName, includeBackup ? text : null);
		SettingsUtils.BackupUserConfigSettings(CommonConfig.Default, "commonconfig.json", directoryName, includeBackup ? text : null);
		SettingsUtils.DeleteBackupUserConfigFiles("userconfig.json", text, Config.Default.AutoBackup_DeleteInterval);
		SettingsUtils.DeleteBackupUserConfigFiles("commonconfig.json", text, Config.Default.AutoBackup_DeleteInterval);
	}

	private void ShutDownApplication()
	{
		StopDiscordBot();
		if (ApplicationStarted)
		{
			foreach (Server server in ServerManager.Instance.Servers)
			{
				try
				{
					server.Profile.Save(updateFolderPermissions: false, updateSchedules: false, null);
				}
				catch (Exception ex)
				{
					MessageBox.Show(string.Format(_globalizer.GetResourceString("Application_Profile_SaveFailedLabel"), server.Profile.ProfileName, ex.Message, ex.StackTrace), _globalizer.GetResourceString("Application_Profile_SaveFailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
				}
			}
			SaveConfigFiles();
		}
		PluginHelper.Instance?.Dispose();
		LogManager.Flush();
		LogManager.Shutdown();
		ApplicationStarted = false;
	}

	public void StartDiscordBot()
	{
		if (_tokenSourceDiscordBot != null)
		{
			return;
		}
		_tokenSourceDiscordBot = new CancellationTokenSource();
		DiscordBotStarted = true;
		Task.Run(async delegate
		{
			DiscordBotConfig discordBotConfig = new DiscordBotConfig
			{
				LogLevel = Config.Default.DiscordBotLogLevel,
				MaxArchiveFiles = Config.Default.LoggingMaxArchiveFiles,
				MaxArchiveDays = Config.Default.LoggingMaxArchiveDays,
				DiscordToken = Config.Default.DiscordBotToken,
				CommandPrefix = Config.Default.DiscordBotPrefix,
				DataDirectory = Config.Default.DataDir,
				AllowAllBots = Config.Default.DiscordBotAllowAllBots
			};
			if (Config.Default.DiscordBotWhitelist != null)
			{
				discordBotConfig.DiscordBotWhitelist.AddRange(Config.Default.DiscordBotWhitelist);
			}
			await ServerManagerBotFactory.GetServerManagerBot().RunAsync(discordBotConfig, DiscordBotHelper.HandleDiscordCommand, DiscordBotHelper.HandleTranslation, _tokenSourceDiscordBot.Token);
			if (_tokenSourceDiscordBot != null)
			{
				_tokenSourceDiscordBot.Dispose();
				_tokenSourceDiscordBot = null;
			}
			DiscordBotStarted = false;
		}, _tokenSourceDiscordBot.Token).ContinueWith(delegate(Task t)
		{
			string text = ((t.Exception.InnerException == null) ? t.Exception.Message : t.Exception.InnerException.Message);
			if (text.StartsWith("#"))
			{
				text = _globalizer.GetResourceString(text.Substring(1)) ?? text.Substring(1);
			}
			MessageBox.Show(text, _globalizer.GetResourceString("DiscordBot_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			if (_tokenSourceDiscordBot != null)
			{
				_tokenSourceDiscordBot.Dispose();
				_tokenSourceDiscordBot = null;
			}
			DiscordBotStarted = false;
		}, TaskContinuationOptions.OnlyOnFaulted);
	}

	public void StopDiscordBot()
	{
		if (_tokenSourceDiscordBot != null)
		{
			_tokenSourceDiscordBot.Cancel();
		}
	}

	public static void UpdateLoggingStatus()
	{
		if (Config.Default.LoggingEnabled)
		{
			while (!LogManager.IsLoggingEnabled())
			{
				LogManager.ResumeLogging();
			}
		}
		else
		{
			while (LogManager.IsLoggingEnabled())
			{
				LogManager.SuspendLogging();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		base.StartupUri = new Uri("Windows/AutoUpdateWindow.xaml", UriKind.Relative);
	}

	[STAThread]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public static void Main()
	{
		App app = new App();
		app.InitializeComponent();
		app.Run();
	}
}
