using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Xml;
using Microsoft.WindowsAPICodePack.Dialogs;
using NLog;
using ServerManagerTool.Common;
using ServerManagerTool.Common.Lib;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.DiscordBot.Enums;
using ServerManagerTool.DiscordBot.Models;
using ServerManagerTool.Lib;
using WPFSharp.Globalizer;
using WPFSharp.Globalizer.Controls;

namespace ServerManagerTool;

public class GlobalSettingsControl : UserControl, IComponentConnector, IStyleConnector
{
	private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	public static readonly DependencyProperty AppInstanceProperty = DependencyProperty.Register("AppInstance", typeof(App), typeof(GlobalSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty IsAdministratorProperty = DependencyProperty.Register("IsAdministrator", typeof(bool), typeof(GlobalSettingsControl), new PropertyMetadata(false));

	public static readonly DependencyProperty ConfigProperty = DependencyProperty.Register("Config", typeof(Config), typeof(GlobalSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty CommonConfigProperty = DependencyProperty.Register("CommonConfig", typeof(CommonConfig), typeof(GlobalSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty WindowStatesMainWindowProperty = DependencyProperty.Register("WindowStatesMainWindow", typeof(ComboBoxItemList), typeof(GlobalSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty WindowStatesServerMonitorProperty = DependencyProperty.Register("WindowStatesServerMonitor", typeof(ComboBoxItemList), typeof(GlobalSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty DiscordBotLogLevelsProperty = DependencyProperty.Register("DiscordBotLogLevels", typeof(ComboBoxItemList), typeof(GlobalSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty DiscordBotWhitelistProperty = DependencyProperty.Register("DiscordBotWhitelist", typeof(List<DiscordBotWhitelistItem>), typeof(GlobalSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty RconMessageModesProperty = DependencyProperty.Register("RconMessageModes", typeof(ComboBoxItemList), typeof(GlobalSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty TaskPrioritiesProperty = DependencyProperty.Register("TaskPriorities", typeof(ComboBoxItemList), typeof(GlobalSettingsControl), new PropertyMetadata(null));

	internal GlobalSettingsControl GlobalSettings;

	internal ComboBox WindowStateMainWindowComboBox;

	internal ComboBox WindowStateServerMonitorComboBox;

	internal Label TranslatedByLabel;

	internal TextBox HideSteamPasswordTextBox;

	internal TextBox SteamPasswordTextBox;

	internal TextBox HideSteamAPIKeyTextBox;

	internal TextBox SteamAPIKeyTextBox;

	internal ComboBox RconBackupMessageModesComboBox;

	internal TextBox HideDiscordBotTokenTextBox;

	internal TextBox DiscordBotTokenTextBox;

	internal ComboBox DiscordBotLogLevelComboBox;

	internal DataGrid DiscordBotWhitelistGrid;

	internal TextBox HideEmailPasswordTextBox;

	internal TextBox EmailPasswordTextBox;

	internal ComboBox RconMessageModesComboBox;

	internal ComboBox TaskPriorityAutoBackupComboBox;

	internal ComboBox TaskPriorityAutoUpdateComboBox;

	internal ComboBox TaskPriorityAutoShutdownComboBox;

	internal ComboBox TaskPriorityAutoStartComboBox;

	internal TextBox HideTaskSchedulerPasswordTextBox;

	internal TextBox TaskSchedulerPasswordTextBox;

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

	public string Version { get; set; }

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

	public bool IsAdministrator
	{
		get
		{
			return (bool)GetValue(IsAdministratorProperty);
		}
		set
		{
			SetValue(IsAdministratorProperty, value);
		}
	}

	public ComboBoxItemList WindowStatesMainWindow
	{
		get
		{
			return (ComboBoxItemList)GetValue(WindowStatesMainWindowProperty);
		}
		set
		{
			SetValue(WindowStatesMainWindowProperty, value);
		}
	}

	public ComboBoxItemList WindowStatesServerMonitor
	{
		get
		{
			return (ComboBoxItemList)GetValue(WindowStatesServerMonitorProperty);
		}
		set
		{
			SetValue(WindowStatesServerMonitorProperty, value);
		}
	}

	public ComboBoxItemList DiscordBotLogLevels
	{
		get
		{
			return (ComboBoxItemList)GetValue(DiscordBotLogLevelsProperty);
		}
		set
		{
			SetValue(DiscordBotLogLevelsProperty, value);
		}
	}

	public List<DiscordBotWhitelistItem> DiscordBotWhitelist
	{
		get
		{
			return (List<DiscordBotWhitelistItem>)GetValue(DiscordBotWhitelistProperty);
		}
		set
		{
			SetValue(DiscordBotWhitelistProperty, value);
		}
	}

	public ComboBoxItemList RconMessageModes
	{
		get
		{
			return (ComboBoxItemList)GetValue(RconMessageModesProperty);
		}
		set
		{
			SetValue(RconMessageModesProperty, value);
		}
	}

	public ComboBoxItemList TaskPriorities
	{
		get
		{
			return (ComboBoxItemList)GetValue(TaskPrioritiesProperty);
		}
		set
		{
			SetValue(TaskPrioritiesProperty, value);
		}
	}

	public GlobalSettingsControl()
	{
		AppInstance = App.Instance;
		Config = Config.Default;
		CommonConfig = CommonConfig.Default;
		IsAdministrator = SecurityUtils.IsAdministrator();
		Version = GetDeployedVersion();
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		PopulateWindowsStatesMainWindowComboBox();
		PopulateWindowsStatesServerMonitorWindowComboBox();
		PopulateDiscordBotLogLevelsComboBox();
		PopulateRconMessageModesComboBox();
		PopulateTaskPrioritiesComboBox();
		DiscordBotWhitelist = new List<DiscordBotWhitelistItem>();
		if (Config.DiscordBotWhitelist != null)
		{
			DiscordBotWhitelist.AddRange(Config.DiscordBotWhitelist.Select((string i) => new DiscordBotWhitelistItem
			{
				BotId = i
			}));
		}
		base.DataContext = this;
		GameData.GameDataLoaded += GameData_GameDataLoaded;
	}

	public void ApplyChangesToConfig()
	{
		if (Config.DiscordBotWhitelist == null)
		{
			Config.DiscordBotWhitelist = new DiscordBotWhitelist();
		}
		Config.DiscordBotWhitelist.Clear();
		Config.DiscordBotWhitelist.AddRange(DiscordBotWhitelist.Select((DiscordBotWhitelistItem i) => i.BotId));
		App.ReconfigureLogging();
	}

	private string GetDeployedVersion()
	{
		XmlDocument xmlDocument = new XmlDocument();
		string localPath = new Uri(Assembly.GetExecutingAssembly().GetName().CodeBase).LocalPath;
		xmlDocument.Load(localPath + ".manifest");
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("asmv1", "urn:schemas-microsoft-com:asm.v1");
		string xpath = "/asmv1:assembly/asmv1:assemblyIdentity/@version";
		return xmlDocument.SelectSingleNode(xpath, xmlNamespaceManager).Value;
	}

	private void ApplySteamAPIKey_Click(object sender, RoutedEventArgs e)
	{
		Process.Start(Config.Default.SteamAPIKeyUrl);
	}

	private async void SendTestEmail_Click(object sender, RoutedEventArgs e)
	{
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			await Task.Run(delegate
			{
				EmailUtil emailUtil = new EmailUtil();
				emailUtil.EnableSsl = Config.Default.Email_UseSSL;
				emailUtil.MailServer = Config.Default.Email_Host;
				emailUtil.Port = Config.Default.Email_Port;
				emailUtil.UseDefaultCredentials = Config.Default.Email_UseDetaultCredentials;
				emailUtil.Credentials = (Config.Default.Email_UseDetaultCredentials ? null : new NetworkCredential(Config.Default.Email_Username, Config.Default.Email_Password));
				emailUtil.SendEmail(Config.Default.Email_From, Config.Default.Email_To?.Split(','), "Ark Server Manager Test Email", "This is a test email sent from the Ark Server Manager settings window.", isBodyHtml: true);
			});
			MessageBox.Show("Test email sent.", "Send Email Confirmation", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			string text = ex.Message;
			if (ex.InnerException != null)
			{
				text = text + "\r\n" + ex.InnerException.Message;
			}
			MessageBox.Show(text, "Send Email Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	public void SetDataDir_Click(object sender, RoutedEventArgs args)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("GlobalSettings_DataDirectoryChange_ConfirmLabel"), _globalizer.GetResourceString("GlobalSettings_DataDirectoryChange_ConfirmTitle"), MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
		{
			return;
		}
		CommonOpenFileDialog commonOpenFileDialog = new CommonOpenFileDialog();
		commonOpenFileDialog.IsFolderPicker = true;
		commonOpenFileDialog.Title = _globalizer.GetResourceString("Application_DataDirectoryTitle");
		commonOpenFileDialog.InitialDirectory = Config.Default.DataDir;
		if (commonOpenFileDialog.ShowDialog(Window.GetWindow(this)) != CommonFileDialogResult.Ok || string.Equals(commonOpenFileDialog.FileName, Config.Default.DataDir, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		try
		{
			string text = IOUtils.NormalizeFolder(commonOpenFileDialog.FileName);
			string text2 = Path.Combine(text, Config.Default.ProfilesDir);
			string text3 = Path.Combine(Config.Default.DataDir, Config.Default.SteamCmdDir);
			string text4 = Path.Combine(text, Config.Default.SteamCmdDir);
			Directory.CreateDirectory(text2);
			Directory.CreateDirectory(text4);
			foreach (string item in Directory.EnumerateFiles(Config.Default.ConfigDirectory, "*.*", SearchOption.AllDirectories))
			{
				string path = item.Substring(Config.Default.ConfigDirectory.Length + 1);
				string text5 = Path.Combine(text2, path);
				if (!File.Exists(text5))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(text5));
					File.Copy(item, text5);
				}
			}
			foreach (string item2 in Directory.EnumerateFiles(text3, "*.*", SearchOption.AllDirectories))
			{
				string path2 = item2.Substring(text3.Length + 1);
				string text6 = Path.Combine(text4, path2);
				if (!File.Exists(text6))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(text6));
					File.Copy(item2, text6);
				}
			}
			Directory.Delete(Config.Default.ConfigDirectory, recursive: true);
			Directory.Delete(text3, recursive: true);
			Config.Default.DataDir = text;
			Config.Default.ConfigDirectory = text2;
			App.ReconfigureLogging();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(_globalizer.GetResourceString("GlobalSettings_DataDirectoryChange_FailedLabel"), ex.Message), _globalizer.GetResourceString("GlobalSettings_DataDirectoryChange_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void ResetDataDir_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("GlobalSettings_ResetDataDirectory_ConfirmLabel"), _globalizer.GetResourceString("GlobalSettings_ResetDataDirectory_ConfirmTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Config.Default.DataDir = string.Empty;
			Config.Default.ConfigDirectory = string.Empty;
			App.SaveConfigFiles(includeBackup: false);
			Environment.Exit(0);
		}
	}

	private void SetBackupDir_Click(object sender, RoutedEventArgs e)
	{
		CommonOpenFileDialog commonOpenFileDialog = new CommonOpenFileDialog();
		commonOpenFileDialog.IsFolderPicker = true;
		commonOpenFileDialog.Title = _globalizer.GetResourceString("GlobalSettings_DataDirectoryTitle");
		commonOpenFileDialog.InitialDirectory = Config.Default.BackupPath;
		if (commonOpenFileDialog.ShowDialog(Window.GetWindow(this)) == CommonFileDialogResult.Ok && !string.Equals(commonOpenFileDialog.FileName, Config.Default.BackupPath, StringComparison.OrdinalIgnoreCase))
		{
			Config.Default.BackupPath = IOUtils.NormalizeFolder(commonOpenFileDialog.FileName);
		}
	}

	private void ClearBackupDir_Click(object sender, RoutedEventArgs e)
	{
		Config.Default.BackupPath = string.Empty;
	}

	private void SetCacheDir_Click(object sender, RoutedEventArgs e)
	{
		CommonOpenFileDialog commonOpenFileDialog = new CommonOpenFileDialog();
		commonOpenFileDialog.IsFolderPicker = true;
		commonOpenFileDialog.Title = _globalizer.GetResourceString("GlobalSettings_CacheDirectoryTitle");
		commonOpenFileDialog.InitialDirectory = Config.Default.DataDir;
		if (commonOpenFileDialog.ShowDialog(Window.GetWindow(this)) == CommonFileDialogResult.Ok && !string.Equals(commonOpenFileDialog.FileName, Config.Default.AutoUpdate_CacheDir, StringComparison.OrdinalIgnoreCase))
		{
			Config.Default.AutoUpdate_CacheDir = IOUtils.NormalizeFolder(commonOpenFileDialog.FileName);
		}
	}

	private void SteamAPIKeyHelp_Click(object sender, RoutedEventArgs e)
	{
		Process.Start(Config.Default.SteamWebAPIKeyHelpUrl);
	}

	private async void SteamCMDAuthenticate_Click(object sender, RoutedEventArgs e)
	{
		Cursor cursor = base.Cursor;
		try
		{
			if (string.IsNullOrWhiteSpace(Config.Default.SteamCmd_Username))
			{
				MessageBox.Show("A steam username has not be entered.", "SteamCMD Authentication Error", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			string steamCmdFile = SteamCmdUpdater.GetSteamCmdFile(Config.Default.DataDir);
			if (string.IsNullOrWhiteSpace(steamCmdFile) || !File.Exists(steamCmdFile))
			{
				MessageBox.Show("Could not locate the SteamCMD executable. Try reinstalling SteamCMD.", "SteamCMD Authentication Error", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			string arguments = string.Format(Config.Default.SteamCmdAuthenticateArgs, Config.Default.SteamCmd_Username, Config.Default.SteamCmd_Password);
			string dataDir = Config.Default.DataDir;
			List<int> exitStatusList = SteamUtils.GetExitStatusList(Config.Default.SteamCmdIgnoreExitStatusCodes);
			if (await ProcessUtils.RunProcessAsync(steamCmdFile, arguments, string.Empty, dataDir, null, null, exitStatusList, null, CancellationToken.None))
			{
				MessageBox.Show("The authentication was completed.", "SteamCMD Authentication", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show("An error occurred while trying to authenticate with steam. Please try again.", "SteamCMD Authentication Error", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "SteamCMD Authentication Error", MessageBoxButton.OK, MessageBoxImage.Hand);
			throw;
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private void DiscordBotApply_Click(object sender, RoutedEventArgs e)
	{
		Process.Start(Config.Default.DiscordBotApplyUrl);
	}

	private void DiscordBotHelp_Click(object sender, RoutedEventArgs e)
	{
		Process.Start(Config.Default.DiscordBotHelpUrl);
	}

	private void ComboBox_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (sender is ComboBox { IsDropDownOpen: false })
		{
			e.Handled = true;
		}
	}

	private void GameData_GameDataLoaded(object sender, EventArgs e)
	{
		PopulateRconMessageModesComboBox();
	}

	private void LanguageSelectionComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		Config.CultureName = AvailableLanguages.Instance.SelectedLanguage;
		PopulateWindowsStatesMainWindowComboBox();
		PopulateWindowsStatesServerMonitorWindowComboBox();
		PopulateTaskPrioritiesComboBox();
		GameData_GameDataLoaded(sender, e);
		App.Instance.OnResourceDictionaryChanged(Config.CultureName);
	}

	private void StyleSelectionComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		Config.StyleName = AvailableStyles.Instance.SelectedStyle;
	}

	private void HiddenField_GotFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			TextBox textBox2 = null;
			if (object.Equals(textBox, HideSteamPasswordTextBox))
			{
				textBox2 = SteamPasswordTextBox;
			}
			if (object.Equals(textBox, HideSteamAPIKeyTextBox))
			{
				textBox2 = SteamAPIKeyTextBox;
			}
			if (object.Equals(textBox, HideEmailPasswordTextBox))
			{
				textBox2 = EmailPasswordTextBox;
			}
			if (object.Equals(textBox, HideDiscordBotTokenTextBox))
			{
				textBox2 = DiscordBotTokenTextBox;
			}
			if (object.Equals(textBox, HideTaskSchedulerPasswordTextBox))
			{
				textBox2 = TaskSchedulerPasswordTextBox;
			}
			if (textBox2 != null)
			{
				textBox2.Visibility = Visibility.Visible;
				textBox.Visibility = Visibility.Collapsed;
				textBox2.Focus();
			}
			UpdateLayout();
		}
	}

	private void HiddenField_LostFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			TextBox textBox2 = null;
			if (textBox == SteamPasswordTextBox)
			{
				textBox2 = HideSteamPasswordTextBox;
			}
			if (textBox == SteamAPIKeyTextBox)
			{
				textBox2 = HideSteamAPIKeyTextBox;
			}
			if (textBox == EmailPasswordTextBox)
			{
				textBox2 = HideEmailPasswordTextBox;
			}
			if (textBox == DiscordBotTokenTextBox)
			{
				textBox2 = HideDiscordBotTokenTextBox;
			}
			if (textBox == TaskSchedulerPasswordTextBox)
			{
				textBox2 = HideTaskSchedulerPasswordTextBox;
			}
			if (textBox2 != null)
			{
				textBox2.Visibility = Visibility.Visible;
				textBox.Visibility = Visibility.Collapsed;
			}
			UpdateLayout();
		}
	}

	private void ResetSettings_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("GlobalSettings_ResetSettings_ConfirmLabel"), _globalizer.GetResourceString("GlobalSettings_ResetSettings_ConfirmTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		int exitCode = 0;
		try
		{
			Config.Default.Reset();
			Config.Default.UpgradeConfig = false;
			CommonConfig.Default.Reset();
			CommonConfig.Default.UpgradeConfig = false;
			App.SaveConfigFiles(includeBackup: false);
		}
		catch (Exception ex)
		{
			Logger.Error("Exception while resettiing the settings: {0}\n{1}", ex.Message, ex.StackTrace);
			MessageBox.Show(_globalizer.GetResourceString("GlobalSettings_ResetSettings_FailedLabel"), _globalizer.GetResourceString("GlobalSettings_ResetSettings_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			exitCode = 1;
		}
		finally
		{
			Environment.Exit(exitCode);
		}
	}

	public void CloseControl()
	{
		GameData.GameDataLoaded -= GameData_GameDataLoaded;
	}

	private void PopulateWindowsStatesMainWindowComboBox()
	{
		object selectedValue = WindowStateMainWindowComboBox?.SelectedValue ?? ((object)Config.MainWindow_WindowState);
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		foreach (WindowState value in Enum.GetValues(typeof(WindowState)))
		{
			string displayMember = _globalizer.GetResourceString($"WindowState_{value}") ?? value.ToString();
			comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem(value.ToString(), displayMember));
		}
		WindowStatesMainWindow = comboBoxItemList;
		if (WindowStateMainWindowComboBox != null)
		{
			WindowStateMainWindowComboBox.SelectedValue = selectedValue;
		}
	}

	private void PopulateWindowsStatesServerMonitorWindowComboBox()
	{
		object selectedValue = WindowStateServerMonitorComboBox?.SelectedValue ?? ((object)Config.ServerMonitorWindow_WindowState);
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		foreach (WindowState value in Enum.GetValues(typeof(WindowState)))
		{
			string displayMember = _globalizer.GetResourceString($"WindowState_{value}") ?? value.ToString();
			comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem(value.ToString(), displayMember));
		}
		WindowStatesServerMonitor = comboBoxItemList;
		if (WindowStateServerMonitorComboBox != null)
		{
			WindowStateServerMonitorComboBox.SelectedValue = selectedValue;
		}
	}

	private void PopulateDiscordBotLogLevelsComboBox()
	{
		object selectedValue = DiscordBotLogLevelComboBox?.SelectedValue ?? ((object)Config.DiscordBotLogLevel);
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		foreach (ServerManagerTool.DiscordBot.Enums.LogLevel value in Enum.GetValues(typeof(ServerManagerTool.DiscordBot.Enums.LogLevel)))
		{
			string displayMember = _globalizer.GetResourceString($"DiscordBotLogLevel_{value}") ?? value.ToString();
			comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem(value.ToString(), displayMember));
		}
		DiscordBotLogLevels = comboBoxItemList;
		if (DiscordBotLogLevelComboBox != null)
		{
			DiscordBotLogLevelComboBox.SelectedValue = selectedValue;
		}
	}

	private void PopulateRconMessageModesComboBox()
	{
		object selectedValue = RconBackupMessageModesComboBox?.SelectedValue ?? Config.RCON_BackupMessageCommand;
		object selectedValue2 = RconMessageModesComboBox?.SelectedValue ?? Config.RCON_MessageCommand;
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		foreach (ServerManagerTool.Common.Model.ComboBoxItem messageRconInputMode in GameData.GetMessageRconInputModes())
		{
			messageRconInputMode.DisplayMember = GameData.FriendlyRconInputModeName(messageRconInputMode.ValueMember);
			comboBoxItemList.Add(messageRconInputMode);
		}
		RconMessageModes = comboBoxItemList;
		if (RconBackupMessageModesComboBox != null)
		{
			RconBackupMessageModesComboBox.SelectedValue = selectedValue;
		}
		if (RconMessageModesComboBox != null)
		{
			RconMessageModesComboBox.SelectedValue = selectedValue2;
		}
	}

	private void PopulateTaskPrioritiesComboBox()
	{
		object selectedValue = TaskPriorityAutoBackupComboBox?.SelectedValue ?? ((object)Config.AutoBackup_TaskPriority);
		object selectedValue2 = TaskPriorityAutoUpdateComboBox?.SelectedValue ?? ((object)Config.AutoUpdate_TaskPriority);
		object selectedValue3 = TaskPriorityAutoShutdownComboBox?.SelectedValue ?? ((object)Config.AutoShutdown_TaskPriority);
		object selectedValue4 = TaskPriorityAutoStartComboBox?.SelectedValue ?? ((object)Config.AutoStart_TaskPriority);
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		foreach (ProcessPriorityClass value in Enum.GetValues(typeof(ProcessPriorityClass)))
		{
			string displayMember = _globalizer.GetResourceString($"TaskPriority_{value}") ?? value.ToString();
			comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem(value.ToString(), displayMember));
		}
		TaskPriorities = comboBoxItemList;
		if (TaskPriorityAutoBackupComboBox != null)
		{
			TaskPriorityAutoBackupComboBox.SelectedValue = selectedValue;
		}
		if (TaskPriorityAutoUpdateComboBox != null)
		{
			TaskPriorityAutoUpdateComboBox.SelectedValue = selectedValue2;
		}
		if (TaskPriorityAutoShutdownComboBox != null)
		{
			TaskPriorityAutoShutdownComboBox.SelectedValue = selectedValue3;
		}
		if (TaskPriorityAutoStartComboBox != null)
		{
			TaskPriorityAutoStartComboBox.SelectedValue = selectedValue4;
		}
	}

	private void AddDiscordBotWhitelist_Click(object sender, RoutedEventArgs e)
	{
		DiscordBotWhitelist.Add(new DiscordBotWhitelistItem());
		CollectionViewSource.GetDefaultView(DiscordBotWhitelistGrid.ItemsSource).Refresh();
	}

	private void ClearDiscordBotWhitelists_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			DiscordBotWhitelist.Clear();
			CollectionViewSource.GetDefaultView(DiscordBotWhitelistGrid.ItemsSource).Refresh();
		}
	}

	private void RemoveDiscordBotWhitelist_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			DiscordBotWhitelistItem item = (DiscordBotWhitelistItem)((Button)e.Source).DataContext;
			DiscordBotWhitelist.Remove(item);
			CollectionViewSource.GetDefaultView(DiscordBotWhitelistGrid.ItemsSource).Refresh();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/usercontrols/globalsettingscontrol.xaml", UriKind.Relative);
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
			GlobalSettings = (GlobalSettingsControl)target;
			break;
		case 2:
			((Button)target).Click += ResetSettings_Click;
			break;
		case 3:
			WindowStateMainWindowComboBox = (ComboBox)target;
			WindowStateMainWindowComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 4:
			WindowStateServerMonitorComboBox = (ComboBox)target;
			WindowStateServerMonitorComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 5:
			((Button)target).Click += SetDataDir_Click;
			break;
		case 6:
			((Button)target).Click += ResetDataDir_Click;
			break;
		case 7:
			((LanguageSelectionComboBox)target).SelectionChanged += LanguageSelectionComboBox_SelectionChanged;
			break;
		case 8:
			TranslatedByLabel = (Label)target;
			break;
		case 9:
			HideSteamPasswordTextBox = (TextBox)target;
			HideSteamPasswordTextBox.GotFocus += HiddenField_GotFocus;
			break;
		case 10:
			SteamPasswordTextBox = (TextBox)target;
			SteamPasswordTextBox.LostFocus += HiddenField_LostFocus;
			break;
		case 11:
			((Button)target).Click += SteamCMDAuthenticate_Click;
			break;
		case 12:
			HideSteamAPIKeyTextBox = (TextBox)target;
			HideSteamAPIKeyTextBox.GotFocus += HiddenField_GotFocus;
			break;
		case 13:
			SteamAPIKeyTextBox = (TextBox)target;
			SteamAPIKeyTextBox.LostFocus += HiddenField_LostFocus;
			break;
		case 14:
			((Button)target).Click += ApplySteamAPIKey_Click;
			break;
		case 15:
			((Button)target).Click += SteamAPIKeyHelp_Click;
			break;
		case 16:
			((Button)target).Click += SetBackupDir_Click;
			break;
		case 17:
			((Button)target).Click += ClearBackupDir_Click;
			break;
		case 18:
			RconBackupMessageModesComboBox = (ComboBox)target;
			RconBackupMessageModesComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 19:
			((Button)target).Click += SetCacheDir_Click;
			break;
		case 20:
			HideDiscordBotTokenTextBox = (TextBox)target;
			HideDiscordBotTokenTextBox.GotFocus += HiddenField_GotFocus;
			break;
		case 21:
			DiscordBotTokenTextBox = (TextBox)target;
			DiscordBotTokenTextBox.LostFocus += HiddenField_LostFocus;
			break;
		case 22:
			((Button)target).Click += DiscordBotApply_Click;
			break;
		case 23:
			((Button)target).Click += DiscordBotHelp_Click;
			break;
		case 24:
			DiscordBotLogLevelComboBox = (ComboBox)target;
			DiscordBotLogLevelComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 25:
			((Button)target).Click += AddDiscordBotWhitelist_Click;
			break;
		case 26:
			((Button)target).Click += ClearDiscordBotWhitelists_Click;
			break;
		case 27:
			DiscordBotWhitelistGrid = (DataGrid)target;
			break;
		case 29:
			HideEmailPasswordTextBox = (TextBox)target;
			HideEmailPasswordTextBox.GotFocus += HiddenField_GotFocus;
			break;
		case 30:
			EmailPasswordTextBox = (TextBox)target;
			EmailPasswordTextBox.LostFocus += HiddenField_LostFocus;
			break;
		case 31:
			((Button)target).Click += SendTestEmail_Click;
			break;
		case 32:
			RconMessageModesComboBox = (ComboBox)target;
			RconMessageModesComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 33:
			TaskPriorityAutoBackupComboBox = (ComboBox)target;
			TaskPriorityAutoBackupComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 34:
			TaskPriorityAutoUpdateComboBox = (ComboBox)target;
			TaskPriorityAutoUpdateComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 35:
			TaskPriorityAutoShutdownComboBox = (ComboBox)target;
			TaskPriorityAutoShutdownComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 36:
			TaskPriorityAutoStartComboBox = (ComboBox)target;
			TaskPriorityAutoStartComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 37:
			HideTaskSchedulerPasswordTextBox = (TextBox)target;
			HideTaskSchedulerPasswordTextBox.GotFocus += HiddenField_GotFocus;
			break;
		case 38:
			TaskSchedulerPasswordTextBox = (TextBox)target;
			TaskSchedulerPasswordTextBox.LostFocus += HiddenField_LostFocus;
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
		if (connectionId == 28)
		{
			((Button)target).Click += RemoveDiscordBotWhitelist_Click;
		}
	}
}
