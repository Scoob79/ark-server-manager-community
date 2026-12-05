using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using ServerManagerTool.Common.Utils;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class ProgressWindow : Window, IComponentConnector
{
	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	private bool _allowClose;

	internal TextBox MessageOutput;

	private bool _contentLoaded;

	public ProgressWindow(string windowTitle)
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		if (!string.IsNullOrWhiteSpace(windowTitle))
		{
			base.Title = windowTitle;
		}
		Application.Current.Dispatcher.Invoke(() => MessageOutput.Cursor = Cursors.Wait);
		_allowClose = false;
		base.DataContext = this;
	}

	public void AddMessage(string message, bool includeNewLine = true)
	{
		MessageOutput.AppendText(message);
		if (includeNewLine)
		{
			MessageOutput.AppendText(Environment.NewLine);
		}
		MessageOutput.ScrollToEnd();
	}

	public void CloseWindow()
	{
		Application.Current.Dispatcher.Invoke(() => MessageOutput.Cursor = null);
		_allowClose = true;
	}

	private void Window_Closing(object sender, CancelEventArgs e)
	{
		if (!_allowClose)
		{
			e.Cancel = true;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/progresswindow.xaml", UriKind.Relative);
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
			((ProgressWindow)target).Closing += Window_Closing;
			break;
		case 2:
			MessageOutput = (TextBox)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
