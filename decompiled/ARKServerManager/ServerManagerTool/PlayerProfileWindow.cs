using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using ArkData;
using ServerManagerTool.Common.Lib;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Lib.ViewModel.RCON;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class PlayerProfileWindow : Window, IComponentConnector
{
	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	private bool _contentLoaded;

	public PlayerInfo Player { get; private set; }

	public string ServerFolder { get; private set; }

	public PlayerData PlayerData => Player?.PlayerData;

	public TribeData TribeData => Player?.PlayerData?.Tribe;

	public string CreatedDate => PlayerData?.FileCreated.ToString("G");

	public bool IsTribeOwner
	{
		get
		{
			if (PlayerData != null && TribeData != null)
			{
				return TribeData.OwnerId == PlayerData.CharacterId;
			}
			return false;
		}
	}

	public string PlayerLink
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(ServerFolder))
			{
				return "/select, " + Path.Combine(ServerFolder, string.IsNullOrWhiteSpace(Player?.PlayerData?.File) ? (Player.PlayerId + Config.Default.PlayerFileExtension) : Player?.PlayerData?.Filename);
			}
			return null;
		}
	}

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

	public string UpdatedDate => PlayerData?.FileUpdated.ToString("G");

	public string WindowTitle => string.Format(_globalizer.GetResourceString("Profile_WindowTitle_Player"), Player.PlayerName);

	public ICommand ExplorerLinkCommand => new RelayCommand<string>(delegate(string action)
	{
		if (!string.IsNullOrWhiteSpace(action))
		{
			Process.Start("explorer.exe", action);
		}
	}, (string action) => true);

	public PlayerProfileWindow(PlayerInfo player, string serverFolder)
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		Player = player;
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
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/playerprofilewindow.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		_contentLoaded = true;
	}
}
