using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace ServerManagerTool.Common;

[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "17.3.0.0")]
public sealed class CommonConfig : ApplicationSettingsBase
{
	private static CommonConfig defaultInstance = (CommonConfig)SettingsBase.Synchronized(new CommonConfig());

	public static CommonConfig Default => defaultInstance;

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("SteamCMD")]
	public string SteamCmdRelativePath => (string)this["SteamCmdRelativePath"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("SteamCMD.exe")]
	public string SteamCmdExeFile => (string)this["SteamCmdExeFile"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("SteamCMD.zip")]
	public string SteamCmdZipFile => (string)this["SteamCmdZipFile"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://steamcdn-a.akamaihd.net/client/installer/steamcmd.zip")]
	public string SteamCmdUrl => (string)this["SteamCmdUrl"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("+login anonymous +quit")]
	public string SteamCmdInstallArgs => (string)this["SteamCmdInstallArgs"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string DefaultSteamAPIKey => (string)this["DefaultSteamAPIKey"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string SteamAPIKey
	{
		get
		{
			return (string)this["SteamAPIKey"];
		}
		set
		{
			this["SteamAPIKey"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://steamcommunity.com/dev/apikey")]
	public string SteamAPIKeyUrl => (string)this["SteamAPIKeyUrl"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("+login {0} {1} +quit")]
	public string SteamCmdAuthenticateArgs => (string)this["SteamCmdAuthenticateArgs"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Steam")]
	public string SteamProcessName => (string)this["SteamProcessName"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string SteamClientFile
	{
		get
		{
			return (string)this["SteamClientFile"];
		}
		set
		{
			this["SteamClientFile"] = value;
		}
	}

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
	[DefaultSettingValue("False")]
	public bool SteamCmdRemoveQuit
	{
		get
		{
			return (bool)this["SteamCmdRemoveQuit"];
		}
		set
		{
			this["SteamCmdRemoveQuit"] = value;
		}
	}

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("https://api.ipify.org")]
	public string PublicIPCheckUrl1 => (string)this["PublicIPCheckUrl1"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("http://whatismyip.akamai.com/")]
	public string PublicIPCheckUrl2 => (string)this["PublicIPCheckUrl2"];
}
