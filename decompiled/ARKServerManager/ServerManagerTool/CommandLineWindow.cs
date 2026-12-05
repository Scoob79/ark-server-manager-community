using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ServerManagerTool.Common.Utils;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class CommandLineWindow : Window, IComponentConnector
{
	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	internal TextBox OutputTextBox;

	internal Button ClipboardButton;

	private bool _contentLoaded;

	public TextWrapping OutputTextWrapping
	{
		get
		{
			return OutputTextBox.TextWrapping;
		}
		set
		{
			OutputTextBox.TextWrapping = value;
		}
	}

	public CommandLineWindow(string commandLine)
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		base.DataContext = commandLine;
	}

	private void CopyToClipboard_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			Clipboard.SetText(base.DataContext as string);
			MessageBox.Show(_globalizer.GetResourceString("CommandLine_CopyButton_ConfirmLabel"), _globalizer.GetResourceString("CommandLine_CopyButton_ConfirmTitle"), MessageBoxButton.OK);
		}
		catch
		{
			MessageBox.Show(_globalizer.GetResourceString("CommandLine_CopyButton_ErrorLabel"), _globalizer.GetResourceString("CommandLine_CopyButton_ErrorTitle"), MessageBoxButton.OK);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/commandlinewindow.xaml", UriKind.Relative);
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
			OutputTextBox = (TextBox)target;
			break;
		case 2:
			ClipboardButton = (Button)target;
			ClipboardButton.Click += CopyToClipboard_Click;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
