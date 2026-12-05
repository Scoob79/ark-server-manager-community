using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ServerManagerTool.Common.Utils;
using WPFSharp.Globalizer;

namespace ServerManagerTool.Windows;

public class DataDirectoryWindow : Window, IComponentConnector
{
	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	public static readonly DependencyProperty DriveInformationProperty = DependencyProperty.Register("DriveInformation", typeof(List<DriveInfoDisplay>), typeof(DataDirectoryWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty FolderNameProperty = DependencyProperty.Register("FolderName", typeof(string), typeof(DataDirectoryWindow), new PropertyMetadata(null));

	internal DataDirectoryWindow DataDirectory;

	internal ListBox DriveSelectionListBox;

	internal TextBox FolderNameTextBox;

	private bool _contentLoaded;

	public List<DriveInfoDisplay> DriveInformation
	{
		get
		{
			return (List<DriveInfoDisplay>)GetValue(DriveInformationProperty);
		}
		set
		{
			SetValue(DriveInformationProperty, value);
		}
	}

	public string FolderName
	{
		get
		{
			return (string)GetValue(FolderNameProperty);
		}
		set
		{
			SetValue(FolderNameProperty, value);
		}
	}

	public DataDirectoryWindow()
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		PopulateDriveInformation();
	}

	private void PopulateDriveInformation()
	{
		FolderName = Config.Default.DefaultDataDirectoryName;
		DriveInformation = (from d in DriveInfo.GetDrives()
			where d.IsReady && d.DriveType == DriveType.Fixed
			select new DriveInfoDisplay(d)).ToList();
		string text = Path.GetPathRoot(Assembly.GetEntryAssembly().Location);
		if (!text.EndsWith("\\"))
		{
			text += "\\";
		}
		foreach (DriveInfoDisplay item in DriveInformation)
		{
			if (item.DriveInfo.RootDirectory.FullName.Equals(text))
			{
				DriveSelectionListBox.SelectedItem = item;
				break;
			}
		}
	}

	private void Ok_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			if (CreateDataDirectory() == MessageBoxResult.Yes)
			{
				MessageBox.Show(_globalizer.GetResourceString("DataDirectory_RestartLabel"), _globalizer.GetResourceString("DataDirectory_RestartTitle"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
				base.DialogResult = true;
				Close();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("DataDirectory_ErrorTitle"));
		}
	}

	private void Refresh_Click(object sender, RoutedEventArgs e)
	{
		PopulateDriveInformation();
	}

	private MessageBoxResult CreateDataDirectory()
	{
		if (!(DriveSelectionListBox.SelectedItem is DriveInfoDisplay driveInfoDisplay))
		{
			return MessageBoxResult.None;
		}
		char[] invalidCharacters = Path.GetInvalidFileNameChars();
		if (string.IsNullOrWhiteSpace(FolderName) || FolderName.Any((char c) => invalidCharacters.Contains(c)))
		{
			throw new Exception(_globalizer.GetResourceString("DataDirectory_FolderErrorLabel"));
		}
		string text = Path.Combine(driveInfoDisplay.DriveInfo.RootDirectory.FullName, FolderName);
		MessageBoxResult num = MessageBox.Show(string.Format(_globalizer.GetResourceString("Application_DataDirectory_ConfirmLabel"), Path.Combine(text, Config.Default.ProfilesDir), Path.Combine(text, Config.Default.SteamCmdDir)), _globalizer.GetResourceString("Application_DataDirectory_ConfirmTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question);
		if (num == MessageBoxResult.Yes)
		{
			if (text.EndsWith("\\"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			Config.Default.DataDir = text;
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/datadirectorywindow.xaml", UriKind.Relative);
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
			DataDirectory = (DataDirectoryWindow)target;
			break;
		case 2:
			DriveSelectionListBox = (ListBox)target;
			break;
		case 3:
			FolderNameTextBox = (TextBox)target;
			break;
		case 4:
			((Button)target).Click += Refresh_Click;
			break;
		case 5:
			((Button)target).Click += Ok_Click;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
