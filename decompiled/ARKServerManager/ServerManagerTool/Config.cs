using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using ServerManagerTool.DiscordBot.Enums;
using ServerManagerTool.DiscordBot.Models;

namespace ServerManagerTool;

[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "17.2.0.0")]
public sealed class Config : ApplicationSettingsBase
{
	private static Config defaultInstance = (Config)SettingsBase.Synchronized(new Config());

	public static Config Default => defaultInstance;

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://steamcdn-a.akamaihd.net/client/installer/steamcmd.zip")]
	public string SteamCmdUrl => (string)this["SteamCmdUrl"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("SteamCMD.exe")]
	public string SteamCmdExe => (string)this["SteamCmdExe"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("SteamCMD")]
	public string SteamCmdDir => (string)this["SteamCmdDir"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("SteamCMD.zip")]
	public string SteamCmdZip => (string)this["SteamCmdZip"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("+login anonymous +quit")]
	public string SteamCmdInstallArgs => (string)this["SteamCmdInstallArgs"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string ConfigDirectory
	{
		get
		{
			return (string)this["ConfigDirectory"];
		}
		set
		{
			this["ConfigDirectory"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("+force_install_dir \"{1}\"  +login {0} \"+app_update {2} {3} {4}\" +quit")]
	public string SteamCmdInstallServerArgsFormat => (string)this["SteamCmdInstallServerArgsFormat"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Servers")]
	public string ServersInstallDir => (string)this["ServersInstallDir"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Unnamed Profile")]
	public string DefaultServerProfileName => (string)this["DefaultServerProfileName"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Unnamed Server")]
	public string DefaultServerName => (string)this["DefaultServerName"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("ShooterGame\\Binaries\\Win64")]
	public string ServerBinaryRelativePath => (string)this["ServerBinaryRelativePath"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("ShooterGame\\Saved\\Config\\WindowsServer")]
	public string ServerConfigRelativePath => (string)this["ServerConfigRelativePath"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("ShooterGameServer.exe")]
	public string ServerExe => (string)this["ServerExe"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("?QueryPort={0}")]
	public string ServerCommandLineArgsMatchFormat => (string)this["ServerCommandLineArgsMatchFormat"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("-nosteamclient -game -server")]
	public string ServerCommandLineStandardArgs => (string)this["ServerCommandLineStandardArgs"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Profiles")]
	public string ProfilesDir => (string)this["ProfilesDir"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue(".profile")]
	public string ProfileExtension => (string)this["ProfileExtension"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string DataDir
	{
		get
		{
			return (string)this["DataDir"];
		}
		set
		{
			this["DataDir"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("ShooterGameServer")]
	public string ServerProcessName => (string)this["ServerProcessName"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("GameUserSettings.ini")]
	public string ServerGameUserSettingsConfigFile => (string)this["ServerGameUserSettingsConfigFile"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue(".ini")]
	public string IniExtension => (string)this["IniExtension"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("*.profile,*.ini")]
	public string LoadProfileExtensionList => (string)this["LoadProfileExtensionList"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string MachinePublicIP
	{
		get
		{
			return (string)this["MachinePublicIP"];
		}
		set
		{
			this["MachinePublicIP"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool ManageFirewallAutomatically
	{
		get
		{
			return (bool)this["ManageFirewallAutomatically"];
		}
		set
		{
			this["ManageFirewallAutomatically"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Logs")]
	public string LogsDir => (string)this["LogsDir"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("?MultiHome={0}")]
	public string ServerCommandLineArgsIPMatchFormat => (string)this["ServerCommandLineArgsIPMatchFormat"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://raw.githubusercontent.com/Bletch1971/ServerManagers/master/ASM/latest.txt")]
	public string LatestASMVersionUrl => (string)this["LatestASMVersionUrl"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("720")]
	public int UpdateCheckTime => (int)this["UpdateCheckTime"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("ShooterGame\\Saved\\SavedArks")]
	public string SavedFilesRelativePath => (string)this["SavedFilesRelativePath"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool UpgradeConfig
	{
		get
		{
			return (bool)this["UpgradeConfig"];
		}
		set
		{
			this["UpgradeConfig"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("1")]
	public int RCON_PlayerListSort
	{
		get
		{
			return (int)this["RCON_PlayerListSort"];
		}
		set
		{
			this["RCON_PlayerListSort"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("2")]
	public int RCON_PlayerListFilter
	{
		get
		{
			return (int)this["RCON_PlayerListFilter"];
		}
		set
		{
			this["RCON_PlayerListFilter"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string RCON_AdminName
	{
		get
		{
			return (string)this["RCON_AdminName"];
		}
		set
		{
			this["RCON_AdminName"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://arkservermanager.freeforums.net/thread/1194/faq-frequently-asked")]
	public string HelpUrl => (string)this["HelpUrl"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string OpenRCON_ServerIP
	{
		get
		{
			return (string)this["OpenRCON_ServerIP"];
		}
		set
		{
			this["OpenRCON_ServerIP"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("32330")]
	public int OpenRCON_RCONPort
	{
		get
		{
			return (int)this["OpenRCON_RCONPort"];
		}
		set
		{
			this["OpenRCON_RCONPort"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("en-US")]
	public string CultureName
	{
		get
		{
			return (string)this["CultureName"];
		}
		set
		{
			this["CultureName"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionAdministrationIsExpanded
	{
		get
		{
			return (bool)this["SectionAdministrationIsExpanded"];
		}
		set
		{
			this["SectionAdministrationIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionAutomaticManagementIsExpanded
	{
		get
		{
			return (bool)this["SectionAutomaticManagementIsExpanded"];
		}
		set
		{
			this["SectionAutomaticManagementIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionRulesIsExpanded
	{
		get
		{
			return (bool)this["SectionRulesIsExpanded"];
		}
		set
		{
			this["SectionRulesIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionChatAndNotificationsIsExpanded
	{
		get
		{
			return (bool)this["SectionChatAndNotificationsIsExpanded"];
		}
		set
		{
			this["SectionChatAndNotificationsIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionHUDAndVisualsIsExpanded
	{
		get
		{
			return (bool)this["SectionHUDAndVisualsIsExpanded"];
		}
		set
		{
			this["SectionHUDAndVisualsIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionPlayerSettingsIsExpanded
	{
		get
		{
			return (bool)this["SectionPlayerSettingsIsExpanded"];
		}
		set
		{
			this["SectionPlayerSettingsIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionDinoSettingsIsExpanded
	{
		get
		{
			return (bool)this["SectionDinoSettingsIsExpanded"];
		}
		set
		{
			this["SectionDinoSettingsIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionEnvironmentIsExpanded
	{
		get
		{
			return (bool)this["SectionEnvironmentIsExpanded"];
		}
		set
		{
			this["SectionEnvironmentIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionStructuresIsExpanded
	{
		get
		{
			return (bool)this["SectionStructuresIsExpanded"];
		}
		set
		{
			this["SectionStructuresIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionEngramsIsExpanded
	{
		get
		{
			return (bool)this["SectionEngramsIsExpanded"];
		}
		set
		{
			this["SectionEngramsIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionCustomLevelsIsExpanded
	{
		get
		{
			return (bool)this["SectionCustomLevelsIsExpanded"];
		}
		set
		{
			this["SectionCustomLevelsIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionSOTFIsExpanded
	{
		get
		{
			return (bool)this["SectionSOTFIsExpanded"];
		}
		set
		{
			this["SectionSOTFIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("1000")]
	public int CustomLevelXPIncrease_Player
	{
		get
		{
			return (int)this["CustomLevelXPIncrease_Player"];
		}
		set
		{
			this["CustomLevelXPIncrease_Player"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("1000")]
	public int CustomLevelXPIncrease_Dino
	{
		get
		{
			return (int)this["CustomLevelXPIncrease_Dino"];
		}
		set
		{
			this["CustomLevelXPIncrease_Dino"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://survivetheark.com/index.php?/forums/forum/5-changelog-patch-notes/")]
	public string AppPatchNotesUrl => (string)this["AppPatchNotesUrl"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://survivetheark.com/index.php?/forums/forum/9-changelog-patch-notes/")]
	public string AppPatchNotesUrlSotF => (string)this["AppPatchNotesUrlSotF"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool RunAsAdministratorPrompt
	{
		get
		{
			return (bool)this["RunAsAdministratorPrompt"];
		}
		set
		{
			this["RunAsAdministratorPrompt"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool AutoUpdate_EnableUpdate
	{
		get
		{
			return (bool)this["AutoUpdate_EnableUpdate"];
		}
		set
		{
			this["AutoUpdate_EnableUpdate"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("60")]
	public int AutoUpdate_UpdatePeriod
	{
		get
		{
			return (int)this["AutoUpdate_UpdatePeriod"];
		}
		set
		{
			this["AutoUpdate_UpdatePeriod"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("15")]
	public int ServerShutdown_GracePeriod
	{
		get
		{
			return (int)this["ServerShutdown_GracePeriod"];
		}
		set
		{
			this["ServerShutdown_GracePeriod"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Server shutdown required. Server will shutdown in {minutes} minutes. Please logout before shutdown to prevent character corruption.")]
	public string ServerShutdown_GraceMessage1
	{
		get
		{
			return (string)this["ServerShutdown_GraceMessage1"];
		}
		set
		{
			this["ServerShutdown_GraceMessage1"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Server shutdown required. Server will shutdown in 1 minute. Please logout before shutdown to prevent character corruption.")]
	public string ServerShutdown_GraceMessage2
	{
		get
		{
			return (string)this["ServerShutdown_GraceMessage2"];
		}
		set
		{
			this["ServerShutdown_GraceMessage2"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Server shutdown required. Server is shutting down now.")]
	public string ServerShutdown_GraceMessage3
	{
		get
		{
			return (string)this["ServerShutdown_GraceMessage3"];
		}
		set
		{
			this["ServerShutdown_GraceMessage3"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("LastUpdatedASM.txt")]
	public string LastUpdatedTimeFile => (string)this["LastUpdatedTimeFile"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Server shutdown required. Server is about to shutdown, performing a world save.")]
	public string ServerShutdown_WorldSaveMessage
	{
		get
		{
			return (string)this["ServerShutdown_WorldSaveMessage"];
		}
		set
		{
			this["ServerShutdown_WorldSaveMessage"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool ServerShutdown_EnableWorldSave
	{
		get
		{
			return (bool)this["ServerShutdown_EnableWorldSave"];
		}
		set
		{
			this["ServerShutdown_EnableWorldSave"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("RunServer.cmd")]
	public string LauncherFile => (string)this["LauncherFile"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("+login {0} +workshop_download_item {1} {2} +quit")]
	public string SteamCmdInstallModArgsFormat => (string)this["SteamCmdInstallModArgsFormat"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("steamapps\\workshop\\content\\{0}\\")]
	public string AppSteamWorkshopFolderRelativePath => (string)this["AppSteamWorkshopFolderRelativePath"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("ShooterGame\\Content\\Mods")]
	public string ServerModsRelativePath => (string)this["ServerModsRelativePath"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string AutoUpdate_CacheDir
	{
		get
		{
			return (string)this["AutoUpdate_CacheDir"];
		}
		set
		{
			this["AutoUpdate_CacheDir"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool ServerUpdate_UpdateModsWhenUpdatingServer
	{
		get
		{
			return (bool)this["ServerUpdate_UpdateModsWhenUpdatingServer"];
		}
		set
		{
			this["ServerUpdate_UpdateModsWhenUpdatingServer"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool ServerUpdate_ForceUpdateMods
	{
		get
		{
			return (bool)this["ServerUpdate_ForceUpdateMods"];
		}
		set
		{
			this["ServerUpdate_ForceUpdateMods"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool ServerUpdate_ForceCopyMods
	{
		get
		{
			return (bool)this["ServerUpdate_ForceCopyMods"];
		}
		set
		{
			this["ServerUpdate_ForceCopyMods"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("AlarmPostCredentials.txt")]
	public string WebAlarmFile => (string)this["WebAlarmFile"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("ShooterGame\\Saved")]
	public string SavedRelativePath => (string)this["SavedRelativePath"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SteamCmdRedirectOutput
	{
		get
		{
			return (bool)this["SteamCmdRedirectOutput"];
		}
		set
		{
			this["SteamCmdRedirectOutput"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string SteamCmdIgnoreExitStatusCodes
	{
		get
		{
			return (string)this["SteamCmdIgnoreExitStatusCodes"];
		}
		set
		{
			this["SteamCmdIgnoreExitStatusCodes"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool AutoUpdate_UseSmartCopy
	{
		get
		{
			return (bool)this["AutoUpdate_UseSmartCopy"];
		}
		set
		{
			this["AutoUpdate_UseSmartCopy"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string StyleName
	{
		get
		{
			return (string)this["StyleName"];
		}
		set
		{
			this["StyleName"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("workshopcache_{0}.json")]
	public string WorkshopCacheFile => (string)this["WorkshopCacheFile"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string Email_Host
	{
		get
		{
			return (string)this["Email_Host"];
		}
		set
		{
			this["Email_Host"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("25")]
	public int Email_Port
	{
		get
		{
			return (int)this["Email_Port"];
		}
		set
		{
			this["Email_Port"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool Email_UseSSL
	{
		get
		{
			return (bool)this["Email_UseSSL"];
		}
		set
		{
			this["Email_UseSSL"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool Email_UseDetaultCredentials
	{
		get
		{
			return (bool)this["Email_UseDetaultCredentials"];
		}
		set
		{
			this["Email_UseDetaultCredentials"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string Email_Username
	{
		get
		{
			return (string)this["Email_Username"];
		}
		set
		{
			this["Email_Username"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string Email_Password
	{
		get
		{
			return (string)this["Email_Password"];
		}
		set
		{
			this["Email_Password"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string Email_From
	{
		get
		{
			return (string)this["Email_From"];
		}
		set
		{
			this["Email_From"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string Email_To
	{
		get
		{
			return (string)this["Email_To"];
		}
		set
		{
			this["Email_To"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool EmailNotify_AutoUpdate
	{
		get
		{
			return (bool)this["EmailNotify_AutoUpdate"];
		}
		set
		{
			this["EmailNotify_AutoUpdate"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool EmailNotify_AutoRestart
	{
		get
		{
			return (bool)this["EmailNotify_AutoRestart"];
		}
		set
		{
			this["EmailNotify_AutoRestart"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string SteamCmd_Username
	{
		get
		{
			return (string)this["SteamCmd_Username"];
		}
		set
		{
			this["SteamCmd_Username"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("anonymous")]
	public string SteamCmd_AnonymousUsername => (string)this["SteamCmd_AnonymousUsername"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool SteamCmd_UseAnonymousCredentials
	{
		get
		{
			return (bool)this["SteamCmd_UseAnonymousCredentials"];
		}
		set
		{
			this["SteamCmd_UseAnonymousCredentials"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("+login {0} {1} +quit")]
	public string SteamCmdAuthenticateArgs => (string)this["SteamCmdAuthenticateArgs"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("steamapps\\workshop")]
	public string SteamWorkshopFolderRelativePath => (string)this["SteamWorkshopFolderRelativePath"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("appworkshop_{0}.acf")]
	public string AppSteamWorkshopFile => (string)this["AppSteamWorkshopFile"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string SteamCmd_Password
	{
		get
		{
			return (string)this["SteamCmd_Password"];
		}
		set
		{
			this["SteamCmd_Password"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool ValidateProfileOnServerStart
	{
		get
		{
			return (bool)this["ValidateProfileOnServerStart"];
		}
		set
		{
			this["ValidateProfileOnServerStart"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionCustomGameUserSettingsIsExpanded
	{
		get
		{
			return (bool)this["SectionCustomGameUserSettingsIsExpanded"];
		}
		set
		{
			this["SectionCustomGameUserSettingsIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionCustomGameSettingsIsExpanded
	{
		get
		{
			return (bool)this["SectionCustomGameSettingsIsExpanded"];
		}
		set
		{
			this["SectionCustomGameSettingsIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool ServerUpdate_OnServerStart
	{
		get
		{
			return (bool)this["ServerUpdate_OnServerStart"];
		}
		set
		{
			this["ServerUpdate_OnServerStart"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("346110")]
	public string AppId => (string)this["AppId"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("407530")]
	public string AppId_SotF => (string)this["AppId_SotF"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("376030")]
	public string AppIdServer => (string)this["AppIdServer"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("445400")]
	public string AppIdServer_SotF => (string)this["AppIdServer_SotF"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("steam_appid.txt")]
	public string ServerAppIdFile => (string)this["ServerAppIdFile"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Clusters")]
	public string ClustersDir => (string)this["ClustersDir"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://raw.githubusercontent.com/Bletch1971/ServerManagers/master/ASM/beta/latest.txt")]
	public string LatestASMBetaVersionUrl => (string)this["LatestASMBetaVersionUrl"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://raw.githubusercontent.com/Bletch1971/ServerManagers/master/ASM/beta/latest.zip")]
	public string LatestASMBetaDownloadUrl => (string)this["LatestASMBetaDownloadUrl"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://raw.githubusercontent.com/Bletch1971/ServerManagers/master/ASM/latest.zip")]
	public string LatestASMDownloadUrl => (string)this["LatestASMDownloadUrl"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://arkservermanager.freeforums.net/thread/5193/downloads")]
	public string LatestASMPatchNotesUrl => (string)this["LatestASMPatchNotesUrl"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://arkservermanager.freeforums.net/board/11/beta-testers")]
	public string LatestASMBetaPatchNotesUrl => (string)this["LatestASMBetaPatchNotesUrl"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("PlayersJoinNoCheckList.txt")]
	public string ServerWhitelistFile => (string)this["ServerWhitelistFile"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("AllowedCheaterSteamIDs.txt")]
	public string ServerAdminFile => (string)this["ServerAdminFile"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionServerFilesIsExpanded
	{
		get
		{
			return (bool)this["SectionServerFilesIsExpanded"];
		}
		set
		{
			this["SectionServerFilesIsExpanded"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("PlayersExclusiveJoinList.txt")]
	public string ServerExclusiveFile => (string)this["ServerExclusiveFile"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool EmailNotify_ShutdownRestart
	{
		get
		{
			return (bool)this["EmailNotify_ShutdownRestart"];
		}
		set
		{
			this["EmailNotify_ShutdownRestart"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Server")]
	public string DefaultServerFolderName => (string)this["DefaultServerFolderName"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://servermanagers.azurewebsites.net/api/server/{0}/{1}/{2}/{3}")]
	public string ServerStatusUrlFormat => (string)this["ServerStatusUrlFormat"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("PGARK")]
	public string DefaultServerMap_PGM => (string)this["DefaultServerMap_PGM"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("PGArks")]
	public string SavedPGMRelativePath => (string)this["SavedPGMRelativePath"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("AsmPGArk")]
	public string DefaultPGMapName => (string)this["DefaultPGMapName"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public string SectionPGMIsExpanded
	{
		get
		{
			return (string)this["SectionPGMIsExpanded"];
		}
		set
		{
			this["SectionPGMIsExpanded"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("_backup_")]
	public string BackupDir => (string)this["BackupDir"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Game.ini")]
	public string ServerGameConfigFile => (string)this["ServerGameConfigFile"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionMapSpawnerOverridesIsExpanded
	{
		get
		{
			return (bool)this["SectionMapSpawnerOverridesIsExpanded"];
		}
		set
		{
			this["SectionMapSpawnerOverridesIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Server shutdown has been cancelled.")]
	public string ServerShutdown_CancelMessage
	{
		get
		{
			return (string)this["ServerShutdown_CancelMessage"];
		}
		set
		{
			this["ServerShutdown_CancelMessage"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionCraftingOverridesIsExpanded
	{
		get
		{
			return (bool)this["SectionCraftingOverridesIsExpanded"];
		}
		set
		{
			this["SectionCraftingOverridesIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionSupplyCrateOverridesIsExpanded
	{
		get
		{
			return (bool)this["SectionSupplyCrateOverridesIsExpanded"];
		}
		set
		{
			this["SectionSupplyCrateOverridesIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionExcludeItemIndicesOverridesIsExpanded
	{
		get
		{
			return (bool)this["SectionExcludeItemIndicesOverridesIsExpanded"];
		}
		set
		{
			this["SectionExcludeItemIndicesOverridesIsExpanded"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://steamcommunity.com/dev/apikey")]
	public string SteamAPIKeyUrl => (string)this["SteamAPIKeyUrl"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool ServerUpdate_ForceUpdateModsIfNoSteamInfo
	{
		get
		{
			return (bool)this["ServerUpdate_ForceUpdateModsIfNoSteamInfo"];
		}
		set
		{
			this["ServerUpdate_ForceUpdateModsIfNoSteamInfo"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool AutoBackup_EnableBackup
	{
		get
		{
			return (bool)this["AutoBackup_EnableBackup"];
		}
		set
		{
			this["AutoBackup_EnableBackup"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("60")]
	public int AutoBackup_BackupPeriod
	{
		get
		{
			return (int)this["AutoBackup_BackupPeriod"];
		}
		set
		{
			this["AutoBackup_BackupPeriod"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool AutoBackup_ParallelBackup
	{
		get
		{
			return (bool)this["AutoBackup_ParallelBackup"];
		}
		set
		{
			this["AutoBackup_ParallelBackup"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("10")]
	public int AutoBackup_SequencialDelayPeriod
	{
		get
		{
			return (int)this["AutoBackup_SequencialDelayPeriod"];
		}
		set
		{
			this["AutoBackup_SequencialDelayPeriod"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool EmailNotify_AutoBackup
	{
		get
		{
			return (bool)this["EmailNotify_AutoBackup"];
		}
		set
		{
			this["EmailNotify_AutoBackup"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool AutoBackup_DeleteOldFiles
	{
		get
		{
			return (bool)this["AutoBackup_DeleteOldFiles"];
		}
		set
		{
			this["AutoBackup_DeleteOldFiles"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("30")]
	public int AutoBackup_DeleteInterval
	{
		get
		{
			return (int)this["AutoBackup_DeleteInterval"];
		}
		set
		{
			this["AutoBackup_DeleteInterval"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("A world save is about to be performed, you may experience some lag during this process. Please be patient.")]
	public string ServerBackup_WorldSaveMessage
	{
		get
		{
			return (string)this["ServerBackup_WorldSaveMessage"];
		}
		set
		{
			this["ServerBackup_WorldSaveMessage"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool AutoUpdate_RetryOnFail
	{
		get
		{
			return (bool)this["AutoUpdate_RetryOnFail"];
		}
		set
		{
			this["AutoUpdate_RetryOnFail"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://arkservermanager.freeforums.net/thread/3024/get-own-steam-web-api")]
	public string SteamWebAPIKeyHelpUrl => (string)this["SteamWebAPIKeyHelpUrl"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool AutoUpdate_ShowUpdateReason
	{
		get
		{
			return (bool)this["AutoUpdate_ShowUpdateReason"];
		}
		set
		{
			this["AutoUpdate_ShowUpdateReason"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue(".asmbak")]
	public string BackupServerExtension => (string)this["BackupServerExtension"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("5")]
	public int ScheduledTasksCheckTime => (int)this["ScheduledTasksCheckTime"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool AutoUpdate_ValidateServerFiles
	{
		get
		{
			return (bool)this["AutoUpdate_ValidateServerFiles"];
		}
		set
		{
			this["AutoUpdate_ValidateServerFiles"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool AutoUpdate_OverrideServerStartup
	{
		get
		{
			return (bool)this["AutoUpdate_OverrideServerStartup"];
		}
		set
		{
			this["AutoUpdate_OverrideServerStartup"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string ServerManagerUniqueKey
	{
		get
		{
			return (string)this["ServerManagerUniqueKey"];
		}
		set
		{
			this["ServerManagerUniqueKey"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool SectionSupplyCrateOverridesEnabled
	{
		get
		{
			return (bool)this["SectionSupplyCrateOverridesEnabled"];
		}
		set
		{
			this["SectionSupplyCrateOverridesEnabled"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool SectionExcludeItemIndicesOverridesEnabled
	{
		get
		{
			return (bool)this["SectionExcludeItemIndicesOverridesEnabled"];
		}
		set
		{
			this["SectionExcludeItemIndicesOverridesEnabled"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool SectionCraftingOverridesEnabled
	{
		get
		{
			return (bool)this["SectionCraftingOverridesEnabled"];
		}
		set
		{
			this["SectionCraftingOverridesEnabled"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool SectionMapSpawnerOverridesEnabled
	{
		get
		{
			return (bool)this["SectionMapSpawnerOverridesEnabled"];
		}
		set
		{
			this["SectionMapSpawnerOverridesEnabled"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool AutoUpdate_ParallelUpdate
	{
		get
		{
			return (bool)this["AutoUpdate_ParallelUpdate"];
		}
		set
		{
			this["AutoUpdate_ParallelUpdate"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Server Update Reason:")]
	public string AutoUpdate_UpdateReasonPrefix
	{
		get
		{
			return (string)this["AutoUpdate_UpdateReasonPrefix"];
		}
		set
		{
			this["AutoUpdate_UpdateReasonPrefix"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("The server is stopping.")]
	public string Alert_ServerStopMessage
	{
		get
		{
			return (string)this["Alert_ServerStopMessage"];
		}
		set
		{
			this["Alert_ServerStopMessage"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("The server is shutting down.")]
	public string Alert_ServerShutdownMessage
	{
		get
		{
			return (string)this["Alert_ServerShutdownMessage"];
		}
		set
		{
			this["Alert_ServerShutdownMessage"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("The server is starting.")]
	public string Alert_ServerStartedMessage
	{
		get
		{
			return (string)this["Alert_ServerStartedMessage"];
		}
		set
		{
			this["Alert_ServerStartedMessage"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("The server backup process was performed but an error occurred.")]
	public string Alert_BackupProcessError
	{
		get
		{
			return (string)this["Alert_BackupProcessError"];
		}
		set
		{
			this["Alert_BackupProcessError"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("The server shutdown process was performed but an error occurred.")]
	public string Alert_ShutdownProcessError
	{
		get
		{
			return (string)this["Alert_ShutdownProcessError"];
		}
		set
		{
			this["Alert_ShutdownProcessError"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("The server restart process was performed but an error occurred.")]
	public string Alert_RestartProcessError
	{
		get
		{
			return (string)this["Alert_RestartProcessError"];
		}
		set
		{
			this["Alert_RestartProcessError"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("The server update process was performed but an error occurred.")]
	public string Alert_UpdateProcessError
	{
		get
		{
			return (string)this["Alert_UpdateProcessError"];
		}
		set
		{
			this["Alert_UpdateProcessError"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Mod updates have been detected:")]
	public string Alert_ModUpdateDetected
	{
		get
		{
			return (string)this["Alert_ModUpdateDetected"];
		}
		set
		{
			this["Alert_ModUpdateDetected"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://arkservermanager.freeforums.net/board/22/plugins")]
	public string ServerManagerPluginUrl => (string)this["ServerManagerPluginUrl"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue(".arkprofile")]
	public string PlayerFileExtension => (string)this["PlayerFileExtension"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue(".arktribe")]
	public string TribeFileExtension => (string)this["TribeFileExtension"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue(".zip")]
	public string BackupExtension => (string)this["BackupExtension"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue(".ark")]
	public string MapExtension => (string)this["MapExtension"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("ASM_")]
	public string UpdaterPrefix => (string)this["UpdaterPrefix"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("ServerManagerUpdater.exe")]
	public string UpdaterFile => (string)this["UpdaterFile"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue(".png")]
	public string PlayerImageFileExtension => (string)this["PlayerImageFileExtension"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("60")]
	public int ServerShutdown_WorldSaveDelay
	{
		get
		{
			return (int)this["ServerShutdown_WorldSaveDelay"];
		}
		set
		{
			this["ServerShutdown_WorldSaveDelay"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool ServerShutdown_UseShutdownCommand
	{
		get
		{
			return (bool)this["ServerShutdown_UseShutdownCommand"];
		}
		set
		{
			this["ServerShutdown_UseShutdownCommand"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Server Status:")]
	public string Alert_ServerStatusChange
	{
		get
		{
			return (string)this["Alert_ServerStatusChange"];
		}
		set
		{
			this["Alert_ServerStatusChange"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Game Server Update")]
	public string Alert_ServerUpdate
	{
		get
		{
			return (string)this["Alert_ServerUpdate"];
		}
		set
		{
			this["Alert_ServerUpdate"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Update performed, includes:")]
	public string Alert_UpdateResults
	{
		get
		{
			return (string)this["Alert_UpdateResults"];
		}
		set
		{
			this["Alert_UpdateResults"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("A wild dino wipe is scheduled after the server starts and may delay login until it is complete. Please be patient.")]
	public string Alert_ForceRespawnDinos
	{
		get
		{
			return (string)this["Alert_ForceRespawnDinos"];
		}
		set
		{
			this["Alert_ForceRespawnDinos"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("6DCE02B1-8F41-4AF8-A6EA-E2E026CAB023")]
	public string ServerManagerCode => (string)this["ServerManagerCode"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string BackupPath
	{
		get
		{
			return (string)this["BackupPath"];
		}
		set
		{
			this["BackupPath"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool ServerShutdown_AllMessagesShowReason
	{
		get
		{
			return (bool)this["ServerShutdown_AllMessagesShowReason"];
		}
		set
		{
			this["ServerShutdown_AllMessagesShowReason"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("GameData")]
	public string GameDataDir => (string)this["GameDataDir"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue(".gamedata")]
	public string GameDataExtension => (string)this["GameDataExtension"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("ARK Server:")]
	public string FirewallRulePrefix => (string)this["FirewallRulePrefix"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://www.paypal.com/cgi-bin/webscr?cmd=_donations&business=bletch1971%40hotmail%2ecom&lc=US&item_name=Server%20Manager&currency_code=USD&bn=PP%2dDonationsBF%3abtn_donate_SM%2egif%3aNonHosted")]
	public string DonationUrl => (string)this["DonationUrl"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("ark")]
	public string GameDataApplication => (string)this["GameDataApplication"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue(".arktributetribe")]
	public string TributeTribeFileExtension => (string)this["TributeTribeFileExtension"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("5000")]
	public int SendMessageDelay => (int)this["SendMessageDelay"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool CloseShutdownWindowWhenFinished
	{
		get
		{
			return (bool)this["CloseShutdownWindowWhenFinished"];
		}
		set
		{
			this["CloseShutdownWindowWhenFinished"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("63")]
	public int PlayerListFilter
	{
		get
		{
			return (int)this["PlayerListFilter"];
		}
		set
		{
			this["PlayerListFilter"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("1")]
	public int PlayerListSort
	{
		get
		{
			return (int)this["PlayerListSort"];
		}
		set
		{
			this["PlayerListSort"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://raw.githubusercontent.com/Bletch1971/ServerManagers/master/ASM/VersionFeed.xml")]
	public string ServerManagerVersionFeedUrl => (string)this["ServerManagerVersionFeedUrl"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://raw.githubusercontent.com/Bletch1971/ServerManagers/master/ASM/beta/VersionFeed.xml")]
	public string ServerManagerVersionBetaFeedUrl => (string)this["ServerManagerVersionBetaFeedUrl"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("live")]
	public string DefaultServerBranchName => (string)this["DefaultServerBranchName"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("-beta {0}")]
	public string SteamCmdInstallServerBetaNameArgsFormat => (string)this["SteamCmdInstallServerBetaNameArgsFormat"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("-betapassword {0}")]
	public string SteamCmdInstallServerBetaPasswordArgsFormat => (string)this["SteamCmdInstallServerBetaPasswordArgsFormat"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("__")]
	public string ServerBranchFolderPrefix => (string)this["ServerBranchFolderPrefix"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("appmanifest_{0}.acf")]
	public string AppSteamManifestFile => (string)this["AppSteamManifestFile"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("steamapps")]
	public string SteamManifestFolderRelativePath => (string)this["SteamManifestFolderRelativePath"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionPGMEnabled
	{
		get
		{
			return (bool)this["SectionPGMEnabled"];
		}
		set
		{
			this["SectionPGMEnabled"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionSOTFEnabled
	{
		get
		{
			return (bool)this["SectionSOTFEnabled"];
		}
		set
		{
			this["SectionSOTFEnabled"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Globalization\\en-US\\en-US.xaml")]
	public string DefaultGlobalizationFile => (string)this["DefaultGlobalizationFile"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("doexit")]
	public string ServerShutdownCommand => (string)this["ServerShutdownCommand"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("saveworld")]
	public string ServerSaveCommand => (string)this["ServerSaveCommand"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool ServerStatus_EnableActions
	{
		get
		{
			return (bool)this["ServerStatus_EnableActions"];
		}
		set
		{
			this["ServerStatus_EnableActions"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool ServerStatus_ShowActionConfirmation
	{
		get
		{
			return (bool)this["ServerStatus_ShowActionConfirmation"];
		}
		set
		{
			this["ServerStatus_ShowActionConfirmation"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Styles\\Default.xaml")]
	public string DefaultStyleFile => (string)this["DefaultStyleFile"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("ArkServerManager")]
	public string ScheduledTaskFolder => (string)this["ScheduledTaskFolder"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("10")]
	public int AutoUpdate_SequencialDelayPeriod
	{
		get
		{
			return (int)this["AutoUpdate_SequencialDelayPeriod"];
		}
		set
		{
			this["AutoUpdate_SequencialDelayPeriod"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool SectionStackSizeOverridesEnabled
	{
		get
		{
			return (bool)this["SectionStackSizeOverridesEnabled"];
		}
		set
		{
			this["SectionStackSizeOverridesEnabled"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool SectionStackSizeOverridesIsExpanded
	{
		get
		{
			return (bool)this["SectionStackSizeOverridesIsExpanded"];
		}
		set
		{
			this["SectionStackSizeOverridesIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool BackupWorldFile
	{
		get
		{
			return (bool)this["BackupWorldFile"];
		}
		set
		{
			this["BackupWorldFile"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool AutoUpdate_VerifyServerAfterUpdate
	{
		get
		{
			return (bool)this["AutoUpdate_VerifyServerAfterUpdate"];
		}
		set
		{
			this["AutoUpdate_VerifyServerAfterUpdate"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://arkservermanager.freeforums.net/board/25/game-data")]
	public string GameDataUrl => (string)this["GameDataUrl"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("1100")]
	public double MainWindow_Width
	{
		get
		{
			return (double)this["MainWindow_Width"];
		}
		set
		{
			this["MainWindow_Width"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("900")]
	public double MainWindow_Height
	{
		get
		{
			return (double)this["MainWindow_Height"];
		}
		set
		{
			this["MainWindow_Height"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("900")]
	public double ServerMonitorWindow_Width
	{
		get
		{
			return (double)this["ServerMonitorWindow_Width"];
		}
		set
		{
			this["ServerMonitorWindow_Width"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("500")]
	public double ServerMonitorWindow_Height
	{
		get
		{
			return (double)this["ServerMonitorWindow_Height"];
		}
		set
		{
			this["ServerMonitorWindow_Height"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool UpdateDirectoryPermissions
	{
		get
		{
			return (bool)this["UpdateDirectoryPermissions"];
		}
		set
		{
			this["UpdateDirectoryPermissions"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool ServerShutdown_CheckForOnlinePlayers
	{
		get
		{
			return (bool)this["ServerShutdown_CheckForOnlinePlayers"];
		}
		set
		{
			this["ServerShutdown_CheckForOnlinePlayers"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool ServerShutdown_SendShutdownMessages
	{
		get
		{
			return (bool)this["ServerShutdown_SendShutdownMessages"];
		}
		set
		{
			this["ServerShutdown_SendShutdownMessages"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool AutoRestart_EnabledGracePeriod
	{
		get
		{
			return (bool)this["AutoRestart_EnabledGracePeriod"];
		}
		set
		{
			this["AutoRestart_EnabledGracePeriod"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("0")]
	public int AutoRestart_GracePeriod
	{
		get
		{
			return (int)this["AutoRestart_GracePeriod"];
		}
		set
		{
			this["AutoRestart_GracePeriod"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("5000")]
	public int ServerStatusWatcher_LocalStatusQueryDelay => (int)this["ServerStatusWatcher_LocalStatusQueryDelay"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("60000")]
	public int ServerStatusWatcher_RemoteStatusQueryDelay => (int)this["ServerStatusWatcher_RemoteStatusQueryDelay"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool MainWindow_MinimizeToTray
	{
		get
		{
			return (bool)this["MainWindow_MinimizeToTray"];
		}
		set
		{
			this["MainWindow_MinimizeToTray"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Engine.ini")]
	public string ServerEngineConfigFile => (string)this["ServerEngineConfigFile"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionCustomEngineSettingsIsExpanded
	{
		get
		{
			return (bool)this["SectionCustomEngineSettingsIsExpanded"];
		}
		set
		{
			this["SectionCustomEngineSettingsIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionCustomEngineSettingsEnabled
	{
		get
		{
			return (bool)this["SectionCustomEngineSettingsEnabled"];
		}
		set
		{
			this["SectionCustomEngineSettingsEnabled"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("100")]
	public double ServerMonitorMessageOutput_Height
	{
		get
		{
			return (double)this["ServerMonitorMessageOutput_Height"];
		}
		set
		{
			this["ServerMonitorMessageOutput_Height"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool Alert_ServerStartedMessageIncludeIPandPort
	{
		get
		{
			return (bool)this["Alert_ServerStartedMessageIncludeIPandPort"];
		}
		set
		{
			this["Alert_ServerStartedMessageIncludeIPandPort"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool ManagePublicIPAutomatically
	{
		get
		{
			return (bool)this["ManagePublicIPAutomatically"];
		}
		set
		{
			this["ManagePublicIPAutomatically"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("version.txt")]
	public string VersionFile => (string)this["VersionFile"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionPreventTransferOverridesIsExpanded
	{
		get
		{
			return (bool)this["SectionPreventTransferOverridesIsExpanded"];
		}
		set
		{
			this["SectionPreventTransferOverridesIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool SectionPreventTransferOverridesEnabled
	{
		get
		{
			return (bool)this["SectionPreventTransferOverridesEnabled"];
		}
		set
		{
			this["SectionPreventTransferOverridesEnabled"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("400")]
	public GridLength PreventTransferOverrideGridHeight
	{
		get
		{
			return (GridLength)this["PreventTransferOverrideGridHeight"];
		}
		set
		{
			this["PreventTransferOverrideGridHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("200")]
	public GridLength SupplyCratesGridHeight
	{
		get
		{
			return (GridLength)this["SupplyCratesGridHeight"];
		}
		set
		{
			this["SupplyCratesGridHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("200")]
	public GridLength SupplyCrateItemSetsGridHeight
	{
		get
		{
			return (GridLength)this["SupplyCrateItemSetsGridHeight"];
		}
		set
		{
			this["SupplyCrateItemSetsGridHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("200")]
	public GridLength SupplyCrateItemSetEntriesGridHeight
	{
		get
		{
			return (GridLength)this["SupplyCrateItemSetEntriesGridHeight"];
		}
		set
		{
			this["SupplyCrateItemSetEntriesGridHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("200")]
	public GridLength SupplyCrateItemsGridHeight
	{
		get
		{
			return (GridLength)this["SupplyCrateItemsGridHeight"];
		}
		set
		{
			this["SupplyCrateItemsGridHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("200")]
	public GridLength ExcludeItemIndicesOverrideGridHeight
	{
		get
		{
			return (GridLength)this["ExcludeItemIndicesOverrideGridHeight"];
		}
		set
		{
			this["ExcludeItemIndicesOverrideGridHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("400")]
	public GridLength NPCSpawnSettingsGridHeight
	{
		get
		{
			return (GridLength)this["NPCSpawnSettingsGridHeight"];
		}
		set
		{
			this["NPCSpawnSettingsGridHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("400")]
	public GridLength StackSizeOverrideGridHeight
	{
		get
		{
			return (GridLength)this["StackSizeOverrideGridHeight"];
		}
		set
		{
			this["StackSizeOverrideGridHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("400")]
	public GridLength CraftingOverrideItemGridHeight
	{
		get
		{
			return (GridLength)this["CraftingOverrideItemGridHeight"];
		}
		set
		{
			this["CraftingOverrideItemGridHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("400")]
	public GridLength CustomLevelsGridHeight
	{
		get
		{
			return (GridLength)this["CustomLevelsGridHeight"];
		}
		set
		{
			this["CustomLevelsGridHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("400")]
	public GridLength CustomEngineSettingsGridHeight
	{
		get
		{
			return (GridLength)this["CustomEngineSettingsGridHeight"];
		}
		set
		{
			this["CustomEngineSettingsGridHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("400")]
	public GridLength CustomGameSettingsGridHeight
	{
		get
		{
			return (GridLength)this["CustomGameSettingsGridHeight"];
		}
		set
		{
			this["CustomGameSettingsGridHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("400")]
	public GridLength CustomGameUserSettingsGridHeight
	{
		get
		{
			return (GridLength)this["CustomGameUserSettingsGridHeight"];
		}
		set
		{
			this["CustomGameUserSettingsGridHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("250")]
	public GridLength ServerFilesGridHeight
	{
		get
		{
			return (GridLength)this["ServerFilesGridHeight"];
		}
		set
		{
			this["ServerFilesGridHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("400")]
	public GridLength EngramsGridHeight
	{
		get
		{
			return (GridLength)this["EngramsGridHeight"];
		}
		set
		{
			this["EngramsGridHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("400")]
	public GridLength EnvironmentListBoxHeight
	{
		get
		{
			return (GridLength)this["EnvironmentListBoxHeight"];
		}
		set
		{
			this["EnvironmentListBoxHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("400")]
	public GridLength DinoSettingsGridHeight
	{
		get
		{
			return (GridLength)this["DinoSettingsGridHeight"];
		}
		set
		{
			this["DinoSettingsGridHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("100")]
	public GridLength MOTDHeight
	{
		get
		{
			return (GridLength)this["MOTDHeight"];
		}
		set
		{
			this["MOTDHeight"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Normal")]
	public WindowState MainWindow_WindowState
	{
		get
		{
			return (WindowState)this["MainWindow_WindowState"];
		}
		set
		{
			this["MainWindow_WindowState"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("50")]
	public double MainWindow_Left
	{
		get
		{
			return (double)this["MainWindow_Left"];
		}
		set
		{
			this["MainWindow_Left"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("50")]
	public double MainWindow_Top
	{
		get
		{
			return (double)this["MainWindow_Top"];
		}
		set
		{
			this["MainWindow_Top"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("asmdata")]
	public string DefaultDataDirectoryName => (string)this["DefaultDataDirectoryName"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool DiscordBotEnabled
	{
		get
		{
			return (bool)this["DiscordBotEnabled"];
		}
		set
		{
			this["DiscordBotEnabled"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("asm!")]
	public string DiscordBotPrefix
	{
		get
		{
			return (string)this["DiscordBotPrefix"];
		}
		set
		{
			this["DiscordBotPrefix"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string DiscordBotToken
	{
		get
		{
			return (string)this["DiscordBotToken"];
		}
		set
		{
			this["DiscordBotToken"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string DiscordBotServerId
	{
		get
		{
			return (string)this["DiscordBotServerId"];
		}
		set
		{
			this["DiscordBotServerId"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://discord.com/developers/applications")]
	public string DiscordBotApplyUrl => (string)this["DiscordBotApplyUrl"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://arkservermanager.freeforums.net/thread/8764/get-own-discord-bot")]
	public string DiscordBotHelpUrl => (string)this["DiscordBotHelpUrl"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionDiscordBotIsExpanded
	{
		get
		{
			return (bool)this["SectionDiscordBotIsExpanded"];
		}
		set
		{
			this["SectionDiscordBotIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool AllowDiscordBackup
	{
		get
		{
			return (bool)this["AllowDiscordBackup"];
		}
		set
		{
			this["AllowDiscordBackup"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool AllowDiscordUpdate
	{
		get
		{
			return (bool)this["AllowDiscordUpdate"];
		}
		set
		{
			this["AllowDiscordUpdate"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool AllowDiscordStart
	{
		get
		{
			return (bool)this["AllowDiscordStart"];
		}
		set
		{
			this["AllowDiscordStart"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool AllowDiscordRestart
	{
		get
		{
			return (bool)this["AllowDiscordRestart"];
		}
		set
		{
			this["AllowDiscordRestart"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool AllowDiscordShutdown
	{
		get
		{
			return (bool)this["AllowDiscordShutdown"];
		}
		set
		{
			this["AllowDiscordShutdown"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool AllowDiscordStop
	{
		get
		{
			return (bool)this["AllowDiscordStop"];
		}
		set
		{
			this["AllowDiscordStop"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("50")]
	public double ServerMonitorWindow_Left
	{
		get
		{
			return (double)this["ServerMonitorWindow_Left"];
		}
		set
		{
			this["ServerMonitorWindow_Left"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("50")]
	public double ServerMonitorWindow_Top
	{
		get
		{
			return (double)this["ServerMonitorWindow_Top"];
		}
		set
		{
			this["ServerMonitorWindow_Top"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	public DiscordBotWhitelist DiscordBotWhitelist
	{
		get
		{
			return (DiscordBotWhitelist)this["DiscordBotWhitelist"];
		}
		set
		{
			this["DiscordBotWhitelist"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool DiscordBotPrefixFixed
	{
		get
		{
			return (bool)this["DiscordBotPrefixFixed"];
		}
		set
		{
			this["DiscordBotPrefixFixed"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Info")]
	public LogLevel DiscordBotLogLevel
	{
		get
		{
			return (LogLevel)this["DiscordBotLogLevel"];
		}
		set
		{
			this["DiscordBotLogLevel"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("10")]
	public int DiscordBotStatusCheckTime => (int)this["DiscordBotStatusCheckTime"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool DiscordBotAllowAllBots
	{
		get
		{
			return (bool)this["DiscordBotAllowAllBots"];
		}
		set
		{
			this["DiscordBotAllowAllBots"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool LoggingEnabled
	{
		get
		{
			return (bool)this["LoggingEnabled"];
		}
		set
		{
			this["LoggingEnabled"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("30")]
	public int LoggingMaxArchiveFiles
	{
		get
		{
			return (int)this["LoggingMaxArchiveFiles"];
		}
		set
		{
			this["LoggingMaxArchiveFiles"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("30")]
	public int LoggingMaxArchiveDays
	{
		get
		{
			return (int)this["LoggingMaxArchiveDays"];
		}
		set
		{
			this["LoggingMaxArchiveDays"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://servermanagers.azurewebsites.net/api/server/call/{0}/{1}/")]
	public string ServerCallUrlFormat => (string)this["ServerCallUrlFormat"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("12")]
	public int ServerCallUrlDelay => (int)this["ServerCallUrlDelay"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("2000-01-01")]
	public DateTime ServerCallUrlLast
	{
		get
		{
			return (DateTime)this["ServerCallUrlLast"];
		}
		set
		{
			this["ServerCallUrlLast"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool CheckIfServerManagerRunningOnStartup
	{
		get
		{
			return (bool)this["CheckIfServerManagerRunningOnStartup"];
		}
		set
		{
			this["CheckIfServerManagerRunningOnStartup"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool ServerStartMinimized
	{
		get
		{
			return (bool)this["ServerStartMinimized"];
		}
		set
		{
			this["ServerStartMinimized"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Normal")]
	public WindowState ServerMonitorWindow_WindowState
	{
		get
		{
			return (WindowState)this["ServerMonitorWindow_WindowState"];
		}
		set
		{
			this["ServerMonitorWindow_WindowState"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool SectionServerDetailsIsExpanded
	{
		get
		{
			return (bool)this["SectionServerDetailsIsExpanded"];
		}
		set
		{
			this["SectionServerDetailsIsExpanded"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Broadcast")]
	public string RCON_MessageCommand
	{
		get
		{
			return (string)this["RCON_MessageCommand"];
		}
		set
		{
			this["RCON_MessageCommand"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("all")]
	public string DiscordBotAllServersKeyword
	{
		get
		{
			return (string)this["DiscordBotAllServersKeyword"];
		}
		set
		{
			this["DiscordBotAllServersKeyword"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("SaveGames")]
	public string SaveGamesRelativePath => (string)this["SaveGamesRelativePath"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string RCON_BackupMessageCommand
	{
		get
		{
			return (string)this["RCON_BackupMessageCommand"];
		}
		set
		{
			this["RCON_BackupMessageCommand"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool AutoBackup_IncludeSaveGamesFolder
	{
		get
		{
			return (bool)this["AutoBackup_IncludeSaveGamesFolder"];
		}
		set
		{
			this["AutoBackup_IncludeSaveGamesFolder"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("{ipaddress}:{port}")]
	public string Alert_ServerStartedMessageIPandPort
	{
		get
		{
			return (string)this["Alert_ServerStartedMessageIPandPort"];
		}
		set
		{
			this["Alert_ServerStartedMessageIPandPort"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Normal")]
	public ProcessPriorityClass AutoBackup_TaskPriority
	{
		get
		{
			return (ProcessPriorityClass)this["AutoBackup_TaskPriority"];
		}
		set
		{
			this["AutoBackup_TaskPriority"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Normal")]
	public ProcessPriorityClass AutoUpdate_TaskPriority
	{
		get
		{
			return (ProcessPriorityClass)this["AutoUpdate_TaskPriority"];
		}
		set
		{
			this["AutoUpdate_TaskPriority"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Normal")]
	public ProcessPriorityClass AutoShutdown_TaskPriority
	{
		get
		{
			return (ProcessPriorityClass)this["AutoShutdown_TaskPriority"];
		}
		set
		{
			this["AutoShutdown_TaskPriority"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Normal")]
	public ProcessPriorityClass AutoStart_TaskPriority
	{
		get
		{
			return (ProcessPriorityClass)this["AutoStart_TaskPriority"];
		}
		set
		{
			this["AutoStart_TaskPriority"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://discord.gg/cJdHJSG")]
	public string DiscordUrl => (string)this["DiscordUrl"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Online Player Count:")]
	public string Alert_OnlinePlayerCountChange
	{
		get
		{
			return (string)this["Alert_OnlinePlayerCountChange"];
		}
		set
		{
			this["Alert_OnlinePlayerCountChange"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("3072")]
	public int ServicePointManager_SecurityProtocol => (int)this["ServicePointManager_SecurityProtocol"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string TaskSchedulerUsername
	{
		get
		{
			return (string)this["TaskSchedulerUsername"];
		}
		set
		{
			this["TaskSchedulerUsername"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string TaskSchedulerPassword
	{
		get
		{
			return (string)this["TaskSchedulerPassword"];
		}
		set
		{
			this["TaskSchedulerPassword"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool ProfileSyncServerModIdsEnabled
	{
		get
		{
			return (bool)this["ProfileSyncServerModIdsEnabled"];
		}
		set
		{
			this["ProfileSyncServerModIdsEnabled"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool ProfileSyncCrossArkClusterIdEnabled
	{
		get
		{
			return (bool)this["ProfileSyncCrossArkClusterIdEnabled"];
		}
		set
		{
			this["ProfileSyncCrossArkClusterIdEnabled"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool ProfileSyncAutoShutdownEnabled
	{
		get
		{
			return (bool)this["ProfileSyncAutoShutdownEnabled"];
		}
		set
		{
			this["ProfileSyncAutoShutdownEnabled"] = value;
		}
	}
}
