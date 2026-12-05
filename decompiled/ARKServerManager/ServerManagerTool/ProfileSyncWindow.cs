using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Enums;
using ServerManagerTool.Lib;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class ProfileSyncWindow : Window, IComponentConnector
{
	public class SyncProfile : DependencyObject
	{
		public static readonly DependencyProperty SelectedProperty = DependencyProperty.Register("Selected", typeof(bool), typeof(SyncProfile), new PropertyMetadata(false));

		public static readonly DependencyProperty ProfileNameProperty = DependencyProperty.Register("ProfileName", typeof(string), typeof(SyncProfile), new PropertyMetadata(string.Empty));

		public static readonly DependencyProperty ProfileProperty = DependencyProperty.Register("Profile", typeof(ServerProfile), typeof(SyncProfile), new PropertyMetadata(null));

		public bool Selected
		{
			get
			{
				return (bool)GetValue(SelectedProperty);
			}
			set
			{
				SetValue(SelectedProperty, value);
			}
		}

		public string ProfileName
		{
			get
			{
				return (string)GetValue(ProfileNameProperty);
			}
			set
			{
				SetValue(ProfileNameProperty, value);
			}
		}

		public ServerProfile Profile
		{
			get
			{
				return (ServerProfile)GetValue(ProfileProperty);
			}
			set
			{
				SetValue(ProfileProperty, value);
			}
		}
	}

	public class SyncSection : DependencyObject
	{
		public static readonly DependencyProperty SelectedProperty = DependencyProperty.Register("Selected", typeof(bool), typeof(SyncSection), new PropertyMetadata(false));

		public static readonly DependencyProperty SectionNameProperty = DependencyProperty.Register("SectionName", typeof(string), typeof(SyncSection), new PropertyMetadata(string.Empty));

		public static readonly DependencyProperty CategoryProperty = DependencyProperty.Register("Category", typeof(ServerProfileCategory), typeof(SyncSection));

		public bool Selected
		{
			get
			{
				return (bool)GetValue(SelectedProperty);
			}
			set
			{
				SetValue(SelectedProperty, value);
			}
		}

		public string SectionName
		{
			get
			{
				return (string)GetValue(SectionNameProperty);
			}
			set
			{
				SetValue(SectionNameProperty, value);
			}
		}

		public ServerProfileCategory Category
		{
			get
			{
				return (ServerProfileCategory)GetValue(CategoryProperty);
			}
			set
			{
				SetValue(CategoryProperty, value);
			}
		}
	}

	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	public static readonly DependencyProperty SyncProfilesProperty = DependencyProperty.Register("SyncProfiles", typeof(ObservableCollection<SyncProfile>), typeof(ProfileSyncWindow), new PropertyMetadata(new ObservableCollection<SyncProfile>()));

	public static readonly DependencyProperty SyncSectionsProperty = DependencyProperty.Register("SyncSections", typeof(ObservableCollection<SyncSection>), typeof(ProfileSyncWindow), new PropertyMetadata(new ObservableCollection<SyncSection>()));

	internal Button CloseButton;

	internal Grid OverlayGrid;

	internal Label OverlayProfile;

	internal Label OverlaySection;

	private bool _contentLoaded;

	public ServerManager ServerManager { get; private set; }

	public ServerProfile ServerProfile { get; private set; }

	public ObservableCollection<SyncProfile> SyncProfiles
	{
		get
		{
			return (ObservableCollection<SyncProfile>)GetValue(SyncProfilesProperty);
		}
		set
		{
			SetValue(SyncProfilesProperty, value);
		}
	}

	public ObservableCollection<SyncSection> SyncSections
	{
		get
		{
			return (ObservableCollection<SyncSection>)GetValue(SyncSectionsProperty);
		}
		set
		{
			SetValue(SyncSectionsProperty, value);
		}
	}

	public ProfileSyncWindow(ServerManager serverManager, ServerProfile serverProfile)
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		OverlayGrid.Visibility = Visibility.Collapsed;
		base.Title = string.Format(_globalizer.GetResourceString("ProfileSyncWindow_ProfileTitle"), serverProfile?.ProfileName);
		ServerManager = serverManager;
		ServerProfile = serverProfile;
		base.DataContext = this;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			CreateSyncProfileList();
			CreateSyncSectionList();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ProfileSyncWindow_Load_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private async void Process_Click(object sender, RoutedEventArgs e)
	{
		Cursor cursor = base.Cursor;
		try
		{
			if (!SyncProfiles.Any((SyncProfile s) => s.Selected))
			{
				MessageBox.Show(_globalizer.GetResourceString("ProfileSyncWindow_Process_NoProfilesSelectedLabel"), _globalizer.GetResourceString("ProfileSyncWindow_Process_Title"), MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			else if (!SyncSections.Any((SyncSection s) => s.Selected))
			{
				MessageBox.Show(_globalizer.GetResourceString("ProfileSyncWindow_Process_NoSectionsSelectedLabel"), _globalizer.GetResourceString("ProfileSyncWindow_Process_Title"), MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			else if (MessageBox.Show(_globalizer.GetResourceString("ProfileSyncWindow_Process_ConfirmLabel"), _globalizer.GetResourceString("ProfileSyncWindow_Process_Title"), MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
			{
				Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
				OverlayProfile.Content = string.Empty;
				OverlaySection.Content = string.Empty;
				OverlayGrid.Visibility = Visibility.Visible;
				await Task.Delay(100);
				await PerformProfileSync();
				MessageBox.Show(_globalizer.GetResourceString("ProfileSyncWindow_Process_SuccessLabel"), _globalizer.GetResourceString("ProfileSyncWindow_Process_Title"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ProfileSyncWindow_Process_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			OverlayGrid.Visibility = Visibility.Collapsed;
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private void ProfileSelectAll_Click(object sender, RoutedEventArgs e)
	{
		foreach (SyncProfile syncProfile in SyncProfiles)
		{
			syncProfile.Selected = true;
		}
	}

	private void ProfileUnselectAll_Click(object sender, RoutedEventArgs e)
	{
		foreach (SyncProfile syncProfile in SyncProfiles)
		{
			syncProfile.Selected = false;
		}
	}

	private void SectionSelectAll_Click(object sender, RoutedEventArgs e)
	{
		foreach (SyncSection syncSection in SyncSections)
		{
			syncSection.Selected = true;
		}
	}

	private void SectionUnselectAll_Click(object sender, RoutedEventArgs e)
	{
		foreach (SyncSection syncSection in SyncSections)
		{
			syncSection.Selected = false;
		}
	}

	private void CreateSyncProfileList()
	{
		SyncProfiles.Clear();
		if (ServerManager == null || ServerManager.Servers == null)
		{
			return;
		}
		foreach (Server server in ServerManager.Servers)
		{
			if (server.Profile != ServerProfile)
			{
				SyncProfiles.Add(new SyncProfile
				{
					Selected = false,
					Profile = server.Profile,
					ProfileName = server.Profile.ProfileName
				});
			}
		}
	}

	private void CreateSyncSectionList()
	{
		SyncSections.Clear();
		SyncSections.Add(new SyncSection
		{
			Selected = false,
			Category = ServerProfileCategory.Administration,
			SectionName = _globalizer.GetResourceString("ServerSettings_AdministrationSectionLabel")
		});
		SyncSections.Add(new SyncSection
		{
			Selected = false,
			Category = ServerProfileCategory.AutomaticManagement,
			SectionName = _globalizer.GetResourceString("ServerSettings_AutomaticManagementLabel")
		});
		if (Config.Default.DiscordBotEnabled)
		{
			SyncSections.Add(new SyncSection
			{
				Selected = false,
				Category = ServerProfileCategory.DiscordBot,
				SectionName = _globalizer.GetResourceString("ServerSettings_DiscordBotLabel")
			});
		}
		SyncSections.Add(new SyncSection
		{
			Selected = false,
			Category = ServerProfileCategory.ServerDetails,
			SectionName = _globalizer.GetResourceString("ServerSettings_ServerDetailsLabel")
		});
		SyncSections.Add(new SyncSection
		{
			Selected = false,
			Category = ServerProfileCategory.Rules,
			SectionName = _globalizer.GetResourceString("ServerSettings_RulesLabel")
		});
		SyncSections.Add(new SyncSection
		{
			Selected = false,
			Category = ServerProfileCategory.ChatAndNotifications,
			SectionName = _globalizer.GetResourceString("ServerSettings_ChatAndNotificationsLabel")
		});
		SyncSections.Add(new SyncSection
		{
			Selected = false,
			Category = ServerProfileCategory.HudAndVisuals,
			SectionName = _globalizer.GetResourceString("ServerSettings_HUDAndVisualsLabel")
		});
		SyncSections.Add(new SyncSection
		{
			Selected = false,
			Category = ServerProfileCategory.Players,
			SectionName = _globalizer.GetResourceString("ServerSettings_PlayerSettingsLabel")
		});
		SyncSections.Add(new SyncSection
		{
			Selected = false,
			Category = ServerProfileCategory.Dinos,
			SectionName = _globalizer.GetResourceString("ServerSettings_DinoSettingsLabel")
		});
		SyncSections.Add(new SyncSection
		{
			Selected = false,
			Category = ServerProfileCategory.Environment,
			SectionName = _globalizer.GetResourceString("ServerSettings_EnvironmentLabel")
		});
		SyncSections.Add(new SyncSection
		{
			Selected = false,
			Category = ServerProfileCategory.Structures,
			SectionName = _globalizer.GetResourceString("ServerSettings_StructuresLabel")
		});
		SyncSections.Add(new SyncSection
		{
			Selected = false,
			Category = ServerProfileCategory.Engrams,
			SectionName = _globalizer.GetResourceString("ServerSettings_EngramsLabel")
		});
		SyncSections.Add(new SyncSection
		{
			Selected = false,
			Category = ServerProfileCategory.ServerFiles,
			SectionName = _globalizer.GetResourceString("ServerSettings_ServerFilesLabel")
		});
		SyncSections.Add(new SyncSection
		{
			Selected = false,
			Category = ServerProfileCategory.CustomGameUserSettings,
			SectionName = _globalizer.GetResourceString("ServerSettings_CustomGameUserSettingsLabel")
		});
		SyncSections.Add(new SyncSection
		{
			Selected = false,
			Category = ServerProfileCategory.CustomGameSettings,
			SectionName = _globalizer.GetResourceString("ServerSettings_CustomGameSettingsLabel")
		});
		if (Config.Default.SectionCustomEngineSettingsEnabled)
		{
			SyncSections.Add(new SyncSection
			{
				Selected = false,
				Category = ServerProfileCategory.CustomEngineSettings,
				SectionName = _globalizer.GetResourceString("ServerSettings_CustomEngineSettingsLabel")
			});
		}
		SyncSections.Add(new SyncSection
		{
			Selected = false,
			Category = ServerProfileCategory.CustomLevels,
			SectionName = _globalizer.GetResourceString("ServerSettings_LevelProgressionsLabel")
		});
		if (Config.Default.SectionCraftingOverridesEnabled)
		{
			SyncSections.Add(new SyncSection
			{
				Selected = false,
				Category = ServerProfileCategory.CraftingOverrides,
				SectionName = _globalizer.GetResourceString("ServerSettings_CraftingOverridesLabel")
			});
		}
		if (Config.Default.SectionMapSpawnerOverridesEnabled)
		{
			SyncSections.Add(new SyncSection
			{
				Selected = false,
				Category = ServerProfileCategory.MapSpawnerOverrides,
				SectionName = _globalizer.GetResourceString("ServerSettings_MapSpawnerOverridesLabel")
			});
		}
		if (Config.Default.SectionSupplyCrateOverridesEnabled)
		{
			SyncSections.Add(new SyncSection
			{
				Selected = false,
				Category = ServerProfileCategory.SupplyCrateOverrides,
				SectionName = _globalizer.GetResourceString("ServerSettings_SupplyCrateOverridesLabel")
			});
		}
		if (Config.Default.SectionExcludeItemIndicesOverridesEnabled)
		{
			SyncSections.Add(new SyncSection
			{
				Selected = false,
				Category = ServerProfileCategory.ExcludeItemIndicesOverrides,
				SectionName = _globalizer.GetResourceString("ServerSettings_ExcludeItemIndicesOverridesLabel")
			});
		}
		if (Config.Default.SectionStackSizeOverridesEnabled)
		{
			SyncSections.Add(new SyncSection
			{
				Selected = false,
				Category = ServerProfileCategory.StackSizeOverrides,
				SectionName = _globalizer.GetResourceString("ServerSettings_StackSizeOverridesLabel")
			});
		}
		if (Config.Default.SectionPreventTransferOverridesEnabled)
		{
			SyncSections.Add(new SyncSection
			{
				Selected = false,
				Category = ServerProfileCategory.PreventTransferOverrides,
				SectionName = _globalizer.GetResourceString("ServerSettings_PreventTransferOverridesLabel")
			});
		}
		if (Config.Default.SectionPGMEnabled)
		{
			SyncSections.Add(new SyncSection
			{
				Selected = false,
				Category = ServerProfileCategory.PGM,
				SectionName = _globalizer.GetResourceString("ServerSettings_PGMLabel")
			});
		}
		if (Config.Default.SectionSOTFEnabled)
		{
			SyncSections.Add(new SyncSection
			{
				Selected = false,
				Category = ServerProfileCategory.SOTF,
				SectionName = _globalizer.GetResourceString("ServerSettings_SOTFLabel")
			});
		}
	}

	private async Task PerformProfileSync()
	{
		foreach (SyncProfile syncProfile in SyncProfiles)
		{
			if (!syncProfile.Selected)
			{
				continue;
			}
			OverlayProfile.Content = syncProfile.ProfileName ?? string.Empty;
			bool updateSchedules = false;
			foreach (SyncSection syncSection in SyncSections)
			{
				if (syncSection.Selected)
				{
					OverlaySection.Content = syncSection.SectionName;
					await Task.Delay(100);
					syncProfile.Profile?.SyncSettings(syncSection.Category, ServerProfile);
					if (syncSection.Category == ServerProfileCategory.AutomaticManagement)
					{
						updateSchedules = true;
					}
				}
			}
			syncProfile.Profile?.Save(updateFolderPermissions: false, updateSchedules, null);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/profilesyncwindow.xaml", UriKind.Relative);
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
			((ProfileSyncWindow)target).Loaded += Window_Loaded;
			break;
		case 2:
			((Button)target).Click += SectionSelectAll_Click;
			break;
		case 3:
			((Button)target).Click += SectionUnselectAll_Click;
			break;
		case 4:
			((Button)target).Click += ProfileSelectAll_Click;
			break;
		case 5:
			((Button)target).Click += ProfileUnselectAll_Click;
			break;
		case 6:
			CloseButton = (Button)target;
			break;
		case 7:
			((Button)target).Click += Process_Click;
			break;
		case 8:
			OverlayGrid = (Grid)target;
			break;
		case 9:
			OverlayProfile = (Label)target;
			break;
		case 10:
			OverlaySection = (Label)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
