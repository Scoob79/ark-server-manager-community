using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Microsoft.WindowsAPICodePack.Dialogs;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Plugin.Common;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class PluginsWindow : Window, IComponentConnector, IStyleConnector
{
	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	public static readonly DependencyProperty PluginHelperInstanceProperty = DependencyProperty.Register("PluginHelperInstance", typeof(PluginHelper), typeof(PluginsWindow));

	private bool _contentLoaded;

	public PluginHelper PluginHelperInstance
	{
		get
		{
			return GetValue(PluginHelperInstanceProperty) as PluginHelper;
		}
		set
		{
			SetValue(PluginHelperInstanceProperty, value);
		}
	}

	public PluginsWindow()
	{
		PluginHelperInstance = PluginHelper.Instance;
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		base.DataContext = this;
	}

	private void AddPlugin_Click(object sender, RoutedEventArgs e)
	{
		CommonOpenFileDialog commonOpenFileDialog = new CommonOpenFileDialog();
		commonOpenFileDialog.Title = GlobalizedApplication.Instance.GetResourceString("PluginsWindow_AddDialogTitle");
		commonOpenFileDialog.DefaultExtension = GlobalizedApplication.Instance.GetResourceString("PluginsWindow_PluginDefaultExtension");
		commonOpenFileDialog.Filters.Add(new CommonFileDialogFilter(GlobalizedApplication.Instance.GetResourceString("PluginsWindow_AddFilterLabel"), GlobalizedApplication.Instance.GetResourceString("PluginsWindow_AddFilterExtension")));
		if (commonOpenFileDialog == null || commonOpenFileDialog.ShowDialog(this) != CommonFileDialogResult.Ok)
		{
			return;
		}
		try
		{
			string directoryName = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
			PluginHelperInstance.AddPlugin(directoryName, commonOpenFileDialog.FileName);
		}
		catch (PluginException ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("PluginsWindow_AddErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		catch
		{
			MessageBox.Show(_globalizer.GetResourceString("PluginsWindow_AddErrorLabel"), _globalizer.GetResourceString("PluginsWindow_AddErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void ClearPlugins_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("PluginsWindow_ClearLabel"), _globalizer.GetResourceString("PluginsWindow_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			PluginHelperInstance.DeleteAllPlugins();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("PluginsWindow_ClearErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void ConfigPlugin_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			PluginItem pluginItem = (PluginItem)((Button)e.Source).DataContext;
			PluginHelperInstance.OpenConfigForm(pluginItem.Plugin, this);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("PluginsWindow_ConfigErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void OpenPluginsFolder_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			Process.Start("explorer.exe", PluginHelper.PluginFolder);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("PluginsWindow_OpenErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void PluginsForum_Click(object sender, RoutedEventArgs e)
	{
		Process.Start(Config.Default.ServerManagerPluginUrl);
	}

	private void RemovePlugin_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("PluginsWindow_DeleteLabel"), _globalizer.GetResourceString("PluginsWindow_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			PluginItem pluginItem = (PluginItem)((Button)e.Source).DataContext;
			PluginHelperInstance.DeletePlugin(pluginItem.PluginFile);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("PluginsWindow_DeleteErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/pluginswindow.xaml", UriKind.Relative);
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
			((Button)target).Click += AddPlugin_Click;
			break;
		case 2:
			((Button)target).Click += ClearPlugins_Click;
			break;
		case 3:
			((Button)target).Click += OpenPluginsFolder_Click;
			break;
		case 4:
			((Button)target).Click += PluginsForum_Click;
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
			((Button)target).Click += ConfigPlugin_Click;
			break;
		case 6:
			((Button)target).Click += RemovePlugin_Click;
			break;
		}
	}
}
