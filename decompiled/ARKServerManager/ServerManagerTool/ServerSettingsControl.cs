using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Microsoft.WindowsAPICodePack.Dialogs;
using ServerManagerTool.Common;
using ServerManagerTool.Common.Controls;
using ServerManagerTool.Common.Enums;
using ServerManagerTool.Common.Lib;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Serialization;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Enums;
using ServerManagerTool.Lib;
using ServerManagerTool.Lib.Model;
using ServerManagerTool.Lib.ViewModel;
using ServerManagerTool.Plugin.Common;
using ServerManagerTool.Utils;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class ServerSettingsControl : UserControl, IComponentConnector, IStyleConnector
{
	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	private CancellationTokenSource _upgradeCancellationSource;

	private FindSettingWindow _findSettingWindow;

	private FindSettingItem _lastFoundSetting;

	public static readonly DependencyProperty BaseDinoModListProperty = DependencyProperty.Register("BaseDinoModList", typeof(ComboBoxItemList), typeof(ServerSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty BaseEngramModListProperty = DependencyProperty.Register("BaseEngramModList", typeof(ComboBoxItemList), typeof(ServerSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty BaseResourceModListProperty = DependencyProperty.Register("BaseResourceModList", typeof(ComboBoxItemList), typeof(ServerSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty BaseDinoListProperty = DependencyProperty.Register("BaseDinoList", typeof(ComboBoxItemList), typeof(ServerSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty BaseMapSpawnerListProperty = DependencyProperty.Register("BaseMapSpawnerList", typeof(ComboBoxItemList), typeof(ServerSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty BasePrimalItemListProperty = DependencyProperty.Register("BasePrimalItemList", typeof(ComboBoxItemList), typeof(ServerSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty BaseSupplyCrateListProperty = DependencyProperty.Register("BaseSupplyCrateList", typeof(ComboBoxItemList), typeof(ServerSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty BaseGameMapsProperty = DependencyProperty.Register("BaseGameMaps", typeof(ComboBoxItemList), typeof(ServerSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty BaseTotalConversionsProperty = DependencyProperty.Register("BaseTotalConversions", typeof(ComboBoxItemList), typeof(ServerSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty BaseBranchesProperty = DependencyProperty.Register("BaseBranches", typeof(ComboBoxItemList), typeof(ServerSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty BaseEventsProperty = DependencyProperty.Register("BaseEvents", typeof(ComboBoxItemList), typeof(ServerSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty BetaVersionProperty = DependencyProperty.Register("BetaVersion", typeof(bool), typeof(ServerSettingsControl), new PropertyMetadata(false));

	public static readonly DependencyProperty ConfigProperty = DependencyProperty.Register("Config", typeof(Config), typeof(ServerSettingsControl));

	public static readonly DependencyProperty CultureProperty = DependencyProperty.Register("Culture", typeof(ComboBoxItemList), typeof(ServerSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty IsAdministratorProperty = DependencyProperty.Register("IsAdministrator", typeof(bool), typeof(ServerSettingsControl), new PropertyMetadata(false));

	public static readonly DependencyProperty NetworkInterfacesProperty = DependencyProperty.Register("NetworkInterfaces", typeof(List<NetworkAdapterEntry>), typeof(ServerSettingsControl), new PropertyMetadata(new List<NetworkAdapterEntry>()));

	public static readonly DependencyProperty RuntimeProperty = DependencyProperty.Register("Runtime", typeof(ServerRuntime), typeof(ServerSettingsControl));

	public static readonly DependencyProperty ServerManagerProperty = DependencyProperty.Register("ServerManager", typeof(ServerManager), typeof(ServerSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty ServerProperty = DependencyProperty.Register("Server", typeof(Server), typeof(ServerSettingsControl), new PropertyMetadata(null, ServerPropertyChanged));

	public static readonly DependencyProperty SettingsProperty = DependencyProperty.Register("Settings", typeof(ServerProfile), typeof(ServerSettingsControl));

	public static readonly DependencyProperty SelectedModDinoProperty = DependencyProperty.Register("SelectedModDino", typeof(string), typeof(ServerSettingsControl), new PropertyMetadata("All"));

	public static readonly DependencyProperty SelectedModEngramProperty = DependencyProperty.Register("SelectedModEngram", typeof(string), typeof(ServerSettingsControl), new PropertyMetadata("All"));

	public static readonly DependencyProperty SelectedModResourceProperty = DependencyProperty.Register("SelectedModResource", typeof(string), typeof(ServerSettingsControl), new PropertyMetadata("All"));

	public static readonly DependencyProperty SelectedCraftingOverrideProperty = DependencyProperty.Register("SelectedCraftingOverride", typeof(CraftingOverride), typeof(ServerSettingsControl));

	public static readonly DependencyProperty SelectedCustomEngineSettingProperty = DependencyProperty.Register("SelectedCustomEngineSetting", typeof(CustomSection), typeof(ServerSettingsControl));

	public static readonly DependencyProperty SelectedCustomGameSettingProperty = DependencyProperty.Register("SelectedCustomGameSetting", typeof(CustomSection), typeof(ServerSettingsControl));

	public static readonly DependencyProperty SelectedCustomGameUserSettingProperty = DependencyProperty.Register("SelectedCustomGameUserSetting", typeof(CustomSection), typeof(ServerSettingsControl));

	public static readonly DependencyProperty SelectedNPCSpawnSettingProperty = DependencyProperty.Register("SelectedNPCSpawnSetting", typeof(NPCSpawnSettings), typeof(ServerSettingsControl));

	public static readonly DependencyProperty SelectedSupplyCrateOverrideProperty = DependencyProperty.Register("SelectedSupplyCrateOverride", typeof(SupplyCrateOverride), typeof(ServerSettingsControl));

	public static readonly DependencyProperty SelectedSupplyCrateItemSetProperty = DependencyProperty.Register("SelectedSupplyCrateItemSet", typeof(SupplyCrateItemSet), typeof(ServerSettingsControl));

	public static readonly DependencyProperty SelectedSupplyCrateItemSetEntryProperty = DependencyProperty.Register("SelectedSupplyCrateItemSetEntry", typeof(SupplyCrateItemSetEntry), typeof(ServerSettingsControl));

	public static readonly DependencyProperty FilterOnlySelectedEngramsProperty = DependencyProperty.Register("FilterOnlySelectedEngrams", typeof(bool), typeof(ServerSettingsControl), new PropertyMetadata(false));

	public static readonly DependencyProperty ProcessPrioritiesProperty = DependencyProperty.Register("ProcessPriorities", typeof(ComboBoxItemList), typeof(ServerSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty CurrentCultureProperty = DependencyProperty.Register("CurrentCulture", typeof(CultureInfo), typeof(ServerSettingsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty DisplayModInformationProperty = DependencyProperty.Register("DisplayModInformation", typeof(bool), typeof(ServerSettingsControl), new PropertyMetadata(false));

	public static readonly DependencyProperty CustomLevelProgressionsInformationProperty = DependencyProperty.Register("CustomLevelProgressionsInformation", typeof(string), typeof(ServerSettingsControl), new PropertyMetadata(""));

	public static readonly DependencyProperty ProfileLastStartedProperty = DependencyProperty.Register("ProfileLastStarted", typeof(string), typeof(ServerSettingsControl), new PropertyMetadata(""));

	public static readonly DependencyProperty DinoFilterStringProperty = DependencyProperty.Register("DinoFilterString", typeof(string), typeof(ServerSettingsControl), new PropertyMetadata(""));

	public static readonly DependencyProperty EngramFilterStringProperty = DependencyProperty.Register("EngramFilterString", typeof(string), typeof(ServerSettingsControl), new PropertyMetadata(""));

	public static readonly DependencyProperty ResourceFilterStringProperty = DependencyProperty.Register("ResourceFilterString", typeof(string), typeof(ServerSettingsControl), new PropertyMetadata(""));

	internal ServerSettingsControl SettingsControl;

	internal DockPanel dockPanel;

	internal TextBox ProfileNameTextBox;

	internal Expander SectionAdministration;

	internal TextBox HideServerPasswordTextBox;

	internal TextBox ServerPasswordTextBox;

	internal TextBox HideAdminPasswordTextBox;

	internal TextBox AdminPasswordTextBox;

	internal TextBox HideSpectatorPasswordTextBox;

	internal TextBox SpectatorPasswordTextBox;

	internal ComboBox GameMapComboBox;

	internal ComboBox TotalConversionComboBox;

	internal ComboBox CultureComboBox;

	internal CheckBoxAndTextBlock EnableWebAlarmCheckbox;

	internal TextBox HideWebKeyTextBox;

	internal TextBox WebKeyTextBox;

	internal TextBox HideWebURLTextBox;

	internal TextBox WebURLTextBox;

	internal ComboBox ProcessPriorityComboBox;

	internal Expander SectionAutomaticManagement;

	internal CheckBoxAndTextBlock EnableAutoShutdown1Checkbox;

	internal CheckBoxAndTextBlock EnableAutoShutdown2Checkbox;

	internal Expander SectionDiscordBot;

	internal Expander SectionServerDetails;

	internal ComboBox BranchComboBox;

	internal TextBox HideBranchPasswordTextBox;

	internal TextBox BranchPasswordTextBox;

	internal ComboBox EventComboBox;

	internal Expander SectionRules;

	internal CheckBoxAndTextBlock EnableDifficultyOverrideCheckbox;

	internal CheckBoxAndTextBlock EnableIncreasePvPRespawnInterval;

	internal CheckBoxAndTextBlock EnablePreventOfflinePvP;

	internal CheckBoxAndTextBlock EnableAutoPvETimer;

	internal CheckBoxAndTextBlock AllowTribeWarPvECheckbox;

	internal CheckBoxAndTextBlock EnableAllowCustomRecipes;

	internal CheckBoxAndTextBlock EnableDiseasesCheckbox;

	internal CheckBoxAndTextBlock OverrideNPCNetworkStasisRangeScaleCheckbox;

	internal Expander SectionChatAndNotifications;

	internal Expander SectionHUDAndVisuals;

	internal Expander SectionPlayerSettings;

	internal CheckBoxAndTextBlock EnablePlayerBaseStatMultipliersCheckbox;

	internal CheckBoxAndTextBlock EnablePlayerPerLevelStatMultipliersCheckbox;

	internal Expander SectionDinoSettings;

	internal CheckBoxAndTextBlock EnableForceCanRideFliersCheckBox;

	internal CheckBoxAndTextBlock EditSpawnsCheckbox;

	internal CheckBoxAndTextBlock EditTamedDamageCheckbox;

	internal CheckBoxAndTextBlock EditTamedResistanceCheckbox;

	internal CheckBoxAndTextBlock EditWildDamageCheckbox;

	internal CheckBoxAndTextBlock EditWildResistanceCheckbox;

	internal ComboBox ModDinoComboBox;

	internal TextBox ModDinoTextbox;

	internal DataGrid DinoSettingsGrid;

	internal CheckBoxAndTextBlock EnableWildDinoPerLevelStatMultipliersCheckbox;

	internal CheckBoxAndTextBlock EnableTamedDinoPerLevelStatMultipliersCheckbox;

	internal CheckBoxAndTextBlock EnableTamedDinoPerLevelStatAddMultipliersCheckbox;

	internal CheckBoxAndTextBlock EnableTamedDinoPerLevelStatAffinityMultipliersCheckbox;

	internal CheckBoxAndTextBlock EnableWildDinoMutagenLevelBoostCheckbox;

	internal CheckBoxAndTextBlock EnableBredDinoMutagenLevelBoostCheckbox;

	internal Expander SectionEnvironment;

	internal CheckBoxAndTextBlock EnableHarvestResourceItemAmountClassMultipliersCheckbox;

	internal ComboBox ModResourceComboBox;

	internal TextBox ModResourceTextbox;

	internal ListBox HarvestResourceItemAmountClassMultipliersListBox;

	internal Expander SectionStructures;

	internal CheckBoxAndTextBlock StructureDecayPvECheckbox;

	internal CheckBoxAndTextBlock FastDecayIntervalCheckbox;

	internal CheckBoxAndTextBlock LimitTurretsInRangeCheckbox;

	internal Expander SectionEngrams;

	internal CheckBoxAndTextBlock OnlyAllowSpecifiedEngramsCheckBox;

	internal ComboBox ModEngramComboBox;

	internal TextBox ModEngramTextbox;

	internal CheckBoxAndTextBlock FilterOnlySelectedEngramsCheckBox;

	internal DataGrid EngramsOverrideGrid;

	internal Expander SectionServerFiles;

	internal Expander SectionCustomGameUserSettings;

	internal Expander SectionCustomGameSettings;

	internal Expander SectionCustomEngineSettings;

	internal Expander SectionCustomLevels;

	internal CheckBoxAndTextBlock EnableLevelsCheckbox;

	internal CheckBoxAndTextBlock EnableDinoLevelsCheckbox;

	internal ListView CustomPlayerLevelsView;

	internal ListView CustomDinoLevelsView;

	internal Expander SectionCraftingOverrides;

	internal DataGrid CraftingOverrideItemGrid;

	internal DataGrid CraftingOverrideResourceGrid;

	internal Expander SectionStackSizeOverrides;

	internal DataGrid StackSizeOverrideGrid;

	internal Expander SectionMapSpawnerOverrides;

	internal DataGrid NPCSpawnSettingsGrid;

	internal DataGrid NPCSpawnEntrySettingsGrid;

	internal Expander SectionSupplyCrateOverrides;

	internal DataGrid SupplyCratesGrid;

	internal DataGrid SupplyCrateItemSetsGrid;

	internal DataGrid SupplyCrateItemSetEntriesGrid;

	internal DataGrid SupplyCrateItemsGrid;

	internal Expander SectionExcludeItemIndicesOverrides;

	internal DataGrid ExcludeItemIndicesOverrideGrid;

	internal Expander SectionPreventTransferOverrides;

	internal DataGrid PreventTransferOverrideGrid;

	internal Expander SectionPGM;

	internal CheckBoxAndTextBlock EnablePGMCheckbox;

	internal Expander SectionSOTF;

	internal CheckBoxAndTextBlock EnableSOTFCheckbox;

	internal Grid OverlayGrid;

	internal Label OverlayMessage;

	private bool _contentLoaded;

	public ComboBoxItemList BaseDinoModList
	{
		get
		{
			return (ComboBoxItemList)GetValue(BaseDinoModListProperty);
		}
		set
		{
			SetValue(BaseDinoModListProperty, value);
		}
	}

	public ComboBoxItemList BaseEngramModList
	{
		get
		{
			return (ComboBoxItemList)GetValue(BaseEngramModListProperty);
		}
		set
		{
			SetValue(BaseEngramModListProperty, value);
		}
	}

	public ComboBoxItemList BaseResourceModList
	{
		get
		{
			return (ComboBoxItemList)GetValue(BaseResourceModListProperty);
		}
		set
		{
			SetValue(BaseResourceModListProperty, value);
		}
	}

	public ComboBoxItemList BaseDinoList
	{
		get
		{
			return (ComboBoxItemList)GetValue(BaseDinoListProperty);
		}
		set
		{
			SetValue(BaseDinoListProperty, value);
		}
	}

	public ComboBoxItemList BaseMapSpawnerList
	{
		get
		{
			return (ComboBoxItemList)GetValue(BaseMapSpawnerListProperty);
		}
		set
		{
			SetValue(BaseMapSpawnerListProperty, value);
		}
	}

	public ComboBoxItemList BasePrimalItemList
	{
		get
		{
			return (ComboBoxItemList)GetValue(BasePrimalItemListProperty);
		}
		set
		{
			SetValue(BasePrimalItemListProperty, value);
		}
	}

	public ComboBoxItemList BaseSupplyCrateList
	{
		get
		{
			return (ComboBoxItemList)GetValue(BaseSupplyCrateListProperty);
		}
		set
		{
			SetValue(BaseSupplyCrateListProperty, value);
		}
	}

	public ComboBoxItemList BaseGameMaps
	{
		get
		{
			return (ComboBoxItemList)GetValue(BaseGameMapsProperty);
		}
		set
		{
			SetValue(BaseGameMapsProperty, value);
		}
	}

	public ComboBoxItemList BaseTotalConversions
	{
		get
		{
			return (ComboBoxItemList)GetValue(BaseTotalConversionsProperty);
		}
		set
		{
			SetValue(BaseTotalConversionsProperty, value);
		}
	}

	public ComboBoxItemList BaseBranches
	{
		get
		{
			return (ComboBoxItemList)GetValue(BaseBranchesProperty);
		}
		set
		{
			SetValue(BaseBranchesProperty, value);
		}
	}

	public ComboBoxItemList BaseEvents
	{
		get
		{
			return (ComboBoxItemList)GetValue(BaseEventsProperty);
		}
		set
		{
			SetValue(BaseEventsProperty, value);
		}
	}

	public bool BetaVersion
	{
		get
		{
			return (bool)GetValue(BetaVersionProperty);
		}
		set
		{
			SetValue(BetaVersionProperty, value);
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

	public ComboBoxItemList Culture
	{
		get
		{
			return (ComboBoxItemList)GetValue(CultureProperty);
		}
		set
		{
			SetValue(CultureProperty, value);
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

	public List<NetworkAdapterEntry> NetworkInterfaces
	{
		get
		{
			return (List<NetworkAdapterEntry>)GetValue(NetworkInterfacesProperty);
		}
		set
		{
			SetValue(NetworkInterfacesProperty, value);
		}
	}

	public ServerRuntime Runtime
	{
		get
		{
			return GetValue(RuntimeProperty) as ServerRuntime;
		}
		set
		{
			SetValue(RuntimeProperty, value);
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

	public ServerProfile Settings
	{
		get
		{
			return GetValue(SettingsProperty) as ServerProfile;
		}
		set
		{
			SetValue(SettingsProperty, value);
		}
	}

	public string SelectedModDino
	{
		get
		{
			return (string)GetValue(SelectedModDinoProperty);
		}
		set
		{
			SetValue(SelectedModDinoProperty, value);
		}
	}

	public string SelectedModEngram
	{
		get
		{
			return (string)GetValue(SelectedModEngramProperty);
		}
		set
		{
			SetValue(SelectedModEngramProperty, value);
		}
	}

	public string SelectedModResource
	{
		get
		{
			return (string)GetValue(SelectedModResourceProperty);
		}
		set
		{
			SetValue(SelectedModResourceProperty, value);
		}
	}

	public CraftingOverride SelectedCraftingOverride
	{
		get
		{
			return GetValue(SelectedCraftingOverrideProperty) as CraftingOverride;
		}
		set
		{
			SetValue(SelectedCraftingOverrideProperty, value);
		}
	}

	public CustomSection SelectedCustomEngineSetting
	{
		get
		{
			return GetValue(SelectedCustomEngineSettingProperty) as CustomSection;
		}
		set
		{
			SetValue(SelectedCustomEngineSettingProperty, value);
		}
	}

	public CustomSection SelectedCustomGameSetting
	{
		get
		{
			return GetValue(SelectedCustomGameSettingProperty) as CustomSection;
		}
		set
		{
			SetValue(SelectedCustomGameSettingProperty, value);
		}
	}

	public CustomSection SelectedCustomGameUserSetting
	{
		get
		{
			return GetValue(SelectedCustomGameUserSettingProperty) as CustomSection;
		}
		set
		{
			SetValue(SelectedCustomGameUserSettingProperty, value);
		}
	}

	public NPCSpawnSettings SelectedNPCSpawnSetting
	{
		get
		{
			return GetValue(SelectedNPCSpawnSettingProperty) as NPCSpawnSettings;
		}
		set
		{
			SetValue(SelectedNPCSpawnSettingProperty, value);
		}
	}

	public SupplyCrateOverride SelectedSupplyCrateOverride
	{
		get
		{
			return GetValue(SelectedSupplyCrateOverrideProperty) as SupplyCrateOverride;
		}
		set
		{
			SetValue(SelectedSupplyCrateOverrideProperty, value);
		}
	}

	public SupplyCrateItemSet SelectedSupplyCrateItemSet
	{
		get
		{
			return GetValue(SelectedSupplyCrateItemSetProperty) as SupplyCrateItemSet;
		}
		set
		{
			SetValue(SelectedSupplyCrateItemSetProperty, value);
		}
	}

	public SupplyCrateItemSetEntry SelectedSupplyCrateItemSetEntry
	{
		get
		{
			return GetValue(SelectedSupplyCrateItemSetEntryProperty) as SupplyCrateItemSetEntry;
		}
		set
		{
			SetValue(SelectedSupplyCrateItemSetEntryProperty, value);
		}
	}

	public bool FilterOnlySelectedEngrams
	{
		get
		{
			return (bool)GetValue(FilterOnlySelectedEngramsProperty);
		}
		set
		{
			SetValue(FilterOnlySelectedEngramsProperty, value);
		}
	}

	public ComboBoxItemList ProcessPriorities
	{
		get
		{
			return (ComboBoxItemList)GetValue(ProcessPrioritiesProperty);
		}
		set
		{
			SetValue(ProcessPrioritiesProperty, value);
		}
	}

	public CultureInfo CurrentCulture
	{
		get
		{
			return (CultureInfo)GetValue(CurrentCultureProperty);
		}
		set
		{
			SetValue(CurrentCultureProperty, value);
		}
	}

	public bool DisplayModInformation
	{
		get
		{
			return (bool)GetValue(DisplayModInformationProperty);
		}
		set
		{
			SetValue(DisplayModInformationProperty, value);
		}
	}

	public string CustomLevelProgressionsInformation
	{
		get
		{
			return (string)GetValue(CustomLevelProgressionsInformationProperty);
		}
		set
		{
			SetValue(CustomLevelProgressionsInformationProperty, value);
		}
	}

	public string ProfileLastStarted
	{
		get
		{
			return (string)GetValue(ProfileLastStartedProperty);
		}
		set
		{
			SetValue(ProfileLastStartedProperty, value);
		}
	}

	public string DinoFilterString
	{
		get
		{
			return (string)GetValue(DinoFilterStringProperty);
		}
		set
		{
			SetValue(DinoFilterStringProperty, value);
		}
	}

	public string EngramFilterString
	{
		get
		{
			return (string)GetValue(EngramFilterStringProperty);
		}
		set
		{
			SetValue(EngramFilterStringProperty, value);
		}
	}

	public string ResourceFilterString
	{
		get
		{
			return (string)GetValue(ResourceFilterStringProperty);
		}
		set
		{
			SetValue(ResourceFilterStringProperty, value);
		}
	}

	public ICommand CustomLevelActionCommand => new RelayCommand<ServerSettingsCustomLevelsAction>(delegate(ServerSettingsCustomLevelsAction action)
	{
		string resourceString = GlobalizedApplication.Instance.GetResourceString("Generic_ErrorLabel");
		try
		{
			CommonFileDialog customLevelCommonFileDialog = GetCustomLevelCommonFileDialog(action);
			string fileName = string.Empty;
			if (customLevelCommonFileDialog != null && customLevelCommonFileDialog.ShowDialog(Window.GetWindow(this)) == CommonFileDialogResult.Ok)
			{
				fileName = customLevelCommonFileDialog.FileName;
			}
			switch (action)
			{
			case ServerSettingsCustomLevelsAction.ExportDinoLevels:
				resourceString = GlobalizedApplication.Instance.GetResourceString("ServerSettings_CustomLevel_ExportErrorTitle");
				Settings.ExportDinoLevels(fileName);
				break;
			case ServerSettingsCustomLevelsAction.ImportDinoLevels:
				resourceString = GlobalizedApplication.Instance.GetResourceString("ServerSettings_CustomLevel_ImportErrorTitle");
				Settings.ImportDinoLevels(fileName);
				break;
			case ServerSettingsCustomLevelsAction.UpdateDinoXPCap:
				resourceString = GlobalizedApplication.Instance.GetResourceString("ServerSettings_CustomLevel_UpdateErrorTitle");
				Settings.UpdateOverrideMaxExperiencePointsDino();
				break;
			case ServerSettingsCustomLevelsAction.ExportPlayerLevels:
				resourceString = GlobalizedApplication.Instance.GetResourceString("ServerSettings_CustomLevel_ExportErrorTitle");
				Settings.ExportPlayerLevels(fileName);
				break;
			case ServerSettingsCustomLevelsAction.ImportPlayerLevels:
				resourceString = GlobalizedApplication.Instance.GetResourceString("ServerSettings_CustomLevel_ImportErrorTitle");
				Settings.ImportPlayerLevels(fileName);
				break;
			case ServerSettingsCustomLevelsAction.UpdatePlayerXPCap:
				resourceString = GlobalizedApplication.Instance.GetResourceString("ServerSettings_CustomLevel_UpdateErrorTitle");
				Settings.UpdateOverrideMaxExperiencePointsPlayer();
				break;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, resourceString, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}, (ServerSettingsCustomLevelsAction action) => true);

	public ICommand ResetActionCommand => new RelayCommand<ServerSettingsResetAction>(delegate(ServerSettingsResetAction action)
	{
		if (action == ServerSettingsResetAction.MapNameTotalConversionProperty || MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ResetLabel"), _globalizer.GetResourceString("ServerSettings_ResetTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			switch (action)
			{
			case ServerSettingsResetAction.AdministrationSection:
				Settings.ResetAdministrationSection();
				RefreshBaseGameMapsList();
				RefreshBaseTotalConversionsList();
				RefreshCultureList();
				RefreshBaseBranchesList();
				RefreshBaseEventsList();
				RefreshProcessPrioritiesList();
				break;
			case ServerSettingsResetAction.DiscordBotSection:
				Settings.ResetDiscordBotSection();
				break;
			case ServerSettingsResetAction.ChatAndNotificationsSection:
				Settings.ResetChatAndNotificationSection();
				break;
			case ServerSettingsResetAction.CraftingOverridesSection:
				Settings.ResetCraftingOverridesSection();
				RefreshBasePrimalItemList();
				break;
			case ServerSettingsResetAction.CustomLevelsSection:
				Settings.ResetCustomLevelsSection();
				break;
			case ServerSettingsResetAction.DinoSettingsSection:
				Settings.ResetDinoSettingsSection();
				RefreshBaseDinoList();
				break;
			case ServerSettingsResetAction.EngramsSection:
				Settings.ResetEngramsSection();
				break;
			case ServerSettingsResetAction.EnvironmentSection:
				Settings.ResetEnvironmentSection();
				break;
			case ServerSettingsResetAction.HudAndVisualsSection:
				Settings.ResetHUDAndVisualsSection();
				break;
			case ServerSettingsResetAction.MapSpawnerOverridesSection:
				Settings.ResetNPCSpawnOverridesSection();
				RefreshBaseMapSpawnerList();
				RefreshBaseDinoList();
				break;
			case ServerSettingsResetAction.PGMSection:
				Settings.ResetPGMSection();
				break;
			case ServerSettingsResetAction.PlayerSettingsSection:
				Settings.ResetPlayerSettings();
				break;
			case ServerSettingsResetAction.RulesSection:
				Settings.ResetRulesSection();
				break;
			case ServerSettingsResetAction.ServerDetailsSection:
				Settings.ResetServerDetailsSection();
				break;
			case ServerSettingsResetAction.SOTFSection:
				Settings.ResetSOTFSection();
				break;
			case ServerSettingsResetAction.StructuresSection:
				Settings.ResetStructuresSection();
				break;
			case ServerSettingsResetAction.SupplyCrateOverridesSection:
				Settings.ResetSupplyCrateOverridesSection();
				RefreshBaseSupplyCrateList();
				RefreshBasePrimalItemList();
				break;
			case ServerSettingsResetAction.ExcludeItemIndicesOverridesSection:
				Settings.ResetExcludeItemIndicesOverridesSection();
				RefreshBasePrimalItemList();
				break;
			case ServerSettingsResetAction.StackSizeOverridesSection:
				Settings.ResetStackSizeOverridesSection();
				RefreshBasePrimalItemList();
				break;
			case ServerSettingsResetAction.PreventTransferOverridesSection:
				Settings.ResetPreventTransferOverridesSection();
				RefreshBaseDinoList();
				break;
			case ServerSettingsResetAction.MapNameTotalConversionProperty:
			{
				string text = string.Empty;
				if (!ModUtils.IsOfficialMod(Settings.TotalConversionModId))
				{
					text = ModUtils.GetMapName(Settings.InstallDirectory, Settings.TotalConversionModId);
					if (string.IsNullOrWhiteSpace(text))
					{
						MessageBox.Show(_globalizer.GetResourceString("ServerSettings_FindTotalConversionMapNameErrorLabel"), _globalizer.GetResourceString("ServerSettings_FindTotalConversionMapNameErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
						break;
					}
				}
				Settings.ServerMap = text;
				MessageBox.Show(_globalizer.GetResourceString("ServerSettings_FindTotalConversionMapNameSuccessLabel"), _globalizer.GetResourceString("ServerSettings_FindTotalConversionMapNameSuccessTitle"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
				break;
			}
			case ServerSettingsResetAction.BanListProperty:
				Settings.ResetBanlist();
				break;
			case ServerSettingsResetAction.PlayerMaxXpProperty:
				Settings.ResetOverrideMaxExperiencePointsPlayer();
				break;
			case ServerSettingsResetAction.DinoMaxXpProperty:
				Settings.ResetOverrideMaxExperiencePointsDino();
				break;
			case ServerSettingsResetAction.PlayerBaseStatMultipliers:
				Settings.PlayerBaseStatMultipliers.Reset();
				break;
			case ServerSettingsResetAction.PlayerPerLevelStatMultipliers:
				Settings.PerLevelStatsMultiplier_Player.Reset();
				break;
			case ServerSettingsResetAction.DinoWildPerLevelStatMultipliers:
				Settings.PerLevelStatsMultiplier_DinoWild.Reset();
				break;
			case ServerSettingsResetAction.DinoTamedPerLevelStatMultipliers:
				Settings.PerLevelStatsMultiplier_DinoTamed.Reset();
				break;
			case ServerSettingsResetAction.DinoTamedAddPerLevelStatMultipliers:
				Settings.PerLevelStatsMultiplier_DinoTamed_Add.Reset();
				break;
			case ServerSettingsResetAction.DinoTamedAffinityPerLevelStatMultipliers:
				Settings.PerLevelStatsMultiplier_DinoTamed_Affinity.Reset();
				break;
			case ServerSettingsResetAction.DinoWildMutagenLevelBoost:
				Settings.MutagenLevelBoost.Reset();
				break;
			case ServerSettingsResetAction.DinoBredMutagenLevelBoost:
				Settings.MutagenLevelBoost_Bred.Reset();
				break;
			case ServerSettingsResetAction.RCONWindowExtents:
				Settings.ResetRCONWindowExtents();
				break;
			case ServerSettingsResetAction.ServerOptions:
				Settings.ResetServerOptions();
				break;
			case ServerSettingsResetAction.ServerLogOptions:
				Settings.ResetServerLogOptions();
				break;
			case ServerSettingsResetAction.ServerBadWordFilterOptions:
				Settings.ResetServerBadWordFilterOptions();
				break;
			case ServerSettingsResetAction.ItemStatClamps:
				break;
			}
		}
	}, (ServerSettingsResetAction action) => true);

	public ICommand SaveCommand => new RelayCommand<object>(async delegate(object parameter)
	{
		_ = 2;
		try
		{
			dockPanel.IsEnabled = false;
			OverlayMessage.Content = _globalizer.GetResourceString("ServerSettings_OverlayMessage_SavingLabel");
			OverlayGrid.Visibility = Visibility.Visible;
			await Task.Delay(100);
			if (parameter is Server server)
			{
				if ((server.Profile.EnableAutoShutdown1 || server.Profile.EnableAutoShutdown2) && server.Profile.SOTF_Enabled)
				{
					MessageBox.Show(_globalizer.GetResourceString("ServerSettings_Save_AutoRestart_SotF_ErrorLabel"), _globalizer.GetResourceString("ServerSettings_Save_AutoRestart_SotF_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Exclamation);
					server.Profile.EnableAutoShutdown1 = false;
					server.Profile.RestartAfterShutdown1 = true;
					server.Profile.EnableAutoShutdown2 = false;
					server.Profile.RestartAfterShutdown2 = true;
					server.Profile.AutoRestartIfShutdown = false;
				}
				if (server.Profile.EnableAutoUpdate && server.Profile.SOTF_Enabled)
				{
					MessageBox.Show(_globalizer.GetResourceString("ServerSettings_Save_AutoUpdate_SotF_ErrorLabel"), _globalizer.GetResourceString("ServerSettings_Save_AutoUpdate_SotF_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Exclamation);
					server.Profile.EnableAutoUpdate = false;
					server.Profile.AutoRestartIfShutdown = false;
				}
				server.Profile.Save(updateFolderPermissions: false, updateSchedules: false, delegate(int p, string m, bool n)
				{
					OverlayMessage.Content = m;
				});
				RefreshBaseDinoList();
				RefreshBaseMapSpawnerList();
				RefreshBasePrimalItemList();
				RefreshBaseSupplyCrateList();
				RefreshBaseGameMapsList();
				RefreshBaseTotalConversionsList();
				RefreshCultureList();
				RefreshBaseBranchesList();
				RefreshBaseEventsList();
				RefreshProcessPrioritiesList();
				if (Config.Default.UpdateDirectoryPermissions)
				{
					OverlayMessage.Content = _globalizer.GetResourceString("ServerSettings_OverlayMessage_PermissionsLabel");
					await Task.Delay(100);
					server.Profile.UpdateDirectoryPermissions();
				}
				OverlayMessage.Content = _globalizer.GetResourceString("ServerSettings_OverlayMessage_SchedulesLabel");
				await Task.Delay(100);
				if (!server.Profile.UpdateSchedules())
				{
					MessageBox.Show(_globalizer.GetResourceString("ServerSettings_Save_UpdateSchedule_ErrorLabel"), _globalizer.GetResourceString("ServerSettings_Save_UpdateSchedule_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Save Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			OverlayGrid.Visibility = Visibility.Collapsed;
			dockPanel.IsEnabled = true;
		}
	}, (object parameter) => parameter is Server);

	public ServerSettingsControl()
	{
		BetaVersion = App.Instance.BetaVersion;
		Config = Config.Default;
		CurrentCulture = Thread.CurrentThread.CurrentCulture;
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		ServerManager = ServerManager.Instance;
		IsAdministrator = SecurityUtils.IsAdministrator();
		DisplayModInformation = !string.IsNullOrWhiteSpace(SteamUtils.SteamWebApiKey);
		RefreshBaseDinoModList();
		RefreshBaseEngramModList();
		RefreshBaseResourceModList();
		RefreshCustomLevelProgressionsInformation();
		BaseDinoList = new ComboBoxItemList();
		BaseMapSpawnerList = new ComboBoxItemList();
		BasePrimalItemList = new ComboBoxItemList();
		BaseSupplyCrateList = new ComboBoxItemList();
		BaseGameMaps = new ComboBoxItemList();
		BaseTotalConversions = new ComboBoxItemList();
		BaseBranches = new ComboBoxItemList();
		BaseEvents = new ComboBoxItemList();
		ProcessPriorities = new ComboBoxItemList();
		UpdateLastStartedDetails(updateProfile: false);
		GlobalizedApplication.Instance.GlobalizationManager.ResourceDictionaryChangedEvent += ResourceDictionaryChangedEvent;
		GameData.GameDataLoaded += GameData_GameDataLoaded;
	}

	private void GameData_GameDataLoaded(object sender, EventArgs e)
	{
		RefreshBaseDinoModList();
		RefreshBaseEngramModList();
		RefreshBaseResourceModList();
		RefreshBaseDinoList();
		RefreshBaseMapSpawnerList();
		RefreshBasePrimalItemList();
		RefreshBaseSupplyCrateList();
		RefreshBaseGameMapsList();
		RefreshBaseTotalConversionsList();
		RefreshCultureList();
		RefreshBaseBranchesList();
		RefreshBaseEventsList();
		RefreshProcessPrioritiesList();
		RefreshCustomLevelProgressionsInformation();
		HarvestResourceItemAmountClassMultipliersListBox.Items.Refresh();
		Settings.ConfigOverrideItemCraftingCosts.Update();
		Settings.ConfigOverrideItemMaxQuantity.Update();
		Settings.ConfigOverrideSupplyCrateItems.Update();
		Settings.ExcludeItemIndices.Update();
		Settings.NPCSpawnSettings.Update();
		Settings.PreventTransferForClassNames.Update();
	}

	private static void ServerPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ServerSettingsControl ssc = (ServerSettingsControl)d;
		Server oldserver = (Server)e.OldValue;
		Server server = (Server)e.NewValue;
		if (server != null)
		{
			TaskUtils.RunOnUIThreadAsync(delegate
			{
				oldserver?.Profile.Save(updateFolderPermissions: false, updateSchedules: false, null);
				ssc.Settings = server.Profile;
				ssc.Runtime = server.Runtime;
				ssc.ReinitializeNetworkAdapters();
				ssc.RefreshBaseDinoList();
				ssc.RefreshBaseMapSpawnerList();
				ssc.RefreshBasePrimalItemList();
				ssc.RefreshBaseSupplyCrateList();
				ssc.RefreshBaseGameMapsList();
				ssc.RefreshBaseTotalConversionsList();
				ssc.RefreshCultureList();
				ssc.RefreshBaseBranchesList();
				ssc.RefreshBaseEventsList();
				ssc.RefreshProcessPrioritiesList();
				ssc.DisplayModInformation = !string.IsNullOrWhiteSpace(SteamUtils.SteamWebApiKey);
				ssc.UpdateLastStartedDetails(updateProfile: false);
			}).DoNotWait();
		}
	}

	private void ResourceDictionaryChangedEvent(object source, ResourceDictionaryChangedEventArgs e)
	{
		CurrentCulture = Thread.CurrentThread.CurrentCulture;
		UpdateLastStartedDetails(updateProfile: false);
		GameData_GameDataLoaded(source, e);
		Runtime.UpdateServerStatusString();
	}

	private void Window_Closed(object sender, EventArgs e)
	{
		Window.GetWindow(this)?.Activate();
		if (sender is Window)
		{
			((Window)sender).Closed -= Window_Closed;
		}
		if (sender is ShutdownWindow)
		{
			Runtime?.ResetModCheckTimer();
		}
		if (sender is ModDetailsWindow)
		{
			ModDetailsWindow obj = (ModDetailsWindow)sender;
			obj.SavePerformed = (EventHandler<ProfileEventArgs>)Delegate.Remove(obj.SavePerformed, new EventHandler<ProfileEventArgs>(ModDetailsWindow_SavePerformed));
			RefreshBaseGameMapsList();
			RefreshBaseTotalConversionsList();
		}
		if (sender is FindSettingWindow)
		{
			_findSettingWindow = null;
			UnselectControl();
		}
	}

	private void ModDetailsWindow_SavePerformed(object sender, ProfileEventArgs e)
	{
		if (sender is ModDetailsWindow && object.Equals(e.Profile, Settings))
		{
			RefreshBaseGameMapsList();
			RefreshBaseTotalConversionsList();
		}
	}

	private async void Start_Click(object sender, RoutedEventArgs e)
	{
		switch (Runtime.Status)
		{
		case ServerStatus.Initializing:
		case ServerStatus.Running:
			if (Runtime.Status == ServerStatus.Initializing)
			{
				if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_StartServer_StartingLabel"), _globalizer.GetResourceString("ServerSettings_StartServer_StartingTitle"), MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.No)
				{
					try
					{
						PluginHelper.Instance.ProcessAlert(AlertType.Shutdown, Settings.ProfileName, Config.Default.Alert_ServerStopMessage);
						await Task.Delay(2000);
						await Server.StopAsync();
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
				ShutdownWindow shutdownWindow = ShutdownWindow.OpenShutdownWindow(Server);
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
				mutex = new Mutex(initiallyOwned: true, ServerApp.GetMutexName(Server.Profile.InstallDirectory), out createdNew);
				if (createdNew)
				{
					if (Config.Default.ManagePublicIPAutomatically)
					{
						await App.DiscoverMachinePublicIPAsync(forceOverride: false);
					}
					Settings.Save(updateFolderPermissions: false, updateSchedules: false, null);
					if ((Config.Default.ServerUpdate_OnServerStart && !(await UpdateServer(establishLock: false, updateServer: true, Config.Default.ServerUpdate_UpdateModsWhenUpdatingServer, closeProgressWindow: true)) && MessageBox.Show(_globalizer.GetResourceString("ServerUpdate_WarningLabel"), _globalizer.GetResourceString("ServerUpdate_Title"), MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes) || (!Server.Profile.Validate(forceValidate: false, out var validationMessage) && MessageBox.Show(_globalizer.GetResourceString("ProfileValidation_WarningLabel").Replace("{validateMessage}", validationMessage), _globalizer.GetResourceString("ProfileValidation_Title"), MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes))
					{
						break;
					}
					await Server.StartAsync();
					UpdateLastStartedDetails(updateProfile: true);
					string text = Config.Default.Alert_ServerStartedMessage;
					if (Config.Default.Alert_ServerStartedMessageIncludeIPandPort && !string.IsNullOrWhiteSpace(Config.Default.Alert_ServerStartedMessageIPandPort))
					{
						string text2 = Config.Default.Alert_ServerStartedMessageIPandPort.Replace("{ipaddress}", Config.Default.MachinePublicIP).Replace("{port}", Settings.QueryPort.ToString());
						text = text + " " + text2;
					}
					PluginHelper.Instance.ProcessAlert(AlertType.Startup, Settings.ProfileName, text);
					if (Settings.ForceRespawnDinos)
					{
						PluginHelper.Instance.ProcessAlert(AlertType.Startup, Settings.ProfileName, Config.Default.Alert_ForceRespawnDinos);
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

	private async void Upgrade_Click(object sender, RoutedEventArgs e)
	{
		switch (Runtime.Status)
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
		Settings.Save(updateFolderPermissions: false, updateSchedules: false, null);
		await UpdateServer(establishLock: true, updateServer: true, Config.Default.ServerUpdate_UpdateModsWhenUpdatingServer, closeProgressWindow: false);
	}

	private async void ModUpgrade_Click(object sender, RoutedEventArgs e)
	{
		ServerStatus status = Runtime.Status;
		if (status == ServerStatus.Stopped || status == ServerStatus.Uninstalled)
		{
			Settings.Save(updateFolderPermissions: false, updateSchedules: false, null);
			await UpdateServer(establishLock: true, updateServer: false, updateMods: true, closeProgressWindow: false);
		}
	}

	private void OpenRCON_Click(object sender, RoutedEventArgs e)
	{
		RCONWindow rCONForServer = RCONWindow.GetRCONForServer(Server);
		rCONForServer.Closed += Window_Closed;
		rCONForServer.Show();
		if (rCONForServer.WindowState == WindowState.Minimized)
		{
			rCONForServer.WindowState = WindowState.Normal;
		}
		rCONForServer.Focus();
	}

	private void OpenPlayerList_Click(object sender, RoutedEventArgs e)
	{
		PlayerListWindow windowForServer = PlayerListWindow.GetWindowForServer(Server);
		windowForServer.Closed += Window_Closed;
		windowForServer.Show();
		if (windowForServer.WindowState == WindowState.Minimized)
		{
			windowForServer.WindowState = WindowState.Normal;
		}
		windowForServer.Focus();
	}

	private void OpenModDetails_Click(object sender, RoutedEventArgs e)
	{
		ModDetailsWindow modDetailsWindow = new ModDetailsWindow(Server.Profile);
		modDetailsWindow.Owner = Window.GetWindow(this);
		modDetailsWindow.Closed += Window_Closed;
		modDetailsWindow.SavePerformed = (EventHandler<ProfileEventArgs>)Delegate.Combine(modDetailsWindow.SavePerformed, new EventHandler<ProfileEventArgs>(ModDetailsWindow_SavePerformed));
		modDetailsWindow.Show();
		modDetailsWindow.Focus();
	}

	private void PatchNotes_Click(object sender, RoutedEventArgs e)
	{
		string text = (Settings.SOTF_Enabled ? Config.Default.AppPatchNotesUrlSotF : Config.Default.AppPatchNotesUrl);
		if (!string.IsNullOrWhiteSpace(text))
		{
			Process.Start(text);
		}
	}

	private void NeedAdmin_Click(object sender, RoutedEventArgs e)
	{
		MessageBox.Show(_globalizer.GetResourceString("ServerSettings_AdminRequired_ErrorLabel"), _globalizer.GetResourceString("ServerSettings_AdminRequired_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void RefreshLocalIPs_Click(object sender, RoutedEventArgs e)
	{
		ReinitializeNetworkAdapters();
	}

	private void OpenLogFolder_Click(object sender, RoutedEventArgs e)
	{
		string text = Path.Combine(App.GetLogFolder(), Server.Profile.ProfileID.ToLower());
		if (!Directory.Exists(text))
		{
			text = App.GetLogFolder();
		}
		if (!Directory.Exists(text))
		{
			text = Config.Default.DataDir;
		}
		Process.Start("explorer.exe", text);
	}

	private void OpenServerFolder_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("explorer.exe", Server.Profile.InstallDirectory);
	}

	private async void CreateSupportZip_Click(object sender, RoutedEventArgs e)
	{
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			Dictionary<string, List<(string, string)>> dictionary = new Dictionary<string, List<(string, string)>>();
			List<string> list = new List<string>();
			string text = Path.Combine(Settings.InstallDirectory, Config.Default.LastUpdatedTimeFile);
			if (File.Exists(text))
			{
				list.Add(text);
			}
			text = Path.Combine(Settings.InstallDirectory, "version.txt");
			if (File.Exists(text))
			{
				list.Add(text);
			}
			string path = Path.Combine(Settings.InstallDirectory, Config.Default.ServerModsRelativePath);
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			if (directoryInfo.Exists)
			{
				list.AddRange(from modFile in directoryInfo.GetFiles("*.mod")
					select modFile.FullName);
				DirectoryInfo[] directories = directoryInfo.GetDirectories();
				for (int num = 0; num < directories.Length; num++)
				{
					text = Path.Combine(directories[num].FullName, Config.Default.LastUpdatedTimeFile);
					if (File.Exists(text))
					{
						list.Add(text);
					}
				}
			}
			text = Path.Combine(Settings.GetProfileServerConfigDir(), Config.Default.ServerGameConfigFile);
			if (File.Exists(text))
			{
				IniFile iniFile = IniFileUtils.ReadFromFile(text);
				if (iniFile != null)
				{
					string directoryName = Path.GetDirectoryName(text);
					string fileName = Path.GetFileName(text);
					if (dictionary.ContainsKey(directoryName))
					{
						dictionary[directoryName].Add((fileName, iniFile.ToOutputString()));
					}
					else
					{
						dictionary.Add(directoryName, new List<(string, string)> { (fileName, iniFile.ToOutputString()) });
					}
				}
			}
			text = Path.Combine(Settings.GetProfileServerConfigDir(), Config.Default.ServerGameUserSettingsConfigFile);
			if (File.Exists(text))
			{
				IniFile iniFile2 = IniFileUtils.ReadFromFile(text);
				if (iniFile2 != null)
				{
					iniFile2.WriteKey("ServerSettings", "ServerPassword", "obfuscated");
					iniFile2.WriteKey("ServerSettings", "ServerAdminPassword", "obfuscated");
					iniFile2.WriteKey("ServerSettings", "SpectatorPassword", "obfuscated");
					string directoryName2 = Path.GetDirectoryName(text);
					string fileName2 = Path.GetFileName(text);
					if (dictionary.ContainsKey(directoryName2))
					{
						dictionary[directoryName2].Add((fileName2, iniFile2.ToOutputString()));
					}
					else
					{
						dictionary.Add(directoryName2, new List<(string, string)> { (fileName2, iniFile2.ToOutputString()) });
					}
				}
			}
			text = Path.Combine(Settings.GetProfileServerConfigDir(), Config.Default.LauncherFile);
			if (File.Exists(text))
			{
				list.Add(text);
			}
			path = Path.Combine(Config.Default.DataDir, Config.Default.LogsDir, "#AutoBackupLogs");
			directoryInfo = new DirectoryInfo(path);
			if (directoryInfo.Exists)
			{
				list.AddRange(from logFile in directoryInfo.GetFiles("*.log")
					where logFile.LastWriteTime > DateTime.Today.AddDays(-2.0)
					select logFile.FullName);
			}
			path = Path.Combine(Config.Default.DataDir, Config.Default.LogsDir, "#AutoShutdownLogs");
			directoryInfo = new DirectoryInfo(path);
			if (directoryInfo.Exists)
			{
				list.AddRange(from logFile in directoryInfo.GetFiles("*.log")
					where logFile.LastWriteTime > DateTime.Today.AddDays(-2.0)
					select logFile.FullName);
			}
			path = Path.Combine(Config.Default.DataDir, Config.Default.LogsDir, "#AutoUpdateLogs");
			directoryInfo = new DirectoryInfo(path);
			if (directoryInfo.Exists)
			{
				list.AddRange(from logFile in directoryInfo.GetFiles("*.log")
					where logFile.LastWriteTime > DateTime.Today.AddDays(-2.0)
					select logFile.FullName);
			}
			path = Path.Combine(Config.Default.DataDir, Config.Default.LogsDir, Settings.ProfileID.ToLower());
			directoryInfo = new DirectoryInfo(path);
			if (directoryInfo.Exists)
			{
				list.AddRange(from logFile in directoryInfo.GetFiles("*.*", SearchOption.AllDirectories)
					where logFile.LastWriteTime > DateTime.Today.AddDays(-2.0)
					select logFile.FullName);
			}
			text = Settings.GetProfileFile();
			if (File.Exists(text))
			{
				ServerProfile serverProfile = ServerProfile.LoadFromProfileFile(text, null);
				if (serverProfile != null)
				{
					serverProfile.AdminPassword = (string.IsNullOrWhiteSpace(serverProfile.AdminPassword) ? "empty" : "obfuscated");
					serverProfile.ServerPassword = (string.IsNullOrWhiteSpace(serverProfile.ServerPassword) ? "empty" : "obfuscated");
					serverProfile.SpectatorPassword = (string.IsNullOrWhiteSpace(serverProfile.SpectatorPassword) ? "empty" : "obfuscated");
					serverProfile.WebAlarmKey = (string.IsNullOrWhiteSpace(serverProfile.WebAlarmKey) ? "empty" : "obfuscated");
					serverProfile.WebAlarmUrl = (string.IsNullOrWhiteSpace(serverProfile.WebAlarmUrl) ? "empty" : "obfuscated");
					serverProfile.BranchPassword = (string.IsNullOrWhiteSpace(serverProfile.BranchPassword) ? "empty" : "obfuscated");
					string directoryName3 = Path.GetDirectoryName(text);
					string fileName3 = Path.GetFileName(text);
					if (dictionary.ContainsKey(directoryName3))
					{
						dictionary[directoryName3].Add((fileName3, serverProfile.ToOutputString()));
					}
					else
					{
						dictionary.Add(directoryName3, new List<(string, string)> { (fileName3, serverProfile.ToOutputString()) });
					}
				}
			}
			string arg = (Settings.SOTF_Enabled ? Config.Default.AppId_SotF : Config.Default.AppId);
			string path2 = string.Format(Config.Default.AppSteamWorkshopFolderRelativePath, arg);
			path = Path.Combine(Config.Default.DataDir, Config.Default.SteamCmdDir, path2);
			if (Directory.Exists(path))
			{
				string[] directories2 = Directory.GetDirectories(path);
				for (int num = 0; num < directories2.Length; num++)
				{
					text = Path.Combine(directories2[num], Config.Default.LastUpdatedTimeFile);
					if (File.Exists(text))
					{
						list.Add(text);
					}
				}
			}
			if (!Settings.SOTF_Enabled && !string.IsNullOrWhiteSpace(Config.Default.AutoUpdate_CacheDir))
			{
				string text2 = (string.IsNullOrWhiteSpace(Settings.BranchName) ? Config.Default.DefaultServerBranchName : Settings.BranchName);
				text = IOUtils.NormalizePath(Path.Combine(Config.Default.AutoUpdate_CacheDir, Config.Default.ServerBranchFolderPrefix + text2, Config.Default.LastUpdatedTimeFile));
				if (File.Exists(text))
				{
					list.Add(text);
				}
			}
			string profileKey = Settings.GetProfileKey();
			List<(string, string)> list2 = new List<(string, string)>();
			string scheduleTaskInformation = TaskSchedulerUtils.GetScheduleTaskInformation(TaskSchedulerUtils.TaskType.AutoStart, profileKey, null);
			if (!string.IsNullOrWhiteSpace(scheduleTaskInformation))
			{
				list2.Add(($"Task-{TaskSchedulerUtils.TaskType.AutoStart}.xml", scheduleTaskInformation));
			}
			scheduleTaskInformation = TaskSchedulerUtils.GetScheduleTaskInformation(TaskSchedulerUtils.TaskType.AutoShutdown, profileKey, "#1");
			if (!string.IsNullOrWhiteSpace(scheduleTaskInformation))
			{
				list2.Add(($"Task-{TaskSchedulerUtils.TaskType.AutoShutdown}-#1.xml", scheduleTaskInformation));
			}
			scheduleTaskInformation = TaskSchedulerUtils.GetScheduleTaskInformation(TaskSchedulerUtils.TaskType.AutoShutdown, profileKey, "#2");
			if (!string.IsNullOrWhiteSpace(scheduleTaskInformation))
			{
				list2.Add(($"Task-{TaskSchedulerUtils.TaskType.AutoShutdown}-#2.xml", scheduleTaskInformation));
			}
			profileKey = TaskSchedulerUtils.ComputeKey(Config.Default.DataDir);
			scheduleTaskInformation = TaskSchedulerUtils.GetScheduleTaskInformation(TaskSchedulerUtils.TaskType.AutoBackup, profileKey, null);
			if (!string.IsNullOrWhiteSpace(scheduleTaskInformation))
			{
				list2.Add(($"Task-{TaskSchedulerUtils.TaskType.AutoBackup}.xml", scheduleTaskInformation));
			}
			scheduleTaskInformation = TaskSchedulerUtils.GetScheduleTaskInformation(TaskSchedulerUtils.TaskType.AutoUpdate, profileKey, null);
			if (!string.IsNullOrWhiteSpace(scheduleTaskInformation))
			{
				list2.Add(($"Task-{TaskSchedulerUtils.TaskType.AutoUpdate}.xml", scheduleTaskInformation));
			}
			if (dictionary.ContainsKey(""))
			{
				dictionary[""].AddRange(list2);
			}
			else
			{
				dictionary.Add("", list2);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine($"Windows Platform: {Environment.OSVersion.Platform}");
			stringBuilder.AppendLine("Windows Version: " + Environment.OSVersion.VersionString);
			stringBuilder.AppendLine("Game Server Version: " + Settings.LastInstalledVersion);
			stringBuilder.AppendLine("Server Manager Version: " + App.Instance.Version);
			stringBuilder.AppendLine("Server Manager Code: " + Config.Default.ServerManagerCode);
			stringBuilder.AppendLine("Server Manager Key: " + Config.Default.ServerManagerUniqueKey);
			stringBuilder.AppendLine("Server Manager Directory: " + Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location));
			stringBuilder.AppendLine("MachinePublicIP: " + Config.Default.MachinePublicIP);
			stringBuilder.AppendLine("Data Directory: " + Config.Default.DataDir);
			stringBuilder.AppendLine("Profiles Directory: " + Config.Default.ConfigDirectory);
			stringBuilder.AppendLine("Server Directory: " + Settings.InstallDirectory);
			stringBuilder.AppendLine($"SotF Server: {Settings.SOTF_Enabled}");
			stringBuilder.AppendLine($"PGM Server: {Settings.PGM_Enabled}");
			stringBuilder.AppendLine($"IsAdministrator: {SecurityUtils.IsAdministrator()}");
			stringBuilder.AppendLine($"RunAsAdministratorPrompt: {Config.Default.RunAsAdministratorPrompt}");
			stringBuilder.AppendLine($"CheckIfServerManagerRunningOnStartup: {Config.Default.CheckIfServerManagerRunningOnStartup}");
			stringBuilder.AppendLine($"ManageFirewallAutomatically: {Config.Default.ManageFirewallAutomatically}");
			stringBuilder.AppendLine($"ManagePublicIPAutomatically: {Config.Default.ManagePublicIPAutomatically}");
			stringBuilder.AppendLine($"MainWindow_WindowState: {Config.Default.MainWindow_WindowState}");
			stringBuilder.AppendLine($"MainWindow_MinimizeToTray: {Config.Default.MainWindow_MinimizeToTray}");
			stringBuilder.AppendLine($"ServerMonitorWindow_WindowState: {Config.Default.ServerMonitorWindow_WindowState}");
			stringBuilder.AppendLine("SteamCMD File: " + SteamCmdUpdater.GetSteamCmdFile(Config.Default.DataDir));
			stringBuilder.AppendLine($"SteamCmd_UseAnonymousCredentials: {Config.Default.SteamCmd_UseAnonymousCredentials}");
			stringBuilder.AppendLine($"SteamCmd_Username Set: {!string.IsNullOrWhiteSpace(Config.Default.SteamCmd_Username)}");
			stringBuilder.AppendLine($"SteamCmd_Password Set: {!string.IsNullOrWhiteSpace(Config.Default.SteamCmd_Password)}");
			stringBuilder.AppendLine($"SteamAPIKey: {!string.IsNullOrWhiteSpace(CommonConfig.Default.SteamAPIKey)}");
			stringBuilder.AppendLine($"SteamCmdIgnoreExitStatusCodes: {!string.IsNullOrWhiteSpace(Config.Default.SteamCmdIgnoreExitStatusCodes)}");
			stringBuilder.AppendLine($"SectionCraftingOverridesEnabled: {Config.Default.SectionCraftingOverridesEnabled}");
			stringBuilder.AppendLine($"SectionStackSizeOverridesEnabled: {Config.Default.SectionStackSizeOverridesEnabled}");
			stringBuilder.AppendLine($"SectionCustomEngineSettingsEnabled: {Config.Default.SectionCustomEngineSettingsEnabled}");
			stringBuilder.AppendLine($"SectionMapSpawnerOverridesEnabled: {Config.Default.SectionMapSpawnerOverridesEnabled}");
			stringBuilder.AppendLine($"SectionSupplyCrateOverridesEnabled: {Config.Default.SectionSupplyCrateOverridesEnabled}");
			stringBuilder.AppendLine($"SectionPreventTransferOverridesEnabled: {Config.Default.SectionPreventTransferOverridesEnabled}");
			stringBuilder.AppendLine($"SectionPGMEnabled: {Config.Default.SectionPGMEnabled}");
			stringBuilder.AppendLine($"SectionSOTFEnabled: {Config.Default.SectionSOTFEnabled}");
			stringBuilder.AppendLine($"CustomLevelXPIncrease_Player: {Config.Default.CustomLevelXPIncrease_Player}");
			stringBuilder.AppendLine($"CustomLevelXPIncrease_Dino: {Config.Default.CustomLevelXPIncrease_Dino}");
			stringBuilder.AppendLine($"ServerStatus_EnableActions: {Config.Default.ServerStatus_EnableActions}");
			stringBuilder.AppendLine($"ServerStatus_ShowActionConfirmation: {Config.Default.ServerStatus_ShowActionConfirmation}");
			stringBuilder.AppendLine($"ValidateProfileOnServerStart: {Config.Default.ValidateProfileOnServerStart}");
			stringBuilder.AppendLine($"ServerUpdate_OnServerStart: {Config.Default.ServerUpdate_OnServerStart}");
			stringBuilder.AppendLine($"ServerStartMinimized: {Config.Default.ServerStartMinimized}");
			stringBuilder.AppendLine($"ServerUpdate_UpdateModsWhenUpdatingServer: {Config.Default.ServerUpdate_UpdateModsWhenUpdatingServer}");
			stringBuilder.AppendLine($"ServerUpdate_ForceUpdateMods: {Config.Default.ServerUpdate_ForceUpdateMods}");
			stringBuilder.AppendLine($"ServerUpdate_ForceCopyMods: {Config.Default.ServerUpdate_ForceCopyMods}");
			stringBuilder.AppendLine($"ServerUpdate_ForceUpdateModsIfNoSteamInfo: {Config.Default.ServerUpdate_ForceUpdateModsIfNoSteamInfo}");
			if (!string.IsNullOrWhiteSpace(Config.Default.BackupPath))
			{
				stringBuilder.AppendLine("Backup Directory: " + Config.Default.BackupPath);
			}
			else
			{
				stringBuilder.AppendLine("Backup Directory: *" + Path.Combine(Config.Default.DataDir, Config.Default.BackupDir));
			}
			stringBuilder.AppendLine($"AutoBackup_IncludeSaveGamesFolder: {Config.Default.AutoBackup_IncludeSaveGamesFolder}");
			stringBuilder.AppendLine($"AutoBackup_DeleteOldFiles: {Config.Default.AutoBackup_DeleteOldFiles}");
			stringBuilder.AppendLine($"AutoBackup_DeleteInterval: {Config.Default.AutoBackup_DeleteInterval}");
			stringBuilder.AppendLine("RCON_BackupMessageCommand: " + Config.Default.RCON_BackupMessageCommand);
			stringBuilder.AppendLine("ServerBackup_WorldSaveMessage: " + Config.Default.ServerBackup_WorldSaveMessage);
			stringBuilder.AppendLine($"AutoBackup_EnableBackup: {Config.Default.AutoBackup_EnableBackup}");
			stringBuilder.AppendLine($"AutoBackup_BackupPeriod: {Config.Default.AutoBackup_BackupPeriod}");
			stringBuilder.AppendLine($"AutoUpdate_EnableUpdate: {Config.Default.AutoUpdate_EnableUpdate}");
			stringBuilder.AppendLine("AutoUpdate_CacheDir: " + Config.Default.AutoUpdate_CacheDir);
			stringBuilder.AppendLine($"AutoUpdate_UpdatePeriod: {Config.Default.AutoUpdate_UpdatePeriod}");
			stringBuilder.AppendLine($"AutoUpdate_UseSmartCopy: {Config.Default.AutoUpdate_UseSmartCopy}");
			stringBuilder.AppendLine($"AutoUpdate_ValidateServerFiles: {Config.Default.AutoUpdate_ValidateServerFiles}");
			stringBuilder.AppendLine($"AutoUpdate_RetryOnFail: {Config.Default.AutoUpdate_RetryOnFail}");
			stringBuilder.AppendLine($"AutoUpdate_ParallelUpdate: {Config.Default.AutoUpdate_ParallelUpdate}");
			stringBuilder.AppendLine($"AutoUpdate_SequencialDelayPeriod: {Config.Default.AutoUpdate_SequencialDelayPeriod}");
			stringBuilder.AppendLine($"AutoUpdate_ShowUpdateReason: {Config.Default.AutoUpdate_ShowUpdateReason}");
			stringBuilder.AppendLine("AutoUpdate_ShowUpdateReason: " + Config.Default.AutoUpdate_UpdateReasonPrefix);
			stringBuilder.AppendLine($"AutoUpdate_OverrideServerStartup: {Config.Default.AutoUpdate_OverrideServerStartup}");
			stringBuilder.AppendLine($"AutoRestart_EnabledGracePeriod: {Config.Default.AutoRestart_EnabledGracePeriod}");
			stringBuilder.AppendLine($"AutoRestart_GracePeriod: {Config.Default.AutoRestart_GracePeriod}");
			stringBuilder.AppendLine($"ServerShutdown_CheckForOnlinePlayers: {Config.Default.ServerShutdown_CheckForOnlinePlayers}");
			stringBuilder.AppendLine($"ServerShutdown_SendShutdownMessages: {Config.Default.ServerShutdown_SendShutdownMessages}");
			stringBuilder.AppendLine($"ServerShutdown_GracePeriod: {Config.Default.ServerShutdown_GracePeriod}");
			stringBuilder.AppendLine($"ServerShutdown_AllMessagesShowReason: {Config.Default.ServerShutdown_AllMessagesShowReason}");
			stringBuilder.AppendLine($"DiscordBotEnabled: {Config.Default.DiscordBotEnabled}");
			stringBuilder.AppendLine($"HasDiscordBotToken: {!string.IsNullOrWhiteSpace(Config.Default.DiscordBotToken)}");
			stringBuilder.AppendLine("DiscordBotServerId: " + Config.Default.DiscordBotServerId);
			stringBuilder.AppendLine("DiscordBotPrefix: " + Config.Default.DiscordBotPrefix);
			stringBuilder.AppendLine($"DiscordBotLogLevel: {Config.Default.DiscordBotLogLevel}");
			stringBuilder.AppendLine("DiscordBotAllServersKeyword: " + Config.Default.DiscordBotAllServersKeyword);
			stringBuilder.AppendLine($"AllowDiscordBackup: {Config.Default.AllowDiscordBackup}");
			stringBuilder.AppendLine($"AllowDiscordRestart: {Config.Default.AllowDiscordRestart}");
			stringBuilder.AppendLine($"AllowDiscordShutdown: {Config.Default.AllowDiscordShutdown}");
			stringBuilder.AppendLine($"AllowDiscordStart: {Config.Default.AllowDiscordStart}");
			stringBuilder.AppendLine($"AllowDiscordStop: {Config.Default.AllowDiscordStop}");
			stringBuilder.AppendLine($"AllowDiscordUpdate: {Config.Default.AllowDiscordUpdate}");
			stringBuilder.AppendLine($"DiscordBotAllowAllBots: {Config.Default.DiscordBotAllowAllBots}");
			stringBuilder.AppendLine("DiscordBotWhitelist: " + string.Join(";", Config.Default.DiscordBotWhitelist));
			stringBuilder.AppendLine($"EmailNotify_AutoBackup: {Config.Default.EmailNotify_AutoBackup}");
			stringBuilder.AppendLine($"EmailNotify_AutoUpdate: {Config.Default.EmailNotify_AutoUpdate}");
			stringBuilder.AppendLine($"EmailNotify_AutoRestart: {Config.Default.EmailNotify_AutoRestart}");
			stringBuilder.AppendLine($"EmailNotify_ShutdownRestart: {Config.Default.EmailNotify_ShutdownRestart}");
			stringBuilder.AppendLine($"ServerShutdown_UseShutdownCommand: {Config.Default.ServerShutdown_UseShutdownCommand}");
			stringBuilder.AppendLine($"BackupWorldFile: {Config.Default.BackupWorldFile}");
			stringBuilder.AppendLine($"CloseShutdownWindowWhenFinished: {Config.Default.CloseShutdownWindowWhenFinished}");
			stringBuilder.AppendLine($"AutoUpdate_VerifyServerAfterUpdate: {Config.Default.AutoUpdate_VerifyServerAfterUpdate}");
			stringBuilder.AppendLine($"SteamCmdRemoveQuit: {CommonConfig.Default.SteamCmdRemoveQuit}");
			stringBuilder.AppendLine($"UpdateDirectoryPermissions: {Config.Default.UpdateDirectoryPermissions}");
			stringBuilder.AppendLine($"SteamCmdRedirectOutput: {Config.Default.SteamCmdRedirectOutput}");
			stringBuilder.AppendLine($"LoggingEnabled: {Config.Default.LoggingEnabled}");
			stringBuilder.AppendLine($"LoggingMaxArchiveDays: {Config.Default.LoggingMaxArchiveDays}");
			stringBuilder.AppendLine($"LoggingMaxArchiveFiles: {Config.Default.LoggingMaxArchiveFiles}");
			stringBuilder.AppendLine($"ServerShutdown_WorldSaveDelay: {Config.Default.ServerShutdown_WorldSaveDelay}");
			stringBuilder.AppendLine("RCON_MessageCommand: " + Config.Default.RCON_MessageCommand);
			stringBuilder.AppendLine($"AutoBackup_TaskPriority: {Config.Default.AutoBackup_TaskPriority}");
			stringBuilder.AppendLine($"AutoUpdate_TaskPriority: {Config.Default.AutoUpdate_TaskPriority}");
			stringBuilder.AppendLine($"AutoShutdown_TaskPriority: {Config.Default.AutoShutdown_TaskPriority}");
			stringBuilder.AppendLine($"AutoStart_TaskPriority: {Config.Default.AutoStart_TaskPriority}");
			stringBuilder.AppendLine("TaskSchedulerUsername: " + Config.Default.TaskSchedulerUsername);
			stringBuilder.AppendLine($"HasTaskSchedulerPassword: {!string.IsNullOrWhiteSpace(Config.Default.TaskSchedulerPassword)}");
			string text3 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), Settings.ProfileID + ".zip");
			if (File.Exists(text3))
			{
				File.Delete(text3);
			}
			ZipUtils.ZipFiles(text3, list, stringBuilder.ToString());
			ZipUtils.ZipContents(text3, dictionary);
			MessageBox.Show(_globalizer.GetResourceString("ServerSettings_SupportZipSuccessLabel").Replace("{filename}", Path.GetFileName(text3)), _globalizer.GetResourceString("ServerSettings_SupportZipTitle"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_SupportZipErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private async void ValidateProfile_Click(object sender, RoutedEventArgs e)
	{
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			if (Settings.Validate(forceValidate: true, out var validationMessage))
			{
				MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ProfileValidateSuccessLabel"), _globalizer.GetResourceString("ServerSettings_ProfileValidateTitle"), MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else
			{
				MessageBox.Show(validationMessage, _globalizer.GetResourceString("ServerSettings_ProfileValidateTitle"), MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_ProfileValidateErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private void SelectInstallDirectory_Click(object sender, RoutedEventArgs e)
	{
		CommonOpenFileDialog commonOpenFileDialog = new CommonOpenFileDialog
		{
			IsFolderPicker = true,
			Title = _globalizer.GetResourceString("ServerSettings_InstallServer_Title")
		};
		if (!string.IsNullOrWhiteSpace(Settings.InstallDirectory))
		{
			commonOpenFileDialog.InitialDirectory = Settings.InstallDirectory;
		}
		if (commonOpenFileDialog.ShowDialog(Window.GetWindow(this)) == CommonFileDialogResult.Ok)
		{
			Settings.ServerMap = string.Empty;
			Settings.TotalConversionModId = string.Empty;
			Settings.ChangeInstallationFolder(commonOpenFileDialog.FileName, reloadConfigFiles: true);
		}
	}

	private void Load_Click(object sender, RoutedEventArgs e)
	{
		if (!Directory.Exists(Config.Default.ConfigDirectory))
		{
			Directory.CreateDirectory(Config.Default.ConfigDirectory);
		}
		CommonOpenFileDialog commonOpenFileDialog = new CommonOpenFileDialog
		{
			EnsureFileExists = true,
			InitialDirectory = Config.Default.ConfigDirectory,
			Multiselect = false,
			Title = _globalizer.GetResourceString("ServerSettings_LoadConfig_Title")
		};
		commonOpenFileDialog.Filters.Add(new CommonFileDialogFilter("Profile", Config.Default.LoadProfileExtensionList));
		if (commonOpenFileDialog.ShowDialog(Window.GetWindow(this)) == CommonFileDialogResult.Ok)
		{
			try
			{
				Server.ImportFromPath(commonOpenFileDialog.FileName, Settings);
				Server.Profile.ResetProfileId();
				Settings = Server.Profile;
				Runtime = Server.Runtime;
			}
			catch (Exception ex)
			{
				MessageBox.Show(string.Format(_globalizer.GetResourceString("ServerSettings_LoadConfig_ErrorLabel"), commonOpenFileDialog.FileName, ex.Message, ex.StackTrace), _globalizer.GetResourceString("ServerSettings_LoadConfig_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
	}

	private void ShowCmd_Click(object sender, RoutedEventArgs e)
	{
		CommandLineWindow commandLineWindow = new CommandLineWindow($"{Runtime.GetServerExe()} {Settings.GetServerArgs()}");
		commandLineWindow.Owner = Window.GetWindow(this);
		commandLineWindow.ShowDialog();
	}

	private void ArkAutoSettings_Click(object sender, RoutedEventArgs e)
	{
		MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ArkAutoSettings_ErrorLabel"), _globalizer.GetResourceString("ServerSettings_ArkAutoSettings_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private async void ResetServer_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ResetServer_ConfirmationLabel"), _globalizer.GetResourceString("ServerSettings_ResetServer_Title"), MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Server.ResetAsync();
			MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ResetServer_SuccessfulLabel"), _globalizer.GetResourceString("ServerSettings_ResetServer_Title"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_ResetServer_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = null);
		}
	}

	private async void SaveBackup_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			ServerApp app = new ServerApp(resetStartTime: true)
			{
				DeleteOldBackupFiles = !Config.Default.AutoBackup_EnableBackup,
				SendEmails = false,
				OutputLogs = false,
				ServerProcess = ServerProcessType.Backup
			};
			ServerProfileSnapshot profile = ServerProfileSnapshot.Create(Server.Profile);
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
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = null);
		}
	}

	private void SaveRestore_Click(object sender, RoutedEventArgs e)
	{
		WorldSaveRestoreWindow worldSaveRestoreWindow = new WorldSaveRestoreWindow(Server.Profile);
		worldSaveRestoreWindow.Owner = Window.GetWindow(this);
		worldSaveRestoreWindow.Closed += Window_Closed;
		worldSaveRestoreWindow.ShowDialog();
	}

	private void SettingFind_Click(object sender, RoutedEventArgs e)
	{
		if (_findSettingWindow == null)
		{
			_findSettingWindow = new FindSettingWindow(this);
			_findSettingWindow.Owner = Window.GetWindow(this);
			_findSettingWindow.Closed += Window_Closed;
		}
		_findSettingWindow.Show();
		_findSettingWindow.Focus();
	}

	private void HiddenField_GotFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			TextBox textBox2 = null;
			if (object.Equals(textBox, HideServerPasswordTextBox))
			{
				textBox2 = ServerPasswordTextBox;
			}
			if (object.Equals(textBox, HideAdminPasswordTextBox))
			{
				textBox2 = AdminPasswordTextBox;
			}
			if (object.Equals(textBox, HideSpectatorPasswordTextBox))
			{
				textBox2 = SpectatorPasswordTextBox;
			}
			if (object.Equals(textBox, HideWebKeyTextBox))
			{
				textBox2 = WebKeyTextBox;
			}
			if (object.Equals(textBox, HideWebURLTextBox))
			{
				textBox2 = WebURLTextBox;
			}
			if (object.Equals(textBox, HideBranchPasswordTextBox))
			{
				textBox2 = BranchPasswordTextBox;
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
			if (textBox == ServerPasswordTextBox)
			{
				textBox2 = HideServerPasswordTextBox;
			}
			if (textBox == AdminPasswordTextBox)
			{
				textBox2 = HideAdminPasswordTextBox;
			}
			if (textBox == SpectatorPasswordTextBox)
			{
				textBox2 = HideSpectatorPasswordTextBox;
			}
			if (textBox == WebKeyTextBox)
			{
				textBox2 = HideWebKeyTextBox;
			}
			if (textBox == WebURLTextBox)
			{
				textBox2 = HideWebURLTextBox;
			}
			if (textBox == BranchPasswordTextBox)
			{
				textBox2 = HideBranchPasswordTextBox;
			}
			if (textBox2 != null)
			{
				textBox2.Visibility = Visibility.Visible;
				textBox.Visibility = Visibility.Collapsed;
			}
			UpdateLayout();
		}
	}

	private void ComboBox_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (sender is ComboBox { IsDropDownOpen: false })
		{
			e.Handled = true;
		}
	}

	private void ComboBoxItemList_LostFocus(object sender, RoutedEventArgs e)
	{
		if (sender is ComboBox comboBox)
		{
			if (comboBox.SelectedItem == null)
			{
				string text = comboBox.Text;
				(comboBox.ItemsSource as ComboBoxItemList)?.Add(new ServerManagerTool.Common.Model.ComboBoxItem
				{
					ValueMember = text,
					DisplayMember = text
				});
				comboBox.SelectedValue = text;
			}
			comboBox.GetBindingExpression(Selector.SelectedValueProperty)?.UpdateSource();
			comboBox.GetBindingExpression(ComboBox.TextProperty)?.UpdateSource();
		}
	}

	private void OutOfDateModUpdate_Click(object sender, RoutedEventArgs e)
	{
		Runtime?.ResetModCheckTimer();
	}

	private void ProfileName_SourceUpdated(object sender, DataTransferEventArgs e)
	{
		Settings.UpdateProfileToolTip();
	}

	private void ServerName_SourceUpdated(object sender, DataTransferEventArgs e)
	{
		Settings.ValidateServerName();
	}

	private void Ports_SourceUpdated(object sender, DataTransferEventArgs e)
	{
		Settings.ServerPort = Settings.ServerPort;
		Settings.UpdatePortsString();
	}

	private void MOTD_SourceUpdated(object sender, DataTransferEventArgs e)
	{
		Settings.ValidateMOTD();
	}

	private void SyncProfile_Click(object sender, RoutedEventArgs e)
	{
		ProfileSyncWindow profileSyncWindow = new ProfileSyncWindow(ServerManager, Server.Profile);
		profileSyncWindow.Owner = Window.GetWindow(this);
		profileSyncWindow.Closed += Window_Closed;
		profileSyncWindow.ShowDialog();
	}

	private void EnableSOTFCheckbox_SourceUpdated(object sender, DataTransferEventArgs e)
	{
		if (sender is CheckBoxAndTextBlock checkBoxAndTextBlock && checkBoxAndTextBlock == EnableSOTFCheckbox)
		{
			Settings.ServerMap = string.Empty;
			Settings.TotalConversionModId = string.Empty;
			Settings.ServerModIds = string.Empty;
			Settings.BranchName = string.Empty;
			Settings.BranchPassword = string.Empty;
			Settings.EventName = string.Empty;
			RefreshBaseGameMapsList();
			RefreshBaseTotalConversionsList();
			RefreshBaseBranchesList();
			RefreshBaseEventsList();
		}
	}

	private void OpenAffinity_Click(object sender, RoutedEventArgs e)
	{
		ProcessorAffinityWindow processorAffinityWindow = new ProcessorAffinityWindow(Server.Profile.ProfileName, Server.Profile.ProcessAffinity)
		{
			Owner = Window.GetWindow(this)
		};
		processorAffinityWindow.Closed += Window_Closed;
		bool? flag = processorAffinityWindow.ShowDialog();
		if (flag.HasValue && flag.Value)
		{
			Server.Profile.ProcessAffinity = processorAffinityWindow.AffinityValue;
		}
	}

	private void SupplyCratesGrids_SourceUpdated(object sender, DataTransferEventArgs e)
	{
		Settings.ConfigOverrideSupplyCrateItems.Update();
	}

	private void ExcludeItemIndicesOverrideGrids_SourceUpdated(object sender, DataTransferEventArgs e)
	{
		Settings.ExcludeItemIndices.Update();
	}

	private void CraftingOverrideGrids_SourceUpdated(object sender, DataTransferEventArgs e)
	{
		Settings.ConfigOverrideItemCraftingCosts.Update();
	}

	private void PreventTransferOverrideGrids_SourceUpdated(object sender, DataTransferEventArgs e)
	{
		Settings.PreventTransferForClassNames.Update();
	}

	private void NPCSpawnSettingsGrids_SourceUpdated(object sender, DataTransferEventArgs e)
	{
		Settings.NPCSpawnSettings.Update();
	}

	private void StackSizeOverrideGrids_SourceUpdated(object sender, DataTransferEventArgs e)
	{
		Settings.ConfigOverrideItemMaxQuantity.Update();
	}

	private void DinoCustomization_Reset(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DinoCustomization_ResetLabel"), _globalizer.GetResourceString("ServerSettings_DinoCustomization_ResetTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Settings.DinoSettings.Reset();
			RefreshBaseDinoList();
		}
	}

	private void DinoMod_OnFilter(object sender, FilterEventArgs e)
	{
		e.Accepted = FilterInDino(e.Item as DinoSettings);
	}

	private void FilterDino_Click(object sender, RoutedEventArgs e)
	{
		(DinoSettingsGrid.ItemsSource as ListCollectionView)?.Refresh();
	}

	private void PasteCustomDinos_Click(object sender, RoutedEventArgs e)
	{
		CustomConfigDataWindow customConfigDataWindow = new CustomConfigDataWindow();
		customConfigDataWindow.Owner = Window.GetWindow(this);
		customConfigDataWindow.Closed += Window_Closed;
		bool? flag = customConfigDataWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		IniFile iniFile = IniFileUtils.ReadString(customConfigDataWindow.ConfigData);
		Server.Profile.DinoSettings.RenderToModel();
		foreach (IniSection item in iniFile.Sections.Where((IniSection s) => s.SectionName != null && !SystemIniFile.IniSectionNames.ContainsValue(s.SectionName)))
		{
			AggregateIniValueList<DinoSpawn> dinoSpawnWeightMultipliers = new AggregateIniValueList<DinoSpawn>("DinoSpawnWeightMultipliers", null);
			dinoSpawnWeightMultipliers.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(dinoSpawnWeightMultipliers.IniCollectionKey + "=")
				select s);
			Server.Profile.DinoSpawnWeightMultipliers.AddRange(dinoSpawnWeightMultipliers);
			Server.Profile.DinoSpawnWeightMultipliers.IsEnabled |= dinoSpawnWeightMultipliers.IsEnabled;
			StringIniValueList preventDinoTameClassNames = new StringIniValueList("PreventDinoTameClassNames", null);
			preventDinoTameClassNames.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(preventDinoTameClassNames.IniCollectionKey + "=")
				select s);
			Server.Profile.PreventDinoTameClassNames.AddRange(preventDinoTameClassNames);
			Server.Profile.PreventDinoTameClassNames.IsEnabled |= preventDinoTameClassNames.IsEnabled;
			StringIniValueList preventBreedingForClassNames = new StringIniValueList("PreventBreedingForClassNames", null);
			preventBreedingForClassNames.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(preventBreedingForClassNames.IniCollectionKey + "=")
				select s);
			Server.Profile.PreventBreedingForClassNames.AddRange(preventBreedingForClassNames);
			Server.Profile.PreventBreedingForClassNames.IsEnabled |= preventBreedingForClassNames.IsEnabled;
			AggregateIniValueList<NPCReplacement> npcReplacements = new AggregateIniValueList<NPCReplacement>("NPCReplacements", null);
			npcReplacements.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(npcReplacements.IniCollectionKey + "=")
				select s);
			Server.Profile.NPCReplacements.AddRange(npcReplacements);
			Server.Profile.NPCReplacements.IsEnabled |= npcReplacements.IsEnabled;
			AggregateIniValueList<ClassMultiplier> tamedDinoClassDamageMultipliers = new AggregateIniValueList<ClassMultiplier>("TamedDinoClassDamageMultipliers", null);
			tamedDinoClassDamageMultipliers.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(tamedDinoClassDamageMultipliers.IniCollectionKey + "=")
				select s);
			Server.Profile.TamedDinoClassDamageMultipliers.AddRange(tamedDinoClassDamageMultipliers);
			Server.Profile.TamedDinoClassDamageMultipliers.IsEnabled |= tamedDinoClassDamageMultipliers.IsEnabled;
			AggregateIniValueList<ClassMultiplier> tamedDinoClassResistanceMultipliers = new AggregateIniValueList<ClassMultiplier>("TamedDinoClassResistanceMultipliers", null);
			tamedDinoClassResistanceMultipliers.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(tamedDinoClassResistanceMultipliers.IniCollectionKey + "=")
				select s);
			Server.Profile.TamedDinoClassResistanceMultipliers.AddRange(tamedDinoClassResistanceMultipliers);
			Server.Profile.TamedDinoClassResistanceMultipliers.IsEnabled |= tamedDinoClassResistanceMultipliers.IsEnabled;
			AggregateIniValueList<ClassMultiplier> dinoClassDamageMultipliers = new AggregateIniValueList<ClassMultiplier>("DinoClassDamageMultipliers", null);
			dinoClassDamageMultipliers.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(dinoClassDamageMultipliers.IniCollectionKey + "=")
				select s);
			Server.Profile.DinoClassDamageMultipliers.AddRange(dinoClassDamageMultipliers);
			Server.Profile.DinoClassDamageMultipliers.IsEnabled |= dinoClassDamageMultipliers.IsEnabled;
			AggregateIniValueList<ClassMultiplier> dinoClassResistanceMultipliers = new AggregateIniValueList<ClassMultiplier>("DinoClassResistanceMultipliers", null);
			dinoClassResistanceMultipliers.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(dinoClassResistanceMultipliers.IniCollectionKey + "=")
				select s);
			Server.Profile.DinoClassResistanceMultipliers.AddRange(dinoClassResistanceMultipliers);
			Server.Profile.DinoClassResistanceMultipliers.IsEnabled |= dinoClassResistanceMultipliers.IsEnabled;
		}
		Server.Profile.DinoSettings = new DinoSettingsList(Server.Profile.DinoSpawnWeightMultipliers, Server.Profile.PreventDinoTameClassNames, Server.Profile.PreventBreedingForClassNames, Server.Profile.NPCReplacements, Server.Profile.TamedDinoClassDamageMultipliers, Server.Profile.TamedDinoClassResistanceMultipliers, Server.Profile.DinoClassDamageMultipliers, Server.Profile.DinoClassResistanceMultipliers);
		Server.Profile.DinoSettings.RenderToView();
		RefreshBaseDinoList();
	}

	private void RemoveDinoSetting_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DinoCustomization_DinoRemoveRecordLabel"), _globalizer.GetResourceString("ServerSettings_DinoCustomization_DinoRemoveRecordTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			DinoSettings dinoSettings = (DinoSettings)((Button)e.Source).DataContext;
			if (!dinoSettings.KnownDino)
			{
				Settings.DinoSettings.Remove(dinoSettings);
				RefreshBaseDinoList();
			}
		}
	}

	private void SaveCustomDinos_Click(object sender, RoutedEventArgs e)
	{
		Settings.DinoSettings.RenderToModel();
		List<string> list = new List<string>();
		list.AddRange(Settings.DinoSpawnWeightMultipliers.ToIniValues());
		list.AddRange(Settings.PreventDinoTameClassNames.ToIniValues());
		list.AddRange(Settings.PreventBreedingForClassNames.ToIniValues());
		list.AddRange(Settings.NPCReplacements.ToIniValues());
		list.AddRange(Settings.DinoClassDamageMultipliers.ToIniValues());
		list.AddRange(Settings.DinoClassResistanceMultipliers.ToIniValues());
		list.AddRange(Settings.TamedDinoClassDamageMultipliers.ToIniValues());
		list.AddRange(Settings.TamedDinoClassResistanceMultipliers.ToIniValues());
		CommandLineWindow commandLineWindow = new CommandLineWindow(string.Join("\r\n", list));
		commandLineWindow.OutputTextWrapping = TextWrapping.NoWrap;
		commandLineWindow.Height = 500.0;
		commandLineWindow.Title = _globalizer.GetResourceString("ServerSettings_DinoCustomizations_SaveTitle");
		commandLineWindow.Owner = Window.GetWindow(this);
		commandLineWindow.ShowDialog();
	}

	private bool FilterInDino(DinoSettings dino)
	{
		if (dino == null)
		{
			return false;
		}
		if (SelectedModDino == "All" || dino.Mod == SelectedModDino)
		{
			if (!string.IsNullOrWhiteSpace(DinoFilterString))
			{
				return dino.DisplayName.ToLower().Contains(DinoFilterString.ToLower());
			}
			return true;
		}
		return false;
	}

	private void HarvestResourceItemAmountClassMultipliers_Reset(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_CustomHarvest_ResetLabel"), _globalizer.GetResourceString("ServerSettings_CustomHarvest_ResetTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Settings.HarvestResourceItemAmountClassMultipliers.Reset();
		}
	}

	private void PasteCustomResources_Click(object sender, RoutedEventArgs e)
	{
		CustomConfigDataWindow customConfigDataWindow = new CustomConfigDataWindow();
		customConfigDataWindow.Owner = Window.GetWindow(this);
		customConfigDataWindow.Closed += Window_Closed;
		bool? flag = customConfigDataWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		foreach (IniSection item in IniFileUtils.ReadString(customConfigDataWindow.ConfigData).Sections.Where((IniSection s) => s.SectionName != null && !SystemIniFile.IniSectionNames.ContainsValue(s.SectionName)))
		{
			AggregateIniValueList<ResourceClassMultiplier> harvestResourceItemAmountClassMultipliers = new AggregateIniValueList<ResourceClassMultiplier>("HarvestResourceItemAmountClassMultipliers", null);
			harvestResourceItemAmountClassMultipliers.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(harvestResourceItemAmountClassMultipliers.IniCollectionKey + "=")
				select s);
			Server.Profile.HarvestResourceItemAmountClassMultipliers.AddRange(harvestResourceItemAmountClassMultipliers);
			Server.Profile.HarvestResourceItemAmountClassMultipliers.IsEnabled |= harvestResourceItemAmountClassMultipliers.IsEnabled;
		}
	}

	private void RemoveHarvestResource_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_Harvest_HarvestRemoveRecordLabel"), _globalizer.GetResourceString("ServerSettings_Harvest_HarvestRemoveRecordTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			ResourceClassMultiplier resourceClassMultiplier = (ResourceClassMultiplier)((Button)e.Source).DataContext;
			if (!resourceClassMultiplier.KnownResource)
			{
				Settings.HarvestResourceItemAmountClassMultipliers.Remove(resourceClassMultiplier);
			}
		}
	}

	private void ResourceMod_OnFilter(object sender, FilterEventArgs e)
	{
		e.Accepted = FilterInResource(e.Item as ResourceClassMultiplier);
	}

	private void FilterResource_Click(object sender, RoutedEventArgs e)
	{
		(HarvestResourceItemAmountClassMultipliersListBox.ItemsSource as ListCollectionView)?.Refresh();
	}

	private void SaveCustomResources_Click(object sender, RoutedEventArgs e)
	{
		IEnumerable<string> values = Settings.HarvestResourceItemAmountClassMultipliers.ToIniValues();
		CommandLineWindow commandLineWindow = new CommandLineWindow(string.Join("\r\n", values));
		commandLineWindow.OutputTextWrapping = TextWrapping.NoWrap;
		commandLineWindow.Height = 500.0;
		commandLineWindow.Title = _globalizer.GetResourceString("ServerSettings_CustomResources_SaveTitle");
		commandLineWindow.Owner = Window.GetWindow(this);
		commandLineWindow.ShowDialog();
	}

	private bool FilterInResource(ResourceClassMultiplier resource)
	{
		if (resource == null)
		{
			return false;
		}
		if (SelectedModResource == "All" || resource.Mod == SelectedModResource)
		{
			if (!string.IsNullOrWhiteSpace(ResourceFilterString))
			{
				return resource.DisplayName.ToLower().Contains(ResourceFilterString.ToLower());
			}
			return true;
		}
		return false;
	}

	private void Engrams_Reset(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_EngramsOverride_ResetLabel"), _globalizer.GetResourceString("ServerSettings_EngramsOverride_ResetTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Settings.ResetEngramsSection();
		}
	}

	private void Engrams_SelectAll(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_EngramsOverride_SelectAllConfirmLabel"), _globalizer.GetResourceString("ServerSettings_EngramsOverride_SelectAllConfirmTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		foreach (EngramSettings engramSetting in Settings.EngramSettings)
		{
			if (FilterInEngram(engramSetting))
			{
				engramSetting.SaveEngramOverride = true;
			}
		}
	}

	private void Engrams_UnselectAll(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_EngramsOverride_UnselectAllConfirmLabel"), _globalizer.GetResourceString("ServerSettings_EngramsOverride_UnselectAllConfirmTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		foreach (EngramSettings engramSetting in Settings.EngramSettings)
		{
			if (FilterInEngram(engramSetting))
			{
				engramSetting.SaveEngramOverride = false;
			}
		}
	}

	private void EngramMod_OnFilter(object sender, FilterEventArgs e)
	{
		e.Accepted = FilterInEngram(e.Item as EngramSettings);
	}

	private async void ExportCustomEngrams_Click(object sender, RoutedEventArgs e)
	{
		CommonSaveFileDialog dialog = new CommonSaveFileDialog
		{
			Title = GlobalizedApplication.Instance.GetResourceString("ServerSettings_EngramsOverride_ExportDialogTitle"),
			DefaultExtension = GlobalizedApplication.Instance.GetResourceString("ServerSettings_EngramsOverride_ExportDefaultExtension")
		};
		dialog.Filters.Add(new CommonFileDialogFilter(GlobalizedApplication.Instance.GetResourceString("ServerSettings_EngramsOverride_ExportFilterLabel"), GlobalizedApplication.Instance.GetResourceString("ServerSettings_EngramsOverride_ExportFilterExtension")));
		if (dialog == null || dialog.ShowDialog(Window.GetWindow(this)) != CommonFileDialogResult.Ok)
		{
			return;
		}
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			Settings.EngramSettings.OnlyAllowSpecifiedEngrams = Settings.OnlyAllowSpecifiedEngrams;
			ServerManagerTool.Common.Utils.JsonUtils.SerializeToFile(new
			{
				OnlyAllowSpecifiedEngrams = Settings.EngramSettings.OnlyAllowSpecifiedEngrams,
				EngramSettings = Settings.EngramSettings.ToList()
			}, dialog.FileName);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, GlobalizedApplication.Instance.GetResourceString("ServerSettings_EngramsOverride_ExportErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private void FilterEngram_Click(object sender, RoutedEventArgs e)
	{
		(EngramsOverrideGrid.ItemsSource as ListCollectionView)?.Refresh();
	}

	private async void ImportCustomEngrams_Click(object sender, RoutedEventArgs e)
	{
		CommonOpenFileDialog dialog = new CommonOpenFileDialog
		{
			Title = GlobalizedApplication.Instance.GetResourceString("ServerSettings_EngramsOverride_ImportDialogTitle"),
			DefaultExtension = GlobalizedApplication.Instance.GetResourceString("ServerSettings_EngramsOverride_ImportDefaultExtension")
		};
		dialog.Filters.Add(new CommonFileDialogFilter(GlobalizedApplication.Instance.GetResourceString("ServerSettings_EngramsOverride_ImportFilterLabel"), GlobalizedApplication.Instance.GetResourceString("ServerSettings_EngramsOverride_ImportFilterExtension")));
		if (dialog == null || dialog.ShowDialog(Window.GetWindow(this)) != CommonFileDialogResult.Ok || MessageBox.Show(GlobalizedApplication.Instance.GetResourceString("ServerSettings_EngramsOverride_ImportConfirmationLabel"), GlobalizedApplication.Instance.GetResourceString("ServerSettings_EngramsOverride_ImportConfirmationTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			var anon = ServerManagerTool.Common.Utils.JsonUtils.DeserializeFromFile(dialog.FileName, new
			{
				OnlyAllowSpecifiedEngrams = false,
				EngramSettings = new List<EngramSettings>()
			});
			if (anon?.EngramSettings == null)
			{
				return;
			}
			Settings.OnlyAllowSpecifiedEngrams = anon.OnlyAllowSpecifiedEngrams;
			Settings.EngramSettings.OnlyAllowSpecifiedEngrams = anon.OnlyAllowSpecifiedEngrams;
			foreach (EngramSettings engramSetting in anon.EngramSettings.Where((EngramSettings engram) => !string.IsNullOrWhiteSpace(engram.EngramClassName)))
			{
				EngramSettings engramSettings = Settings.EngramSettings.FirstOrDefault((EngramSettings engram) => engram.EngramClassName.Equals(engramSetting.EngramClassName, StringComparison.OrdinalIgnoreCase));
				if (engramSettings == null)
				{
					Settings.EngramSettings.Add(engramSetting);
					continue;
				}
				engramSettings.Mod = engramSetting.Mod;
				engramSettings.IsTekgram = engramSetting.IsTekgram;
				engramSettings.EngramLevelRequirement = engramSetting.EngramLevelRequirement;
				engramSettings.EngramPointsCost = engramSetting.EngramPointsCost;
				engramSettings.EngramHidden = engramSetting.EngramHidden;
				engramSettings.RemoveEngramPreReq = engramSetting.RemoveEngramPreReq;
				engramSettings.EngramAutoUnlock = engramSetting.EngramAutoUnlock;
				engramSettings.LevelToAutoUnlock = engramSetting.LevelToAutoUnlock;
				engramSettings.SaveEngramOverride = engramSetting.SaveEngramOverride;
			}
			Settings.EngramSettings.RenderToModel();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, GlobalizedApplication.Instance.GetResourceString("ServerSettings_EngramsOverride_ImportErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private void PasteCustomEngrams_Click(object sender, RoutedEventArgs e)
	{
		CustomConfigDataWindow customConfigDataWindow = new CustomConfigDataWindow();
		customConfigDataWindow.Owner = Window.GetWindow(this);
		customConfigDataWindow.Closed += Window_Closed;
		bool? flag = customConfigDataWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		IniFile iniFile = IniFileUtils.ReadString(customConfigDataWindow.ConfigData);
		Server.Profile.EngramSettings.OnlyAllowSpecifiedEngrams = Server.Profile.OnlyAllowSpecifiedEngrams;
		Server.Profile.EngramSettings.RenderToModel();
		foreach (IniSection item in iniFile.Sections.Where((IniSection s) => s.SectionName != null && !SystemIniFile.IniSectionNames.ContainsValue(s.SectionName)))
		{
			EngramEntryList overrideNamedEngramEntries = new EngramEntryList("OverrideNamedEngramEntries");
			overrideNamedEngramEntries.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(overrideNamedEngramEntries.IniCollectionKey + "=")
				select s);
			Server.Profile.OverrideNamedEngramEntries.AddRange(overrideNamedEngramEntries);
			Server.Profile.OverrideNamedEngramEntries.IsEnabled |= overrideNamedEngramEntries.IsEnabled;
			EngramAutoUnlockList engramEntryAutoUnlocks = new EngramAutoUnlockList("EngramEntryAutoUnlocks");
			engramEntryAutoUnlocks.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(engramEntryAutoUnlocks.IniCollectionKey + "=")
				select s);
			Server.Profile.EngramEntryAutoUnlocks.AddRange(engramEntryAutoUnlocks);
			Server.Profile.EngramEntryAutoUnlocks.IsEnabled |= engramEntryAutoUnlocks.IsEnabled;
		}
		Server.Profile.EngramSettings = new EngramSettingsList(Server.Profile.OverrideNamedEngramEntries, Server.Profile.EngramEntryAutoUnlocks);
		Server.Profile.EngramSettings.OnlyAllowSpecifiedEngrams = Server.Profile.OnlyAllowSpecifiedEngrams;
		Server.Profile.EngramSettings.RenderToView();
	}

	private void RemoveEngramOverride_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_EngramsOverride_EngramsRemoveRecordLabel"), _globalizer.GetResourceString("ServerSettings_EngramsOverride_EngramsRemoveRecordTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			EngramSettings engramSettings = (EngramSettings)((Button)e.Source).DataContext;
			if (!engramSettings.KnownEngram)
			{
				Settings.EngramSettings.Remove(engramSettings);
			}
		}
	}

	private void SaveCustomEngrams_Click(object sender, RoutedEventArgs e)
	{
		Settings.EngramSettings.OnlyAllowSpecifiedEngrams = Settings.OnlyAllowSpecifiedEngrams;
		Settings.EngramSettings.RenderToModel();
		List<string> list = new List<string>();
		list.AddRange(Settings.OverrideNamedEngramEntries.ToIniValues());
		list.AddRange(Settings.EngramEntryAutoUnlocks.ToIniValues());
		CommandLineWindow commandLineWindow = new CommandLineWindow(string.Join("\r\n", list));
		commandLineWindow.OutputTextWrapping = TextWrapping.NoWrap;
		commandLineWindow.Height = 500.0;
		commandLineWindow.Title = _globalizer.GetResourceString("ServerSettings_CustomEngrams_SaveTitle");
		commandLineWindow.Owner = Window.GetWindow(this);
		commandLineWindow.ShowDialog();
	}

	private bool FilterInEngram(EngramSettings engram)
	{
		if (engram == null)
		{
			return false;
		}
		if ((SelectedModEngram == "All" || engram.Mod == SelectedModEngram) && (!Settings.OnlyAllowSpecifiedEngrams || !FilterOnlySelectedEngrams || engram.SaveEngramOverride))
		{
			if (!string.IsNullOrWhiteSpace(EngramFilterString))
			{
				return engram.DisplayName.ToLower().Contains(EngramFilterString.ToLower());
			}
			return true;
		}
		return false;
	}

	private void AddCraftingOverride_Click(object sender, RoutedEventArgs e)
	{
		Settings.ConfigOverrideItemCraftingCosts.Add(new CraftingOverride());
		Settings.ConfigOverrideItemCraftingCosts.Update();
	}

	private void AddCraftingOverrideResource_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedCraftingOverride == null)
		{
			MessageBox.Show(_globalizer.GetResourceString("ServerSettings_AddChildErrorLabel"), _globalizer.GetResourceString("ServerSettings_AddChildErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			return;
		}
		SelectedCraftingOverride.BaseCraftingResourceRequirements.Add(new CraftingResourceRequirement());
		Settings.ConfigOverrideItemCraftingCosts.Update();
	}

	private void ClearCraftingOverrides_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SelectedCraftingOverride = null;
			Settings.ConfigOverrideItemCraftingCosts.Clear();
			Settings.ConfigOverrideItemCraftingCosts.Update();
		}
	}

	private void ClearCraftingOverrideResources_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SelectedCraftingOverride?.BaseCraftingResourceRequirements.Clear();
			Settings.ConfigOverrideItemCraftingCosts.Update();
		}
	}

	private void PasteCraftingOverride_Click(object sender, RoutedEventArgs e)
	{
		CustomConfigDataWindow customConfigDataWindow = new CustomConfigDataWindow();
		customConfigDataWindow.Owner = Window.GetWindow(this);
		customConfigDataWindow.Closed += Window_Closed;
		bool? flag = customConfigDataWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		IniFile iniFile = IniFileUtils.ReadString(customConfigDataWindow.ConfigData.Replace(" ", ""));
		Server.Profile.ConfigOverrideItemCraftingCosts.RenderToModel();
		foreach (IniSection item in iniFile.Sections.Where((IniSection s) => s.SectionName != null && !SystemIniFile.IniSectionNames.ContainsValue(s.SectionName)))
		{
			AggregateIniValueList<CraftingOverride> configOverrideItemCraftingCosts = new AggregateIniValueList<CraftingOverride>("ConfigOverrideItemCraftingCosts", null);
			configOverrideItemCraftingCosts.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(configOverrideItemCraftingCosts.IniCollectionKey + "=")
				select s);
			Server.Profile.ConfigOverrideItemCraftingCosts.AddRange(configOverrideItemCraftingCosts);
			Server.Profile.ConfigOverrideItemCraftingCosts.IsEnabled |= configOverrideItemCraftingCosts.IsEnabled;
		}
		Server.Profile.ConfigOverrideItemCraftingCosts.RenderToView();
		RefreshBasePrimalItemList();
	}

	private void RemoveCraftingOverrideItem_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			CraftingOverride item = (CraftingOverride)((Button)e.Source).DataContext;
			Settings.ConfigOverrideItemCraftingCosts.Remove(item);
			Settings.ConfigOverrideItemCraftingCosts.Update();
		}
	}

	private void RemoveCraftingOverrideResource_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedCraftingOverride != null && MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			CraftingResourceRequirement item = (CraftingResourceRequirement)((Button)e.Source).DataContext;
			SelectedCraftingOverride.BaseCraftingResourceRequirements.Remove(item);
			Settings.ConfigOverrideItemCraftingCosts.Update();
		}
	}

	private void SaveCraftingOverride_Click(object sender, RoutedEventArgs e)
	{
		Settings.ConfigOverrideItemCraftingCosts.RenderToModel();
		List<string> list = new List<string>();
		list.AddRange(Settings.ConfigOverrideItemCraftingCosts.ToIniValues());
		CommandLineWindow commandLineWindow = new CommandLineWindow(string.Join("\r\n", list));
		commandLineWindow.OutputTextWrapping = TextWrapping.NoWrap;
		commandLineWindow.Height = 500.0;
		commandLineWindow.Title = _globalizer.GetResourceString("ServerSettings_CraftingOverrides_SaveTitle");
		commandLineWindow.Owner = Window.GetWindow(this);
		commandLineWindow.ShowDialog();
	}

	private void SaveCraftingOverrideItem_Click(object sender, RoutedEventArgs e)
	{
		CraftingOverride craftingOverride = (CraftingOverride)((Button)e.Source).DataContext;
		if (craftingOverride != null)
		{
			Settings.ConfigOverrideItemCraftingCosts.RenderToModel();
			CommandLineWindow commandLineWindow = new CommandLineWindow(Settings.ConfigOverrideItemCraftingCosts.IniCollectionKey + "=" + craftingOverride.ToINIValue());
			commandLineWindow.OutputTextWrapping = TextWrapping.Wrap;
			commandLineWindow.Height = 500.0;
			commandLineWindow.Title = _globalizer.GetResourceString("ServerSettings_CraftingOverrides_SaveTitle");
			commandLineWindow.Owner = Window.GetWindow(this);
			commandLineWindow.ShowDialog();
		}
	}

	private void AddCustomGameUserSettingItem_Click(object sender, RoutedEventArgs e)
	{
		SelectedCustomGameUserSetting?.Add(string.Empty, string.Empty);
	}

	private void AddCustomGameUserSettingSection_Click(object sender, RoutedEventArgs e)
	{
		Settings.CustomGameUserSettings.Add(string.Empty, new string[0]);
	}

	private void ClearCustomGameUserSettingItems_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SelectedCustomGameUserSetting?.Clear();
		}
	}

	private void ClearCustomGameUserSettingSections_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SelectedCustomGameUserSetting = null;
			Settings.CustomGameUserSettings.Clear();
		}
	}

	private void ImportCustomGameUserSettingSections_Click(object sender, RoutedEventArgs e)
	{
		CommonOpenFileDialog commonOpenFileDialog = new CommonOpenFileDialog();
		commonOpenFileDialog.EnsureFileExists = true;
		commonOpenFileDialog.Multiselect = false;
		commonOpenFileDialog.Title = _globalizer.GetResourceString("ServerSettings_LoadCustomConfig_Title");
		commonOpenFileDialog.Filters.Add(new CommonFileDialogFilter("Ini Files", "*.ini"));
		commonOpenFileDialog.InitialDirectory = Settings.InstallDirectory;
		if (commonOpenFileDialog.ShowDialog(Window.GetWindow(this)) != CommonFileDialogResult.Ok)
		{
			return;
		}
		try
		{
			foreach (IniSection item in IniFileUtils.ReadFromFile(commonOpenFileDialog.FileName).Sections.Where((IniSection s) => !string.IsNullOrWhiteSpace(s.SectionName) && !SystemIniFile.IniSectionNames.ContainsValue(s.SectionName)))
			{
				Settings.CustomGameUserSettings.Add(item.SectionName, item.KeysToStringEnumerable(), clearExisting: false);
			}
			MessageBox.Show(_globalizer.GetResourceString("ServerSettings_LoadCustomConfig_Label"), _globalizer.GetResourceString("ServerSettings_LoadCustomConfig_Title"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_LoadCustomConfig_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void PasteCustomGameUserSettingItems_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedCustomGameUserSetting == null)
		{
			return;
		}
		CustomConfigDataWindow customConfigDataWindow = new CustomConfigDataWindow();
		customConfigDataWindow.Owner = Window.GetWindow(this);
		customConfigDataWindow.Closed += Window_Closed;
		bool? flag = customConfigDataWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		IniFile iniFile = IniFileUtils.ReadString(customConfigDataWindow.ConfigData);
		IniSection iniSection = iniFile?.GetSection(SelectedCustomGameUserSetting.SectionName);
		if (iniSection == null)
		{
			iniSection = iniFile?.GetSection(string.Empty) ?? new IniSection();
		}
		foreach (IniKey key in iniSection.Keys)
		{
			if (!string.IsNullOrWhiteSpace(key.KeyName))
			{
				SelectedCustomGameUserSetting.Add(key.KeyName, key.KeyValue);
			}
		}
	}

	private void PasteCustomGameUserSettingSections_Click(object sender, RoutedEventArgs e)
	{
		CustomConfigDataWindow customConfigDataWindow = new CustomConfigDataWindow();
		customConfigDataWindow.Owner = Window.GetWindow(this);
		customConfigDataWindow.Closed += Window_Closed;
		bool? flag = customConfigDataWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		foreach (IniSection item in IniFileUtils.ReadString(customConfigDataWindow.ConfigData).Sections.Where((IniSection s) => !string.IsNullOrWhiteSpace(s.SectionName) && !SystemIniFile.IniSectionNames.ContainsValue(s.SectionName)))
		{
			Settings.CustomGameUserSettings.Add(item.SectionName, item.KeysToStringEnumerable(), clearExisting: false);
		}
	}

	private void ReloadCustomGameUserSettings_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ReloadLabel"), _globalizer.GetResourceString("ServerSettings_ReloadTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			List<Enum> list = new List<Enum>();
			foreach (object value in Enum.GetValues(typeof(ServerProfileCategory)))
			{
				if ((ServerProfileCategory)value != ServerProfileCategory.CustomGameUserSettings)
				{
					list.Add((ServerProfileCategory)value);
				}
			}
			ServerProfile sourceProfile = ServerProfile.LoadFromConfigFiles(Path.Combine(ServerProfile.GetProfileServerConfigDir(Settings), Config.Default.ServerGameUserSettingsConfigFile), null, list);
			Settings.SyncSettings(ServerProfileCategory.CustomGameUserSettings, sourceProfile);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_ReloadErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void RemoveCustomGameUserSettingItem_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes && SelectedCustomGameUserSetting != null)
		{
			CustomItem item = (CustomItem)((Button)e.Source).DataContext;
			SelectedCustomGameUserSetting.Remove(item);
		}
	}

	private void RemoveCustomGameUserSettingSection_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			CustomSection item = (CustomSection)((Button)e.Source).DataContext;
			Settings.CustomGameUserSettings.Remove(item);
		}
	}

	private void AddCustomGameSettingItem_Click(object sender, RoutedEventArgs e)
	{
		SelectedCustomGameSetting?.Add(string.Empty, string.Empty);
	}

	private void AddCustomGameSettingSection_Click(object sender, RoutedEventArgs e)
	{
		Settings.CustomGameSettings.Add(string.Empty, new string[0]);
	}

	private void ClearCustomGameSettingItems_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SelectedCustomGameSetting?.Clear();
		}
	}

	private void ClearCustomGameSettingSections_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SelectedCustomGameSetting = null;
			Settings.CustomGameSettings.Clear();
		}
	}

	private void ImportCustomGameSettingSections_Click(object sender, RoutedEventArgs e)
	{
		CommonOpenFileDialog commonOpenFileDialog = new CommonOpenFileDialog();
		commonOpenFileDialog.EnsureFileExists = true;
		commonOpenFileDialog.Multiselect = false;
		commonOpenFileDialog.Title = _globalizer.GetResourceString("ServerSettings_LoadCustomConfig_Title");
		commonOpenFileDialog.Filters.Add(new CommonFileDialogFilter("Ini Files", "*.ini"));
		commonOpenFileDialog.InitialDirectory = Settings.InstallDirectory;
		if (commonOpenFileDialog.ShowDialog(Window.GetWindow(this)) != CommonFileDialogResult.Ok)
		{
			return;
		}
		try
		{
			foreach (IniSection item in IniFileUtils.ReadFromFile(commonOpenFileDialog.FileName).Sections.Where((IniSection s) => !string.IsNullOrWhiteSpace(s.SectionName) && !SystemIniFile.IniSectionNames.ContainsValue(s.SectionName)))
			{
				Settings.CustomGameSettings.Add(item.SectionName, item.KeysToStringEnumerable(), clearExisting: false);
			}
			MessageBox.Show(_globalizer.GetResourceString("ServerSettings_LoadCustomConfig_Label"), _globalizer.GetResourceString("ServerSettings_LoadCustomConfig_Title"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_LoadCustomConfig_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void PasteCustomGameSettingItems_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedCustomGameSetting == null)
		{
			return;
		}
		CustomConfigDataWindow customConfigDataWindow = new CustomConfigDataWindow();
		customConfigDataWindow.Owner = Window.GetWindow(this);
		customConfigDataWindow.Closed += Window_Closed;
		bool? flag = customConfigDataWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		IniFile iniFile = IniFileUtils.ReadString(customConfigDataWindow.ConfigData);
		IniSection iniSection = iniFile?.GetSection(SelectedCustomGameSetting.SectionName);
		if (iniSection == null)
		{
			iniSection = iniFile?.GetSection(string.Empty) ?? new IniSection();
		}
		foreach (IniKey key in iniSection.Keys)
		{
			if (!string.IsNullOrWhiteSpace(key.KeyName))
			{
				SelectedCustomGameSetting.Add(key.KeyName, key.KeyValue);
			}
		}
	}

	private void PasteCustomGameSettingSections_Click(object sender, RoutedEventArgs e)
	{
		CustomConfigDataWindow customConfigDataWindow = new CustomConfigDataWindow();
		customConfigDataWindow.Owner = Window.GetWindow(this);
		customConfigDataWindow.Closed += Window_Closed;
		bool? flag = customConfigDataWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		foreach (IniSection item in IniFileUtils.ReadString(customConfigDataWindow.ConfigData).Sections.Where((IniSection s) => !string.IsNullOrWhiteSpace(s.SectionName) && !SystemIniFile.IniSectionNames.ContainsValue(s.SectionName)))
		{
			Settings.CustomGameSettings.Add(item.SectionName, item.KeysToStringEnumerable(), clearExisting: false);
		}
	}

	private void ReloadCustomGameSettings_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ReloadLabel"), _globalizer.GetResourceString("ServerSettings_ReloadTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			List<Enum> list = new List<Enum>();
			foreach (object value in Enum.GetValues(typeof(ServerProfileCategory)))
			{
				if ((ServerProfileCategory)value != ServerProfileCategory.CustomGameSettings)
				{
					list.Add((ServerProfileCategory)value);
				}
			}
			ServerProfile sourceProfile = ServerProfile.LoadFromConfigFiles(Path.Combine(ServerProfile.GetProfileServerConfigDir(Settings), Config.Default.ServerGameUserSettingsConfigFile), null, list);
			Settings.SyncSettings(ServerProfileCategory.CustomGameSettings, sourceProfile);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_ReloadErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void RemoveCustomGameSettingItem_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes && SelectedCustomGameSetting != null)
		{
			CustomItem item = (CustomItem)((Button)e.Source).DataContext;
			SelectedCustomGameSetting.Remove(item);
		}
	}

	private void RemoveCustomGameSettingSection_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			CustomSection item = (CustomSection)((Button)e.Source).DataContext;
			Settings.CustomGameSettings.Remove(item);
		}
	}

	private void AddCustomEngineSettingItem_Click(object sender, RoutedEventArgs e)
	{
		SelectedCustomEngineSetting?.Add(string.Empty, string.Empty);
	}

	private void AddCustomEngineSettingSection_Click(object sender, RoutedEventArgs e)
	{
		Settings.CustomEngineSettings.Add(string.Empty, new string[0]);
	}

	private void ClearCustomEngineSettingItems_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SelectedCustomEngineSetting?.Clear();
		}
	}

	private void ClearCustomEngineSettingSections_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SelectedCustomEngineSetting = null;
			Settings.CustomEngineSettings.Clear();
		}
	}

	private void ImportCustomEngineSettingSections_Click(object sender, RoutedEventArgs e)
	{
		CommonOpenFileDialog commonOpenFileDialog = new CommonOpenFileDialog();
		commonOpenFileDialog.EnsureFileExists = true;
		commonOpenFileDialog.Multiselect = false;
		commonOpenFileDialog.Title = _globalizer.GetResourceString("ServerSettings_LoadCustomConfig_Title");
		commonOpenFileDialog.Filters.Add(new CommonFileDialogFilter("Ini Files", "*.ini"));
		commonOpenFileDialog.InitialDirectory = Settings.InstallDirectory;
		if (commonOpenFileDialog.ShowDialog(Window.GetWindow(this)) != CommonFileDialogResult.Ok)
		{
			return;
		}
		try
		{
			foreach (IniSection item in IniFileUtils.ReadFromFile(commonOpenFileDialog.FileName).Sections.Where((IniSection s) => !string.IsNullOrWhiteSpace(s.SectionName) && !SystemIniFile.IniSectionNames.ContainsValue(s.SectionName)))
			{
				Settings.CustomEngineSettings.Add(item.SectionName, item.KeysToStringEnumerable(), clearExisting: false);
			}
			MessageBox.Show(_globalizer.GetResourceString("ServerSettings_LoadCustomConfig_Label"), _globalizer.GetResourceString("ServerSettings_LoadCustomConfig_Title"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_LoadCustomConfig_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void PasteCustomEngineSettingItems_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedCustomEngineSetting == null)
		{
			return;
		}
		CustomConfigDataWindow customConfigDataWindow = new CustomConfigDataWindow();
		customConfigDataWindow.Owner = Window.GetWindow(this);
		customConfigDataWindow.Closed += Window_Closed;
		bool? flag = customConfigDataWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		IniFile iniFile = IniFileUtils.ReadString(customConfigDataWindow.ConfigData);
		IniSection iniSection = iniFile?.GetSection(SelectedCustomEngineSetting.SectionName);
		if (iniSection == null)
		{
			iniSection = iniFile?.GetSection(string.Empty) ?? new IniSection();
		}
		foreach (IniKey key in iniSection.Keys)
		{
			if (!string.IsNullOrWhiteSpace(key.KeyName))
			{
				SelectedCustomEngineSetting.Add(key.KeyName, key.KeyValue);
			}
		}
	}

	private void PasteCustomEngineSettingSections_Click(object sender, RoutedEventArgs e)
	{
		CustomConfigDataWindow customConfigDataWindow = new CustomConfigDataWindow();
		customConfigDataWindow.Owner = Window.GetWindow(this);
		customConfigDataWindow.Closed += Window_Closed;
		bool? flag = customConfigDataWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		foreach (IniSection item in IniFileUtils.ReadString(customConfigDataWindow.ConfigData).Sections.Where((IniSection s) => !string.IsNullOrWhiteSpace(s.SectionName) && !SystemIniFile.IniSectionNames.ContainsValue(s.SectionName)))
		{
			Settings.CustomEngineSettings.Add(item.SectionName, item.KeysToStringEnumerable(), clearExisting: false);
		}
	}

	private void ReloadCustomEngineSettings_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ReloadLabel"), _globalizer.GetResourceString("ServerSettings_ReloadTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			List<Enum> list = new List<Enum>();
			foreach (object value in Enum.GetValues(typeof(ServerProfileCategory)))
			{
				if ((ServerProfileCategory)value != ServerProfileCategory.CustomEngineSettings)
				{
					list.Add((ServerProfileCategory)value);
				}
			}
			ServerProfile sourceProfile = ServerProfile.LoadFromConfigFiles(Path.Combine(ServerProfile.GetProfileServerConfigDir(Settings), Config.Default.ServerGameUserSettingsConfigFile), null, list);
			Settings.SyncSettings(ServerProfileCategory.CustomEngineSettings, sourceProfile);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ServerSettings_ReloadErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void RemoveCustomEngineSettingItem_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes && SelectedCustomEngineSetting != null)
		{
			CustomItem item = (CustomItem)((Button)e.Source).DataContext;
			SelectedCustomEngineSetting.Remove(item);
		}
	}

	private void RemoveCustomEngineSettingSection_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			CustomSection item = (CustomSection)((Button)e.Source).DataContext;
			Settings.CustomEngineSettings.Remove(item);
		}
	}

	private CommonFileDialog GetCustomLevelCommonFileDialog(ServerSettingsCustomLevelsAction action)
	{
		CommonFileDialog commonFileDialog = null;
		switch (action)
		{
		case ServerSettingsCustomLevelsAction.ExportPlayerLevels:
		case ServerSettingsCustomLevelsAction.ExportDinoLevels:
			commonFileDialog = new CommonSaveFileDialog();
			commonFileDialog.Title = GlobalizedApplication.Instance.GetResourceString("ServerSettings_CustomLevel_ExportDialogTitle");
			commonFileDialog.DefaultExtension = GlobalizedApplication.Instance.GetResourceString("ServerSettings_CustomLevel_ExportDefaultExtension");
			commonFileDialog.Filters.Add(new CommonFileDialogFilter(GlobalizedApplication.Instance.GetResourceString("ServerSettings_CustomLevel_ExportFilterLabel"), GlobalizedApplication.Instance.GetResourceString("ServerSettings_CustomLevel_ExportFilterExtension")));
			break;
		case ServerSettingsCustomLevelsAction.ImportPlayerLevels:
		case ServerSettingsCustomLevelsAction.ImportDinoLevels:
			commonFileDialog = new CommonOpenFileDialog();
			commonFileDialog.Title = GlobalizedApplication.Instance.GetResourceString("ServerSettings_CustomLevel_ImportDialogTitle");
			commonFileDialog.DefaultExtension = GlobalizedApplication.Instance.GetResourceString("ServerSettings_CustomLevel_ImportDefaultExtension");
			commonFileDialog.Filters.Add(new CommonFileDialogFilter(GlobalizedApplication.Instance.GetResourceString("ServerSettings_CustomLevel_ImportFilterLabel"), GlobalizedApplication.Instance.GetResourceString("ServerSettings_CustomLevel_ImportFilterExtension")));
			break;
		}
		return commonFileDialog;
	}

	private void AddDinoLevel_Click(object sender, RoutedEventArgs e)
	{
		Level afterLevel = (Level)((Button)e.Source).DataContext;
		Settings.DinoLevels.AddNewLevel(afterLevel, Config.Default.CustomLevelXPIncrease_Dino);
	}

	private void AddPlayerLevel_Click(object sender, RoutedEventArgs e)
	{
		Level afterLevel = (Level)((Button)e.Source).DataContext;
		Settings.PlayerLevels.AddNewLevel(afterLevel, Config.Default.CustomLevelXPIncrease_Player);
	}

	private void DinoLevels_Clear(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DinoLevels_ClearLabel"), _globalizer.GetResourceString("ServerSettings_DinoLevels_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Settings.ClearLevelProgression(LevelProgression.Dino);
		}
	}

	private void DinoLevels_Recalculate(object sender, RoutedEventArgs e)
	{
		Settings.DinoLevels.UpdateTotals();
		CustomDinoLevelsView.Items.Refresh();
	}

	private void DinoLevels_ResetOfficial(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DinoLevels_ResetLabel"), _globalizer.GetResourceString("ServerSettings_DinoLevels_ResetTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Settings.ResetLevelProgressionToOfficial(LevelProgression.Dino);
		}
	}

	private void MaxXPPlayer_Reset(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_PlayerMaxXP_ResetLabel"), _globalizer.GetResourceString("ServerSettings_PlayerMaxXP_ResetTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Settings.ResetOverrideMaxExperiencePointsPlayer();
		}
	}

	private void MaxXPDino_Reset(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DinoMaxXP_ResetLabel"), _globalizer.GetResourceString("ServerSettings_DinoMaxXP_ResetTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Settings.ResetOverrideMaxExperiencePointsDino();
		}
	}

	private void PlayerLevels_Clear(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_PlayerLevels_ClearLabel"), _globalizer.GetResourceString("ServerSettings_PlayerLevels_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Settings.ClearLevelProgression(LevelProgression.Player);
		}
	}

	private void PlayerLevels_Recalculate(object sender, RoutedEventArgs e)
	{
		Settings.PlayerLevels.UpdateTotals();
		CustomPlayerLevelsView.Items.Refresh();
	}

	private void PlayerLevels_ResetOfficial(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_PlayerLevels_ResetLabel"), _globalizer.GetResourceString("ServerSettings_PlayerLevels_ResetTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Settings.ResetLevelProgressionToOfficial(LevelProgression.Player);
		}
	}

	private void RemoveDinoLevel_Click(object sender, RoutedEventArgs e)
	{
		if (Settings.DinoLevels.Count == 1)
		{
			MessageBox.Show(_globalizer.GetResourceString("ServerSettings_CustomLevels_LastRemove_ErrorLabel"), _globalizer.GetResourceString("ServerSettings_CustomLevels_LastRemove_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			return;
		}
		Level level = (Level)((Button)e.Source).DataContext;
		Settings.DinoLevels.RemoveLevel(level);
	}

	private void RemovePlayerLevel_Click(object sender, RoutedEventArgs e)
	{
		if (Settings.PlayerLevels.Count == 1)
		{
			MessageBox.Show(_globalizer.GetResourceString("ServerSettings_CustomLevels_LastRemove_ErrorLabel"), _globalizer.GetResourceString("ServerSettings_CustomLevels_LastRemove_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			return;
		}
		Level level = (Level)((Button)e.Source).DataContext;
		Settings.PlayerLevels.RemoveLevel(level);
	}

	private void EnableLevelProgressions_SourceUpdated(object sender, DataTransferEventArgs e)
	{
		if (!Settings.EnableLevelProgressions)
		{
			Settings.EnableDinoLevelProgressions = false;
		}
	}

	private void AddAdminPlayer_Click(object sender, RoutedEventArgs e)
	{
		AddUserWindow addUserWindow = new AddUserWindow();
		addUserWindow.Owner = Window.GetWindow(this);
		addUserWindow.Closed += Window_Closed;
		bool? flag = addUserWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		try
		{
			Settings.DestroyServerFilesWatcher();
			string[] array = addUserWindow.Users.Split(new string[1] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
			PlayerUserList list = PlayerUserList.GetList(SteamUtils.GetSteamUserDetails(array.ToList()), array);
			Settings.ServerFilesAdmins.AddRange(list);
			Settings.SaveServerFileAdministrators();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Add Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Settings.SetupServerFilesWatcher();
		}
	}

	private void AddExclusivePlayer_Click(object sender, RoutedEventArgs e)
	{
		AddUserWindow addUserWindow = new AddUserWindow();
		addUserWindow.Owner = Window.GetWindow(this);
		addUserWindow.Closed += Window_Closed;
		bool? flag = addUserWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		try
		{
			Settings.DestroyServerFilesWatcher();
			string[] array = addUserWindow.Users.Split(new string[1] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
			PlayerUserList list = PlayerUserList.GetList(SteamUtils.GetSteamUserDetails(array.ToList()), array);
			Settings.ServerFilesExclusive.AddRange(list);
			Settings.SaveServerFileExclusive();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Add Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Settings.SetupServerFilesWatcher();
		}
	}

	private void AddWhitelistPlayer_Click(object sender, RoutedEventArgs e)
	{
		AddUserWindow addUserWindow = new AddUserWindow();
		addUserWindow.Owner = Window.GetWindow(this);
		addUserWindow.Closed += Window_Closed;
		bool? flag = addUserWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		try
		{
			Settings.DestroyServerFilesWatcher();
			string[] array = addUserWindow.Users.Split(new string[1] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
			PlayerUserList list = PlayerUserList.GetList(SteamUtils.GetSteamUserDetails(array.ToList()), array);
			Settings.ServerFilesWhitelisted.AddRange(list);
			Settings.SaveServerFileWhitelisted();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Add Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Settings.SetupServerFilesWatcher();
		}
	}

	private void ClearAdminPlayers_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			Settings.DestroyServerFilesWatcher();
			Settings.ServerFilesAdmins.Clear();
			Settings.SaveServerFileAdministrators();
		}
		finally
		{
			Settings.SetupServerFilesWatcher();
		}
	}

	private void ClearExclusivePlayers_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			Settings.DestroyServerFilesWatcher();
			Settings.ServerFilesExclusive.Clear();
			Settings.SaveServerFileExclusive();
		}
		finally
		{
			Settings.SetupServerFilesWatcher();
		}
	}

	private void ClearWhitelistPlayers_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			Settings.DestroyServerFilesWatcher();
			Settings.ServerFilesWhitelisted.Clear();
			Settings.SaveServerFileWhitelisted();
		}
		finally
		{
			Settings.SetupServerFilesWatcher();
		}
	}

	private async void ReloadAdminPlayers_Click(object sender, RoutedEventArgs e)
	{
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			Settings.LoadServerFiles(adminFile: true, exclusiveFile: false, whitelistFile: false);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Refresh Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private async void ReloadExclusivePlayers_Click(object sender, RoutedEventArgs e)
	{
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			Settings.LoadServerFiles(adminFile: false, exclusiveFile: true, whitelistFile: false);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Refresh Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private async void ReloadWhitelistPlayers_Click(object sender, RoutedEventArgs e)
	{
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			Settings.LoadServerFiles(adminFile: false, exclusiveFile: false, whitelistFile: true);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Refresh Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private void RemoveAdminPlayer_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			Settings.DestroyServerFilesWatcher();
			PlayerUserItem playerUserItem = (PlayerUserItem)((Button)e.Source).DataContext;
			Settings.ServerFilesAdmins.Remove(playerUserItem.PlayerId);
			Settings.SaveServerFileAdministrators();
		}
		finally
		{
			Settings.SetupServerFilesWatcher();
		}
	}

	private void RemoveExclusivePlayer_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			Settings.DestroyServerFilesWatcher();
			PlayerUserItem playerUserItem = (PlayerUserItem)((Button)e.Source).DataContext;
			Settings.ServerFilesExclusive.Remove(playerUserItem.PlayerId);
			Settings.SaveServerFileExclusive();
		}
		finally
		{
			Settings.SetupServerFilesWatcher();
		}
	}

	private void RemoveWhitelistPlayer_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			Settings.DestroyServerFilesWatcher();
			PlayerUserItem playerUserItem = (PlayerUserItem)((Button)e.Source).DataContext;
			Settings.ServerFilesWhitelisted.Remove(playerUserItem.PlayerId);
			Settings.SaveServerFileWhitelisted();
		}
		finally
		{
			Settings.SetupServerFilesWatcher();
		}
	}

	private void PastePGMSettings_Click(object sender, RoutedEventArgs e)
	{
		CustomConfigDataWindow customConfigDataWindow = new CustomConfigDataWindow();
		customConfigDataWindow.ConfigDataTextWrapping = TextWrapping.Wrap;
		customConfigDataWindow.Title = _globalizer.GetResourceString("ServerSettings_PGM_PasteSettingsTitle");
		customConfigDataWindow.Owner = Window.GetWindow(this);
		customConfigDataWindow.Closed += Window_Closed;
		bool? flag = customConfigDataWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value || MessageBox.Show(_globalizer.GetResourceString("ServerSettings_PGM_PasteSettingsConfirmLabel"), _globalizer.GetResourceString("ServerSettings_PGM_PasteSettingsConfirmTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		IniFile iniFile = IniFileUtils.ReadString(customConfigDataWindow.ConfigData);
		PropertyInfo property = Settings.GetType().GetProperty("PGM_Terrain");
		if (property == null)
		{
			return;
		}
		IniFileEntryAttribute iniFileEntryAttribute = property.GetCustomAttributes(typeof(IniFileEntryAttribute), inherit: false).OfType<IniFileEntryAttribute>().FirstOrDefault();
		string keyName = (string.IsNullOrWhiteSpace(iniFileEntryAttribute?.Key) ? property.Name : iniFileEntryAttribute.Key);
		foreach (IniSection item in iniFile.Sections.Where((IniSection s) => s.SectionName != null && !SystemIniFile.IniSectionNames.ContainsValue(s.SectionName)))
		{
			foreach (IniKey item2 in item.Keys.Where((IniKey s) => s.KeyName.Equals(keyName)))
			{
				Settings.PGM_Terrain.InitializeFromINIValue(item2.KeyValue);
			}
		}
	}

	private void SavePGMSettings_Click(object sender, RoutedEventArgs e)
	{
		PropertyInfo property = Settings.GetType().GetProperty("PGM_Terrain");
		if (!(property == null))
		{
			IniFileEntryAttribute iniFileEntryAttribute = property.GetCustomAttributes(typeof(IniFileEntryAttribute), inherit: false).OfType<IniFileEntryAttribute>().FirstOrDefault();
			CommandLineWindow commandLineWindow = new CommandLineWindow((string.IsNullOrWhiteSpace(iniFileEntryAttribute?.Key) ? property.Name : iniFileEntryAttribute.Key) + "=" + Settings.PGM_Terrain.ToINIValue());
			commandLineWindow.OutputTextWrapping = TextWrapping.Wrap;
			commandLineWindow.Height = 500.0;
			commandLineWindow.Title = _globalizer.GetResourceString("ServerSettings_PGM_SaveSettingsTitle");
			commandLineWindow.Owner = Window.GetWindow(this);
			commandLineWindow.ShowDialog();
		}
	}

	private void RandomPGMSettings_Click(object sender, RoutedEventArgs e)
	{
		Settings.RandomizePGMSettings();
	}

	private void AddNPCSpawn_Click(object sender, RoutedEventArgs e)
	{
		Settings.NPCSpawnSettings.Add(new NPCSpawnSettings());
		Settings.NPCSpawnSettings.Update();
	}

	private void AddNPCSpawnEntry_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedNPCSpawnSetting == null)
		{
			MessageBox.Show(_globalizer.GetResourceString("ServerSettings_AddChildErrorLabel"), _globalizer.GetResourceString("ServerSettings_AddChildErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			return;
		}
		SelectedNPCSpawnSetting.NPCSpawnEntrySettings.Add(new NPCSpawnEntrySettings());
		Settings.NPCSpawnSettings.Update();
	}

	private void ClearNPCSpawn_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SelectedNPCSpawnSetting = null;
			Settings.NPCSpawnSettings.Clear();
			Settings.NPCSpawnSettings.Update();
		}
	}

	private void ClearNPCSpawnEntry_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SelectedNPCSpawnSetting?.NPCSpawnEntrySettings.Clear();
			Settings.NPCSpawnSettings.Update();
		}
	}

	private void PasteNPCSpawn_Click(object sender, RoutedEventArgs e)
	{
		CustomConfigDataWindow customConfigDataWindow = new CustomConfigDataWindow();
		customConfigDataWindow.Owner = Window.GetWindow(this);
		customConfigDataWindow.Closed += Window_Closed;
		bool? flag = customConfigDataWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		IniFile iniFile = IniFileUtils.ReadString(customConfigDataWindow.ConfigData.Replace(" ", ""));
		Server.Profile.NPCSpawnSettings.RenderToModel();
		foreach (IniSection item in iniFile.Sections.Where((IniSection s) => s.SectionName != null && !SystemIniFile.IniSectionNames.ContainsValue(s.SectionName)))
		{
			NPCSpawnContainerList<NPCSpawnContainer> configAddNPCSpawnEntriesContainer = new NPCSpawnContainerList<NPCSpawnContainer>("ConfigAddNPCSpawnEntriesContainer", NPCSpawnContainerType.Add);
			configAddNPCSpawnEntriesContainer.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(configAddNPCSpawnEntriesContainer.IniCollectionKey + "=")
				select s);
			Server.Profile.ConfigAddNPCSpawnEntriesContainer.AddRange(configAddNPCSpawnEntriesContainer);
			Server.Profile.ConfigAddNPCSpawnEntriesContainer.IsEnabled |= configAddNPCSpawnEntriesContainer.IsEnabled;
			NPCSpawnContainerList<NPCSpawnContainer> configSubtractNPCSpawnEntriesContainer = new NPCSpawnContainerList<NPCSpawnContainer>("ConfigSubtractNPCSpawnEntriesContainer", NPCSpawnContainerType.Subtract);
			configSubtractNPCSpawnEntriesContainer.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(configSubtractNPCSpawnEntriesContainer.IniCollectionKey + "=")
				select s);
			Server.Profile.ConfigSubtractNPCSpawnEntriesContainer.AddRange(configSubtractNPCSpawnEntriesContainer);
			Server.Profile.ConfigSubtractNPCSpawnEntriesContainer.IsEnabled |= configSubtractNPCSpawnEntriesContainer.IsEnabled;
			NPCSpawnContainerList<NPCSpawnContainer> configOverrideNPCSpawnEntriesContainer = new NPCSpawnContainerList<NPCSpawnContainer>("ConfigOverrideNPCSpawnEntriesContainer", NPCSpawnContainerType.Override);
			configOverrideNPCSpawnEntriesContainer.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(configOverrideNPCSpawnEntriesContainer.IniCollectionKey + "=")
				select s);
			Server.Profile.ConfigOverrideNPCSpawnEntriesContainer.AddRange(configOverrideNPCSpawnEntriesContainer);
			Server.Profile.ConfigOverrideNPCSpawnEntriesContainer.IsEnabled |= configOverrideNPCSpawnEntriesContainer.IsEnabled;
		}
		Server.Profile.NPCSpawnSettings = new NPCSpawnSettingsList(Server.Profile.ConfigAddNPCSpawnEntriesContainer, Server.Profile.ConfigSubtractNPCSpawnEntriesContainer, Server.Profile.ConfigOverrideNPCSpawnEntriesContainer);
		Server.Profile.NPCSpawnSettings.RenderToView();
		RefreshBaseMapSpawnerList();
		RefreshBaseDinoList();
	}

	private void RemoveNPCSpawn_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			NPCSpawnSettings item = (NPCSpawnSettings)((Button)e.Source).DataContext;
			Settings.NPCSpawnSettings.Remove(item);
			Settings.NPCSpawnSettings.Update();
		}
	}

	private void RemoveNPCSpawnEntry_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedNPCSpawnSetting != null && MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			NPCSpawnEntrySettings item = (NPCSpawnEntrySettings)((Button)e.Source).DataContext;
			SelectedNPCSpawnSetting.NPCSpawnEntrySettings.Remove(item);
			Settings.NPCSpawnSettings.Update();
		}
	}

	private void SaveNPCSpawns_Click(object sender, RoutedEventArgs e)
	{
		Settings.NPCSpawnSettings.RenderToModel();
		List<string> list = new List<string>();
		list.AddRange(Settings.ConfigAddNPCSpawnEntriesContainer.ToIniValues());
		list.AddRange(Settings.ConfigSubtractNPCSpawnEntriesContainer.ToIniValues());
		list.AddRange(Settings.ConfigOverrideNPCSpawnEntriesContainer.ToIniValues());
		CommandLineWindow commandLineWindow = new CommandLineWindow(string.Join("\r\n", list));
		commandLineWindow.OutputTextWrapping = TextWrapping.NoWrap;
		commandLineWindow.Height = 500.0;
		commandLineWindow.Title = _globalizer.GetResourceString("ServerSettings_MapSpawnerOverrides_SaveTitle");
		commandLineWindow.Owner = Window.GetWindow(this);
		commandLineWindow.ShowDialog();
	}

	private void SaveNPCSpawn_Click(object sender, RoutedEventArgs e)
	{
		NPCSpawnSettings item = (NPCSpawnSettings)((Button)e.Source).DataContext;
		if (item == null)
		{
			return;
		}
		Settings.NPCSpawnSettings.RenderToModel();
		string text = null;
		switch (item.ContainerType)
		{
		default:
			return;
		case NPCSpawnContainerType.Add:
			text = Settings.ConfigAddNPCSpawnEntriesContainer.IniCollectionKey + "=" + Settings.ConfigAddNPCSpawnEntriesContainer.FirstOrDefault((NPCSpawnContainer i) => i.UniqueId == item.UniqueId)?.ToIniValue(Settings.ConfigAddNPCSpawnEntriesContainer.ContainerType);
			break;
		case NPCSpawnContainerType.Subtract:
			text = Settings.ConfigSubtractNPCSpawnEntriesContainer.IniCollectionKey + "=" + Settings.ConfigSubtractNPCSpawnEntriesContainer.FirstOrDefault((NPCSpawnContainer i) => i.UniqueId == item.UniqueId)?.ToIniValue(Settings.ConfigSubtractNPCSpawnEntriesContainer.ContainerType);
			break;
		case NPCSpawnContainerType.Override:
			text = Settings.ConfigOverrideNPCSpawnEntriesContainer.IniCollectionKey + "=" + Settings.ConfigOverrideNPCSpawnEntriesContainer.FirstOrDefault((NPCSpawnContainer i) => i.UniqueId == item.UniqueId)?.ToIniValue(Settings.ConfigOverrideNPCSpawnEntriesContainer.ContainerType);
			break;
		}
		CommandLineWindow commandLineWindow = new CommandLineWindow(text);
		commandLineWindow.OutputTextWrapping = TextWrapping.Wrap;
		commandLineWindow.Height = 500.0;
		commandLineWindow.Title = _globalizer.GetResourceString("ServerSettings_MapSpawnerOverrides_SaveTitle");
		commandLineWindow.Owner = Window.GetWindow(this);
		commandLineWindow.ShowDialog();
	}

	private void AddSupplyCrate_Click(object sender, RoutedEventArgs e)
	{
		Settings.ConfigOverrideSupplyCrateItems.Add(new SupplyCrateOverride());
		Settings.ConfigOverrideSupplyCrateItems.Update();
	}

	private void AddSupplyCrateItemSet_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedSupplyCrateOverride == null)
		{
			MessageBox.Show(_globalizer.GetResourceString("ServerSettings_AddChildErrorLabel"), _globalizer.GetResourceString("ServerSettings_AddChildErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			return;
		}
		SelectedSupplyCrateOverride.ItemSets.Add(new SupplyCrateItemSet());
		Settings.ConfigOverrideSupplyCrateItems.Update();
	}

	private void AddSupplyCrateItemSetEntry_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedSupplyCrateItemSet == null)
		{
			MessageBox.Show(_globalizer.GetResourceString("ServerSettings_AddChildErrorLabel"), _globalizer.GetResourceString("ServerSettings_AddChildErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			return;
		}
		SelectedSupplyCrateItemSet.ItemEntries.Add(new SupplyCrateItemSetEntry());
		Settings.ConfigOverrideSupplyCrateItems.Update();
	}

	private void AddSupplyCrateItem_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedSupplyCrateItemSetEntry == null)
		{
			MessageBox.Show(_globalizer.GetResourceString("ServerSettings_AddChildErrorLabel"), _globalizer.GetResourceString("ServerSettings_AddChildErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
			return;
		}
		SelectedSupplyCrateItemSetEntry.Items.Add(new SupplyCrateItemEntrySettings());
		Settings.ConfigOverrideSupplyCrateItems.Update();
	}

	private void ClearSupplyCrates_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SelectedSupplyCrateItemSetEntry = null;
			SelectedSupplyCrateItemSet = null;
			SelectedSupplyCrateOverride = null;
			Settings.ConfigOverrideSupplyCrateItems.Clear();
			Settings.ConfigOverrideSupplyCrateItems.Update();
		}
	}

	private void ClearSupplyCrateItemSets_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SelectedSupplyCrateItemSetEntry = null;
			SelectedSupplyCrateItemSet = null;
			SelectedSupplyCrateOverride?.ItemSets.Clear();
			Settings.ConfigOverrideSupplyCrateItems.Update();
		}
	}

	private void ClearSupplyCrateItemSetEntries_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SelectedSupplyCrateItemSetEntry = null;
			SelectedSupplyCrateItemSet?.ItemEntries.Clear();
			Settings.ConfigOverrideSupplyCrateItems.Update();
		}
	}

	private void ClearSupplyCrateItems_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SelectedSupplyCrateItemSetEntry?.Items.Clear();
			Settings.ConfigOverrideSupplyCrateItems.Update();
		}
	}

	private void PasteSupplyCrate_Click(object sender, RoutedEventArgs e)
	{
		CustomConfigDataWindow customConfigDataWindow = new CustomConfigDataWindow();
		customConfigDataWindow.Owner = Window.GetWindow(this);
		customConfigDataWindow.Closed += Window_Closed;
		bool? flag = customConfigDataWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		IniFile iniFile = IniFileUtils.ReadString(customConfigDataWindow.ConfigData.Replace(" ", ""));
		Server.Profile.ConfigOverrideSupplyCrateItems.RenderToModel();
		foreach (IniSection item in iniFile.Sections.Where((IniSection s) => s.SectionName != null && !SystemIniFile.IniSectionNames.ContainsValue(s.SectionName)))
		{
			SupplyCrateOverrideList configOverrideSupplyCrateItems = new SupplyCrateOverrideList("ConfigOverrideSupplyCrateItems");
			configOverrideSupplyCrateItems.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(configOverrideSupplyCrateItems.IniCollectionKey + "=")
				select s);
			Server.Profile.ConfigOverrideSupplyCrateItems.AddRange(configOverrideSupplyCrateItems);
			Server.Profile.ConfigOverrideSupplyCrateItems.IsEnabled |= configOverrideSupplyCrateItems.IsEnabled;
		}
		IEnumerable<string> enumerable = Server.Profile.ConfigOverrideSupplyCrateItems.RenderToView();
		RefreshBaseSupplyCrateList();
		RefreshBasePrimalItemList();
		if (enumerable.Any())
		{
			CommandLineWindow commandLineWindow = new CommandLineWindow("The following errors have been found:\r\n\r\n" + string.Join("\r\n", enumerable));
			commandLineWindow.OutputTextWrapping = TextWrapping.NoWrap;
			commandLineWindow.Height = 500.0;
			commandLineWindow.Title = "Import Errors";
			commandLineWindow.Owner = Window.GetWindow(this);
			commandLineWindow.ShowDialog();
		}
	}

	private void RemoveSupplyCrate_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SupplyCrateOverride item = (SupplyCrateOverride)((Button)e.Source).DataContext;
			Settings.ConfigOverrideSupplyCrateItems.Remove(item);
			Settings.ConfigOverrideSupplyCrateItems.Update();
		}
	}

	private void RemoveSupplyCrateItemSet_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedSupplyCrateOverride != null && MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SupplyCrateItemSet item = (SupplyCrateItemSet)((Button)e.Source).DataContext;
			SelectedSupplyCrateOverride.ItemSets.Remove(item);
			Settings.ConfigOverrideSupplyCrateItems.Update();
		}
	}

	private void RemoveSupplyCrateItemSetEntry_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedSupplyCrateItemSet != null && MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SupplyCrateItemSetEntry item = (SupplyCrateItemSetEntry)((Button)e.Source).DataContext;
			SelectedSupplyCrateItemSet.ItemEntries.Remove(item);
			Settings.ConfigOverrideSupplyCrateItems.Update();
		}
	}

	private void RemoveSupplyCrateItem_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedSupplyCrateItemSetEntry != null && MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SupplyCrateItemEntrySettings item = (SupplyCrateItemEntrySettings)((Button)e.Source).DataContext;
			SelectedSupplyCrateItemSetEntry.Items.Remove(item);
			Settings.ConfigOverrideSupplyCrateItems.Update();
		}
	}

	private void SaveSupplyCrates_Click(object sender, RoutedEventArgs e)
	{
		Settings.ConfigOverrideSupplyCrateItems.RenderToModel();
		List<string> list = new List<string>();
		list.AddRange(Settings.ConfigOverrideSupplyCrateItems.ToIniValues());
		CommandLineWindow commandLineWindow = new CommandLineWindow(string.Join("\r\n", list));
		commandLineWindow.OutputTextWrapping = TextWrapping.NoWrap;
		commandLineWindow.Height = 500.0;
		commandLineWindow.Title = _globalizer.GetResourceString("ServerSettings_SupplyCrate_SaveTitle");
		commandLineWindow.Owner = Window.GetWindow(this);
		commandLineWindow.ShowDialog();
	}

	private void SaveSupplyCrate_Click(object sender, RoutedEventArgs e)
	{
		SupplyCrateOverride supplyCrateOverride = (SupplyCrateOverride)((Button)e.Source).DataContext;
		if (supplyCrateOverride != null)
		{
			Settings.ConfigOverrideSupplyCrateItems.RenderToModel();
			CommandLineWindow commandLineWindow = new CommandLineWindow(Settings.ConfigOverrideSupplyCrateItems.IniCollectionKey + "=" + supplyCrateOverride.ToINIValue());
			commandLineWindow.OutputTextWrapping = TextWrapping.Wrap;
			commandLineWindow.Height = 500.0;
			commandLineWindow.Title = _globalizer.GetResourceString("ServerSettings_SupplyCrate_SaveTitle");
			commandLineWindow.Owner = Window.GetWindow(this);
			commandLineWindow.ShowDialog();
		}
	}

	private void AddExcludeItemIndicesOverride_Click(object sender, RoutedEventArgs e)
	{
		Settings.ExcludeItemIndices.Add(new ExcludeItemIndicesOverride());
		Settings.ExcludeItemIndices.Update();
	}

	private void ClearExcludeItemIndicesOverrides_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Settings.ExcludeItemIndices.Clear();
			Settings.ExcludeItemIndices.Update();
		}
	}

	private void PasteExcludeItemIndicesOverride_Click(object sender, RoutedEventArgs e)
	{
		CustomConfigDataWindow customConfigDataWindow = new CustomConfigDataWindow();
		customConfigDataWindow.Owner = Window.GetWindow(this);
		customConfigDataWindow.Closed += Window_Closed;
		bool? flag = customConfigDataWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		IniFile iniFile = IniFileUtils.ReadString(customConfigDataWindow.ConfigData.Replace(" ", ""));
		Server.Profile.ExcludeItemIndices.RenderToModel();
		foreach (IniSection item in iniFile.Sections.Where((IniSection s) => s.SectionName != null && !SystemIniFile.IniSectionNames.ContainsValue(s.SectionName)))
		{
			AggregateIniValueList<ExcludeItemIndicesOverride> excludeItemIndices = new AggregateIniValueList<ExcludeItemIndicesOverride>("ExcludeItemIndices", null);
			excludeItemIndices.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(excludeItemIndices.IniCollectionKey + "=")
				select s);
			Server.Profile.ExcludeItemIndices.AddRange(excludeItemIndices);
			Server.Profile.ExcludeItemIndices.IsEnabled |= excludeItemIndices.IsEnabled;
		}
		IEnumerable<string> enumerable = Server.Profile.ExcludeItemIndices.RenderToView();
		RefreshBaseDinoList();
		if (enumerable.Any())
		{
			CommandLineWindow commandLineWindow = new CommandLineWindow("The following errors have been found:\r\n\r\n" + string.Join("\r\n", enumerable));
			commandLineWindow.OutputTextWrapping = TextWrapping.NoWrap;
			commandLineWindow.Height = 500.0;
			commandLineWindow.Title = "Import Errors";
			commandLineWindow.Owner = Window.GetWindow(this);
			commandLineWindow.ShowDialog();
		}
	}

	private void RemoveExcludeItemIndicesOverrideItem_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			ExcludeItemIndicesOverride item = (ExcludeItemIndicesOverride)((Button)e.Source).DataContext;
			Settings.ExcludeItemIndices.Remove(item);
			Settings.ExcludeItemIndices.Update();
		}
	}

	private void SaveExcludeItemIndicesOverride_Click(object sender, RoutedEventArgs e)
	{
		Settings.ExcludeItemIndices.RenderToModel();
		List<string> list = new List<string>();
		list.AddRange(Settings.ExcludeItemIndices.ToIniValues());
		CommandLineWindow commandLineWindow = new CommandLineWindow(string.Join("\r\n", list));
		commandLineWindow.OutputTextWrapping = TextWrapping.NoWrap;
		commandLineWindow.Height = 500.0;
		commandLineWindow.Title = _globalizer.GetResourceString("ServerSettings_ExcludeItemIndicesOverrides_SaveTitle");
		commandLineWindow.Owner = Window.GetWindow(this);
		commandLineWindow.ShowDialog();
	}

	private void SaveExcludeItemIndicesOverrideItem_Click(object sender, RoutedEventArgs e)
	{
		ExcludeItemIndicesOverride excludeItemIndicesOverride = (ExcludeItemIndicesOverride)((Button)e.Source).DataContext;
		if (excludeItemIndicesOverride != null)
		{
			Settings.ExcludeItemIndices.RenderToModel();
			CommandLineWindow commandLineWindow = new CommandLineWindow(Settings.ExcludeItemIndices.IniCollectionKey + "=" + excludeItemIndicesOverride.ToINIValue());
			commandLineWindow.OutputTextWrapping = TextWrapping.Wrap;
			commandLineWindow.Height = 500.0;
			commandLineWindow.Title = _globalizer.GetResourceString("ServerSettings_ExcludeItemIndicesOverrides_SaveTitle");
			commandLineWindow.Owner = Window.GetWindow(this);
			commandLineWindow.ShowDialog();
		}
	}

	private void AddStackSizeOverride_Click(object sender, RoutedEventArgs e)
	{
		Settings.ConfigOverrideItemMaxQuantity.Add(new StackSizeOverride());
		Settings.ConfigOverrideItemMaxQuantity.Update();
	}

	private void ClearStackSizeOverrides_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Settings.ConfigOverrideItemMaxQuantity.Clear();
			Settings.ConfigOverrideItemMaxQuantity.Update();
		}
	}

	private void PasteStackSizeOverride_Click(object sender, RoutedEventArgs e)
	{
		CustomConfigDataWindow customConfigDataWindow = new CustomConfigDataWindow();
		customConfigDataWindow.Owner = Window.GetWindow(this);
		customConfigDataWindow.Closed += Window_Closed;
		bool? flag = customConfigDataWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		IniFile iniFile = IniFileUtils.ReadString(customConfigDataWindow.ConfigData.Replace(" ", ""));
		Server.Profile.ConfigOverrideItemMaxQuantity.RenderToModel();
		foreach (IniSection item in iniFile.Sections.Where((IniSection s) => s.SectionName != null && !SystemIniFile.IniSectionNames.ContainsValue(s.SectionName)))
		{
			AggregateIniValueList<StackSizeOverride> configOverrideItemMaxQuantity = new AggregateIniValueList<StackSizeOverride>("ConfigOverrideItemMaxQuantity", null);
			configOverrideItemMaxQuantity.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(configOverrideItemMaxQuantity.IniCollectionKey + "=")
				select s);
			Server.Profile.ConfigOverrideItemMaxQuantity.AddRange(configOverrideItemMaxQuantity);
			Server.Profile.ConfigOverrideItemMaxQuantity.IsEnabled |= configOverrideItemMaxQuantity.IsEnabled;
		}
		IEnumerable<string> enumerable = Server.Profile.ConfigOverrideItemMaxQuantity.RenderToView();
		RefreshBasePrimalItemList();
		if (enumerable.Any())
		{
			CommandLineWindow commandLineWindow = new CommandLineWindow("The following errors have been found:\r\n\r\n" + string.Join("\r\n", enumerable));
			commandLineWindow.OutputTextWrapping = TextWrapping.NoWrap;
			commandLineWindow.Height = 500.0;
			commandLineWindow.Title = "Import Errors";
			commandLineWindow.Owner = Window.GetWindow(this);
			commandLineWindow.ShowDialog();
		}
	}

	private void RemoveStackSizeOverrideItem_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			StackSizeOverride item = (StackSizeOverride)((Button)e.Source).DataContext;
			Settings.ConfigOverrideItemMaxQuantity.Remove(item);
			Settings.ConfigOverrideItemMaxQuantity.Update();
		}
	}

	private void SaveStackSizeOverride_Click(object sender, RoutedEventArgs e)
	{
		Settings.ConfigOverrideItemMaxQuantity.RenderToModel();
		List<string> list = new List<string>();
		list.AddRange(Settings.ConfigOverrideItemMaxQuantity.ToIniValues());
		CommandLineWindow commandLineWindow = new CommandLineWindow(string.Join("\r\n", list));
		commandLineWindow.OutputTextWrapping = TextWrapping.NoWrap;
		commandLineWindow.Height = 500.0;
		commandLineWindow.Title = _globalizer.GetResourceString("ServerSettings_StackSizeOverrides_SaveTitle");
		commandLineWindow.Owner = Window.GetWindow(this);
		commandLineWindow.ShowDialog();
	}

	private void SaveStackSizeOverrideItem_Click(object sender, RoutedEventArgs e)
	{
		StackSizeOverride stackSizeOverride = (StackSizeOverride)((Button)e.Source).DataContext;
		if (stackSizeOverride != null)
		{
			Settings.ConfigOverrideItemMaxQuantity.RenderToModel();
			CommandLineWindow commandLineWindow = new CommandLineWindow(Settings.ConfigOverrideItemMaxQuantity.IniCollectionKey + "=" + stackSizeOverride.ToINIValue());
			commandLineWindow.OutputTextWrapping = TextWrapping.Wrap;
			commandLineWindow.Height = 500.0;
			commandLineWindow.Title = _globalizer.GetResourceString("ServerSettings_StackSizeOverrides_SaveTitle");
			commandLineWindow.Owner = Window.GetWindow(this);
			commandLineWindow.ShowDialog();
		}
	}

	private void AddPreventTransferOverride_Click(object sender, RoutedEventArgs e)
	{
		Settings.PreventTransferForClassNames.Add(new PreventTransferOverride());
		Settings.PreventTransferForClassNames.Update();
	}

	private void ClearPreventTransferOverrides_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_ClearLabel"), _globalizer.GetResourceString("ServerSettings_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			Settings.PreventTransferForClassNames.Clear();
			Settings.PreventTransferForClassNames.Update();
		}
	}

	private void PastePreventTransferOverride_Click(object sender, RoutedEventArgs e)
	{
		CustomConfigDataWindow customConfigDataWindow = new CustomConfigDataWindow();
		customConfigDataWindow.Owner = Window.GetWindow(this);
		customConfigDataWindow.Closed += Window_Closed;
		bool? flag = customConfigDataWindow.ShowDialog();
		if (!flag.HasValue || !flag.Value)
		{
			return;
		}
		IniFile iniFile = IniFileUtils.ReadString(customConfigDataWindow.ConfigData.Replace(" ", ""));
		Server.Profile.PreventTransferForClassNames.RenderToModel();
		foreach (IniSection item in iniFile.Sections.Where((IniSection s) => s.SectionName != null && !SystemIniFile.IniSectionNames.ContainsValue(s.SectionName)))
		{
			AggregateIniValueList<PreventTransferOverride> preventTransferForClassNames = new AggregateIniValueList<PreventTransferOverride>("PreventTransferForClassNames", null);
			preventTransferForClassNames.FromIniValues(from s in item.KeysToStringEnumerable()
				where s.StartsWith(preventTransferForClassNames.IniCollectionKey + "=")
				select s);
			Server.Profile.PreventTransferForClassNames.AddRange(preventTransferForClassNames);
			Server.Profile.PreventTransferForClassNames.IsEnabled |= preventTransferForClassNames.IsEnabled;
		}
		IEnumerable<string> enumerable = Server.Profile.PreventTransferForClassNames.RenderToView();
		RefreshBaseDinoList();
		if (enumerable.Any())
		{
			CommandLineWindow commandLineWindow = new CommandLineWindow("The following errors have been found:\r\n\r\n" + string.Join("\r\n", enumerable));
			commandLineWindow.OutputTextWrapping = TextWrapping.NoWrap;
			commandLineWindow.Height = 500.0;
			commandLineWindow.Title = "Import Errors";
			commandLineWindow.Owner = Window.GetWindow(this);
			commandLineWindow.ShowDialog();
		}
	}

	private void RemovePreventTransferOverrideItem_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("ServerSettings_DeleteLabel"), _globalizer.GetResourceString("ServerSettings_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			PreventTransferOverride item = (PreventTransferOverride)((Button)e.Source).DataContext;
			Settings.PreventTransferForClassNames.Remove(item);
			Settings.PreventTransferForClassNames.Update();
		}
	}

	private void SavePreventTransferOverride_Click(object sender, RoutedEventArgs e)
	{
		Settings.PreventTransferForClassNames.RenderToModel();
		List<string> list = new List<string>();
		list.AddRange(Settings.PreventTransferForClassNames.ToIniValues());
		CommandLineWindow commandLineWindow = new CommandLineWindow(string.Join("\r\n", list));
		commandLineWindow.OutputTextWrapping = TextWrapping.NoWrap;
		commandLineWindow.Height = 500.0;
		commandLineWindow.Title = _globalizer.GetResourceString("ServerSettings_PreventTransferOverrides_SaveTitle");
		commandLineWindow.Owner = Window.GetWindow(this);
		commandLineWindow.ShowDialog();
	}

	private void SavePreventTransferOverrideItem_Click(object sender, RoutedEventArgs e)
	{
		PreventTransferOverride preventTransferOverride = (PreventTransferOverride)((Button)e.Source).DataContext;
		if (preventTransferOverride != null)
		{
			Settings.PreventTransferForClassNames.RenderToModel();
			CommandLineWindow commandLineWindow = new CommandLineWindow(Settings.PreventTransferForClassNames.IniCollectionKey + "=" + preventTransferOverride.ToINIValue());
			commandLineWindow.OutputTextWrapping = TextWrapping.Wrap;
			commandLineWindow.Height = 500.0;
			commandLineWindow.Title = _globalizer.GetResourceString("ServerSettings_PreventTransferOverrides_SaveTitle");
			commandLineWindow.Owner = Window.GetWindow(this);
			commandLineWindow.ShowDialog();
		}
	}

	public void CloseControl()
	{
		GameData.GameDataLoaded -= GameData_GameDataLoaded;
		GlobalizedApplication.Instance.GlobalizationManager.ResourceDictionaryChangedEvent -= ResourceDictionaryChangedEvent;
	}

	public void RefreshCultureList()
	{
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		string[] array = new string[24]
		{
			"ca", "cs", "da", "de", "en", "es", "eu", "fi", "fr", "hu",
			"it", "ja", "ka", "ko", "nl", "pl", "pt_BR", "ru", "sv", "th",
			"tr", "zh", "zh-Hans-CN", "zh-TW"
		};
		foreach (string text in array)
		{
			comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
			{
				DisplayMember = text,
				ValueMember = text
			});
		}
		Culture = comboBoxItemList;
		CultureComboBox.SelectedValue = Settings.Culture;
	}

	public void RefreshBaseDinoModList()
	{
		string selectedModDino = SelectedModDino;
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		string text = "All";
		string resourceString = _globalizer.GetResourceString("Mod_" + text);
		comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem(text, resourceString));
		foreach (string item in from d in GameData.GetDinoSpawns()
			group d by d.Mod into g
			orderby g.Key
			select g.Key)
		{
			if (!string.IsNullOrWhiteSpace(item))
			{
				string text2 = _globalizer.GetResourceString("Mod_" + item);
				if (string.IsNullOrWhiteSpace(text2))
				{
					text2 = item;
				}
				comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem(item, text2));
			}
		}
		text = "Unknown";
		resourceString = _globalizer.GetResourceString("Mod_" + text);
		comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem(text, resourceString));
		BaseDinoModList = comboBoxItemList;
		ModDinoComboBox.SelectedValue = selectedModDino;
	}

	public void RefreshBaseEngramModList()
	{
		string selectedModEngram = SelectedModEngram;
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		string text = "All";
		string resourceString = _globalizer.GetResourceString("Mod_" + text);
		comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem(text, resourceString));
		foreach (string item in from d in GameData.GetEngrams()
			group d by d.Mod into g
			orderby g.Key
			select g.Key)
		{
			if (!string.IsNullOrWhiteSpace(item))
			{
				string text2 = _globalizer.GetResourceString("Mod_" + item);
				if (string.IsNullOrWhiteSpace(text2))
				{
					text2 = item;
				}
				comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem(item, text2));
			}
		}
		text = "Unknown";
		resourceString = _globalizer.GetResourceString("Mod_" + text);
		comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem(text, resourceString));
		BaseEngramModList = comboBoxItemList;
		ModEngramComboBox.SelectedValue = selectedModEngram;
	}

	public void RefreshBaseResourceModList()
	{
		string selectedModResource = SelectedModResource;
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		string text = "All";
		string resourceString = _globalizer.GetResourceString("Mod_" + text);
		comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem(text, resourceString));
		foreach (string item in from d in GameData.GetResourceMultipliers()
			group d by d.Mod into g
			orderby g.Key
			select g.Key)
		{
			if (!string.IsNullOrWhiteSpace(item))
			{
				string text2 = _globalizer.GetResourceString("Mod_" + item);
				if (string.IsNullOrWhiteSpace(text2))
				{
					text2 = item;
				}
				comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem(item, text2));
			}
		}
		text = "Unknown";
		resourceString = _globalizer.GetResourceString("Mod_" + text);
		comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem(text, resourceString));
		BaseResourceModList = comboBoxItemList;
		ModResourceComboBox.SelectedValue = selectedModResource;
	}

	public void RefreshBaseDinoList()
	{
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		foreach (DinoSpawn dinoSpawn in GameData.GetDinoSpawns())
		{
			if (!string.IsNullOrWhiteSpace(dinoSpawn.ClassName))
			{
				comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
				{
					DisplayMember = (string.IsNullOrWhiteSpace(dinoSpawn.Mod) ? (dinoSpawn.DisplayName ?? "") : ("(" + dinoSpawn.DisplayMod + ") " + dinoSpawn.DisplayName)),
					ValueMember = dinoSpawn.ClassName
				});
			}
		}
		comboBoxItemList.Sort((ServerManagerTool.Common.Model.ComboBoxItem i) => i.GroupMember + "||" + i.DisplayMember);
		foreach (DinoSettings dinoSetting in Settings.DinoSettings)
		{
			if (!string.IsNullOrWhiteSpace(dinoSetting.ReplacementClass) && !comboBoxItemList.Any((ServerManagerTool.Common.Model.ComboBoxItem s) => s.ValueMember.Equals(dinoSetting.ReplacementClass)))
			{
				comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
				{
					DisplayMember = dinoSetting.ReplacementClass,
					ValueMember = dinoSetting.ReplacementClass
				});
			}
		}
		foreach (NPCSpawnSettings nPCSpawnSetting in Settings.NPCSpawnSettings)
		{
			foreach (NPCSpawnEntrySettings spawnEntry in nPCSpawnSetting.NPCSpawnEntrySettings)
			{
				if (!string.IsNullOrWhiteSpace(spawnEntry.NPCClassString) && !comboBoxItemList.Any((ServerManagerTool.Common.Model.ComboBoxItem s) => s.ValueMember.Equals(spawnEntry.NPCClassString)))
				{
					comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
					{
						DisplayMember = spawnEntry.NPCClassString,
						ValueMember = spawnEntry.NPCClassString
					});
				}
			}
		}
		foreach (PreventTransferOverride preventTransfer in Settings.PreventTransferForClassNames)
		{
			if (!string.IsNullOrWhiteSpace(preventTransfer.DinoClassString) && !comboBoxItemList.Any((ServerManagerTool.Common.Model.ComboBoxItem s) => s.ValueMember.Equals(preventTransfer.DinoClassString)))
			{
				comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
				{
					DisplayMember = preventTransfer.DinoClassString,
					ValueMember = preventTransfer.DinoClassString
				});
			}
		}
		try
		{
			DinoSettingsGrid.BeginInit();
			NPCSpawnEntrySettingsGrid.BeginInit();
			PreventTransferOverrideGrid.BeginInit();
			BaseDinoList = comboBoxItemList;
		}
		finally
		{
			DinoSettingsGrid.EndInit();
			NPCSpawnEntrySettingsGrid.EndInit();
			PreventTransferOverrideGrid.EndInit();
		}
	}

	public void RefreshBaseMapSpawnerList()
	{
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		foreach (MapSpawner mapSpawner in GameData.GetMapSpawners())
		{
			comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
			{
				DisplayMember = (string.IsNullOrWhiteSpace(mapSpawner.Mod) ? (mapSpawner.DisplayName ?? "") : ("(" + mapSpawner.DisplayMod + ") " + mapSpawner.DisplayName)),
				ValueMember = mapSpawner.ClassName
			});
		}
		comboBoxItemList.Sort((ServerManagerTool.Common.Model.ComboBoxItem i) => i.GroupMember + "||" + i.DisplayMember);
		foreach (NPCSpawnSettings spawnSetting in Settings.NPCSpawnSettings)
		{
			if (!string.IsNullOrWhiteSpace(spawnSetting.NPCSpawnEntriesContainerClassString) && !comboBoxItemList.Any((ServerManagerTool.Common.Model.ComboBoxItem s) => s.ValueMember.Equals(spawnSetting.NPCSpawnEntriesContainerClassString)))
			{
				comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
				{
					DisplayMember = spawnSetting.NPCSpawnEntriesContainerClassString,
					ValueMember = spawnSetting.NPCSpawnEntriesContainerClassString
				});
			}
		}
		try
		{
			NPCSpawnSettingsGrid.BeginInit();
			BaseMapSpawnerList = comboBoxItemList;
		}
		finally
		{
			NPCSpawnSettingsGrid.EndInit();
		}
	}

	public void RefreshBasePrimalItemList()
	{
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		foreach (PrimalItem item in GameData.GetItems())
		{
			comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
			{
				DisplayMember = (string.IsNullOrWhiteSpace(item.Mod) ? (item.DisplayName ?? "") : ("(" + item.DisplayMod + ") " + item.DisplayName)),
				ValueMember = item.ClassName
			});
		}
		comboBoxItemList.Sort((ServerManagerTool.Common.Model.ComboBoxItem i) => i.GroupMember + "||" + i.DisplayMember);
		foreach (CraftingOverride craftingItem in Settings.ConfigOverrideItemCraftingCosts)
		{
			if (string.IsNullOrWhiteSpace(craftingItem.ItemClassString))
			{
				continue;
			}
			if (!comboBoxItemList.Any((ServerManagerTool.Common.Model.ComboBoxItem s) => s.ValueMember.Equals(craftingItem.ItemClassString)))
			{
				comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
				{
					DisplayMember = craftingItem.ItemClassString,
					ValueMember = craftingItem.ItemClassString
				});
			}
			foreach (CraftingResourceRequirement craftingResource in craftingItem.BaseCraftingResourceRequirements)
			{
				if (!string.IsNullOrWhiteSpace(craftingResource.ResourceItemTypeString) && !comboBoxItemList.Any((ServerManagerTool.Common.Model.ComboBoxItem s) => s.ValueMember.Equals(craftingResource.ResourceItemTypeString)))
				{
					comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
					{
						DisplayMember = craftingResource.ResourceItemTypeString,
						ValueMember = craftingResource.ResourceItemTypeString
					});
				}
			}
		}
		foreach (SupplyCrateOverride configOverrideSupplyCrateItem in Settings.ConfigOverrideSupplyCrateItems)
		{
			foreach (SupplyCrateItemSet itemSet in configOverrideSupplyCrateItem.ItemSets)
			{
				foreach (SupplyCrateItemSetEntry itemEntry in itemSet.ItemEntries)
				{
					foreach (SupplyCrateItemEntrySettings itemClass in itemEntry.Items)
					{
						if (!string.IsNullOrWhiteSpace(itemClass.ItemClassString) && !comboBoxItemList.Any((ServerManagerTool.Common.Model.ComboBoxItem s) => s.ValueMember.Equals(itemClass.ItemClassString)))
						{
							comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
							{
								DisplayMember = itemClass.ItemClassString,
								ValueMember = itemClass.ItemClassString
							});
						}
					}
				}
			}
		}
		foreach (StackSizeOverride stackSize in Settings.ConfigOverrideItemMaxQuantity)
		{
			if (!string.IsNullOrWhiteSpace(stackSize.ItemClassString) && !comboBoxItemList.Any((ServerManagerTool.Common.Model.ComboBoxItem s) => s.ValueMember.Equals(stackSize.ItemClassString)))
			{
				comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
				{
					DisplayMember = stackSize.ItemClassString,
					ValueMember = stackSize.ItemClassString
				});
			}
		}
		try
		{
			CraftingOverrideItemGrid.BeginInit();
			CraftingOverrideResourceGrid.BeginInit();
			SupplyCrateItemsGrid.BeginInit();
			StackSizeOverrideGrid.BeginInit();
			BasePrimalItemList = comboBoxItemList;
		}
		finally
		{
			CraftingOverrideItemGrid.EndInit();
			CraftingOverrideResourceGrid.EndInit();
			SupplyCrateItemsGrid.EndInit();
			StackSizeOverrideGrid.EndInit();
		}
	}

	public void RefreshBaseSupplyCrateList()
	{
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		foreach (SupplyCrate supplyCrate2 in GameData.GetSupplyCrates())
		{
			comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
			{
				DisplayMember = (string.IsNullOrWhiteSpace(supplyCrate2.Mod) ? (supplyCrate2.DisplayName ?? "") : ("(" + supplyCrate2.DisplayMod + ") " + supplyCrate2.DisplayName)),
				ValueMember = supplyCrate2.ClassName
			});
		}
		comboBoxItemList.Sort((ServerManagerTool.Common.Model.ComboBoxItem i) => i.GroupMember + "||" + i.DisplayMember);
		foreach (SupplyCrateOverride supplyCrate in Settings.ConfigOverrideSupplyCrateItems)
		{
			if (!comboBoxItemList.Any((ServerManagerTool.Common.Model.ComboBoxItem s) => s.ValueMember.Equals(supplyCrate.SupplyCrateClassString)) && !string.IsNullOrWhiteSpace(supplyCrate.SupplyCrateClassString))
			{
				comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
				{
					DisplayMember = supplyCrate.SupplyCrateClassString,
					ValueMember = supplyCrate.SupplyCrateClassString
				});
			}
		}
		try
		{
			SupplyCratesGrid.BeginInit();
			BaseSupplyCrateList = comboBoxItemList;
		}
		finally
		{
			SupplyCratesGrid.EndInit();
		}
	}

	public void RefreshBaseGameMapsList()
	{
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		if (Settings.SOTF_Enabled)
		{
			foreach (ServerManagerTool.Common.Model.ComboBoxItem item in GameData.GetGameMapsSotF())
			{
				item.DisplayMember = GameData.FriendlyMapSotFNameForClass(item.ValueMember);
				comboBoxItemList.Add(item);
			}
		}
		else
		{
			foreach (ServerManagerTool.Common.Model.ComboBoxItem gameMap in GameData.GetGameMaps())
			{
				gameMap.DisplayMember = GameData.FriendlyMapNameForClass(gameMap.ValueMember);
				comboBoxItemList.Add(gameMap);
			}
		}
		if (!string.IsNullOrWhiteSpace(Settings.ServerMap) && !comboBoxItemList.Any((ServerManagerTool.Common.Model.ComboBoxItem m) => m.ValueMember.Equals(Settings.ServerMap)))
		{
			comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
			{
				DisplayMember = (Settings.SOTF_Enabled ? GameData.FriendlyMapSotFNameForClass(Settings.ServerMap) : GameData.FriendlyMapNameForClass(Settings.ServerMap)),
				ValueMember = Settings.ServerMap
			});
		}
		BaseGameMaps = comboBoxItemList;
		GameMapComboBox.SelectedValue = Settings.ServerMap;
	}

	public void RefreshBaseTotalConversionsList()
	{
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		if (Settings.SOTF_Enabled)
		{
			foreach (ServerManagerTool.Common.Model.ComboBoxItem item in GameData.GetTotalConversionsSotF())
			{
				item.DisplayMember = GameData.FriendlyTotalConversionSotFNameForClass(item.ValueMember);
				comboBoxItemList.Add(item);
			}
		}
		else
		{
			foreach (ServerManagerTool.Common.Model.ComboBoxItem totalConversion in GameData.GetTotalConversions())
			{
				totalConversion.DisplayMember = GameData.FriendlyTotalConversionNameForClass(totalConversion.ValueMember);
				comboBoxItemList.Add(totalConversion);
			}
		}
		if (!string.IsNullOrWhiteSpace(Settings.TotalConversionModId) && !comboBoxItemList.Any((ServerManagerTool.Common.Model.ComboBoxItem m) => m.ValueMember.Equals(Settings.TotalConversionModId)))
		{
			comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
			{
				DisplayMember = (Settings.SOTF_Enabled ? GameData.FriendlyTotalConversionSotFNameForClass(Settings.TotalConversionModId) : GameData.FriendlyTotalConversionNameForClass(Settings.TotalConversionModId)),
				ValueMember = Settings.TotalConversionModId
			});
		}
		BaseTotalConversions = comboBoxItemList;
		TotalConversionComboBox.SelectedValue = Settings.TotalConversionModId;
	}

	public void RefreshBaseBranchesList()
	{
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		if (Settings.SOTF_Enabled)
		{
			foreach (ServerManagerTool.Common.Model.ComboBoxItem item in GameData.GetBranchesSotF())
			{
				item.DisplayMember = GameData.FriendlyBranchSotFName(string.IsNullOrWhiteSpace(item.ValueMember) ? Config.Default.DefaultServerBranchName : item.ValueMember);
				comboBoxItemList.Add(item);
			}
		}
		else
		{
			foreach (ServerManagerTool.Common.Model.ComboBoxItem branch in GameData.GetBranches())
			{
				branch.DisplayMember = GameData.FriendlyBranchName(string.IsNullOrWhiteSpace(branch.ValueMember) ? Config.Default.DefaultServerBranchName : branch.ValueMember);
				comboBoxItemList.Add(branch);
			}
		}
		if (!string.IsNullOrWhiteSpace(Settings.BranchName) && !comboBoxItemList.Any((ServerManagerTool.Common.Model.ComboBoxItem m) => m.ValueMember.Equals(Settings.BranchName)))
		{
			comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
			{
				DisplayMember = (Settings.SOTF_Enabled ? GameData.FriendlyBranchSotFName(Settings.BranchName) : GameData.FriendlyBranchName(Settings.BranchName)),
				ValueMember = Settings.BranchName
			});
		}
		BaseBranches = comboBoxItemList;
		BranchComboBox.SelectedValue = Settings.BranchName;
	}

	public void RefreshBaseEventsList()
	{
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		if (Settings.SOTF_Enabled)
		{
			foreach (ServerManagerTool.Common.Model.ComboBoxItem item in GameData.GetEventsSotF())
			{
				item.DisplayMember = GameData.FriendlyEventSotFName(string.IsNullOrWhiteSpace(item.ValueMember) ? string.Empty : item.ValueMember);
				comboBoxItemList.Add(item);
			}
		}
		else
		{
			foreach (ServerManagerTool.Common.Model.ComboBoxItem @event in GameData.GetEvents())
			{
				@event.DisplayMember = GameData.FriendlyEventName(string.IsNullOrWhiteSpace(@event.ValueMember) ? string.Empty : @event.ValueMember);
				comboBoxItemList.Add(@event);
			}
		}
		if (!string.IsNullOrWhiteSpace(Settings.EventName) && !comboBoxItemList.Any((ServerManagerTool.Common.Model.ComboBoxItem m) => m.ValueMember.Equals(Settings.EventName)))
		{
			comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem
			{
				DisplayMember = (Settings.SOTF_Enabled ? GameData.FriendlyEventSotFName(Settings.EventName) : GameData.FriendlyEventName(Settings.EventName)),
				ValueMember = Settings.EventName
			});
		}
		BaseEvents = comboBoxItemList;
		EventComboBox.SelectedValue = Settings.EventName;
	}

	public void RefreshProcessPrioritiesList()
	{
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		string[] processPriorityList = ProcessUtils.GetProcessPriorityList();
		foreach (string text in processPriorityList)
		{
			comboBoxItemList.Add(new ServerManagerTool.Common.Model.ComboBoxItem(text, _globalizer.GetResourceString("Priority_" + text)));
		}
		string processPriority = Settings.ProcessPriority;
		ProcessPriorities = comboBoxItemList;
		ProcessPriorityComboBox.SelectedValue = processPriority;
	}

	public void RefreshCustomLevelProgressionsInformation()
	{
		string resourceString = _globalizer.GetResourceString("ServerSettings_CustomLevelProgressions_InformationLabel");
		CustomLevelProgressionsInformation = resourceString.Replace("{levels}", GameData.LevelsPlayerAdditional.ToString());
	}

	private void ReinitializeNetworkAdapters()
	{
		List<NetworkAdapterEntry> availableIPV4NetworkAdapters = NetworkUtils.GetAvailableIPV4NetworkAdapters();
		availableIPV4NetworkAdapters.RemoveAll((NetworkAdapterEntry a) => a.IPAddress.StartsWith("169.254."));
		availableIPV4NetworkAdapters.Insert(0, new NetworkAdapterEntry(string.Empty, _globalizer.GetResourceString("ServerSettings_LocalIPGameChooseLabel")));
		string serverIP = Settings.ServerIP;
		NetworkInterfaces = availableIPV4NetworkAdapters;
		Settings.ServerIP = serverIP;
		if (!string.IsNullOrWhiteSpace(Settings.ServerIP) && availableIPV4NetworkAdapters.FirstOrDefault((NetworkAdapterEntry a) => string.Equals(a.IPAddress, Settings.ServerIP, StringComparison.OrdinalIgnoreCase)) == null)
		{
			MessageBox.Show(string.Format(_globalizer.GetResourceString("ServerSettings_LocalIP_ErrorLabel"), Settings.ServerIP), _globalizer.GetResourceString("ServerSettings_LocalIP_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	public bool SelectControl(Control control)
	{
		if (control == null || control.Visibility != Visibility.Visible)
		{
			return false;
		}
		bool focused = false;
		Application.Current.Dispatcher.Invoke(delegate
		{
			Window.GetWindow(this)?.Activate();
			UnselectControl();
			Expander expander = WindowUtils.TryFindParent<Expander>(control);
			if (expander != null)
			{
				expander.IsExpanded = true;
			}
			FindSettingItem lastFoundSetting = new FindSettingItem
			{
				FoundControl = control,
				BackgroundBrush = control.Background
			};
			control.Background = (Brush)FindResource("FoundSetting");
			control.BringIntoView();
			if (control is AnnotatedSlider)
			{
				focused = ((AnnotatedSlider)control).Focus();
			}
			else if (control is AnnotatedCheckBoxAndFloatSlider)
			{
				focused = ((AnnotatedCheckBoxAndFloatSlider)control).Focus();
			}
			else if (control is AnnotatedCheckBoxAndIntegerSlider)
			{
				focused = ((AnnotatedCheckBoxAndIntegerSlider)control).Focus();
			}
			else if (control is AnnotatedCheckBoxAndLongSlider)
			{
				focused = ((AnnotatedCheckBoxAndLongSlider)control).Focus();
			}
			else if (control is CheckBoxAndTextBlock)
			{
				focused = ((CheckBoxAndTextBlock)control).Focus();
			}
			else
			{
				focused = control.Focus();
			}
			_lastFoundSetting = lastFoundSetting;
		});
		return true;
	}

	public void UnselectControl()
	{
		if (_lastFoundSetting != null)
		{
			_lastFoundSetting.FoundControl.Background = _lastFoundSetting.BackgroundBrush;
			_lastFoundSetting = null;
		}
	}

	private async Task<bool> UpdateServer(bool establishLock, bool updateServer, bool updateMods, bool closeProgressWindow)
	{
		if (_upgradeCancellationSource != null)
		{
			return false;
		}
		ProgressWindow window = null;
		Mutex mutex = null;
		bool createdNew = !establishLock;
		try
		{
			if (establishLock)
			{
				mutex = new Mutex(initiallyOwned: true, ServerApp.GetMutexName(Server.Profile.InstallDirectory), out createdNew);
			}
			if (createdNew)
			{
				_upgradeCancellationSource = new CancellationTokenSource();
				window = new ProgressWindow(string.Format(_globalizer.GetResourceString("Progress_UpgradeServer_WindowTitle"), Server.Profile.ProfileName));
				window.Owner = Window.GetWindow(this);
				window.Closed += Window_Closed;
				window.Show();
				await Task.Delay(1000);
				BranchSnapshot branch = BranchSnapshot.Create(Server.Profile);
				return await Server.UpgradeAsync(_upgradeCancellationSource.Token, updateServer, branch, validate: true, updateMods, delegate(int p, string m, bool n)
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

	public void UpdateLastStartedDetails(bool updateProfile)
	{
		if (updateProfile)
		{
			Settings.LastStarted = DateTime.Now;
			Settings.SaveProfile();
		}
		string text = ((Settings == null || Settings.LastStarted == DateTime.MinValue) ? string.Empty : $"{Settings.LastStarted:G}");
		ProfileLastStarted = _globalizer.GetResourceString("ServerSettings_LastStartedLabel") + " " + text;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/usercontrols/serversettingscontrol.xaml", UriKind.Relative);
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
			SettingsControl = (ServerSettingsControl)target;
			break;
		case 2:
			((CollectionViewSource)target).Filter += DinoMod_OnFilter;
			break;
		case 3:
			((CollectionViewSource)target).Filter += EngramMod_OnFilter;
			break;
		case 4:
			((CollectionViewSource)target).Filter += ResourceMod_OnFilter;
			break;
		case 7:
			dockPanel = (DockPanel)target;
			break;
		case 8:
			((Button)target).Click += SettingFind_Click;
			break;
		case 9:
			((Button)target).Click += CreateSupportZip_Click;
			break;
		case 10:
			((Button)target).Click += SyncProfile_Click;
			break;
		case 11:
			ProfileNameTextBox = (TextBox)target;
			ProfileNameTextBox.SourceUpdated += ProfileName_SourceUpdated;
			break;
		case 12:
			((Button)target).Click += Load_Click;
			break;
		case 13:
			((Button)target).Click += PatchNotes_Click;
			break;
		case 14:
			((Button)target).Click += OutOfDateModUpdate_Click;
			break;
		case 15:
			((Button)target).Click += ValidateProfile_Click;
			break;
		case 16:
			((Button)target).Click += OpenLogFolder_Click;
			break;
		case 17:
			((Button)target).Click += Upgrade_Click;
			break;
		case 18:
			((Button)target).Click += OpenServerFolder_Click;
			break;
		case 19:
			((Button)target).Click += SelectInstallDirectory_Click;
			break;
		case 20:
			((Button)target).Click += Start_Click;
			break;
		case 21:
			((Button)target).Click += OpenRCON_Click;
			break;
		case 22:
			((Button)target).Click += OpenPlayerList_Click;
			break;
		case 23:
			SectionAdministration = (Expander)target;
			break;
		case 24:
			((TextBox)target).SourceUpdated += ServerName_SourceUpdated;
			break;
		case 25:
			HideServerPasswordTextBox = (TextBox)target;
			HideServerPasswordTextBox.GotFocus += HiddenField_GotFocus;
			break;
		case 26:
			ServerPasswordTextBox = (TextBox)target;
			ServerPasswordTextBox.LostFocus += HiddenField_LostFocus;
			break;
		case 27:
			HideAdminPasswordTextBox = (TextBox)target;
			HideAdminPasswordTextBox.GotFocus += HiddenField_GotFocus;
			break;
		case 28:
			AdminPasswordTextBox = (TextBox)target;
			AdminPasswordTextBox.LostFocus += HiddenField_LostFocus;
			break;
		case 29:
			HideSpectatorPasswordTextBox = (TextBox)target;
			HideSpectatorPasswordTextBox.GotFocus += HiddenField_GotFocus;
			break;
		case 30:
			SpectatorPasswordTextBox = (TextBox)target;
			SpectatorPasswordTextBox.LostFocus += HiddenField_LostFocus;
			break;
		case 31:
			((ComboBox)target).PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 32:
			((Button)target).Click += RefreshLocalIPs_Click;
			break;
		case 33:
			((TextBox)target).SourceUpdated += Ports_SourceUpdated;
			break;
		case 34:
			((TextBox)target).SourceUpdated += Ports_SourceUpdated;
			break;
		case 35:
			GameMapComboBox = (ComboBox)target;
			GameMapComboBox.LostFocus += ComboBoxItemList_LostFocus;
			GameMapComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 36:
			((Button)target).Click += ResetServer_Click;
			break;
		case 37:
			TotalConversionComboBox = (ComboBox)target;
			TotalConversionComboBox.LostFocus += ComboBoxItemList_LostFocus;
			TotalConversionComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 38:
			((Button)target).Click += OpenModDetails_Click;
			break;
		case 39:
			((Button)target).Click += ModUpgrade_Click;
			break;
		case 40:
			((Button)target).Click += SaveBackup_Click;
			break;
		case 41:
			((Button)target).Click += SaveRestore_Click;
			break;
		case 42:
			((TextBox)target).SourceUpdated += MOTD_SourceUpdated;
			break;
		case 43:
			CultureComboBox = (ComboBox)target;
			CultureComboBox.LostFocus += ComboBoxItemList_LostFocus;
			CultureComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 44:
			EnableWebAlarmCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 45:
			HideWebKeyTextBox = (TextBox)target;
			HideWebKeyTextBox.GotFocus += HiddenField_GotFocus;
			break;
		case 46:
			WebKeyTextBox = (TextBox)target;
			WebKeyTextBox.LostFocus += HiddenField_LostFocus;
			break;
		case 47:
			HideWebURLTextBox = (TextBox)target;
			HideWebURLTextBox.GotFocus += HiddenField_GotFocus;
			break;
		case 48:
			WebURLTextBox = (TextBox)target;
			WebURLTextBox.LostFocus += HiddenField_LostFocus;
			break;
		case 49:
			ProcessPriorityComboBox = (ComboBox)target;
			ProcessPriorityComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 50:
			((Button)target).Click += OpenAffinity_Click;
			break;
		case 51:
			((Button)target).Click += ShowCmd_Click;
			break;
		case 52:
			SectionAutomaticManagement = (Expander)target;
			break;
		case 53:
			((Button)target).Click += NeedAdmin_Click;
			break;
		case 54:
			EnableAutoShutdown1Checkbox = (CheckBoxAndTextBlock)target;
			break;
		case 55:
			EnableAutoShutdown2Checkbox = (CheckBoxAndTextBlock)target;
			break;
		case 56:
			SectionDiscordBot = (Expander)target;
			break;
		case 57:
			SectionServerDetails = (Expander)target;
			break;
		case 58:
			BranchComboBox = (ComboBox)target;
			BranchComboBox.LostFocus += ComboBoxItemList_LostFocus;
			BranchComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 59:
			HideBranchPasswordTextBox = (TextBox)target;
			HideBranchPasswordTextBox.GotFocus += HiddenField_GotFocus;
			break;
		case 60:
			BranchPasswordTextBox = (TextBox)target;
			BranchPasswordTextBox.LostFocus += HiddenField_LostFocus;
			break;
		case 61:
			EventComboBox = (ComboBox)target;
			EventComboBox.LostFocus += ComboBoxItemList_LostFocus;
			EventComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 62:
			SectionRules = (Expander)target;
			break;
		case 63:
			EnableDifficultyOverrideCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 64:
			EnableIncreasePvPRespawnInterval = (CheckBoxAndTextBlock)target;
			break;
		case 65:
			EnablePreventOfflinePvP = (CheckBoxAndTextBlock)target;
			break;
		case 66:
			EnableAutoPvETimer = (CheckBoxAndTextBlock)target;
			break;
		case 67:
			AllowTribeWarPvECheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 68:
			EnableAllowCustomRecipes = (CheckBoxAndTextBlock)target;
			break;
		case 69:
			EnableDiseasesCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 70:
			OverrideNPCNetworkStasisRangeScaleCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 71:
			SectionChatAndNotifications = (Expander)target;
			break;
		case 72:
			SectionHUDAndVisuals = (Expander)target;
			break;
		case 73:
			SectionPlayerSettings = (Expander)target;
			break;
		case 74:
			EnablePlayerBaseStatMultipliersCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 75:
			EnablePlayerPerLevelStatMultipliersCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 76:
			SectionDinoSettings = (Expander)target;
			break;
		case 77:
			EnableForceCanRideFliersCheckBox = (CheckBoxAndTextBlock)target;
			break;
		case 78:
			EditSpawnsCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 79:
			EditTamedDamageCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 80:
			EditTamedResistanceCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 81:
			EditWildDamageCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 82:
			EditWildResistanceCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 83:
			((Button)target).Click += DinoCustomization_Reset;
			break;
		case 84:
			((Button)target).Click += PasteCustomDinos_Click;
			break;
		case 85:
			((Button)target).Click += SaveCustomDinos_Click;
			break;
		case 86:
			ModDinoComboBox = (ComboBox)target;
			ModDinoComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 87:
			ModDinoTextbox = (TextBox)target;
			break;
		case 88:
			((Button)target).Click += FilterDino_Click;
			break;
		case 89:
			DinoSettingsGrid = (DataGrid)target;
			break;
		case 92:
			EnableWildDinoPerLevelStatMultipliersCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 93:
			EnableTamedDinoPerLevelStatMultipliersCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 94:
			EnableTamedDinoPerLevelStatAddMultipliersCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 95:
			EnableTamedDinoPerLevelStatAffinityMultipliersCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 96:
			EnableWildDinoMutagenLevelBoostCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 97:
			EnableBredDinoMutagenLevelBoostCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 98:
			SectionEnvironment = (Expander)target;
			break;
		case 99:
			EnableHarvestResourceItemAmountClassMultipliersCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 100:
			((Button)target).Click += HarvestResourceItemAmountClassMultipliers_Reset;
			break;
		case 101:
			((Button)target).Click += PasteCustomResources_Click;
			break;
		case 102:
			((Button)target).Click += SaveCustomResources_Click;
			break;
		case 103:
			ModResourceComboBox = (ComboBox)target;
			ModResourceComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 104:
			ModResourceTextbox = (TextBox)target;
			break;
		case 105:
			((Button)target).Click += FilterResource_Click;
			break;
		case 106:
			HarvestResourceItemAmountClassMultipliersListBox = (ListBox)target;
			break;
		case 108:
			SectionStructures = (Expander)target;
			break;
		case 109:
			StructureDecayPvECheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 110:
			FastDecayIntervalCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 111:
			LimitTurretsInRangeCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 112:
			SectionEngrams = (Expander)target;
			break;
		case 113:
			((Button)target).Click += Engrams_Reset;
			break;
		case 114:
			((Button)target).Click += PasteCustomEngrams_Click;
			break;
		case 115:
			((Button)target).Click += SaveCustomEngrams_Click;
			break;
		case 116:
			((Button)target).Click += ImportCustomEngrams_Click;
			break;
		case 117:
			((Button)target).Click += ExportCustomEngrams_Click;
			break;
		case 118:
			OnlyAllowSpecifiedEngramsCheckBox = (CheckBoxAndTextBlock)target;
			break;
		case 119:
			((Button)target).Click += Engrams_SelectAll;
			break;
		case 120:
			((Button)target).Click += Engrams_UnselectAll;
			break;
		case 121:
			ModEngramComboBox = (ComboBox)target;
			ModEngramComboBox.PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 122:
			ModEngramTextbox = (TextBox)target;
			break;
		case 123:
			((Button)target).Click += FilterEngram_Click;
			break;
		case 124:
			FilterOnlySelectedEngramsCheckBox = (CheckBoxAndTextBlock)target;
			break;
		case 125:
			EngramsOverrideGrid = (DataGrid)target;
			break;
		case 127:
			SectionServerFiles = (Expander)target;
			break;
		case 128:
			((Button)target).Click += AddAdminPlayer_Click;
			break;
		case 129:
			((Button)target).Click += ClearAdminPlayers_Click;
			break;
		case 130:
			((Button)target).Click += ReloadAdminPlayers_Click;
			break;
		case 132:
			((Button)target).Click += AddWhitelistPlayer_Click;
			break;
		case 133:
			((Button)target).Click += ClearWhitelistPlayers_Click;
			break;
		case 134:
			((Button)target).Click += ReloadWhitelistPlayers_Click;
			break;
		case 136:
			((Button)target).Click += AddExclusivePlayer_Click;
			break;
		case 137:
			((Button)target).Click += ClearExclusivePlayers_Click;
			break;
		case 138:
			((Button)target).Click += ReloadExclusivePlayers_Click;
			break;
		case 140:
			SectionCustomGameUserSettings = (Expander)target;
			break;
		case 141:
			((Button)target).Click += ReloadCustomGameUserSettings_Click;
			break;
		case 142:
			((Button)target).Click += AddCustomGameUserSettingSection_Click;
			break;
		case 143:
			((Button)target).Click += PasteCustomGameUserSettingSections_Click;
			break;
		case 144:
			((Button)target).Click += ImportCustomGameUserSettingSections_Click;
			break;
		case 145:
			((Button)target).Click += ClearCustomGameUserSettingSections_Click;
			break;
		case 147:
			((Button)target).Click += AddCustomGameUserSettingItem_Click;
			break;
		case 148:
			((Button)target).Click += PasteCustomGameUserSettingItems_Click;
			break;
		case 149:
			((Button)target).Click += ClearCustomGameUserSettingItems_Click;
			break;
		case 151:
			SectionCustomGameSettings = (Expander)target;
			break;
		case 152:
			((Button)target).Click += ReloadCustomGameSettings_Click;
			break;
		case 153:
			((Button)target).Click += AddCustomGameSettingSection_Click;
			break;
		case 154:
			((Button)target).Click += PasteCustomGameSettingSections_Click;
			break;
		case 155:
			((Button)target).Click += ImportCustomGameSettingSections_Click;
			break;
		case 156:
			((Button)target).Click += ClearCustomGameSettingSections_Click;
			break;
		case 158:
			((Button)target).Click += AddCustomGameSettingItem_Click;
			break;
		case 159:
			((Button)target).Click += PasteCustomGameSettingItems_Click;
			break;
		case 160:
			((Button)target).Click += ClearCustomGameSettingItems_Click;
			break;
		case 162:
			SectionCustomEngineSettings = (Expander)target;
			break;
		case 163:
			((Button)target).Click += ReloadCustomEngineSettings_Click;
			break;
		case 164:
			((Button)target).Click += AddCustomEngineSettingSection_Click;
			break;
		case 165:
			((Button)target).Click += PasteCustomEngineSettingSections_Click;
			break;
		case 166:
			((Button)target).Click += ImportCustomEngineSettingSections_Click;
			break;
		case 167:
			((Button)target).Click += ClearCustomEngineSettingSections_Click;
			break;
		case 169:
			((Button)target).Click += AddCustomEngineSettingItem_Click;
			break;
		case 170:
			((Button)target).Click += PasteCustomEngineSettingItems_Click;
			break;
		case 171:
			((Button)target).Click += ClearCustomEngineSettingItems_Click;
			break;
		case 173:
			SectionCustomLevels = (Expander)target;
			break;
		case 174:
			((Button)target).Click += MaxXPPlayer_Reset;
			break;
		case 175:
			((Button)target).Click += MaxXPDino_Reset;
			break;
		case 176:
			EnableLevelsCheckbox = (CheckBoxAndTextBlock)target;
			EnableLevelsCheckbox.SourceUpdated += EnableLevelProgressions_SourceUpdated;
			break;
		case 177:
			EnableDinoLevelsCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 178:
			((Button)target).Click += PlayerLevels_Clear;
			break;
		case 179:
			((Button)target).Click += PlayerLevels_ResetOfficial;
			break;
		case 180:
			CustomPlayerLevelsView = (ListView)target;
			break;
		case 185:
			((Button)target).Click += DinoLevels_Clear;
			break;
		case 186:
			((Button)target).Click += DinoLevels_ResetOfficial;
			break;
		case 187:
			CustomDinoLevelsView = (ListView)target;
			break;
		case 191:
			SectionCraftingOverrides = (Expander)target;
			break;
		case 192:
			((Button)target).Click += AddCraftingOverride_Click;
			break;
		case 193:
			((Button)target).Click += PasteCraftingOverride_Click;
			break;
		case 194:
			((Button)target).Click += ClearCraftingOverrides_Click;
			break;
		case 195:
			((Button)target).Click += SaveCraftingOverride_Click;
			break;
		case 196:
			CraftingOverrideItemGrid = (DataGrid)target;
			CraftingOverrideItemGrid.SourceUpdated += CraftingOverrideGrids_SourceUpdated;
			break;
		case 200:
			((Button)target).Click += AddCraftingOverrideResource_Click;
			break;
		case 201:
			((Button)target).Click += ClearCraftingOverrideResources_Click;
			break;
		case 202:
			CraftingOverrideResourceGrid = (DataGrid)target;
			CraftingOverrideResourceGrid.SourceUpdated += CraftingOverrideGrids_SourceUpdated;
			break;
		case 205:
			SectionStackSizeOverrides = (Expander)target;
			break;
		case 206:
			((Button)target).Click += AddStackSizeOverride_Click;
			break;
		case 207:
			((Button)target).Click += PasteStackSizeOverride_Click;
			break;
		case 208:
			((Button)target).Click += ClearStackSizeOverrides_Click;
			break;
		case 209:
			((Button)target).Click += SaveStackSizeOverride_Click;
			break;
		case 210:
			StackSizeOverrideGrid = (DataGrid)target;
			StackSizeOverrideGrid.SourceUpdated += StackSizeOverrideGrids_SourceUpdated;
			break;
		case 214:
			SectionMapSpawnerOverrides = (Expander)target;
			break;
		case 215:
			((Button)target).Click += AddNPCSpawn_Click;
			break;
		case 216:
			((Button)target).Click += PasteNPCSpawn_Click;
			break;
		case 217:
			((Button)target).Click += ClearNPCSpawn_Click;
			break;
		case 218:
			((Button)target).Click += SaveNPCSpawns_Click;
			break;
		case 219:
			NPCSpawnSettingsGrid = (DataGrid)target;
			NPCSpawnSettingsGrid.SourceUpdated += NPCSpawnSettingsGrids_SourceUpdated;
			break;
		case 224:
			((Button)target).Click += AddNPCSpawnEntry_Click;
			break;
		case 225:
			((Button)target).Click += ClearNPCSpawnEntry_Click;
			break;
		case 226:
			NPCSpawnEntrySettingsGrid = (DataGrid)target;
			NPCSpawnEntrySettingsGrid.SourceUpdated += NPCSpawnSettingsGrids_SourceUpdated;
			break;
		case 229:
			SectionSupplyCrateOverrides = (Expander)target;
			break;
		case 230:
			((Button)target).Click += AddSupplyCrate_Click;
			break;
		case 231:
			((Button)target).Click += PasteSupplyCrate_Click;
			break;
		case 232:
			((Button)target).Click += ClearSupplyCrates_Click;
			break;
		case 233:
			((Button)target).Click += SaveSupplyCrates_Click;
			break;
		case 234:
			SupplyCratesGrid = (DataGrid)target;
			SupplyCratesGrid.SourceUpdated += SupplyCratesGrids_SourceUpdated;
			break;
		case 238:
			((Button)target).Click += AddSupplyCrateItemSet_Click;
			break;
		case 239:
			((Button)target).Click += ClearSupplyCrateItemSets_Click;
			break;
		case 240:
			SupplyCrateItemSetsGrid = (DataGrid)target;
			SupplyCrateItemSetsGrid.SourceUpdated += SupplyCratesGrids_SourceUpdated;
			break;
		case 242:
			((Button)target).Click += AddSupplyCrateItemSetEntry_Click;
			break;
		case 243:
			((Button)target).Click += ClearSupplyCrateItemSetEntries_Click;
			break;
		case 244:
			SupplyCrateItemSetEntriesGrid = (DataGrid)target;
			SupplyCrateItemSetEntriesGrid.SourceUpdated += SupplyCratesGrids_SourceUpdated;
			break;
		case 246:
			((Button)target).Click += AddSupplyCrateItem_Click;
			break;
		case 247:
			((Button)target).Click += ClearSupplyCrateItems_Click;
			break;
		case 248:
			SupplyCrateItemsGrid = (DataGrid)target;
			SupplyCrateItemsGrid.SourceUpdated += SupplyCratesGrids_SourceUpdated;
			break;
		case 251:
			SectionExcludeItemIndicesOverrides = (Expander)target;
			break;
		case 252:
			((Button)target).Click += AddExcludeItemIndicesOverride_Click;
			break;
		case 253:
			((Button)target).Click += PasteExcludeItemIndicesOverride_Click;
			break;
		case 254:
			((Button)target).Click += ClearExcludeItemIndicesOverrides_Click;
			break;
		case 255:
			((Button)target).Click += SaveExcludeItemIndicesOverride_Click;
			break;
		case 256:
			ExcludeItemIndicesOverrideGrid = (DataGrid)target;
			ExcludeItemIndicesOverrideGrid.SourceUpdated += ExcludeItemIndicesOverrideGrids_SourceUpdated;
			break;
		case 259:
			SectionPreventTransferOverrides = (Expander)target;
			break;
		case 260:
			((Button)target).Click += AddPreventTransferOverride_Click;
			break;
		case 261:
			((Button)target).Click += PastePreventTransferOverride_Click;
			break;
		case 262:
			((Button)target).Click += ClearPreventTransferOverrides_Click;
			break;
		case 263:
			((Button)target).Click += SavePreventTransferOverride_Click;
			break;
		case 264:
			PreventTransferOverrideGrid = (DataGrid)target;
			PreventTransferOverrideGrid.SourceUpdated += PreventTransferOverrideGrids_SourceUpdated;
			break;
		case 268:
			SectionPGM = (Expander)target;
			break;
		case 269:
			EnablePGMCheckbox = (CheckBoxAndTextBlock)target;
			break;
		case 270:
			((Button)target).Click += PastePGMSettings_Click;
			break;
		case 271:
			((Button)target).Click += SavePGMSettings_Click;
			break;
		case 272:
			((Button)target).Click += RandomPGMSettings_Click;
			break;
		case 273:
			SectionSOTF = (Expander)target;
			break;
		case 274:
			EnableSOTFCheckbox = (CheckBoxAndTextBlock)target;
			EnableSOTFCheckbox.SourceUpdated += EnableSOTFCheckbox_SourceUpdated;
			break;
		case 275:
			OverlayGrid = (Grid)target;
			break;
		case 276:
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
		case 5:
			((Button)target).Click += RemovePlayerLevel_Click;
			break;
		case 6:
			((Button)target).Click += RemovePlayerLevel_Click;
			break;
		case 90:
			((ComboBox)target).LostFocus += ComboBoxItemList_LostFocus;
			((ComboBox)target).PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 91:
			((Button)target).Click += RemoveDinoSetting_Click;
			break;
		case 107:
			((Button)target).Click += RemoveHarvestResource_Click;
			break;
		case 126:
			((Button)target).Click += RemoveEngramOverride_Click;
			break;
		case 131:
			((Button)target).Click += RemoveAdminPlayer_Click;
			break;
		case 135:
			((Button)target).Click += RemoveWhitelistPlayer_Click;
			break;
		case 139:
			((Button)target).Click += RemoveExclusivePlayer_Click;
			break;
		case 146:
			((Button)target).Click += RemoveCustomGameUserSettingSection_Click;
			break;
		case 150:
			((Button)target).Click += RemoveCustomGameUserSettingItem_Click;
			break;
		case 157:
			((Button)target).Click += RemoveCustomGameSettingSection_Click;
			break;
		case 161:
			((Button)target).Click += RemoveCustomGameSettingItem_Click;
			break;
		case 168:
			((Button)target).Click += RemoveCustomEngineSettingSection_Click;
			break;
		case 172:
			((Button)target).Click += RemoveCustomEngineSettingItem_Click;
			break;
		case 181:
			((Button)target).Click += AddPlayerLevel_Click;
			break;
		case 182:
			((Button)target).Click += RemovePlayerLevel_Click;
			break;
		case 183:
			((TextBox)target).LostFocus += PlayerLevels_Recalculate;
			break;
		case 184:
			((TextBox)target).LostFocus += PlayerLevels_Recalculate;
			break;
		case 188:
			((Button)target).Click += AddDinoLevel_Click;
			break;
		case 189:
			((Button)target).Click += RemoveDinoLevel_Click;
			break;
		case 190:
			((TextBox)target).LostFocus += DinoLevels_Recalculate;
			break;
		case 197:
			((ComboBox)target).LostFocus += ComboBoxItemList_LostFocus;
			((ComboBox)target).PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 198:
			((Button)target).Click += RemoveCraftingOverrideItem_Click;
			break;
		case 199:
			((Button)target).Click += SaveCraftingOverrideItem_Click;
			break;
		case 203:
			((ComboBox)target).LostFocus += ComboBoxItemList_LostFocus;
			((ComboBox)target).PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 204:
			((Button)target).Click += RemoveCraftingOverrideResource_Click;
			break;
		case 211:
			((ComboBox)target).LostFocus += ComboBoxItemList_LostFocus;
			((ComboBox)target).PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 212:
			((Button)target).Click += RemoveStackSizeOverrideItem_Click;
			break;
		case 213:
			((Button)target).Click += SaveStackSizeOverrideItem_Click;
			break;
		case 220:
			((ComboBox)target).PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 221:
			((ComboBox)target).LostFocus += ComboBoxItemList_LostFocus;
			((ComboBox)target).PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 222:
			((Button)target).Click += RemoveNPCSpawn_Click;
			break;
		case 223:
			((Button)target).Click += SaveNPCSpawn_Click;
			break;
		case 227:
			((ComboBox)target).LostFocus += ComboBoxItemList_LostFocus;
			((ComboBox)target).PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 228:
			((Button)target).Click += RemoveNPCSpawnEntry_Click;
			break;
		case 235:
			((ComboBox)target).LostFocus += ComboBoxItemList_LostFocus;
			((ComboBox)target).PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 236:
			((Button)target).Click += RemoveSupplyCrate_Click;
			break;
		case 237:
			((Button)target).Click += SaveSupplyCrate_Click;
			break;
		case 241:
			((Button)target).Click += RemoveSupplyCrateItemSet_Click;
			break;
		case 245:
			((Button)target).Click += RemoveSupplyCrateItemSetEntry_Click;
			break;
		case 249:
			((ComboBox)target).LostFocus += ComboBoxItemList_LostFocus;
			((ComboBox)target).PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 250:
			((Button)target).Click += RemoveSupplyCrateItem_Click;
			break;
		case 257:
			((Button)target).Click += RemoveExcludeItemIndicesOverrideItem_Click;
			break;
		case 258:
			((Button)target).Click += SaveExcludeItemIndicesOverrideItem_Click;
			break;
		case 265:
			((ComboBox)target).LostFocus += ComboBoxItemList_LostFocus;
			((ComboBox)target).PreviewMouseWheel += ComboBox_PreviewMouseWheel;
			break;
		case 266:
			((Button)target).Click += RemovePreventTransferOverrideItem_Click;
			break;
		case 267:
			((Button)target).Click += SavePreventTransferOverrideItem_Click;
			break;
		}
	}
}
