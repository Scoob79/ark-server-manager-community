using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using ArkData;
using ServerManagerTool.Common.Lib;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Lib.ViewModel.RCON;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class TribeProfileWindow : Window, IComponentConnector
{
	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	internal ListView TribeMembersListView;

	private bool _contentLoaded;

	public PlayerInfo Player { get; private set; }

	public ICollection<PlayerInfo> Players { get; private set; }

	public string ServerFolder { get; private set; }

	public PlayerData PlayerData => Player?.PlayerData;

	public TribeData TribeData => Player?.PlayerData?.Tribe;

	public string CreatedDate => TribeData?.FileCreated.ToString("G");

	public string TribeLink
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(ServerFolder) && TribeData != null)
			{
				return "/select, " + Path.Combine(ServerFolder, $"{TribeData.Id}{Config.Default.TribeFileExtension}");
			}
			return null;
		}
	}

	public string TribeOwner
	{
		get
		{
			if (TribeData == null || TribeData.Owner == null)
			{
				return null;
			}
			return TribeData.Owner.CharacterName + " (" + TribeData.Owner.PlayerName + ")";
		}
	}

	public ICollection<PlayerInfo> TribePlayers
	{
		get
		{
			if (TribeData == null)
			{
				return null;
			}
			ICollection<PlayerInfo> collection = new List<PlayerInfo>();
			foreach (PlayerData tribePlayer in TribeData.Players)
			{
				PlayerInfo playerInfo = Players.FirstOrDefault((PlayerInfo p) => p.PlayerId.ToString() == tribePlayer.PlayerId);
				if (playerInfo != null)
				{
					collection.Add(playerInfo);
				}
			}
			return collection;
		}
	}

	public string UpdatedDate => TribeData?.FileUpdated.ToString("G");

	public string WindowTitle => string.Format(_globalizer.GetResourceString("Profile_WindowTitle_Tribe"), Player.TribeName);

	public ICommand ExplorerLinkCommand => new RelayCommand<string>(delegate(string action)
	{
		if (!string.IsNullOrWhiteSpace(action))
		{
			Process.Start("explorer.exe", action);
		}
	}, (string action) => true);

	public TribeProfileWindow(PlayerInfo player, ICollection<PlayerInfo> players, string serverFolder)
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		Player = player;
		Players = players;
		ServerFolder = serverFolder;
		base.DataContext = this;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/tribeprofilewindow.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		if (connectionId == 1)
		{
			TribeMembersListView = (ListView)target;
		}
		else
		{
			_contentLoaded = true;
		}
	}
}
