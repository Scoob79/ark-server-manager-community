using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using ServerManagerTool.Common.Enums;
using ServerManagerTool.Common.Extensions;
using ServerManagerTool.Common.Lib;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Enums;
using ServerManagerTool.Lib;
using ServerManagerTool.Lib.ViewModel.RCON;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class RCONWindow : Window, IComponentConnector
{
	private static Dictionary<Server, RCONWindow> RCONWindows = new Dictionary<Server, RCONWindow>();

	private GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	public static readonly DependencyProperty CurrentConfigProperty = DependencyProperty.Register("CurrentConfig", typeof(Config), typeof(RCONWindow), new PropertyMetadata(Config.Default));

	public static readonly DependencyProperty CurrentInputModeProperty = DependencyProperty.Register("CurrentInputMode", typeof(string), typeof(RCONWindow), new PropertyMetadata("Command"));

	public static readonly DependencyProperty PlayerFilteringProperty = DependencyProperty.Register("PlayerFiltering", typeof(PlayerFilterType), typeof(RCONWindow), new PropertyMetadata(PlayerFilterType.Offline | PlayerFilterType.Online | PlayerFilterType.Whitelisted));

	public static readonly DependencyProperty PlayerFilterStringProperty = DependencyProperty.Register("PlayerFilterString", typeof(string), typeof(RCONWindow), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty PlayerSortingProperty = DependencyProperty.Register("PlayerSorting", typeof(PlayerSortType), typeof(RCONWindow), new PropertyMetadata(PlayerSortType.Online));

	public static readonly DependencyProperty PlayersViewProperty = DependencyProperty.Register("PlayersView", typeof(ICollectionView), typeof(RCONWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty RCONParametersProperty = DependencyProperty.Register("RCONParameters", typeof(RCONParameters), typeof(RCONWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty ScrollOnNewInputProperty = DependencyProperty.Register("ScrollOnNewInput", typeof(bool), typeof(RCONWindow), new PropertyMetadata(true));

	public static readonly DependencyProperty ServerRCONProperty = DependencyProperty.Register("ServerRCON", typeof(ServerRcon), typeof(RCONWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty RconInputModesProperty = DependencyProperty.Register("RconInputModes", typeof(ComboBoxItemList), typeof(RCONWindow), new PropertyMetadata(null));

	internal RCONWindow RCON;

	internal Grid dockPanel;

	internal ColumnDefinition playerListColumn;

	internal Label PlayerCountSeparator;

	internal Label MaxPlayerLabel;

	internal FlowDocument ConsoleContent;

	internal DockPanel playerListPanel;

	internal ComboBox InputModesComboBox;

	internal TextBox ConsoleInput;

	internal Grid inputBox;

	internal TextBlock inputTitle;

	internal TextBox inputTextBox;

	internal Button button1;

	internal Button button2;

	private bool _contentLoaded;

	public Config CurrentConfig
	{
		get
		{
			return (Config)GetValue(CurrentConfigProperty);
		}
		set
		{
			SetValue(CurrentConfigProperty, value);
		}
	}

	public string CurrentInputMode
	{
		get
		{
			return (string)GetValue(CurrentInputModeProperty);
		}
		set
		{
			SetValue(CurrentInputModeProperty, value);
		}
	}

	public PlayerFilterType PlayerFiltering
	{
		get
		{
			return (PlayerFilterType)GetValue(PlayerFilteringProperty);
		}
		set
		{
			SetValue(PlayerFilteringProperty, value);
		}
	}

	public string PlayerFilterString
	{
		get
		{
			return (string)GetValue(PlayerFilterStringProperty);
		}
		set
		{
			SetValue(PlayerFilterStringProperty, value);
		}
	}

	public PlayerSortType PlayerSorting
	{
		get
		{
			return (PlayerSortType)GetValue(PlayerSortingProperty);
		}
		set
		{
			SetValue(PlayerSortingProperty, value);
		}
	}

	public ICollectionView PlayersView
	{
		get
		{
			return (ICollectionView)GetValue(PlayersViewProperty);
		}
		set
		{
			SetValue(PlayersViewProperty, value);
		}
	}

	public RCONParameters RCONParameters
	{
		get
		{
			return (RCONParameters)GetValue(RCONParametersProperty);
		}
		set
		{
			SetValue(RCONParametersProperty, value);
		}
	}

	public bool ScrollOnNewInput
	{
		get
		{
			return (bool)GetValue(ScrollOnNewInputProperty);
		}
		set
		{
			SetValue(ScrollOnNewInputProperty, value);
		}
	}

	public ServerRcon ServerRCON
	{
		get
		{
			return (ServerRcon)GetValue(ServerRCONProperty);
		}
		set
		{
			SetValue(ServerRCONProperty, value);
		}
	}

	public ComboBoxItemList RconInputModes
	{
		get
		{
			return (ComboBoxItemList)GetValue(RconInputModesProperty);
		}
		set
		{
			SetValue(RconInputModesProperty, value);
		}
	}

	private InputWindowMode CurrentInputWindowMode { get; set; }

	public ICommand Button1Command => new RelayCommand<object>(delegate
	{
		inputBox.Visibility = Visibility.Collapsed;
		dockPanel.IsEnabled = true;
		string text = inputTextBox.Text;
		switch (CurrentInputWindowMode)
		{
		case InputWindowMode.ServerChatTo:
			if (inputBox.Tag is PlayerInfo playerInfo2)
			{
				ServerRCON.IssueCommand("ServerChatTo \"" + playerInfo2.PlayerId + "\" " + text);
			}
			break;
		case InputWindowMode.RenamePlayer:
			if (inputBox.Tag is PlayerInfo { PlayerData: not null } playerInfo3)
			{
				ServerRCON.IssueCommand("RenamePlayer \"" + playerInfo3.CharacterName + "\" " + text);
			}
			break;
		case InputWindowMode.RenameTribe:
			if (inputBox.Tag is PlayerInfo playerInfo)
			{
				ServerRCON.IssueCommand("RenameTribe \"" + playerInfo.TribeName + "\" " + text);
			}
			break;
		}
		inputTextBox.Text = string.Empty;
		CurrentInputWindowMode = InputWindowMode.None;
	}, (object _) => true);

	public ICommand Button2Command => new RelayCommand<object>(delegate
	{
		inputBox.Visibility = Visibility.Collapsed;
		dockPanel.IsEnabled = true;
		_ = CurrentInputWindowMode;
		inputTextBox.Text = string.Empty;
		CurrentInputWindowMode = InputWindowMode.None;
	}, (object _) => true);

	public ICommand ClearLogsCommand => new RelayCommand<object>(delegate
	{
		string text = string.Empty;
		try
		{
			text = App.GetProfileLogFolder(RCONParameters.ProfileId);
			Directory.Delete(text, recursive: true);
		}
		catch (Exception)
		{
		}
		MessageBox.Show(string.Format(_globalizer.GetResourceString("RCON_ClearLogs_Label"), text), _globalizer.GetResourceString("RCON_ClearLogs_Title"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}, (object _) => RCONParameters.Server != null);

	public ICommand ViewLogsCommand => new RelayCommand<object>(delegate
	{
		string text = string.Empty;
		try
		{
			text = App.GetProfileLogFolder(RCONParameters.ProfileId);
			Process.Start(text);
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(_globalizer.GetResourceString("RCON_ViewLogs_ErrorLabel"), text, ex.Message), _globalizer.GetResourceString("RCON_ViewLogs_ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}, (object _) => RCONParameters.Server != null);

	public ICommand SaveWorldCommand => new RelayCommand<object>(delegate
	{
		string resourceString = _globalizer.GetResourceString("RCON_SaveWorldLabel");
		ServerRCON.IssueCommand(Config.Default.RCON_MessageCommand.ToLower() + " " + resourceString);
		ServerRCON.IssueCommand(Config.Default.ServerSaveCommand);
	}, (object _) => true);

	public ICommand DestroyWildDinosCommand => new RelayCommand<object>(delegate
	{
		string resourceString = _globalizer.GetResourceString("RCON_DestroyWildDinosLabel");
		ServerRCON.IssueCommand(Config.Default.RCON_MessageCommand.ToLower() + " " + resourceString);
		ServerRCON.IssueCommand("DestroyWildDinos");
	}, (object _) => true);

	public ICommand SortPlayersCommand => new RelayCommand<PlayerSortType>(delegate
	{
		Config.Default.RCON_PlayerListSort = (int)PlayerSorting;
		SortPlayers();
	}, (PlayerSortType sort) => true);

	public ICommand FilterPlayersCommand => new RelayCommand<PlayerFilterType>(delegate(PlayerFilterType filter)
	{
		PlayerFiltering ^= filter;
		Config.Default.RCON_PlayerListFilter = (int)PlayerFiltering;
		PlayersView.Refresh();
	}, (PlayerFilterType filter) => true);

	public ICommand ChatPlayerCommand => new RelayCommand<PlayerInfo>(delegate(PlayerInfo player)
	{
		dockPanel.IsEnabled = false;
		CurrentInputWindowMode = InputWindowMode.ServerChatTo;
		inputBox.Tag = player;
		inputTitle.Text = _globalizer.GetResourceString("RCON_ChatPlayerLabel") + " " + (player.PlayerName ?? _globalizer.GetResourceString("RCON_UnnamedLabel"));
		inputTextBox.Text = string.Empty;
		button1.Content = _globalizer.GetResourceString("RCON_Button_Send");
		button2.Content = _globalizer.GetResourceString("RCON_Button_Cancel");
		inputBox.Visibility = Visibility.Visible;
	}, (PlayerInfo player) => player != null && player.IsValid && player.IsOnline);

	public ICommand RenamePlayerCommand => new RelayCommand<PlayerInfo>(delegate(PlayerInfo player)
	{
		dockPanel.IsEnabled = false;
		CurrentInputWindowMode = InputWindowMode.RenamePlayer;
		inputBox.Tag = player;
		inputTitle.Text = _globalizer.GetResourceString("RCON_RenamePlayerLabel") + " " + (player.CharacterName ?? _globalizer.GetResourceString("RCON_UnnamedLabel"));
		inputTextBox.Text = string.Empty;
		button1.Content = _globalizer.GetResourceString("RCON_Button_Change");
		button2.Content = _globalizer.GetResourceString("RCON_Button_Cancel");
		inputBox.Visibility = Visibility.Visible;
	}, (PlayerInfo player) => player?.PlayerData != null && player.IsValid && player.IsOnline);

	public ICommand RenameTribeCommand => new RelayCommand<PlayerInfo>(delegate(PlayerInfo player)
	{
		dockPanel.IsEnabled = false;
		CurrentInputWindowMode = InputWindowMode.RenameTribe;
		inputBox.Tag = player;
		inputTitle.Text = _globalizer.GetResourceString("RCON_RenameTribeLabel") + " " + (player.TribeName ?? _globalizer.GetResourceString("RCON_UnnamedLabel"));
		inputTextBox.Text = string.Empty;
		button1.Content = _globalizer.GetResourceString("RCON_Button_Change");
		button2.Content = _globalizer.GetResourceString("RCON_Button_Cancel");
		inputBox.Visibility = Visibility.Visible;
	}, (PlayerInfo player) => player != null && player.IsValid && player.IsOnline);

	public ICommand ViewPlayerProfileCommand => new RelayCommand<PlayerInfo>(delegate(PlayerInfo player)
	{
		string profileSavePath = ServerProfile.GetProfileSavePath(RCONParameters.InstallDirectory, RCONParameters.AltSaveDirectoryName, RCONParameters.PGM_Enabled, RCONParameters.PGM_Name);
		PlayerProfileWindow playerProfileWindow = new PlayerProfileWindow(player, profileSavePath);
		playerProfileWindow.Owner = this;
		playerProfileWindow.ShowDialog();
	}, (PlayerInfo player) => player?.PlayerData != null);

	public ICommand ViewPlayerTribeCommand => new RelayCommand<PlayerInfo>(delegate(PlayerInfo player)
	{
		string profileSavePath = ServerProfile.GetProfileSavePath(RCONParameters.InstallDirectory, RCONParameters.AltSaveDirectoryName, RCONParameters.PGM_Enabled, RCONParameters.PGM_Name);
		TribeProfileWindow tribeProfileWindow = new TribeProfileWindow(player, ServerRCON.Players, profileSavePath);
		tribeProfileWindow.Owner = this;
		tribeProfileWindow.ShowDialog();
	}, (PlayerInfo player) => player?.PlayerData != null && !string.IsNullOrWhiteSpace(player.TribeName));

	public ICommand CopyIDCommand => new RelayCommand<PlayerInfo>(delegate(PlayerInfo player)
	{
		try
		{
			Clipboard.SetText(player.PlayerId.ToString());
			MessageBox.Show(_globalizer.GetResourceString("RCON_CopyIdLabel") + " " + player.PlayerName, _globalizer.GetResourceString("RCON_CopyIdTitle"), MessageBoxButton.OK);
		}
		catch
		{
			MessageBox.Show(_globalizer.GetResourceString("RCON_ClipboardErrorLabel") ?? "", _globalizer.GetResourceString("RCON_ClipboardErrorTitle"), MessageBoxButton.OK);
		}
	}, (PlayerInfo player) => player != null);

	public ICommand CopyPlayerIDCommand => new RelayCommand<PlayerInfo>(delegate(PlayerInfo player)
	{
		if (player.PlayerData != null)
		{
			try
			{
				Clipboard.SetText(player.PlayerData.CharacterId.ToString());
				MessageBox.Show(_globalizer.GetResourceString("RCON_CopyPlayerIdLabel") + " " + player.CharacterName, _globalizer.GetResourceString("RCON_CopyPlayerIdTitle"), MessageBoxButton.OK);
			}
			catch
			{
				MessageBox.Show(_globalizer.GetResourceString("RCON_ClipboardErrorLabel") ?? "", _globalizer.GetResourceString("RCON_ClipboardErrorTitle"), MessageBoxButton.OK);
			}
		}
	}, (PlayerInfo player) => player?.PlayerData != null && player.IsValid);

	public ICommand KickPlayerProfileCommand => new RelayCommand<PlayerInfo>(delegate(PlayerInfo player)
	{
		if (player.PlayerData != null)
		{
			ServerRCON.IssueCommand("KickPlayer " + player.PlayerId.ToString());
		}
	}, (PlayerInfo player) => player != null);

	public ICommand BanPlayerProfileCommand => new RelayCommand<PlayerInfo>(delegate(PlayerInfo player)
	{
		if (player.PlayerData != null)
		{
			ServerRCON.IssueCommand("BanPlayer " + player.PlayerId.ToString());
		}
	}, (PlayerInfo player) => player != null);

	public ICommand UnbanPlayerProfileCommand => new RelayCommand<PlayerInfo>(delegate(PlayerInfo player)
	{
		if (player.PlayerData != null)
		{
			ServerRCON.IssueCommand("UnbanPlayer " + player.PlayerId.ToString());
		}
	}, (PlayerInfo player) => player != null);

	public RCONWindow(RCONParameters parameters)
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		PopulateRconInputModesComboBox();
		CurrentInputWindowMode = InputWindowMode.None;
		PlayerFiltering = (PlayerFilterType)Config.Default.RCON_PlayerListFilter;
		PlayerSorting = (PlayerSortType)Config.Default.RCON_PlayerListSort;
		RCONParameters = parameters;
		ServerRCON = new ServerRcon(parameters);
		ServerRCON.RegisterCommandListener(RenderRCONCommandOutput);
		ServerRCON.Players.CollectionChanged += Players_CollectionChanged;
		ServerRCON.PlayersCollectionUpdated += Players_CollectionUpdated;
		PlayersView = CollectionViewSource.GetDefaultView(ServerRCON.Players);
		PlayersView.Filter = PlayerFilter;
		new PropertyChangeNotifier(ServerRCON, ServerRcon.StatusProperty, delegate(object o, DependencyPropertyChangedEventArgs e)
		{
			RenderConnectionStateChange(e);
		});
		if (RCONParameters?.Server?.Runtime != null)
		{
			RCONParameters.Server.Runtime.StatusUpdate += Runtime_StatusUpdate;
		}
		if (RCONParameters?.Server == null)
		{
			PlayerCountSeparator.Visibility = Visibility.Collapsed;
			MaxPlayerLabel.Visibility = Visibility.Collapsed;
		}
		ServerRCON.Initialize();
		base.DataContext = this;
		RenderCommentsBlock(_globalizer.GetResourceString("RCON_Comments_Line1"), _globalizer.GetResourceString("RCON_Comments_Line2"), _globalizer.GetResourceString("RCON_Comments_Line3"), _globalizer.GetResourceString("RCON_Comments_Line4"), _globalizer.GetResourceString("RCON_Comments_Line5"), string.Format(_globalizer.GetResourceString("RCON_Comments_Line6"), _globalizer.GetResourceString("RCON_Help_Keyword")));
		if (RCONParameters.WindowExtents.Width > 50.0 && RCONParameters.WindowExtents.Height > 50.0)
		{
			base.Left = RCONParameters.WindowExtents.Left;
			base.Top = RCONParameters.WindowExtents.Top;
			base.Width = RCONParameters.WindowExtents.Width;
			base.Height = RCONParameters.WindowExtents.Height;
			if (base.Left == -32000.0)
			{
				base.Left = 0.0;
			}
			if (base.Top == -32000.0)
			{
				base.Top = 0.0;
			}
		}
		SetPlayerListWidth(RCONParameters.PlayerListWidth);
		GlobalizedApplication.Instance.GlobalizationManager.ResourceDictionaryChangedEvent += ResourceDictionaryChangedEvent;
		GameData.GameDataLoaded += GameData_GameDataLoaded;
	}

	public static RCONWindow GetRCONForServer(Server server)
	{
		if (!RCONWindows.TryGetValue(server, out var value) || !value.IsLoaded)
		{
			value = new RCONWindow(new RCONParameters
			{
				WindowTitle = string.Format(GlobalizedApplication.Instance.GetResourceString("RCON_TitleLabel"), server.Runtime.ProfileSnapshot.ProfileName),
				WindowExtents = server.Profile.RCONWindowExtents,
				PlayerListWidth = server.Profile.RCONPlayerListWidth,
				Server = server,
				InstallDirectory = server.Runtime.ProfileSnapshot.InstallDirectory,
				AltSaveDirectoryName = server.Runtime.ProfileSnapshot.AltSaveDirectoryName,
				ProfileId = server.Runtime.ProfileSnapshot.ProfileId,
				ProfileName = server.Runtime.ProfileSnapshot.ProfileName,
				MaxPlayers = server.Runtime.MaxPlayers,
				RCONHost = server.Runtime.ProfileSnapshot.ServerIPAddress.ToString(),
				RCONPort = server.Runtime.ProfileSnapshot.RCONPort,
				RCONPassword = server.Runtime.ProfileSnapshot.RCONPassword,
				PGM_Enabled = server.Profile.PGM_Enabled,
				PGM_Name = server.Profile.PGM_Name
			});
			RCONWindows[server] = value;
		}
		return value;
	}

	public static RCONWindow GetRCON(RCONParameters parameters)
	{
		return new RCONWindow(parameters);
	}

	private void GameData_GameDataLoaded(object sender, EventArgs e)
	{
		PopulateRconInputModesComboBox();
	}

	private void ResourceDictionaryChangedEvent(object source, ResourceDictionaryChangedEventArgs e)
	{
		GameData_GameDataLoaded(source, e);
	}

	protected override void OnClosed(EventArgs e)
	{
		GameData.GameDataLoaded -= GameData_GameDataLoaded;
		GlobalizedApplication.Instance.GlobalizationManager.ResourceDictionaryChangedEvent -= ResourceDictionaryChangedEvent;
		if (RCONParameters?.Server?.Runtime != null)
		{
			RCONParameters.Server.Runtime.StatusUpdate -= Runtime_StatusUpdate;
		}
		base.OnClosed(e);
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		ServerRCON.PlayersCollectionUpdated -= Players_CollectionUpdated;
		ServerRCON.Players.CollectionChanged -= Players_CollectionChanged;
		ServerRCON.DisposeAsync().DoNotWait();
		if (RCONParameters?.Server != null)
		{
			RCONWindows.TryGetValue(RCONParameters.Server, out var value);
			if (value != null)
			{
				RCONWindows.Remove(RCONParameters.Server);
			}
		}
		base.OnClosing(e);
	}

	private void RCON_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (base.WindowState == WindowState.Normal)
		{
			Rect windowExtents = RCONParameters.WindowExtents;
			RCONParameters.WindowExtents = new Rect(windowExtents.Location, e.NewSize);
			if (RCONParameters.Server != null)
			{
				RCONParameters.Server.Profile.RCONWindowExtents = RCONParameters.WindowExtents;
			}
		}
	}

	private void RCON_LocationChanged(object sender, EventArgs e)
	{
		if (base.WindowState != WindowState.Minimized && base.Left != -32000.0 && base.Top != -32000.0)
		{
			Rect windowExtents = RCONParameters.WindowExtents;
			RCONParameters.WindowExtents = new Rect(new Point(base.Left, base.Top), windowExtents.Size);
			if (RCONParameters.Server != null)
			{
				RCONParameters.Server.Profile.RCONWindowExtents = RCONParameters.WindowExtents;
			}
		}
	}

	private void ConsoleInput_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key != Key.Return)
		{
			return;
		}
		TextBox textBox = (TextBox)sender;
		string text = CurrentInputMode;
		string text2 = textBox.Text.Trim();
		if (text2.StartsWith(_globalizer.GetResourceString("RCON_Help_Keyword")))
		{
			RenderCommentsBlock(_globalizer.GetResourceString("RCON_Help_Line1"), "   " + _globalizer.GetResourceString("RCON_Help_Line2"), "   " + _globalizer.GetResourceString("RCON_Help_Line3"), "   " + _globalizer.GetResourceString("RCON_Help_Line4"), "   " + _globalizer.GetResourceString("RCON_Help_Line5"), "   " + _globalizer.GetResourceString("RCON_Help_Line6"), "   " + _globalizer.GetResourceString("RCON_Help_Line7"), "   " + _globalizer.GetResourceString("RCON_Help_Line8"), "   " + _globalizer.GetResourceString("RCON_Help_Line9"), "   " + _globalizer.GetResourceString("RCON_Help_Line10"), "   " + _globalizer.GetResourceString("RCON_Help_Line11"), "   " + _globalizer.GetResourceString("RCON_Help_Line12"), "   " + _globalizer.GetResourceString("RCON_Help_Line13"), "   " + _globalizer.GetResourceString("RCON_Help_Line14"), "   " + _globalizer.GetResourceString("RCON_Help_Line15"), "   " + _globalizer.GetResourceString("RCON_Help_Line16"), "   " + _globalizer.GetResourceString("RCON_Help_Line17"), "   " + _globalizer.GetResourceString("RCON_Help_Line18"), "   " + _globalizer.GetResourceString("RCON_Help_Line19"), "   " + _globalizer.GetResourceString("RCON_Help_Line20"), "   " + _globalizer.GetResourceString("RCON_Help_Line21"), "   " + _globalizer.GetResourceString("RCON_Help_Line22"), "   " + _globalizer.GetResourceString("RCON_Help_Line23"), "   " + _globalizer.GetResourceString("RCON_Help_Line24"), "   " + _globalizer.GetResourceString("RCON_Help_Line25"), "   " + _globalizer.GetResourceString("RCON_Help_Line26"), "   " + _globalizer.GetResourceString("RCON_Help_Line27"), "   " + _globalizer.GetResourceString("RCON_Help_Line28"), _globalizer.GetResourceString("RCON_Help_Line29"), "   " + _globalizer.GetResourceString("RCON_Help_Line30"), "   " + _globalizer.GetResourceString("RCON_Help_Line31"), "   " + _globalizer.GetResourceString("RCON_Help_Line32"));
		}
		else
		{
			if (text2.StartsWith("/"))
			{
				text = "Command";
				text2 = text2.Substring(1);
			}
			if (!(text == "Command"))
			{
				if (text == "Global")
				{
					if (string.IsNullOrWhiteSpace(Config.Default.RCON_AdminName))
					{
						ServerRCON.IssueCommand("serverchat " + text2);
					}
					else
					{
						ServerRCON.IssueCommand("serverchat [" + Config.Default.RCON_AdminName + "] " + text2);
					}
				}
				else
				{
					ServerRCON.IssueCommand(text + " " + text2);
				}
			}
			else
			{
				ServerRCON.IssueCommand(text2);
			}
		}
		textBox.Text = string.Empty;
	}

	private void Players_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		SortPlayers();
		PlayersView?.Refresh();
	}

	private void Players_CollectionUpdated(object sender, EventArgs e)
	{
		PlayersView = CollectionViewSource.GetDefaultView(ServerRCON.Players);
		PlayersView.Filter = PlayerFilter;
		SortPlayers();
		PlayersView?.Refresh();
	}

	private void PlayerList_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		RCONParameters.PlayerListWidth = playerListColumn.Width.Value;
		if (RCONParameters.Server != null)
		{
			RCONParameters.Server.Profile.RCONPlayerListWidth = RCONParameters.PlayerListWidth;
		}
	}

	private void Runtime_StatusUpdate(object sender, EventArgs e)
	{
		RCONParameters.ProfileName = RCONParameters?.Server?.Runtime?.ProfileSnapshot.ProfileName ?? "<unknown>";
		RCONParameters.MaxPlayers = (RCONParameters?.Server?.Runtime?.MaxPlayers).GetValueOrDefault();
	}

	public static void CloseAllWindows()
	{
		List<RCONWindow> list = RCONWindows.Values.ToList();
		foreach (RCONWindow item in list)
		{
			if (item.IsLoaded)
			{
				item.Close();
			}
		}
		list.Clear();
	}

	private void PopulateRconInputModesComboBox()
	{
		object selectedValue = InputModesComboBox?.SelectedValue ?? "Command";
		ComboBoxItemList comboBoxItemList = new ComboBoxItemList();
		foreach (ServerManagerTool.Common.Model.ComboBoxItem allRconInputMode in GameData.GetAllRconInputModes())
		{
			allRconInputMode.DisplayMember = GameData.FriendlyRconInputModeName(allRconInputMode.ValueMember);
			comboBoxItemList.Add(allRconInputMode);
		}
		RconInputModes = comboBoxItemList;
		if (InputModesComboBox != null)
		{
			InputModesComboBox.SelectedValue = selectedValue;
		}
	}

	private void SetPlayerListWidth(double value)
	{
		if (value < playerListColumn.MinWidth)
		{
			playerListColumn.Width = new GridLength(playerListColumn.MinWidth, GridUnitType.Pixel);
		}
		else
		{
			playerListColumn.Width = new GridLength(value, GridUnitType.Pixel);
		}
	}

	public void SortPlayers()
	{
		PlayersView.SortDescriptions.Clear();
		switch (PlayerSorting)
		{
		case PlayerSortType.Name:
			PlayersView.SortDescriptions.Add(new SortDescription("PlayerName", ListSortDirection.Ascending));
			break;
		case PlayerSortType.Online:
			PlayersView.SortDescriptions.Add(new SortDescription("IsOnline", ListSortDirection.Descending));
			PlayersView.SortDescriptions.Add(new SortDescription("PlayerName", ListSortDirection.Ascending));
			break;
		case PlayerSortType.Tribe:
			PlayersView.SortDescriptions.Add(new SortDescription("TribeName", ListSortDirection.Ascending));
			PlayersView.SortDescriptions.Add(new SortDescription("PlayerName", ListSortDirection.Ascending));
			break;
		case PlayerSortType.LastUpdated:
			PlayersView.SortDescriptions.Add(new SortDescription("LastUpdated", ListSortDirection.Descending));
			PlayersView.SortDescriptions.Add(new SortDescription("PlayerName", ListSortDirection.Ascending));
			break;
		}
	}

	private void AddBlockContent(Block b)
	{
		ConsoleContent.Blocks.Add(b);
	}

	private IEnumerable<Inline> FormatCommandInput(ConsoleCommand command)
	{
		string commandValue = command?.command?.ToLower() ?? string.Empty;
		if (string.IsNullOrWhiteSpace(commandValue))
		{
			yield return new LineBreak();
		}
		bool found = false;
		foreach (ServerManagerTool.Common.Model.ComboBoxItem messageRconInputMode in GameData.GetMessageRconInputModes())
		{
			if (messageRconInputMode.ValueMember.Equals(commandValue, StringComparison.OrdinalIgnoreCase))
			{
				found = true;
				yield return new RCONOutput_Broadcast(command.args);
			}
		}
		if (!found)
		{
			yield return new RCONOutput_Command("> " + command.rawCommand);
		}
		if (!command.suppressOutput && !command.lines.IsEmpty())
		{
			yield return new LineBreak();
		}
	}

	private IEnumerable<Inline> FormatCommandOutput(ConsoleCommand command)
	{
		bool firstLine = true;
		if (command.command.Equals("listplayers", StringComparison.OrdinalIgnoreCase))
		{
			foreach (string line in command.lines)
			{
				string trimmed = line.TrimEnd();
				if (!firstLine)
				{
					yield return new LineBreak();
				}
				firstLine = false;
				if (trimmed == "NO_RESPONSE")
				{
					yield return new RCONOutput_NoResponse();
				}
				else if (trimmed.EndsWith("joined the game."))
				{
					yield return new RCONOutput_PlayerJoined(trimmed);
				}
				else if (trimmed.EndsWith("left the game."))
				{
					yield return new RCONOutput_PlayerLeft(trimmed);
				}
				else
				{
					yield return new RCONOutput_CommandOutput(trimmed);
				}
			}
			yield break;
		}
		foreach (string line2 in command.lines)
		{
			string trimmed = line2.TrimEnd();
			if (!firstLine)
			{
				yield return new LineBreak();
			}
			firstLine = false;
			if (trimmed == "NO_RESPONSE")
			{
				yield return new RCONOutput_NoResponse();
			}
			else
			{
				yield return new RCONOutput_CommandOutput(trimmed);
			}
		}
	}

	private void RenderCommentsBlock(params string[] lines)
	{
		Paragraph paragraph = new Paragraph();
		bool flag = true;
		for (int i = 0; i < lines.Length; i++)
		{
			string value = lines[i].TrimEnd();
			if (!flag)
			{
				paragraph.Inlines.Add(new LineBreak());
			}
			flag = false;
			paragraph.Inlines.Add(new RCONOutput_Comment(value));
		}
		AddBlockContent(paragraph);
	}

	private void RenderConnectionStateChange(DependencyPropertyChangedEventArgs e)
	{
		ConsoleStatus num = (ConsoleStatus)e.OldValue;
		ConsoleStatus consoleStatus = (ConsoleStatus)e.NewValue;
		if (num != consoleStatus)
		{
			Paragraph paragraph = new Paragraph();
			if (consoleStatus == ConsoleStatus.Connected)
			{
				paragraph.Inlines.Add(new RCONOutput_ConnectionChanged(isConnected: true));
			}
			else
			{
				paragraph.Inlines.Add(new RCONOutput_ConnectionChanged(isConnected: false));
			}
			AddBlockContent(paragraph);
		}
	}

	private void RenderRCONCommandOutput(ConsoleCommand command)
	{
		Paragraph paragraph = new Paragraph();
		if (!command.suppressCommand)
		{
			foreach (Inline item in FormatCommandInput(command))
			{
				paragraph.Inlines.Add(item);
			}
		}
		if (!command.suppressOutput)
		{
			foreach (Inline item2 in FormatCommandOutput(command))
			{
				paragraph.Inlines.Add(item2);
			}
		}
		if ((!command.suppressCommand || !command.suppressOutput) && paragraph.Inlines.Count > 0)
		{
			AddBlockContent(paragraph);
		}
	}

	private void FilterPlayerList_Click(object sender, RoutedEventArgs e)
	{
		PlayersView?.Refresh();
	}

	public bool PlayerFilter(object obj)
	{
		if (!(obj is PlayerInfo playerInfo))
		{
			return false;
		}
		if ((!PlayerFiltering.HasFlag(PlayerFilterType.Online) || !playerInfo.IsOnline) && (!PlayerFiltering.HasFlag(PlayerFilterType.Offline) || playerInfo.IsOnline) && (!PlayerFiltering.HasFlag(PlayerFilterType.Admin) || !playerInfo.IsAdmin) && (!PlayerFiltering.HasFlag(PlayerFilterType.Whitelisted) || !playerInfo.IsWhitelisted) && (!PlayerFiltering.HasFlag(PlayerFilterType.Invalid) || playerInfo.IsValid))
		{
			return false;
		}
		string value = PlayerFilterString.ToLower();
		if (string.IsNullOrWhiteSpace(value))
		{
			return true;
		}
		if ((playerInfo.PlayerNameFilterString == null || !playerInfo.PlayerNameFilterString.Contains(value)) && (playerInfo.TribeNameFilterString == null || !playerInfo.TribeNameFilterString.Contains(value)))
		{
			if (playerInfo.CharacterNameFilterString != null)
			{
				return playerInfo.CharacterNameFilterString.Contains(value);
			}
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/rconwindow.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			RCON = (RCONWindow)target;
			RCON.SizeChanged += RCON_SizeChanged;
			RCON.LocationChanged += RCON_LocationChanged;
			break;
		case 2:
			dockPanel = (Grid)target;
			break;
		case 3:
			playerListColumn = (ColumnDefinition)target;
			break;
		case 4:
			PlayerCountSeparator = (Label)target;
			break;
		case 5:
			MaxPlayerLabel = (Label)target;
			break;
		case 6:
			ConsoleContent = (FlowDocument)target;
			break;
		case 7:
			playerListPanel = (DockPanel)target;
			playerListPanel.SizeChanged += PlayerList_SizeChanged;
			break;
		case 8:
			((Button)target).Click += FilterPlayerList_Click;
			break;
		case 9:
			InputModesComboBox = (ComboBox)target;
			break;
		case 10:
			ConsoleInput = (TextBox)target;
			ConsoleInput.KeyUp += ConsoleInput_KeyUp;
			break;
		case 11:
			inputBox = (Grid)target;
			break;
		case 12:
			inputTitle = (TextBlock)target;
			break;
		case 13:
			inputTextBox = (TextBox)target;
			break;
		case 14:
			button1 = (Button)target;
			break;
		case 15:
			button2 = (Button)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
