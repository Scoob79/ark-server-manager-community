using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using ServerManagerTool.Common.Lib;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Enums;
using ServerManagerTool.Lib;
using ServerManagerTool.Lib.ViewModel.RCON;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class PlayerListWindow : Window, IComponentConnector
{
	private static Dictionary<Server, PlayerListWindow> Windows = new Dictionary<Server, PlayerListWindow>();

	private GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	public static readonly DependencyProperty ConfigProperty = DependencyProperty.Register("Config", typeof(Config), typeof(PlayerListWindow), new PropertyMetadata(Config.Default));

	public static readonly DependencyProperty PlayerFilteringProperty = DependencyProperty.Register("PlayerFiltering", typeof(PlayerFilterType), typeof(PlayerListWindow), new PropertyMetadata(PlayerFilterType.Offline | PlayerFilterType.Online));

	public static readonly DependencyProperty PlayerListParametersProperty = DependencyProperty.Register("PlayerListParameters", typeof(PlayerListParameters), typeof(PlayerListWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty PlayerListFilterStringProperty = DependencyProperty.Register("PlayerListFilterString", typeof(string), typeof(PlayerListWindow), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty PlayerListViewProperty = DependencyProperty.Register("PlayerListView", typeof(ICollectionView), typeof(PlayerListWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty PlayerSortingProperty = DependencyProperty.Register("PlayerSorting", typeof(PlayerSortType), typeof(PlayerListWindow), new PropertyMetadata(PlayerSortType.Name));

	public static readonly DependencyProperty ServerPlayersProperty = DependencyProperty.Register("ServerPlayers", typeof(ServerPlayers), typeof(PlayerListWindow), new PropertyMetadata(null));

	internal PlayerListWindow PlayerList;

	internal DockPanel dockPanel;

	internal TextBox PlayerListFilterStringTextBox;

	private bool _contentLoaded;

	public Config Config
	{
		get
		{
			return (Config)GetValue(ConfigProperty);
		}
		set
		{
			SetValue(ConfigProperty, value);
		}
	}

	public PlayerListParameters PlayerListParameters
	{
		get
		{
			return (PlayerListParameters)GetValue(PlayerListParametersProperty);
		}
		set
		{
			SetValue(PlayerListParametersProperty, value);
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

	public string PlayerListFilterString
	{
		get
		{
			return (string)GetValue(PlayerListFilterStringProperty);
		}
		set
		{
			SetValue(PlayerListFilterStringProperty, value);
		}
	}

	public ICollectionView PlayerListView
	{
		get
		{
			return (ICollectionView)GetValue(PlayerListViewProperty);
		}
		set
		{
			SetValue(PlayerListViewProperty, value);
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

	public ServerPlayers ServerPlayers
	{
		get
		{
			return (ServerPlayers)GetValue(ServerPlayersProperty);
		}
		set
		{
			SetValue(ServerPlayersProperty, value);
		}
	}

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
				MessageBox.Show(_globalizer.GetResourceString("RCON_CopyPlayerIdLabel") + " " + player.PlayerName, _globalizer.GetResourceString("RCON_CopyPlayerIdTitle"), MessageBoxButton.OK);
			}
			catch
			{
				MessageBox.Show(_globalizer.GetResourceString("RCON_ClipboardErrorLabel") ?? "", _globalizer.GetResourceString("RCON_ClipboardErrorTitle"), MessageBoxButton.OK);
			}
		}
	}, (PlayerInfo player) => player?.PlayerData != null && player.IsValid);

	public ICommand FilterPlayersCommand => new RelayCommand<PlayerFilterType>(delegate(PlayerFilterType filter)
	{
		PlayerFiltering ^= filter;
		Config.Default.PlayerListFilter = (int)PlayerFiltering;
		PlayerListView.Refresh();
	}, (PlayerFilterType filter) => true);

	public ICommand SortPlayersCommand => new RelayCommand<PlayerSortType>(delegate
	{
		Config.Default.PlayerListSort = (int)PlayerSorting;
		SortPlayers();
	}, (PlayerSortType sort) => true);

	public ICommand ViewPlayerProfileCommand => new RelayCommand<PlayerInfo>(delegate(PlayerInfo player)
	{
		string profileSavePath = ServerProfile.GetProfileSavePath(PlayerListParameters.InstallDirectory, PlayerListParameters.AltSaveDirectoryName, PlayerListParameters.PGM_Enabled, PlayerListParameters.PGM_Name);
		PlayerProfileWindow playerProfileWindow = new PlayerProfileWindow(player, profileSavePath);
		playerProfileWindow.Owner = this;
		playerProfileWindow.ShowDialog();
	}, (PlayerInfo player) => player?.PlayerData != null);

	public ICommand ViewPlayerTribeCommand => new RelayCommand<PlayerInfo>(delegate(PlayerInfo player)
	{
		string profileSavePath = ServerProfile.GetProfileSavePath(PlayerListParameters.InstallDirectory, PlayerListParameters.AltSaveDirectoryName, PlayerListParameters.PGM_Enabled, PlayerListParameters.PGM_Name);
		TribeProfileWindow tribeProfileWindow = new TribeProfileWindow(player, ServerPlayers.Players, profileSavePath);
		tribeProfileWindow.Owner = this;
		tribeProfileWindow.ShowDialog();
	}, (PlayerInfo player) => player?.PlayerData != null && !string.IsNullOrWhiteSpace(player.TribeName));

	public PlayerListWindow(PlayerListParameters parameters)
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		PlayerFiltering = (PlayerFilterType)Config.Default.PlayerListFilter;
		PlayerSorting = (PlayerSortType)Config.Default.PlayerListSort;
		PlayerListParameters = parameters;
		ServerPlayers = new ServerPlayers(parameters);
		ServerPlayers.Players.CollectionChanged += Players_CollectionChanged;
		ServerPlayers.PlayersCollectionUpdated += Players_CollectionUpdated;
		PlayerListView = CollectionViewSource.GetDefaultView(ServerPlayers.Players);
		PlayerListView.Filter = PlayerListFilter;
		base.DataContext = this;
		if (PlayerListParameters.WindowExtents.Width > 50.0 && PlayerListParameters.WindowExtents.Height > 50.0)
		{
			base.Left = PlayerListParameters.WindowExtents.Left;
			base.Top = PlayerListParameters.WindowExtents.Top;
			base.Width = PlayerListParameters.WindowExtents.Width;
			base.Height = PlayerListParameters.WindowExtents.Height;
			if (base.Left == -32000.0)
			{
				base.Left = 0.0;
			}
			if (base.Top == -32000.0)
			{
				base.Top = 0.0;
			}
		}
	}

	private void Players_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		PlayerListView?.Refresh();
	}

	private void Players_CollectionUpdated(object sender, EventArgs e)
	{
		PlayerListView = CollectionViewSource.GetDefaultView(ServerPlayers.Players);
		PlayerListView.Filter = PlayerListFilter;
		SortPlayers();
		PlayerListView?.Refresh();
	}

	private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (base.WindowState != WindowState.Minimized)
		{
			Rect windowExtents = PlayerListParameters.WindowExtents;
			PlayerListParameters.WindowExtents = new Rect(windowExtents.Location, e.NewSize);
		}
	}

	private void Window_LocationChanged(object sender, EventArgs e)
	{
		if (base.WindowState != WindowState.Minimized && base.Left != -32000.0 && base.Top != -32000.0)
		{
			Rect windowExtents = PlayerListParameters.WindowExtents;
			PlayerListParameters.WindowExtents = new Rect(new Point(base.Left, base.Top), windowExtents.Size);
			if (PlayerListParameters.Server != null)
			{
				PlayerListParameters.Server.Profile.PlayerListWindowExtents = PlayerListParameters.WindowExtents;
			}
		}
	}

	public static void CloseAllWindows()
	{
		List<PlayerListWindow> list = Windows.Values.ToList();
		foreach (PlayerListWindow item in list)
		{
			if (item.IsLoaded)
			{
				item.Close();
			}
		}
		list.Clear();
	}

	public static PlayerListWindow GetWindowForServer(Server server)
	{
		if (!Windows.TryGetValue(server, out var value) || !value.IsLoaded)
		{
			value = new PlayerListWindow(new PlayerListParameters
			{
				WindowTitle = string.Format(GlobalizedApplication.Instance.GetResourceString("PlayerList_TitleLabel"), server.Runtime.ProfileSnapshot.ProfileName),
				WindowExtents = server.Profile.PlayerListWindowExtents,
				Server = server,
				ServerMap = ServerProfile.GetProfileMapName(server?.Profile),
				InstallDirectory = server.Runtime.ProfileSnapshot.InstallDirectory,
				ProfileName = server.Runtime.ProfileSnapshot.ProfileName,
				ProfileId = server.Runtime.ProfileSnapshot.ProfileId
			});
			Windows[server] = value;
		}
		return value;
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		ServerPlayers.PlayersCollectionUpdated -= Players_CollectionUpdated;
		ServerPlayers.Players.CollectionChanged -= Players_CollectionChanged;
		ServerPlayers.Dispose();
		if (PlayerListParameters?.Server != null)
		{
			Windows.TryGetValue(PlayerListParameters.Server, out var value);
			if (value != null)
			{
				Windows.Remove(PlayerListParameters.Server);
			}
		}
		base.OnClosing(e);
	}

	public void SortPlayers()
	{
		PlayerListView.SortDescriptions.Clear();
		switch (PlayerSorting)
		{
		case PlayerSortType.Name:
			PlayerListView.SortDescriptions.Add(new SortDescription("PlayerName", ListSortDirection.Ascending));
			break;
		case PlayerSortType.Online:
			PlayerListView.SortDescriptions.Add(new SortDescription("IsOnline", ListSortDirection.Descending));
			PlayerListView.SortDescriptions.Add(new SortDescription("PlayerName", ListSortDirection.Ascending));
			break;
		case PlayerSortType.Tribe:
			PlayerListView.SortDescriptions.Add(new SortDescription("TribeName", ListSortDirection.Ascending));
			PlayerListView.SortDescriptions.Add(new SortDescription("PlayerName", ListSortDirection.Ascending));
			break;
		case PlayerSortType.LastUpdated:
			PlayerListView.SortDescriptions.Add(new SortDescription("LastUpdated", ListSortDirection.Descending));
			PlayerListView.SortDescriptions.Add(new SortDescription("PlayerName", ListSortDirection.Ascending));
			break;
		}
	}

	private void FilterPlayerList_Click(object sender, RoutedEventArgs e)
	{
		PlayerListView?.Refresh();
	}

	public bool PlayerListFilter(object obj)
	{
		if (!(obj is PlayerInfo playerInfo))
		{
			return false;
		}
		if ((!PlayerFiltering.HasFlag(PlayerFilterType.Online) || !playerInfo.IsOnline) && (!PlayerFiltering.HasFlag(PlayerFilterType.Offline) || playerInfo.IsOnline) && (!PlayerFiltering.HasFlag(PlayerFilterType.Admin) || !playerInfo.IsAdmin) && (!PlayerFiltering.HasFlag(PlayerFilterType.Whitelisted) || !playerInfo.IsWhitelisted) && (!PlayerFiltering.HasFlag(PlayerFilterType.Invalid) || playerInfo.IsValid))
		{
			return false;
		}
		string value = PlayerListFilterString.ToLower();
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
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/playerlistwindow.xaml", UriKind.Relative);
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
			PlayerList = (PlayerListWindow)target;
			PlayerList.SizeChanged += Window_SizeChanged;
			PlayerList.LocationChanged += Window_LocationChanged;
			break;
		case 2:
			dockPanel = (DockPanel)target;
			break;
		case 3:
			((Button)target).Click += FilterPlayerList_Click;
			break;
		case 4:
			PlayerListFilterStringTextBox = (TextBox)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
