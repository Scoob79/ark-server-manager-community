using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using ServerManagerTool.Common.Lib;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Lib;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class OpenRCONWindow : Window, IComponentConnector
{
	private GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	public static readonly DependencyProperty ServerIPProperty = DependencyProperty.Register("ServerIP", typeof(string), typeof(OpenRCONWindow), new PropertyMetadata(IPAddress.Loopback.ToString()));

	public static readonly DependencyProperty RCONPortProperty = DependencyProperty.Register("RCONPort", typeof(int), typeof(OpenRCONWindow), new PropertyMetadata(32330));

	public static readonly DependencyProperty PasswordProperty = DependencyProperty.Register("Password", typeof(string), typeof(OpenRCONWindow), new PropertyMetadata(string.Empty));

	internal TextBox ServerIPTextBox;

	internal Button ConnectButton;

	private bool _contentLoaded;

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

	public string Password
	{
		get
		{
			return (string)GetValue(PasswordProperty);
		}
		set
		{
			SetValue(PasswordProperty, value);
		}
	}

	public ICommand ConnectCommand => new RelayCommand<object>(delegate
	{
		ConnectButton.Focus();
		RCONWindow rCON = RCONWindow.GetRCON(new RCONParameters
		{
			ProfileName = $"{ServerIP} {RCONPort}",
			ProfileId = $"{ServerIP}-{RCONPort}".Replace(".", "-"),
			RCONHost = ServerIP,
			RCONPort = RCONPort,
			RCONPassword = Password,
			InstallDirectory = string.Empty,
			AltSaveDirectoryName = string.Empty,
			PGM_Enabled = false,
			PGM_Name = string.Empty,
			WindowTitle = string.Format(_globalizer.GetResourceString("OpenRCON_WindowTitle"), ServerIP, RCONPort),
			WindowExtents = Rect.Empty
		});
		SaveDefaults();
		rCON.Owner = base.Owner;
		if (base.Owner == null)
		{
			Close();
			rCON.ShowInTaskbar = true;
			rCON.WindowStartupLocation = WindowStartupLocation.CenterScreen;
			rCON.ShowDialog();
		}
		else
		{
			rCON.Show();
			Close();
		}
	}, (object _) => true);

	public OpenRCONWindow()
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		LoadDefaults();
		base.DataContext = this;
	}

	private void LoadDefaults()
	{
		if (!string.IsNullOrWhiteSpace(Config.Default.OpenRCON_ServerIP))
		{
			ServerIP = Config.Default.OpenRCON_ServerIP;
		}
		RCONPort = Config.Default.OpenRCON_RCONPort;
	}

	private void SaveDefaults()
	{
		Config.Default.OpenRCON_ServerIP = ServerIP;
		Config.Default.OpenRCON_RCONPort = RCONPort;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/openrconwindow.xaml", UriKind.Relative);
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
			ServerIPTextBox = (TextBox)target;
			break;
		case 2:
			ConnectButton = (Button)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
