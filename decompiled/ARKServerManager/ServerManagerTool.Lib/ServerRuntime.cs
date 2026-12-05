using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using NLog;
using QueryMaster;
using ServerManagerTool.Common;
using ServerManagerTool.Common.Enums;
using ServerManagerTool.Common.Lib;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Lib.Model;
using ServerManagerTool.Plugin.Common;
using ServerManagerTool.Utils;
using WPFSharp.Globalizer;

namespace ServerManagerTool.Lib;

public class ServerRuntime : DependencyObject, IDisposable
{
	private const int DIRECTORIES_PER_LINE = 200;

	private const int MOD_STATUS_QUERY_DELAY = 900000;

	private const int RCON_MAXRETRIES = 3;

	private static readonly Logger _logger = LogManager.GetCurrentClassLogger();

	private static readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	private readonly List<PropertyChangeNotifier> profileNotifiers = new List<PropertyChangeNotifier>();

	private Process serverProcess;

	private IAsyncDisposable updateRegistration;

	private DateTime lastModStatusQuery = DateTime.MinValue;

	private System.Timers.Timer motdIntervalTimer = new System.Timers.Timer(3600000.0);

	private Rcon _rconConsole;

	public static readonly DependencyProperty AvailabilityProperty = DependencyProperty.Register("Availability", typeof(AvailabilityStatus), typeof(ServerRuntime), new PropertyMetadata(AvailabilityStatus.Unknown));

	public static readonly DependencyProperty StatusProperty = DependencyProperty.Register("Status", typeof(ServerStatus), typeof(ServerRuntime), new PropertyMetadata(ServerStatus.Unknown));

	public static readonly DependencyProperty StatusStringProperty = DependencyProperty.Register("StatusString", typeof(string), typeof(ServerRuntime), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty MaxPlayersProperty = DependencyProperty.Register("MaxPlayers", typeof(int), typeof(ServerRuntime), new PropertyMetadata(0));

	public static readonly DependencyProperty PlayersProperty = DependencyProperty.Register("Players", typeof(int), typeof(ServerRuntime), new PropertyMetadata(0));

	public static readonly DependencyProperty VersionProperty = DependencyProperty.Register("Version", typeof(Version), typeof(ServerRuntime), new PropertyMetadata(new Version()));

	public static readonly DependencyProperty ProfileSnapshotProperty = DependencyProperty.Register("ProfileSnapshot", typeof(ServerProfileSnapshot), typeof(ServerRuntime), new PropertyMetadata(null));

	public static readonly DependencyProperty TotalModCountProperty = DependencyProperty.Register("TotalModCount", typeof(int), typeof(ServerRuntime), new PropertyMetadata(0));

	public static readonly DependencyProperty OutOfDateModCountProperty = DependencyProperty.Register("OutOfDateModCount", typeof(int), typeof(ServerRuntime), new PropertyMetadata(0));

	public AvailabilityStatus Availability
	{
		get
		{
			return (AvailabilityStatus)GetValue(AvailabilityProperty);
		}
		protected set
		{
			SetValue(AvailabilityProperty, value);
		}
	}

	public ServerStatus Status
	{
		get
		{
			return (ServerStatus)GetValue(StatusProperty);
		}
		protected set
		{
			SetValue(StatusProperty, value);
		}
	}

	public string StatusString
	{
		get
		{
			return (string)GetValue(StatusStringProperty);
		}
		protected set
		{
			SetValue(StatusStringProperty, value);
		}
	}

	public int MaxPlayers
	{
		get
		{
			return (int)GetValue(MaxPlayersProperty);
		}
		protected set
		{
			SetValue(MaxPlayersProperty, value);
		}
	}

	public int Players
	{
		get
		{
			return (int)GetValue(PlayersProperty);
		}
		protected set
		{
			SetValue(PlayersProperty, value);
		}
	}

	public Version Version
	{
		get
		{
			return (Version)GetValue(VersionProperty);
		}
		protected set
		{
			SetValue(VersionProperty, value);
		}
	}

	public ServerProfileSnapshot ProfileSnapshot
	{
		get
		{
			return (ServerProfileSnapshot)GetValue(ProfileSnapshotProperty);
		}
		set
		{
			SetValue(ProfileSnapshotProperty, value);
		}
	}

	public int TotalModCount
	{
		get
		{
			return (int)GetValue(TotalModCountProperty);
		}
		protected set
		{
			SetValue(TotalModCountProperty, value);
		}
	}

	public int OutOfDateModCount
	{
		get
		{
			return (int)GetValue(OutOfDateModCountProperty);
		}
		protected set
		{
			SetValue(OutOfDateModCountProperty, value);
		}
	}

	public static bool EnableUpdateModStatus { get; set; } = true;

	public event EventHandler StatusUpdate;

	public void Dispose()
	{
		if (motdIntervalTimer != null)
		{
			motdIntervalTimer.Stop();
			motdIntervalTimer.Elapsed -= async delegate
			{
				await HandleMotDIntervalTimer();
			};
			motdIntervalTimer.Dispose();
			motdIntervalTimer = null;
		}
		updateRegistration?.DisposeAsync().DoNotWait();
	}

	public Task AttachToProfile(ServerProfile profile)
	{
		AttachToProfileCore(profile);
		GetProfilePropertyChanges(profile);
		return TaskUtils.FinishedTask;
	}

	private void AttachToProfileCore(ServerProfile profile)
	{
		UnregisterForUpdates();
		if (ProfileSnapshot == null)
		{
			lastModStatusQuery = DateTime.MinValue;
		}
		ProfileSnapshot = ServerProfileSnapshot.Create(profile);
		motdIntervalTimer = new System.Timers.Timer(ProfileSnapshot.MOTDInterval * 60 * 1000);
		motdIntervalTimer.Elapsed += async delegate
		{
			await HandleMotDIntervalTimer();
		};
		if (Version.TryParse(profile.LastInstalledVersion, out var result))
		{
			Version = result;
		}
		RegisterForUpdates();
	}

	private void GetProfilePropertyChanges(ServerProfile profile)
	{
		foreach (PropertyChangeNotifier profileNotifier in profileNotifiers)
		{
			profileNotifier.Dispose();
		}
		profileNotifiers.Clear();
		profileNotifiers.AddRange(PropertyChangeNotifier.GetNotifiers(profile, new DependencyProperty[12]
		{
			ServerProfile.ProfileNameProperty,
			ServerProfile.InstallDirectoryProperty,
			ServerProfile.ServerPortProperty,
			ServerProfile.QueryPortProperty,
			ServerProfile.ServerIPProperty,
			ServerProfile.MaxPlayersProperty,
			ServerProfile.ServerPasswordProperty,
			ServerProfile.AdminPasswordProperty,
			ServerProfile.ServerMapProperty,
			ServerProfile.ServerModIdsProperty,
			ServerProfile.TotalConversionModIdProperty,
			ServerProfile.MOTDIntervalProperty
		}, delegate
		{
			if (Status == ServerStatus.Stopped || Status == ServerStatus.Uninstalled || Status == ServerStatus.Unknown || Status == ServerStatus.Updating)
			{
				AttachToProfileCore(profile);
			}
		}));
	}

	private void GetServerEndpoints(out IPEndPoint localServerQueryEndPoint, out IPEndPoint steamServerQueryEndPoint)
	{
		localServerQueryEndPoint = null;
		steamServerQueryEndPoint = null;
		if (!ushort.TryParse(ProfileSnapshot.QueryPort.ToString(), out var _))
		{
			_logger.Error($"Port is out of range ({ProfileSnapshot.QueryPort})");
			return;
		}
		localServerQueryEndPoint = new IPEndPoint(ProfileSnapshot.ServerIPAddress, Convert.ToUInt16(ProfileSnapshot.QueryPort));
		steamServerQueryEndPoint = null;
		if (string.IsNullOrWhiteSpace(Config.Default.MachinePublicIP))
		{
			return;
		}
		if (IPAddress.TryParse(Config.Default.MachinePublicIP, out var address))
		{
			steamServerQueryEndPoint = new IPEndPoint(address, Convert.ToUInt16(ProfileSnapshot.QueryPort));
			return;
		}
		try
		{
			IPAddress[] hostAddresses = Dns.GetHostAddresses(Config.Default.MachinePublicIP);
			if (hostAddresses.Length != 0)
			{
				steamServerQueryEndPoint = new IPEndPoint(hostAddresses[0], Convert.ToUInt16(ProfileSnapshot.QueryPort));
			}
		}
		catch (Exception ex)
		{
			_logger.Error("GetServerEndpoints - Failed to resolve DNS address " + Config.Default.MachinePublicIP + ". " + ex.Message + "\r\n" + ex.StackTrace);
		}
	}

	public string GetServerExe()
	{
		return Path.Combine(ProfileSnapshot.InstallDirectory, Config.Default.ServerBinaryRelativePath, Config.Default.ServerExe);
	}

	public string GetServerLauncherFile()
	{
		return Path.Combine(ProfileSnapshot.InstallDirectory, Config.Default.ServerConfigRelativePath, Config.Default.LauncherFile);
	}

	private void ProcessStatusUpdate(IAsyncDisposable registration, ServerStatusUpdate update)
	{
		if (registration != updateRegistration)
		{
			return;
		}
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			ServerStatus status = Status;
			AvailabilityStatus availability = Availability;
			switch (update.Status)
			{
			case WatcherServerStatus.Unknown:
				if (status != ServerStatus.Updating)
				{
					UpdateServerStatus(ServerStatus.Unknown, AvailabilityStatus.Unknown, sendAlert: false);
				}
				if (motdIntervalTimer != null && motdIntervalTimer.Enabled)
				{
					motdIntervalTimer.Stop();
				}
				break;
			case WatcherServerStatus.NotInstalled:
				if (status != ServerStatus.Updating)
				{
					UpdateServerStatus(ServerStatus.Uninstalled, AvailabilityStatus.Unavailable, sendAlert: false);
				}
				if (motdIntervalTimer != null && motdIntervalTimer.Enabled)
				{
					motdIntervalTimer.Stop();
				}
				break;
			case WatcherServerStatus.Stopped:
				if (status != ServerStatus.Updating)
				{
					UpdateServerStatus(ServerStatus.Stopped, AvailabilityStatus.Unavailable, status == ServerStatus.Initializing || status == ServerStatus.Running || status == ServerStatus.Stopping);
				}
				if (motdIntervalTimer != null && motdIntervalTimer.Enabled)
				{
					motdIntervalTimer.Stop();
				}
				break;
			case WatcherServerStatus.Initializing:
				if (status != ServerStatus.Stopping)
				{
					UpdateServerStatus(ServerStatus.Initializing, AvailabilityStatus.Unavailable, status != ServerStatus.Initializing && status != ServerStatus.Unknown);
				}
				if (motdIntervalTimer != null && motdIntervalTimer.Enabled)
				{
					motdIntervalTimer.Stop();
				}
				break;
			case WatcherServerStatus.LocalSuccess:
				if (status != ServerStatus.Stopping)
				{
					UpdateServerStatus(ServerStatus.Running, AvailabilityStatus.LocalOnly, status != ServerStatus.Running && status != ServerStatus.Unknown);
					if (ProfileSnapshot.MOTDIntervalEnabled && motdIntervalTimer != null && !motdIntervalTimer.Enabled)
					{
						motdIntervalTimer.Start();
					}
				}
				else if (motdIntervalTimer != null && motdIntervalTimer.Enabled)
				{
					motdIntervalTimer.Stop();
				}
				break;
			case WatcherServerStatus.ExternalSkipped:
				if (status != ServerStatus.Stopping)
				{
					UpdateServerStatus(ServerStatus.Running, (availability >= AvailabilityStatus.PublicOnly) ? AvailabilityStatus.PublicOnly : AvailabilityStatus.LocalOnly, status != ServerStatus.Running && status != ServerStatus.Unknown);
					if (ProfileSnapshot.MOTDIntervalEnabled && motdIntervalTimer != null && !motdIntervalTimer.Enabled)
					{
						motdIntervalTimer.Start();
					}
				}
				else if (motdIntervalTimer != null && motdIntervalTimer.Enabled)
				{
					motdIntervalTimer.Stop();
				}
				break;
			case WatcherServerStatus.ExternalSuccess:
				if (status != ServerStatus.Stopping)
				{
					UpdateServerStatus(ServerStatus.Running, AvailabilityStatus.PublicOnly, status != ServerStatus.Running && status != ServerStatus.Unknown);
					if (ProfileSnapshot.MOTDIntervalEnabled && motdIntervalTimer != null && !motdIntervalTimer.Enabled)
					{
						motdIntervalTimer.Start();
					}
				}
				else if (motdIntervalTimer != null && motdIntervalTimer.Enabled)
				{
					motdIntervalTimer.Stop();
				}
				break;
			case WatcherServerStatus.Published:
				if (status != ServerStatus.Stopping)
				{
					UpdateServerStatus(ServerStatus.Running, AvailabilityStatus.Available, status != ServerStatus.Running && status != ServerStatus.Unknown);
					if (ProfileSnapshot.MOTDIntervalEnabled && motdIntervalTimer != null && !motdIntervalTimer.Enabled)
					{
						motdIntervalTimer.Start();
					}
				}
				else if (motdIntervalTimer != null && motdIntervalTimer.Enabled)
				{
					motdIntervalTimer.Stop();
				}
				break;
			default:
				if (motdIntervalTimer != null && motdIntervalTimer.Enabled)
				{
					motdIntervalTimer.Stop();
				}
				break;
			}
			int players = Players;
			Players = update.OnlinePlayerCount;
			MaxPlayers = ((int?)update.ServerInfo?.MaxPlayers) ?? ProfileSnapshot.MaxPlayerCount;
			if (players != Players)
			{
				PluginHelper.Instance.ProcessAlert(AlertType.OnlinePlayerCountChanged, ProfileSnapshot.ProfileName, $"{Config.Default.Alert_OnlinePlayerCountChange} {Players} / {MaxPlayers}");
			}
			if (update.ServerInfo != null)
			{
				Match match = Regex.Match(update.ServerInfo.Name, "\\(v([0-9]+\\.[0-9]*)\\)");
				if (match.Success && match.Groups.Count >= 2)
				{
					string value = match.Groups[1].Value;
					if (!string.IsNullOrWhiteSpace(value) && Version.TryParse(value, out var result))
					{
						Version = result;
					}
				}
			}
			UpdateModStatus();
			serverProcess = update.Process;
			this.StatusUpdate?.Invoke(this, EventArgs.Empty);
		}).DoNotWait();
	}

	private async void UpdateModStatus()
	{
		if (!EnableUpdateModStatus || DateTime.Now < lastModStatusQuery.AddMilliseconds(900000.0))
		{
			return;
		}
		int num = 0;
		List<string> modIdList = new List<string>();
		if (!string.IsNullOrWhiteSpace(ProfileSnapshot.ServerMapModId))
		{
			modIdList.Add(ProfileSnapshot.ServerMapModId);
		}
		if (!string.IsNullOrWhiteSpace(ProfileSnapshot.TotalConversionModId))
		{
			modIdList.Add(ProfileSnapshot.TotalConversionModId);
		}
		modIdList.AddRange(ProfileSnapshot.ServerModIds);
		modIdList = ModUtils.ValidateModList(modIdList);
		int totalModCount = modIdList.Count;
		if (totalModCount > 0)
		{
			PublishedFileDetailsResponse response = await Task.Run(() => SteamUtils.GetSteamModDetails(modIdList));
			string modsRootFolder = Path.Combine(ProfileSnapshot.InstallDirectory, Config.Default.ServerModsRelativePath);
			num = ModDetailList.GetModDetails(modIdList, modsRootFolder, null, response).Count((ModDetail m) => m.IsValid && !m.UpToDate);
		}
		if (num > 0 && OutOfDateModCount != num && !string.IsNullOrWhiteSpace(Config.Default.Alert_ModUpdateDetected))
		{
			PluginHelper.Instance.ProcessAlert(AlertType.ModUpdateDetected, ProfileSnapshot.ProfileName, $"{Config.Default.Alert_ModUpdateDetected} {num}");
		}
		TotalModCount = totalModCount;
		OutOfDateModCount = num;
		lastModStatusQuery = DateTime.Now;
		_logger.Debug(string.Format("{0} performed - {1} - {2} / {3}", "UpdateModStatus", ProfileSnapshot.ProfileName, num, totalModCount));
	}

	private void RegisterForUpdates()
	{
		if (updateRegistration == null)
		{
			GetServerEndpoints(out var localServerQueryEndPoint, out var steamServerQueryEndPoint);
			if (localServerQueryEndPoint != null && steamServerQueryEndPoint != null)
			{
				updateRegistration = ServerStatusWatcher.Instance.RegisterForUpdates(ProfileSnapshot.InstallDirectory, ProfileSnapshot.ProfileId, localServerQueryEndPoint, steamServerQueryEndPoint, ProcessStatusUpdate);
			}
		}
	}

	private void UnregisterForUpdates()
	{
		motdIntervalTimer.Stop();
		motdIntervalTimer.Elapsed -= async delegate
		{
			await HandleMotDIntervalTimer();
		};
		updateRegistration?.DisposeAsync().DoNotWait();
		updateRegistration = null;
	}

	public Task StartAsync()
	{
		if (!Environment.Is64BitOperatingSystem)
		{
			MessageBox.Show("The server requires a 64-bit operating system to run. Your operating system is 32-bit and therefore the Ark Server Manager cannot start the server. You may still load and save profiles and settings files for use on other machines.", "64-bit OS Required", MessageBoxButton.OK, MessageBoxImage.Hand);
			return TaskUtils.FinishedTask;
		}
		ServerStatus status = Status;
		if (status == ServerStatus.Stopping || (uint)(status - 3) <= 1u)
		{
			_logger.Debug("StartAsync - Server " + ProfileSnapshot.ProfileName + " already running.");
			return TaskUtils.FinishedTask;
		}
		UnregisterForUpdates();
		string serverExe = GetServerExe();
		string serverLauncherFile = GetServerLauncherFile();
		if (Config.Default.ManageFirewallAutomatically)
		{
			if (SecurityUtils.IsAdministrator())
			{
				List<int> list = new List<int> { ProfileSnapshot.ServerPort, ProfileSnapshot.ServerPeerPort, ProfileSnapshot.QueryPort };
				if (ProfileSnapshot.RCONEnabled)
				{
					list.Add(ProfileSnapshot.RCONPort);
				}
				if (!FirewallUtils.CreateFirewallRules(serverExe, list, Config.Default.FirewallRulePrefix + " " + ProfileSnapshot.ServerName, "", Config.Default.FirewallRulePrefix.Replace(":", "")) && MessageBox.Show("Failed to automatically set firewall rules. If you are running custom firewall software, you may need to set your firewall rules manually. You may turn off automatic firewall management in Settings.\r\n\r\nWould you like to continue running the server anyway?", "Automatic Firewall Management Error", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.No)
				{
					return TaskUtils.FinishedTask;
				}
			}
			else if (MessageBox.Show("Failed to automatically set firewall rules. You must be running the server manager as an administrator to manage the firewall rules.\r\n\r\nWould you like to continue running the server anyway?", "Automatic Firewall Management Error", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.No)
			{
				return TaskUtils.FinishedTask;
			}
		}
		CheckServerWorldFileExists();
		UpdateServerStatus(ServerStatus.Initializing, sendAlert: false);
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = serverLauncherFile
			}).EnableRaisingEvents = true;
		}
		catch (Win32Exception innerException)
		{
			UpdateServerStatus(ServerStatus.Unknown, AvailabilityStatus.Unavailable, sendAlert: false);
			throw new FileNotFoundException("Unable to find " + Config.Default.LauncherFile + " at " + serverLauncherFile + ". Server Install Directory: " + ProfileSnapshot.InstallDirectory, serverLauncherFile, innerException);
		}
		finally
		{
			RegisterForUpdates();
		}
		return TaskUtils.FinishedTask;
	}

	public async Task StopAsync()
	{
		ServerStatus status = Status;
		if ((uint)(status - 3) > 1u)
		{
			return;
		}
		try
		{
			if (serverProcess == null)
			{
				return;
			}
			UpdateServerStatus(ServerStatus.Stopping, AvailabilityStatus.Unavailable, sendAlert: true);
			await ProcessUtils.SendStopAsync(serverProcess).ContinueWith((Func<Task, Task>)async delegate
			{
				if (serverProcess.HasExited)
				{
					await TaskUtils.RunOnUIThreadAsync(delegate
					{
						CheckServerWorldFileExists();
					});
				}
			}).ContinueWith((Func<Task<Task>, Task>)async delegate
			{
				await TaskUtils.RunOnUIThreadAsync(delegate
				{
					UpdateServerStatus(ServerStatus.Stopped, AvailabilityStatus.Unavailable, sendAlert: false);
				});
			});
		}
		catch (InvalidOperationException)
		{
			UpdateServerStatus(ServerStatus.Unknown, AvailabilityStatus.Unavailable, sendAlert: false);
		}
	}

	public async Task<bool> UpgradeAsync(CancellationToken cancellationToken, bool updateServer, BranchSnapshot branch, bool validate, bool updateMods, ProgressDelegate progressCallback)
	{
		return await UpgradeAsync(cancellationToken, updateServer, branch, validate, updateMods, null, progressCallback);
	}

	public async Task<bool> UpgradeAsync(CancellationToken cancellationToken, bool updateServer, BranchSnapshot branch, bool validate, bool updateMods, string[] updateModIds, ProgressDelegate progressCallback)
	{
		if (updateServer && !Environment.Is64BitOperatingSystem && MessageBox.Show("The server requires a 64-bit operating system to run. Your operating system is 32-bit and therefore the Ark Server Manager will be unable to start the server, but you may still install it or load and save profiles and settings files for use on other machines.\r\n\r\nDo you wish to continue?", "64-bit OS Required", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.No)
		{
			return false;
		}
		try
		{
			await StopAsync();
			bool flag = Status == ServerStatus.Uninstalled;
			UpdateServerStatus(ServerStatus.Updating, sendAlert: false);
			string steamCmdFile = SteamCmdUpdater.GetSteamCmdFile(Config.Default.DataDir);
			if (string.IsNullOrWhiteSpace(steamCmdFile) || !File.Exists(steamCmdFile))
			{
				progressCallback?.Invoke(0, "[UPDATER] ***********************************");
				progressCallback?.Invoke(0, "[UPDATER] ERROR: SteamCMD could not be found. Expected location is " + steamCmdFile);
				progressCallback?.Invoke(0, "[UPDATER] ***********************************");
				return false;
			}
			DateTime startTime = DateTime.Now;
			bool gotNewVersion = false;
			bool downloadSuccessful = false;
			bool success;
			if (updateServer)
			{
				string branchInfo = ServerApp.GetBranchInfo(branch?.AppIdServer, branch?.BranchName);
				progressCallback?.Invoke(0, "[UPDATER] Starting server update.");
				progressCallback?.Invoke(0, "[UPDATER] Server branch: " + branchInfo + ".");
				progressCallback?.Invoke(0, "[UPDATER] Profile name: " + ProfileSnapshot.ProfileName + ".");
				StringBuilder steamCmdInstallServerBetaArgs = new StringBuilder();
				if (!string.IsNullOrWhiteSpace(branch?.BranchName))
				{
					steamCmdInstallServerBetaArgs.AppendFormat(Config.Default.SteamCmdInstallServerBetaNameArgsFormat, branch.BranchName);
					if (!string.IsNullOrWhiteSpace(branch?.BranchPassword))
					{
						steamCmdInstallServerBetaArgs.Append(" ");
						steamCmdInstallServerBetaArgs.AppendFormat(Config.Default.SteamCmdInstallServerBetaPasswordArgsFormat, branch?.BranchPassword);
					}
				}
				if (flag && Config.Default.AutoUpdate_EnableUpdate && !string.IsNullOrWhiteSpace(Config.Default.AutoUpdate_CacheDir))
				{
					string cacheFolder = ServerApp.GetServerCacheFolder(branch?.AppIdServer, branch?.BranchName);
					if (!string.IsNullOrWhiteSpace(cacheFolder) && Directory.Exists(cacheFolder))
					{
						progressCallback?.Invoke(0, "[UPDATER] Installing server from local cache...may take a while to copy all the files.");
						string installationFolder = ProfileSnapshot.InstallDirectory;
						int count = 0;
						await Task.Run(delegate
						{
							ServerApp.DirectoryCopy(cacheFolder, installationFolder, copySubFolders: true, Config.Default.AutoUpdate_UseSmartCopy, delegate
							{
								count++;
								progressCallback?.Invoke(0, ".", count % 200 == 0);
							});
						}, cancellationToken);
					}
				}
				progressCallback?.Invoke(0, "");
				progressCallback?.Invoke(0, "[UPDATER] Updating server from steam.");
				downloadSuccessful = !Config.Default.SteamCmdRedirectOutput;
				DataReceivedEventHandler dataReceivedEventHandler = delegate(object s, DataReceivedEventArgs e)
				{
					string text2 = e.Data ?? string.Empty;
					progressCallback?.Invoke(0, text2);
					if (!gotNewVersion && text2.Contains("downloading,"))
					{
						gotNewVersion = true;
					}
					if (text2.StartsWith("Success!"))
					{
						downloadSuccessful = true;
					}
				};
				bool flag2 = CommonConfig.Default.SteamCmdRemoveQuit && !Config.Default.SteamCmdRedirectOutput;
				string steamCmdArgs = SteamUtils.BuildSteamCmdArguments(flag2, Config.Default.SteamCmdInstallServerArgsFormat, Config.Default.SteamCmd_AnonymousUsername, ProfileSnapshot.InstallDirectory, ProfileSnapshot.AppIdServer, steamCmdInstallServerBetaArgs.ToString(), validate ? "validate" : string.Empty);
				string dataDir = Config.Default.DataDir;
				List<int> exitStatusList = SteamUtils.GetExitStatusList(Config.Default.SteamCmdIgnoreExitStatusCodes);
				success = await ServerUpdater.UpgradeServerAsync(steamCmdFile, steamCmdArgs, dataDir, null, null, ProfileSnapshot.InstallDirectory, exitStatusList, Config.Default.SteamCmdRedirectOutput ? dataReceivedEventHandler : null, cancellationToken, (!flag2) ? ProcessWindowStyle.Minimized : ProcessWindowStyle.Normal);
				if (success && downloadSuccessful)
				{
					progressCallback?.Invoke(0, "[UPDATER] Finished server update.");
					if (Directory.Exists(ProfileSnapshot.InstallDirectory))
					{
						if (!Config.Default.SteamCmdRedirectOutput)
						{
							gotNewVersion = ServerApp.HasNewServerVersion(ProfileSnapshot.InstallDirectory, startTime);
						}
						progressCallback?.Invoke(0, "[UPDATER] New server version - " + gotNewVersion.ToString().ToUpperInvariant() + ".");
						string versionFile = Path.Combine(ProfileSnapshot.InstallDirectory, Config.Default.VersionFile);
						Version = ServerApp.GetServerVersion(versionFile);
						progressCallback?.Invoke(0, string.Format("{0} Server version: {1}\r\n", "[UPDATER]", Version));
					}
				}
				else
				{
					success = false;
					progressCallback?.Invoke(0, "[UPDATER] ****************************");
					progressCallback?.Invoke(0, "[UPDATER] ERROR: Failed server update.");
					progressCallback?.Invoke(0, "[UPDATER] ****************************");
					progressCallback?.Invoke(0, "[UPDATER] Check steamcmd logs for more information why the server update failed.\r\n");
					if (Config.Default.SteamCmdRedirectOutput)
					{
						progressCallback?.Invoke(0, "[UPDATER] If the server update keeps failing try disabling the '" + _globalizer.GetResourceString("GlobalSettings_SteamCmdRedirectOutputLabel") + "' option in the settings window.\r\n");
					}
				}
			}
			else
			{
				success = true;
			}
			if (success)
			{
				if (updateMods)
				{
					List<string> modIdList = new List<string>();
					if (updateModIds == null || updateModIds.Length == 0)
					{
						if (!string.IsNullOrWhiteSpace(ProfileSnapshot.ServerMapModId))
						{
							modIdList.Add(ProfileSnapshot.ServerMapModId);
						}
						if (!string.IsNullOrWhiteSpace(ProfileSnapshot.TotalConversionModId))
						{
							modIdList.Add(ProfileSnapshot.TotalConversionModId);
						}
						modIdList.AddRange(ProfileSnapshot.ServerModIds);
					}
					else
					{
						modIdList.AddRange(updateModIds);
					}
					modIdList = ModUtils.ValidateModList(modIdList);
					PublishedFileDetailsResponse modDetails = SteamUtils.GetSteamModDetails(modIdList);
					bool forceUpdateMods = Config.Default.ServerUpdate_ForceUpdateModsIfNoSteamInfo || string.IsNullOrWhiteSpace(SteamUtils.SteamWebApiKey);
					if (modDetails == null && forceUpdateMods)
					{
						modDetails = new PublishedFileDetailsResponse();
					}
					if (modDetails != null)
					{
						List<string> failedMods = new List<string>(modIdList.Count);
						for (int index = 0; index < modIdList.Count; index++)
						{
							string modId = modIdList[index];
							_ = modId;
							gotNewVersion = false;
							downloadSuccessful = false;
							progressCallback?.Invoke(0, string.Format("{0} Started processing mod {1} of {2}.", "[UPDATER]", index + 1, modIdList.Count));
							PublishedFileDetail modDetail = modDetails.publishedfiledetails?.FirstOrDefault((PublishedFileDetail m) => m.publishedfileid.Equals(modId, StringComparison.OrdinalIgnoreCase));
							string modTitle = modId + " - " + (modDetail?.title ?? "<unknown>");
							progressCallback?.Invoke(0, "[UPDATER] Mod " + modTitle + ".");
							bool flag3 = true;
							bool flag4 = true;
							bool flag5 = false;
							if (modDetail?.creator_app_id != null && !modDetail.creator_app_id.Equals(ProfileSnapshot.AppId, StringComparison.OrdinalIgnoreCase))
							{
								progressCallback?.Invoke(0, "[UPDATER] ***************************************************************************");
								progressCallback?.Invoke(0, "[UPDATER] ERROR: Mod cannot be updated, this mod does not belong to this application.");
								progressCallback?.Invoke(0, "[UPDATER] ***************************************************************************");
								flag3 = false;
								flag4 = false;
								flag5 = true;
							}
							string modCachePath = ModUtils.GetModCachePath(modId, ProfileSnapshot.AppId);
							string cacheTimeFile = ModUtils.GetLatestModCacheTimeFile(modId, ProfileSnapshot.AppId);
							string modPath = ModUtils.GetModPath(ProfileSnapshot.InstallDirectory, modId);
							string modTimeFile = ModUtils.GetLatestModTimeFile(ProfileSnapshot.InstallDirectory, modId);
							bool modSuccess;
							if (flag3)
							{
								if (Config.Default.ServerUpdate_ForceUpdateMods)
								{
									progressCallback?.Invoke(0, "[UPDATER] Forcing mod download - ASM setting is TRUE.");
								}
								else if (modDetail == null)
								{
									if (forceUpdateMods)
									{
										progressCallback?.Invoke(0, "[UPDATER] Forcing mod download - Mod details not available and ASM setting is TRUE.");
									}
									else
									{
										progressCallback?.Invoke(0, "[UPDATER] *******************************************************************");
										progressCallback?.Invoke(0, "[UPDATER] ERROR: Mod cannot be updated, unable to download steam information.");
										progressCallback?.Invoke(0, "[UPDATER] *******************************************************************");
										progressCallback?.Invoke(0, "[UPDATER] If the mod update keeps failing try enabling the '" + _globalizer.GetResourceString("GlobalSettings_ForceUpdateModsIfNoSteamInfoLabel") + "' option in the settings window.\r\n");
										flag3 = false;
										flag4 = false;
										flag5 = true;
									}
								}
								else if (modDetail.time_updated <= 0)
								{
									progressCallback?.Invoke(0, "[UPDATER] Forcing mod download - mod is private.");
								}
								else
								{
									int modLatestTime = ModUtils.GetModLatestTime(cacheTimeFile);
									if (modLatestTime <= 0)
									{
										progressCallback?.Invoke(0, "[UPDATER] Forcing mod download - mod cache is not versioned.");
									}
									else if (modDetail.time_updated <= modLatestTime)
									{
										progressCallback?.Invoke(0, "[UPDATER] Skipping mod download - mod cache has the latest version.");
										flag3 = false;
									}
								}
								if (flag3)
								{
									downloadSuccessful = !Config.Default.SteamCmdRedirectOutput;
									DataReceivedEventHandler dataReceivedEventHandler2 = delegate(object s, DataReceivedEventArgs e)
									{
										string text2 = e.Data ?? string.Empty;
										progressCallback?.Invoke(0, text2);
										if (text2.StartsWith("Success."))
										{
											downloadSuccessful = true;
										}
									};
									progressCallback?.Invoke(0, "[UPDATER] Starting mod download.");
									_ = string.Empty;
									bool flag6 = CommonConfig.Default.SteamCmdRemoveQuit && !Config.Default.SteamCmdRedirectOutput;
									string steamCmdArgs2 = ((!Config.Default.SteamCmd_UseAnonymousCredentials) ? SteamUtils.BuildSteamCmdArguments(flag6, Config.Default.SteamCmdInstallModArgsFormat, Config.Default.SteamCmd_Username, ProfileSnapshot.AppId, modId) : SteamUtils.BuildSteamCmdArguments(flag6, Config.Default.SteamCmdInstallModArgsFormat, Config.Default.SteamCmd_AnonymousUsername, ProfileSnapshot.AppId, modId));
									string dataDir2 = Config.Default.DataDir;
									List<int> exitStatusList2 = SteamUtils.GetExitStatusList(Config.Default.SteamCmdIgnoreExitStatusCodes);
									modSuccess = await ServerUpdater.UpgradeModsAsync(steamCmdFile, steamCmdArgs2, dataDir2, null, null, exitStatusList2, Config.Default.SteamCmdRedirectOutput ? dataReceivedEventHandler2 : null, cancellationToken, (!flag6) ? ProcessWindowStyle.Minimized : ProcessWindowStyle.Normal);
									if (modSuccess && downloadSuccessful)
									{
										progressCallback?.Invoke(0, "[UPDATER] Finished mod download.");
										flag4 = true;
										if (Directory.Exists(modCachePath))
										{
											gotNewVersion = new DirectoryInfo(modCachePath).GetFiles("*.*", SearchOption.AllDirectories).Any((FileInfo file) => file.LastWriteTime >= startTime);
											progressCallback?.Invoke(0, "[UPDATER] New mod version - " + gotNewVersion.ToString().ToUpperInvariant() + ".");
											string text = modDetail?.time_updated.ToString() ?? string.Empty;
											if (modDetail == null || modDetail.time_updated <= 0)
											{
												text = ModUtils.GetSteamWorkshopLatestTime(ModUtils.GetSteamWorkshopFile(ProfileSnapshot.AppId), modId).ToString();
											}
											File.WriteAllText(cacheTimeFile, text);
											progressCallback?.Invoke(0, "[UPDATER] Mod Cache version: " + text);
										}
									}
									else
									{
										modSuccess = false;
										progressCallback?.Invoke(0, "[UPDATER] ***************************");
										progressCallback?.Invoke(0, "[UPDATER] ERROR: Mod download failed.");
										progressCallback?.Invoke(0, "[UPDATER] ***************************");
										progressCallback?.Invoke(0, "[UPDATER] Check steamcmd logs for more information why the mod update failed.\r\n");
										if (Config.Default.SteamCmdRedirectOutput)
										{
											progressCallback?.Invoke(0, "[UPDATER] If the mod update keeps failing try disabling the '" + _globalizer.GetResourceString("GlobalSettings_SteamCmdRedirectOutputLabel") + "' option in the settings window.\r\n");
										}
										flag4 = false;
									}
								}
								else
								{
									modSuccess = !flag5;
								}
							}
							else
							{
								modSuccess = !flag5;
							}
							if (flag4)
							{
								if (Config.Default.ServerUpdate_ForceCopyMods)
								{
									progressCallback?.Invoke(0, "[UPDATER] Forcing mod copy - Server Manager setting is TRUE.");
								}
								else
								{
									int modLatestTime2 = ModUtils.GetModLatestTime(modTimeFile);
									if (modLatestTime2 <= 0)
									{
										progressCallback?.Invoke(0, "[UPDATER] Forcing mod copy - mod is not versioned.");
									}
									else
									{
										int modLatestTime = ModUtils.GetModLatestTime(cacheTimeFile);
										if (modLatestTime <= modLatestTime2)
										{
											progressCallback?.Invoke(0, "[UPDATER] Skipping mod copy - mod has the latest version.");
											progressCallback?.Invoke(0, string.Format("{0} Mod version: {1}", "[UPDATER]", modLatestTime2));
											flag4 = false;
										}
									}
								}
								if (flag4)
								{
									try
									{
										if (Directory.Exists(modCachePath))
										{
											progressCallback?.Invoke(0, "[UPDATER] Started mod copy.");
											int count2 = 0;
											await Task.Run(delegate
											{
												ModUtils.CopyMod(modCachePath, modPath, modId, delegate
												{
													count2++;
													progressCallback?.Invoke(0, ".", count2 % 200 == 0);
												});
											}, cancellationToken);
											progressCallback?.Invoke(0, "");
											progressCallback?.Invoke(0, "[UPDATER] Finished mod copy.");
											int modLatestTime3 = ModUtils.GetModLatestTime(modTimeFile);
											progressCallback?.Invoke(0, string.Format("{0} Mod version: {1}", "[UPDATER]", modLatestTime3));
										}
										else
										{
											modSuccess = false;
											progressCallback?.Invoke(0, "[UPDATER] ****************************************************");
											progressCallback?.Invoke(0, "[UPDATER] ERROR: Mod cache was not found, mod was not updated.");
											progressCallback?.Invoke(0, "[UPDATER] ****************************************************");
										}
									}
									catch (Exception ex)
									{
										modSuccess = false;
										progressCallback?.Invoke(0, "[UPDATER] ***********************");
										progressCallback?.Invoke(0, "[UPDATER] ERROR: Failed mod copy.\r\n" + ex.Message);
										progressCallback?.Invoke(0, "[UPDATER] ***********************");
									}
								}
							}
							if (!modSuccess)
							{
								success = false;
								failedMods.Add($"{index + 1} of {modIdList.Count} - {modTitle}");
							}
							progressCallback?.Invoke(0, "[UPDATER] Finished processing mod " + modId + ".\r\n");
						}
						if (failedMods.Count > 0)
						{
							progressCallback?.Invoke(0, "[UPDATER] **************************************************************************");
							progressCallback?.Invoke(0, "[UPDATER] ERROR: The following mods failed the update, check above for more details.");
							foreach (string item in failedMods)
							{
								progressCallback?.Invoke(0, "[UPDATER] " + item);
							}
							progressCallback?.Invoke(0, "[UPDATER] **************************************************************************\r\n");
						}
					}
					else
					{
						success = false;
						progressCallback?.Invoke(0, "[UPDATER] ********************************************************************");
						progressCallback?.Invoke(0, "[UPDATER] ERROR: Mods cannot be updated, unable to download steam information.");
						progressCallback?.Invoke(0, "[UPDATER] ********************************************************************\r\n");
						if (!Config.Default.ServerUpdate_ForceUpdateModsIfNoSteamInfo)
						{
							progressCallback?.Invoke(0, "[UPDATER] If the mod update keeps failing try enabling the '" + _globalizer.GetResourceString("GlobalSettings_ForceUpdateModsIfNoSteamInfoLabel") + "' option in the settings window.\r\n");
						}
					}
				}
			}
			else if (updateServer && updateMods)
			{
				progressCallback?.Invoke(0, "[UPDATER] ***********************************************************");
				progressCallback?.Invoke(0, "[UPDATER] ERROR: Mods were not processed as server update had errors.");
				progressCallback?.Invoke(0, "[UPDATER] ***********************************************************\r\n");
			}
			progressCallback?.Invoke(0, "[UPDATER] Finished upgrade process.");
			return success;
		}
		catch (TaskCanceledException)
		{
			return false;
		}
		finally
		{
			lastModStatusQuery = DateTime.MinValue;
			UpdateServerStatus(ServerStatus.Stopped, sendAlert: false);
		}
	}

	private void CheckServerWorldFileExists()
	{
		ServerApp serverApp = new ServerApp();
		serverApp.BackupWorldFile = false;
		serverApp.DeleteOldBackupFiles = false;
		serverApp.SendAlerts = false;
		serverApp.SendEmails = false;
		serverApp.OutputLogs = false;
		serverApp.CheckServerWorldFileExists(ProfileSnapshot);
	}

	public void DeleteFirewallRules()
	{
		if (Config.Default.ManageFirewallAutomatically && SecurityUtils.IsAdministrator())
		{
			FirewallUtils.DeleteFirewallRules(GetServerExe());
		}
	}

	public void ResetModCheckTimer()
	{
		lastModStatusQuery = DateTime.MinValue;
	}

	public void UpdateServerStatus(ServerStatus serverStatus, bool sendAlert)
	{
		AvailabilityStatus availabilityStatus = Availability;
		switch (serverStatus)
		{
		case ServerStatus.Stopping:
		case ServerStatus.Stopped:
		case ServerStatus.Updating:
		case ServerStatus.Uninstalled:
			availabilityStatus = AvailabilityStatus.Unavailable;
			break;
		case ServerStatus.Unknown:
			availabilityStatus = AvailabilityStatus.Unknown;
			sendAlert = false;
			break;
		}
		UpdateServerStatus(serverStatus, availabilityStatus, sendAlert);
	}

	public void UpdateServerStatus(ServerStatus serverStatus, AvailabilityStatus availabilityStatus, bool sendAlert)
	{
		Status = serverStatus;
		Availability = availabilityStatus;
		UpdateServerStatusString();
		if (!string.IsNullOrWhiteSpace(Config.Default.Alert_ServerStatusChange) && sendAlert)
		{
			PluginHelper.Instance.ProcessAlert(AlertType.ServerStatusChange, ProfileSnapshot.ProfileName, Config.Default.Alert_ServerStatusChange + " " + StatusString);
		}
	}

	public void UpdateServerStatusString()
	{
		StatusString = GetServerStatusString(Status);
	}

	public static string GetServerStatusString(ServerStatus status)
	{
		return status switch
		{
			ServerStatus.Initializing => _globalizer.GetResourceString("ServerSettings_RuntimeStatusInitializingLabel"), 
			ServerStatus.Running => _globalizer.GetResourceString("ServerSettings_RuntimeStatusRunningLabel"), 
			ServerStatus.Stopped => _globalizer.GetResourceString("ServerSettings_RuntimeStatusStoppedLabel"), 
			ServerStatus.Stopping => _globalizer.GetResourceString("ServerSettings_RuntimeStatusStoppingLabel"), 
			ServerStatus.Uninstalled => _globalizer.GetResourceString("ServerSettings_RuntimeStatusUninstalledLabel"), 
			ServerStatus.Unknown => _globalizer.GetResourceString("ServerSettings_RuntimeStatusUnknownLabel"), 
			ServerStatus.Updating => _globalizer.GetResourceString("ServerSettings_RuntimeStatusUpdatingLabel"), 
			_ => _globalizer.GetResourceString("ServerSettings_RuntimeStatusUnknownLabel"), 
		};
	}

	public void DisableMotDIntervalTimer()
	{
		ServerProfileSnapshot profileSnapshot = ProfileSnapshot;
		profileSnapshot.MOTDIntervalEnabled = false;
		ProfileSnapshot = profileSnapshot;
		motdIntervalTimer.Stop();
	}

	private async Task HandleMotDIntervalTimer()
	{
		await TaskUtils.RunOnUIThreadAsync(async delegate
		{
			if (!string.IsNullOrWhiteSpace(ProfileSnapshot.MOTD))
			{
				if (ProfileSnapshot.RCONEnabled)
				{
					try
					{
						await SendMessageAsync(ProfileSnapshot.MOTD, CancellationToken.None);
						_logger.Debug("Message of the Day shown.");
					}
					catch (Exception)
					{
					}
					finally
					{
						CloseRconConsole();
					}
				}
				await Task.Delay(1);
			}
		});
	}

	private void CloseRconConsole()
	{
		if (_rconConsole != null)
		{
			_rconConsole.Dispose();
			_rconConsole = null;
			Task.Delay(1000).Wait();
		}
	}

	private void SetupRconConsole()
	{
		CloseRconConsole();
		if (ProfileSnapshot == null || !ProfileSnapshot.RCONEnabled)
		{
			return;
		}
		try
		{
			IPEndPoint endPoint = new IPEndPoint(ProfileSnapshot.ServerIPAddress, ProfileSnapshot.RCONPort);
			QueryMaster.Server serverInstance = ServerQuery.GetServerInstance(EngineType.Source, endPoint, false, 10000, 10000);
			if (serverInstance != null)
			{
				Task.Delay(1000).Wait();
				_rconConsole = serverInstance.GetControl(ProfileSnapshot.RCONPassword);
			}
		}
		catch (Exception)
		{
			_rconConsole = null;
		}
	}

	private async Task<bool> SendCommandAsync(string command, bool retryIfFailed)
	{
		if (ProfileSnapshot == null || !ProfileSnapshot.RCONEnabled)
		{
			return false;
		}
		if (string.IsNullOrWhiteSpace(command))
		{
			return false;
		}
		int num = 0;
		int num2 = 0;
		int num3 = ((!retryIfFailed) ? 1 : 3);
		while (num < num3 && num2 < 3)
		{
			SetupRconConsole();
			if (_rconConsole == null)
			{
				num2++;
				continue;
			}
			num2 = 0;
			try
			{
				_rconConsole.SendCommand(command);
				return true;
			}
			catch (Exception)
			{
			}
			num++;
		}
		return false;
	}

	private async Task<bool> SendMessageAsync(string message, CancellationToken token)
	{
		if (string.IsNullOrWhiteSpace(message))
		{
			return false;
		}
		bool flag = await SendCommandAsync(Config.Default.RCON_MessageCommand.ToLower() + " " + message, retryIfFailed: false);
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
}
