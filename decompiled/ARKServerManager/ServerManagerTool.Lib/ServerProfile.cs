using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Windows;
using Microsoft.Win32.TaskScheduler;
using NLog;
using NeXt.Vdf;
using Newtonsoft.Json;
using ServerManagerTool.Common.Enums;
using ServerManagerTool.Common.Interfaces;
using ServerManagerTool.Common.JsonConverters;
using ServerManagerTool.Common.Lib;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Enums;
using ServerManagerTool.Lib.Model;
using ServerManagerTool.Lib.ViewModel;
using ServerManagerTool.Utils;
using TinyCsvParser;
using TinyCsvParser.Mapping;
using WPFSharp.Globalizer;

namespace ServerManagerTool.Lib;

[DataContract]
public class ServerProfile : DependencyObject
{
	private const char CSV_DELIMITER = ';';

	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

	private string _lastSaveLocation = string.Empty;

	private FileSystemWatcher _serverFilesWatcherSaved;

	private FileSystemWatcher _serverFilesWatcherBinary;

	public static readonly DependencyProperty ProfileIDProperty = DependencyProperty.Register("ProfileID", typeof(string), typeof(ServerProfile), new PropertyMetadata(Guid.NewGuid().ToString()));

	public static readonly DependencyProperty ProfileNameProperty = DependencyProperty.Register("ProfileName", typeof(string), typeof(ServerProfile), new PropertyMetadata(Config.Default.DefaultServerProfileName));

	public static readonly DependencyProperty InstallDirectoryProperty = DependencyProperty.Register("InstallDirectory", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty LastInstalledVersionProperty = DependencyProperty.Register("LastInstalledVersion", typeof(string), typeof(ServerProfile), new PropertyMetadata(new Version(0, 0).ToString()));

	public static readonly DependencyProperty LastStartedProperty = DependencyProperty.Register("LastStarted", typeof(DateTime), typeof(ServerProfile), new PropertyMetadata(DateTime.MinValue));

	public static readonly DependencyProperty SequenceProperty = DependencyProperty.Register("Sequence", typeof(int), typeof(ServerProfile), new PropertyMetadata(99));

	public static readonly DependencyProperty ProfileToolTipProperty = DependencyProperty.Register("ProfileToolTip", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ServerNameProperty = DependencyProperty.Register("ServerName", typeof(string), typeof(ServerProfile), new PropertyMetadata(Config.Default.DefaultServerName));

	public static readonly DependencyProperty ServerNameLengthProperty = DependencyProperty.Register("ServerNameLength", typeof(int), typeof(ServerProfile), new PropertyMetadata(0));

	public static readonly DependencyProperty ServerNameLengthToLongProperty = DependencyProperty.Register("ServerNameLengthToLong", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ServerPasswordProperty = DependencyProperty.Register("ServerPassword", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty AdminPasswordProperty = DependencyProperty.Register("AdminPassword", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty SpectatorPasswordProperty = DependencyProperty.Register("SpectatorPassword", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ServerPortProperty = DependencyProperty.Register("ServerPort", typeof(int), typeof(ServerProfile), new PropertyMetadata(7777));

	public static readonly DependencyProperty ServerPeerPortProperty = DependencyProperty.Register("ServerPeerPort", typeof(int), typeof(ServerProfile), new PropertyMetadata(7778));

	public static readonly DependencyProperty QueryPortProperty = DependencyProperty.Register("QueryPort", typeof(int), typeof(ServerProfile), new PropertyMetadata(27015));

	public static readonly DependencyProperty PortsStringProperty = DependencyProperty.Register("PortsString", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ServerIPProperty = DependencyProperty.Register("ServerIP", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty EnableBanListURLProperty = DependencyProperty.Register("EnableBanListURL", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty BanListURLProperty = DependencyProperty.Register("BanListURL", typeof(string), typeof(ServerProfile), new PropertyMetadata("http://arkdedicated.com/banlist.txt"));

	public static readonly DependencyProperty EnableCustomDynamicConfigUrlProperty = DependencyProperty.Register("EnableCustomDynamicConfigUrl", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty CustomDynamicConfigUrlProperty = DependencyProperty.Register("CustomDynamicConfigUrl", typeof(string), typeof(ServerProfile), new PropertyMetadata(""));

	public static readonly DependencyProperty EnableCustomLiveTuningUrlProperty = DependencyProperty.Register("EnableCustomLiveTuningUrl", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty CustomLiveTuningUrlProperty = DependencyProperty.Register("CustomLiveTuningUrl", typeof(string), typeof(ServerProfile), new PropertyMetadata(""));

	public static readonly DependencyProperty MaxPlayersProperty = DependencyProperty.Register("MaxPlayers", typeof(int), typeof(ServerProfile), new PropertyMetadata(70));

	public static readonly DependencyProperty KickIdlePlayersPeriodProperty = DependencyProperty.Register("KickIdlePlayersPeriod", typeof(NullableValue<int>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<int>(hasValue: false, 3600)));

	public static readonly DependencyProperty RCONEnabledProperty = DependencyProperty.Register("RCONEnabled", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty RCONPortProperty = DependencyProperty.Register("RCONPort", typeof(int), typeof(ServerProfile), new PropertyMetadata(32330));

	public static readonly DependencyProperty RCONServerGameLogBufferProperty = DependencyProperty.Register("RCONServerGameLogBuffer", typeof(int), typeof(ServerProfile), new PropertyMetadata(600));

	public static readonly DependencyProperty AdminLoggingProperty = DependencyProperty.Register("AdminLogging", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ServerMapProperty = DependencyProperty.Register("ServerMap", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty TotalConversionModIdProperty = DependencyProperty.Register("TotalConversionModId", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ServerModIdsProperty = DependencyProperty.Register("ServerModIds", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty EnableExtinctionEventProperty = DependencyProperty.Register("EnableExtinctionEvent", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ExtinctionEventTimeIntervalProperty = DependencyProperty.Register("ExtinctionEventTimeInterval", typeof(int), typeof(ServerProfile), new PropertyMetadata(2592000));

	public static readonly DependencyProperty ExtinctionEventUTCProperty = DependencyProperty.Register("ExtinctionEventUTC", typeof(int), typeof(ServerProfile), new PropertyMetadata(0));

	public static readonly DependencyProperty AutoSavePeriodMinutesProperty = DependencyProperty.Register("AutoSavePeriodMinutes", typeof(float), typeof(ServerProfile), new PropertyMetadata(15f));

	public static readonly DependencyProperty MaxNumOfSaveBackupsProperty = DependencyProperty.Register("MaxNumOfSaveBackups", typeof(int), typeof(ServerProfile), new PropertyMetadata(20));

	public static readonly DependencyProperty MOTDProperty = DependencyProperty.Register("MOTD", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty MOTDLineCountProperty = DependencyProperty.Register("MOTDLineCount", typeof(int), typeof(ServerProfile), new PropertyMetadata(0));

	public static readonly DependencyProperty MOTDLineCountToLongProperty = DependencyProperty.Register("MOTDLineCountToLong", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty MOTDLengthProperty = DependencyProperty.Register("MOTDLength", typeof(int), typeof(ServerProfile), new PropertyMetadata(0));

	public static readonly DependencyProperty MOTDLengthToLongProperty = DependencyProperty.Register("MOTDLengthToLong", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty MOTDDurationProperty = DependencyProperty.Register("MOTDDuration", typeof(int), typeof(ServerProfile), new PropertyMetadata(20));

	public static readonly DependencyProperty MOTDIntervalProperty = DependencyProperty.Register("MOTDInterval", typeof(NullableValue<int>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<int>(hasValue: false, 60)));

	public static readonly DependencyProperty DisableValveAntiCheatSystemProperty = DependencyProperty.Register("DisableValveAntiCheatSystem", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty DisablePlayerMovePhysicsOptimizationProperty = DependencyProperty.Register("DisablePlayerMovePhysicsOptimization", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty DisableAntiSpeedHackDetectionProperty = DependencyProperty.Register("DisableAntiSpeedHackDetection", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty SpeedHackBiasProperty = DependencyProperty.Register("SpeedHackBias", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty UseBattlEyeProperty = DependencyProperty.Register("UseBattlEye", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ForceRespawnDinosProperty = DependencyProperty.Register("ForceRespawnDinos", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnableServerAutoForceRespawnWildDinosIntervalProperty = DependencyProperty.Register("EnableServerAutoForceRespawnWildDinosInterval", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ServerAutoForceRespawnWildDinosIntervalProperty = DependencyProperty.Register("ServerAutoForceRespawnWildDinosInterval", typeof(int), typeof(ServerProfile), new PropertyMetadata(86400));

	public static readonly DependencyProperty EnableServerAdminLogsProperty = DependencyProperty.Register("EnableServerAdminLogs", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ServerAdminLogsIncludeTribeLogsProperty = DependencyProperty.Register("ServerAdminLogsIncludeTribeLogs", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ServerRCONOutputTribeLogsProperty = DependencyProperty.Register("ServerRCONOutputTribeLogs", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty NotifyAdminCommandsInChatProperty = DependencyProperty.Register("NotifyAdminCommandsInChat", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty MaxTribeLogsProperty = DependencyProperty.Register("MaxTribeLogs", typeof(int), typeof(ServerProfile), new PropertyMetadata(400));

	public static readonly DependencyProperty TribeLogDestroyedEnemyStructuresProperty = DependencyProperty.Register("TribeLogDestroyedEnemyStructures", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ForceDirectX10Property = DependencyProperty.Register("ForceDirectX10", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ForceShaderModel4Property = DependencyProperty.Register("ForceShaderModel4", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ForceLowMemoryProperty = DependencyProperty.Register("ForceLowMemory", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ForceNoManSkyProperty = DependencyProperty.Register("ForceNoManSky", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty UseNoMemoryBiasProperty = DependencyProperty.Register("UseNoMemoryBias", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty StasisKeepControllersProperty = DependencyProperty.Register("StasisKeepControllers", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty UseNoHangDetectionProperty = DependencyProperty.Register("UseNoHangDetection", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowHideDamageSourceFromLogsProperty = DependencyProperty.Register("AllowHideDamageSourceFromLogs", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ServerAllowAnselProperty = DependencyProperty.Register("ServerAllowAnsel", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty StructureMemoryOptimizationsProperty = DependencyProperty.Register("StructureMemoryOptimizations", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty UseStructureStasisGridProperty = DependencyProperty.Register("UseStructureStasisGrid", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty NoUnderMeshCheckingProperty = DependencyProperty.Register("NoUnderMeshChecking", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty NoUnderMeshKillingProperty = DependencyProperty.Register("NoUnderMeshKilling", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty NoDinosProperty = DependencyProperty.Register("NoDinos", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty CrossplayProperty = DependencyProperty.Register("Crossplay", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EpicOnlyProperty = DependencyProperty.Register("EpicOnly", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnablePublicIPForEpicProperty = DependencyProperty.Register("EnablePublicIPForEpic", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty UseVivoxProperty = DependencyProperty.Register("UseVivox", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnableBadWordListURLProperty = DependencyProperty.Register("EnableBadWordListURL", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty BadWordListURLProperty = DependencyProperty.Register("BadWordListURL", typeof(string), typeof(ServerProfile), new PropertyMetadata(""));

	public static readonly DependencyProperty EnableBadWordWhiteListURLProperty = DependencyProperty.Register("EnableBadWordWhiteListURL", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty BadWordWhiteListURLProperty = DependencyProperty.Register("BadWordWhiteListURL", typeof(string), typeof(ServerProfile), new PropertyMetadata(""));

	public static readonly DependencyProperty FilterTribeNamesProperty = DependencyProperty.Register("FilterTribeNames", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty FilterCharacterNamesProperty = DependencyProperty.Register("FilterCharacterNames", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty FilterChatProperty = DependencyProperty.Register("FilterChat", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty OutputServerLogProperty = DependencyProperty.Register("OutputServerLog", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty AllowSharedConnectionsProperty = DependencyProperty.Register("AllowSharedConnections", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty AltSaveDirectoryNameProperty = DependencyProperty.Register("AltSaveDirectoryName", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty EnableWebAlarmProperty = DependencyProperty.Register("EnableWebAlarm", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty WebAlarmKeyProperty = DependencyProperty.Register("WebAlarmKey", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty WebAlarmUrlProperty = DependencyProperty.Register("WebAlarmUrl", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty CrossArkClusterIdProperty = DependencyProperty.Register("CrossArkClusterId", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ClusterDirOverrideProperty = DependencyProperty.Register("ClusterDirOverride", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty SecureSendArKPayloadProperty = DependencyProperty.Register("SecureSendArKPayload", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty UseItemDupeCheckProperty = DependencyProperty.Register("UseItemDupeCheck", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty UseSecureSpawnRulesProperty = DependencyProperty.Register("UseSecureSpawnRules", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ProcessPriorityProperty = DependencyProperty.Register("ProcessPriority", typeof(string), typeof(ServerProfile), new PropertyMetadata("normal"));

	public static readonly DependencyProperty ProcessAffinityProperty = DependencyProperty.Register("ProcessAffinity", typeof(BigInteger), typeof(ServerProfile), new PropertyMetadata(BigInteger.Zero));

	public static readonly DependencyProperty AdditionalArgsProperty = DependencyProperty.Register("AdditionalArgs", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty LauncherArgsProperty = DependencyProperty.Register("LauncherArgs", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty LauncherArgsOverrideProperty = DependencyProperty.Register("LauncherArgsOverride", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty LauncherArgsPrefixProperty = DependencyProperty.Register("LauncherArgsPrefix", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty NewSaveFormatProperty = DependencyProperty.Register("NewSaveFormat", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty UseStoreProperty = DependencyProperty.Register("UseStore", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty BackupTransferPlayerDatasProperty = DependencyProperty.Register("BackupTransferPlayerDatas", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnableAutoBackupProperty = DependencyProperty.Register("EnableAutoBackup", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnableAutoStartProperty = DependencyProperty.Register("EnableAutoStart", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AutoStartOnLoginProperty = DependencyProperty.Register("AutoStartOnLogin", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnableAutoUpdateProperty = DependencyProperty.Register("EnableAutoUpdate", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnableAutoShutdown1Property = DependencyProperty.Register("EnableAutoShutdown1", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AutoShutdownTime1Property = DependencyProperty.Register("AutoShutdownTime1", typeof(string), typeof(ServerProfile), new PropertyMetadata("00:00"));

	public static readonly DependencyProperty ShutdownDaysOfTheWeek1Property = DependencyProperty.Register("ShutdownDaysOfTheWeek1", typeof(DaysOfTheWeek), typeof(ServerProfile), new PropertyMetadata(DaysOfTheWeek.AllDays));

	public static readonly DependencyProperty RestartAfterShutdown1Property = DependencyProperty.Register("RestartAfterShutdown1", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty UpdateAfterShutdown1Property = DependencyProperty.Register("UpdateAfterShutdown1", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnableAutoShutdown2Property = DependencyProperty.Register("EnableAutoShutdown2", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AutoShutdownTime2Property = DependencyProperty.Register("AutoShutdownTime2", typeof(string), typeof(ServerProfile), new PropertyMetadata("00:00"));

	public static readonly DependencyProperty ShutdownDaysOfTheWeek2Property = DependencyProperty.Register("ShutdownDaysOfTheWeek2", typeof(DaysOfTheWeek), typeof(ServerProfile), new PropertyMetadata(DaysOfTheWeek.AllDays));

	public static readonly DependencyProperty RestartAfterShutdown2Property = DependencyProperty.Register("RestartAfterShutdown2", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty UpdateAfterShutdown2Property = DependencyProperty.Register("UpdateAfterShutdown2", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AutoRestartIfShutdownProperty = DependencyProperty.Register("AutoRestartIfShutdown", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty DiscordChannelIdProperty = DependencyProperty.Register("DiscordChannelId", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty DiscordAliasProperty = DependencyProperty.Register("DiscordAlias", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty AllowDiscordClusterAliasProperty = DependencyProperty.Register("AllowDiscordClusterAlias", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty AllowDiscordBackupProperty = DependencyProperty.Register("AllowDiscordBackup", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty AllowDiscordRestartProperty = DependencyProperty.Register("AllowDiscordRestart", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty AllowDiscordShutdownProperty = DependencyProperty.Register("AllowDiscordShutdown", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty AllowDiscordStartProperty = DependencyProperty.Register("AllowDiscordStart", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty AllowDiscordStopProperty = DependencyProperty.Register("AllowDiscordStop", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty AllowDiscordUpdateProperty = DependencyProperty.Register("AllowDiscordUpdate", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty CultureProperty = DependencyProperty.Register("Culture", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty BranchNameProperty = DependencyProperty.Register("BranchName", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty BranchPasswordProperty = DependencyProperty.Register("BranchPassword", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty EventNameProperty = DependencyProperty.Register("EventName", typeof(string), typeof(ServerProfile), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty EventColorsChanceOverrideProperty = DependencyProperty.Register("EventColorsChanceOverride", typeof(float), typeof(ServerProfile), new PropertyMetadata(0f));

	public static readonly DependencyProperty NewYear1UTCProperty = DependencyProperty.Register("NewYear1UTC", typeof(NullableValue<DateTime>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<DateTime>()));

	public static readonly DependencyProperty NewYear2UTCProperty = DependencyProperty.Register("NewYear2UTC", typeof(NullableValue<DateTime>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<DateTime>()));

	public static readonly DependencyProperty EnableHardcoreProperty = DependencyProperty.Register("EnableHardcore", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnablePVPProperty = DependencyProperty.Register("EnablePVP", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnableCreativeModeProperty = DependencyProperty.Register("EnableCreativeMode", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowCaveBuildingPvEProperty = DependencyProperty.Register("AllowCaveBuildingPvE", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty DisableFriendlyFirePvPProperty = DependencyProperty.Register("DisableFriendlyFirePvP", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty DisableFriendlyFirePvEProperty = DependencyProperty.Register("DisableFriendlyFirePvE", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowCaveBuildingPvPProperty = DependencyProperty.Register("AllowCaveBuildingPvP", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty DisableRailgunPVPProperty = DependencyProperty.Register("DisableRailgunPVP", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty DisableLootCratesProperty = DependencyProperty.Register("DisableLootCrates", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowCrateSpawnsOnTopOfStructuresProperty = DependencyProperty.Register("AllowCrateSpawnsOnTopOfStructures", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty EnableExtraStructurePreventionVolumesProperty = DependencyProperty.Register("EnableExtraStructurePreventionVolumes", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty UseSingleplayerSettingsProperty = DependencyProperty.Register("UseSingleplayerSettings", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnableDifficultyOverrideProperty = DependencyProperty.Register("EnableDifficultyOverride", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty OverrideOfficialDifficultyProperty = DependencyProperty.Register("OverrideOfficialDifficulty", typeof(float), typeof(ServerProfile), new PropertyMetadata(4f));

	public static readonly DependencyProperty DifficultyOffsetProperty = DependencyProperty.Register("DifficultyOffset", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty DestroyTamesOverLevelClampProperty = DependencyProperty.Register("DestroyTamesOverLevelClamp", typeof(int), typeof(ServerProfile), new PropertyMetadata(0));

	public static readonly DependencyProperty EnableTributeDownloadsProperty = DependencyProperty.Register("EnableTributeDownloads", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty PreventDownloadSurvivorsProperty = DependencyProperty.Register("PreventDownloadSurvivors", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty PreventDownloadItemsProperty = DependencyProperty.Register("PreventDownloadItems", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty PreventDownloadDinosProperty = DependencyProperty.Register("PreventDownloadDinos", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty PreventUploadSurvivorsProperty = DependencyProperty.Register("PreventUploadSurvivors", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty PreventUploadItemsProperty = DependencyProperty.Register("PreventUploadItems", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty PreventUploadDinosProperty = DependencyProperty.Register("PreventUploadDinos", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty MaxTributeDinosProperty = DependencyProperty.Register("MaxTributeDinos", typeof(NullableValue<int>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<int>(hasValue: false, 20)));

	public static readonly DependencyProperty MaxTributeItemsProperty = DependencyProperty.Register("MaxTributeItems", typeof(NullableValue<int>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<int>(hasValue: false, 50)));

	public static readonly DependencyProperty NoTransferFromFilteringProperty = DependencyProperty.Register("NoTransferFromFiltering", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty DisableCustomFoldersInTributeInventoriesProperty = DependencyProperty.Register("DisableCustomFoldersInTributeInventories", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty OverrideTributeCharacterExpirationSecondsProperty = DependencyProperty.Register("OverrideTributeCharacterExpirationSeconds", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty OverrideTributeItemExpirationSecondsProperty = DependencyProperty.Register("OverrideTributeItemExpirationSeconds", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty OverrideTributeDinoExpirationSecondsProperty = DependencyProperty.Register("OverrideTributeDinoExpirationSeconds", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty OverrideMinimumDinoReuploadIntervalProperty = DependencyProperty.Register("OverrideMinimumDinoReuploadInterval", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty TributeCharacterExpirationSecondsProperty = DependencyProperty.Register("TributeCharacterExpirationSeconds", typeof(int), typeof(ServerProfile), new PropertyMetadata(86400));

	public static readonly DependencyProperty TributeItemExpirationSecondsProperty = DependencyProperty.Register("TributeItemExpirationSeconds", typeof(int), typeof(ServerProfile), new PropertyMetadata(86400));

	public static readonly DependencyProperty TributeDinoExpirationSecondsProperty = DependencyProperty.Register("TributeDinoExpirationSeconds", typeof(int), typeof(ServerProfile), new PropertyMetadata(86400));

	public static readonly DependencyProperty MinimumDinoReuploadIntervalProperty = DependencyProperty.Register("MinimumDinoReuploadInterval", typeof(int), typeof(ServerProfile), new PropertyMetadata(43200));

	public static readonly DependencyProperty CrossARKAllowForeignDinoDownloadsProperty = DependencyProperty.Register("CrossARKAllowForeignDinoDownloads", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty IncreasePvPRespawnIntervalProperty = DependencyProperty.Register("IncreasePvPRespawnInterval", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty IncreasePvPRespawnIntervalCheckPeriodProperty = DependencyProperty.Register("IncreasePvPRespawnIntervalCheckPeriod", typeof(int), typeof(ServerProfile), new PropertyMetadata(300));

	public static readonly DependencyProperty IncreasePvPRespawnIntervalMultiplierProperty = DependencyProperty.Register("IncreasePvPRespawnIntervalMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty IncreasePvPRespawnIntervalBaseAmountProperty = DependencyProperty.Register("IncreasePvPRespawnIntervalBaseAmount", typeof(int), typeof(ServerProfile), new PropertyMetadata(60));

	public static readonly DependencyProperty PreventOfflinePvPProperty = DependencyProperty.Register("PreventOfflinePvP", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty PreventOfflinePvPIntervalProperty = DependencyProperty.Register("PreventOfflinePvPInterval", typeof(int), typeof(ServerProfile), new PropertyMetadata(900));

	public static readonly DependencyProperty PreventOfflinePvPConnectionInvincibleIntervalProperty = DependencyProperty.Register("PreventOfflinePvPConnectionInvincibleInterval", typeof(int), typeof(ServerProfile), new PropertyMetadata(5));

	public static readonly DependencyProperty AutoPvETimerProperty = DependencyProperty.Register("AutoPvETimer", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AutoPvEUseSystemTimeProperty = DependencyProperty.Register("AutoPvEUseSystemTime", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AutoPvEStartTimeSecondsProperty = DependencyProperty.Register("AutoPvEStartTimeSeconds", typeof(int), typeof(ServerProfile), new PropertyMetadata(0));

	public static readonly DependencyProperty AutoPvEStopTimeSecondsProperty = DependencyProperty.Register("AutoPvEStopTimeSeconds", typeof(int), typeof(ServerProfile), new PropertyMetadata(0));

	public static readonly DependencyProperty MaxNumberOfPlayersInTribeProperty = DependencyProperty.Register("MaxNumberOfPlayersInTribe", typeof(int), typeof(ServerProfile), new PropertyMetadata(70));

	public static readonly DependencyProperty TribeNameChangeCooldownProperty = DependencyProperty.Register("TribeNameChangeCooldown", typeof(int), typeof(ServerProfile), new PropertyMetadata(15));

	public static readonly DependencyProperty TribeSlotReuseCooldownProperty = DependencyProperty.Register("TribeSlotReuseCooldown", typeof(float), typeof(ServerProfile), new PropertyMetadata(0f));

	public static readonly DependencyProperty AllowTribeAlliancesProperty = DependencyProperty.Register("AllowTribeAlliances", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty MaxAlliancesPerTribeProperty = DependencyProperty.Register("MaxAlliancesPerTribe", typeof(int), typeof(ServerProfile), new PropertyMetadata(10));

	public static readonly DependencyProperty MaxTribesPerAllianceProperty = DependencyProperty.Register("MaxTribesPerAlliance", typeof(int), typeof(ServerProfile), new PropertyMetadata(10));

	public static readonly DependencyProperty AllowTribeWarPvEProperty = DependencyProperty.Register("AllowTribeWarPvE", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty AllowTribeWarCancelPvEProperty = DependencyProperty.Register("AllowTribeWarCancelPvE", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowCustomRecipesProperty = DependencyProperty.Register("AllowCustomRecipes", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty CustomRecipeEffectivenessMultiplierProperty = DependencyProperty.Register("CustomRecipeEffectivenessMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty CustomRecipeSkillMultiplierProperty = DependencyProperty.Register("CustomRecipeSkillMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty EnableDiseasesProperty = DependencyProperty.Register("EnableDiseases", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty NonPermanentDiseasesProperty = DependencyProperty.Register("NonPermanentDiseases", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty OverrideNPCNetworkStasisRangeScaleProperty = DependencyProperty.Register("OverrideNPCNetworkStasisRangeScale", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty NPCNetworkStasisRangeScalePlayerCountStartProperty = DependencyProperty.Register("NPCNetworkStasisRangeScalePlayerCountStart", typeof(int), typeof(ServerProfile), new PropertyMetadata(70));

	public static readonly DependencyProperty NPCNetworkStasisRangeScalePlayerCountEndProperty = DependencyProperty.Register("NPCNetworkStasisRangeScalePlayerCountEnd", typeof(int), typeof(ServerProfile), new PropertyMetadata(120));

	public static readonly DependencyProperty NPCNetworkStasisRangeScalePercentEndProperty = DependencyProperty.Register("NPCNetworkStasisRangeScalePercentEnd", typeof(float), typeof(ServerProfile), new PropertyMetadata(0.5f));

	public static readonly DependencyProperty UseCorpseLocatorProperty = DependencyProperty.Register("UseCorpseLocator", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty MinimumTimeBetweenInventoryRetrievalProperty = DependencyProperty.Register("MinimumTimeBetweenInventoryRetrieval", typeof(int), typeof(ServerProfile), new PropertyMetadata(3600));

	public static readonly DependencyProperty PreventSpawnAnimationsProperty = DependencyProperty.Register("PreventSpawnAnimations", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowUnlimitedRespecsProperty = DependencyProperty.Register("AllowUnlimitedRespecs", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowPlatformSaddleMultiFloorsProperty = DependencyProperty.Register("AllowPlatformSaddleMultiFloors", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty PlatformSaddleBuildAreaBoundsMultiplierProperty = DependencyProperty.Register("PlatformSaddleBuildAreaBoundsMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty MaxGateFrameOnSaddlesProperty = DependencyProperty.Register("MaxGateFrameOnSaddles", typeof(int), typeof(ServerProfile), new PropertyMetadata(2));

	public static readonly DependencyProperty OxygenSwimSpeedStatMultiplierProperty = DependencyProperty.Register("OxygenSwimSpeedStatMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty SupplyCrateLootQualityMultiplierProperty = DependencyProperty.Register("SupplyCrateLootQualityMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty FishingLootQualityMultiplierProperty = DependencyProperty.Register("FishingLootQualityMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty UseCorpseLifeSpanMultiplierProperty = DependencyProperty.Register("UseCorpseLifeSpanMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty GlobalPoweredBatteryDurabilityDecreasePerSecondProperty = DependencyProperty.Register("GlobalPoweredBatteryDurabilityDecreasePerSecond", typeof(float), typeof(ServerProfile), new PropertyMetadata(3f));

	public static readonly DependencyProperty RandomSupplyCratePointsProperty = DependencyProperty.Register("RandomSupplyCratePoints", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty FuelConsumptionIntervalMultiplierProperty = DependencyProperty.Register("FuelConsumptionIntervalMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty LimitNonPlayerDroppedItemsRangeProperty = DependencyProperty.Register("LimitNonPlayerDroppedItemsRange", typeof(int), typeof(ServerProfile), new PropertyMetadata(0));

	public static readonly DependencyProperty LimitNonPlayerDroppedItemsCountProperty = DependencyProperty.Register("LimitNonPlayerDroppedItemsCount", typeof(int), typeof(ServerProfile), new PropertyMetadata(0));

	public static readonly DependencyProperty EnableCryopodNerfProperty = DependencyProperty.Register("EnableCryopodNerf", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty CryopodNerfDurationProperty = DependencyProperty.Register("CryopodNerfDuration", typeof(float), typeof(ServerProfile), new PropertyMetadata(10f));

	public static readonly DependencyProperty CryopodNerfDamageMultiplierProperty = DependencyProperty.Register("CryopodNerfDamageMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty CryopodNerfIncomingDamageMultiplierPercentProperty = DependencyProperty.Register("CryopodNerfIncomingDamageMultiplierPercent", typeof(float), typeof(ServerProfile), new PropertyMetadata(0f));

	public static readonly DependencyProperty DisableGenesisMissionsProperty = DependencyProperty.Register("DisableGenesisMissions", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowTekSuitPowersInGenesisProperty = DependencyProperty.Register("AllowTekSuitPowersInGenesis", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty DisableDefaultMapItemSetsProperty = DependencyProperty.Register("DisableDefaultMapItemSets", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty DisableWorldBuffsProperty = DependencyProperty.Register("DisableWorldBuffs", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnableWorldBuffScalingProperty = DependencyProperty.Register("EnableWorldBuffScaling", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty WorldBuffScalingEfficacyProperty = DependencyProperty.Register("WorldBuffScalingEfficacy", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty AdjustableMutagenSpawnDelayMultiplierProperty = DependencyProperty.Register("AdjustableMutagenSpawnDelayMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty EnableCryoSicknessPVEProperty = DependencyProperty.Register("EnableCryoSicknessPVE", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty MaxHexagonsPerCharacterProperty = DependencyProperty.Register("MaxHexagonsPerCharacter", typeof(int), typeof(ServerProfile), new PropertyMetadata(2000000000));

	public static readonly DependencyProperty DisableHexagonStoreProperty = DependencyProperty.Register("DisableHexagonStore", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty HexStoreAllowOnlyEngramTradeOptionProperty = DependencyProperty.Register("HexStoreAllowOnlyEngramTradeOption", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty HexagonRewardMultiplierProperty = DependencyProperty.Register("HexagonRewardMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty HexagonCostMultiplierProperty = DependencyProperty.Register("HexagonCostMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty Ragnarok_EnableSettingsProperty = DependencyProperty.Register("Ragnarok_EnableSettings", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty Ragnarok_AllowMultipleTamedUnicornsProperty = DependencyProperty.Register("Ragnarok_AllowMultipleTamedUnicorns", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty Ragnarok_UnicornSpawnIntervalProperty = DependencyProperty.Register("Ragnarok_UnicornSpawnInterval", typeof(int), typeof(ServerProfile), new PropertyMetadata(24));

	public static readonly DependencyProperty Ragnarok_EnableVolcanoProperty = DependencyProperty.Register("Ragnarok_EnableVolcano", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty Ragnarok_VolcanoIntervalProperty = DependencyProperty.Register("Ragnarok_VolcanoInterval", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty Ragnarok_VolcanoIntensityProperty = DependencyProperty.Register("Ragnarok_VolcanoIntensity", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty Fjordur_EnableSettingsProperty = DependencyProperty.Register("Fjordur_EnableSettings", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty UseFjordurTraversalBuffProperty = DependencyProperty.Register("UseFjordurTraversalBuff", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty ItemStatClamps_GenericQualityProperty = DependencyProperty.Register("ItemStatClamps_GenericQuality", typeof(NullableValue<int>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<int>(hasValue: false, 0)));

	public static readonly DependencyProperty ItemStatClamps_ArmorProperty = DependencyProperty.Register("ItemStatClamps_Armor", typeof(NullableValue<int>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<int>(hasValue: false, 0)));

	public static readonly DependencyProperty ItemStatClamps_MaxDurabilityProperty = DependencyProperty.Register("ItemStatClamps_MaxDurability", typeof(NullableValue<int>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<int>(hasValue: false, 0)));

	public static readonly DependencyProperty ItemStatClamps_WeaponDamagePercentProperty = DependencyProperty.Register("ItemStatClamps_WeaponDamagePercent", typeof(NullableValue<int>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<int>(hasValue: false, 0)));

	public static readonly DependencyProperty ItemStatClamps_WeaponClipAmmoProperty = DependencyProperty.Register("ItemStatClamps_WeaponClipAmmo", typeof(NullableValue<int>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<int>(hasValue: false, 0)));

	public static readonly DependencyProperty ItemStatClamps_HypothermalInsulationProperty = DependencyProperty.Register("ItemStatClamps_HypothermalInsulation", typeof(NullableValue<int>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<int>(hasValue: false, 0)));

	public static readonly DependencyProperty ItemStatClamps_WeightProperty = DependencyProperty.Register("ItemStatClamps_Weight", typeof(NullableValue<int>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<int>(hasValue: false, 0)));

	public static readonly DependencyProperty ItemStatClamps_HyperthermalInsulationProperty = DependencyProperty.Register("ItemStatClamps_HyperthermalInsulation", typeof(NullableValue<int>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<int>(hasValue: false, 0)));

	public static readonly DependencyProperty EnableGlobalVoiceChatProperty = DependencyProperty.Register("EnableGlobalVoiceChat", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnableProximityChatProperty = DependencyProperty.Register("EnableProximityChat", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnablePlayerLeaveNotificationsProperty = DependencyProperty.Register("EnablePlayerLeaveNotifications", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnablePlayerJoinedNotificationsProperty = DependencyProperty.Register("EnablePlayerJoinedNotifications", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowCrosshairProperty = DependencyProperty.Register("AllowCrosshair", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty AllowHUDProperty = DependencyProperty.Register("AllowHUD", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty AllowThirdPersonViewProperty = DependencyProperty.Register("AllowThirdPersonView", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowMapPlayerLocationProperty = DependencyProperty.Register("AllowMapPlayerLocation", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowPVPGammaProperty = DependencyProperty.Register("AllowPVPGamma", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowPvEGammaProperty = DependencyProperty.Register("AllowPvEGamma", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ShowFloatingDamageTextProperty = DependencyProperty.Register("ShowFloatingDamageText", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowHitMarkersProperty = DependencyProperty.Register("AllowHitMarkers", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty EnableFlyerCarryProperty = DependencyProperty.Register("EnableFlyerCarry", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty XPMultiplierProperty = DependencyProperty.Register("XPMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty PlayerDamageMultiplierProperty = DependencyProperty.Register("PlayerDamageMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty PlayerResistanceMultiplierProperty = DependencyProperty.Register("PlayerResistanceMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty PlayerCharacterWaterDrainMultiplierProperty = DependencyProperty.Register("PlayerCharacterWaterDrainMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty PlayerCharacterFoodDrainMultiplierProperty = DependencyProperty.Register("PlayerCharacterFoodDrainMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty PlayerCharacterStaminaDrainMultiplierProperty = DependencyProperty.Register("PlayerCharacterStaminaDrainMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty PlayerCharacterHealthRecoveryMultiplierProperty = DependencyProperty.Register("PlayerCharacterHealthRecoveryMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty PlayerHarvestingDamageMultiplierProperty = DependencyProperty.Register("PlayerHarvestingDamageMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty CraftingSkillBonusMultiplierProperty = DependencyProperty.Register("CraftingSkillBonusMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty MaxFallSpeedMultiplierProperty = DependencyProperty.Register("MaxFallSpeedMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty PlayerBaseStatMultipliersProperty = DependencyProperty.Register("PlayerBaseStatMultipliers", typeof(StatsMultiplierFloatArray), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty PerLevelStatsMultiplier_PlayerProperty = DependencyProperty.Register("PerLevelStatsMultiplier_Player", typeof(StatsMultiplierFloatArray), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty DinoDamageMultiplierProperty = DependencyProperty.Register("DinoDamageMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty TamedDinoDamageMultiplierProperty = DependencyProperty.Register("TamedDinoDamageMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty DinoResistanceMultiplierProperty = DependencyProperty.Register("DinoResistanceMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty TamedDinoResistanceMultiplierProperty = DependencyProperty.Register("TamedDinoResistanceMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty DinoCharacterFoodDrainMultiplierProperty = DependencyProperty.Register("DinoCharacterFoodDrainMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty DinoCharacterStaminaDrainMultiplierProperty = DependencyProperty.Register("DinoCharacterStaminaDrainMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty DinoCharacterHealthRecoveryMultiplierProperty = DependencyProperty.Register("DinoCharacterHealthRecoveryMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty DinoHarvestingDamageMultiplierProperty = DependencyProperty.Register("DinoHarvestingDamageMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(3.2f));

	public static readonly DependencyProperty DinoTurretDamageMultiplierProperty = DependencyProperty.Register("DinoTurretDamageMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty AllowRaidDinoFeedingProperty = DependencyProperty.Register("AllowRaidDinoFeeding", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty RaidDinoCharacterFoodDrainMultiplierProperty = DependencyProperty.Register("RaidDinoCharacterFoodDrainMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty EnableAllowCaveFlyersProperty = DependencyProperty.Register("EnableAllowCaveFlyers", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowFlyingStaminaRecoveryProperty = DependencyProperty.Register("AllowFlyingStaminaRecovery", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowFlyerSpeedLevelingProperty = DependencyProperty.Register("AllowFlyerSpeedLeveling", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty PreventMateBoostProperty = DependencyProperty.Register("PreventMateBoost", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty DisableDinoDecayPvEProperty = DependencyProperty.Register("DisableDinoDecayPvE", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty DisableDinoDecayPvPProperty = DependencyProperty.Register("DisableDinoDecayPvP", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty AutoDestroyDecayedDinosProperty = DependencyProperty.Register("AutoDestroyDecayedDinos", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty UseDinoLevelUpAnimationsProperty = DependencyProperty.Register("UseDinoLevelUpAnimations", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty PvEDinoDecayPeriodMultiplierProperty = DependencyProperty.Register("PvEDinoDecayPeriodMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty AllowMultipleAttachedC4Property = DependencyProperty.Register("AllowMultipleAttachedC4", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowUnclaimDinosProperty = DependencyProperty.Register("AllowUnclaimDinos", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty DisableDinoRidingProperty = DependencyProperty.Register("DisableDinoRiding", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty DisableDinoTamingProperty = DependencyProperty.Register("DisableDinoTaming", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty DisableDinoBreedingProperty = DependencyProperty.Register("DisableDinoBreeding", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty MaxTamedDinosProperty = DependencyProperty.Register("MaxTamedDinos", typeof(int), typeof(ServerProfile), new PropertyMetadata(5000));

	public static readonly DependencyProperty MaxPersonalTamedDinosProperty = DependencyProperty.Register("MaxPersonalTamedDinos", typeof(float), typeof(ServerProfile), new PropertyMetadata(40f));

	public static readonly DependencyProperty PersonalTamedDinosSaddleStructureCostProperty = DependencyProperty.Register("PersonalTamedDinosSaddleStructureCost", typeof(int), typeof(ServerProfile), new PropertyMetadata(19));

	public static readonly DependencyProperty UseTameLimitForStructuresOnlyProperty = DependencyProperty.Register("UseTameLimitForStructuresOnly", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnableForceCanRideFliersProperty = DependencyProperty.Register("EnableForceCanRideFliers", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ForceCanRideFliersProperty = DependencyProperty.Register("ForceCanRideFliers", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty MatingIntervalMultiplierProperty = DependencyProperty.Register("MatingIntervalMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty MatingSpeedMultiplierProperty = DependencyProperty.Register("MatingSpeedMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty EggHatchSpeedMultiplierProperty = DependencyProperty.Register("EggHatchSpeedMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty BabyMatureSpeedMultiplierProperty = DependencyProperty.Register("BabyMatureSpeedMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty BabyFoodConsumptionSpeedMultiplierProperty = DependencyProperty.Register("BabyFoodConsumptionSpeedMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty DisableImprintDinoBuffProperty = DependencyProperty.Register("DisableImprintDinoBuff", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AllowAnyoneBabyImprintCuddleProperty = DependencyProperty.Register("AllowAnyoneBabyImprintCuddle", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty BabyImprintingStatScaleMultiplierProperty = DependencyProperty.Register("BabyImprintingStatScaleMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty BabyImprintAmountMultiplierProperty = DependencyProperty.Register("BabyImprintAmountMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty BabyCuddleIntervalMultiplierProperty = DependencyProperty.Register("BabyCuddleIntervalMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty BabyCuddleGracePeriodMultiplierProperty = DependencyProperty.Register("BabyCuddleGracePeriodMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty BabyCuddleLoseImprintQualitySpeedMultiplierProperty = DependencyProperty.Register("BabyCuddleLoseImprintQualitySpeedMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty ImprintlimitProperty = DependencyProperty.Register("Imprintlimit", typeof(NullableValue<int>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<int>(hasValue: false, 101)));

	public static readonly DependencyProperty WildDinoCharacterFoodDrainMultiplierProperty = DependencyProperty.Register("WildDinoCharacterFoodDrainMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty TamedDinoCharacterFoodDrainMultiplierProperty = DependencyProperty.Register("TamedDinoCharacterFoodDrainMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty WildDinoTorporDrainMultiplierProperty = DependencyProperty.Register("WildDinoTorporDrainMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty TamedDinoTorporDrainMultiplierProperty = DependencyProperty.Register("TamedDinoTorporDrainMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty PassiveTameIntervalMultiplierProperty = DependencyProperty.Register("PassiveTameIntervalMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty PerLevelStatsMultiplier_DinoWildProperty = DependencyProperty.Register("PerLevelStatsMultiplier_DinoWild", typeof(StatsMultiplierFloatArray), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty PerLevelStatsMultiplier_DinoTamedProperty = DependencyProperty.Register("PerLevelStatsMultiplier_DinoTamed", typeof(StatsMultiplierFloatArray), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty PerLevelStatsMultiplier_DinoTamed_AddProperty = DependencyProperty.Register("PerLevelStatsMultiplier_DinoTamed_Add", typeof(StatsMultiplierFloatArray), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty PerLevelStatsMultiplier_DinoTamed_AffinityProperty = DependencyProperty.Register("PerLevelStatsMultiplier_DinoTamed_Affinity", typeof(StatsMultiplierFloatArray), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty MutagenLevelBoostProperty = DependencyProperty.Register("MutagenLevelBoost", typeof(StatsMultiplierIntegerArray), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty MutagenLevelBoost_BredProperty = DependencyProperty.Register("MutagenLevelBoost_Bred", typeof(StatsMultiplierIntegerArray), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty DinoSpawnsProperty = DependencyProperty.Register("DinoSpawnWeightMultipliers", typeof(AggregateIniValueList<DinoSpawn>), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty TamedDinoClassDamageMultipliersProperty = DependencyProperty.Register("TamedDinoClassDamageMultipliers", typeof(AggregateIniValueList<ClassMultiplier>), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty TamedDinoClassResistanceMultipliersProperty = DependencyProperty.Register("TamedDinoClassResistanceMultipliers", typeof(AggregateIniValueList<ClassMultiplier>), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty DinoClassDamageMultipliersProperty = DependencyProperty.Register("DinoClassDamageMultipliers", typeof(AggregateIniValueList<ClassMultiplier>), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty DinoClassResistanceMultipliersProperty = DependencyProperty.Register("DinoClassResistanceMultipliers", typeof(AggregateIniValueList<ClassMultiplier>), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty NPCReplacementsProperty = DependencyProperty.Register("NPCReplacements", typeof(AggregateIniValueList<NPCReplacement>), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty PreventDinoTameClassNamesProperty = DependencyProperty.Register("PreventDinoTameClassNames", typeof(StringIniValueList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty PreventBreedingForClassNamesProperty = DependencyProperty.Register("PreventBreedingForClassNames", typeof(StringIniValueList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty DinoSettingsProperty = DependencyProperty.Register("DinoSettings", typeof(DinoSettingsList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty DinoCountMultiplierProperty = DependencyProperty.Register("DinoCountMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty TamingSpeedMultiplierProperty = DependencyProperty.Register("TamingSpeedMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty HarvestAmountMultiplierProperty = DependencyProperty.Register("HarvestAmountMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty ResourcesRespawnPeriodMultiplierProperty = DependencyProperty.Register("ResourcesRespawnPeriodMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty ResourceNoReplenishRadiusPlayersProperty = DependencyProperty.Register("ResourceNoReplenishRadiusPlayers", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty ResourceNoReplenishRadiusStructuresProperty = DependencyProperty.Register("ResourceNoReplenishRadiusStructures", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty HarvestHealthMultiplierProperty = DependencyProperty.Register("HarvestHealthMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty UseOptimizedHarvestingHealthProperty = DependencyProperty.Register("UseOptimizedHarvestingHealth", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ClampResourceHarvestDamageProperty = DependencyProperty.Register("ClampResourceHarvestDamage", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ClampItemSpoilingTimesProperty = DependencyProperty.Register("ClampItemSpoilingTimes", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty BaseTemperatureMultiplierProperty = DependencyProperty.Register("BaseTemperatureMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty DayCycleSpeedScaleProperty = DependencyProperty.Register("DayCycleSpeedScale", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty DayTimeSpeedScaleProperty = DependencyProperty.Register("DayTimeSpeedScale", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty NightTimeSpeedScaleProperty = DependencyProperty.Register("NightTimeSpeedScale", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty DisableWeatherFogProperty = DependencyProperty.Register("DisableWeatherFog", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty GlobalSpoilingTimeMultiplierProperty = DependencyProperty.Register("GlobalSpoilingTimeMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty GlobalCorpseDecompositionTimeMultiplierProperty = DependencyProperty.Register("GlobalCorpseDecompositionTimeMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty GlobalItemDecompositionTimeMultiplierProperty = DependencyProperty.Register("GlobalItemDecompositionTimeMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty CropDecaySpeedMultiplierProperty = DependencyProperty.Register("CropDecaySpeedMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty CropGrowthSpeedMultiplierProperty = DependencyProperty.Register("CropGrowthSpeedMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty LayEggIntervalMultiplierProperty = DependencyProperty.Register("LayEggIntervalMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty PoopIntervalMultiplierProperty = DependencyProperty.Register("PoopIntervalMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty HairGrowthSpeedMultiplierProperty = DependencyProperty.Register("HairGrowthSpeedMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty CraftXPMultiplierProperty = DependencyProperty.Register("CraftXPMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty GenericXPMultiplierProperty = DependencyProperty.Register("GenericXPMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty HarvestXPMultiplierProperty = DependencyProperty.Register("HarvestXPMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty KillXPMultiplierProperty = DependencyProperty.Register("KillXPMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty SpecialXPMultiplierProperty = DependencyProperty.Register("SpecialXPMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty HarvestResourceItemAmountClassMultipliersProperty = DependencyProperty.Register("HarvestResourceItemAmountClassMultipliers", typeof(ResourceClassMultiplierList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty StructureResistanceMultiplierProperty = DependencyProperty.Register("StructureResistanceMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty StructureDamageMultiplierProperty = DependencyProperty.Register("StructureDamageMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty StructureDamageRepairCooldownProperty = DependencyProperty.Register("StructureDamageRepairCooldown", typeof(int), typeof(ServerProfile), new PropertyMetadata(180));

	public static readonly DependencyProperty PvPStructureDecayProperty = DependencyProperty.Register("PvPStructureDecay", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty PvPZoneStructureDamageMultiplierProperty = DependencyProperty.Register("PvPZoneStructureDamageMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(6f));

	public static readonly DependencyProperty MaxStructuresInRangeProperty = DependencyProperty.Register("MaxStructuresInRange", typeof(int), typeof(ServerProfile), new PropertyMetadata(10500));

	public static readonly DependencyProperty PerPlatformMaxStructuresMultiplierProperty = DependencyProperty.Register("PerPlatformMaxStructuresMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty MaxPlatformSaddleStructureLimitProperty = DependencyProperty.Register("MaxPlatformSaddleStructureLimit", typeof(int), typeof(ServerProfile), new PropertyMetadata(0));

	public static readonly DependencyProperty OverrideStructurePlatformPreventionProperty = DependencyProperty.Register("OverrideStructurePlatformPrevention", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty FlyerPlatformAllowUnalignedDinoBasingProperty = DependencyProperty.Register("FlyerPlatformAllowUnalignedDinoBasing", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty PvEAllowStructuresAtSupplyDropsProperty = DependencyProperty.Register("PvEAllowStructuresAtSupplyDrops", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnableStructureDecayPvEProperty = DependencyProperty.Register("EnableStructureDecayPvE", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty PvEStructureDecayPeriodMultiplierProperty = DependencyProperty.Register("PvEStructureDecayPeriodMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty AutoDestroyOldStructuresMultiplierProperty = DependencyProperty.Register("AutoDestroyOldStructuresMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(0f));

	public static readonly DependencyProperty ForceAllStructureLockingProperty = DependencyProperty.Register("ForceAllStructureLocking", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty PassiveDefensesDamageRiderlessDinosProperty = DependencyProperty.Register("PassiveDefensesDamageRiderlessDinos", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnableAutoDestroyStructuresProperty = DependencyProperty.Register("EnableAutoDestroyStructures", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty OnlyAutoDestroyCoreStructuresProperty = DependencyProperty.Register("OnlyAutoDestroyCoreStructures", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty OnlyDecayUnsnappedCoreStructuresProperty = DependencyProperty.Register("OnlyDecayUnsnappedCoreStructures", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty FastDecayUnsnappedCoreStructuresProperty = DependencyProperty.Register("FastDecayUnsnappedCoreStructures", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty DestroyUnconnectedWaterPipesProperty = DependencyProperty.Register("DestroyUnconnectedWaterPipes", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty DisableStructurePlacementCollisionProperty = DependencyProperty.Register("DisableStructurePlacementCollision", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty IgnoreLimitMaxStructuresInRangeTypeFlagProperty = DependencyProperty.Register("IgnoreLimitMaxStructuresInRangeTypeFlag", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty EnableFastDecayIntervalProperty = DependencyProperty.Register("EnableFastDecayInterval", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty FastDecayIntervalProperty = DependencyProperty.Register("FastDecayInterval", typeof(int), typeof(ServerProfile), new PropertyMetadata(43200));

	public static readonly DependencyProperty LimitTurretsInRangeProperty = DependencyProperty.Register("LimitTurretsInRange", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty LimitTurretsRangeProperty = DependencyProperty.Register("LimitTurretsRange", typeof(int), typeof(ServerProfile), new PropertyMetadata(10000));

	public static readonly DependencyProperty LimitTurretsNumProperty = DependencyProperty.Register("LimitTurretsNum", typeof(int), typeof(ServerProfile), new PropertyMetadata(100));

	public static readonly DependencyProperty HardLimitTurretsInRangeProperty = DependencyProperty.Register("HardLimitTurretsInRange", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AlwaysAllowStructurePickupProperty = DependencyProperty.Register("AlwaysAllowStructurePickup", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty StructurePickupTimeAfterPlacementProperty = DependencyProperty.Register("StructurePickupTimeAfterPlacement", typeof(float), typeof(ServerProfile), new PropertyMetadata(30f));

	public static readonly DependencyProperty StructurePickupHoldDurationProperty = DependencyProperty.Register("StructurePickupHoldDuration", typeof(float), typeof(ServerProfile), new PropertyMetadata(0.5f));

	public static readonly DependencyProperty AllowIntegratedSPlusStructuresProperty = DependencyProperty.Register("AllowIntegratedSPlusStructures", typeof(bool), typeof(ServerProfile), new PropertyMetadata(true));

	public static readonly DependencyProperty IgnoreStructuresPreventionVolumesProperty = DependencyProperty.Register("IgnoreStructuresPreventionVolumes", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty GenesisUseStructuresPreventionVolumesProperty = DependencyProperty.Register("GenesisUseStructuresPreventionVolumes", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty AutoUnlockAllEngramsProperty = DependencyProperty.Register("AutoUnlockAllEngrams", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty OnlyAllowSpecifiedEngramsProperty = DependencyProperty.Register("OnlyAllowSpecifiedEngrams", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty OverrideNamedEngramEntriesProperty = DependencyProperty.Register("OverrideNamedEngramEntries", typeof(EngramEntryList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty EngramEntryAutoUnlocksProperty = DependencyProperty.Register("EngramEntryAutoUnlocks", typeof(EngramAutoUnlockList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty EngramSettingsProperty = DependencyProperty.Register("EngramSettings", typeof(EngramSettingsList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty ConfigOverrideItemCraftingCostsProperty = DependencyProperty.Register("ConfigOverrideItemCraftingCosts", typeof(CraftingOverrideList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty OverrideMaxExperiencePointsPlayerProperty = DependencyProperty.Register("OverrideMaxExperiencePointsPlayer", typeof(NullableValue<long>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<long>(hasValue: false, GameData.DefaultMaxExperiencePointsPlayer)));

	public static readonly DependencyProperty OverrideMaxExperiencePointsDinoProperty = DependencyProperty.Register("OverrideMaxExperiencePointsDino", typeof(NullableValue<long>), typeof(ServerProfile), new PropertyMetadata(new NullableValue<long>(hasValue: false, GameData.DefaultMaxExperiencePointsDino)));

	public static readonly DependencyProperty EnableLevelProgressionsProperty = DependencyProperty.Register("EnableLevelProgressions", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty PlayerLevelsProperty = DependencyProperty.Register("PlayerLevels", typeof(LevelList), typeof(ServerProfile), new PropertyMetadata());

	public static readonly DependencyProperty EnableDinoLevelProgressionsProperty = DependencyProperty.Register("EnableDinoLevelProgressions", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty DinoLevelsProperty = DependencyProperty.Register("DinoLevels", typeof(LevelList), typeof(ServerProfile), new PropertyMetadata());

	public static readonly DependencyProperty CustomGameUserSettingsProperty = DependencyProperty.Register("CustomGameUserSettings", typeof(CustomList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty CustomGameSettingsProperty = DependencyProperty.Register("CustomGameSettings", typeof(CustomList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty CustomEngineSettingsProperty = DependencyProperty.Register("CustomEngineSettings", typeof(CustomList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty ServerFilesAdminsProperty = DependencyProperty.Register("ServerFilesAdmins", typeof(PlayerUserList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty EnableExclusiveJoinProperty = DependencyProperty.Register("EnableExclusiveJoin", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty ServerFilesExclusiveProperty = DependencyProperty.Register("ServerFilesExclusive", typeof(PlayerUserList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty ServerFilesWhitelistedProperty = DependencyProperty.Register("ServerFilesWhitelisted", typeof(PlayerUserList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty PGM_EnabledProperty = DependencyProperty.Register("PGM_Enabled", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty PGM_NameProperty = DependencyProperty.Register("PGM_Name", typeof(string), typeof(ServerProfile), new PropertyMetadata(Config.Default.DefaultPGMapName));

	public static readonly DependencyProperty PGM_TerrainProperty = DependencyProperty.Register("PGM_Terrain", typeof(PGMTerrain), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty ConfigAddNPCSpawnEntriesContainerProperty = DependencyProperty.Register("ConfigAddNPCSpawnEntriesContainer", typeof(NPCSpawnContainerList<NPCSpawnContainer>), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty ConfigSubtractNPCSpawnEntriesContainerProperty = DependencyProperty.Register("ConfigSubtractNPCSpawnEntriesContainer", typeof(NPCSpawnContainerList<NPCSpawnContainer>), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty ConfigOverrideNPCSpawnEntriesContainerProperty = DependencyProperty.Register("ConfigOverrideNPCSpawnEntriesContainer", typeof(NPCSpawnContainerList<NPCSpawnContainer>), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty NPCSpawnSettingsProperty = DependencyProperty.Register("NPCSpawnSettings", typeof(NPCSpawnSettingsList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty ConfigOverrideSupplyCrateItemsProperty = DependencyProperty.Register("ConfigOverrideSupplyCrateItems", typeof(SupplyCrateOverrideList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty ExcludeItemIndicesProperty = DependencyProperty.Register("ExcludeItemIndices", typeof(ExcludeItemIndicesOverrideList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty ItemStackSizeMultiplierProperty = DependencyProperty.Register("ItemStackSizeMultiplier", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty ConfigOverrideItemMaxQuantityProperty = DependencyProperty.Register("ConfigOverrideItemMaxQuantity", typeof(StackSizeOverrideList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty PreventTransferForClassNamesProperty = DependencyProperty.Register("PreventTransferForClassNames", typeof(PreventTransferOverrideList), typeof(ServerProfile), new PropertyMetadata(null));

	public static readonly DependencyProperty SOTF_EnabledProperty = DependencyProperty.Register("SOTF_Enabled", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty SOTF_DisableDeathSPectatorProperty = DependencyProperty.Register("SOTF_DisableDeathSPectator", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty SOTF_OnlyAdminRejoinAsSpectatorProperty = DependencyProperty.Register("SOTF_OnlyAdminRejoinAsSpectator", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty SOTF_GamePlayLoggingProperty = DependencyProperty.Register("SOTF_GamePlayLogging", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty SOTF_OutputGameReportProperty = DependencyProperty.Register("SOTF_OutputGameReport", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty SOTF_MaxNumberOfPlayersInTribeProperty = DependencyProperty.Register("SOTF_MaxNumberOfPlayersInTribe", typeof(int), typeof(ServerProfile), new PropertyMetadata(2));

	public static readonly DependencyProperty SOTF_BattleNumOfTribesToStartGameProperty = DependencyProperty.Register("SOTF_BattleNumOfTribesToStartGame", typeof(int), typeof(ServerProfile), new PropertyMetadata(15));

	public static readonly DependencyProperty SOTF_TimeToCollapseRODProperty = DependencyProperty.Register("SOTF_TimeToCollapseROD", typeof(int), typeof(ServerProfile), new PropertyMetadata(9000));

	public static readonly DependencyProperty SOTF_BattleAutoStartGameIntervalProperty = DependencyProperty.Register("SOTF_BattleAutoStartGameInterval", typeof(int), typeof(ServerProfile), new PropertyMetadata(60));

	public static readonly DependencyProperty SOTF_BattleAutoRestartGameIntervalProperty = DependencyProperty.Register("SOTF_BattleAutoRestartGameInterval", typeof(int), typeof(ServerProfile), new PropertyMetadata(45));

	public static readonly DependencyProperty SOTF_BattleSuddenDeathIntervalProperty = DependencyProperty.Register("SOTF_BattleSuddenDeathInterval", typeof(int), typeof(ServerProfile), new PropertyMetadata(300));

	public static readonly DependencyProperty SOTF_NoEventsProperty = DependencyProperty.Register("SOTF_NoEvents", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty SOTF_NoBossesProperty = DependencyProperty.Register("SOTF_NoBosses", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty SOTF_BothBossesProperty = DependencyProperty.Register("SOTF_BothBosses", typeof(bool), typeof(ServerProfile), new PropertyMetadata(false));

	public static readonly DependencyProperty SOTF_EvoEventIntervalProperty = DependencyProperty.Register("SOTF_EvoEventInterval", typeof(float), typeof(ServerProfile), new PropertyMetadata(1f));

	public static readonly DependencyProperty SOTF_RingStartTimeProperty = DependencyProperty.Register("SOTF_RingStartTime", typeof(float), typeof(ServerProfile), new PropertyMetadata(1000f));

	public static readonly DependencyProperty RCONWindowExtentsProperty = DependencyProperty.Register("RCONWindowExtents", typeof(Rect), typeof(ServerProfile), new PropertyMetadata(new Rect(0.0, 0.0, 0.0, 0.0)));

	public static readonly DependencyProperty RCONPlayerListWidthProperty = DependencyProperty.Register("RCONPlayerListWidth", typeof(double), typeof(ServerProfile), new PropertyMetadata(200.0));

	public static readonly DependencyProperty PlayerListWindowExtentsProperty = DependencyProperty.Register("PlayerListWindowExtents", typeof(Rect), typeof(ServerProfile), new PropertyMetadata(new Rect(0.0, 0.0, 0.0, 0.0)));

	public static bool EnableServerFilesWatcher { get; set; } = true;

	[DataMember]
	public string ProfileID
	{
		get
		{
			return (string)GetValue(ProfileIDProperty);
		}
		set
		{
			SetValue(ProfileIDProperty, value);
			UpdateProfileToolTip();
		}
	}

	[DataMember]
	public string ProfileName
	{
		get
		{
			return (string)GetValue(ProfileNameProperty);
		}
		set
		{
			SetValue(ProfileNameProperty, value);
			UpdateProfileToolTip();
		}
	}

	[DataMember]
	public string InstallDirectory
	{
		get
		{
			return (string)GetValue(InstallDirectoryProperty);
		}
		set
		{
			SetValue(InstallDirectoryProperty, value);
		}
	}

	[DataMember]
	public string LastInstalledVersion
	{
		get
		{
			return (string)GetValue(LastInstalledVersionProperty);
		}
		set
		{
			SetValue(LastInstalledVersionProperty, value);
		}
	}

	[DataMember]
	public DateTime LastStarted
	{
		get
		{
			return (DateTime)GetValue(LastStartedProperty);
		}
		set
		{
			SetValue(LastStartedProperty, value);
		}
	}

	[DataMember]
	public int Sequence
	{
		get
		{
			return (int)GetValue(SequenceProperty);
		}
		set
		{
			SetValue(SequenceProperty, value);
		}
	}

	public string ProfileToolTip
	{
		get
		{
			return (string)GetValue(ProfileToolTipProperty);
		}
		set
		{
			SetValue(ProfileToolTipProperty, value);
		}
	}

	public string SortKey => $"{Sequence:0000000000}|{ProfileName}|{ProfileID}";

	[DataMember]
	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_SessionSettings, ServerProfileCategory.Administration, "SessionName")]
	public string ServerName
	{
		get
		{
			return (string)GetValue(ServerNameProperty);
		}
		set
		{
			SetValue(ServerNameProperty, value);
			ValidateServerName();
		}
	}

	public int ServerNameLength
	{
		get
		{
			return (int)GetValue(ServerNameLengthProperty);
		}
		set
		{
			SetValue(ServerNameLengthProperty, value);
		}
	}

	public bool ServerNameLengthToLong
	{
		get
		{
			return (bool)GetValue(ServerNameLengthToLongProperty);
		}
		set
		{
			SetValue(ServerNameLengthToLongProperty, value);
		}
	}

	[DataMember]
	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "")]
	public string ServerPassword
	{
		get
		{
			return (string)GetValue(ServerPasswordProperty);
		}
		set
		{
			SetValue(ServerPasswordProperty, value);
		}
	}

	[DataMember]
	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "ServerAdminPassword")]
	public string AdminPassword
	{
		get
		{
			return (string)GetValue(AdminPasswordProperty);
		}
		set
		{
			SetValue(AdminPasswordProperty, value);
		}
	}

	[DataMember]
	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "")]
	public string SpectatorPassword
	{
		get
		{
			return (string)GetValue(SpectatorPasswordProperty);
		}
		set
		{
			SetValue(SpectatorPasswordProperty, value);
		}
	}

	[DataMember]
	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_SessionSettings, ServerProfileCategory.Administration, "Port")]
	public int ServerPort
	{
		get
		{
			return (int)GetValue(ServerPortProperty);
		}
		set
		{
			SetValue(ServerPortProperty, value);
			ServerPeerPort = value + 1;
			UpdatePortsString();
		}
	}

	public int ServerPeerPort
	{
		get
		{
			return (int)GetValue(ServerPeerPortProperty);
		}
		set
		{
			SetValue(ServerPeerPortProperty, value);
			UpdatePortsString();
		}
	}

	[DataMember]
	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_SessionSettings, ServerProfileCategory.Administration, "")]
	public int QueryPort
	{
		get
		{
			return (int)GetValue(QueryPortProperty);
		}
		set
		{
			SetValue(QueryPortProperty, value);
			UpdatePortsString();
		}
	}

	public string PortsString
	{
		get
		{
			return (string)GetValue(PortsStringProperty);
		}
		set
		{
			SetValue(PortsStringProperty, value);
		}
	}

	[DataMember]
	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_SessionSettings, ServerProfileCategory.Administration, "MultiHome")]
	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_MultiHome, ServerProfileCategory.Administration, "MultiHome", WriteBoolValueIfNonEmpty = true)]
	public string ServerIP
	{
		get
		{
			return (string)GetValue(ServerIPProperty);
		}
		set
		{
			SetValue(ServerIPProperty, value);
		}
	}

	[DataMember]
	public bool EnableBanListURL
	{
		get
		{
			return (bool)GetValue(EnableBanListURLProperty);
		}
		set
		{
			SetValue(EnableBanListURLProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "", ConditionedOn = "EnableBanListURL", QuotedString = QuotedStringType.True)]
	public string BanListURL
	{
		get
		{
			return (string)GetValue(BanListURLProperty);
		}
		set
		{
			SetValue(BanListURLProperty, value);
		}
	}

	[DataMember]
	public bool EnableCustomDynamicConfigUrl
	{
		get
		{
			return (bool)GetValue(EnableCustomDynamicConfigUrlProperty);
		}
		set
		{
			SetValue(EnableCustomDynamicConfigUrlProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "", ConditionedOn = "EnableCustomDynamicConfigUrl", QuotedString = QuotedStringType.True)]
	public string CustomDynamicConfigUrl
	{
		get
		{
			return (string)GetValue(CustomDynamicConfigUrlProperty);
		}
		set
		{
			SetValue(CustomDynamicConfigUrlProperty, value);
		}
	}

	[DataMember]
	public bool EnableCustomLiveTuningUrl
	{
		get
		{
			return (bool)GetValue(EnableCustomLiveTuningUrlProperty);
		}
		set
		{
			SetValue(EnableCustomLiveTuningUrlProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "", ConditionedOn = "EnableCustomLiveTuningUrl", QuotedString = QuotedStringType.True)]
	public string CustomLiveTuningUrl
	{
		get
		{
			return (string)GetValue(CustomLiveTuningUrlProperty);
		}
		set
		{
			SetValue(CustomLiveTuningUrlProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_GameSession, ServerProfileCategory.Administration, "")]
	public int MaxPlayers
	{
		get
		{
			return (int)GetValue(MaxPlayersProperty);
		}
		set
		{
			SetValue(MaxPlayersProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "")]
	public NullableValue<int> KickIdlePlayersPeriod
	{
		get
		{
			return (NullableValue<int>)GetValue(KickIdlePlayersPeriodProperty);
		}
		set
		{
			SetValue(KickIdlePlayersPeriodProperty, value);
		}
	}

	[DataMember]
	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "")]
	public bool RCONEnabled
	{
		get
		{
			return (bool)GetValue(RCONEnabledProperty);
		}
		set
		{
			SetValue(RCONEnabledProperty, value);
		}
	}

	[DataMember]
	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "")]
	public int RCONPort
	{
		get
		{
			return (int)GetValue(RCONPortProperty);
		}
		set
		{
			SetValue(RCONPortProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "")]
	public int RCONServerGameLogBuffer
	{
		get
		{
			return (int)GetValue(RCONServerGameLogBufferProperty);
		}
		set
		{
			SetValue(RCONServerGameLogBufferProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "")]
	public bool AdminLogging
	{
		get
		{
			return (bool)GetValue(AdminLoggingProperty);
		}
		set
		{
			SetValue(AdminLoggingProperty, value);
		}
	}

	[DataMember]
	public string ServerMap
	{
		get
		{
			return (string)GetValue(ServerMapProperty);
		}
		set
		{
			SetValue(ServerMapProperty, value);
		}
	}

	[DataMember]
	public string TotalConversionModId
	{
		get
		{
			return (string)GetValue(TotalConversionModIdProperty);
		}
		set
		{
			SetValue(TotalConversionModIdProperty, value);
		}
	}

	[DataMember]
	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "ActiveMods")]
	public string ServerModIds
	{
		get
		{
			return (string)GetValue(ServerModIdsProperty);
		}
		set
		{
			SetValue(ServerModIdsProperty, value);
		}
	}

	public bool EnableExtinctionEvent
	{
		get
		{
			return (bool)GetValue(EnableExtinctionEventProperty);
		}
		set
		{
			SetValue(EnableExtinctionEventProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "", ConditionedOn = "EnableExtinctionEvent")]
	public int ExtinctionEventTimeInterval
	{
		get
		{
			return (int)GetValue(ExtinctionEventTimeIntervalProperty);
		}
		set
		{
			SetValue(ExtinctionEventTimeIntervalProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Administration, "NextExtinctionEventUTC", ClearWhenOff = "EnableExtinctionEvent")]
	public int ExtinctionEventUTC
	{
		get
		{
			return (int)GetValue(ExtinctionEventUTCProperty);
		}
		set
		{
			SetValue(ExtinctionEventUTCProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "")]
	public float AutoSavePeriodMinutes
	{
		get
		{
			return (float)GetValue(AutoSavePeriodMinutesProperty);
		}
		set
		{
			SetValue(AutoSavePeriodMinutesProperty, value);
		}
	}

	[DataMember]
	public int MaxNumOfSaveBackups
	{
		get
		{
			return (int)GetValue(MaxNumOfSaveBackupsProperty);
		}
		set
		{
			SetValue(MaxNumOfSaveBackupsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_MessageOfTheDay, ServerProfileCategory.Administration, "Message", ClearSection = true, Multiline = true, QuotedString = QuotedStringType.Remove)]
	public string MOTD
	{
		get
		{
			return (string)GetValue(MOTDProperty);
		}
		set
		{
			SetValue(MOTDProperty, value);
			ValidateMOTD();
		}
	}

	public int MOTDLineCount
	{
		get
		{
			return (int)GetValue(MOTDLineCountProperty);
		}
		set
		{
			SetValue(MOTDLineCountProperty, value);
		}
	}

	public bool MOTDLineCountToLong
	{
		get
		{
			return (bool)GetValue(MOTDLineCountToLongProperty);
		}
		set
		{
			SetValue(MOTDLineCountToLongProperty, value);
		}
	}

	public int MOTDLength
	{
		get
		{
			return (int)GetValue(MOTDLengthProperty);
		}
		set
		{
			SetValue(MOTDLengthProperty, value);
		}
	}

	public bool MOTDLengthToLong
	{
		get
		{
			return (bool)GetValue(MOTDLengthToLongProperty);
		}
		set
		{
			SetValue(MOTDLengthToLongProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_MessageOfTheDay, ServerProfileCategory.Administration, "Duration")]
	public int MOTDDuration
	{
		get
		{
			return (int)GetValue(MOTDDurationProperty);
		}
		set
		{
			SetValue(MOTDDurationProperty, value);
		}
	}

	[DataMember]
	public NullableValue<int> MOTDInterval
	{
		get
		{
			return (NullableValue<int>)GetValue(MOTDIntervalProperty);
		}
		set
		{
			SetValue(MOTDIntervalProperty, value);
		}
	}

	[DataMember]
	public bool DisableValveAntiCheatSystem
	{
		get
		{
			return (bool)GetValue(DisableValveAntiCheatSystemProperty);
		}
		set
		{
			SetValue(DisableValveAntiCheatSystemProperty, value);
		}
	}

	[DataMember]
	public bool DisablePlayerMovePhysicsOptimization
	{
		get
		{
			return (bool)GetValue(DisablePlayerMovePhysicsOptimizationProperty);
		}
		set
		{
			SetValue(DisablePlayerMovePhysicsOptimizationProperty, value);
		}
	}

	[DataMember]
	public bool DisableAntiSpeedHackDetection
	{
		get
		{
			return (bool)GetValue(DisableAntiSpeedHackDetectionProperty);
		}
		set
		{
			SetValue(DisableAntiSpeedHackDetectionProperty, value);
		}
	}

	[DataMember]
	public float SpeedHackBias
	{
		get
		{
			return (float)GetValue(SpeedHackBiasProperty);
		}
		set
		{
			SetValue(SpeedHackBiasProperty, value);
		}
	}

	[DataMember]
	public bool UseBattlEye
	{
		get
		{
			return (bool)GetValue(UseBattlEyeProperty);
		}
		set
		{
			SetValue(UseBattlEyeProperty, value);
		}
	}

	[DataMember]
	public bool ForceRespawnDinos
	{
		get
		{
			return (bool)GetValue(ForceRespawnDinosProperty);
		}
		set
		{
			SetValue(ForceRespawnDinosProperty, value);
		}
	}

	[DataMember]
	public bool EnableServerAutoForceRespawnWildDinosInterval
	{
		get
		{
			return (bool)GetValue(EnableServerAutoForceRespawnWildDinosIntervalProperty);
		}
		set
		{
			SetValue(EnableServerAutoForceRespawnWildDinosIntervalProperty, value);
		}
	}

	[DataMember]
	public int ServerAutoForceRespawnWildDinosInterval
	{
		get
		{
			return (int)GetValue(ServerAutoForceRespawnWildDinosIntervalProperty);
		}
		set
		{
			SetValue(ServerAutoForceRespawnWildDinosIntervalProperty, value);
		}
	}

	[DataMember]
	public bool EnableServerAdminLogs
	{
		get
		{
			return (bool)GetValue(EnableServerAdminLogsProperty);
		}
		set
		{
			SetValue(EnableServerAdminLogsProperty, value);
		}
	}

	[DataMember]
	public bool ServerAdminLogsIncludeTribeLogs
	{
		get
		{
			return (bool)GetValue(ServerAdminLogsIncludeTribeLogsProperty);
		}
		set
		{
			SetValue(ServerAdminLogsIncludeTribeLogsProperty, value);
		}
	}

	[DataMember]
	public bool ServerRCONOutputTribeLogs
	{
		get
		{
			return (bool)GetValue(ServerRCONOutputTribeLogsProperty);
		}
		set
		{
			SetValue(ServerRCONOutputTribeLogsProperty, value);
		}
	}

	[DataMember]
	public bool NotifyAdminCommandsInChat
	{
		get
		{
			return (bool)GetValue(NotifyAdminCommandsInChatProperty);
		}
		set
		{
			SetValue(NotifyAdminCommandsInChatProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Administration, "")]
	public int MaxTribeLogs
	{
		get
		{
			return (int)GetValue(MaxTribeLogsProperty);
		}
		set
		{
			SetValue(MaxTribeLogsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "")]
	public bool TribeLogDestroyedEnemyStructures
	{
		get
		{
			return (bool)GetValue(TribeLogDestroyedEnemyStructuresProperty);
		}
		set
		{
			SetValue(TribeLogDestroyedEnemyStructuresProperty, value);
		}
	}

	[DataMember]
	public bool ForceDirectX10
	{
		get
		{
			return (bool)GetValue(ForceDirectX10Property);
		}
		set
		{
			SetValue(ForceDirectX10Property, value);
		}
	}

	[DataMember]
	public bool ForceShaderModel4
	{
		get
		{
			return (bool)GetValue(ForceShaderModel4Property);
		}
		set
		{
			SetValue(ForceShaderModel4Property, value);
		}
	}

	[DataMember]
	public bool ForceLowMemory
	{
		get
		{
			return (bool)GetValue(ForceLowMemoryProperty);
		}
		set
		{
			SetValue(ForceLowMemoryProperty, value);
		}
	}

	[DataMember]
	public bool ForceNoManSky
	{
		get
		{
			return (bool)GetValue(ForceNoManSkyProperty);
		}
		set
		{
			SetValue(ForceNoManSkyProperty, value);
		}
	}

	[DataMember]
	public bool UseNoMemoryBias
	{
		get
		{
			return (bool)GetValue(UseNoMemoryBiasProperty);
		}
		set
		{
			SetValue(UseNoMemoryBiasProperty, value);
		}
	}

	[DataMember]
	public bool StasisKeepControllers
	{
		get
		{
			return (bool)GetValue(StasisKeepControllersProperty);
		}
		set
		{
			SetValue(StasisKeepControllersProperty, value);
		}
	}

	[DataMember]
	public bool UseNoHangDetection
	{
		get
		{
			return (bool)GetValue(UseNoHangDetectionProperty);
		}
		set
		{
			SetValue(UseNoHangDetectionProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "")]
	public bool AllowHideDamageSourceFromLogs
	{
		get
		{
			return (bool)GetValue(AllowHideDamageSourceFromLogsProperty);
		}
		set
		{
			SetValue(AllowHideDamageSourceFromLogsProperty, value);
		}
	}

	[DataMember]
	public bool ServerAllowAnsel
	{
		get
		{
			return (bool)GetValue(ServerAllowAnselProperty);
		}
		set
		{
			SetValue(ServerAllowAnselProperty, value);
		}
	}

	[DataMember]
	public bool StructureMemoryOptimizations
	{
		get
		{
			return (bool)GetValue(StructureMemoryOptimizationsProperty);
		}
		set
		{
			SetValue(StructureMemoryOptimizationsProperty, value);
		}
	}

	[DataMember]
	public bool UseStructureStasisGrid
	{
		get
		{
			return (bool)GetValue(UseStructureStasisGridProperty);
		}
		set
		{
			SetValue(UseStructureStasisGridProperty, value);
		}
	}

	[DataMember]
	public bool NoUnderMeshChecking
	{
		get
		{
			return (bool)GetValue(NoUnderMeshCheckingProperty);
		}
		set
		{
			SetValue(NoUnderMeshCheckingProperty, value);
		}
	}

	[DataMember]
	public bool NoUnderMeshKilling
	{
		get
		{
			return (bool)GetValue(NoUnderMeshKillingProperty);
		}
		set
		{
			SetValue(NoUnderMeshKillingProperty, value);
		}
	}

	[DataMember]
	public bool NoDinos
	{
		get
		{
			return (bool)GetValue(NoDinosProperty);
		}
		set
		{
			SetValue(NoDinosProperty, value);
		}
	}

	[DataMember]
	public bool Crossplay
	{
		get
		{
			return (bool)GetValue(CrossplayProperty);
		}
		set
		{
			SetValue(CrossplayProperty, value);
		}
	}

	[DataMember]
	public bool EpicOnly
	{
		get
		{
			return (bool)GetValue(EpicOnlyProperty);
		}
		set
		{
			SetValue(EpicOnlyProperty, value);
		}
	}

	[DataMember]
	public bool EnablePublicIPForEpic
	{
		get
		{
			return (bool)GetValue(EnablePublicIPForEpicProperty);
		}
		set
		{
			SetValue(EnablePublicIPForEpicProperty, value);
		}
	}

	[DataMember]
	public bool UseVivox
	{
		get
		{
			return (bool)GetValue(UseVivoxProperty);
		}
		set
		{
			SetValue(UseVivoxProperty, value);
		}
	}

	[DataMember]
	public bool EnableBadWordListURL
	{
		get
		{
			return (bool)GetValue(EnableBadWordListURLProperty);
		}
		set
		{
			SetValue(EnableBadWordListURLProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "", ConditionedOn = "EnableBadWordListURL", QuotedString = QuotedStringType.True)]
	public string BadWordListURL
	{
		get
		{
			return (string)GetValue(BadWordListURLProperty);
		}
		set
		{
			SetValue(BadWordListURLProperty, value);
		}
	}

	[DataMember]
	public bool EnableBadWordWhiteListURL
	{
		get
		{
			return (bool)GetValue(EnableBadWordWhiteListURLProperty);
		}
		set
		{
			SetValue(EnableBadWordWhiteListURLProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "", ConditionedOn = "EnableBadWordWhiteListURL", QuotedString = QuotedStringType.True)]
	public string BadWordWhiteListURL
	{
		get
		{
			return (string)GetValue(BadWordWhiteListURLProperty);
		}
		set
		{
			SetValue(BadWordWhiteListURLProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "bFilterTribeNames")]
	public bool FilterTribeNames
	{
		get
		{
			return (bool)GetValue(FilterTribeNamesProperty);
		}
		set
		{
			SetValue(FilterTribeNamesProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "bFilterCharacterNames")]
	public bool FilterCharacterNames
	{
		get
		{
			return (bool)GetValue(FilterCharacterNamesProperty);
		}
		set
		{
			SetValue(FilterCharacterNamesProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "bFilterChat")]
	public bool FilterChat
	{
		get
		{
			return (bool)GetValue(FilterChatProperty);
		}
		set
		{
			SetValue(FilterChatProperty, value);
		}
	}

	[DataMember]
	public bool OutputServerLog
	{
		get
		{
			return (bool)GetValue(OutputServerLogProperty);
		}
		set
		{
			SetValue(OutputServerLogProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Administration, "")]
	public bool AllowSharedConnections
	{
		get
		{
			return (bool)GetValue(AllowSharedConnectionsProperty);
		}
		set
		{
			SetValue(AllowSharedConnectionsProperty, value);
		}
	}

	[DataMember]
	public string AltSaveDirectoryName
	{
		get
		{
			return (string)GetValue(AltSaveDirectoryNameProperty);
		}
		set
		{
			SetValue(AltSaveDirectoryNameProperty, value);
		}
	}

	[DataMember]
	public bool EnableWebAlarm
	{
		get
		{
			return (bool)GetValue(EnableWebAlarmProperty);
		}
		set
		{
			SetValue(EnableWebAlarmProperty, value);
		}
	}

	[DataMember]
	public string WebAlarmKey
	{
		get
		{
			return (string)GetValue(WebAlarmKeyProperty);
		}
		set
		{
			SetValue(WebAlarmKeyProperty, value);
		}
	}

	[DataMember]
	public string WebAlarmUrl
	{
		get
		{
			return (string)GetValue(WebAlarmUrlProperty);
		}
		set
		{
			SetValue(WebAlarmUrlProperty, value);
		}
	}

	[DataMember]
	public string CrossArkClusterId
	{
		get
		{
			return (string)GetValue(CrossArkClusterIdProperty);
		}
		set
		{
			SetValue(CrossArkClusterIdProperty, value);
		}
	}

	[DataMember]
	public bool ClusterDirOverride
	{
		get
		{
			return (bool)GetValue(ClusterDirOverrideProperty);
		}
		set
		{
			SetValue(ClusterDirOverrideProperty, value);
		}
	}

	[DataMember]
	public bool SecureSendArKPayload
	{
		get
		{
			return (bool)GetValue(SecureSendArKPayloadProperty);
		}
		set
		{
			SetValue(SecureSendArKPayloadProperty, value);
		}
	}

	[DataMember]
	public bool UseItemDupeCheck
	{
		get
		{
			return (bool)GetValue(UseItemDupeCheckProperty);
		}
		set
		{
			SetValue(UseItemDupeCheckProperty, value);
		}
	}

	[DataMember]
	public bool UseSecureSpawnRules
	{
		get
		{
			return (bool)GetValue(UseSecureSpawnRulesProperty);
		}
		set
		{
			SetValue(UseSecureSpawnRulesProperty, value);
		}
	}

	[DataMember]
	public string ProcessPriority
	{
		get
		{
			return (string)GetValue(ProcessPriorityProperty);
		}
		set
		{
			SetValue(ProcessPriorityProperty, value);
		}
	}

	[DataMember]
	public BigInteger ProcessAffinity
	{
		get
		{
			return (BigInteger)GetValue(ProcessAffinityProperty);
		}
		set
		{
			SetValue(ProcessAffinityProperty, value);
		}
	}

	[DataMember]
	public string AdditionalArgs
	{
		get
		{
			return (string)GetValue(AdditionalArgsProperty);
		}
		set
		{
			SetValue(AdditionalArgsProperty, value);
		}
	}

	[DataMember]
	public string LauncherArgs
	{
		get
		{
			return (string)GetValue(LauncherArgsProperty);
		}
		set
		{
			SetValue(LauncherArgsProperty, value);
		}
	}

	[DataMember]
	public bool LauncherArgsOverride
	{
		get
		{
			return (bool)GetValue(LauncherArgsOverrideProperty);
		}
		set
		{
			SetValue(LauncherArgsOverrideProperty, value);
		}
	}

	[DataMember]
	public bool LauncherArgsPrefix
	{
		get
		{
			return (bool)GetValue(LauncherArgsPrefixProperty);
		}
		set
		{
			SetValue(LauncherArgsPrefixProperty, value);
		}
	}

	[DataMember]
	public bool NewSaveFormat
	{
		get
		{
			return (bool)GetValue(NewSaveFormatProperty);
		}
		set
		{
			SetValue(NewSaveFormatProperty, value);
		}
	}

	[DataMember]
	public bool UseStore
	{
		get
		{
			return (bool)GetValue(UseStoreProperty);
		}
		set
		{
			SetValue(UseStoreProperty, value);
		}
	}

	[DataMember]
	public bool BackupTransferPlayerDatas
	{
		get
		{
			return (bool)GetValue(BackupTransferPlayerDatasProperty);
		}
		set
		{
			SetValue(BackupTransferPlayerDatasProperty, value);
		}
	}

	[DataMember]
	public bool EnableAutoBackup
	{
		get
		{
			return (bool)GetValue(EnableAutoBackupProperty);
		}
		set
		{
			SetValue(EnableAutoBackupProperty, value);
		}
	}

	[DataMember]
	public bool EnableAutoStart
	{
		get
		{
			return (bool)GetValue(EnableAutoStartProperty);
		}
		set
		{
			SetValue(EnableAutoStartProperty, value);
		}
	}

	[DataMember]
	public bool AutoStartOnLogin
	{
		get
		{
			return (bool)GetValue(AutoStartOnLoginProperty);
		}
		set
		{
			SetValue(AutoStartOnLoginProperty, value);
		}
	}

	[DataMember]
	public bool EnableAutoUpdate
	{
		get
		{
			return (bool)GetValue(EnableAutoUpdateProperty);
		}
		set
		{
			SetValue(EnableAutoUpdateProperty, value);
		}
	}

	[DataMember]
	public bool EnableAutoShutdown1
	{
		get
		{
			return (bool)GetValue(EnableAutoShutdown1Property);
		}
		set
		{
			SetValue(EnableAutoShutdown1Property, value);
		}
	}

	[DataMember]
	public string AutoShutdownTime1
	{
		get
		{
			return (string)GetValue(AutoShutdownTime1Property);
		}
		set
		{
			SetValue(AutoShutdownTime1Property, value);
		}
	}

	[DataMember]
	public DaysOfTheWeek ShutdownDaysOfTheWeek1
	{
		get
		{
			return (DaysOfTheWeek)GetValue(ShutdownDaysOfTheWeek1Property);
		}
		set
		{
			SetValue(ShutdownDaysOfTheWeek1Property, value);
		}
	}

	[DataMember]
	public bool RestartAfterShutdown1
	{
		get
		{
			return (bool)GetValue(RestartAfterShutdown1Property);
		}
		set
		{
			SetValue(RestartAfterShutdown1Property, value);
		}
	}

	[DataMember]
	public bool UpdateAfterShutdown1
	{
		get
		{
			return (bool)GetValue(UpdateAfterShutdown1Property);
		}
		set
		{
			SetValue(UpdateAfterShutdown1Property, value);
		}
	}

	[DataMember]
	public bool EnableAutoShutdown2
	{
		get
		{
			return (bool)GetValue(EnableAutoShutdown2Property);
		}
		set
		{
			SetValue(EnableAutoShutdown2Property, value);
		}
	}

	[DataMember]
	public string AutoShutdownTime2
	{
		get
		{
			return (string)GetValue(AutoShutdownTime2Property);
		}
		set
		{
			SetValue(AutoShutdownTime2Property, value);
		}
	}

	[DataMember]
	public DaysOfTheWeek ShutdownDaysOfTheWeek2
	{
		get
		{
			return (DaysOfTheWeek)GetValue(ShutdownDaysOfTheWeek2Property);
		}
		set
		{
			SetValue(ShutdownDaysOfTheWeek2Property, value);
		}
	}

	[DataMember]
	public bool RestartAfterShutdown2
	{
		get
		{
			return (bool)GetValue(RestartAfterShutdown2Property);
		}
		set
		{
			SetValue(RestartAfterShutdown2Property, value);
		}
	}

	[DataMember]
	public bool UpdateAfterShutdown2
	{
		get
		{
			return (bool)GetValue(UpdateAfterShutdown2Property);
		}
		set
		{
			SetValue(UpdateAfterShutdown2Property, value);
		}
	}

	[DataMember]
	public bool AutoRestartIfShutdown
	{
		get
		{
			return (bool)GetValue(AutoRestartIfShutdownProperty);
		}
		set
		{
			SetValue(AutoRestartIfShutdownProperty, value);
		}
	}

	[DataMember]
	public string DiscordChannelId
	{
		get
		{
			return (string)GetValue(DiscordChannelIdProperty);
		}
		set
		{
			SetValue(DiscordChannelIdProperty, value);
		}
	}

	[DataMember]
	public string DiscordAlias
	{
		get
		{
			return (string)GetValue(DiscordAliasProperty);
		}
		set
		{
			SetValue(DiscordAliasProperty, value);
		}
	}

	[DataMember]
	public bool AllowDiscordClusterAlias
	{
		get
		{
			return (bool)GetValue(AllowDiscordClusterAliasProperty);
		}
		set
		{
			SetValue(AllowDiscordClusterAliasProperty, value);
		}
	}

	[DataMember]
	public bool AllowDiscordBackup
	{
		get
		{
			return (bool)GetValue(AllowDiscordBackupProperty);
		}
		set
		{
			SetValue(AllowDiscordBackupProperty, value);
		}
	}

	[DataMember]
	public bool AllowDiscordRestart
	{
		get
		{
			return (bool)GetValue(AllowDiscordRestartProperty);
		}
		set
		{
			SetValue(AllowDiscordRestartProperty, value);
		}
	}

	[DataMember]
	public bool AllowDiscordShutdown
	{
		get
		{
			return (bool)GetValue(AllowDiscordShutdownProperty);
		}
		set
		{
			SetValue(AllowDiscordShutdownProperty, value);
		}
	}

	[DataMember]
	public bool AllowDiscordStart
	{
		get
		{
			return (bool)GetValue(AllowDiscordStartProperty);
		}
		set
		{
			SetValue(AllowDiscordStartProperty, value);
		}
	}

	[DataMember]
	public bool AllowDiscordStop
	{
		get
		{
			return (bool)GetValue(AllowDiscordStopProperty);
		}
		set
		{
			SetValue(AllowDiscordStopProperty, value);
		}
	}

	[DataMember]
	public bool AllowDiscordUpdate
	{
		get
		{
			return (bool)GetValue(AllowDiscordUpdateProperty);
		}
		set
		{
			SetValue(AllowDiscordUpdateProperty, value);
		}
	}

	[DataMember]
	public string Culture
	{
		get
		{
			return (string)GetValue(CultureProperty);
		}
		set
		{
			SetValue(CultureProperty, value);
		}
	}

	[DataMember]
	public string BranchName
	{
		get
		{
			return (string)GetValue(BranchNameProperty);
		}
		set
		{
			SetValue(BranchNameProperty, value);
		}
	}

	[DataMember]
	public string BranchPassword
	{
		get
		{
			return (string)GetValue(BranchPasswordProperty);
		}
		set
		{
			SetValue(BranchPasswordProperty, value);
		}
	}

	[DataMember]
	public string EventName
	{
		get
		{
			return (string)GetValue(EventNameProperty);
		}
		set
		{
			SetValue(EventNameProperty, value);
		}
	}

	[DataMember]
	public float EventColorsChanceOverride
	{
		get
		{
			return (float)GetValue(EventColorsChanceOverrideProperty);
		}
		set
		{
			SetValue(EventColorsChanceOverrideProperty, value);
		}
	}

	[DataMember]
	public NullableValue<DateTime> NewYear1UTC
	{
		get
		{
			return (NullableValue<DateTime>)GetValue(NewYear1UTCProperty);
		}
		set
		{
			SetValue(NewYear1UTCProperty, value);
		}
	}

	[DataMember]
	public NullableValue<DateTime> NewYear2UTC
	{
		get
		{
			return (NullableValue<DateTime>)GetValue(NewYear2UTCProperty);
		}
		set
		{
			SetValue(NewYear2UTCProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "ServerHardcore")]
	public bool EnableHardcore
	{
		get
		{
			return (bool)GetValue(EnableHardcoreProperty);
		}
		set
		{
			SetValue(EnableHardcoreProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "ServerPVE", InvertBoolean = true)]
	public bool EnablePVP
	{
		get
		{
			return (bool)GetValue(EnablePVPProperty);
		}
		set
		{
			SetValue(EnablePVPProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bShowCreativeMode", WriteIfNotValue = false)]
	public bool EnableCreativeMode
	{
		get
		{
			return (bool)GetValue(EnableCreativeModeProperty);
		}
		set
		{
			SetValue(EnableCreativeModeProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public bool AllowCaveBuildingPvE
	{
		get
		{
			return (bool)GetValue(AllowCaveBuildingPvEProperty);
		}
		set
		{
			SetValue(AllowCaveBuildingPvEProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bDisableFriendlyFire")]
	public bool DisableFriendlyFirePvP
	{
		get
		{
			return (bool)GetValue(DisableFriendlyFirePvPProperty);
		}
		set
		{
			SetValue(DisableFriendlyFirePvPProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bPvEDisableFriendlyFire")]
	public bool DisableFriendlyFirePvE
	{
		get
		{
			return (bool)GetValue(DisableFriendlyFirePvEProperty);
		}
		set
		{
			SetValue(DisableFriendlyFirePvEProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "AllowCaveBuildingPvP")]
	public bool AllowCaveBuildingPvP
	{
		get
		{
			return (bool)GetValue(AllowCaveBuildingPvPProperty);
		}
		set
		{
			SetValue(AllowCaveBuildingPvPProperty, value);
		}
	}

	[DataMember]
	public bool DisableRailgunPVP
	{
		get
		{
			return (bool)GetValue(DisableRailgunPVPProperty);
		}
		set
		{
			SetValue(DisableRailgunPVPProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bDisableLootCrates")]
	public bool DisableLootCrates
	{
		get
		{
			return (bool)GetValue(DisableLootCratesProperty);
		}
		set
		{
			SetValue(DisableLootCratesProperty, value);
		}
	}

	[DataMember]
	public bool AllowCrateSpawnsOnTopOfStructures
	{
		get
		{
			return (bool)GetValue(AllowCrateSpawnsOnTopOfStructuresProperty);
		}
		set
		{
			SetValue(AllowCrateSpawnsOnTopOfStructuresProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public bool EnableExtraStructurePreventionVolumes
	{
		get
		{
			return (bool)GetValue(EnableExtraStructurePreventionVolumesProperty);
		}
		set
		{
			SetValue(EnableExtraStructurePreventionVolumesProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bUseSingleplayerSettings", ConditionedOn = "UseSingleplayerSettings")]
	public bool UseSingleplayerSettings
	{
		get
		{
			return (bool)GetValue(UseSingleplayerSettingsProperty);
		}
		set
		{
			SetValue(UseSingleplayerSettingsProperty, value);
		}
	}

	public bool EnableDifficultyOverride
	{
		get
		{
			return (bool)GetValue(EnableDifficultyOverrideProperty);
		}
		set
		{
			SetValue(EnableDifficultyOverrideProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "EnableDifficultyOverride")]
	public float OverrideOfficialDifficulty
	{
		get
		{
			return (float)GetValue(OverrideOfficialDifficultyProperty);
		}
		set
		{
			SetValue(OverrideOfficialDifficultyProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "EnableDifficultyOverride")]
	public float DifficultyOffset
	{
		get
		{
			return (float)GetValue(DifficultyOffsetProperty);
		}
		set
		{
			SetValue(DifficultyOffsetProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", WriteIfNotValue = 0)]
	public int DestroyTamesOverLevelClamp
	{
		get
		{
			return (int)GetValue(DestroyTamesOverLevelClampProperty);
		}
		set
		{
			SetValue(DestroyTamesOverLevelClampProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "NoTributeDownloads", InvertBoolean = true)]
	public bool EnableTributeDownloads
	{
		get
		{
			return (bool)GetValue(EnableTributeDownloadsProperty);
		}
		set
		{
			SetValue(EnableTributeDownloadsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "EnableTributeDownloads")]
	public bool PreventDownloadSurvivors
	{
		get
		{
			return (bool)GetValue(PreventDownloadSurvivorsProperty);
		}
		set
		{
			SetValue(PreventDownloadSurvivorsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "EnableTributeDownloads")]
	public bool PreventDownloadItems
	{
		get
		{
			return (bool)GetValue(PreventDownloadItemsProperty);
		}
		set
		{
			SetValue(PreventDownloadItemsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "EnableTributeDownloads")]
	public bool PreventDownloadDinos
	{
		get
		{
			return (bool)GetValue(PreventDownloadDinosProperty);
		}
		set
		{
			SetValue(PreventDownloadDinosProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public bool PreventUploadSurvivors
	{
		get
		{
			return (bool)GetValue(PreventUploadSurvivorsProperty);
		}
		set
		{
			SetValue(PreventUploadSurvivorsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public bool PreventUploadItems
	{
		get
		{
			return (bool)GetValue(PreventUploadItemsProperty);
		}
		set
		{
			SetValue(PreventUploadItemsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public bool PreventUploadDinos
	{
		get
		{
			return (bool)GetValue(PreventUploadDinosProperty);
		}
		set
		{
			SetValue(PreventUploadDinosProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public NullableValue<int> MaxTributeDinos
	{
		get
		{
			return (NullableValue<int>)GetValue(MaxTributeDinosProperty);
		}
		set
		{
			SetValue(MaxTributeDinosProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public NullableValue<int> MaxTributeItems
	{
		get
		{
			return (NullableValue<int>)GetValue(MaxTributeItemsProperty);
		}
		set
		{
			SetValue(MaxTributeItemsProperty, value);
		}
	}

	[DataMember]
	public bool NoTransferFromFiltering
	{
		get
		{
			return (bool)GetValue(NoTransferFromFilteringProperty);
		}
		set
		{
			SetValue(NoTransferFromFilteringProperty, value);
		}
	}

	[DataMember]
	public bool DisableCustomFoldersInTributeInventories
	{
		get
		{
			return (bool)GetValue(DisableCustomFoldersInTributeInventoriesProperty);
		}
		set
		{
			SetValue(DisableCustomFoldersInTributeInventoriesProperty, value);
		}
	}

	[DataMember]
	public bool OverrideTributeCharacterExpirationSeconds
	{
		get
		{
			return (bool)GetValue(OverrideTributeCharacterExpirationSecondsProperty);
		}
		set
		{
			SetValue(OverrideTributeCharacterExpirationSecondsProperty, value);
		}
	}

	[DataMember]
	public bool OverrideTributeItemExpirationSeconds
	{
		get
		{
			return (bool)GetValue(OverrideTributeItemExpirationSecondsProperty);
		}
		set
		{
			SetValue(OverrideTributeItemExpirationSecondsProperty, value);
		}
	}

	[DataMember]
	public bool OverrideTributeDinoExpirationSeconds
	{
		get
		{
			return (bool)GetValue(OverrideTributeDinoExpirationSecondsProperty);
		}
		set
		{
			SetValue(OverrideTributeDinoExpirationSecondsProperty, value);
		}
	}

	[DataMember]
	public bool OverrideMinimumDinoReuploadInterval
	{
		get
		{
			return (bool)GetValue(OverrideMinimumDinoReuploadIntervalProperty);
		}
		set
		{
			SetValue(OverrideMinimumDinoReuploadIntervalProperty, value);
		}
	}

	public bool SaveTributeCharacterExpirationSeconds
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(CrossArkClusterId))
			{
				return OverrideTributeCharacterExpirationSeconds;
			}
			return false;
		}
		set
		{
			value = value;
		}
	}

	public bool SaveTributeItemExpirationSeconds
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(CrossArkClusterId))
			{
				return OverrideTributeItemExpirationSeconds;
			}
			return false;
		}
		set
		{
			value = value;
		}
	}

	public bool SaveTributeDinoExpirationSeconds
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(CrossArkClusterId))
			{
				return OverrideTributeDinoExpirationSeconds;
			}
			return false;
		}
		set
		{
			value = value;
		}
	}

	public bool SaveMinimumDinoReuploadInterval
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(CrossArkClusterId))
			{
				return OverrideMinimumDinoReuploadInterval;
			}
			return false;
		}
		set
		{
			value = value;
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "SaveTributeCharacterExpirationSeconds")]
	public int TributeCharacterExpirationSeconds
	{
		get
		{
			return (int)GetValue(TributeCharacterExpirationSecondsProperty);
		}
		set
		{
			SetValue(TributeCharacterExpirationSecondsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "SaveTributeItemExpirationSeconds")]
	public int TributeItemExpirationSeconds
	{
		get
		{
			return (int)GetValue(TributeItemExpirationSecondsProperty);
		}
		set
		{
			SetValue(TributeItemExpirationSecondsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "SaveTributeDinoExpirationSeconds")]
	public int TributeDinoExpirationSeconds
	{
		get
		{
			return (int)GetValue(TributeDinoExpirationSecondsProperty);
		}
		set
		{
			SetValue(TributeDinoExpirationSecondsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "SaveMinimumDinoReuploadInterval")]
	public int MinimumDinoReuploadInterval
	{
		get
		{
			return (int)GetValue(MinimumDinoReuploadIntervalProperty);
		}
		set
		{
			SetValue(MinimumDinoReuploadIntervalProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public bool CrossARKAllowForeignDinoDownloads
	{
		get
		{
			return (bool)GetValue(CrossARKAllowForeignDinoDownloadsProperty);
		}
		set
		{
			SetValue(CrossARKAllowForeignDinoDownloadsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bIncreasePvPRespawnInterval")]
	public bool IncreasePvPRespawnInterval
	{
		get
		{
			return (bool)GetValue(IncreasePvPRespawnIntervalProperty);
		}
		set
		{
			SetValue(IncreasePvPRespawnIntervalProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", ConditionedOn = "IncreasePvPRespawnInterval")]
	public int IncreasePvPRespawnIntervalCheckPeriod
	{
		get
		{
			return (int)GetValue(IncreasePvPRespawnIntervalCheckPeriodProperty);
		}
		set
		{
			SetValue(IncreasePvPRespawnIntervalCheckPeriodProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", ConditionedOn = "IncreasePvPRespawnInterval")]
	public float IncreasePvPRespawnIntervalMultiplier
	{
		get
		{
			return (float)GetValue(IncreasePvPRespawnIntervalMultiplierProperty);
		}
		set
		{
			SetValue(IncreasePvPRespawnIntervalMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", ConditionedOn = "IncreasePvPRespawnInterval")]
	public int IncreasePvPRespawnIntervalBaseAmount
	{
		get
		{
			return (int)GetValue(IncreasePvPRespawnIntervalBaseAmountProperty);
		}
		set
		{
			SetValue(IncreasePvPRespawnIntervalBaseAmountProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public bool PreventOfflinePvP
	{
		get
		{
			return (bool)GetValue(PreventOfflinePvPProperty);
		}
		set
		{
			SetValue(PreventOfflinePvPProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "PreventOfflinePvP")]
	public int PreventOfflinePvPInterval
	{
		get
		{
			return (int)GetValue(PreventOfflinePvPIntervalProperty);
		}
		set
		{
			SetValue(PreventOfflinePvPIntervalProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", ConditionedOn = "PreventOfflinePvP")]
	public int PreventOfflinePvPConnectionInvincibleInterval
	{
		get
		{
			return (int)GetValue(PreventOfflinePvPConnectionInvincibleIntervalProperty);
		}
		set
		{
			SetValue(PreventOfflinePvPConnectionInvincibleIntervalProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bAutoPvETimer")]
	public bool AutoPvETimer
	{
		get
		{
			return (bool)GetValue(AutoPvETimerProperty);
		}
		set
		{
			SetValue(AutoPvETimerProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bAutoPvEUseSystemTime", ConditionedOn = "AutoPvETimer")]
	public bool AutoPvEUseSystemTime
	{
		get
		{
			return (bool)GetValue(AutoPvEUseSystemTimeProperty);
		}
		set
		{
			SetValue(AutoPvEUseSystemTimeProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", ConditionedOn = "AutoPvETimer")]
	public int AutoPvEStartTimeSeconds
	{
		get
		{
			return (int)GetValue(AutoPvEStartTimeSecondsProperty);
		}
		set
		{
			SetValue(AutoPvEStartTimeSecondsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", ConditionedOn = "AutoPvETimer")]
	public int AutoPvEStopTimeSeconds
	{
		get
		{
			return (int)GetValue(AutoPvEStopTimeSecondsProperty);
		}
		set
		{
			SetValue(AutoPvEStopTimeSecondsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "")]
	public int MaxNumberOfPlayersInTribe
	{
		get
		{
			return (int)GetValue(MaxNumberOfPlayersInTribeProperty);
		}
		set
		{
			SetValue(MaxNumberOfPlayersInTribeProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public int TribeNameChangeCooldown
	{
		get
		{
			return (int)GetValue(TribeNameChangeCooldownProperty);
		}
		set
		{
			SetValue(TribeNameChangeCooldownProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", WriteIfNotValue = 0f)]
	public float TribeSlotReuseCooldown
	{
		get
		{
			return (float)GetValue(TribeSlotReuseCooldownProperty);
		}
		set
		{
			SetValue(TribeSlotReuseCooldownProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "PreventTribeAlliances", InvertBoolean = true)]
	public bool AllowTribeAlliances
	{
		get
		{
			return (bool)GetValue(AllowTribeAlliancesProperty);
		}
		set
		{
			SetValue(AllowTribeAlliancesProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", ConditionedOn = "AllowTribeAlliances")]
	public int MaxAlliancesPerTribe
	{
		get
		{
			return (int)GetValue(MaxAlliancesPerTribeProperty);
		}
		set
		{
			SetValue(MaxAlliancesPerTribeProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", ConditionedOn = "AllowTribeAlliances")]
	public int MaxTribesPerAlliance
	{
		get
		{
			return (int)GetValue(MaxTribesPerAllianceProperty);
		}
		set
		{
			SetValue(MaxTribesPerAllianceProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bPvEAllowTribeWar")]
	public bool AllowTribeWarPvE
	{
		get
		{
			return (bool)GetValue(AllowTribeWarPvEProperty);
		}
		set
		{
			SetValue(AllowTribeWarPvEProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bPvEAllowTribeWarCancel")]
	public bool AllowTribeWarCancelPvE
	{
		get
		{
			return (bool)GetValue(AllowTribeWarCancelPvEProperty);
		}
		set
		{
			SetValue(AllowTribeWarCancelPvEProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bAllowCustomRecipes")]
	public bool AllowCustomRecipes
	{
		get
		{
			return (bool)GetValue(AllowCustomRecipesProperty);
		}
		set
		{
			SetValue(AllowCustomRecipesProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", WriteIfNotValue = 1f)]
	public float CustomRecipeEffectivenessMultiplier
	{
		get
		{
			return (float)GetValue(CustomRecipeEffectivenessMultiplierProperty);
		}
		set
		{
			SetValue(CustomRecipeEffectivenessMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", WriteIfNotValue = 1f)]
	public float CustomRecipeSkillMultiplier
	{
		get
		{
			return (float)GetValue(CustomRecipeSkillMultiplierProperty);
		}
		set
		{
			SetValue(CustomRecipeSkillMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "PreventDiseases", InvertBoolean = true)]
	public bool EnableDiseases
	{
		get
		{
			return (bool)GetValue(EnableDiseasesProperty);
		}
		set
		{
			SetValue(EnableDiseasesProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "EnableDiseases")]
	public bool NonPermanentDiseases
	{
		get
		{
			return (bool)GetValue(NonPermanentDiseasesProperty);
		}
		set
		{
			SetValue(NonPermanentDiseasesProperty, value);
		}
	}

	public bool OverrideNPCNetworkStasisRangeScale
	{
		get
		{
			return (bool)GetValue(OverrideNPCNetworkStasisRangeScaleProperty);
		}
		set
		{
			SetValue(OverrideNPCNetworkStasisRangeScaleProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "OverrideNPCNetworkStasisRangeScale")]
	public int NPCNetworkStasisRangeScalePlayerCountStart
	{
		get
		{
			return (int)GetValue(NPCNetworkStasisRangeScalePlayerCountStartProperty);
		}
		set
		{
			SetValue(NPCNetworkStasisRangeScalePlayerCountStartProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "OverrideNPCNetworkStasisRangeScale")]
	public int NPCNetworkStasisRangeScalePlayerCountEnd
	{
		get
		{
			return (int)GetValue(NPCNetworkStasisRangeScalePlayerCountEndProperty);
		}
		set
		{
			SetValue(NPCNetworkStasisRangeScalePlayerCountEndProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "OverrideNPCNetworkStasisRangeScale")]
	public float NPCNetworkStasisRangeScalePercentEnd
	{
		get
		{
			return (float)GetValue(NPCNetworkStasisRangeScalePercentEndProperty);
		}
		set
		{
			SetValue(NPCNetworkStasisRangeScalePercentEndProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bUseCorpseLocator")]
	public bool UseCorpseLocator
	{
		get
		{
			return (bool)GetValue(UseCorpseLocatorProperty);
		}
		set
		{
			SetValue(UseCorpseLocatorProperty, value);
		}
	}

	[DataMember]
	public int MinimumTimeBetweenInventoryRetrieval
	{
		get
		{
			return (int)GetValue(MinimumTimeBetweenInventoryRetrievalProperty);
		}
		set
		{
			SetValue(MinimumTimeBetweenInventoryRetrievalProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public bool PreventSpawnAnimations
	{
		get
		{
			return (bool)GetValue(PreventSpawnAnimationsProperty);
		}
		set
		{
			SetValue(PreventSpawnAnimationsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bAllowUnlimitedRespecs")]
	public bool AllowUnlimitedRespecs
	{
		get
		{
			return (bool)GetValue(AllowUnlimitedRespecsProperty);
		}
		set
		{
			SetValue(AllowUnlimitedRespecsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bAllowPlatformSaddleMultiFloors")]
	public bool AllowPlatformSaddleMultiFloors
	{
		get
		{
			return (bool)GetValue(AllowPlatformSaddleMultiFloorsProperty);
		}
		set
		{
			SetValue(AllowPlatformSaddleMultiFloorsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public float PlatformSaddleBuildAreaBoundsMultiplier
	{
		get
		{
			return (float)GetValue(PlatformSaddleBuildAreaBoundsMultiplierProperty);
		}
		set
		{
			SetValue(PlatformSaddleBuildAreaBoundsMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public int MaxGateFrameOnSaddles
	{
		get
		{
			return (int)GetValue(MaxGateFrameOnSaddlesProperty);
		}
		set
		{
			SetValue(MaxGateFrameOnSaddlesProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", WriteIfNotValue = 1f)]
	public float OxygenSwimSpeedStatMultiplier
	{
		get
		{
			return (float)GetValue(OxygenSwimSpeedStatMultiplierProperty);
		}
		set
		{
			SetValue(OxygenSwimSpeedStatMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", WriteIfNotValue = 1f)]
	public float SupplyCrateLootQualityMultiplier
	{
		get
		{
			return (float)GetValue(SupplyCrateLootQualityMultiplierProperty);
		}
		set
		{
			SetValue(SupplyCrateLootQualityMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", WriteIfNotValue = 1f)]
	public float FishingLootQualityMultiplier
	{
		get
		{
			return (float)GetValue(FishingLootQualityMultiplierProperty);
		}
		set
		{
			SetValue(FishingLootQualityMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", WriteIfNotValue = 1f)]
	public float UseCorpseLifeSpanMultiplier
	{
		get
		{
			return (float)GetValue(UseCorpseLifeSpanMultiplierProperty);
		}
		set
		{
			SetValue(UseCorpseLifeSpanMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", WriteIfNotValue = 4f)]
	public float GlobalPoweredBatteryDurabilityDecreasePerSecond
	{
		get
		{
			return (float)GetValue(GlobalPoweredBatteryDurabilityDecreasePerSecondProperty);
		}
		set
		{
			SetValue(GlobalPoweredBatteryDurabilityDecreasePerSecondProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public bool RandomSupplyCratePoints
	{
		get
		{
			return (bool)GetValue(RandomSupplyCratePointsProperty);
		}
		set
		{
			SetValue(RandomSupplyCratePointsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", WriteIfNotValue = 1f)]
	public float FuelConsumptionIntervalMultiplier
	{
		get
		{
			return (float)GetValue(FuelConsumptionIntervalMultiplierProperty);
		}
		set
		{
			SetValue(FuelConsumptionIntervalMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", WriteIfNotValue = 0)]
	public int LimitNonPlayerDroppedItemsRange
	{
		get
		{
			return (int)GetValue(LimitNonPlayerDroppedItemsRangeProperty);
		}
		set
		{
			SetValue(LimitNonPlayerDroppedItemsRangeProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", WriteIfNotValue = 0)]
	public int LimitNonPlayerDroppedItemsCount
	{
		get
		{
			return (int)GetValue(LimitNonPlayerDroppedItemsCountProperty);
		}
		set
		{
			SetValue(LimitNonPlayerDroppedItemsCountProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "EnableCryopodNerf")]
	public bool EnableCryopodNerf
	{
		get
		{
			return (bool)GetValue(EnableCryopodNerfProperty);
		}
		set
		{
			SetValue(EnableCryopodNerfProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "EnableCryopodNerf")]
	public float CryopodNerfDuration
	{
		get
		{
			return (float)GetValue(CryopodNerfDurationProperty);
		}
		set
		{
			SetValue(CryopodNerfDurationProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "CryopodNerfDamageMult", ConditionedOn = "EnableCryopodNerf")]
	public float CryopodNerfDamageMultiplier
	{
		get
		{
			return (float)GetValue(CryopodNerfDamageMultiplierProperty);
		}
		set
		{
			SetValue(CryopodNerfDamageMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "CryopodNerfIncomingDamageMultPercent", ConditionedOn = "EnableCryopodNerf")]
	public float CryopodNerfIncomingDamageMultiplierPercent
	{
		get
		{
			return (float)GetValue(CryopodNerfIncomingDamageMultiplierPercentProperty);
		}
		set
		{
			SetValue(CryopodNerfIncomingDamageMultiplierPercentProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bDisableGenesisMissions")]
	public bool DisableGenesisMissions
	{
		get
		{
			return (bool)GetValue(DisableGenesisMissionsProperty);
		}
		set
		{
			SetValue(DisableGenesisMissionsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public bool AllowTekSuitPowersInGenesis
	{
		get
		{
			return (bool)GetValue(AllowTekSuitPowersInGenesisProperty);
		}
		set
		{
			SetValue(AllowTekSuitPowersInGenesisProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bDisableDefaultMapItemSets")]
	public bool DisableDefaultMapItemSets
	{
		get
		{
			return (bool)GetValue(DisableDefaultMapItemSetsProperty);
		}
		set
		{
			SetValue(DisableDefaultMapItemSetsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bDisableWorldBuffs")]
	public bool DisableWorldBuffs
	{
		get
		{
			return (bool)GetValue(DisableWorldBuffsProperty);
		}
		set
		{
			SetValue(DisableWorldBuffsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bEnableWorldBuffScaling")]
	public bool EnableWorldBuffScaling
	{
		get
		{
			return (bool)GetValue(EnableWorldBuffScalingProperty);
		}
		set
		{
			SetValue(EnableWorldBuffScalingProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "", ConditionedOn = "EnableWorldBuffScaling")]
	public float WorldBuffScalingEfficacy
	{
		get
		{
			return (float)GetValue(WorldBuffScalingEfficacyProperty);
		}
		set
		{
			SetValue(WorldBuffScalingEfficacyProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "")]
	public float AdjustableMutagenSpawnDelayMultiplier
	{
		get
		{
			return (float)GetValue(AdjustableMutagenSpawnDelayMultiplierProperty);
		}
		set
		{
			SetValue(AdjustableMutagenSpawnDelayMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public bool EnableCryoSicknessPVE
	{
		get
		{
			return (bool)GetValue(EnableCryoSicknessPVEProperty);
		}
		set
		{
			SetValue(EnableCryoSicknessPVEProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "")]
	public int MaxHexagonsPerCharacter
	{
		get
		{
			return (int)GetValue(MaxHexagonsPerCharacterProperty);
		}
		set
		{
			SetValue(MaxHexagonsPerCharacterProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bDisableHexagonStore", ConditionedOn = "DisableHexagonStore")]
	public bool DisableHexagonStore
	{
		get
		{
			return (bool)GetValue(DisableHexagonStoreProperty);
		}
		set
		{
			SetValue(DisableHexagonStoreProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "bHexStoreAllowOnlyEngramTradeOption", ConditionedOn = "HexStoreAllowOnlyEngramTradeOption")]
	public bool HexStoreAllowOnlyEngramTradeOption
	{
		get
		{
			return (bool)GetValue(HexStoreAllowOnlyEngramTradeOptionProperty);
		}
		set
		{
			SetValue(HexStoreAllowOnlyEngramTradeOptionProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "BaseHexagonRewardMultiplier")]
	public float HexagonRewardMultiplier
	{
		get
		{
			return (float)GetValue(HexagonRewardMultiplierProperty);
		}
		set
		{
			SetValue(HexagonRewardMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "")]
	public float HexagonCostMultiplier
	{
		get
		{
			return (float)GetValue(HexagonCostMultiplierProperty);
		}
		set
		{
			SetValue(HexagonCostMultiplierProperty, value);
		}
	}

	public bool Ragnarok_EnableSettings
	{
		get
		{
			return (bool)GetValue(Ragnarok_EnableSettingsProperty);
		}
		set
		{
			SetValue(Ragnarok_EnableSettingsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_Ragnarok, ServerProfileCategory.Rules, "AllowMultipleTamedUnicorns", ConditionedOn = "Ragnarok_EnableSettings", ClearSectionIfEmpty = true)]
	public bool Ragnarok_AllowMultipleTamedUnicorns
	{
		get
		{
			return (bool)GetValue(Ragnarok_AllowMultipleTamedUnicornsProperty);
		}
		set
		{
			SetValue(Ragnarok_AllowMultipleTamedUnicornsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_Ragnarok, ServerProfileCategory.Rules, "UnicornSpawnInterval", ConditionedOn = "Ragnarok_EnableSettings", ClearSectionIfEmpty = true)]
	public int Ragnarok_UnicornSpawnInterval
	{
		get
		{
			return (int)GetValue(Ragnarok_UnicornSpawnIntervalProperty);
		}
		set
		{
			SetValue(Ragnarok_UnicornSpawnIntervalProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_Ragnarok, ServerProfileCategory.Rules, "EnableVolcano", ConditionedOn = "Ragnarok_EnableSettings", ClearSectionIfEmpty = true)]
	public bool Ragnarok_EnableVolcano
	{
		get
		{
			return (bool)GetValue(Ragnarok_EnableVolcanoProperty);
		}
		set
		{
			SetValue(Ragnarok_EnableVolcanoProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_Ragnarok, ServerProfileCategory.Rules, "VolcanoInterval", ConditionedOn = "Ragnarok_EnableSettings", ClearSectionIfEmpty = true)]
	public float Ragnarok_VolcanoInterval
	{
		get
		{
			return (float)GetValue(Ragnarok_VolcanoIntervalProperty);
		}
		set
		{
			SetValue(Ragnarok_VolcanoIntervalProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_Ragnarok, ServerProfileCategory.Rules, "VolcanoIntensity", ConditionedOn = "Ragnarok_EnableSettings", ClearSectionIfEmpty = true)]
	public float Ragnarok_VolcanoIntensity
	{
		get
		{
			return (float)GetValue(Ragnarok_VolcanoIntensityProperty);
		}
		set
		{
			SetValue(Ragnarok_VolcanoIntensityProperty, value);
		}
	}

	public bool Fjordur_EnableSettings
	{
		get
		{
			return (bool)GetValue(Fjordur_EnableSettingsProperty);
		}
		set
		{
			SetValue(Fjordur_EnableSettingsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Rules, "", ConditionedOn = "Fjordur_EnableSettings")]
	public bool UseFjordurTraversalBuff
	{
		get
		{
			return (bool)GetValue(UseFjordurTraversalBuffProperty);
		}
		set
		{
			SetValue(UseFjordurTraversalBuffProperty, value);
		}
	}

	public bool ClampItemStats
	{
		get
		{
			if (!ItemStatClamps_GenericQuality.HasValue && !ItemStatClamps_Armor.HasValue && !ItemStatClamps_MaxDurability.HasValue && !ItemStatClamps_WeaponDamagePercent.HasValue && !ItemStatClamps_WeaponClipAmmo.HasValue && !ItemStatClamps_HypothermalInsulation.HasValue && !ItemStatClamps_Weight.HasValue)
			{
				return ItemStatClamps_HyperthermalInsulation.HasValue;
			}
			return true;
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "ItemStatClamps[0]")]
	public NullableValue<int> ItemStatClamps_GenericQuality
	{
		get
		{
			return (NullableValue<int>)GetValue(ItemStatClamps_GenericQualityProperty);
		}
		set
		{
			SetValue(ItemStatClamps_GenericQualityProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "ItemStatClamps[1]")]
	public NullableValue<int> ItemStatClamps_Armor
	{
		get
		{
			return (NullableValue<int>)GetValue(ItemStatClamps_ArmorProperty);
		}
		set
		{
			SetValue(ItemStatClamps_ArmorProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "ItemStatClamps[2]")]
	public NullableValue<int> ItemStatClamps_MaxDurability
	{
		get
		{
			return (NullableValue<int>)GetValue(ItemStatClamps_MaxDurabilityProperty);
		}
		set
		{
			SetValue(ItemStatClamps_MaxDurabilityProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "ItemStatClamps[3]")]
	public NullableValue<int> ItemStatClamps_WeaponDamagePercent
	{
		get
		{
			return (NullableValue<int>)GetValue(ItemStatClamps_WeaponDamagePercentProperty);
		}
		set
		{
			SetValue(ItemStatClamps_WeaponDamagePercentProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "ItemStatClamps[4]")]
	public NullableValue<int> ItemStatClamps_WeaponClipAmmo
	{
		get
		{
			return (NullableValue<int>)GetValue(ItemStatClamps_WeaponClipAmmoProperty);
		}
		set
		{
			SetValue(ItemStatClamps_WeaponClipAmmoProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "ItemStatClamps[5]")]
	public NullableValue<int> ItemStatClamps_HypothermalInsulation
	{
		get
		{
			return (NullableValue<int>)GetValue(ItemStatClamps_HypothermalInsulationProperty);
		}
		set
		{
			SetValue(ItemStatClamps_HypothermalInsulationProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "ItemStatClamps[6]")]
	public NullableValue<int> ItemStatClamps_Weight
	{
		get
		{
			return (NullableValue<int>)GetValue(ItemStatClamps_WeightProperty);
		}
		set
		{
			SetValue(ItemStatClamps_WeightProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Rules, "ItemStatClamps[7]")]
	public NullableValue<int> ItemStatClamps_HyperthermalInsulation
	{
		get
		{
			return (NullableValue<int>)GetValue(ItemStatClamps_HyperthermalInsulationProperty);
		}
		set
		{
			SetValue(ItemStatClamps_HyperthermalInsulationProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.ChatAndNotifications, "globalVoiceChat")]
	public bool EnableGlobalVoiceChat
	{
		get
		{
			return (bool)GetValue(EnableGlobalVoiceChatProperty);
		}
		set
		{
			SetValue(EnableGlobalVoiceChatProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.ChatAndNotifications, "proximityChat")]
	public bool EnableProximityChat
	{
		get
		{
			return (bool)GetValue(EnableProximityChatProperty);
		}
		set
		{
			SetValue(EnableProximityChatProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.ChatAndNotifications, "alwaysNotifyPlayerLeft")]
	public bool EnablePlayerLeaveNotifications
	{
		get
		{
			return (bool)GetValue(EnablePlayerLeaveNotificationsProperty);
		}
		set
		{
			SetValue(EnablePlayerLeaveNotificationsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.ChatAndNotifications, "DontAlwaysNotifyPlayerJoined")]
	public bool EnablePlayerJoinedNotifications
	{
		get
		{
			return (bool)GetValue(EnablePlayerJoinedNotificationsProperty);
		}
		set
		{
			SetValue(EnablePlayerJoinedNotificationsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.HudAndVisuals, "ServerCrosshair")]
	public bool AllowCrosshair
	{
		get
		{
			return (bool)GetValue(AllowCrosshairProperty);
		}
		set
		{
			SetValue(AllowCrosshairProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.HudAndVisuals, "ServerForceNoHud", InvertBoolean = true)]
	public bool AllowHUD
	{
		get
		{
			return (bool)GetValue(AllowHUDProperty);
		}
		set
		{
			SetValue(AllowHUDProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.HudAndVisuals, "AllowThirdPersonPlayer")]
	public bool AllowThirdPersonView
	{
		get
		{
			return (bool)GetValue(AllowThirdPersonViewProperty);
		}
		set
		{
			SetValue(AllowThirdPersonViewProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.HudAndVisuals, "ShowMapPlayerLocation")]
	public bool AllowMapPlayerLocation
	{
		get
		{
			return (bool)GetValue(AllowMapPlayerLocationProperty);
		}
		set
		{
			SetValue(AllowMapPlayerLocationProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.HudAndVisuals, "EnablePVPGamma")]
	public bool AllowPVPGamma
	{
		get
		{
			return (bool)GetValue(AllowPVPGammaProperty);
		}
		set
		{
			SetValue(AllowPVPGammaProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.HudAndVisuals, "DisablePvEGamma", InvertBoolean = true)]
	public bool AllowPvEGamma
	{
		get
		{
			return (bool)GetValue(AllowPvEGammaProperty);
		}
		set
		{
			SetValue(AllowPvEGammaProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.HudAndVisuals, "")]
	public bool ShowFloatingDamageText
	{
		get
		{
			return (bool)GetValue(ShowFloatingDamageTextProperty);
		}
		set
		{
			SetValue(ShowFloatingDamageTextProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.HudAndVisuals, "")]
	public bool AllowHitMarkers
	{
		get
		{
			return (bool)GetValue(AllowHitMarkersProperty);
		}
		set
		{
			SetValue(AllowHitMarkersProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Players, "AllowFlyerCarryPVE")]
	public bool EnableFlyerCarry
	{
		get
		{
			return (bool)GetValue(EnableFlyerCarryProperty);
		}
		set
		{
			SetValue(EnableFlyerCarryProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Players, "", WriteIfNotValue = 1f)]
	public float XPMultiplier
	{
		get
		{
			return (float)GetValue(XPMultiplierProperty);
		}
		set
		{
			SetValue(XPMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Players, "", WriteIfNotValue = 1f)]
	public float PlayerDamageMultiplier
	{
		get
		{
			return (float)GetValue(PlayerDamageMultiplierProperty);
		}
		set
		{
			SetValue(PlayerDamageMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Players, "", WriteIfNotValue = 1f)]
	public float PlayerResistanceMultiplier
	{
		get
		{
			return (float)GetValue(PlayerResistanceMultiplierProperty);
		}
		set
		{
			SetValue(PlayerResistanceMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Players, "", WriteIfNotValue = 1f)]
	public float PlayerCharacterWaterDrainMultiplier
	{
		get
		{
			return (float)GetValue(PlayerCharacterWaterDrainMultiplierProperty);
		}
		set
		{
			SetValue(PlayerCharacterWaterDrainMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Players, "", WriteIfNotValue = 1f)]
	public float PlayerCharacterFoodDrainMultiplier
	{
		get
		{
			return (float)GetValue(PlayerCharacterFoodDrainMultiplierProperty);
		}
		set
		{
			SetValue(PlayerCharacterFoodDrainMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Players, "", WriteIfNotValue = 1f)]
	public float PlayerCharacterStaminaDrainMultiplier
	{
		get
		{
			return (float)GetValue(PlayerCharacterStaminaDrainMultiplierProperty);
		}
		set
		{
			SetValue(PlayerCharacterStaminaDrainMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Players, "", WriteIfNotValue = 1f)]
	public float PlayerCharacterHealthRecoveryMultiplier
	{
		get
		{
			return (float)GetValue(PlayerCharacterHealthRecoveryMultiplierProperty);
		}
		set
		{
			SetValue(PlayerCharacterHealthRecoveryMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Players, "", WriteIfNotValue = 1f)]
	public float PlayerHarvestingDamageMultiplier
	{
		get
		{
			return (float)GetValue(PlayerHarvestingDamageMultiplierProperty);
		}
		set
		{
			SetValue(PlayerHarvestingDamageMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Players, "", WriteIfNotValue = 1f)]
	public float CraftingSkillBonusMultiplier
	{
		get
		{
			return (float)GetValue(CraftingSkillBonusMultiplierProperty);
		}
		set
		{
			SetValue(CraftingSkillBonusMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Players, "", WriteIfNotValue = 1f)]
	public float MaxFallSpeedMultiplier
	{
		get
		{
			return (float)GetValue(MaxFallSpeedMultiplierProperty);
		}
		set
		{
			SetValue(MaxFallSpeedMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Players, "")]
	public StatsMultiplierFloatArray PlayerBaseStatMultipliers
	{
		get
		{
			return (StatsMultiplierFloatArray)GetValue(PlayerBaseStatMultipliersProperty);
		}
		set
		{
			SetValue(PlayerBaseStatMultipliersProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Players, "")]
	public StatsMultiplierFloatArray PerLevelStatsMultiplier_Player
	{
		get
		{
			return (StatsMultiplierFloatArray)GetValue(PerLevelStatsMultiplier_PlayerProperty);
		}
		set
		{
			SetValue(PerLevelStatsMultiplier_PlayerProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float DinoDamageMultiplier
	{
		get
		{
			return (float)GetValue(DinoDamageMultiplierProperty);
		}
		set
		{
			SetValue(DinoDamageMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float TamedDinoDamageMultiplier
	{
		get
		{
			return (float)GetValue(TamedDinoDamageMultiplierProperty);
		}
		set
		{
			SetValue(TamedDinoDamageMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float DinoResistanceMultiplier
	{
		get
		{
			return (float)GetValue(DinoResistanceMultiplierProperty);
		}
		set
		{
			SetValue(DinoResistanceMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float TamedDinoResistanceMultiplier
	{
		get
		{
			return (float)GetValue(TamedDinoResistanceMultiplierProperty);
		}
		set
		{
			SetValue(TamedDinoResistanceMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float DinoCharacterFoodDrainMultiplier
	{
		get
		{
			return (float)GetValue(DinoCharacterFoodDrainMultiplierProperty);
		}
		set
		{
			SetValue(DinoCharacterFoodDrainMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float DinoCharacterStaminaDrainMultiplier
	{
		get
		{
			return (float)GetValue(DinoCharacterStaminaDrainMultiplierProperty);
		}
		set
		{
			SetValue(DinoCharacterStaminaDrainMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float DinoCharacterHealthRecoveryMultiplier
	{
		get
		{
			return (float)GetValue(DinoCharacterHealthRecoveryMultiplierProperty);
		}
		set
		{
			SetValue(DinoCharacterHealthRecoveryMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 3f)]
	public float DinoHarvestingDamageMultiplier
	{
		get
		{
			return (float)GetValue(DinoHarvestingDamageMultiplierProperty);
		}
		set
		{
			SetValue(DinoHarvestingDamageMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float DinoTurretDamageMultiplier
	{
		get
		{
			return (float)GetValue(DinoTurretDamageMultiplierProperty);
		}
		set
		{
			SetValue(DinoTurretDamageMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "")]
	public bool AllowRaidDinoFeeding
	{
		get
		{
			return (bool)GetValue(AllowRaidDinoFeedingProperty);
		}
		set
		{
			SetValue(AllowRaidDinoFeedingProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float RaidDinoCharacterFoodDrainMultiplier
	{
		get
		{
			return (float)GetValue(RaidDinoCharacterFoodDrainMultiplierProperty);
		}
		set
		{
			SetValue(RaidDinoCharacterFoodDrainMultiplierProperty, value);
		}
	}

	[DataMember]
	public bool EnableAllowCaveFlyers
	{
		get
		{
			return (bool)GetValue(EnableAllowCaveFlyersProperty);
		}
		set
		{
			SetValue(EnableAllowCaveFlyersProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "", ConditionedOn = "AllowFlyingStaminaRecovery")]
	public bool AllowFlyingStaminaRecovery
	{
		get
		{
			return (bool)GetValue(AllowFlyingStaminaRecoveryProperty);
		}
		set
		{
			SetValue(AllowFlyingStaminaRecoveryProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "bAllowFlyerSpeedLeveling", ConditionedOn = "AllowFlyerSpeedLeveling")]
	public bool AllowFlyerSpeedLeveling
	{
		get
		{
			return (bool)GetValue(AllowFlyerSpeedLevelingProperty);
		}
		set
		{
			SetValue(AllowFlyerSpeedLevelingProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "", ConditionedOn = "PreventMateBoost")]
	public bool PreventMateBoost
	{
		get
		{
			return (bool)GetValue(PreventMateBoostProperty);
		}
		set
		{
			SetValue(PreventMateBoostProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "")]
	public bool DisableDinoDecayPvE
	{
		get
		{
			return (bool)GetValue(DisableDinoDecayPvEProperty);
		}
		set
		{
			SetValue(DisableDinoDecayPvEProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "PvPDinoDecay", InvertBoolean = true)]
	public bool DisableDinoDecayPvP
	{
		get
		{
			return (bool)GetValue(DisableDinoDecayPvPProperty);
		}
		set
		{
			SetValue(DisableDinoDecayPvPProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "")]
	public bool AutoDestroyDecayedDinos
	{
		get
		{
			return (bool)GetValue(AutoDestroyDecayedDinosProperty);
		}
		set
		{
			SetValue(AutoDestroyDecayedDinosProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "bUseDinoLevelUpAnimations")]
	public bool UseDinoLevelUpAnimations
	{
		get
		{
			return (bool)GetValue(UseDinoLevelUpAnimationsProperty);
		}
		set
		{
			SetValue(UseDinoLevelUpAnimationsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float PvEDinoDecayPeriodMultiplier
	{
		get
		{
			return (float)GetValue(PvEDinoDecayPeriodMultiplierProperty);
		}
		set
		{
			SetValue(PvEDinoDecayPeriodMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "", ConditionedOn = "AllowMultipleAttachedC4")]
	public bool AllowMultipleAttachedC4
	{
		get
		{
			return (bool)GetValue(AllowMultipleAttachedC4Property);
		}
		set
		{
			SetValue(AllowMultipleAttachedC4Property, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "bAllowUnclaimDinos")]
	public bool AllowUnclaimDinos
	{
		get
		{
			return (bool)GetValue(AllowUnclaimDinosProperty);
		}
		set
		{
			SetValue(AllowUnclaimDinosProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "bDisableDinoRiding", ConditionedOn = "DisableDinoRiding")]
	public bool DisableDinoRiding
	{
		get
		{
			return (bool)GetValue(DisableDinoRidingProperty);
		}
		set
		{
			SetValue(DisableDinoRidingProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "bDisableDinoTaming", ConditionedOn = "DisableDinoTaming")]
	public bool DisableDinoTaming
	{
		get
		{
			return (bool)GetValue(DisableDinoTamingProperty);
		}
		set
		{
			SetValue(DisableDinoTamingProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "bDisableDinoBreeding", ConditionedOn = "DisableDinoBreeding")]
	public bool DisableDinoBreeding
	{
		get
		{
			return (bool)GetValue(DisableDinoBreedingProperty);
		}
		set
		{
			SetValue(DisableDinoBreedingProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "")]
	public int MaxTamedDinos
	{
		get
		{
			return (int)GetValue(MaxTamedDinosProperty);
		}
		set
		{
			SetValue(MaxTamedDinosProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "")]
	public float MaxPersonalTamedDinos
	{
		get
		{
			return (float)GetValue(MaxPersonalTamedDinosProperty);
		}
		set
		{
			SetValue(MaxPersonalTamedDinosProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "")]
	public int PersonalTamedDinosSaddleStructureCost
	{
		get
		{
			return (int)GetValue(PersonalTamedDinosSaddleStructureCostProperty);
		}
		set
		{
			SetValue(PersonalTamedDinosSaddleStructureCostProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "bUseTameLimitForStructuresOnly", ConditionedOn = "UseTameLimitForStructuresOnly")]
	public bool UseTameLimitForStructuresOnly
	{
		get
		{
			return (bool)GetValue(UseTameLimitForStructuresOnlyProperty);
		}
		set
		{
			SetValue(UseTameLimitForStructuresOnlyProperty, value);
		}
	}

	public bool EnableForceCanRideFliers
	{
		get
		{
			return (bool)GetValue(EnableForceCanRideFliersProperty);
		}
		set
		{
			SetValue(EnableForceCanRideFliersProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "bForceCanRideFliers", ConditionedOn = "EnableForceCanRideFliers")]
	public bool ForceCanRideFliers
	{
		get
		{
			return (bool)GetValue(ForceCanRideFliersProperty);
		}
		set
		{
			SetValue(ForceCanRideFliersProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float MatingIntervalMultiplier
	{
		get
		{
			return (float)GetValue(MatingIntervalMultiplierProperty);
		}
		set
		{
			SetValue(MatingIntervalMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float MatingSpeedMultiplier
	{
		get
		{
			return (float)GetValue(MatingSpeedMultiplierProperty);
		}
		set
		{
			SetValue(MatingSpeedMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float EggHatchSpeedMultiplier
	{
		get
		{
			return (float)GetValue(EggHatchSpeedMultiplierProperty);
		}
		set
		{
			SetValue(EggHatchSpeedMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float BabyMatureSpeedMultiplier
	{
		get
		{
			return (float)GetValue(BabyMatureSpeedMultiplierProperty);
		}
		set
		{
			SetValue(BabyMatureSpeedMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float BabyFoodConsumptionSpeedMultiplier
	{
		get
		{
			return (float)GetValue(BabyFoodConsumptionSpeedMultiplierProperty);
		}
		set
		{
			SetValue(BabyFoodConsumptionSpeedMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "")]
	public bool DisableImprintDinoBuff
	{
		get
		{
			return (bool)GetValue(DisableImprintDinoBuffProperty);
		}
		set
		{
			SetValue(DisableImprintDinoBuffProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Dinos, "")]
	public bool AllowAnyoneBabyImprintCuddle
	{
		get
		{
			return (bool)GetValue(AllowAnyoneBabyImprintCuddleProperty);
		}
		set
		{
			SetValue(AllowAnyoneBabyImprintCuddleProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float BabyImprintingStatScaleMultiplier
	{
		get
		{
			return (float)GetValue(BabyImprintingStatScaleMultiplierProperty);
		}
		set
		{
			SetValue(BabyImprintingStatScaleMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float BabyImprintAmountMultiplier
	{
		get
		{
			return (float)GetValue(BabyImprintAmountMultiplierProperty);
		}
		set
		{
			SetValue(BabyImprintAmountMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float BabyCuddleIntervalMultiplier
	{
		get
		{
			return (float)GetValue(BabyCuddleIntervalMultiplierProperty);
		}
		set
		{
			SetValue(BabyCuddleIntervalMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float BabyCuddleGracePeriodMultiplier
	{
		get
		{
			return (float)GetValue(BabyCuddleGracePeriodMultiplierProperty);
		}
		set
		{
			SetValue(BabyCuddleGracePeriodMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float BabyCuddleLoseImprintQualitySpeedMultiplier
	{
		get
		{
			return (float)GetValue(BabyCuddleLoseImprintQualitySpeedMultiplierProperty);
		}
		set
		{
			SetValue(BabyCuddleLoseImprintQualitySpeedMultiplierProperty, value);
		}
	}

	[DataMember]
	public NullableValue<int> Imprintlimit
	{
		get
		{
			return (NullableValue<int>)GetValue(ImprintlimitProperty);
		}
		set
		{
			SetValue(ImprintlimitProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float WildDinoCharacterFoodDrainMultiplier
	{
		get
		{
			return (float)GetValue(WildDinoCharacterFoodDrainMultiplierProperty);
		}
		set
		{
			SetValue(WildDinoCharacterFoodDrainMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float TamedDinoCharacterFoodDrainMultiplier
	{
		get
		{
			return (float)GetValue(TamedDinoCharacterFoodDrainMultiplierProperty);
		}
		set
		{
			SetValue(TamedDinoCharacterFoodDrainMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float WildDinoTorporDrainMultiplier
	{
		get
		{
			return (float)GetValue(WildDinoTorporDrainMultiplierProperty);
		}
		set
		{
			SetValue(WildDinoTorporDrainMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float TamedDinoTorporDrainMultiplier
	{
		get
		{
			return (float)GetValue(TamedDinoTorporDrainMultiplierProperty);
		}
		set
		{
			SetValue(TamedDinoTorporDrainMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "", WriteIfNotValue = 1f)]
	public float PassiveTameIntervalMultiplier
	{
		get
		{
			return (float)GetValue(PassiveTameIntervalMultiplierProperty);
		}
		set
		{
			SetValue(PassiveTameIntervalMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "")]
	public StatsMultiplierFloatArray PerLevelStatsMultiplier_DinoWild
	{
		get
		{
			return (StatsMultiplierFloatArray)GetValue(PerLevelStatsMultiplier_DinoWildProperty);
		}
		set
		{
			SetValue(PerLevelStatsMultiplier_DinoWildProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "")]
	public StatsMultiplierFloatArray PerLevelStatsMultiplier_DinoTamed
	{
		get
		{
			return (StatsMultiplierFloatArray)GetValue(PerLevelStatsMultiplier_DinoTamedProperty);
		}
		set
		{
			SetValue(PerLevelStatsMultiplier_DinoTamedProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "")]
	public StatsMultiplierFloatArray PerLevelStatsMultiplier_DinoTamed_Add
	{
		get
		{
			return (StatsMultiplierFloatArray)GetValue(PerLevelStatsMultiplier_DinoTamed_AddProperty);
		}
		set
		{
			SetValue(PerLevelStatsMultiplier_DinoTamed_AddProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "")]
	public StatsMultiplierFloatArray PerLevelStatsMultiplier_DinoTamed_Affinity
	{
		get
		{
			return (StatsMultiplierFloatArray)GetValue(PerLevelStatsMultiplier_DinoTamed_AffinityProperty);
		}
		set
		{
			SetValue(PerLevelStatsMultiplier_DinoTamed_AffinityProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "")]
	public StatsMultiplierIntegerArray MutagenLevelBoost
	{
		get
		{
			return (StatsMultiplierIntegerArray)GetValue(MutagenLevelBoostProperty);
		}
		set
		{
			SetValue(MutagenLevelBoostProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "")]
	public StatsMultiplierIntegerArray MutagenLevelBoost_Bred
	{
		get
		{
			return (StatsMultiplierIntegerArray)GetValue(MutagenLevelBoost_BredProperty);
		}
		set
		{
			SetValue(MutagenLevelBoost_BredProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "")]
	public AggregateIniValueList<DinoSpawn> DinoSpawnWeightMultipliers
	{
		get
		{
			return (AggregateIniValueList<DinoSpawn>)GetValue(DinoSpawnsProperty);
		}
		set
		{
			SetValue(DinoSpawnsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "")]
	public AggregateIniValueList<ClassMultiplier> TamedDinoClassDamageMultipliers
	{
		get
		{
			return (AggregateIniValueList<ClassMultiplier>)GetValue(TamedDinoClassDamageMultipliersProperty);
		}
		set
		{
			SetValue(TamedDinoClassDamageMultipliersProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "")]
	public AggregateIniValueList<ClassMultiplier> TamedDinoClassResistanceMultipliers
	{
		get
		{
			return (AggregateIniValueList<ClassMultiplier>)GetValue(TamedDinoClassResistanceMultipliersProperty);
		}
		set
		{
			SetValue(TamedDinoClassResistanceMultipliersProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "")]
	public AggregateIniValueList<ClassMultiplier> DinoClassDamageMultipliers
	{
		get
		{
			return (AggregateIniValueList<ClassMultiplier>)GetValue(DinoClassDamageMultipliersProperty);
		}
		set
		{
			SetValue(DinoClassDamageMultipliersProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "")]
	public AggregateIniValueList<ClassMultiplier> DinoClassResistanceMultipliers
	{
		get
		{
			return (AggregateIniValueList<ClassMultiplier>)GetValue(DinoClassResistanceMultipliersProperty);
		}
		set
		{
			SetValue(DinoClassResistanceMultipliersProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "")]
	public AggregateIniValueList<NPCReplacement> NPCReplacements
	{
		get
		{
			return (AggregateIniValueList<NPCReplacement>)GetValue(NPCReplacementsProperty);
		}
		set
		{
			SetValue(NPCReplacementsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "")]
	public StringIniValueList PreventDinoTameClassNames
	{
		get
		{
			return (StringIniValueList)GetValue(PreventDinoTameClassNamesProperty);
		}
		set
		{
			SetValue(PreventDinoTameClassNamesProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Dinos, "")]
	public StringIniValueList PreventBreedingForClassNames
	{
		get
		{
			return (StringIniValueList)GetValue(PreventBreedingForClassNamesProperty);
		}
		set
		{
			SetValue(PreventBreedingForClassNamesProperty, value);
		}
	}

	public DinoSettingsList DinoSettings
	{
		get
		{
			return (DinoSettingsList)GetValue(DinoSettingsProperty);
		}
		set
		{
			SetValue(DinoSettingsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float DinoCountMultiplier
	{
		get
		{
			return (float)GetValue(DinoCountMultiplierProperty);
		}
		set
		{
			SetValue(DinoCountMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float TamingSpeedMultiplier
	{
		get
		{
			return (float)GetValue(TamingSpeedMultiplierProperty);
		}
		set
		{
			SetValue(TamingSpeedMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float HarvestAmountMultiplier
	{
		get
		{
			return (float)GetValue(HarvestAmountMultiplierProperty);
		}
		set
		{
			SetValue(HarvestAmountMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float ResourcesRespawnPeriodMultiplier
	{
		get
		{
			return (float)GetValue(ResourcesRespawnPeriodMultiplierProperty);
		}
		set
		{
			SetValue(ResourcesRespawnPeriodMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float ResourceNoReplenishRadiusPlayers
	{
		get
		{
			return (float)GetValue(ResourceNoReplenishRadiusPlayersProperty);
		}
		set
		{
			SetValue(ResourceNoReplenishRadiusPlayersProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float ResourceNoReplenishRadiusStructures
	{
		get
		{
			return (float)GetValue(ResourceNoReplenishRadiusStructuresProperty);
		}
		set
		{
			SetValue(ResourceNoReplenishRadiusStructuresProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float HarvestHealthMultiplier
	{
		get
		{
			return (float)GetValue(HarvestHealthMultiplierProperty);
		}
		set
		{
			SetValue(HarvestHealthMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Environment, "")]
	public bool UseOptimizedHarvestingHealth
	{
		get
		{
			return (bool)GetValue(UseOptimizedHarvestingHealthProperty);
		}
		set
		{
			SetValue(UseOptimizedHarvestingHealthProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Environment, "")]
	public bool ClampResourceHarvestDamage
	{
		get
		{
			return (bool)GetValue(ClampResourceHarvestDamageProperty);
		}
		set
		{
			SetValue(ClampResourceHarvestDamageProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Environment, "")]
	public bool ClampItemSpoilingTimes
	{
		get
		{
			return (bool)GetValue(ClampItemSpoilingTimesProperty);
		}
		set
		{
			SetValue(ClampItemSpoilingTimesProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float BaseTemperatureMultiplier
	{
		get
		{
			return (float)GetValue(BaseTemperatureMultiplierProperty);
		}
		set
		{
			SetValue(BaseTemperatureMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float DayCycleSpeedScale
	{
		get
		{
			return (float)GetValue(DayCycleSpeedScaleProperty);
		}
		set
		{
			SetValue(DayCycleSpeedScaleProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float DayTimeSpeedScale
	{
		get
		{
			return (float)GetValue(DayTimeSpeedScaleProperty);
		}
		set
		{
			SetValue(DayTimeSpeedScaleProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float NightTimeSpeedScale
	{
		get
		{
			return (float)GetValue(NightTimeSpeedScaleProperty);
		}
		set
		{
			SetValue(NightTimeSpeedScaleProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Environment, "", ConditionedOn = "DisableWeatherFog")]
	public bool DisableWeatherFog
	{
		get
		{
			return (bool)GetValue(DisableWeatherFogProperty);
		}
		set
		{
			SetValue(DisableWeatherFogProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float GlobalSpoilingTimeMultiplier
	{
		get
		{
			return (float)GetValue(GlobalSpoilingTimeMultiplierProperty);
		}
		set
		{
			SetValue(GlobalSpoilingTimeMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float GlobalItemDecompositionTimeMultiplier
	{
		get
		{
			return (float)GetValue(GlobalItemDecompositionTimeMultiplierProperty);
		}
		set
		{
			SetValue(GlobalItemDecompositionTimeMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float GlobalCorpseDecompositionTimeMultiplier
	{
		get
		{
			return (float)GetValue(GlobalCorpseDecompositionTimeMultiplierProperty);
		}
		set
		{
			SetValue(GlobalCorpseDecompositionTimeMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float CropDecaySpeedMultiplier
	{
		get
		{
			return (float)GetValue(CropDecaySpeedMultiplierProperty);
		}
		set
		{
			SetValue(CropDecaySpeedMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float CropGrowthSpeedMultiplier
	{
		get
		{
			return (float)GetValue(CropGrowthSpeedMultiplierProperty);
		}
		set
		{
			SetValue(CropGrowthSpeedMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float LayEggIntervalMultiplier
	{
		get
		{
			return (float)GetValue(LayEggIntervalMultiplierProperty);
		}
		set
		{
			SetValue(LayEggIntervalMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float PoopIntervalMultiplier
	{
		get
		{
			return (float)GetValue(PoopIntervalMultiplierProperty);
		}
		set
		{
			SetValue(PoopIntervalMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float HairGrowthSpeedMultiplier
	{
		get
		{
			return (float)GetValue(HairGrowthSpeedMultiplierProperty);
		}
		set
		{
			SetValue(HairGrowthSpeedMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float CraftXPMultiplier
	{
		get
		{
			return (float)GetValue(CraftXPMultiplierProperty);
		}
		set
		{
			SetValue(CraftXPMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float GenericXPMultiplier
	{
		get
		{
			return (float)GetValue(GenericXPMultiplierProperty);
		}
		set
		{
			SetValue(GenericXPMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float HarvestXPMultiplier
	{
		get
		{
			return (float)GetValue(HarvestXPMultiplierProperty);
		}
		set
		{
			SetValue(HarvestXPMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float KillXPMultiplier
	{
		get
		{
			return (float)GetValue(KillXPMultiplierProperty);
		}
		set
		{
			SetValue(KillXPMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "", WriteIfNotValue = 1f)]
	public float SpecialXPMultiplier
	{
		get
		{
			return (float)GetValue(SpecialXPMultiplierProperty);
		}
		set
		{
			SetValue(SpecialXPMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Environment, "")]
	public ResourceClassMultiplierList HarvestResourceItemAmountClassMultipliers
	{
		get
		{
			return (ResourceClassMultiplierList)GetValue(HarvestResourceItemAmountClassMultipliersProperty);
		}
		set
		{
			SetValue(HarvestResourceItemAmountClassMultipliersProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "", WriteIfNotValue = 1f)]
	public float StructureResistanceMultiplier
	{
		get
		{
			return (float)GetValue(StructureResistanceMultiplierProperty);
		}
		set
		{
			SetValue(StructureResistanceMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "", WriteIfNotValue = 1f)]
	public float StructureDamageMultiplier
	{
		get
		{
			return (float)GetValue(StructureDamageMultiplierProperty);
		}
		set
		{
			SetValue(StructureDamageMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Structures, "")]
	public int StructureDamageRepairCooldown
	{
		get
		{
			return (int)GetValue(StructureDamageRepairCooldownProperty);
		}
		set
		{
			SetValue(StructureDamageRepairCooldownProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "")]
	public bool PvPStructureDecay
	{
		get
		{
			return (bool)GetValue(PvPStructureDecayProperty);
		}
		set
		{
			SetValue(PvPStructureDecayProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Structures, "")]
	public float PvPZoneStructureDamageMultiplier
	{
		get
		{
			return (float)GetValue(PvPZoneStructureDamageMultiplierProperty);
		}
		set
		{
			SetValue(PvPZoneStructureDamageMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "TheMaxStructuresInRange")]
	public int MaxStructuresInRange
	{
		get
		{
			return (int)GetValue(MaxStructuresInRangeProperty);
		}
		set
		{
			SetValue(MaxStructuresInRangeProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "", WriteIfNotValue = 1f)]
	public float PerPlatformMaxStructuresMultiplier
	{
		get
		{
			return (float)GetValue(PerPlatformMaxStructuresMultiplierProperty);
		}
		set
		{
			SetValue(PerPlatformMaxStructuresMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "", WriteIfNotValue = 0)]
	public int MaxPlatformSaddleStructureLimit
	{
		get
		{
			return (int)GetValue(MaxPlatformSaddleStructureLimitProperty);
		}
		set
		{
			SetValue(MaxPlatformSaddleStructureLimitProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "", ConditionedOn = "OverrideStructurePlatformPrevention")]
	public bool OverrideStructurePlatformPrevention
	{
		get
		{
			return (bool)GetValue(OverrideStructurePlatformPreventionProperty);
		}
		set
		{
			SetValue(OverrideStructurePlatformPreventionProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Structures, "bFlyerPlatformAllowUnalignedDinoBasing", ConditionedOn = "FlyerPlatformAllowUnalignedDinoBasing")]
	public bool FlyerPlatformAllowUnalignedDinoBasing
	{
		get
		{
			return (bool)GetValue(FlyerPlatformAllowUnalignedDinoBasingProperty);
		}
		set
		{
			SetValue(FlyerPlatformAllowUnalignedDinoBasingProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "", ConditionedOn = "PvEAllowStructuresAtSupplyDrops")]
	public bool PvEAllowStructuresAtSupplyDrops
	{
		get
		{
			return (bool)GetValue(PvEAllowStructuresAtSupplyDropsProperty);
		}
		set
		{
			SetValue(PvEAllowStructuresAtSupplyDropsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "DisableStructureDecayPVE", InvertBoolean = true)]
	public bool EnableStructureDecayPvE
	{
		get
		{
			return (bool)GetValue(EnableStructureDecayPvEProperty);
		}
		set
		{
			SetValue(EnableStructureDecayPvEProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "", ConditionedOn = "EnableStructureDecayPvE")]
	public float PvEStructureDecayPeriodMultiplier
	{
		get
		{
			return (float)GetValue(PvEStructureDecayPeriodMultiplierProperty);
		}
		set
		{
			SetValue(PvEStructureDecayPeriodMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "", WriteIfNotValue = 0f)]
	public float AutoDestroyOldStructuresMultiplier
	{
		get
		{
			return (float)GetValue(AutoDestroyOldStructuresMultiplierProperty);
		}
		set
		{
			SetValue(AutoDestroyOldStructuresMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "")]
	public bool ForceAllStructureLocking
	{
		get
		{
			return (bool)GetValue(ForceAllStructureLockingProperty);
		}
		set
		{
			SetValue(ForceAllStructureLockingProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Structures, "bPassiveDefensesDamageRiderlessDinos")]
	public bool PassiveDefensesDamageRiderlessDinos
	{
		get
		{
			return (bool)GetValue(PassiveDefensesDamageRiderlessDinosProperty);
		}
		set
		{
			SetValue(PassiveDefensesDamageRiderlessDinosProperty, value);
		}
	}

	[DataMember]
	public bool EnableAutoDestroyStructures
	{
		get
		{
			return (bool)GetValue(EnableAutoDestroyStructuresProperty);
		}
		set
		{
			SetValue(EnableAutoDestroyStructuresProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "")]
	public bool OnlyAutoDestroyCoreStructures
	{
		get
		{
			return (bool)GetValue(OnlyAutoDestroyCoreStructuresProperty);
		}
		set
		{
			SetValue(OnlyAutoDestroyCoreStructuresProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "")]
	public bool OnlyDecayUnsnappedCoreStructures
	{
		get
		{
			return (bool)GetValue(OnlyDecayUnsnappedCoreStructuresProperty);
		}
		set
		{
			SetValue(OnlyDecayUnsnappedCoreStructuresProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "")]
	public bool FastDecayUnsnappedCoreStructures
	{
		get
		{
			return (bool)GetValue(FastDecayUnsnappedCoreStructuresProperty);
		}
		set
		{
			SetValue(FastDecayUnsnappedCoreStructuresProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "")]
	public bool DestroyUnconnectedWaterPipes
	{
		get
		{
			return (bool)GetValue(DestroyUnconnectedWaterPipesProperty);
		}
		set
		{
			SetValue(DestroyUnconnectedWaterPipesProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Structures, "bDisableStructurePlacementCollision")]
	public bool DisableStructurePlacementCollision
	{
		get
		{
			return (bool)GetValue(DisableStructurePlacementCollisionProperty);
		}
		set
		{
			SetValue(DisableStructurePlacementCollisionProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "")]
	public bool IgnoreLimitMaxStructuresInRangeTypeFlag
	{
		get
		{
			return (bool)GetValue(IgnoreLimitMaxStructuresInRangeTypeFlagProperty);
		}
		set
		{
			SetValue(IgnoreLimitMaxStructuresInRangeTypeFlagProperty, value);
		}
	}

	public bool EnableFastDecayInterval
	{
		get
		{
			return (bool)GetValue(EnableFastDecayIntervalProperty);
		}
		set
		{
			SetValue(EnableFastDecayIntervalProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Structures, "", ConditionedOn = "EnableFastDecayInterval")]
	public int FastDecayInterval
	{
		get
		{
			return (int)GetValue(FastDecayIntervalProperty);
		}
		set
		{
			SetValue(FastDecayIntervalProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Structures, "bLimitTurretsInRange")]
	public bool LimitTurretsInRange
	{
		get
		{
			return (bool)GetValue(LimitTurretsInRangeProperty);
		}
		set
		{
			SetValue(LimitTurretsInRangeProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Structures, "", ConditionedOn = "LimitTurretsInRange")]
	public int LimitTurretsRange
	{
		get
		{
			return (int)GetValue(LimitTurretsRangeProperty);
		}
		set
		{
			SetValue(LimitTurretsRangeProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Structures, "", ConditionedOn = "LimitTurretsInRange")]
	public int LimitTurretsNum
	{
		get
		{
			return (int)GetValue(LimitTurretsNumProperty);
		}
		set
		{
			SetValue(LimitTurretsNumProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Structures, "bHardLimitTurretsInRange")]
	public bool HardLimitTurretsInRange
	{
		get
		{
			return (bool)GetValue(HardLimitTurretsInRangeProperty);
		}
		set
		{
			SetValue(HardLimitTurretsInRangeProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "")]
	public bool AlwaysAllowStructurePickup
	{
		get
		{
			return (bool)GetValue(AlwaysAllowStructurePickupProperty);
		}
		set
		{
			SetValue(AlwaysAllowStructurePickupProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "")]
	public float StructurePickupTimeAfterPlacement
	{
		get
		{
			return (float)GetValue(StructurePickupTimeAfterPlacementProperty);
		}
		set
		{
			SetValue(StructurePickupTimeAfterPlacementProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "")]
	public float StructurePickupHoldDuration
	{
		get
		{
			return (float)GetValue(StructurePickupHoldDurationProperty);
		}
		set
		{
			SetValue(StructurePickupHoldDurationProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.Structures, "")]
	public bool AllowIntegratedSPlusStructures
	{
		get
		{
			return (bool)GetValue(AllowIntegratedSPlusStructuresProperty);
		}
		set
		{
			SetValue(AllowIntegratedSPlusStructuresProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Structures, "bIgnoreStructuresPreventionVolumes")]
	public bool IgnoreStructuresPreventionVolumes
	{
		get
		{
			return (bool)GetValue(IgnoreStructuresPreventionVolumesProperty);
		}
		set
		{
			SetValue(IgnoreStructuresPreventionVolumesProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Structures, "bGenesisUseStructuresPreventionVolumes")]
	public bool GenesisUseStructuresPreventionVolumes
	{
		get
		{
			return (bool)GetValue(GenesisUseStructuresPreventionVolumesProperty);
		}
		set
		{
			SetValue(GenesisUseStructuresPreventionVolumesProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Engrams, "bAutoUnlockAllEngrams", ConditionedOn = "AutoUnlockAllEngrams")]
	public bool AutoUnlockAllEngrams
	{
		get
		{
			return (bool)GetValue(AutoUnlockAllEngramsProperty);
		}
		set
		{
			SetValue(AutoUnlockAllEngramsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Engrams, "bOnlyAllowSpecifiedEngrams", ConditionedOn = "OnlyAllowSpecifiedEngrams")]
	public bool OnlyAllowSpecifiedEngrams
	{
		get
		{
			return (bool)GetValue(OnlyAllowSpecifiedEngramsProperty);
		}
		set
		{
			SetValue(OnlyAllowSpecifiedEngramsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Engrams, "")]
	public EngramEntryList OverrideNamedEngramEntries
	{
		get
		{
			return (EngramEntryList)GetValue(OverrideNamedEngramEntriesProperty);
		}
		set
		{
			SetValue(OverrideNamedEngramEntriesProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.Engrams, "")]
	public EngramAutoUnlockList EngramEntryAutoUnlocks
	{
		get
		{
			return (EngramAutoUnlockList)GetValue(EngramEntryAutoUnlocksProperty);
		}
		set
		{
			SetValue(EngramEntryAutoUnlocksProperty, value);
		}
	}

	public EngramSettingsList EngramSettings
	{
		get
		{
			return (EngramSettingsList)GetValue(EngramSettingsProperty);
		}
		set
		{
			SetValue(EngramSettingsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.CraftingOverrides, "")]
	public CraftingOverrideList ConfigOverrideItemCraftingCosts
	{
		get
		{
			return (CraftingOverrideList)GetValue(ConfigOverrideItemCraftingCostsProperty);
		}
		set
		{
			SetValue(ConfigOverrideItemCraftingCostsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.CustomLevels, "")]
	public NullableValue<long> OverrideMaxExperiencePointsPlayer
	{
		get
		{
			return (NullableValue<long>)GetValue(OverrideMaxExperiencePointsPlayerProperty);
		}
		set
		{
			SetValue(OverrideMaxExperiencePointsPlayerProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.CustomLevels, "")]
	public NullableValue<long> OverrideMaxExperiencePointsDino
	{
		get
		{
			return (NullableValue<long>)GetValue(OverrideMaxExperiencePointsDinoProperty);
		}
		set
		{
			SetValue(OverrideMaxExperiencePointsDinoProperty, value);
		}
	}

	public bool EnableLevelProgressions
	{
		get
		{
			return (bool)GetValue(EnableLevelProgressionsProperty);
		}
		set
		{
			SetValue(EnableLevelProgressionsProperty, value);
		}
	}

	public LevelList PlayerLevels
	{
		get
		{
			return (LevelList)GetValue(PlayerLevelsProperty);
		}
		set
		{
			SetValue(PlayerLevelsProperty, value);
		}
	}

	public bool EnableDinoLevelProgressions
	{
		get
		{
			return (bool)GetValue(EnableDinoLevelProgressionsProperty);
		}
		set
		{
			SetValue(EnableDinoLevelProgressionsProperty, value);
		}
	}

	public LevelList DinoLevels
	{
		get
		{
			return (LevelList)GetValue(DinoLevelsProperty);
		}
		set
		{
			SetValue(DinoLevelsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.Custom, ServerProfileCategory.CustomGameUserSettings, "", IsCustom = true)]
	public CustomList CustomGameUserSettings
	{
		get
		{
			return (CustomList)GetValue(CustomGameUserSettingsProperty);
		}
		set
		{
			SetValue(CustomGameUserSettingsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Custom, ServerProfileCategory.CustomGameSettings, "", IsCustom = true)]
	public CustomList CustomGameSettings
	{
		get
		{
			return (CustomList)GetValue(CustomGameSettingsProperty);
		}
		set
		{
			SetValue(CustomGameSettingsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Engine, IniSections.Custom, ServerProfileCategory.CustomEngineSettings, "", IsCustom = true)]
	public CustomList CustomEngineSettings
	{
		get
		{
			return (CustomList)GetValue(CustomEngineSettingsProperty);
		}
		set
		{
			SetValue(CustomEngineSettingsProperty, value);
		}
	}

	[DataMember]
	public PlayerUserList ServerFilesAdmins
	{
		get
		{
			return (PlayerUserList)GetValue(ServerFilesAdminsProperty);
		}
		set
		{
			SetValue(ServerFilesAdminsProperty, value);
		}
	}

	[DataMember]
	public bool EnableExclusiveJoin
	{
		get
		{
			return (bool)GetValue(EnableExclusiveJoinProperty);
		}
		set
		{
			SetValue(EnableExclusiveJoinProperty, value);
		}
	}

	[DataMember]
	public PlayerUserList ServerFilesExclusive
	{
		get
		{
			return (PlayerUserList)GetValue(ServerFilesExclusiveProperty);
		}
		set
		{
			SetValue(ServerFilesExclusiveProperty, value);
		}
	}

	[DataMember]
	public PlayerUserList ServerFilesWhitelisted
	{
		get
		{
			return (PlayerUserList)GetValue(ServerFilesWhitelistedProperty);
		}
		set
		{
			SetValue(ServerFilesWhitelistedProperty, value);
		}
	}

	[DataMember]
	public bool PGM_Enabled
	{
		get
		{
			return (bool)GetValue(PGM_EnabledProperty);
		}
		set
		{
			SetValue(PGM_EnabledProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.PGM, "PGMapName", ConditionedOn = "PGM_Enabled")]
	public string PGM_Name
	{
		get
		{
			return (string)GetValue(PGM_NameProperty);
		}
		set
		{
			SetValue(PGM_NameProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.PGM, "PGTerrainPropertiesString", ConditionedOn = "PGM_Enabled")]
	public PGMTerrain PGM_Terrain
	{
		get
		{
			return (PGMTerrain)GetValue(PGM_TerrainProperty);
		}
		set
		{
			SetValue(PGM_TerrainProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.MapSpawnerOverrides, "")]
	public NPCSpawnContainerList<NPCSpawnContainer> ConfigAddNPCSpawnEntriesContainer
	{
		get
		{
			return (NPCSpawnContainerList<NPCSpawnContainer>)GetValue(ConfigAddNPCSpawnEntriesContainerProperty);
		}
		set
		{
			SetValue(ConfigAddNPCSpawnEntriesContainerProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.MapSpawnerOverrides, "")]
	public NPCSpawnContainerList<NPCSpawnContainer> ConfigSubtractNPCSpawnEntriesContainer
	{
		get
		{
			return (NPCSpawnContainerList<NPCSpawnContainer>)GetValue(ConfigSubtractNPCSpawnEntriesContainerProperty);
		}
		set
		{
			SetValue(ConfigSubtractNPCSpawnEntriesContainerProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.MapSpawnerOverrides, "")]
	public NPCSpawnContainerList<NPCSpawnContainer> ConfigOverrideNPCSpawnEntriesContainer
	{
		get
		{
			return (NPCSpawnContainerList<NPCSpawnContainer>)GetValue(ConfigOverrideNPCSpawnEntriesContainerProperty);
		}
		set
		{
			SetValue(ConfigOverrideNPCSpawnEntriesContainerProperty, value);
		}
	}

	public NPCSpawnSettingsList NPCSpawnSettings
	{
		get
		{
			return (NPCSpawnSettingsList)GetValue(NPCSpawnSettingsProperty);
		}
		set
		{
			SetValue(NPCSpawnSettingsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.SupplyCrateOverrides, "")]
	public SupplyCrateOverrideList ConfigOverrideSupplyCrateItems
	{
		get
		{
			return (SupplyCrateOverrideList)GetValue(ConfigOverrideSupplyCrateItemsProperty);
		}
		set
		{
			SetValue(ConfigOverrideSupplyCrateItemsProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.ExcludeItemIndicesOverrides, "")]
	public ExcludeItemIndicesOverrideList ExcludeItemIndices
	{
		get
		{
			return (ExcludeItemIndicesOverrideList)GetValue(ExcludeItemIndicesProperty);
		}
		set
		{
			SetValue(ExcludeItemIndicesProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.StackSizeOverrides, "", WriteIfNotValue = 1f)]
	public float ItemStackSizeMultiplier
	{
		get
		{
			return (float)GetValue(ItemStackSizeMultiplierProperty);
		}
		set
		{
			SetValue(ItemStackSizeMultiplierProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.StackSizeOverrides, "")]
	public StackSizeOverrideList ConfigOverrideItemMaxQuantity
	{
		get
		{
			return (StackSizeOverrideList)GetValue(ConfigOverrideItemMaxQuantityProperty);
		}
		set
		{
			SetValue(ConfigOverrideItemMaxQuantityProperty, value);
		}
	}

	[IniFileEntry(IniFiles.Game, IniSections.Game_ShooterGameMode, ServerProfileCategory.PreventTransferOverrides, "")]
	public PreventTransferOverrideList PreventTransferForClassNames
	{
		get
		{
			return (PreventTransferOverrideList)GetValue(PreventTransferForClassNamesProperty);
		}
		set
		{
			SetValue(PreventTransferForClassNamesProperty, value);
		}
	}

	[DataMember]
	public bool SOTF_Enabled
	{
		get
		{
			return (bool)GetValue(SOTF_EnabledProperty);
		}
		set
		{
			SetValue(SOTF_EnabledProperty, value);
		}
	}

	[DataMember]
	public bool SOTF_DisableDeathSPectator
	{
		get
		{
			return (bool)GetValue(SOTF_DisableDeathSPectatorProperty);
		}
		set
		{
			SetValue(SOTF_DisableDeathSPectatorProperty, value);
		}
	}

	[DataMember]
	public bool SOTF_OnlyAdminRejoinAsSpectator
	{
		get
		{
			return (bool)GetValue(SOTF_OnlyAdminRejoinAsSpectatorProperty);
		}
		set
		{
			SetValue(SOTF_OnlyAdminRejoinAsSpectatorProperty, value);
		}
	}

	[DataMember]
	public bool SOTF_GamePlayLogging
	{
		get
		{
			return (bool)GetValue(SOTF_GamePlayLoggingProperty);
		}
		set
		{
			SetValue(SOTF_GamePlayLoggingProperty, value);
		}
	}

	[DataMember]
	public bool SOTF_OutputGameReport
	{
		get
		{
			return (bool)GetValue(SOTF_OutputGameReportProperty);
		}
		set
		{
			SetValue(SOTF_OutputGameReportProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.SOTF, "MaxNumberOfPlayersInTribe", ConditionedOn = "SOTF_Enabled")]
	public int SOTF_MaxNumberOfPlayersInTribe
	{
		get
		{
			return (int)GetValue(SOTF_MaxNumberOfPlayersInTribeProperty);
		}
		set
		{
			SetValue(SOTF_MaxNumberOfPlayersInTribeProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.SOTF, "BattleNumOfTribesToStartGame", ConditionedOn = "SOTF_Enabled")]
	public int SOTF_BattleNumOfTribesToStartGame
	{
		get
		{
			return (int)GetValue(SOTF_BattleNumOfTribesToStartGameProperty);
		}
		set
		{
			SetValue(SOTF_BattleNumOfTribesToStartGameProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.SOTF, "TimeToCollapseROD", ConditionedOn = "SOTF_Enabled")]
	public int SOTF_TimeToCollapseROD
	{
		get
		{
			return (int)GetValue(SOTF_TimeToCollapseRODProperty);
		}
		set
		{
			SetValue(SOTF_TimeToCollapseRODProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.SOTF, "BattleAutoStartGameInterval", ConditionedOn = "SOTF_Enabled")]
	public int SOTF_BattleAutoStartGameInterval
	{
		get
		{
			return (int)GetValue(SOTF_BattleAutoStartGameIntervalProperty);
		}
		set
		{
			SetValue(SOTF_BattleAutoStartGameIntervalProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.SOTF, "BattleAutoRestartGameInterval", ConditionedOn = "SOTF_Enabled")]
	public int SOTF_BattleAutoRestartGameInterval
	{
		get
		{
			return (int)GetValue(SOTF_BattleAutoRestartGameIntervalProperty);
		}
		set
		{
			SetValue(SOTF_BattleAutoRestartGameIntervalProperty, value);
		}
	}

	[IniFileEntry(IniFiles.GameUserSettings, IniSections.GUS_ServerSettings, ServerProfileCategory.SOTF, "BattleSuddenDeathInterval", ConditionedOn = "SOTF_Enabled")]
	public int SOTF_BattleSuddenDeathInterval
	{
		get
		{
			return (int)GetValue(SOTF_BattleSuddenDeathIntervalProperty);
		}
		set
		{
			SetValue(SOTF_BattleSuddenDeathIntervalProperty, value);
		}
	}

	[DataMember]
	public bool SOTF_NoEvents
	{
		get
		{
			return (bool)GetValue(SOTF_NoEventsProperty);
		}
		set
		{
			SetValue(SOTF_NoEventsProperty, value);
		}
	}

	[DataMember]
	public bool SOTF_NoBosses
	{
		get
		{
			return (bool)GetValue(SOTF_NoBossesProperty);
		}
		set
		{
			SetValue(SOTF_NoBossesProperty, value);
		}
	}

	[DataMember]
	public bool SOTF_BothBosses
	{
		get
		{
			return (bool)GetValue(SOTF_BothBossesProperty);
		}
		set
		{
			SetValue(SOTF_BothBossesProperty, value);
		}
	}

	[DataMember]
	public float SOTF_EvoEventInterval
	{
		get
		{
			return (float)GetValue(SOTF_EvoEventIntervalProperty);
		}
		set
		{
			SetValue(SOTF_EvoEventIntervalProperty, value);
		}
	}

	[DataMember]
	public float SOTF_RingStartTime
	{
		get
		{
			return (float)GetValue(SOTF_RingStartTimeProperty);
		}
		set
		{
			SetValue(SOTF_RingStartTimeProperty, value);
		}
	}

	[DataMember]
	public Rect RCONWindowExtents
	{
		get
		{
			return (Rect)GetValue(RCONWindowExtentsProperty);
		}
		set
		{
			SetValue(RCONWindowExtentsProperty, value);
		}
	}

	[DataMember]
	public double RCONPlayerListWidth
	{
		get
		{
			return (double)GetValue(RCONPlayerListWidthProperty);
		}
		set
		{
			SetValue(RCONPlayerListWidthProperty, value);
		}
	}

	[DataMember]
	public Rect PlayerListWindowExtents
	{
		get
		{
			return (Rect)GetValue(PlayerListWindowExtentsProperty);
		}
		set
		{
			SetValue(PlayerListWindowExtentsProperty, value);
		}
	}

	private ServerProfile()
	{
		ResetProfileId();
		ServerPassword = SecurityUtils.GeneratePassword(16);
		AdminPassword = SecurityUtils.GeneratePassword(16);
		BranchPassword = string.Empty;
		SpectatorPassword = string.Empty;
		ServerFilesAdmins = new PlayerUserList();
		ServerFilesExclusive = new PlayerUserList();
		ServerFilesWhitelisted = new PlayerUserList();
		ClearNullableValue(KickIdlePlayersPeriodProperty);
		ClearNullableValue(MOTDIntervalProperty);
		ClearNullableValue(MaxTributeDinosProperty);
		ClearNullableValue(MaxTributeItemsProperty);
		ClearNullableValue(ItemStatClamps_GenericQualityProperty);
		ClearNullableValue(ItemStatClamps_ArmorProperty);
		ClearNullableValue(ItemStatClamps_MaxDurabilityProperty);
		ClearNullableValue(ItemStatClamps_WeaponDamagePercentProperty);
		ClearNullableValue(ItemStatClamps_WeaponClipAmmoProperty);
		ClearNullableValue(ItemStatClamps_HypothermalInsulationProperty);
		ClearNullableValue(ItemStatClamps_WeightProperty);
		ClearNullableValue(ItemStatClamps_HyperthermalInsulationProperty);
		ClearNullableValue(OverrideMaxExperiencePointsPlayerProperty);
		ClearNullableValue(OverrideMaxExperiencePointsDinoProperty);
		ClearNullableValue(ImprintlimitProperty);
		DinoSpawnWeightMultipliers = new AggregateIniValueList<DinoSpawn>("DinoSpawnWeightMultipliers", GameData.GetDinoSpawns);
		PreventDinoTameClassNames = new StringIniValueList("PreventDinoTameClassNames", () => new string[0]);
		PreventBreedingForClassNames = new StringIniValueList("PreventBreedingForClassNames", () => new string[0]);
		NPCReplacements = new AggregateIniValueList<NPCReplacement>("NPCReplacements", GameData.GetNPCReplacements);
		TamedDinoClassDamageMultipliers = new AggregateIniValueList<ClassMultiplier>("TamedDinoClassDamageMultipliers", GameData.GetDinoMultipliers);
		TamedDinoClassResistanceMultipliers = new AggregateIniValueList<ClassMultiplier>("TamedDinoClassResistanceMultipliers", GameData.GetDinoMultipliers);
		DinoClassDamageMultipliers = new AggregateIniValueList<ClassMultiplier>("DinoClassDamageMultipliers", GameData.GetDinoMultipliers);
		DinoClassResistanceMultipliers = new AggregateIniValueList<ClassMultiplier>("DinoClassResistanceMultipliers", GameData.GetDinoMultipliers);
		DinoSettings = new DinoSettingsList(DinoSpawnWeightMultipliers, PreventDinoTameClassNames, PreventBreedingForClassNames, NPCReplacements, TamedDinoClassDamageMultipliers, TamedDinoClassResistanceMultipliers, DinoClassDamageMultipliers, DinoClassResistanceMultipliers);
		DinoLevels = new LevelList();
		PlayerLevels = new LevelList();
		PlayerBaseStatMultipliers = new StatsMultiplierFloatArray("PlayerBaseStatMultipliers", GameData.GetBaseStatMultipliers_Player, GameData.GetStatMultiplierInclusions_PlayerBase(), onlyWriteNonDefaults: true);
		PerLevelStatsMultiplier_Player = new StatsMultiplierFloatArray("PerLevelStatsMultiplier_Player", GameData.GetPerLevelStatsMultipliers_Player, GameData.GetStatMultiplierInclusions_PlayerPerLevel(), onlyWriteNonDefaults: true);
		PerLevelStatsMultiplier_DinoWild = new StatsMultiplierFloatArray("PerLevelStatsMultiplier_DinoWild", GameData.GetPerLevelStatsMultipliers_DinoWild, GameData.GetStatMultiplierInclusions_DinoWildPerLevel(), onlyWriteNonDefaults: true);
		PerLevelStatsMultiplier_DinoTamed = new StatsMultiplierFloatArray("PerLevelStatsMultiplier_DinoTamed", GameData.GetPerLevelStatsMultipliers_DinoTamed, GameData.GetStatMultiplierInclusions_DinoTamedPerLevel(), onlyWriteNonDefaults: true);
		PerLevelStatsMultiplier_DinoTamed_Add = new StatsMultiplierFloatArray("PerLevelStatsMultiplier_DinoTamed_Add", GameData.GetPerLevelStatsMultipliers_DinoTamedAdd, GameData.GetStatMultiplierInclusions_DinoTamedAdd(), onlyWriteNonDefaults: true);
		PerLevelStatsMultiplier_DinoTamed_Affinity = new StatsMultiplierFloatArray("PerLevelStatsMultiplier_DinoTamed_Affinity", GameData.GetPerLevelStatsMultipliers_DinoTamedAffinity, GameData.GetStatMultiplierInclusions_DinoTamedAffinity(), onlyWriteNonDefaults: true);
		MutagenLevelBoost = new StatsMultiplierIntegerArray("MutagenLevelBoost", GameData.GetPerLevelMutagenLevelBoost_DinoWild, GameData.GetMutagenLevelBoostInclusions_DinoWild(), onlyWriteNonDefaults: true);
		MutagenLevelBoost_Bred = new StatsMultiplierIntegerArray("MutagenLevelBoost_Bred", GameData.GetPerLevelMutagenLevelBoost_DinoTamed, GameData.GetMutagenLevelBoostInclusions_DinoTamed(), onlyWriteNonDefaults: true);
		HarvestResourceItemAmountClassMultipliers = new ResourceClassMultiplierList("HarvestResourceItemAmountClassMultipliers", GameData.GetResourceMultipliers);
		OverrideNamedEngramEntries = new EngramEntryList("OverrideNamedEngramEntries");
		EngramEntryAutoUnlocks = new EngramAutoUnlockList("EngramEntryAutoUnlocks");
		EngramSettings = new EngramSettingsList(OverrideNamedEngramEntries, EngramEntryAutoUnlocks);
		ConfigOverrideItemCraftingCosts = new CraftingOverrideList("ConfigOverrideItemCraftingCosts");
		ConfigOverrideItemMaxQuantity = new StackSizeOverrideList("ConfigOverrideItemMaxQuantity");
		ConfigOverrideSupplyCrateItems = new SupplyCrateOverrideList("ConfigOverrideSupplyCrateItems");
		ExcludeItemIndices = new ExcludeItemIndicesOverrideList("ExcludeItemIndices");
		PreventTransferForClassNames = new PreventTransferOverrideList("PreventTransferForClassNames");
		ConfigAddNPCSpawnEntriesContainer = new NPCSpawnContainerList<NPCSpawnContainer>("ConfigAddNPCSpawnEntriesContainer", NPCSpawnContainerType.Add);
		ConfigSubtractNPCSpawnEntriesContainer = new NPCSpawnContainerList<NPCSpawnContainer>("ConfigSubtractNPCSpawnEntriesContainer", NPCSpawnContainerType.Subtract);
		ConfigOverrideNPCSpawnEntriesContainer = new NPCSpawnContainerList<NPCSpawnContainer>("ConfigOverrideNPCSpawnEntriesContainer", NPCSpawnContainerType.Override);
		NPCSpawnSettings = new NPCSpawnSettingsList(ConfigAddNPCSpawnEntriesContainer, ConfigSubtractNPCSpawnEntriesContainer, ConfigOverrideNPCSpawnEntriesContainer);
		CustomGameUserSettings = new CustomList();
		CustomGameSettings = new CustomList();
		CustomEngineSettings = new CustomList();
		PGM_Terrain = new PGMTerrain();
		GetDefaultDirectories();
	}

	public void ChangeInstallationFolder(string folder, bool reloadConfigFiles)
	{
		InstallDirectory = folder;
		if (reloadConfigFiles)
		{
			string profileServerConfigDir = GetProfileServerConfigDir();
			if (Directory.Exists(profileServerConfigDir))
			{
				string text = Path.Combine(profileServerConfigDir, Config.Default.ServerGameUserSettingsConfigFile);
				if (File.Exists(text))
				{
					LoadFromConfigFiles(text, this);
				}
			}
		}
		LoadServerFiles(adminFile: true, exclusiveFile: true, whitelistFile: true);
		SetupServerFilesWatcher();
	}

	private void CheckLauncherArgs()
	{
		if (LauncherArgsOverride || LauncherArgsPrefix)
		{
			return;
		}
		string text = LauncherArgs?.ToLower() ?? string.Empty;
		string[] processPriorityList = ProcessUtils.GetProcessPriorityList();
		foreach (string text2 in processPriorityList)
		{
			string text3 = "/" + text2;
			if (text.Contains(text3))
			{
				text = text.Replace(text3, "");
				ProcessPriority = text2;
			}
		}
		LauncherArgs = text;
		if (string.IsNullOrWhiteSpace(LauncherArgs))
		{
			LauncherArgs = string.Empty;
			if (LauncherArgsOverride)
			{
				LauncherArgsOverride = false;
			}
		}
	}

	public void ClearSteamAppManifestBranch()
	{
		if (!string.IsNullOrWhiteSpace(BranchName))
		{
			return;
		}
		try
		{
			string appIdServer = (SOTF_Enabled ? Config.Default.AppIdServer_SotF : Config.Default.AppIdServer);
			string steamManifestFile = ModUtils.GetSteamManifestFile(InstallDirectory, appIdServer);
			if (!string.IsNullOrWhiteSpace(steamManifestFile) && File.Exists(steamManifestFile))
			{
				VdfValue vdfValue = VdfDeserializer.FromFile(steamManifestFile).Deserialize();
				if (SteamCmdManifestDetailsResult.ClearUserConfigBetaKeys(vdfValue))
				{
					new VdfSerializer(vdfValue).Serialize(steamManifestFile);
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_BranchClearErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	internal static ServerProfile FromDefaults()
	{
		ServerProfile serverProfile = new ServerProfile();
		serverProfile.DinoSpawnWeightMultipliers.Reset();
		serverProfile.TamedDinoClassResistanceMultipliers.Reset();
		serverProfile.TamedDinoClassDamageMultipliers.Reset();
		serverProfile.DinoClassResistanceMultipliers.Reset();
		serverProfile.DinoClassDamageMultipliers.Reset();
		serverProfile.HarvestResourceItemAmountClassMultipliers.Reset();
		serverProfile.ResetLevelProgressionToOfficial(LevelProgression.Player);
		serverProfile.ResetLevelProgressionToOfficial(LevelProgression.Dino);
		serverProfile.PerLevelStatsMultiplier_DinoTamed.Reset();
		serverProfile.PerLevelStatsMultiplier_DinoTamed_Add.Reset();
		serverProfile.PerLevelStatsMultiplier_DinoTamed_Affinity.Reset();
		serverProfile.PerLevelStatsMultiplier_DinoWild.Reset();
		serverProfile.MutagenLevelBoost.Reset();
		serverProfile.MutagenLevelBoost_Bred.Reset();
		serverProfile.PerLevelStatsMultiplier_Player.Reset();
		serverProfile.PlayerBaseStatMultipliers.Reset();
		serverProfile.LoadServerFiles(adminFile: true, exclusiveFile: true, whitelistFile: true);
		serverProfile.SetupServerFilesWatcher();
		return serverProfile;
	}

	private void GetDefaultDirectories()
	{
		if (!string.IsNullOrWhiteSpace(InstallDirectory))
		{
			return;
		}
		string path = (Path.IsPathRooted(Config.Default.ServersInstallDir) ? Path.Combine(Config.Default.ServersInstallDir) : Path.Combine(Config.Default.DataDir, Config.Default.ServersInstallDir));
		int num = 1;
		string text;
		while (true)
		{
			string path2 = $"{Config.Default.DefaultServerFolderName}{num}";
			text = Path.Combine(path, path2);
			if (!Directory.Exists(text))
			{
				break;
			}
			num++;
		}
		InstallDirectory = text;
	}

	private static IEnumerable<Enum> GetExclusions()
	{
		List<Enum> list = new List<Enum>();
		if (!Config.Default.SectionCustomEngineSettingsEnabled)
		{
			list.Add(ServerProfileCategory.CustomEngineSettings);
		}
		if (!Config.Default.SectionCraftingOverridesEnabled)
		{
			list.Add(ServerProfileCategory.CraftingOverrides);
		}
		if (!Config.Default.SectionMapSpawnerOverridesEnabled)
		{
			list.Add(ServerProfileCategory.MapSpawnerOverrides);
		}
		if (!Config.Default.SectionSupplyCrateOverridesEnabled)
		{
			list.Add(ServerProfileCategory.SupplyCrateOverrides);
		}
		if (!Config.Default.SectionStackSizeOverridesEnabled)
		{
			list.Add(ServerProfileCategory.StackSizeOverrides);
		}
		if (!Config.Default.SectionPreventTransferOverridesEnabled)
		{
			list.Add(ServerProfileCategory.PreventTransferOverrides);
		}
		if (!Config.Default.SectionPGMEnabled)
		{
			list.Add(ServerProfileCategory.PGM);
		}
		if (!Config.Default.SectionSOTFEnabled)
		{
			list.Add(ServerProfileCategory.SOTF);
		}
		return list;
	}

	private LevelList GetLevelList(LevelProgression levelProgression)
	{
		return levelProgression switch
		{
			LevelProgression.Player => PlayerLevels, 
			LevelProgression.Dino => DinoLevels, 
			_ => new LevelList(), 
		};
	}

	public string GetLauncherFile()
	{
		return Path.Combine(GetProfileServerConfigDir(), Config.Default.LauncherFile);
	}

	[Obsolete("This method will be removed in a future version.")]
	public string GetProfileConfigDir_Old()
	{
		return Path.Combine(Path.GetDirectoryName(GetProfileFile()), ProfileName);
	}

	public string GetProfileFile()
	{
		return Path.Combine(Config.Default.ConfigDirectory, Path.ChangeExtension(ProfileID.ToLower(), Config.Default.ProfileExtension));
	}

	public string GetProfileKey()
	{
		return TaskSchedulerUtils.ComputeKey(InstallDirectory);
	}

	public string GetProfileServerConfigDir()
	{
		return GetProfileServerConfigDir(this);
	}

	public static string GetProfileServerConfigDir(ServerProfile profile)
	{
		return Path.Combine(profile.InstallDirectory, Config.Default.ServerConfigRelativePath);
	}

	public string GetServerAppId()
	{
		try
		{
			string path = Path.Combine(InstallDirectory, Config.Default.ServerBinaryRelativePath, Config.Default.ServerAppIdFile);
			return File.Exists(path) ? File.ReadAllText(path).Trim() : string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	public string GetServerExeFile()
	{
		return Path.Combine(InstallDirectory, Config.Default.ServerBinaryRelativePath, Config.Default.ServerExe);
	}

	public string GetServerArgs()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(GetProfileMapName(this));
		stringBuilder.Append("?listen");
		if (!string.IsNullOrWhiteSpace(ServerIP))
		{
			stringBuilder.Append("?MultiHome=").Append(ServerIP);
		}
		stringBuilder.Append("?Port=").Append(ServerPort);
		stringBuilder.Append("?QueryPort=").Append(QueryPort);
		stringBuilder.Append("?MaxPlayers=").Append(MaxPlayers);
		if (!string.IsNullOrWhiteSpace(AltSaveDirectoryName))
		{
			stringBuilder.Append("?AltSaveDirectoryName=" + AltSaveDirectoryName);
		}
		if (EnableServerAutoForceRespawnWildDinosInterval)
		{
			stringBuilder.Append("?ServerAutoForceRespawnWildDinosInterval=").Append(ServerAutoForceRespawnWildDinosInterval);
		}
		stringBuilder.Append($"?AllowCrateSpawnsOnTopOfStructures={AllowCrateSpawnsOnTopOfStructures}");
		if (ClampItemStats)
		{
			stringBuilder.Append("?ClampItemStats=true");
		}
		if (Config.Default.SectionSOTFEnabled && SOTF_Enabled)
		{
			stringBuilder.Append("?EvoEventInterval=").Append(SOTF_EvoEventInterval);
			stringBuilder.Append("?RingStartTime=").Append(SOTF_RingStartTime);
		}
		if (EventColorsChanceOverride > 0f)
		{
			stringBuilder.Append("?EventColorsChanceOverride=").Append(EventColorsChanceOverride);
		}
		if (NewYear1UTC.HasValue)
		{
			stringBuilder.Append("?NewYear1UTC=").Append(new DateTimeOffset(NewYear1UTC.Value.ToUniversalTime()).ToUnixTimeSeconds().ToString());
		}
		if (NewYear2UTC.HasValue)
		{
			stringBuilder.Append("?NewYear2UTC=").Append(new DateTimeOffset(NewYear2UTC.Value.ToUniversalTime()).ToUnixTimeSeconds().ToString());
		}
		if (!string.IsNullOrWhiteSpace(AdditionalArgs))
		{
			string text = AdditionalArgs.TrimStart();
			if (!text.StartsWith("?"))
			{
				stringBuilder.Append(" ");
			}
			stringBuilder.Append(text);
		}
		if (!string.IsNullOrWhiteSpace(TotalConversionModId))
		{
			stringBuilder.Append(" -TotalConversionMod=" + TotalConversionModId);
		}
		if (!string.IsNullOrWhiteSpace(EventName))
		{
			stringBuilder.Append(" -ActiveEvent=" + EventName);
		}
		if (EnableAllowCaveFlyers)
		{
			stringBuilder.Append(" -ForceAllowCaveFlyers");
		}
		if (EnableAutoDestroyStructures)
		{
			stringBuilder.Append(" -AutoDestroyStructures");
		}
		if (KickIdlePlayersPeriod.HasValue)
		{
			stringBuilder.Append(" -EnableIdlePlayerKick");
		}
		if (Config.Default.SectionSOTFEnabled && SOTF_Enabled)
		{
			if (SOTF_OutputGameReport)
			{
				stringBuilder.Append(" -OutputGameReport");
			}
			if (SOTF_GamePlayLogging)
			{
				stringBuilder.Append(" -gameplaylogging");
			}
			if (SOTF_DisableDeathSPectator)
			{
				stringBuilder.Append(" -DisableDeathSpectator");
			}
			if (SOTF_OnlyAdminRejoinAsSpectator)
			{
				stringBuilder.Append(" -OnlyAdminRejoinAsSpectator");
			}
			if (SOTF_NoEvents)
			{
				stringBuilder.Append(" -noevents");
			}
			if (SOTF_NoBosses)
			{
				stringBuilder.Append(" -nobosses");
			}
			else if (SOTF_BothBosses)
			{
				stringBuilder.Append(" -bothbosses");
			}
		}
		if (!string.IsNullOrWhiteSpace(CrossArkClusterId))
		{
			stringBuilder.Append(" -clusterid=" + CrossArkClusterId);
			if (ClusterDirOverride)
			{
				stringBuilder.Append(" -ClusterDirOverride=\"" + Config.Default.DataDir + "\"");
			}
			if (NoTransferFromFiltering)
			{
				stringBuilder.Append(" -NoTransferFromFiltering");
			}
		}
		if (DisableCustomFoldersInTributeInventories)
		{
			stringBuilder.Append(" -DisableCustomFoldersInTributeInventories");
		}
		if (EnableWebAlarm)
		{
			stringBuilder.Append(" -webalarm");
		}
		if (UseBattlEye)
		{
			stringBuilder.Append(" -UseBattlEye");
		}
		if (!UseBattlEye)
		{
			stringBuilder.Append(" -NoBattlEye");
		}
		if (DisableValveAntiCheatSystem)
		{
			stringBuilder.Append(" -insecure");
		}
		if (DisableAntiSpeedHackDetection || SpeedHackBias == 0f)
		{
			stringBuilder.Append(" -noantispeedhack");
		}
		else if (SpeedHackBias != 1f)
		{
			stringBuilder.Append($" -speedhackbias={SpeedHackBias}f");
		}
		if (DisablePlayerMovePhysicsOptimization)
		{
			stringBuilder.Append(" -nocombineclientmoves");
		}
		if (ForceRespawnDinos)
		{
			stringBuilder.Append(" -forcerespawndinos");
		}
		if (EnableServerAdminLogs)
		{
			stringBuilder.Append(" -servergamelog");
		}
		if (ServerAdminLogsIncludeTribeLogs)
		{
			stringBuilder.Append(" -servergamelogincludetribelogs");
		}
		if (ServerRCONOutputTribeLogs)
		{
			stringBuilder.Append(" -ServerRCONOutputTribeLogs");
		}
		if (NotifyAdminCommandsInChat)
		{
			stringBuilder.Append(" -NotifyAdminCommandsInChat");
		}
		if (ForceDirectX10)
		{
			stringBuilder.Append(" -d3d10");
		}
		if (ForceShaderModel4)
		{
			stringBuilder.Append(" -sm4");
		}
		if (ForceLowMemory)
		{
			stringBuilder.Append(" -lowmemory");
		}
		if (ForceNoManSky)
		{
			stringBuilder.Append(" -nomansky");
		}
		if (UseNoMemoryBias)
		{
			stringBuilder.Append(" -nomemorybias");
		}
		if (StasisKeepControllers)
		{
			stringBuilder.Append(" -StasisKeepControllers");
		}
		if (UseNoHangDetection)
		{
			stringBuilder.Append(" -NoHangDetection");
		}
		if (EnableExclusiveJoin)
		{
			stringBuilder.Append(" -exclusivejoin");
		}
		if (ServerAllowAnsel)
		{
			stringBuilder.Append(" -ServerAllowAnsel");
		}
		if (StructureMemoryOptimizations)
		{
			stringBuilder.Append(" -structurememopts");
		}
		if (UseStructureStasisGrid)
		{
			stringBuilder.Append(" -UseStructureStasisGrid");
		}
		if (SecureSendArKPayload)
		{
			stringBuilder.Append(" -SecureSendArKPayload");
		}
		if (UseItemDupeCheck)
		{
			stringBuilder.Append(" -UseItemDupeCheck");
		}
		if (UseSecureSpawnRules)
		{
			stringBuilder.Append(" -UseSecureSpawnRules");
		}
		if (NoUnderMeshChecking)
		{
			stringBuilder.Append(" -noundermeshchecking");
		}
		if (NoUnderMeshKilling)
		{
			stringBuilder.Append(" -noundermeshkilling");
		}
		if (NoDinos)
		{
			stringBuilder.Append(" -NoDinos");
		}
		if (Crossplay)
		{
			stringBuilder.Append(" -crossplay");
		}
		if (EpicOnly)
		{
			stringBuilder.Append(" -epiconly");
		}
		if (EnableCustomDynamicConfigUrl && !string.IsNullOrWhiteSpace(CustomDynamicConfigUrl))
		{
			stringBuilder.Append(" -UseDynamicConfig ");
		}
		if ((Crossplay || EpicOnly) && EnablePublicIPForEpic)
		{
			stringBuilder.Append(" -PublicIPForEpic=" + Config.Default.MachinePublicIP);
		}
		if (DisableRailgunPVP)
		{
			stringBuilder.Append(" -DisableRailgunPVP");
		}
		if (UseVivox)
		{
			stringBuilder.Append(" -UseVivox");
		}
		stringBuilder.Append(' ');
		stringBuilder.Append(Config.Default.ServerCommandLineStandardArgs);
		if (OutputServerLog)
		{
			stringBuilder.Append(" -log");
		}
		if (MinimumTimeBetweenInventoryRetrieval > 0)
		{
			stringBuilder.Append(" -MinimumTimeBetweenInventoryRetrieval=").Append(MinimumTimeBetweenInventoryRetrieval);
		}
		if (Imprintlimit.HasValue)
		{
			stringBuilder.Append(" -imprintlimit=").Append(Imprintlimit);
		}
		if (!string.IsNullOrWhiteSpace(Culture))
		{
			stringBuilder.Append(" -culture=").Append(Culture);
		}
		if (NewSaveFormat)
		{
			stringBuilder.Append(" -newsaveformat");
		}
		if (UseStore)
		{
			stringBuilder.Append(" -usestore");
		}
		if (BackupTransferPlayerDatas)
		{
			stringBuilder.Append(" -BackupTransferPlayerDatas");
		}
		if (MaxNumOfSaveBackups != 20)
		{
			stringBuilder.Append(" -MaxNumOfSaveBackups=").Append(MaxNumOfSaveBackups);
		}
		if (NewYear1UTC.HasValue || NewYear2UTC.HasValue)
		{
			stringBuilder.Append(" -NewYearEvent");
		}
		return stringBuilder.ToString();
	}

	public static ServerProfile LoadFrom(string file, ServerProfile profile = null)
	{
		if (string.IsNullOrWhiteSpace(file) || !File.Exists(file))
		{
			return null;
		}
		if (Path.GetExtension(file) == Config.Default.ProfileExtension)
		{
			return LoadFromProfileFile(file, profile);
		}
		string directoryName = Path.GetDirectoryName(file);
		profile = LoadFromConfigFiles(file, profile);
		if (directoryName.EndsWith(Config.Default.ServerConfigRelativePath))
		{
			string folder = directoryName.Replace(Config.Default.ServerConfigRelativePath, string.Empty).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			profile.ChangeInstallationFolder(folder, reloadConfigFiles: false);
		}
		if (profile.PlayerLevels.Count == 0)
		{
			profile.ResetLevelProgressionToOfficial(LevelProgression.Player);
			profile.EnableLevelProgressions = false;
		}
		if (profile.DinoLevels.Count == 0)
		{
			profile.ResetLevelProgressionToOfficial(LevelProgression.Dino);
			profile.EnableDinoLevelProgressions = false;
		}
		profile.PlayerLevels.UpdateTotals();
		profile.DinoLevels.UpdateTotals();
		profile.DinoSettings.RenderToView();
		profile.EngramSettings.RenderToView();
		if (Config.Default.SectionMapSpawnerOverridesEnabled)
		{
			profile.NPCSpawnSettings.RenderToView();
		}
		if (Config.Default.SectionSupplyCrateOverridesEnabled)
		{
			profile.ConfigOverrideSupplyCrateItems.RenderToView();
		}
		if (Config.Default.SectionExcludeItemIndicesOverridesEnabled)
		{
			profile.ExcludeItemIndices.RenderToView();
		}
		if (Config.Default.SectionCraftingOverridesEnabled)
		{
			profile.ConfigOverrideItemCraftingCosts.RenderToView();
		}
		if (Config.Default.SectionStackSizeOverridesEnabled)
		{
			profile.ConfigOverrideItemMaxQuantity.RenderToView();
		}
		if (Config.Default.SectionPreventTransferOverridesEnabled)
		{
			profile.PreventTransferForClassNames.RenderToView();
		}
		return profile;
	}

	public static ServerProfile LoadFromConfigFiles(string file, ServerProfile profile, IEnumerable<Enum> exclusions = null)
	{
		if (string.IsNullOrWhiteSpace(file) || !File.Exists(file))
		{
			return null;
		}
		if (exclusions == null)
		{
			exclusions = GetExclusions();
		}
		SystemIniFile systemIniFile = new SystemIniFile(Path.GetDirectoryName(file));
		profile = profile ?? new ServerProfile();
		systemIniFile.Deserialize(profile, exclusions);
		IEnumerable<string> source = systemIniFile.ReadSection(IniFiles.Game, IniSections.Game_ShooterGameMode);
		string[] array = source.Where((string s) => s.StartsWith("LevelExperienceRampOverrides=")).ToArray();
		if (array.Length != 0)
		{
			IEnumerable<string> engramValues = source.Where((string s) => s.StartsWith("OverridePlayerLevelEngramPoints="));
			profile.EnableLevelProgressions = true;
			profile.PlayerLevels = LevelList.FromINIValues(array[0], engramValues);
			if (array.Length > 1)
			{
				profile.EnableDinoLevelProgressions = true;
				profile.DinoLevels = LevelList.FromINIValues(array[1]);
			}
		}
		return profile;
	}

	public static ServerProfile LoadFromProfileFile(string file, ServerProfile profile)
	{
		profile = LoadFromProfileFileBasic(file, profile);
		if (profile == null)
		{
			return null;
		}
		profile.CheckLauncherArgs();
		if (profile.PGM_Enabled)
		{
			Config.Default.SectionPGMEnabled = true;
		}
		if (profile.SOTF_Enabled)
		{
			Config.Default.SectionSOTFEnabled = true;
		}
		if (profile.PlayerLevels.Count == 0)
		{
			profile.ResetLevelProgressionToOfficial(LevelProgression.Player);
			profile.EnableLevelProgressions = false;
		}
		if (profile.DinoLevels.Count == 0)
		{
			profile.ResetLevelProgressionToOfficial(LevelProgression.Dino);
			profile.EnableDinoLevelProgressions = false;
		}
		profile.PlayerLevels.UpdateTotals();
		profile.DinoLevels.UpdateTotals();
		profile.DinoSettings.RenderToView();
		profile.EngramSettings.RenderToView();
		if (Config.Default.SectionMapSpawnerOverridesEnabled)
		{
			profile.NPCSpawnSettings.RenderToView();
		}
		if (Config.Default.SectionSupplyCrateOverridesEnabled)
		{
			profile.ConfigOverrideSupplyCrateItems.RenderToView();
		}
		if (Config.Default.SectionExcludeItemIndicesOverridesEnabled)
		{
			profile.ExcludeItemIndices.RenderToView();
		}
		if (Config.Default.SectionCraftingOverridesEnabled)
		{
			profile.ConfigOverrideItemCraftingCosts.RenderToView();
		}
		if (Config.Default.SectionStackSizeOverridesEnabled)
		{
			profile.ConfigOverrideItemMaxQuantity.RenderToView();
		}
		if (Config.Default.SectionPreventTransferOverridesEnabled)
		{
			profile.PreventTransferForClassNames.RenderToView();
		}
		profile.LoadServerFiles(adminFile: true, exclusiveFile: true, whitelistFile: true);
		profile.SetupServerFilesWatcher();
		profile._lastSaveLocation = file;
		return profile;
	}

	public static ServerProfile LoadFromProfileFileBasic(string file, ServerProfile profile)
	{
		if (string.IsNullOrWhiteSpace(file) || !File.Exists(file))
		{
			return null;
		}
		if (Path.GetExtension(file) != Config.Default.ProfileExtension)
		{
			return null;
		}
		if (profile == null)
		{
			profile = new ServerProfile();
		}
		try
		{
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
			jsonSerializerSettings.Converters.Add(new NullableValueConverter<int>());
			jsonSerializerSettings.Converters.Add(new NullableValueConverter<float>());
			profile = JsonUtils.DeserializeFromFile<ServerProfile>(file, jsonSerializerSettings);
			if (profile == null)
			{
				return null;
			}
		}
		catch
		{
			return null;
		}
		string text = Path.Combine(GetProfileServerConfigDir(profile), Config.Default.ServerGameUserSettingsConfigFile);
		if (File.Exists(text))
		{
			profile = LoadFromConfigFiles(text, profile);
		}
		profile._lastSaveLocation = file;
		return profile;
	}

	public void Save(bool updateFolderPermissions, bool updateSchedules, ProgressDelegate progressCallback)
	{
		if (string.IsNullOrWhiteSpace(Config.Default.DataDir))
		{
			return;
		}
		progressCallback?.Invoke(0, _globalizer.GetResourceString("ProfileSave_Saving"));
		if (SOTF_Enabled)
		{
			BranchName = string.Empty;
			BranchPassword = string.Empty;
			EventName = string.Empty;
			EventColorsChanceOverride = 0f;
			EnableAutoBackup = false;
			EnableAutoShutdown1 = false;
			RestartAfterShutdown1 = true;
			EnableAutoShutdown2 = false;
			RestartAfterShutdown2 = true;
			EnableAutoUpdate = false;
			AutoRestartIfShutdown = false;
			PGM_Enabled = false;
		}
		UpdateProfileToolTip();
		ClearSteamAppManifestBranch();
		CheckLauncherArgs();
		if (!ProcessUtils.IsProcessorAffinityValid(ProcessAffinity))
		{
			ProcessAffinity = 0;
		}
		if (!EngramSettings.IsEnabled)
		{
			OnlyAllowSpecifiedEngrams = false;
		}
		EngramSettings.OnlyAllowSpecifiedEngrams = OnlyAllowSpecifiedEngrams;
		if (!EnableExtinctionEvent)
		{
			ClearValue(ExtinctionEventUTCProperty);
		}
		if (EnableLevelProgressions)
		{
			progressCallback?.Invoke(0, _globalizer.GetResourceString("ProfileSave_CheckingPlayerDinoMaxXP"));
			LevelList levelList = GetLevelList(LevelProgression.Player);
			long num = ((levelList == null || levelList.Count == 0) ? 0 : levelList[levelList.Count - 1].XPRequired);
			if (num > 0 && !OverrideMaxExperiencePointsPlayer.Equals(num))
			{
				OverrideMaxExperiencePointsPlayer.SetValue(num);
			}
			if (EnableDinoLevelProgressions)
			{
				levelList = GetLevelList(LevelProgression.Dino);
				num = ((levelList == null || levelList.Count == 0) ? 0 : levelList[levelList.Count - 1].XPRequired);
				if (num > 0 && !OverrideMaxExperiencePointsDino.Equals(num))
				{
					OverrideMaxExperiencePointsDino.SetValue(num);
				}
			}
		}
		progressCallback?.Invoke(0, _globalizer.GetResourceString("ProfileSave_ConstructingDinoInformation"));
		DinoSettings.RenderToModel();
		progressCallback?.Invoke(0, _globalizer.GetResourceString("ProfileSave_ConstructingEngramInformation"));
		EngramSettings.RenderToModel();
		if (Config.Default.SectionMapSpawnerOverridesEnabled)
		{
			progressCallback?.Invoke(0, _globalizer.GetResourceString("ProfileSave_ConstructingMapSpawnerInformation"));
			NPCSpawnSettings.RenderToModel();
		}
		if (Config.Default.SectionSupplyCrateOverridesEnabled)
		{
			progressCallback?.Invoke(0, _globalizer.GetResourceString("ProfileSave_ConstructingSupplyCrateInformation"));
			ConfigOverrideSupplyCrateItems.RenderToModel();
		}
		if (Config.Default.SectionExcludeItemIndicesOverridesEnabled)
		{
			progressCallback?.Invoke(0, _globalizer.GetResourceString("ProfileSave_ConstructingExcludeItemIndicesInformation"));
			ExcludeItemIndices.RenderToModel();
		}
		if (Config.Default.SectionCraftingOverridesEnabled)
		{
			progressCallback?.Invoke(0, _globalizer.GetResourceString("ProfileSave_ConstructingCraftingOverridesInformation"));
			ConfigOverrideItemCraftingCosts.RenderToModel();
		}
		if (Config.Default.SectionStackSizeOverridesEnabled)
		{
			progressCallback?.Invoke(0, _globalizer.GetResourceString("ProfileSave_ConstructingStackSizeInformation"));
			ConfigOverrideItemMaxQuantity.RenderToModel();
		}
		if (Config.Default.SectionPreventTransferOverridesEnabled)
		{
			progressCallback?.Invoke(0, _globalizer.GetResourceString("ProfileSave_ConstructingPreventTransferInformation"));
			PreventTransferForClassNames.RenderToModel();
		}
		if (!Config.Default.SectionPGMEnabled)
		{
			PGM_Enabled = false;
		}
		if (!Config.Default.SectionSOTFEnabled)
		{
			SOTF_Enabled = false;
		}
		progressCallback?.Invoke(0, _globalizer.GetResourceString("ProfileSave_SavingProfileFile"));
		SaveProfile();
		try
		{
			DestroyServerFilesWatcher();
			SaveServerFileAdministrators();
			SaveServerFileExclusive();
			SaveServerFileWhitelisted();
		}
		finally
		{
			SetupServerFilesWatcher();
		}
		progressCallback?.Invoke(0, _globalizer.GetResourceString("ProfileSave_SavingConfigFiles"));
		SaveConfigFiles();
		if (!string.Equals(GetProfileFile(), _lastSaveLocation, StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				if (File.Exists(_lastSaveLocation))
				{
					File.Delete(_lastSaveLocation);
				}
				string path = Path.ChangeExtension(_lastSaveLocation, Config.Default.ProfileExtension);
				if (File.Exists(path))
				{
					File.Delete(path);
				}
				string path2 = Path.ChangeExtension(_lastSaveLocation, null);
				if (Directory.Exists(path2))
				{
					Directory.Delete(path2, recursive: true);
				}
			}
			catch (IOException)
			{
			}
			_lastSaveLocation = GetProfileFile();
		}
		progressCallback?.Invoke(0, _globalizer.GetResourceString("ProfileSave_SavingLauncherFile"));
		SaveLauncher();
		progressCallback?.Invoke(0, _globalizer.GetResourceString("ProfileSave_CheckingWebAlarmFile"));
		UpdateWebAlarm();
		if (updateFolderPermissions)
		{
			progressCallback?.Invoke(0, _globalizer.GetResourceString("ProfileSave_CheckingDirectoryPermissions"));
			UpdateDirectoryPermissions();
		}
		if (updateSchedules)
		{
			progressCallback?.Invoke(0, _globalizer.GetResourceString("ProfileSave_CheckingScheduledTasks"));
			UpdateSchedules();
		}
	}

	public void SaveProfile()
	{
		JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
		jsonSerializerSettings.Converters.Add(new NullableValueConverter<int>());
		jsonSerializerSettings.Converters.Add(new NullableValueConverter<float>());
		JsonUtils.SerializeToFile(this, GetProfileFile(), jsonSerializerSettings);
	}

	public void SaveLauncher()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (LauncherArgsOverride)
		{
			stringBuilder.Append(LauncherArgs);
		}
		else
		{
			if (LauncherArgsPrefix && !string.IsNullOrWhiteSpace(LauncherArgs))
			{
				stringBuilder.AppendLine(LauncherArgs.Trim());
			}
			stringBuilder.Append("start");
			stringBuilder.Append(" \"" + ProfileName + "\"");
			if (Config.Default.ServerStartMinimized)
			{
				stringBuilder.Append(" /min");
			}
			stringBuilder.Append(" /" + ProcessPriority);
			if (ProcessAffinity > 0L && ProcessUtils.IsProcessorAffinityValid(ProcessAffinity))
			{
				stringBuilder.Append($" /affinity {ProcessAffinity:X}");
			}
			if (!LauncherArgsPrefix && !string.IsNullOrWhiteSpace(LauncherArgs))
			{
				stringBuilder.Append(" " + LauncherArgs.Trim());
			}
			stringBuilder.Append(" \"" + GetServerExeFile() + "\"");
			stringBuilder.Append(" " + GetServerArgs());
		}
		Directory.CreateDirectory(Path.GetDirectoryName(GetLauncherFile()));
		File.WriteAllText(GetLauncherFile(), stringBuilder.ToString());
	}

	public void SaveConfigFiles()
	{
		string profileConfigDir_Old = GetProfileConfigDir_Old();
		if (Directory.Exists(profileConfigDir_Old))
		{
			SecurityUtils.SetDirectoryOwnershipForAllUsers(profileConfigDir_Old);
			try
			{
				Directory.Delete(profileConfigDir_Old, recursive: true);
			}
			catch (Exception)
			{
			}
		}
		string profileServerConfigDir = GetProfileServerConfigDir();
		Directory.CreateDirectory(profileServerConfigDir);
		SaveConfigFile(profileServerConfigDir);
	}

	public void SaveConfigFile(string profileIniDir, IEnumerable<Enum> exclusions = null)
	{
		if (exclusions == null)
		{
			exclusions = GetExclusions();
		}
		SystemIniFile systemIniFile = new SystemIniFile(profileIniDir);
		systemIniFile.Serialize(this, exclusions);
		List<string> list = (from s in systemIniFile.ReadSection(IniFiles.Game, IniSections.Game_ShooterGameMode)
			where !s.StartsWith("LevelExperienceRampOverrides=") && !s.StartsWith("OverridePlayerLevelEngramPoints=")
			select s).ToList();
		if (EnableLevelProgressions)
		{
			list.Add(PlayerLevels.ToINIValueForXP());
			if (EnableDinoLevelProgressions)
			{
				list.Add(DinoLevels.ToINIValueForXP());
			}
			list.AddRange(PlayerLevels.ToINIValuesForEngramPoints());
		}
		systemIniFile.WriteSection(IniFiles.Game, IniSections.Game_ShooterGameMode, list);
	}

	public bool UpdateDirectoryPermissions()
	{
		if (!SecurityUtils.IsAdministrator())
		{
			return true;
		}
		if (!SecurityUtils.SetDirectoryOwnershipForAllUsers(InstallDirectory))
		{
			Logger.Debug("Unable to set directory permissions for " + InstallDirectory + ".");
			return false;
		}
		return true;
	}

	public void UpdatePortsString()
	{
		PortsString = $"{ServerPort}, {ServerPeerPort}, {QueryPort}";
	}

	public bool UpdateSchedules()
	{
		SaveLauncher();
		if (!SecurityUtils.IsAdministrator())
		{
			return true;
		}
		string profileKey = GetProfileKey();
		if (!TaskSchedulerUtils.ScheduleAutoStart(profileKey, null, EnableAutoStart, GetLauncherFile(), ProfileName, AutoStartOnLogin, Config.Default.TaskSchedulerUsername, Config.Default.TaskSchedulerPassword, Config.Default.AutoStart_TaskPriority))
		{
			return false;
		}
		string location = Assembly.GetEntryAssembly().Location;
		if (!TaskSchedulerUtils.ScheduleAutoShutdown(profileKey, "#1", location, (!EnableAutoShutdown1) ? ((TimeSpan?)null) : (TimeSpan.TryParseExact(AutoShutdownTime1, "g", null, out var result) ? new TimeSpan?(result) : ((TimeSpan?)null)), ShutdownDaysOfTheWeek1, ProfileName, TaskSchedulerUtils.ShutdownType.Shutdown1, Config.Default.AutoShutdown_TaskPriority))
		{
			return false;
		}
		if (!TaskSchedulerUtils.ScheduleAutoShutdown(profileKey, "#2", location, (!EnableAutoShutdown2) ? ((TimeSpan?)null) : (TimeSpan.TryParseExact(AutoShutdownTime2, "g", null, out result) ? new TimeSpan?(result) : ((TimeSpan?)null)), ShutdownDaysOfTheWeek2, ProfileName, TaskSchedulerUtils.ShutdownType.Shutdown2, Config.Default.AutoShutdown_TaskPriority))
		{
			return false;
		}
		return true;
	}

	private void UpdateWebAlarm()
	{
		string path = Path.Combine(InstallDirectory, Config.Default.SavedRelativePath, Config.Default.WebAlarmFile);
		try
		{
			if (EnableWebAlarm)
			{
				if (!Directory.Exists(Path.GetDirectoryName(path)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(path));
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(WebAlarmKey ?? "");
				stringBuilder.AppendLine(WebAlarmUrl ?? "");
				File.WriteAllText(path, stringBuilder.ToString());
			}
			else if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_WebAlarmErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	public bool Validate(bool forceValidate, out string validationMessage)
	{
		validationMessage = string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		string value = (SOTF_Enabled ? Config.Default.AppId_SotF : Config.Default.AppId);
		if (ServerPort < 0 || ServerPort > 65535)
		{
			string value2 = _globalizer.GetResourceString("ProfileValidation_ServerPort")?.Replace("{PortMinimum}", ((ushort)0).ToString()).Replace("{PortMaximum}", ushort.MaxValue.ToString());
			stringBuilder.AppendLine(value2);
		}
		if (ServerPeerPort < 0 || ServerPeerPort > 65535)
		{
			string value3 = _globalizer.GetResourceString("ProfileValidation_ServerPeerPort")?.Replace("{PortMinimum}", ((ushort)0).ToString()).Replace("{PortMaximum}", ushort.MaxValue.ToString());
			stringBuilder.AppendLine(value3);
		}
		if (QueryPort < 0 || QueryPort > 65535)
		{
			string value4 = _globalizer.GetResourceString("ProfileValidation_QueryPort")?.Replace("{PortMinimum}", ((ushort)0).ToString()).Replace("{PortMaximum}", ushort.MaxValue.ToString());
			stringBuilder.AppendLine(value4);
		}
		if (RCONPort < 0 || RCONPort > 65535)
		{
			string value5 = _globalizer.GetResourceString("ProfileValidation_RconPort")?.Replace("{PortMinimum}", ((ushort)0).ToString()).Replace("{PortMaximum}", ushort.MaxValue.ToString());
			stringBuilder.AppendLine(value5);
		}
		if (forceValidate || Config.Default.ValidateProfileOnServerStart)
		{
			string serverMapModId = GetProfileMapModId(this);
			string profileMapName = GetProfileMapName(this);
			List<string> modIdList = ModUtils.GetModIdList(ServerModIds);
			modIdList = ModUtils.ValidateModList(modIdList);
			List<string> list = new List<string>();
			if (!string.IsNullOrWhiteSpace(serverMapModId))
			{
				list.Add(serverMapModId);
			}
			if (!string.IsNullOrWhiteSpace(TotalConversionModId))
			{
				list.Add(TotalConversionModId);
			}
			list.AddRange(modIdList);
			list = ModUtils.ValidateModList(list);
			PublishedFileDetailsResponse steamModDetails = SteamUtils.GetSteamModDetails(list);
			if (string.IsNullOrWhiteSpace(ServerMap))
			{
				string resourceString = _globalizer.GetResourceString("ProfileValidation_MapNameBlank");
				stringBuilder.AppendLine(resourceString);
			}
			string text = Path.Combine(InstallDirectory, Config.Default.ServerBinaryRelativePath);
			string path = Path.Combine(text, Config.Default.ServerExe);
			if (!Directory.Exists(text))
			{
				string resourceString2 = _globalizer.GetResourceString("ProfileValidation_ServerNotDownloaded");
				stringBuilder.AppendLine(resourceString2);
			}
			else if (!File.Exists(path))
			{
				string value6 = _globalizer.GetResourceString("ProfileValidation_ServerExeNotDownloaded")?.Replace("{ServerExe}", Config.Default.ServerExe);
				stringBuilder.AppendLine(value6);
			}
			else if (!GetServerAppId().Equals(value))
			{
				string resourceString3 = _globalizer.GetResourceString("ProfileValidation_ServerDifferentApplication");
				stringBuilder.AppendLine(resourceString3);
			}
			if (!string.IsNullOrWhiteSpace(serverMapModId))
			{
				string modPath = ModUtils.GetModPath(InstallDirectory, serverMapModId);
				if (!Directory.Exists(modPath))
				{
					string resourceString4 = _globalizer.GetResourceString("ProfileValidation_MapModNotDownloaded");
					stringBuilder.AppendLine(resourceString4);
				}
				else if (!File.Exists(modPath + ".mod"))
				{
					string resourceString5 = _globalizer.GetResourceString("ProfileValidation_MapModFileNotDownloaded");
					stringBuilder.AppendLine(resourceString5);
				}
				else
				{
					string modType = ModUtils.GetModType(InstallDirectory, serverMapModId);
					if (modType == "0")
					{
						string resourceString6 = _globalizer.GetResourceString("ProfileValidation_MapModFileInvalid");
						stringBuilder.AppendLine(resourceString6);
					}
					else if (modType != "2")
					{
						string resourceString7 = _globalizer.GetResourceString("ProfileValidation_MapModInvalid");
						stringBuilder.AppendLine(resourceString7);
					}
					else if (list.Contains(serverMapModId))
					{
						string mapName = ModUtils.GetMapName(InstallDirectory, serverMapModId);
						if (string.IsNullOrWhiteSpace(mapName))
						{
							string resourceString8 = _globalizer.GetResourceString("ProfileValidation_MapModNameInvalid");
							stringBuilder.AppendLine(resourceString8);
						}
						else if (!mapName.Equals(profileMapName))
						{
							string resourceString9 = _globalizer.GetResourceString("ProfileValidation_MapModNameMismatch");
							stringBuilder.AppendLine(resourceString9);
						}
						else
						{
							PublishedFileDetail publishedFileDetail = steamModDetails?.publishedfiledetails?.FirstOrDefault((PublishedFileDetail d) => d.publishedfileid.Equals(serverMapModId));
							if (publishedFileDetail != null && publishedFileDetail.consumer_app_id != null)
							{
								if (!publishedFileDetail.consumer_app_id.Equals(value))
								{
									string resourceString10 = _globalizer.GetResourceString("ProfileValidation_MapModDifferentApplication");
									stringBuilder.AppendLine(resourceString10);
								}
								else if (!ModUtils.GetModLatestTime(ModUtils.GetLatestModTimeFile(InstallDirectory, serverMapModId)).Equals(publishedFileDetail.time_updated))
								{
									string resourceString11 = _globalizer.GetResourceString("ProfileValidation_MapModOutdated");
									stringBuilder.AppendLine(resourceString11);
								}
							}
							else
							{
								string resourceString12 = _globalizer.GetResourceString("ProfileValidation_MapModSteamError");
								stringBuilder.AppendLine(resourceString12);
							}
						}
					}
				}
			}
			if (!string.IsNullOrWhiteSpace(TotalConversionModId))
			{
				string modPath2 = ModUtils.GetModPath(InstallDirectory, TotalConversionModId);
				if (!Directory.Exists(modPath2))
				{
					string resourceString13 = _globalizer.GetResourceString("ProfileValidation_TCModNotDownloaded");
					stringBuilder.AppendLine(resourceString13);
				}
				else if (!File.Exists(modPath2 + ".mod"))
				{
					string resourceString14 = _globalizer.GetResourceString("ProfileValidation_TCModFileNotDownloaded");
					stringBuilder.AppendLine(resourceString14);
				}
				else
				{
					string modType2 = ModUtils.GetModType(InstallDirectory, TotalConversionModId);
					if (modType2 == "0")
					{
						string resourceString15 = _globalizer.GetResourceString("ProfileValidation_TCModFileInvalid");
						stringBuilder.AppendLine(resourceString15);
					}
					else if (modType2 != "3")
					{
						string resourceString16 = _globalizer.GetResourceString("ProfileValidation_TCModInvalid");
						stringBuilder.AppendLine(resourceString16);
					}
					else if (list.Contains(TotalConversionModId))
					{
						string mapName2 = ModUtils.GetMapName(InstallDirectory, TotalConversionModId);
						if (string.IsNullOrWhiteSpace(mapName2))
						{
							string resourceString17 = _globalizer.GetResourceString("ProfileValidation_TCModNameInvalid");
							stringBuilder.AppendLine(resourceString17);
						}
						else if (!mapName2.Equals(profileMapName))
						{
							string resourceString18 = _globalizer.GetResourceString("ProfileValidation_TCModNameMismatch");
							stringBuilder.AppendLine(resourceString18);
						}
						else
						{
							PublishedFileDetail publishedFileDetail2 = steamModDetails?.publishedfiledetails?.FirstOrDefault((PublishedFileDetail d) => d.publishedfileid.Equals(TotalConversionModId));
							if (publishedFileDetail2 != null && publishedFileDetail2.consumer_app_id != null)
							{
								if (!publishedFileDetail2.consumer_app_id.Equals(value))
								{
									string resourceString19 = _globalizer.GetResourceString("ProfileValidation_TCModDifferentApplication");
									stringBuilder.AppendLine(resourceString19);
								}
								else if (!ModUtils.GetModLatestTime(ModUtils.GetLatestModTimeFile(InstallDirectory, TotalConversionModId)).Equals(publishedFileDetail2.time_updated))
								{
									string resourceString20 = _globalizer.GetResourceString("ProfileValidation_TCModOutdated");
									stringBuilder.AppendLine(resourceString20);
								}
							}
							else
							{
								string resourceString21 = _globalizer.GetResourceString("ProfileValidation_TCModSteamError");
								stringBuilder.AppendLine(resourceString21);
							}
						}
					}
				}
			}
			foreach (string modId in modIdList)
			{
				string modPath3 = ModUtils.GetModPath(InstallDirectory, modId);
				if (!Directory.Exists(modPath3))
				{
					string value7 = _globalizer.GetResourceString("ProfileValidation_ModNotDownloaded")?.Replace("{modId}", modId);
					stringBuilder.AppendLine(value7);
					continue;
				}
				if (!File.Exists(modPath3 + ".mod"))
				{
					string value8 = _globalizer.GetResourceString("ProfileValidation_ModFileNotDownloaded")?.Replace("{modId}", modId);
					stringBuilder.AppendLine(value8);
					continue;
				}
				PublishedFileDetail publishedFileDetail3 = steamModDetails?.publishedfiledetails?.FirstOrDefault((PublishedFileDetail d) => d.publishedfileid.Equals(modId));
				if (publishedFileDetail3 != null && publishedFileDetail3.consumer_app_id != null)
				{
					if (!publishedFileDetail3.consumer_app_id.Equals(value))
					{
						string value9 = _globalizer.GetResourceString("ProfileValidation_ModDifferentApplication")?.Replace("modId", modId);
						stringBuilder.AppendLine(value9);
						continue;
					}
					int modLatestTime = ModUtils.GetModLatestTime(ModUtils.GetLatestModTimeFile(InstallDirectory, modId));
					if (modLatestTime == 0 || !modLatestTime.Equals(publishedFileDetail3.time_updated))
					{
						string value10 = _globalizer.GetResourceString("ProfileValidation_ModOutdated")?.Replace("{modId}", modId);
						stringBuilder.AppendLine(value10);
					}
				}
				else
				{
					string value11 = _globalizer.GetResourceString("ProfileValidation_ModSteamError")?.Replace("{modId}", modId);
					stringBuilder.AppendLine(value11);
				}
			}
		}
		validationMessage = stringBuilder.ToString();
		return string.IsNullOrWhiteSpace(validationMessage);
	}

	public string ToOutputString()
	{
		return JsonUtils.Serialize(this);
	}

	public int RestoreSaveFiles(string restoreFile, bool isArchiveFile, bool restoreAll)
	{
		if (string.IsNullOrWhiteSpace(restoreFile) || !File.Exists(restoreFile))
		{
			throw new FileNotFoundException(_globalizer.GetResourceString("RestoreSaveFiles_BackupFileNotFound"), restoreFile);
		}
		string profileSavePath = GetProfileSavePath(this);
		if (!Directory.Exists(profileSavePath))
		{
			throw new DirectoryNotFoundException(_globalizer.GetResourceString("RestoreSaveFiles_SaveFolderNotFound")?.Replace("{saveFolder}", profileSavePath));
		}
		string text = GetProfileMapFileName(this) + Config.Default.MapExtension;
		string profileSaveGamesPath = GetProfileSaveGamesPath(this);
		if (isArchiveFile && !ZipUtils.DoesFileExist(restoreFile, text))
		{
			throw new Exception(_globalizer.GetResourceString("RestoreSaveFiles_MissingWorldSaveFile"));
		}
		ServerApp serverApp = new ServerApp(resetStartTime: true);
		serverApp.BackupWorldFile = false;
		serverApp.DeleteOldBackupFiles = false;
		serverApp.SendAlerts = false;
		serverApp.SendEmails = false;
		serverApp.OutputLogs = false;
		serverApp.CreateServerBackupArchiveFile(null, ServerProfileSnapshot.Create(this));
		string text2 = IOUtils.NormalizePath(Path.Combine(profileSavePath, text));
		FileInfo fileInfo = new FileInfo(restoreFile);
		int num = 0;
		if (isArchiveFile)
		{
			List<string> list = new List<string>();
			List<string> list2 = new List<string> { text2 };
			if (restoreAll)
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(profileSavePath);
				string searchPattern = "*" + Config.Default.PlayerFileExtension;
				FileInfo[] files = directoryInfo.GetFiles(searchPattern, SearchOption.TopDirectoryOnly);
				foreach (FileInfo fileInfo2 in files)
				{
					list2.Add(fileInfo2.FullName);
				}
				string searchPattern2 = "*" + Config.Default.TribeFileExtension;
				files = directoryInfo.GetFiles(searchPattern2, SearchOption.TopDirectoryOnly);
				foreach (FileInfo fileInfo3 in files)
				{
					list2.Add(fileInfo3.FullName);
				}
				string searchPattern3 = "*" + Config.Default.TributeTribeFileExtension;
				files = directoryInfo.GetFiles(searchPattern3, SearchOption.TopDirectoryOnly);
				foreach (FileInfo fileInfo4 in files)
				{
					list2.Add(fileInfo4.FullName);
				}
				if (Directory.Exists(profileSaveGamesPath) && ZipUtils.DoesFolderExist(restoreFile, Config.Default.SaveGamesRelativePath))
				{
					list.Add(profileSaveGamesPath);
				}
			}
			foreach (string item in list2)
			{
				try
				{
					File.Delete(item);
				}
				catch
				{
				}
			}
			foreach (string item2 in list)
			{
				try
				{
					Directory.Delete(item2, recursive: true);
				}
				catch
				{
				}
			}
			if (restoreAll)
			{
				num += ZipUtils.ExtractFiles(restoreFile, profileSavePath);
				if (ZipUtils.DoesFolderExist(restoreFile, Config.Default.SaveGamesRelativePath))
				{
					string directoryName = Path.GetDirectoryName(profileSaveGamesPath);
					num += ZipUtils.ExtractFiles(restoreFile, directoryName, Config.Default.SaveGamesRelativePath, recurseFolders: true);
				}
			}
			else
			{
				num += ZipUtils.ExtractAFile(restoreFile, text, profileSavePath);
			}
		}
		else
		{
			File.Copy(restoreFile, text2, overwrite: true);
			File.SetCreationTime(text2, fileInfo.CreationTime);
			File.SetLastWriteTime(text2, fileInfo.LastWriteTime);
			File.SetLastAccessTime(text2, fileInfo.LastAccessTime);
			num = 1;
		}
		return num;
	}

	public void UpdateProfileToolTip()
	{
		ProfileToolTip = (ProfileName ?? string.Empty) + " (" + (ProfileID ?? string.Empty) + ")";
	}

	public void ValidateServerName()
	{
		ServerNameLength = Encoding.UTF8.GetByteCount(ServerName);
		ServerNameLengthToLong = ServerNameLength > 50;
	}

	public void ValidateMOTD()
	{
		MOTDLength = Encoding.UTF8.GetByteCount(MOTD);
		MOTDLengthToLong = MOTDLength > 1000;
		MOTDLineCount = ((!string.IsNullOrWhiteSpace(MOTD)) ? MOTD.Split(new string[1] { Environment.NewLine }, StringSplitOptions.None).Length : 0);
		MOTDLineCountToLong = MOTDLineCount > 7;
	}

	private void ClearNullableValue(DependencyProperty dp)
	{
		SetValue(dp, (dp.DefaultMetadata.DefaultValue as INullableValue)?.Clone());
	}

	private void SetNullableValue(DependencyProperty dp, object value)
	{
		SetValue(dp, (value as INullableValue)?.Clone());
	}

	public void ExportDinoLevels(string fileName)
	{
		if (string.IsNullOrWhiteSpace(fileName))
		{
			return;
		}
		LevelList levelList = GetLevelList(LevelProgression.Dino);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Level item in levelList)
		{
			stringBuilder.AppendLine($"{item.LevelIndex}{';'}{item.XPRequired}");
		}
		File.WriteAllText(fileName, stringBuilder.ToString());
	}

	public void ExportPlayerLevels(string fileName)
	{
		if (string.IsNullOrWhiteSpace(fileName))
		{
			return;
		}
		LevelList levelList = GetLevelList(LevelProgression.Player);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Level item in levelList)
		{
			stringBuilder.AppendLine($"{item.LevelIndex}{';'}{item.XPRequired}{';'}{item.EngramPoints}");
		}
		File.WriteAllText(fileName, stringBuilder.ToString());
	}

	public void ImportDinoLevels(string fileName)
	{
		if (string.IsNullOrWhiteSpace(fileName) && !File.Exists(fileName))
		{
			return;
		}
		CsvParserOptions options = new CsvParserOptions(skipHeader: false, ';');
		CsvDinoLevelMapping mapping = new CsvDinoLevelMapping();
		List<CsvMappingResult<ImportLevel>> list = new CsvParser<ImportLevel>(options, mapping).ReadFromFile(fileName, Encoding.ASCII).ToList();
		if (list.Any((CsvMappingResult<ImportLevel> r) => !r.IsValid))
		{
			CsvMappingResult<ImportLevel> csvMappingResult = list.First((CsvMappingResult<ImportLevel> r) => r.Error != null);
			throw new Exception($"Import error occured in column {csvMappingResult.Error.ColumnIndex} with a value of {csvMappingResult.Error.Value}");
		}
		LevelList levelList = GetLevelList(LevelProgression.Dino);
		levelList.Clear();
		foreach (CsvMappingResult<ImportLevel> item in list)
		{
			levelList.Add(item.Result.AsLevel());
		}
		levelList.UpdateTotals();
	}

	public void ImportPlayerLevels(string fileName)
	{
		if (string.IsNullOrWhiteSpace(fileName) && !File.Exists(fileName))
		{
			return;
		}
		CsvParserOptions options = new CsvParserOptions(skipHeader: false, ';');
		CsvPlayerLevelMapping mapping = new CsvPlayerLevelMapping();
		List<CsvMappingResult<ImportLevel>> list = new CsvParser<ImportLevel>(options, mapping).ReadFromFile(fileName, Encoding.ASCII).ToList();
		if (list.Any((CsvMappingResult<ImportLevel> r) => !r.IsValid))
		{
			CsvMappingResult<ImportLevel> csvMappingResult = list.First((CsvMappingResult<ImportLevel> r) => r.Error != null);
			throw new Exception($"Import error occured in column {csvMappingResult.Error.ColumnIndex} with a value of {csvMappingResult.Error.Value}");
		}
		LevelList levelList = GetLevelList(LevelProgression.Player);
		levelList.Clear();
		foreach (CsvMappingResult<ImportLevel> item in list)
		{
			levelList.Add(item.Result.AsLevel());
		}
		levelList.UpdateTotals();
	}

	public void ClearLevelProgression(LevelProgression levelProgression)
	{
		LevelList levelList = GetLevelList(levelProgression);
		levelList.Clear();
		levelList.Add(new Level
		{
			LevelIndex = 0,
			XPRequired = 1L,
			EngramPoints = 0L
		});
		levelList.UpdateTotals();
	}

	public void RandomizePGMSettings()
	{
		Random random = new Random(DateTime.Now.Millisecond);
		PGM_Terrain.MapSeed = random.Next(1, 999);
		PGM_Terrain.WaterFrequency = (float)Math.Round(random.NextDouble() * 5.0, 5);
		PGM_Terrain.MountainsFrequency = (float)Math.Round(random.NextDouble() * 10.0, 5);
		if (PGM_Terrain.MountainsFrequency < 3f)
		{
			PGM_Terrain.MountainsFrequency += 3f;
		}
		PGM_Terrain.MountainsSlope = (float)Math.Round(random.NextDouble() + 0.30000001192092896, 5);
		if (PGM_Terrain.MountainsSlope < 0.5f)
		{
			PGM_Terrain.MountainsSlope += 0.5f;
		}
		PGM_Terrain.MountainsHeight = (float)Math.Round(random.NextDouble() + 0.30000001192092896, 5);
		if (PGM_Terrain.MountainsHeight < 0.5f)
		{
			PGM_Terrain.MountainsHeight += 0.5f;
		}
		PGM_Terrain.SnowBiomeSize = (float)Math.Round(random.NextDouble(), 5);
		PGM_Terrain.RedWoodBiomeSize = (float)Math.Round(random.NextDouble(), 5);
		if (PGM_Terrain.RedWoodBiomeSize > 0.5f)
		{
			PGM_Terrain.RedWoodBiomeSize -= 0.5f;
		}
		PGM_Terrain.MountainBiomeStart = 0f - (float)Math.Round(random.NextDouble(), 5);
		PGM_Terrain.JungleBiomeStart = 0f - (float)Math.Round(random.NextDouble(), 5);
		PGM_Terrain.GrassDensity = (float)Math.Round((float)random.Next(80, 100) / 100.1f, 3);
		PGM_Terrain.JungleGrassDensity = (float)Math.Round((float)random.Next(2, 9) / 100.1f, 3);
		PGM_Terrain.MountainGrassDensity = (float)Math.Round((float)random.Next(3, 10) / 100.1f, 3);
		PGM_Terrain.RedwoodGrassDensity = (float)Math.Round((float)random.Next(5, 15) / 100.1f, 3);
		PGM_Terrain.SnowGrassDensity = (float)Math.Round((float)random.Next(10, 30) / 100.1f, 3);
		PGM_Terrain.SnowMountainGrassDensity = (float)Math.Round((float)random.Next(10, 20) / 100.1f, 3);
		PGM_Terrain.TreeDensity = (float)Math.Round((float)random.Next(11, 135) / 10000.1f, 3);
		PGM_Terrain.JungleTreeDensity = (float)Math.Round((float)random.Next(48, 83) / 100.1f, 3);
		PGM_Terrain.MountainsTreeDensity = (float)Math.Round((float)random.Next(9, 16) / 1000.1f, 3);
		PGM_Terrain.RedWoodTreeDensity = (float)Math.Round((float)random.Next(23, 51) / 100.1f, 3);
		PGM_Terrain.SnowTreeDensity = (float)Math.Round((float)random.Next(80, 100) / 100.1f, 3);
		PGM_Terrain.SnowMountainsTreeDensity = (float)Math.Round((float)random.Next(9, 16) / 1000.1f, 3);
		PGM_Terrain.ShoreTreeDensity = (float)Math.Round((float)random.Next(48, 83) / 1000.1f, 3);
		PGM_Terrain.SnowShoreTreeDensity = (float)Math.Round((float)random.Next(14, 31) / 1000.1f, 3);
		PGM_Terrain.InlandWaterObjectsDensity = (float)Math.Round((float)random.Next(36, 67) / 100.1f, 3);
		PGM_Terrain.UnderwaterObjectsDensity = (float)Math.Round((float)random.Next(36, 67) / 100.1f, 3);
	}

	public void ResetLevelProgressionToOfficial(LevelProgression levelProgression)
	{
		LevelList levelList = GetLevelList(levelProgression);
		levelList.Clear();
		switch (levelProgression)
		{
		case LevelProgression.Player:
			levelList.AddRange(GameData.LevelsPlayer);
			break;
		case LevelProgression.Dino:
			levelList.AddRange(GameData.LevelsDino);
			break;
		}
		levelList.UpdateTotals();
	}

	public void ResetProfileId()
	{
		ProfileID = Guid.NewGuid().ToString();
	}

	public void ResetBanlist()
	{
		ClearValue(EnableBanListURLProperty);
		ClearValue(BanListURLProperty);
	}

	public void ResetMapName(string mapName)
	{
		ServerMap = mapName;
	}

	public void ResetOverrideMaxExperiencePointsDino()
	{
		OverrideMaxExperiencePointsDino.SetValue(GameData.DefaultMaxExperiencePointsDino);
	}

	public void ResetOverrideMaxExperiencePointsPlayer()
	{
		OverrideMaxExperiencePointsPlayer.SetValue(GameData.DefaultMaxExperiencePointsPlayer);
	}

	public void ResetRCONWindowExtents()
	{
		ClearValue(RCONWindowExtentsProperty);
	}

	public void ResetServerOptions()
	{
		ClearValue(CultureProperty);
		ClearValue(DisableValveAntiCheatSystemProperty);
		ClearValue(DisablePlayerMovePhysicsOptimizationProperty);
		ClearValue(DisableAntiSpeedHackDetectionProperty);
		ClearValue(SpeedHackBiasProperty);
		ClearValue(UseBattlEyeProperty);
		ClearValue(ForceRespawnDinosProperty);
		ClearValue(EnableServerAutoForceRespawnWildDinosIntervalProperty);
		ClearValue(ServerAutoForceRespawnWildDinosIntervalProperty);
		ClearValue(EnableServerAdminLogsProperty);
		ClearValue(MaxTribeLogsProperty);
		ClearValue(ForceDirectX10Property);
		ClearValue(ForceShaderModel4Property);
		ClearValue(ForceLowMemoryProperty);
		ClearValue(ForceNoManSkyProperty);
		ClearValue(UseNoMemoryBiasProperty);
		ClearValue(UseNoHangDetectionProperty);
		ClearValue(ServerAllowAnselProperty);
		ClearValue(StructureMemoryOptimizationsProperty);
		ClearValue(UseStructureStasisGridProperty);
		ClearValue(NoUnderMeshCheckingProperty);
		ClearValue(NoUnderMeshKillingProperty);
		ClearValue(NoDinosProperty);
		ClearValue(UseVivoxProperty);
		ClearValue(AllowSharedConnectionsProperty);
		ClearValue(CrossplayProperty);
		ClearValue(EpicOnlyProperty);
		ClearValue(EnablePublicIPForEpicProperty);
		ClearValue(OutputServerLogProperty);
		ClearValue(SecureSendArKPayloadProperty);
		ClearValue(UseItemDupeCheckProperty);
		ClearValue(UseSecureSpawnRulesProperty);
		ClearValue(AltSaveDirectoryNameProperty);
		ClearValue(CrossArkClusterIdProperty);
		ClearValue(ClusterDirOverrideProperty);
	}

	public void ResetServerBadWordFilterOptions()
	{
		ClearValue(EnableBadWordListURLProperty);
		ClearValue(EnableBadWordWhiteListURLProperty);
		ClearValue(BadWordListURLProperty);
		ClearValue(BadWordWhiteListURLProperty);
		ClearValue(FilterTribeNamesProperty);
		ClearValue(FilterCharacterNamesProperty);
		ClearValue(FilterChatProperty);
	}

	public void ResetServerLogOptions()
	{
		ClearValue(EnableServerAdminLogsProperty);
		ClearValue(MaxTribeLogsProperty);
		ClearValue(ServerAdminLogsIncludeTribeLogsProperty);
		ClearValue(ServerRCONOutputTribeLogsProperty);
		ClearValue(NotifyAdminCommandsInChatProperty);
		ClearValue(TribeLogDestroyedEnemyStructuresProperty);
		ClearValue(AllowHideDamageSourceFromLogsProperty);
	}

	public void ResetAdministrationSection()
	{
		ClearValue(ServerNameProperty);
		ClearValue(ServerPasswordProperty);
		ClearValue(AdminPasswordProperty);
		ClearValue(SpectatorPasswordProperty);
		ClearValue(ServerPortProperty);
		ClearValue(ServerPeerPortProperty);
		ClearValue(QueryPortProperty);
		ClearValue(ServerIPProperty);
		UpdatePortsString();
		ClearValue(EnableBanListURLProperty);
		ClearValue(BanListURLProperty);
		ClearValue(EnableCustomDynamicConfigUrlProperty);
		ClearValue(CustomDynamicConfigUrlProperty);
		ClearValue(EnableCustomLiveTuningUrlProperty);
		ClearValue(CustomLiveTuningUrlProperty);
		ClearValue(MaxPlayersProperty);
		ClearNullableValue(KickIdlePlayersPeriodProperty);
		ClearValue(RCONEnabledProperty);
		ClearValue(RCONPortProperty);
		ClearValue(RCONServerGameLogBufferProperty);
		ClearValue(AdminLoggingProperty);
		ClearValue(ServerMapProperty);
		ClearValue(TotalConversionModIdProperty);
		ClearValue(ServerModIdsProperty);
		ClearValue(EnableExtinctionEventProperty);
		ClearValue(ExtinctionEventTimeIntervalProperty);
		ClearValue(ExtinctionEventUTCProperty);
		ClearValue(AutoSavePeriodMinutesProperty);
		ClearValue(MaxNumOfSaveBackupsProperty);
		ClearValue(MOTDProperty);
		ClearValue(MOTDDurationProperty);
		ClearNullableValue(MOTDIntervalProperty);
		ResetServerOptions();
		ResetServerBadWordFilterOptions();
		ResetServerLogOptions();
		ClearValue(EnableWebAlarmProperty);
		ClearValue(WebAlarmKeyProperty);
		ClearValue(WebAlarmUrlProperty);
		ClearValue(CrossArkClusterIdProperty);
		ClearValue(ClusterDirOverrideProperty);
		ClearValue(ProcessPriorityProperty);
		ClearValue(ProcessAffinityProperty);
		ClearValue(AdditionalArgsProperty);
		ClearValue(LauncherArgsOverrideProperty);
		ClearValue(LauncherArgsPrefixProperty);
		ClearValue(LauncherArgsProperty);
		ClearValue(NewSaveFormatProperty);
		ClearValue(UseStoreProperty);
		ClearValue(BackupTransferPlayerDatasProperty);
	}

	public void ResetChatAndNotificationSection()
	{
		ClearValue(EnableGlobalVoiceChatProperty);
		ClearValue(EnableProximityChatProperty);
		ClearValue(EnablePlayerLeaveNotificationsProperty);
		ClearValue(EnablePlayerJoinedNotificationsProperty);
	}

	public void ResetCraftingOverridesSection()
	{
		ConfigOverrideItemCraftingCosts = new CraftingOverrideList("ConfigOverrideItemCraftingCosts");
		ConfigOverrideItemCraftingCosts.Reset();
	}

	public void ResetCustomLevelsSection()
	{
		ClearNullableValue(OverrideMaxExperiencePointsPlayerProperty);
		ClearNullableValue(OverrideMaxExperiencePointsDinoProperty);
		ClearValue(EnableLevelProgressionsProperty);
		ClearValue(EnableDinoLevelProgressionsProperty);
		PlayerLevels = new LevelList();
		ResetLevelProgressionToOfficial(LevelProgression.Player);
		DinoLevels = new LevelList();
		ResetLevelProgressionToOfficial(LevelProgression.Dino);
	}

	public void ResetDinoSettingsSection()
	{
		ClearValue(DinoDamageMultiplierProperty);
		ClearValue(TamedDinoDamageMultiplierProperty);
		ClearValue(DinoResistanceMultiplierProperty);
		ClearValue(TamedDinoResistanceMultiplierProperty);
		ClearValue(DinoCharacterFoodDrainMultiplierProperty);
		ClearValue(DinoCharacterStaminaDrainMultiplierProperty);
		ClearValue(DinoCharacterHealthRecoveryMultiplierProperty);
		ClearValue(DinoHarvestingDamageMultiplierProperty);
		ClearValue(DinoTurretDamageMultiplierProperty);
		ClearValue(AllowRaidDinoFeedingProperty);
		ClearValue(RaidDinoCharacterFoodDrainMultiplierProperty);
		ClearValue(EnableAllowCaveFlyersProperty);
		ClearValue(AllowFlyingStaminaRecoveryProperty);
		ClearValue(AllowFlyerSpeedLevelingProperty);
		ClearValue(PreventMateBoostProperty);
		ClearValue(DisableDinoDecayPvEProperty);
		ClearValue(DisableDinoDecayPvPProperty);
		ClearValue(AutoDestroyDecayedDinosProperty);
		ClearValue(UseDinoLevelUpAnimationsProperty);
		ClearValue(PvEDinoDecayPeriodMultiplierProperty);
		ClearValue(AllowMultipleAttachedC4Property);
		ClearValue(AllowUnclaimDinosProperty);
		ClearValue(DisableDinoRidingProperty);
		ClearValue(DisableDinoTamingProperty);
		ClearValue(DisableDinoBreedingProperty);
		ClearValue(MaxTamedDinosProperty);
		ClearValue(MaxPersonalTamedDinosProperty);
		ClearValue(PersonalTamedDinosSaddleStructureCostProperty);
		ClearValue(UseTameLimitForStructuresOnlyProperty);
		ClearValue(EnableForceCanRideFliersProperty);
		ClearValue(ForceCanRideFliersProperty);
		ClearValue(MatingIntervalMultiplierProperty);
		ClearValue(MatingSpeedMultiplierProperty);
		ClearValue(EggHatchSpeedMultiplierProperty);
		ClearValue(BabyMatureSpeedMultiplierProperty);
		ClearValue(BabyFoodConsumptionSpeedMultiplierProperty);
		ClearValue(DisableImprintDinoBuffProperty);
		ClearValue(AllowAnyoneBabyImprintCuddleProperty);
		ClearValue(BabyImprintingStatScaleMultiplierProperty);
		ClearValue(BabyImprintAmountMultiplierProperty);
		ClearValue(BabyCuddleIntervalMultiplierProperty);
		ClearValue(BabyCuddleGracePeriodMultiplierProperty);
		ClearValue(BabyCuddleLoseImprintQualitySpeedMultiplierProperty);
		ClearNullableValue(ImprintlimitProperty);
		ClearValue(WildDinoCharacterFoodDrainMultiplierProperty);
		ClearValue(TamedDinoCharacterFoodDrainMultiplierProperty);
		ClearValue(WildDinoTorporDrainMultiplierProperty);
		ClearValue(TamedDinoTorporDrainMultiplierProperty);
		ClearValue(PassiveTameIntervalMultiplierProperty);
		PerLevelStatsMultiplier_DinoWild = new StatsMultiplierFloatArray("PerLevelStatsMultiplier_DinoWild", GameData.GetPerLevelStatsMultipliers_DinoWild, GameData.GetStatMultiplierInclusions_DinoWildPerLevel(), onlyWriteNonDefaults: true);
		PerLevelStatsMultiplier_DinoTamed = new StatsMultiplierFloatArray("PerLevelStatsMultiplier_DinoTamed", GameData.GetPerLevelStatsMultipliers_DinoTamed, GameData.GetStatMultiplierInclusions_DinoTamedPerLevel(), onlyWriteNonDefaults: true);
		PerLevelStatsMultiplier_DinoTamed_Add = new StatsMultiplierFloatArray("PerLevelStatsMultiplier_DinoTamed_Add", GameData.GetPerLevelStatsMultipliers_DinoTamedAdd, GameData.GetStatMultiplierInclusions_DinoTamedAdd(), onlyWriteNonDefaults: true);
		PerLevelStatsMultiplier_DinoTamed_Affinity = new StatsMultiplierFloatArray("PerLevelStatsMultiplier_DinoTamed_Affinity", GameData.GetPerLevelStatsMultipliers_DinoTamedAffinity, GameData.GetStatMultiplierInclusions_DinoTamedAffinity(), onlyWriteNonDefaults: true);
		MutagenLevelBoost = new StatsMultiplierIntegerArray("MutagenLevelBoost", GameData.GetPerLevelMutagenLevelBoost_DinoWild, GameData.GetMutagenLevelBoostInclusions_DinoWild(), onlyWriteNonDefaults: true);
		MutagenLevelBoost_Bred = new StatsMultiplierIntegerArray("MutagenLevelBoost_Bred", GameData.GetPerLevelMutagenLevelBoost_DinoTamed, GameData.GetMutagenLevelBoostInclusions_DinoTamed(), onlyWriteNonDefaults: true);
		DinoSpawnWeightMultipliers = new AggregateIniValueList<DinoSpawn>("DinoSpawnWeightMultipliers", GameData.GetDinoSpawns);
		PreventDinoTameClassNames = new StringIniValueList("PreventDinoTameClassNames", () => new string[0]);
		PreventBreedingForClassNames = new StringIniValueList("PreventBreedingForClassNames", () => new string[0]);
		NPCReplacements = new AggregateIniValueList<NPCReplacement>("NPCReplacements", GameData.GetNPCReplacements);
		TamedDinoClassDamageMultipliers = new AggregateIniValueList<ClassMultiplier>("TamedDinoClassDamageMultipliers", GameData.GetDinoMultipliers);
		TamedDinoClassResistanceMultipliers = new AggregateIniValueList<ClassMultiplier>("TamedDinoClassResistanceMultipliers", GameData.GetDinoMultipliers);
		DinoClassDamageMultipliers = new AggregateIniValueList<ClassMultiplier>("DinoClassDamageMultipliers", GameData.GetDinoMultipliers);
		DinoClassResistanceMultipliers = new AggregateIniValueList<ClassMultiplier>("DinoClassResistanceMultipliers", GameData.GetDinoMultipliers);
		DinoSettings = new DinoSettingsList(DinoSpawnWeightMultipliers, PreventDinoTameClassNames, PreventBreedingForClassNames, NPCReplacements, TamedDinoClassDamageMultipliers, TamedDinoClassResistanceMultipliers, DinoClassDamageMultipliers, DinoClassResistanceMultipliers);
		DinoSettings.RenderToView();
	}

	public void ResetDiscordBotSection()
	{
		ClearValue(DiscordChannelIdProperty);
		ClearValue(DiscordAliasProperty);
		ClearValue(AllowDiscordBackupProperty);
		ClearValue(AllowDiscordRestartProperty);
		ClearValue(AllowDiscordShutdownProperty);
		ClearValue(AllowDiscordStartProperty);
		ClearValue(AllowDiscordStopProperty);
		ClearValue(AllowDiscordUpdateProperty);
	}

	public void ResetEngramsSection()
	{
		ClearValue(AutoUnlockAllEngramsProperty);
		ClearValue(OnlyAllowSpecifiedEngramsProperty);
		OverrideNamedEngramEntries = new EngramEntryList("OverrideNamedEngramEntries");
		OverrideNamedEngramEntries.Reset();
		EngramEntryAutoUnlocks = new EngramAutoUnlockList("EngramEntryAutoUnlocks");
		EngramEntryAutoUnlocks.Reset();
		EngramSettings = new EngramSettingsList(OverrideNamedEngramEntries, EngramEntryAutoUnlocks);
	}

	public void ResetEnvironmentSection()
	{
		ClearValue(DinoCountMultiplierProperty);
		ClearValue(TamingSpeedMultiplierProperty);
		ClearValue(HarvestAmountMultiplierProperty);
		ClearValue(ResourcesRespawnPeriodMultiplierProperty);
		ClearValue(ResourceNoReplenishRadiusPlayersProperty);
		ClearValue(ResourceNoReplenishRadiusStructuresProperty);
		ClearValue(HarvestHealthMultiplierProperty);
		ClearValue(UseOptimizedHarvestingHealthProperty);
		ClearValue(ClampResourceHarvestDamageProperty);
		ClearValue(ClampItemSpoilingTimesProperty);
		ClearValue(BaseTemperatureMultiplierProperty);
		ClearValue(DayCycleSpeedScaleProperty);
		ClearValue(DayTimeSpeedScaleProperty);
		ClearValue(NightTimeSpeedScaleProperty);
		ClearValue(DisableWeatherFogProperty);
		ClearValue(GlobalSpoilingTimeMultiplierProperty);
		ClearValue(GlobalItemDecompositionTimeMultiplierProperty);
		ClearValue(GlobalCorpseDecompositionTimeMultiplierProperty);
		ClearValue(CropDecaySpeedMultiplierProperty);
		ClearValue(CropGrowthSpeedMultiplierProperty);
		ClearValue(LayEggIntervalMultiplierProperty);
		ClearValue(PoopIntervalMultiplierProperty);
		ClearValue(HairGrowthSpeedMultiplierProperty);
		ClearValue(CraftXPMultiplierProperty);
		ClearValue(GenericXPMultiplierProperty);
		ClearValue(HarvestXPMultiplierProperty);
		ClearValue(KillXPMultiplierProperty);
		ClearValue(SpecialXPMultiplierProperty);
		HarvestResourceItemAmountClassMultipliers = new ResourceClassMultiplierList("HarvestResourceItemAmountClassMultipliers", GameData.GetResourceMultipliers);
		HarvestResourceItemAmountClassMultipliers.Reset();
	}

	public void ResetHUDAndVisualsSection()
	{
		ClearValue(AllowCrosshairProperty);
		ClearValue(AllowHUDProperty);
		ClearValue(AllowThirdPersonViewProperty);
		ClearValue(AllowMapPlayerLocationProperty);
		ClearValue(AllowPVPGammaProperty);
		ClearValue(AllowPvEGammaProperty);
		ClearValue(ShowFloatingDamageTextProperty);
		ClearValue(AllowHitMarkersProperty);
	}

	public void ResetNPCSpawnOverridesSection()
	{
		ConfigAddNPCSpawnEntriesContainer = new NPCSpawnContainerList<NPCSpawnContainer>("ConfigAddNPCSpawnEntriesContainer", NPCSpawnContainerType.Add);
		ConfigAddNPCSpawnEntriesContainer.Reset();
		ConfigSubtractNPCSpawnEntriesContainer = new NPCSpawnContainerList<NPCSpawnContainer>("ConfigSubtractNPCSpawnEntriesContainer", NPCSpawnContainerType.Subtract);
		ConfigSubtractNPCSpawnEntriesContainer.Reset();
		ConfigOverrideNPCSpawnEntriesContainer = new NPCSpawnContainerList<NPCSpawnContainer>("ConfigOverrideNPCSpawnEntriesContainer", NPCSpawnContainerType.Override);
		ConfigOverrideNPCSpawnEntriesContainer.Reset();
		NPCSpawnSettings = new NPCSpawnSettingsList(ConfigAddNPCSpawnEntriesContainer, ConfigSubtractNPCSpawnEntriesContainer, ConfigOverrideNPCSpawnEntriesContainer);
	}

	public void ResetPGMSection()
	{
		ClearValue(PGM_EnabledProperty);
		ClearValue(PGM_NameProperty);
		PGM_Terrain = new PGMTerrain();
	}

	public void ResetPlayerSettings()
	{
		ClearValue(EnableFlyerCarryProperty);
		ClearValue(XPMultiplierProperty);
		ClearValue(PlayerDamageMultiplierProperty);
		ClearValue(PlayerResistanceMultiplierProperty);
		ClearValue(PlayerCharacterWaterDrainMultiplierProperty);
		ClearValue(PlayerCharacterFoodDrainMultiplierProperty);
		ClearValue(PlayerCharacterStaminaDrainMultiplierProperty);
		ClearValue(PlayerCharacterHealthRecoveryMultiplierProperty);
		ClearValue(PlayerHarvestingDamageMultiplierProperty);
		ClearValue(CraftingSkillBonusMultiplierProperty);
		ClearValue(MaxFallSpeedMultiplierProperty);
		PlayerBaseStatMultipliers = new StatsMultiplierFloatArray("PlayerBaseStatMultipliers", GameData.GetBaseStatMultipliers_Player, GameData.GetStatMultiplierInclusions_PlayerBase(), onlyWriteNonDefaults: true);
		PerLevelStatsMultiplier_Player = new StatsMultiplierFloatArray("PerLevelStatsMultiplier_Player", GameData.GetPerLevelStatsMultipliers_Player, GameData.GetStatMultiplierInclusions_PlayerPerLevel(), onlyWriteNonDefaults: true);
	}

	public void ResetPreventTransferOverridesSection()
	{
		PreventTransferForClassNames = new PreventTransferOverrideList("PreventTransferForClassNames");
		PreventTransferForClassNames.Reset();
	}

	public void ResetRulesSection()
	{
		ClearValue(EnableHardcoreProperty);
		ClearValue(EnablePVPProperty);
		ClearValue(EnableCreativeModeProperty);
		ClearValue(AllowCaveBuildingPvEProperty);
		ClearValue(DisableFriendlyFirePvPProperty);
		ClearValue(DisableFriendlyFirePvEProperty);
		ClearValue(AllowCaveBuildingPvPProperty);
		ClearValue(DisableRailgunPVPProperty);
		ClearValue(DisableLootCratesProperty);
		ClearValue(AllowCrateSpawnsOnTopOfStructuresProperty);
		ClearValue(EnableExtraStructurePreventionVolumesProperty);
		ClearValue(UseSingleplayerSettingsProperty);
		ClearValue(EnableDifficultyOverrideProperty);
		ClearValue(OverrideOfficialDifficultyProperty);
		ClearValue(DifficultyOffsetProperty);
		ClearValue(DestroyTamesOverLevelClampProperty);
		ClearValue(EnableTributeDownloadsProperty);
		ClearValue(PreventDownloadSurvivorsProperty);
		ClearValue(PreventDownloadItemsProperty);
		ClearValue(PreventDownloadDinosProperty);
		ClearValue(PreventUploadSurvivorsProperty);
		ClearValue(PreventUploadItemsProperty);
		ClearValue(PreventUploadDinosProperty);
		ClearNullableValue(MaxTributeDinosProperty);
		ClearNullableValue(MaxTributeItemsProperty);
		ClearValue(NoTransferFromFilteringProperty);
		ClearValue(DisableCustomFoldersInTributeInventoriesProperty);
		ClearValue(OverrideTributeCharacterExpirationSecondsProperty);
		ClearValue(OverrideTributeItemExpirationSecondsProperty);
		ClearValue(OverrideTributeDinoExpirationSecondsProperty);
		ClearValue(OverrideMinimumDinoReuploadIntervalProperty);
		ClearValue(TributeCharacterExpirationSecondsProperty);
		ClearValue(TributeItemExpirationSecondsProperty);
		ClearValue(TributeDinoExpirationSecondsProperty);
		ClearValue(MinimumDinoReuploadIntervalProperty);
		ClearValue(CrossARKAllowForeignDinoDownloadsProperty);
		ClearValue(IncreasePvPRespawnIntervalProperty);
		ClearValue(IncreasePvPRespawnIntervalCheckPeriodProperty);
		ClearValue(IncreasePvPRespawnIntervalMultiplierProperty);
		ClearValue(IncreasePvPRespawnIntervalBaseAmountProperty);
		ClearValue(PreventOfflinePvPProperty);
		ClearValue(PreventOfflinePvPIntervalProperty);
		ClearValue(PreventOfflinePvPConnectionInvincibleIntervalProperty);
		ClearValue(AutoPvETimerProperty);
		ClearValue(AutoPvEUseSystemTimeProperty);
		ClearValue(AutoPvEStartTimeSecondsProperty);
		ClearValue(AutoPvEStopTimeSecondsProperty);
		ClearValue(MaxNumberOfPlayersInTribeProperty);
		ClearValue(TribeNameChangeCooldownProperty);
		ClearValue(TribeSlotReuseCooldownProperty);
		ClearValue(AllowTribeAlliancesProperty);
		ClearValue(MaxAlliancesPerTribeProperty);
		ClearValue(MaxTribesPerAllianceProperty);
		ClearValue(AllowTribeWarPvEProperty);
		ClearValue(AllowTribeWarCancelPvEProperty);
		ClearValue(AllowCustomRecipesProperty);
		ClearValue(CustomRecipeEffectivenessMultiplierProperty);
		ClearValue(CustomRecipeSkillMultiplierProperty);
		ClearValue(EnableDiseasesProperty);
		ClearValue(NonPermanentDiseasesProperty);
		ClearValue(OverrideNPCNetworkStasisRangeScaleProperty);
		ClearValue(NPCNetworkStasisRangeScalePlayerCountStartProperty);
		ClearValue(NPCNetworkStasisRangeScalePlayerCountEndProperty);
		ClearValue(NPCNetworkStasisRangeScalePercentEndProperty);
		ClearValue(UseCorpseLocatorProperty);
		ClearValue(PreventSpawnAnimationsProperty);
		ClearValue(AllowUnlimitedRespecsProperty);
		ClearValue(AllowPlatformSaddleMultiFloorsProperty);
		ClearValue(PlatformSaddleBuildAreaBoundsMultiplierProperty);
		ClearValue(MaxGateFrameOnSaddlesProperty);
		ClearValue(OxygenSwimSpeedStatMultiplierProperty);
		ClearValue(SupplyCrateLootQualityMultiplierProperty);
		ClearValue(FishingLootQualityMultiplierProperty);
		ClearValue(UseCorpseLifeSpanMultiplierProperty);
		ClearValue(MinimumTimeBetweenInventoryRetrievalProperty);
		ClearValue(GlobalPoweredBatteryDurabilityDecreasePerSecondProperty);
		ClearValue(RandomSupplyCratePointsProperty);
		ClearValue(FuelConsumptionIntervalMultiplierProperty);
		ClearValue(LimitNonPlayerDroppedItemsRangeProperty);
		ClearValue(LimitNonPlayerDroppedItemsCountProperty);
		ClearValue(EnableCryoSicknessPVEProperty);
		ClearValue(EnableCryopodNerfProperty);
		ClearValue(CryopodNerfDurationProperty);
		ClearValue(CryopodNerfDamageMultiplierProperty);
		ClearValue(CryopodNerfIncomingDamageMultiplierPercentProperty);
		ClearValue(AllowTekSuitPowersInGenesisProperty);
		ClearValue(DisableGenesisMissionsProperty);
		ClearValue(DisableDefaultMapItemSetsProperty);
		ClearValue(DisableWorldBuffsProperty);
		ClearValue(EnableWorldBuffScalingProperty);
		ClearValue(WorldBuffScalingEfficacyProperty);
		ClearValue(AdjustableMutagenSpawnDelayMultiplierProperty);
		ClearValue(MaxHexagonsPerCharacterProperty);
		ClearValue(DisableHexagonStoreProperty);
		ClearValue(HexStoreAllowOnlyEngramTradeOptionProperty);
		ClearValue(HexagonRewardMultiplierProperty);
		ClearValue(HexagonCostMultiplierProperty);
		ClearValue(Ragnarok_EnableSettingsProperty);
		ClearValue(Ragnarok_AllowMultipleTamedUnicornsProperty);
		ClearValue(Ragnarok_UnicornSpawnIntervalProperty);
		ClearValue(Ragnarok_EnableVolcanoProperty);
		ClearValue(Ragnarok_VolcanoIntervalProperty);
		ClearValue(Ragnarok_VolcanoIntensityProperty);
		ClearValue(Fjordur_EnableSettingsProperty);
		ClearValue(UseFjordurTraversalBuffProperty);
		ClearNullableValue(ItemStatClamps_GenericQualityProperty);
		ClearNullableValue(ItemStatClamps_ArmorProperty);
		ClearNullableValue(ItemStatClamps_MaxDurabilityProperty);
		ClearNullableValue(ItemStatClamps_WeaponDamagePercentProperty);
		ClearNullableValue(ItemStatClamps_WeaponClipAmmoProperty);
		ClearNullableValue(ItemStatClamps_HypothermalInsulationProperty);
		ClearNullableValue(ItemStatClamps_WeightProperty);
		ClearNullableValue(ItemStatClamps_HyperthermalInsulationProperty);
	}

	public void ResetServerDetailsSection()
	{
		ClearValue(BranchNameProperty);
		ClearValue(BranchPasswordProperty);
		ClearValue(EventNameProperty);
		ClearValue(EventColorsChanceOverrideProperty);
		ClearNullableValue(NewYear1UTCProperty);
		ClearNullableValue(NewYear2UTCProperty);
	}

	public void ResetSOTFSection()
	{
		ClearValue(SOTF_EnabledProperty);
		ClearValue(SOTF_DisableDeathSPectatorProperty);
		ClearValue(SOTF_OnlyAdminRejoinAsSpectatorProperty);
		ClearValue(SOTF_GamePlayLoggingProperty);
		ClearValue(SOTF_OutputGameReportProperty);
		ClearValue(SOTF_MaxNumberOfPlayersInTribeProperty);
		ClearValue(SOTF_BattleNumOfTribesToStartGameProperty);
		ClearValue(SOTF_TimeToCollapseRODProperty);
		ClearValue(SOTF_BattleAutoStartGameIntervalProperty);
		ClearValue(SOTF_BattleAutoRestartGameIntervalProperty);
		ClearValue(SOTF_BattleSuddenDeathIntervalProperty);
		ClearValue(SOTF_NoEventsProperty);
		ClearValue(SOTF_NoBossesProperty);
		ClearValue(SOTF_BothBossesProperty);
		ClearValue(SOTF_EvoEventIntervalProperty);
		ClearValue(SOTF_RingStartTimeProperty);
	}

	public void ResetStackSizeOverridesSection()
	{
		ClearValue(ItemStackSizeMultiplierProperty);
		ConfigOverrideItemMaxQuantity = new StackSizeOverrideList("ConfigOverrideItemMaxQuantity");
		ConfigOverrideItemMaxQuantity.Reset();
	}

	public void ResetStructuresSection()
	{
		ClearValue(StructureResistanceMultiplierProperty);
		ClearValue(StructureDamageMultiplierProperty);
		ClearValue(StructureDamageRepairCooldownProperty);
		ClearValue(PvPStructureDecayProperty);
		ClearValue(PvPZoneStructureDamageMultiplierProperty);
		ClearValue(MaxStructuresInRangeProperty);
		ClearValue(PerPlatformMaxStructuresMultiplierProperty);
		ClearValue(MaxPlatformSaddleStructureLimitProperty);
		ClearValue(OverrideStructurePlatformPreventionProperty);
		ClearValue(FlyerPlatformAllowUnalignedDinoBasingProperty);
		ClearValue(PvEAllowStructuresAtSupplyDropsProperty);
		ClearValue(EnableStructureDecayPvEProperty);
		ClearValue(PvEStructureDecayPeriodMultiplierProperty);
		ClearValue(AutoDestroyOldStructuresMultiplierProperty);
		ClearValue(ForceAllStructureLockingProperty);
		ClearValue(PassiveDefensesDamageRiderlessDinosProperty);
		ClearValue(EnableAutoDestroyStructuresProperty);
		ClearValue(OnlyAutoDestroyCoreStructuresProperty);
		ClearValue(OnlyDecayUnsnappedCoreStructuresProperty);
		ClearValue(FastDecayUnsnappedCoreStructuresProperty);
		ClearValue(DestroyUnconnectedWaterPipesProperty);
		ClearValue(DisableStructurePlacementCollisionProperty);
		ClearValue(IgnoreLimitMaxStructuresInRangeTypeFlagProperty);
		ClearValue(EnableFastDecayIntervalProperty);
		ClearValue(FastDecayIntervalProperty);
		ClearValue(LimitTurretsInRangeProperty);
		ClearValue(LimitTurretsRangeProperty);
		ClearValue(LimitTurretsNumProperty);
		ClearValue(HardLimitTurretsInRangeProperty);
		ClearValue(AlwaysAllowStructurePickupProperty);
		ClearValue(StructurePickupTimeAfterPlacementProperty);
		ClearValue(StructurePickupHoldDurationProperty);
		ClearValue(AllowIntegratedSPlusStructuresProperty);
		ClearValue(IgnoreStructuresPreventionVolumesProperty);
		ClearValue(GenesisUseStructuresPreventionVolumesProperty);
	}

	public void ResetSupplyCrateOverridesSection()
	{
		ConfigOverrideSupplyCrateItems = new SupplyCrateOverrideList("ConfigOverrideSupplyCrateItems");
		ConfigOverrideSupplyCrateItems.Reset();
	}

	public void ResetExcludeItemIndicesOverridesSection()
	{
		ExcludeItemIndices = new ExcludeItemIndicesOverrideList("ExcludeItemIndices");
		ExcludeItemIndices.Reset();
	}

	public void UpdateOverrideMaxExperiencePointsDino()
	{
		if (EnableLevelProgressions && EnableDinoLevelProgressions)
		{
			LevelList levelList = GetLevelList(LevelProgression.Dino);
			if (levelList != null && levelList.Count > 0)
			{
				OverrideMaxExperiencePointsDino.SetValue(levelList[levelList.Count - 1].XPRequired);
				return;
			}
		}
		ResetOverrideMaxExperiencePointsDino();
	}

	public void UpdateOverrideMaxExperiencePointsPlayer()
	{
		if (EnableLevelProgressions)
		{
			LevelList levelList = GetLevelList(LevelProgression.Player);
			if (levelList != null && levelList.Count > 0)
			{
				OverrideMaxExperiencePointsPlayer.SetValue(levelList[levelList.Count - 1].XPRequired);
				return;
			}
		}
		ResetOverrideMaxExperiencePointsPlayer();
	}

	public void SyncSettings(ServerProfileCategory category, ServerProfile sourceProfile)
	{
		if (sourceProfile != null)
		{
			switch (category)
			{
			case ServerProfileCategory.Administration:
				SyncAdministrationSection(sourceProfile);
				break;
			case ServerProfileCategory.AutomaticManagement:
				SyncAutomaticManagement(sourceProfile);
				break;
			case ServerProfileCategory.DiscordBot:
				SyncDiscordBot(sourceProfile);
				break;
			case ServerProfileCategory.ServerDetails:
				SyncServerDetails(sourceProfile);
				break;
			case ServerProfileCategory.Rules:
				SyncRulesSection(sourceProfile);
				break;
			case ServerProfileCategory.ChatAndNotifications:
				SyncChatAndNotificationsSection(sourceProfile);
				break;
			case ServerProfileCategory.HudAndVisuals:
				SyncHudAndVisualsSection(sourceProfile);
				break;
			case ServerProfileCategory.Players:
				SyncPlayerSettingsSection(sourceProfile);
				break;
			case ServerProfileCategory.Dinos:
				SyncDinoSettingsSection(sourceProfile);
				break;
			case ServerProfileCategory.Environment:
				SyncEnvironmentSection(sourceProfile);
				break;
			case ServerProfileCategory.Structures:
				SyncStructuresSection(sourceProfile);
				break;
			case ServerProfileCategory.Engrams:
				SyncEngramsSection(sourceProfile);
				break;
			case ServerProfileCategory.ServerFiles:
				SyncServerFiles(sourceProfile);
				break;
			case ServerProfileCategory.CustomEngineSettings:
				SyncCustomEngineSettingsSection(sourceProfile);
				break;
			case ServerProfileCategory.CustomGameSettings:
				SyncCustomGameSettingsSection(sourceProfile);
				break;
			case ServerProfileCategory.CustomGameUserSettings:
				SyncCustomGameUserSettingsSection(sourceProfile);
				break;
			case ServerProfileCategory.CustomLevels:
				SyncCustomLevelsSection(sourceProfile);
				break;
			case ServerProfileCategory.MapSpawnerOverrides:
				SyncNPCSpawnOverridesSection(sourceProfile);
				break;
			case ServerProfileCategory.CraftingOverrides:
				SyncCraftingOverridesSection(sourceProfile);
				break;
			case ServerProfileCategory.SupplyCrateOverrides:
				SyncSupplyCrateOverridesSection(sourceProfile);
				break;
			case ServerProfileCategory.ExcludeItemIndicesOverrides:
				SyncExcludeItemIndicesOverridesSection(sourceProfile);
				break;
			case ServerProfileCategory.StackSizeOverrides:
				SyncStackSizeOverridesSection(sourceProfile);
				break;
			case ServerProfileCategory.PreventTransferOverrides:
				SyncPreventTransferOverridesSection(sourceProfile);
				break;
			case ServerProfileCategory.PGM:
				SyncPGMSection(sourceProfile);
				break;
			case ServerProfileCategory.SOTF:
				SyncSOTFSection(sourceProfile);
				break;
			}
		}
	}

	private void SyncAdministrationSection(ServerProfile sourceProfile)
	{
		if (Config.Default.ProfileSyncServerModIdsEnabled)
		{
			SetValue(ServerModIdsProperty, sourceProfile.ServerModIds);
		}
		SetValue(AutoSavePeriodMinutesProperty, sourceProfile.AutoSavePeriodMinutes);
		SetValue(MaxNumOfSaveBackupsProperty, sourceProfile.MaxNumOfSaveBackups);
		SetValue(EnableExtinctionEventProperty, sourceProfile.EnableExtinctionEvent);
		SetValue(ExtinctionEventTimeIntervalProperty, sourceProfile.ExtinctionEventTimeInterval);
		SetValue(ExtinctionEventUTCProperty, sourceProfile.ExtinctionEventUTC);
		SetValue(CultureProperty, sourceProfile.Culture);
		SetValue(MaxPlayersProperty, sourceProfile.MaxPlayers);
		SetNullableValue(KickIdlePlayersPeriodProperty, sourceProfile.KickIdlePlayersPeriod);
		SetValue(EnableBanListURLProperty, sourceProfile.EnableBanListURL);
		SetValue(BanListURLProperty, sourceProfile.BanListURL);
		SetValue(EnableCustomDynamicConfigUrlProperty, sourceProfile.EnableCustomDynamicConfigUrl);
		SetValue(CustomDynamicConfigUrlProperty, sourceProfile.CustomDynamicConfigUrl);
		SetValue(EnableCustomLiveTuningUrlProperty, sourceProfile.EnableCustomLiveTuningUrl);
		SetValue(CustomLiveTuningUrlProperty, sourceProfile.CustomLiveTuningUrl);
		SetValue(DisableValveAntiCheatSystemProperty, sourceProfile.DisableValveAntiCheatSystem);
		SetValue(UseBattlEyeProperty, sourceProfile.UseBattlEye);
		SetValue(DisablePlayerMovePhysicsOptimizationProperty, sourceProfile.DisablePlayerMovePhysicsOptimization);
		SetValue(DisableAntiSpeedHackDetectionProperty, sourceProfile.DisableAntiSpeedHackDetection);
		SetValue(SpeedHackBiasProperty, sourceProfile.SpeedHackBias);
		SetValue(UseNoHangDetectionProperty, sourceProfile.UseNoHangDetection);
		SetValue(NoDinosProperty, sourceProfile.NoDinos);
		SetValue(NoUnderMeshCheckingProperty, sourceProfile.NoUnderMeshChecking);
		SetValue(NoUnderMeshKillingProperty, sourceProfile.NoUnderMeshKilling);
		SetValue(UseVivoxProperty, sourceProfile.UseVivox);
		SetValue(AllowSharedConnectionsProperty, sourceProfile.AllowSharedConnections);
		SetValue(ForceRespawnDinosProperty, sourceProfile.ForceRespawnDinos);
		SetValue(EnableServerAutoForceRespawnWildDinosIntervalProperty, sourceProfile.EnableServerAutoForceRespawnWildDinosInterval);
		SetValue(ServerAutoForceRespawnWildDinosIntervalProperty, sourceProfile.ServerAutoForceRespawnWildDinosInterval);
		SetValue(ForceDirectX10Property, sourceProfile.ForceDirectX10);
		SetValue(ForceShaderModel4Property, sourceProfile.ForceShaderModel4);
		SetValue(ForceLowMemoryProperty, sourceProfile.ForceLowMemory);
		SetValue(ForceNoManSkyProperty, sourceProfile.ForceNoManSky);
		SetValue(UseNoMemoryBiasProperty, sourceProfile.UseNoMemoryBias);
		SetValue(StasisKeepControllersProperty, sourceProfile.StasisKeepControllers);
		SetValue(ServerAllowAnselProperty, sourceProfile.ServerAllowAnsel);
		SetValue(StructureMemoryOptimizationsProperty, sourceProfile.StructureMemoryOptimizations);
		SetValue(UseStructureStasisGridProperty, sourceProfile.UseStructureStasisGrid);
		SetValue(CrossplayProperty, sourceProfile.Crossplay);
		SetValue(EpicOnlyProperty, sourceProfile.EpicOnly);
		SetValue(EnablePublicIPForEpicProperty, sourceProfile.EnablePublicIPForEpic);
		SetValue(OutputServerLogProperty, sourceProfile.OutputServerLog);
		if (Config.Default.ProfileSyncCrossArkClusterIdEnabled)
		{
			SetValue(CrossArkClusterIdProperty, sourceProfile.CrossArkClusterId);
			SetValue(ClusterDirOverrideProperty, sourceProfile.ClusterDirOverride);
		}
		SetValue(ClusterDirOverrideProperty, sourceProfile.ClusterDirOverride);
		SetValue(SecureSendArKPayloadProperty, sourceProfile.SecureSendArKPayload);
		SetValue(UseItemDupeCheckProperty, sourceProfile.UseItemDupeCheck);
		SetValue(UseSecureSpawnRulesProperty, sourceProfile.UseSecureSpawnRules);
		SetValue(EnableBadWordListURLProperty, sourceProfile.EnableBadWordListURL);
		SetValue(EnableBadWordWhiteListURLProperty, sourceProfile.EnableBadWordWhiteListURL);
		SetValue(BadWordListURLProperty, sourceProfile.BadWordListURL);
		SetValue(BadWordWhiteListURLProperty, sourceProfile.BadWordWhiteListURL);
		SetValue(FilterTribeNamesProperty, sourceProfile.FilterTribeNames);
		SetValue(FilterCharacterNamesProperty, sourceProfile.FilterCharacterNames);
		SetValue(FilterChatProperty, sourceProfile.FilterChat);
		SetValue(EnableServerAdminLogsProperty, sourceProfile.EnableServerAdminLogs);
		SetValue(ServerAdminLogsIncludeTribeLogsProperty, sourceProfile.ServerAdminLogsIncludeTribeLogs);
		SetValue(ServerRCONOutputTribeLogsProperty, sourceProfile.ServerRCONOutputTribeLogs);
		SetValue(AllowHideDamageSourceFromLogsProperty, sourceProfile.AllowHideDamageSourceFromLogs);
		SetValue(MaxTribeLogsProperty, sourceProfile.MaxTribeLogs);
		SetValue(NotifyAdminCommandsInChatProperty, sourceProfile.NotifyAdminCommandsInChat);
		SetValue(TribeLogDestroyedEnemyStructuresProperty, sourceProfile.TribeLogDestroyedEnemyStructures);
		SetValue(EnableWebAlarmProperty, sourceProfile.EnableWebAlarm);
		SetValue(WebAlarmKeyProperty, sourceProfile.WebAlarmKey);
		SetValue(WebAlarmUrlProperty, sourceProfile.WebAlarmUrl);
		SetValue(NewSaveFormatProperty, sourceProfile.NewSaveFormat);
		SetValue(UseStoreProperty, sourceProfile.UseStore);
		SetValue(BackupTransferPlayerDatasProperty, sourceProfile.BackupTransferPlayerDatas);
	}

	private void SyncAutomaticManagement(ServerProfile sourceProfile)
	{
		SetValue(EnableAutoStartProperty, sourceProfile.EnableAutoStart);
		SetValue(AutoStartOnLoginProperty, sourceProfile.AutoStartOnLogin);
		SetValue(EnableAutoShutdown1Property, sourceProfile.EnableAutoShutdown1);
		if (Config.Default.ProfileSyncAutoShutdownEnabled)
		{
			SetValue(AutoShutdownTime1Property, sourceProfile.AutoShutdownTime1);
			SetValue(ShutdownDaysOfTheWeek1Property, sourceProfile.ShutdownDaysOfTheWeek1);
		}
		SetValue(RestartAfterShutdown1Property, sourceProfile.RestartAfterShutdown1);
		SetValue(UpdateAfterShutdown1Property, sourceProfile.UpdateAfterShutdown1);
		SetValue(EnableAutoShutdown2Property, sourceProfile.EnableAutoShutdown2);
		if (Config.Default.ProfileSyncAutoShutdownEnabled)
		{
			SetValue(AutoShutdownTime2Property, sourceProfile.AutoShutdownTime2);
			SetValue(ShutdownDaysOfTheWeek2Property, sourceProfile.ShutdownDaysOfTheWeek2);
		}
		SetValue(RestartAfterShutdown2Property, sourceProfile.RestartAfterShutdown2);
		SetValue(UpdateAfterShutdown2Property, sourceProfile.UpdateAfterShutdown2);
		SetValue(EnableAutoBackupProperty, sourceProfile.EnableAutoBackup);
		SetValue(EnableAutoUpdateProperty, sourceProfile.EnableAutoUpdate);
		SetValue(AutoRestartIfShutdownProperty, sourceProfile.AutoRestartIfShutdown);
	}

	private void SyncChatAndNotificationsSection(ServerProfile sourceProfile)
	{
		SetValue(EnableGlobalVoiceChatProperty, sourceProfile.EnableGlobalVoiceChat);
		SetValue(EnableProximityChatProperty, sourceProfile.EnableProximityChat);
		SetValue(EnablePlayerLeaveNotificationsProperty, sourceProfile.EnablePlayerLeaveNotifications);
		SetValue(EnablePlayerJoinedNotificationsProperty, sourceProfile.EnablePlayerJoinedNotifications);
	}

	private void SyncCraftingOverridesSection(ServerProfile sourceProfile)
	{
		sourceProfile.ConfigOverrideItemCraftingCosts.RenderToModel();
		ConfigOverrideItemCraftingCosts.Clear();
		ConfigOverrideItemCraftingCosts.FromIniValues(sourceProfile.ConfigOverrideItemCraftingCosts.ToIniValues());
		ConfigOverrideItemCraftingCosts.IsEnabled = ConfigOverrideItemCraftingCosts.Count > 0;
		ConfigOverrideItemCraftingCosts.RenderToView();
	}

	private void SyncCustomEngineSettingsSection(ServerProfile sourceProfile)
	{
		CustomEngineSettings.Clear();
		foreach (CustomSection customEngineSetting in sourceProfile.CustomEngineSettings)
		{
			CustomEngineSettings.Add(customEngineSetting.SectionName, customEngineSetting.ToIniValues());
		}
	}

	private void SyncCustomGameSettingsSection(ServerProfile sourceProfile)
	{
		CustomGameSettings.Clear();
		foreach (CustomSection customGameSetting in sourceProfile.CustomGameSettings)
		{
			CustomGameSettings.Add(customGameSetting.SectionName, customGameSetting.ToIniValues());
		}
	}

	private void SyncCustomGameUserSettingsSection(ServerProfile sourceProfile)
	{
		CustomGameUserSettings.Clear();
		foreach (CustomSection customGameUserSetting in sourceProfile.CustomGameUserSettings)
		{
			CustomGameUserSettings.Add(customGameUserSetting.SectionName, customGameUserSetting.ToIniValues());
		}
	}

	private void SyncCustomLevelsSection(ServerProfile sourceProfile)
	{
		SetNullableValue(OverrideMaxExperiencePointsPlayerProperty, sourceProfile.OverrideMaxExperiencePointsPlayer);
		SetNullableValue(OverrideMaxExperiencePointsDinoProperty, sourceProfile.OverrideMaxExperiencePointsDino);
		SetValue(EnableLevelProgressionsProperty, sourceProfile.EnableLevelProgressions);
		SetValue(EnableDinoLevelProgressionsProperty, sourceProfile.EnableDinoLevelProgressions);
		PlayerLevels = LevelList.FromINIValues(sourceProfile.PlayerLevels.ToINIValueForXP(), sourceProfile.PlayerLevels.ToINIValuesForEngramPoints());
		DinoLevels = LevelList.FromINIValues(sourceProfile.DinoLevels.ToINIValueForXP(), sourceProfile.DinoLevels.ToINIValuesForEngramPoints());
	}

	private void SyncDinoSettingsSection(ServerProfile sourceProfile)
	{
		SetValue(DinoDamageMultiplierProperty, sourceProfile.DinoDamageMultiplier);
		SetValue(TamedDinoDamageMultiplierProperty, sourceProfile.TamedDinoDamageMultiplier);
		SetValue(DinoResistanceMultiplierProperty, sourceProfile.DinoResistanceMultiplier);
		SetValue(TamedDinoResistanceMultiplierProperty, sourceProfile.TamedDinoResistanceMultiplier);
		SetValue(DinoCharacterFoodDrainMultiplierProperty, sourceProfile.DinoCharacterFoodDrainMultiplier);
		SetValue(DinoCharacterStaminaDrainMultiplierProperty, sourceProfile.DinoCharacterStaminaDrainMultiplier);
		SetValue(DinoCharacterHealthRecoveryMultiplierProperty, sourceProfile.DinoCharacterHealthRecoveryMultiplier);
		SetValue(DinoHarvestingDamageMultiplierProperty, sourceProfile.DinoHarvestingDamageMultiplier);
		SetValue(DinoTurretDamageMultiplierProperty, sourceProfile.DinoTurretDamageMultiplier);
		SetValue(AllowRaidDinoFeedingProperty, sourceProfile.AllowRaidDinoFeeding);
		SetValue(RaidDinoCharacterFoodDrainMultiplierProperty, sourceProfile.RaidDinoCharacterFoodDrainMultiplier);
		SetValue(EnableAllowCaveFlyersProperty, sourceProfile.EnableAllowCaveFlyers);
		SetValue(AllowFlyingStaminaRecoveryProperty, sourceProfile.AllowFlyingStaminaRecovery);
		SetValue(AllowFlyerSpeedLevelingProperty, sourceProfile.AllowFlyerSpeedLeveling);
		SetValue(PreventMateBoostProperty, sourceProfile.PreventMateBoost);
		SetValue(DisableDinoDecayPvEProperty, sourceProfile.DisableDinoDecayPvE);
		SetValue(DisableDinoDecayPvPProperty, sourceProfile.DisableDinoDecayPvP);
		SetValue(AutoDestroyDecayedDinosProperty, sourceProfile.AutoDestroyDecayedDinos);
		SetValue(UseDinoLevelUpAnimationsProperty, sourceProfile.UseDinoLevelUpAnimations);
		SetValue(PvEDinoDecayPeriodMultiplierProperty, sourceProfile.PvEDinoDecayPeriodMultiplier);
		SetValue(AllowMultipleAttachedC4Property, sourceProfile.AllowMultipleAttachedC4);
		SetValue(AllowUnclaimDinosProperty, sourceProfile.AllowUnclaimDinos);
		SetValue(DisableDinoRidingProperty, sourceProfile.DisableDinoRiding);
		SetValue(DisableDinoTamingProperty, sourceProfile.DisableDinoTaming);
		SetValue(DisableDinoBreedingProperty, sourceProfile.DisableDinoBreeding);
		SetValue(MaxTamedDinosProperty, sourceProfile.MaxTamedDinos);
		SetValue(MaxPersonalTamedDinosProperty, sourceProfile.MaxPersonalTamedDinos);
		SetValue(PersonalTamedDinosSaddleStructureCostProperty, sourceProfile.PersonalTamedDinosSaddleStructureCost);
		SetValue(UseTameLimitForStructuresOnlyProperty, sourceProfile.UseTameLimitForStructuresOnly);
		SetValue(EnableForceCanRideFliersProperty, sourceProfile.EnableForceCanRideFliers);
		SetValue(ForceCanRideFliersProperty, sourceProfile.ForceCanRideFliers);
		SetValue(MatingIntervalMultiplierProperty, sourceProfile.MatingIntervalMultiplier);
		SetValue(MatingSpeedMultiplierProperty, sourceProfile.MatingSpeedMultiplier);
		SetValue(EggHatchSpeedMultiplierProperty, sourceProfile.EggHatchSpeedMultiplier);
		SetValue(BabyMatureSpeedMultiplierProperty, sourceProfile.BabyMatureSpeedMultiplier);
		SetValue(BabyFoodConsumptionSpeedMultiplierProperty, sourceProfile.BabyFoodConsumptionSpeedMultiplier);
		SetValue(DisableImprintDinoBuffProperty, sourceProfile.DisableImprintDinoBuff);
		SetValue(AllowAnyoneBabyImprintCuddleProperty, sourceProfile.AllowAnyoneBabyImprintCuddle);
		SetValue(BabyImprintingStatScaleMultiplierProperty, sourceProfile.BabyImprintingStatScaleMultiplier);
		SetValue(BabyImprintAmountMultiplierProperty, sourceProfile.BabyImprintAmountMultiplier);
		SetValue(BabyCuddleIntervalMultiplierProperty, sourceProfile.BabyCuddleIntervalMultiplier);
		SetValue(BabyCuddleGracePeriodMultiplierProperty, sourceProfile.BabyCuddleGracePeriodMultiplier);
		SetValue(BabyCuddleLoseImprintQualitySpeedMultiplierProperty, sourceProfile.BabyCuddleLoseImprintQualitySpeedMultiplier);
		SetNullableValue(ImprintlimitProperty, sourceProfile.Imprintlimit);
		SetValue(WildDinoCharacterFoodDrainMultiplierProperty, sourceProfile.WildDinoCharacterFoodDrainMultiplier);
		SetValue(TamedDinoCharacterFoodDrainMultiplierProperty, sourceProfile.TamedDinoCharacterFoodDrainMultiplier);
		SetValue(WildDinoTorporDrainMultiplierProperty, sourceProfile.WildDinoTorporDrainMultiplier);
		SetValue(TamedDinoTorporDrainMultiplierProperty, sourceProfile.TamedDinoTorporDrainMultiplier);
		SetValue(PassiveTameIntervalMultiplierProperty, sourceProfile.PassiveTameIntervalMultiplier);
		PerLevelStatsMultiplier_DinoWild = new StatsMultiplierFloatArray("PerLevelStatsMultiplier_DinoWild", GameData.GetPerLevelStatsMultipliers_DinoWild, GameData.GetStatMultiplierInclusions_DinoWildPerLevel(), onlyWriteNonDefaults: true);
		PerLevelStatsMultiplier_DinoWild.FromIniValues(sourceProfile.PerLevelStatsMultiplier_DinoWild.ToIniValues());
		PerLevelStatsMultiplier_DinoWild.IsEnabled = sourceProfile.PerLevelStatsMultiplier_DinoWild.IsEnabled;
		PerLevelStatsMultiplier_DinoTamed = new StatsMultiplierFloatArray("PerLevelStatsMultiplier_DinoTamed", GameData.GetPerLevelStatsMultipliers_DinoTamed, GameData.GetStatMultiplierInclusions_DinoTamedPerLevel(), onlyWriteNonDefaults: true);
		PerLevelStatsMultiplier_DinoTamed.FromIniValues(sourceProfile.PerLevelStatsMultiplier_DinoTamed.ToIniValues());
		PerLevelStatsMultiplier_DinoTamed.IsEnabled = sourceProfile.PerLevelStatsMultiplier_DinoTamed.IsEnabled;
		PerLevelStatsMultiplier_DinoTamed_Add = new StatsMultiplierFloatArray("PerLevelStatsMultiplier_DinoTamed_Add", GameData.GetPerLevelStatsMultipliers_DinoTamedAdd, GameData.GetStatMultiplierInclusions_DinoTamedAdd(), onlyWriteNonDefaults: true);
		PerLevelStatsMultiplier_DinoTamed_Add.FromIniValues(sourceProfile.PerLevelStatsMultiplier_DinoTamed_Add.ToIniValues());
		PerLevelStatsMultiplier_DinoTamed_Add.IsEnabled = sourceProfile.PerLevelStatsMultiplier_DinoTamed_Add.IsEnabled;
		PerLevelStatsMultiplier_DinoTamed_Affinity = new StatsMultiplierFloatArray("PerLevelStatsMultiplier_DinoTamed_Affinity", GameData.GetPerLevelStatsMultipliers_DinoTamedAffinity, GameData.GetStatMultiplierInclusions_DinoTamedAffinity(), onlyWriteNonDefaults: true);
		PerLevelStatsMultiplier_DinoTamed_Affinity.FromIniValues(sourceProfile.PerLevelStatsMultiplier_DinoTamed_Affinity.ToIniValues());
		PerLevelStatsMultiplier_DinoTamed_Affinity.IsEnabled = sourceProfile.PerLevelStatsMultiplier_DinoTamed_Affinity.IsEnabled;
		MutagenLevelBoost = new StatsMultiplierIntegerArray("MutagenLevelBoost", GameData.GetPerLevelMutagenLevelBoost_DinoWild, GameData.GetMutagenLevelBoostInclusions_DinoWild(), onlyWriteNonDefaults: true);
		MutagenLevelBoost.FromIniValues(sourceProfile.MutagenLevelBoost.ToIniValues());
		MutagenLevelBoost.IsEnabled = sourceProfile.MutagenLevelBoost.IsEnabled;
		MutagenLevelBoost_Bred = new StatsMultiplierIntegerArray("MutagenLevelBoost_Bred", GameData.GetPerLevelMutagenLevelBoost_DinoTamed, GameData.GetMutagenLevelBoostInclusions_DinoTamed(), onlyWriteNonDefaults: true);
		MutagenLevelBoost_Bred.FromIniValues(sourceProfile.MutagenLevelBoost_Bred.ToIniValues());
		MutagenLevelBoost_Bred.IsEnabled = sourceProfile.MutagenLevelBoost_Bred.IsEnabled;
		sourceProfile.DinoSettings.RenderToModel();
		DinoSpawnWeightMultipliers.Clear();
		DinoSpawnWeightMultipliers.FromIniValues(sourceProfile.DinoSpawnWeightMultipliers.ToIniValues());
		DinoSpawnWeightMultipliers.IsEnabled = sourceProfile.DinoSpawnWeightMultipliers.IsEnabled;
		PreventDinoTameClassNames.Clear();
		PreventDinoTameClassNames.FromIniValues(sourceProfile.PreventDinoTameClassNames.ToIniValues());
		PreventDinoTameClassNames.IsEnabled = sourceProfile.PreventDinoTameClassNames.IsEnabled;
		PreventBreedingForClassNames.Clear();
		PreventBreedingForClassNames.FromIniValues(sourceProfile.PreventBreedingForClassNames.ToIniValues());
		PreventBreedingForClassNames.IsEnabled = sourceProfile.PreventBreedingForClassNames.IsEnabled;
		NPCReplacements.Clear();
		NPCReplacements.FromIniValues(sourceProfile.NPCReplacements.ToIniValues());
		NPCReplacements.IsEnabled = sourceProfile.NPCReplacements.IsEnabled;
		TamedDinoClassDamageMultipliers.Clear();
		TamedDinoClassDamageMultipliers.FromIniValues(sourceProfile.TamedDinoClassDamageMultipliers.ToIniValues());
		TamedDinoClassDamageMultipliers.IsEnabled = sourceProfile.TamedDinoClassDamageMultipliers.IsEnabled;
		TamedDinoClassResistanceMultipliers.Clear();
		TamedDinoClassResistanceMultipliers.FromIniValues(sourceProfile.TamedDinoClassResistanceMultipliers.ToIniValues());
		TamedDinoClassResistanceMultipliers.IsEnabled = sourceProfile.TamedDinoClassResistanceMultipliers.IsEnabled;
		DinoClassDamageMultipliers.Clear();
		DinoClassDamageMultipliers.FromIniValues(sourceProfile.DinoClassDamageMultipliers.ToIniValues());
		DinoClassDamageMultipliers.IsEnabled = sourceProfile.DinoClassDamageMultipliers.IsEnabled;
		DinoClassResistanceMultipliers.Clear();
		DinoClassResistanceMultipliers.FromIniValues(sourceProfile.DinoClassResistanceMultipliers.ToIniValues());
		DinoClassResistanceMultipliers.IsEnabled = sourceProfile.DinoClassResistanceMultipliers.IsEnabled;
		DinoSettings = new DinoSettingsList(DinoSpawnWeightMultipliers, PreventDinoTameClassNames, PreventBreedingForClassNames, NPCReplacements, TamedDinoClassDamageMultipliers, TamedDinoClassResistanceMultipliers, DinoClassDamageMultipliers, DinoClassResistanceMultipliers);
		DinoSettings.RenderToView();
	}

	private void SyncDiscordBot(ServerProfile sourceProfile)
	{
		SetValue(DiscordChannelIdProperty, sourceProfile.DiscordChannelId);
		SetValue(DiscordAliasProperty, sourceProfile.DiscordAlias);
		SetValue(AllowDiscordBackupProperty, sourceProfile.AllowDiscordBackup);
		SetValue(AllowDiscordRestartProperty, sourceProfile.AllowDiscordRestart);
		SetValue(AllowDiscordShutdownProperty, sourceProfile.AllowDiscordShutdown);
		SetValue(AllowDiscordStartProperty, sourceProfile.AllowDiscordStart);
		SetValue(AllowDiscordStopProperty, sourceProfile.AllowDiscordStop);
		SetValue(AllowDiscordUpdateProperty, sourceProfile.AllowDiscordUpdate);
	}

	private void SyncEngramsSection(ServerProfile sourceProfile)
	{
		SetValue(AutoUnlockAllEngramsProperty, sourceProfile.AutoUnlockAllEngrams);
		SetValue(OnlyAllowSpecifiedEngramsProperty, sourceProfile.OnlyAllowSpecifiedEngrams);
		sourceProfile.EngramSettings.RenderToModel();
		OverrideNamedEngramEntries.Clear();
		OverrideNamedEngramEntries.FromIniValues(sourceProfile.OverrideNamedEngramEntries.ToIniValues());
		OverrideNamedEngramEntries.IsEnabled = OverrideNamedEngramEntries.Count > 0;
		EngramEntryAutoUnlocks.Clear();
		EngramEntryAutoUnlocks.FromIniValues(sourceProfile.EngramEntryAutoUnlocks.ToIniValues());
		EngramEntryAutoUnlocks.IsEnabled = EngramEntryAutoUnlocks.Count > 0;
		EngramSettings = new EngramSettingsList(OverrideNamedEngramEntries, EngramEntryAutoUnlocks)
		{
			OnlyAllowSpecifiedEngrams = sourceProfile.OnlyAllowSpecifiedEngrams
		};
		EngramSettings.RenderToView();
	}

	private void SyncEnvironmentSection(ServerProfile sourceProfile)
	{
		SetValue(DinoCountMultiplierProperty, sourceProfile.DinoCountMultiplier);
		SetValue(TamingSpeedMultiplierProperty, sourceProfile.TamingSpeedMultiplier);
		SetValue(HarvestAmountMultiplierProperty, sourceProfile.HarvestAmountMultiplier);
		SetValue(ResourcesRespawnPeriodMultiplierProperty, sourceProfile.ResourcesRespawnPeriodMultiplier);
		SetValue(ResourceNoReplenishRadiusPlayersProperty, sourceProfile.ResourceNoReplenishRadiusPlayers);
		SetValue(ResourceNoReplenishRadiusStructuresProperty, sourceProfile.ResourceNoReplenishRadiusStructures);
		SetValue(HarvestHealthMultiplierProperty, sourceProfile.HarvestHealthMultiplier);
		SetValue(UseOptimizedHarvestingHealthProperty, sourceProfile.UseOptimizedHarvestingHealth);
		SetValue(ClampResourceHarvestDamageProperty, sourceProfile.ClampResourceHarvestDamage);
		SetValue(ClampItemSpoilingTimesProperty, sourceProfile.ClampItemSpoilingTimes);
		SetValue(BaseTemperatureMultiplierProperty, sourceProfile.BaseTemperatureMultiplier);
		SetValue(DayCycleSpeedScaleProperty, sourceProfile.DayCycleSpeedScale);
		SetValue(DayTimeSpeedScaleProperty, sourceProfile.DayTimeSpeedScale);
		SetValue(NightTimeSpeedScaleProperty, sourceProfile.NightTimeSpeedScale);
		SetValue(DisableWeatherFogProperty, sourceProfile.DisableWeatherFog);
		SetValue(GlobalSpoilingTimeMultiplierProperty, sourceProfile.GlobalSpoilingTimeMultiplier);
		SetValue(GlobalItemDecompositionTimeMultiplierProperty, sourceProfile.GlobalItemDecompositionTimeMultiplier);
		SetValue(GlobalCorpseDecompositionTimeMultiplierProperty, sourceProfile.GlobalCorpseDecompositionTimeMultiplier);
		SetValue(CropDecaySpeedMultiplierProperty, sourceProfile.CropDecaySpeedMultiplier);
		SetValue(CropGrowthSpeedMultiplierProperty, sourceProfile.CropGrowthSpeedMultiplier);
		SetValue(LayEggIntervalMultiplierProperty, sourceProfile.LayEggIntervalMultiplier);
		SetValue(PoopIntervalMultiplierProperty, sourceProfile.PoopIntervalMultiplier);
		SetValue(HairGrowthSpeedMultiplierProperty, sourceProfile.HairGrowthSpeedMultiplier);
		SetValue(CraftXPMultiplierProperty, sourceProfile.CraftXPMultiplier);
		SetValue(GenericXPMultiplierProperty, sourceProfile.GenericXPMultiplier);
		SetValue(HarvestXPMultiplierProperty, sourceProfile.HarvestXPMultiplier);
		SetValue(KillXPMultiplierProperty, sourceProfile.KillXPMultiplier);
		SetValue(SpecialXPMultiplierProperty, sourceProfile.SpecialXPMultiplier);
		HarvestResourceItemAmountClassMultipliers.Clear();
		HarvestResourceItemAmountClassMultipliers.FromIniValues(sourceProfile.HarvestResourceItemAmountClassMultipliers.ToIniValues());
		HarvestResourceItemAmountClassMultipliers.IsEnabled = sourceProfile.HarvestResourceItemAmountClassMultipliers.IsEnabled;
	}

	private void SyncHudAndVisualsSection(ServerProfile sourceProfile)
	{
		SetValue(AllowCrosshairProperty, sourceProfile.AllowCrosshair);
		SetValue(AllowHUDProperty, sourceProfile.AllowHUD);
		SetValue(AllowThirdPersonViewProperty, sourceProfile.AllowThirdPersonView);
		SetValue(AllowMapPlayerLocationProperty, sourceProfile.AllowMapPlayerLocation);
		SetValue(AllowPVPGammaProperty, sourceProfile.AllowPVPGamma);
		SetValue(AllowPvEGammaProperty, sourceProfile.AllowPvEGamma);
		SetValue(ShowFloatingDamageTextProperty, sourceProfile.ShowFloatingDamageText);
		SetValue(AllowHitMarkersProperty, sourceProfile.AllowHitMarkers);
	}

	private void SyncNPCSpawnOverridesSection(ServerProfile sourceProfile)
	{
		sourceProfile.NPCSpawnSettings.RenderToModel();
		ConfigAddNPCSpawnEntriesContainer.Clear();
		ConfigAddNPCSpawnEntriesContainer.FromIniValues(sourceProfile.ConfigAddNPCSpawnEntriesContainer.ToIniValues());
		ConfigAddNPCSpawnEntriesContainer.IsEnabled = ConfigAddNPCSpawnEntriesContainer.Count > 0;
		ConfigSubtractNPCSpawnEntriesContainer.Clear();
		ConfigSubtractNPCSpawnEntriesContainer.FromIniValues(sourceProfile.ConfigSubtractNPCSpawnEntriesContainer.ToIniValues());
		ConfigSubtractNPCSpawnEntriesContainer.IsEnabled = ConfigSubtractNPCSpawnEntriesContainer.Count > 0;
		ConfigOverrideNPCSpawnEntriesContainer.Clear();
		ConfigOverrideNPCSpawnEntriesContainer.FromIniValues(sourceProfile.ConfigOverrideNPCSpawnEntriesContainer.ToIniValues());
		ConfigOverrideNPCSpawnEntriesContainer.IsEnabled = ConfigOverrideNPCSpawnEntriesContainer.Count > 0;
		NPCSpawnSettings = new NPCSpawnSettingsList(ConfigAddNPCSpawnEntriesContainer, ConfigSubtractNPCSpawnEntriesContainer, ConfigOverrideNPCSpawnEntriesContainer);
		NPCSpawnSettings.RenderToView();
	}

	private void SyncPGMSection(ServerProfile sourceProfile)
	{
		SetValue(PGM_EnabledProperty, sourceProfile.PGM_Enabled);
		SetValue(PGM_NameProperty, sourceProfile.PGM_Name);
		PGM_Terrain.InitializeFromINIValue(sourceProfile.PGM_Terrain.ToINIValue());
	}

	private void SyncPlayerSettingsSection(ServerProfile sourceProfile)
	{
		SetValue(EnableFlyerCarryProperty, sourceProfile.EnableFlyerCarry);
		SetValue(XPMultiplierProperty, sourceProfile.XPMultiplier);
		SetValue(PlayerDamageMultiplierProperty, sourceProfile.PlayerDamageMultiplier);
		SetValue(PlayerResistanceMultiplierProperty, sourceProfile.PlayerResistanceMultiplier);
		SetValue(PlayerCharacterWaterDrainMultiplierProperty, sourceProfile.PlayerCharacterWaterDrainMultiplier);
		SetValue(PlayerCharacterFoodDrainMultiplierProperty, sourceProfile.PlayerCharacterFoodDrainMultiplier);
		SetValue(PlayerCharacterStaminaDrainMultiplierProperty, sourceProfile.PlayerCharacterStaminaDrainMultiplier);
		SetValue(PlayerCharacterHealthRecoveryMultiplierProperty, sourceProfile.PlayerCharacterHealthRecoveryMultiplier);
		SetValue(PlayerHarvestingDamageMultiplierProperty, sourceProfile.PlayerHarvestingDamageMultiplier);
		SetValue(CraftingSkillBonusMultiplierProperty, sourceProfile.CraftingSkillBonusMultiplier);
		SetValue(MaxFallSpeedMultiplierProperty, sourceProfile.MaxFallSpeedMultiplier);
		PlayerBaseStatMultipliers.Clear();
		PlayerBaseStatMultipliers.FromIniValues(sourceProfile.PlayerBaseStatMultipliers.ToIniValues());
		PlayerBaseStatMultipliers.IsEnabled = sourceProfile.PlayerBaseStatMultipliers.IsEnabled;
		PerLevelStatsMultiplier_Player.Clear();
		PerLevelStatsMultiplier_Player.FromIniValues(sourceProfile.PerLevelStatsMultiplier_Player.ToIniValues());
		PerLevelStatsMultiplier_Player.IsEnabled = sourceProfile.PerLevelStatsMultiplier_Player.IsEnabled;
	}

	private void SyncPreventTransferOverridesSection(ServerProfile sourceProfile)
	{
		sourceProfile.PreventTransferForClassNames.RenderToModel();
		PreventTransferForClassNames.Clear();
		PreventTransferForClassNames.FromIniValues(sourceProfile.PreventTransferForClassNames.ToIniValues());
		PreventTransferForClassNames.IsEnabled = PreventTransferForClassNames.Count > 0;
		PreventTransferForClassNames.RenderToView();
	}

	private void SyncRulesSection(ServerProfile sourceProfile)
	{
		SetValue(EnableHardcoreProperty, sourceProfile.EnableHardcore);
		SetValue(EnablePVPProperty, sourceProfile.EnablePVP);
		SetValue(EnableCreativeModeProperty, sourceProfile.EnableCreativeMode);
		SetValue(AllowCaveBuildingPvEProperty, sourceProfile.AllowCaveBuildingPvE);
		SetValue(DisableFriendlyFirePvPProperty, sourceProfile.DisableFriendlyFirePvP);
		SetValue(DisableFriendlyFirePvEProperty, sourceProfile.DisableFriendlyFirePvE);
		SetValue(AllowCaveBuildingPvPProperty, sourceProfile.AllowCaveBuildingPvP);
		SetValue(DisableRailgunPVPProperty, sourceProfile.DisableRailgunPVP);
		SetValue(DisableLootCratesProperty, sourceProfile.DisableLootCrates);
		SetValue(AllowCrateSpawnsOnTopOfStructuresProperty, sourceProfile.AllowCrateSpawnsOnTopOfStructures);
		SetValue(EnableExtraStructurePreventionVolumesProperty, sourceProfile.EnableExtraStructurePreventionVolumes);
		SetValue(UseSingleplayerSettingsProperty, sourceProfile.UseSingleplayerSettings);
		SetValue(EnableDifficultyOverrideProperty, sourceProfile.EnableDifficultyOverride);
		SetValue(OverrideOfficialDifficultyProperty, sourceProfile.OverrideOfficialDifficulty);
		SetValue(DifficultyOffsetProperty, sourceProfile.DifficultyOffset);
		SetValue(DestroyTamesOverLevelClampProperty, sourceProfile.DestroyTamesOverLevelClamp);
		SetValue(EnableTributeDownloadsProperty, sourceProfile.EnableTributeDownloads);
		SetValue(PreventDownloadSurvivorsProperty, sourceProfile.PreventDownloadSurvivors);
		SetValue(PreventDownloadItemsProperty, sourceProfile.PreventDownloadItems);
		SetValue(PreventDownloadDinosProperty, sourceProfile.PreventDownloadDinos);
		SetValue(PreventUploadSurvivorsProperty, sourceProfile.PreventUploadSurvivors);
		SetValue(PreventUploadItemsProperty, sourceProfile.PreventUploadItems);
		SetValue(PreventUploadDinosProperty, sourceProfile.PreventUploadDinos);
		SetNullableValue(MaxTributeDinosProperty, sourceProfile.MaxTributeDinos);
		SetNullableValue(MaxTributeItemsProperty, sourceProfile.MaxTributeItems);
		SetValue(NoTransferFromFilteringProperty, sourceProfile.NoTransferFromFiltering);
		SetValue(DisableCustomFoldersInTributeInventoriesProperty, sourceProfile.DisableCustomFoldersInTributeInventories);
		SetValue(OverrideTributeCharacterExpirationSecondsProperty, sourceProfile.OverrideTributeCharacterExpirationSeconds);
		SetValue(OverrideTributeItemExpirationSecondsProperty, sourceProfile.OverrideTributeItemExpirationSeconds);
		SetValue(OverrideTributeDinoExpirationSecondsProperty, sourceProfile.OverrideTributeDinoExpirationSeconds);
		SetValue(OverrideMinimumDinoReuploadIntervalProperty, sourceProfile.OverrideMinimumDinoReuploadInterval);
		SetValue(TributeCharacterExpirationSecondsProperty, sourceProfile.TributeCharacterExpirationSeconds);
		SetValue(TributeItemExpirationSecondsProperty, sourceProfile.TributeItemExpirationSeconds);
		SetValue(TributeDinoExpirationSecondsProperty, sourceProfile.TributeDinoExpirationSeconds);
		SetValue(MinimumDinoReuploadIntervalProperty, sourceProfile.MinimumDinoReuploadInterval);
		SetValue(CrossARKAllowForeignDinoDownloadsProperty, sourceProfile.CrossARKAllowForeignDinoDownloads);
		SetValue(IncreasePvPRespawnIntervalProperty, sourceProfile.IncreasePvPRespawnInterval);
		SetValue(IncreasePvPRespawnIntervalCheckPeriodProperty, sourceProfile.IncreasePvPRespawnIntervalCheckPeriod);
		SetValue(IncreasePvPRespawnIntervalMultiplierProperty, sourceProfile.IncreasePvPRespawnIntervalMultiplier);
		SetValue(IncreasePvPRespawnIntervalBaseAmountProperty, sourceProfile.IncreasePvPRespawnIntervalBaseAmount);
		SetValue(PreventOfflinePvPProperty, sourceProfile.PreventOfflinePvP);
		SetValue(PreventOfflinePvPIntervalProperty, sourceProfile.PreventOfflinePvPInterval);
		SetValue(PreventOfflinePvPConnectionInvincibleIntervalProperty, sourceProfile.PreventOfflinePvPConnectionInvincibleInterval);
		SetValue(AutoPvETimerProperty, sourceProfile.AutoPvETimer);
		SetValue(AutoPvEUseSystemTimeProperty, sourceProfile.AutoPvEUseSystemTime);
		SetValue(AutoPvEStartTimeSecondsProperty, sourceProfile.AutoPvEStartTimeSeconds);
		SetValue(AutoPvEStopTimeSecondsProperty, sourceProfile.AutoPvEStopTimeSeconds);
		SetValue(MaxNumberOfPlayersInTribeProperty, sourceProfile.MaxNumberOfPlayersInTribe);
		SetValue(TribeNameChangeCooldownProperty, sourceProfile.TribeNameChangeCooldown);
		SetValue(TribeSlotReuseCooldownProperty, sourceProfile.TribeSlotReuseCooldown);
		SetValue(AllowTribeAlliancesProperty, sourceProfile.AllowTribeAlliances);
		SetValue(MaxAlliancesPerTribeProperty, sourceProfile.MaxAlliancesPerTribe);
		SetValue(MaxTribesPerAllianceProperty, sourceProfile.MaxTribesPerAlliance);
		SetValue(AllowTribeWarPvEProperty, sourceProfile.AllowTribeWarPvE);
		SetValue(AllowTribeWarCancelPvEProperty, sourceProfile.AllowTribeWarCancelPvE);
		SetValue(AllowCustomRecipesProperty, sourceProfile.AllowCustomRecipes);
		SetValue(CustomRecipeEffectivenessMultiplierProperty, sourceProfile.CustomRecipeEffectivenessMultiplier);
		SetValue(CustomRecipeSkillMultiplierProperty, sourceProfile.CustomRecipeSkillMultiplier);
		SetValue(EnableDiseasesProperty, sourceProfile.EnableDiseases);
		SetValue(NonPermanentDiseasesProperty, sourceProfile.NonPermanentDiseases);
		SetValue(OverrideNPCNetworkStasisRangeScaleProperty, sourceProfile.OverrideNPCNetworkStasisRangeScale);
		SetValue(NPCNetworkStasisRangeScalePlayerCountStartProperty, sourceProfile.NPCNetworkStasisRangeScalePlayerCountStart);
		SetValue(NPCNetworkStasisRangeScalePlayerCountEndProperty, sourceProfile.NPCNetworkStasisRangeScalePlayerCountEnd);
		SetValue(NPCNetworkStasisRangeScalePercentEndProperty, sourceProfile.NPCNetworkStasisRangeScalePercentEnd);
		SetValue(UseCorpseLocatorProperty, sourceProfile.UseCorpseLocator);
		SetValue(PreventSpawnAnimationsProperty, sourceProfile.PreventSpawnAnimations);
		SetValue(AllowUnlimitedRespecsProperty, sourceProfile.AllowUnlimitedRespecs);
		SetValue(AllowPlatformSaddleMultiFloorsProperty, sourceProfile.AllowPlatformSaddleMultiFloors);
		SetValue(PlatformSaddleBuildAreaBoundsMultiplierProperty, sourceProfile.PlatformSaddleBuildAreaBoundsMultiplier);
		SetValue(MaxGateFrameOnSaddlesProperty, sourceProfile.MaxGateFrameOnSaddles);
		SetValue(OxygenSwimSpeedStatMultiplierProperty, sourceProfile.OxygenSwimSpeedStatMultiplier);
		SetValue(SupplyCrateLootQualityMultiplierProperty, sourceProfile.SupplyCrateLootQualityMultiplier);
		SetValue(FishingLootQualityMultiplierProperty, sourceProfile.FishingLootQualityMultiplier);
		SetValue(UseCorpseLifeSpanMultiplierProperty, sourceProfile.UseCorpseLifeSpanMultiplier);
		SetValue(MinimumTimeBetweenInventoryRetrievalProperty, sourceProfile.MinimumTimeBetweenInventoryRetrieval);
		SetValue(GlobalPoweredBatteryDurabilityDecreasePerSecondProperty, sourceProfile.GlobalPoweredBatteryDurabilityDecreasePerSecond);
		SetValue(RandomSupplyCratePointsProperty, sourceProfile.RandomSupplyCratePoints);
		SetValue(FuelConsumptionIntervalMultiplierProperty, sourceProfile.FuelConsumptionIntervalMultiplier);
		SetValue(LimitNonPlayerDroppedItemsRangeProperty, sourceProfile.LimitNonPlayerDroppedItemsRange);
		SetValue(LimitNonPlayerDroppedItemsCountProperty, sourceProfile.LimitNonPlayerDroppedItemsCount);
		SetValue(EnableCryoSicknessPVEProperty, sourceProfile.EnableCryoSicknessPVE);
		SetValue(EnableCryopodNerfProperty, sourceProfile.EnableCryopodNerf);
		SetValue(CryopodNerfDurationProperty, sourceProfile.CryopodNerfDuration);
		SetValue(CryopodNerfDamageMultiplierProperty, sourceProfile.CryopodNerfDamageMultiplier);
		SetValue(CryopodNerfIncomingDamageMultiplierPercentProperty, sourceProfile.CryopodNerfIncomingDamageMultiplierPercent);
		SetValue(AllowTekSuitPowersInGenesisProperty, sourceProfile.AllowTekSuitPowersInGenesis);
		SetValue(DisableGenesisMissionsProperty, sourceProfile.DisableGenesisMissions);
		SetValue(DisableDefaultMapItemSetsProperty, sourceProfile.DisableDefaultMapItemSets);
		SetValue(DisableWorldBuffsProperty, sourceProfile.DisableWorldBuffs);
		SetValue(EnableWorldBuffScalingProperty, sourceProfile.EnableWorldBuffScaling);
		SetValue(WorldBuffScalingEfficacyProperty, sourceProfile.WorldBuffScalingEfficacy);
		SetValue(AdjustableMutagenSpawnDelayMultiplierProperty, sourceProfile.AdjustableMutagenSpawnDelayMultiplier);
		SetValue(MaxHexagonsPerCharacterProperty, sourceProfile.MaxHexagonsPerCharacter);
		SetValue(DisableHexagonStoreProperty, sourceProfile.DisableHexagonStore);
		SetValue(HexStoreAllowOnlyEngramTradeOptionProperty, sourceProfile.HexStoreAllowOnlyEngramTradeOption);
		SetValue(HexagonRewardMultiplierProperty, sourceProfile.HexagonRewardMultiplier);
		SetValue(HexagonCostMultiplierProperty, sourceProfile.HexagonCostMultiplier);
		SetValue(Ragnarok_EnableSettingsProperty, sourceProfile.Ragnarok_EnableSettings);
		SetValue(Ragnarok_AllowMultipleTamedUnicornsProperty, sourceProfile.Ragnarok_AllowMultipleTamedUnicorns);
		SetValue(Ragnarok_UnicornSpawnIntervalProperty, sourceProfile.Ragnarok_UnicornSpawnInterval);
		SetValue(Ragnarok_EnableVolcanoProperty, sourceProfile.Ragnarok_EnableVolcano);
		SetValue(Ragnarok_VolcanoIntervalProperty, sourceProfile.Ragnarok_VolcanoInterval);
		SetValue(Ragnarok_VolcanoIntensityProperty, sourceProfile.Ragnarok_VolcanoIntensity);
		SetValue(Fjordur_EnableSettingsProperty, sourceProfile.Fjordur_EnableSettings);
		SetValue(UseFjordurTraversalBuffProperty, sourceProfile.UseFjordurTraversalBuff);
		SetNullableValue(ItemStatClamps_GenericQualityProperty, sourceProfile.ItemStatClamps_GenericQuality);
		SetNullableValue(ItemStatClamps_ArmorProperty, sourceProfile.ItemStatClamps_Armor);
		SetNullableValue(ItemStatClamps_MaxDurabilityProperty, sourceProfile.ItemStatClamps_MaxDurability);
		SetNullableValue(ItemStatClamps_WeaponDamagePercentProperty, sourceProfile.ItemStatClamps_WeaponDamagePercent);
		SetNullableValue(ItemStatClamps_WeaponClipAmmoProperty, sourceProfile.ItemStatClamps_WeaponClipAmmo);
		SetNullableValue(ItemStatClamps_HypothermalInsulationProperty, sourceProfile.ItemStatClamps_HypothermalInsulation);
		SetNullableValue(ItemStatClamps_WeightProperty, sourceProfile.ItemStatClamps_Weight);
		SetNullableValue(ItemStatClamps_HyperthermalInsulationProperty, sourceProfile.ItemStatClamps_HyperthermalInsulation);
	}

	private void SyncServerDetails(ServerProfile sourceProfile)
	{
		SetValue(BranchNameProperty, sourceProfile.BranchName);
		SetValue(BranchPasswordProperty, sourceProfile.BranchPassword);
		SetValue(EventNameProperty, sourceProfile.EventName);
		SetValue(EventColorsChanceOverrideProperty, sourceProfile.EventColorsChanceOverride);
		SetNullableValue(NewYear1UTCProperty, sourceProfile.NewYear1UTC);
		SetNullableValue(NewYear2UTCProperty, sourceProfile.NewYear2UTC);
	}

	private void SyncServerFiles(ServerProfile sourceProfile)
	{
		SetValue(ServerFilesAdminsProperty, sourceProfile.ServerFilesAdmins);
		SetValue(EnableExclusiveJoinProperty, sourceProfile.EnableExclusiveJoin);
		SetValue(ServerFilesExclusiveProperty, sourceProfile.ServerFilesExclusive);
		SetValue(ServerFilesWhitelistedProperty, sourceProfile.ServerFilesWhitelisted);
		SaveServerFileAdministrators();
		SaveServerFileExclusive();
		SaveServerFileWhitelisted();
	}

	private void SyncSOTFSection(ServerProfile sourceProfile)
	{
		SetValue(SOTF_EnabledProperty, sourceProfile.SOTF_Enabled);
		SetValue(SOTF_DisableDeathSPectatorProperty, sourceProfile.SOTF_DisableDeathSPectator);
		SetValue(SOTF_OnlyAdminRejoinAsSpectatorProperty, sourceProfile.SOTF_OnlyAdminRejoinAsSpectator);
		SetValue(SOTF_GamePlayLoggingProperty, sourceProfile.SOTF_GamePlayLogging);
		SetValue(SOTF_OutputGameReportProperty, sourceProfile.SOTF_OutputGameReport);
		SetValue(SOTF_MaxNumberOfPlayersInTribeProperty, sourceProfile.SOTF_MaxNumberOfPlayersInTribe);
		SetValue(SOTF_BattleNumOfTribesToStartGameProperty, sourceProfile.SOTF_BattleNumOfTribesToStartGame);
		SetValue(SOTF_TimeToCollapseRODProperty, sourceProfile.SOTF_TimeToCollapseROD);
		SetValue(SOTF_BattleAutoStartGameIntervalProperty, sourceProfile.SOTF_BattleAutoStartGameInterval);
		SetValue(SOTF_BattleAutoRestartGameIntervalProperty, sourceProfile.SOTF_BattleAutoRestartGameInterval);
		SetValue(SOTF_BattleSuddenDeathIntervalProperty, sourceProfile.SOTF_BattleSuddenDeathInterval);
		SetValue(SOTF_NoEventsProperty, sourceProfile.SOTF_NoEvents);
		SetValue(SOTF_NoBossesProperty, sourceProfile.SOTF_NoBosses);
		SetValue(SOTF_BothBossesProperty, sourceProfile.SOTF_BothBosses);
		SetValue(SOTF_EvoEventIntervalProperty, sourceProfile.SOTF_EvoEventInterval);
		SetValue(SOTF_RingStartTimeProperty, sourceProfile.SOTF_RingStartTime);
	}

	private void SyncStackSizeOverridesSection(ServerProfile sourceProfile)
	{
		SetValue(ItemStackSizeMultiplierProperty, sourceProfile.ItemStackSizeMultiplier);
		sourceProfile.ConfigOverrideItemMaxQuantity.RenderToModel();
		ConfigOverrideItemMaxQuantity.Clear();
		ConfigOverrideItemMaxQuantity.FromIniValues(sourceProfile.ConfigOverrideItemMaxQuantity.ToIniValues());
		ConfigOverrideItemMaxQuantity.IsEnabled = ConfigOverrideItemMaxQuantity.Count > 0;
		ConfigOverrideItemMaxQuantity.RenderToView();
	}

	private void SyncStructuresSection(ServerProfile sourceProfile)
	{
		SetValue(StructureResistanceMultiplierProperty, sourceProfile.StructureResistanceMultiplier);
		SetValue(StructureDamageMultiplierProperty, sourceProfile.StructureDamageMultiplier);
		SetValue(StructureDamageRepairCooldownProperty, sourceProfile.StructureDamageRepairCooldown);
		SetValue(PvPStructureDecayProperty, sourceProfile.PvPStructureDecay);
		SetValue(PvPZoneStructureDamageMultiplierProperty, sourceProfile.PvPZoneStructureDamageMultiplier);
		SetValue(MaxStructuresInRangeProperty, sourceProfile.MaxStructuresInRange);
		SetValue(PerPlatformMaxStructuresMultiplierProperty, sourceProfile.PerPlatformMaxStructuresMultiplier);
		SetValue(MaxPlatformSaddleStructureLimitProperty, sourceProfile.MaxPlatformSaddleStructureLimit);
		SetValue(OverrideStructurePlatformPreventionProperty, sourceProfile.OverrideStructurePlatformPrevention);
		SetValue(FlyerPlatformAllowUnalignedDinoBasingProperty, sourceProfile.FlyerPlatformAllowUnalignedDinoBasing);
		SetValue(PvEAllowStructuresAtSupplyDropsProperty, sourceProfile.PvEAllowStructuresAtSupplyDrops);
		SetValue(EnableStructureDecayPvEProperty, sourceProfile.EnableStructureDecayPvE);
		SetValue(PvEStructureDecayPeriodMultiplierProperty, sourceProfile.PvEStructureDecayPeriodMultiplier);
		SetValue(AutoDestroyOldStructuresMultiplierProperty, sourceProfile.AutoDestroyOldStructuresMultiplier);
		SetValue(ForceAllStructureLockingProperty, sourceProfile.ForceAllStructureLocking);
		SetValue(PassiveDefensesDamageRiderlessDinosProperty, sourceProfile.PassiveDefensesDamageRiderlessDinos);
		SetValue(EnableAutoDestroyStructuresProperty, sourceProfile.EnableAutoDestroyStructures);
		SetValue(OnlyAutoDestroyCoreStructuresProperty, sourceProfile.OnlyAutoDestroyCoreStructures);
		SetValue(OnlyDecayUnsnappedCoreStructuresProperty, sourceProfile.OnlyDecayUnsnappedCoreStructures);
		SetValue(FastDecayUnsnappedCoreStructuresProperty, sourceProfile.FastDecayUnsnappedCoreStructures);
		SetValue(DestroyUnconnectedWaterPipesProperty, sourceProfile.DestroyUnconnectedWaterPipes);
		SetValue(DisableStructurePlacementCollisionProperty, sourceProfile.DisableStructurePlacementCollision);
		SetValue(IgnoreLimitMaxStructuresInRangeTypeFlagProperty, sourceProfile.IgnoreLimitMaxStructuresInRangeTypeFlag);
		SetValue(EnableFastDecayIntervalProperty, sourceProfile.EnableFastDecayInterval);
		SetValue(FastDecayIntervalProperty, sourceProfile.FastDecayInterval);
		SetValue(LimitTurretsInRangeProperty, sourceProfile.LimitTurretsInRange);
		SetValue(LimitTurretsRangeProperty, sourceProfile.LimitTurretsRange);
		SetValue(LimitTurretsNumProperty, sourceProfile.LimitTurretsNum);
		SetValue(HardLimitTurretsInRangeProperty, sourceProfile.HardLimitTurretsInRange);
		SetValue(AlwaysAllowStructurePickupProperty, sourceProfile.AlwaysAllowStructurePickup);
		SetValue(StructurePickupTimeAfterPlacementProperty, sourceProfile.StructurePickupTimeAfterPlacement);
		SetValue(StructurePickupHoldDurationProperty, sourceProfile.StructurePickupHoldDuration);
		SetValue(AllowIntegratedSPlusStructuresProperty, sourceProfile.AllowIntegratedSPlusStructures);
		SetValue(IgnoreStructuresPreventionVolumesProperty, sourceProfile.IgnoreStructuresPreventionVolumes);
		SetValue(GenesisUseStructuresPreventionVolumesProperty, sourceProfile.GenesisUseStructuresPreventionVolumes);
	}

	private void SyncSupplyCrateOverridesSection(ServerProfile sourceProfile)
	{
		sourceProfile.ConfigOverrideSupplyCrateItems.RenderToModel();
		ConfigOverrideSupplyCrateItems.Clear();
		ConfigOverrideSupplyCrateItems.FromIniValues(sourceProfile.ConfigOverrideSupplyCrateItems.ToIniValues());
		ConfigOverrideSupplyCrateItems.IsEnabled = ConfigOverrideSupplyCrateItems.Count > 0;
		ConfigOverrideSupplyCrateItems.RenderToView();
	}

	private void SyncExcludeItemIndicesOverridesSection(ServerProfile sourceProfile)
	{
		sourceProfile.ExcludeItemIndices.RenderToModel();
		ExcludeItemIndices.Clear();
		ExcludeItemIndices.FromIniValues(sourceProfile.ExcludeItemIndices.ToIniValues());
		ExcludeItemIndices.IsEnabled = ExcludeItemIndices.Count > 0;
		ExcludeItemIndices.RenderToView();
	}

	private void ServerFilesWatcher_Changed(object sender, FileSystemEventArgs e)
	{
		bool adminFile = false;
		bool exclusiveFile = false;
		bool whitelistFile = false;
		if (e.Name.Equals(Config.Default.ServerAdminFile, StringComparison.OrdinalIgnoreCase))
		{
			adminFile = true;
		}
		if (e.Name.Equals(Config.Default.ServerExclusiveFile, StringComparison.OrdinalIgnoreCase))
		{
			exclusiveFile = true;
		}
		if (e.Name.Equals(Config.Default.ServerWhitelistFile, StringComparison.OrdinalIgnoreCase))
		{
			whitelistFile = true;
		}
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			LoadServerFiles(adminFile, exclusiveFile, whitelistFile);
		}).DoNotWait();
	}

	private void ServerFilesWatcher_Error(object sender, ErrorEventArgs e)
	{
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			SetupServerFilesWatcher();
		}).DoNotWait();
	}

	public void DestroyServerFilesWatcher()
	{
		if (_serverFilesWatcherBinary != null)
		{
			_serverFilesWatcherBinary.EnableRaisingEvents = false;
			_serverFilesWatcherBinary.Changed -= ServerFilesWatcher_Changed;
			_serverFilesWatcherBinary.Created -= ServerFilesWatcher_Changed;
			_serverFilesWatcherBinary.Deleted -= ServerFilesWatcher_Changed;
			_serverFilesWatcherBinary.Error -= ServerFilesWatcher_Error;
			_serverFilesWatcherBinary = null;
		}
		if (_serverFilesWatcherSaved != null)
		{
			_serverFilesWatcherSaved.EnableRaisingEvents = false;
			_serverFilesWatcherSaved.Changed -= ServerFilesWatcher_Changed;
			_serverFilesWatcherSaved.Created -= ServerFilesWatcher_Changed;
			_serverFilesWatcherSaved.Deleted -= ServerFilesWatcher_Changed;
			_serverFilesWatcherSaved.Error -= ServerFilesWatcher_Error;
			_serverFilesWatcherSaved = null;
		}
	}

	public void SetupServerFilesWatcher()
	{
		if (_serverFilesWatcherBinary != null || _serverFilesWatcherSaved != null)
		{
			DestroyServerFilesWatcher();
		}
		if (!EnableServerFilesWatcher)
		{
			return;
		}
		string text = Path.Combine(InstallDirectory, Config.Default.ServerBinaryRelativePath);
		if (!string.IsNullOrWhiteSpace(text) && Directory.Exists(text))
		{
			_serverFilesWatcherBinary = new FileSystemWatcher
			{
				Path = text,
				NotifyFilter = NotifyFilters.LastWrite
			};
			_serverFilesWatcherBinary.Changed += ServerFilesWatcher_Changed;
			_serverFilesWatcherBinary.Created += ServerFilesWatcher_Changed;
			_serverFilesWatcherBinary.Deleted += ServerFilesWatcher_Changed;
			_serverFilesWatcherBinary.Error += ServerFilesWatcher_Error;
			_serverFilesWatcherBinary.EnableRaisingEvents = true;
			text = Path.Combine(InstallDirectory, Config.Default.SavedRelativePath);
			if (!string.IsNullOrWhiteSpace(text) && Directory.Exists(text))
			{
				_serverFilesWatcherSaved = new FileSystemWatcher
				{
					Path = text,
					NotifyFilter = NotifyFilters.LastWrite
				};
				_serverFilesWatcherSaved.Changed += ServerFilesWatcher_Changed;
				_serverFilesWatcherSaved.Created += ServerFilesWatcher_Changed;
				_serverFilesWatcherSaved.Deleted += ServerFilesWatcher_Changed;
				_serverFilesWatcherSaved.Error += ServerFilesWatcher_Error;
				_serverFilesWatcherSaved.EnableRaisingEvents = true;
			}
		}
	}

	public void LoadServerFiles(bool adminFile, bool exclusiveFile, bool whitelistFile)
	{
		try
		{
			PlayerUserList serverFilesAdmins = ServerFilesAdmins ?? new PlayerUserList();
			PlayerUserList serverFilesExclusive = ServerFilesExclusive ?? new PlayerUserList();
			PlayerUserList serverFilesWhitelisted = ServerFilesWhitelisted ?? new PlayerUserList();
			List<string> list = new List<string>();
			string[] array = null;
			string[] array2 = null;
			string[] array3 = null;
			if (adminFile)
			{
				string path = Path.Combine(InstallDirectory, Config.Default.SavedRelativePath, Config.Default.ServerAdminFile);
				if (File.Exists(path))
				{
					array = File.ReadAllLines(path);
					list.AddRange(array);
				}
			}
			if (exclusiveFile)
			{
				string path2 = Path.Combine(InstallDirectory, Config.Default.ServerBinaryRelativePath, Config.Default.ServerExclusiveFile);
				if (File.Exists(path2))
				{
					array2 = File.ReadAllLines(path2);
					list.AddRange(array2);
				}
			}
			if (whitelistFile)
			{
				string path3 = Path.Combine(InstallDirectory, Config.Default.ServerBinaryRelativePath, Config.Default.ServerWhitelistFile);
				if (File.Exists(path3))
				{
					array3 = File.ReadAllLines(path3);
					list.AddRange(array3);
				}
			}
			list = list.Distinct().ToList();
			SteamUserDetailResponse steamUserDetails = SteamUtils.GetSteamUserDetails(list);
			if (adminFile && array != null)
			{
				serverFilesAdmins = PlayerUserList.GetList(steamUserDetails, array);
			}
			if (exclusiveFile && array2 != null)
			{
				serverFilesExclusive = PlayerUserList.GetList(steamUserDetails, array2);
			}
			if (whitelistFile && array3 != null)
			{
				serverFilesWhitelisted = PlayerUserList.GetList(steamUserDetails, array3);
			}
			ServerFilesAdmins = serverFilesAdmins;
			ServerFilesExclusive = serverFilesExclusive;
			ServerFilesWhitelisted = serverFilesWhitelisted;
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_ServerFilesLoadErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	public void SaveServerFileAdministrators()
	{
		try
		{
			string text = Path.Combine(InstallDirectory, Config.Default.SavedRelativePath);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.WriteAllLines(Path.Combine(text, Config.Default.ServerAdminFile), ServerFilesAdmins.ToEnumerable());
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_ServerFilesSaveErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	public void SaveServerFileExclusive()
	{
		try
		{
			string text = Path.Combine(InstallDirectory, Config.Default.ServerBinaryRelativePath);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.WriteAllLines(Path.Combine(text, Config.Default.ServerExclusiveFile), ServerFilesExclusive.ToEnumerable());
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_ServerFilesSaveErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	public void SaveServerFileWhitelisted()
	{
		try
		{
			string text = Path.Combine(InstallDirectory, Config.Default.ServerBinaryRelativePath);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.WriteAllLines(Path.Combine(text, Config.Default.ServerWhitelistFile), ServerFilesWhitelisted.ToEnumerable());
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_ServerFilesSaveErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	public static string GetProfileMapFileName(ServerProfile profile)
	{
		return GetProfileMapFileName(profile?.ServerMap, profile?.PGM_Enabled ?? false, profile?.PGM_Name);
	}

	public static string GetProfileMapFileName(string serverMap, bool pgmEnabled, string pgmName)
	{
		if (pgmEnabled)
		{
			return (pgmName ?? string.Empty) + "_V2";
		}
		return ModUtils.GetMapName(serverMap);
	}

	public static string GetProfileMapModId(ServerProfile profile)
	{
		return GetProfileMapModId(profile?.ServerMap, profile?.PGM_Enabled ?? false);
	}

	public static string GetProfileMapModId(string serverMap, bool pgmEnabled)
	{
		if (pgmEnabled)
		{
			return string.Empty;
		}
		return ModUtils.GetMapModId(serverMap);
	}

	public static string GetProfileMapName(ServerProfile profile)
	{
		return GetProfileMapName(profile?.ServerMap, profile?.PGM_Enabled ?? false);
	}

	public static string GetProfileMapName(string serverMap, bool pgmEnabled)
	{
		if (pgmEnabled)
		{
			return Config.Default.DefaultServerMap_PGM;
		}
		return ModUtils.GetMapName(serverMap);
	}

	public static string GetProfileSaveGamesPath(ServerProfile profile)
	{
		return GetProfileSaveGamesPath(profile?.InstallDirectory);
	}

	public static string GetProfileSaveGamesPath(string installDirectory)
	{
		return Path.Combine(installDirectory ?? string.Empty, Config.Default.SavedRelativePath, Config.Default.SaveGamesRelativePath);
	}

	public static string GetProfileSavePath(ServerProfile profile)
	{
		return GetProfileSavePath(profile?.InstallDirectory, profile?.AltSaveDirectoryName, profile?.PGM_Enabled ?? false, profile?.PGM_Name);
	}

	public static string GetProfileSavePath(string installDirectory, string altSaveDirectoryName, bool pgmEnabled, string pgmName)
	{
		if (!string.IsNullOrWhiteSpace(altSaveDirectoryName))
		{
			if (pgmEnabled)
			{
				return Path.Combine(installDirectory ?? string.Empty, Config.Default.SavedRelativePath, altSaveDirectoryName, Config.Default.SavedPGMRelativePath, pgmName ?? string.Empty);
			}
			return Path.Combine(installDirectory ?? string.Empty, Config.Default.SavedRelativePath, altSaveDirectoryName);
		}
		if (pgmEnabled)
		{
			return Path.Combine(installDirectory ?? string.Empty, Config.Default.SavedFilesRelativePath, Config.Default.SavedPGMRelativePath, pgmName ?? string.Empty);
		}
		return Path.Combine(installDirectory ?? string.Empty, Config.Default.SavedFilesRelativePath);
	}
}
