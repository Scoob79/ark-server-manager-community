using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Extensions;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Lib;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class FindSettingWindow : Window, IComponentConnector
{
	private static List<(string setting, string profileProperty)> _profileSettings = null;

	private static List<(string setting, Control control)> _settingControls = null;

	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	private int _controlIndex = -1;

	private ServerSettingsControl _serverSettingsControl;

	public static readonly DependencyProperty FindSettingStringProperty = DependencyProperty.Register("FindSettingString", typeof(string), typeof(FindSettingWindow), new PropertyMetadata(""));

	internal FindSettingWindow FindSetting;

	internal TextBox FindSettingTextbox;

	private bool _contentLoaded;

	public string FindSettingString
	{
		get
		{
			return (string)GetValue(FindSettingStringProperty);
		}
		set
		{
			SetValue(FindSettingStringProperty, value);
		}
	}

	public FindSettingWindow(ServerSettingsControl control)
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		_serverSettingsControl = control;
		LoadSettings(control.Settings);
		LoadControls(control);
		base.DataContext = this;
	}

	private async void Find_Click(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrWhiteSpace(FindSettingString))
		{
			return;
		}
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(100);
			_serverSettingsControl.UnselectControl();
			string findSettingString = FindSettingString.Trim();
			Control[] array = (from s in _settingControls
				where s.setting.Contains(findSettingString, StringComparison.OrdinalIgnoreCase)
				select s.control).ToArray();
			if (array.Length == 0)
			{
				MessageBox.Show(string.Format(_globalizer.GetResourceString("FindSettingWindow_NotFoundErrorLabel"), FindSettingString), _globalizer.GetResourceString("FindSettingWindow_Title"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			int num = _controlIndex;
			do
			{
				num++;
				if (num >= array.Length)
				{
					_controlIndex = -1;
					MessageBox.Show(string.Format(_globalizer.GetResourceString("FindSettingWindow_NotFoundErrorLabel"), FindSettingString), _globalizer.GetResourceString("FindSettingWindow_Title"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
					return;
				}
			}
			while (!_serverSettingsControl.SelectControl(array[num]));
			_controlIndex = num;
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("FindSettingWindow_Title"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private void LoadControls(DependencyObject parent)
	{
		if (_settingControls != null)
		{
			return;
		}
		try
		{
			_settingControls = WindowUtils.GetLogicalTreeControls(parent);
			for (int i = 0; i < _settingControls.Count; i++)
			{
				(string setting, Control control) item = _settingControls[i];
				string item2 = _profileSettings.FirstOrDefault(((string setting, string profileProperty) x) => x.profileProperty.Equals(item.setting, StringComparison.OrdinalIgnoreCase)).setting;
				if (item2 != null && !item2.Equals(item.setting, StringComparison.OrdinalIgnoreCase))
				{
					_settingControls[i] = (item2, item.control);
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("FindSettingWindow_Title"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void LoadSettings(ServerProfile profile)
	{
		if (_profileSettings != null)
		{
			return;
		}
		try
		{
			_profileSettings = new List<(string, string)>();
			foreach (PropertyInfo item in (from f in profile?.GetType().GetProperties()
				where f.IsDefined(typeof(BaseIniFileEntryAttribute), inherit: false)
				select f))
			{
				foreach (BaseIniFileEntryAttribute item2 in item.GetCustomAttributes(typeof(BaseIniFileEntryAttribute), inherit: false).OfType<BaseIniFileEntryAttribute>())
				{
					_profileSettings.Add((string.IsNullOrWhiteSpace(item2.Key) ? item.Name : item2.Key, item.Name));
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("FindSettingWindow_Title"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void FindSettingString_SourceUpdated(object sender, DataTransferEventArgs e)
	{
		_serverSettingsControl.UnselectControl();
		_controlIndex = -1;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/findsettingwindow.xaml", UriKind.Relative);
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
			FindSetting = (FindSettingWindow)target;
			break;
		case 2:
			FindSettingTextbox = (TextBox)target;
			FindSettingTextbox.SourceUpdated += FindSettingString_SourceUpdated;
			break;
		case 3:
			((Button)target).Click += Find_Click;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
