using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ServerManagerTool.Common.Utils;

namespace ServerManagerTool;

public class CustomConfigDataWindow : Window, IComponentConnector
{
	public static readonly DependencyProperty ConfigDataProperty = DependencyProperty.Register("ConfigData", typeof(string), typeof(CustomConfigDataWindow), new PropertyMetadata(string.Empty));

	internal TextBox ConfigDataTextBox;

	private bool _contentLoaded;

	public string ConfigData
	{
		get
		{
			return (string)GetValue(ConfigDataProperty);
		}
		set
		{
			SetValue(ConfigDataProperty, value);
		}
	}

	public TextWrapping ConfigDataTextWrapping
	{
		get
		{
			return ConfigDataTextBox.TextWrapping;
		}
		set
		{
			ConfigDataTextBox.TextWrapping = value;
		}
	}

	public CustomConfigDataWindow()
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		base.DataContext = this;
	}

	private void Process_Click(object sender, RoutedEventArgs e)
	{
		base.DialogResult = true;
		Close();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/customconfigdatawindow.xaml", UriKind.Relative);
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
			ConfigDataTextBox = (TextBox)target;
			break;
		case 2:
			((Button)target).Click += Process_Click;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
