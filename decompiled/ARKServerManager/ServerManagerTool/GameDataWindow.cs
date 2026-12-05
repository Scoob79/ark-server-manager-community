using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Microsoft.WindowsAPICodePack.Dialogs;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Lib;
using ServerManagerTool.Lib.ViewModel;
using ServerManagerTool.Utils;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class GameDataWindow : Window, IComponentConnector, IStyleConnector
{
	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	public static readonly DependencyProperty GameDataFilesProperty = DependencyProperty.Register("GameDataFiles", typeof(GameDataFileList), typeof(GameDataWindow), new PropertyMetadata(null));

	private bool _contentLoaded;

	public GameDataFileList GameDataFiles
	{
		get
		{
			return GetValue(GameDataFilesProperty) as GameDataFileList;
		}
		set
		{
			SetValue(GameDataFilesProperty, value);
		}
	}

	public GameDataWindow()
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		GameDataFiles = new GameDataFileList();
		base.DataContext = this;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			ReloadGameDataFiles();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("GameDataWindow_LoadErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void AddGameData_Click(object sender, RoutedEventArgs e)
	{
		CommonOpenFileDialog commonOpenFileDialog = new CommonOpenFileDialog();
		commonOpenFileDialog.Title = GlobalizedApplication.Instance.GetResourceString("GameDataWindow_AddDialogTitle");
		commonOpenFileDialog.DefaultExtension = GlobalizedApplication.Instance.GetResourceString("GameDataWindow_GameDataDefaultExtension");
		commonOpenFileDialog.Filters.Add(new CommonFileDialogFilter(GlobalizedApplication.Instance.GetResourceString("GameDataWindow_AddFilterLabel"), GlobalizedApplication.Instance.GetResourceString("GameDataWindow_AddFilterExtension")));
		if (commonOpenFileDialog == null || commonOpenFileDialog.ShowDialog(this) != CommonFileDialogResult.Ok)
		{
			return;
		}
		try
		{
			AddGameDataFile(GameData.UserDataFolder, commonOpenFileDialog.FileName);
			GameData.Reload();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("GameDataWindow_AddErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void ClearGameData_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("GameDataWindow_ClearLabel"), _globalizer.GetResourceString("GameDataWindow_ClearTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			if (!GameData.UserDataFolder.Equals(GameData.MainDataFolder, StringComparison.OrdinalIgnoreCase))
			{
				DeleteAllGameDataFiles(GameData.UserDataFolder);
			}
			GameData.Reload();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("GameDataWindow_ClearErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void OpenGameDataFolder_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!Directory.Exists(GameData.UserDataFolder))
			{
				Directory.CreateDirectory(GameData.UserDataFolder);
			}
			Process.Start("explorer.exe", GameData.UserDataFolder);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("GameDataWindow_OpenErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void GameDataForum_Click(object sender, RoutedEventArgs e)
	{
		Process.Start(Config.Default.GameDataUrl);
	}

	private void ReloadGameData_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			ReloadGameDataFiles();
			GameData.Reload();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("GameDataWindow_LoadErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void RemoveGameData_Click(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show(_globalizer.GetResourceString("GameDataWindow_DeleteLabel"), _globalizer.GetResourceString("GameDataWindow_DeleteTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			GameDataFile gameDataFile = (GameDataFile)((Button)e.Source).DataContext;
			DeleteGameDataFile(gameDataFile.File, updateList: true);
			GameData.Reload();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("GameDataWindow_DeleteErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void ValidateGameData_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			ValidateAllGameDataFiles(GameData.UserDataFolder);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("GameDataWindow_ClearErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void AddGameDataFile(string folder, string gameDataFile)
	{
		if (!string.IsNullOrWhiteSpace(folder))
		{
			if (!Directory.Exists(folder))
			{
				Directory.CreateDirectory(folder);
			}
			string text = Path.Combine(folder, Path.GetFileName(gameDataFile) ?? "");
			if (File.Exists(text))
			{
				throw new Exception(_globalizer.GetResourceString("GameDataWindow_ExistingFileErrorLabel"));
			}
			ValidateGameDataFile(gameDataFile);
			File.Copy(gameDataFile, text, overwrite: true);
			LoadGameDataFile(text, isUserData: true);
		}
	}

	private void DeleteAllGameDataFiles(string folder)
	{
		if (!string.IsNullOrWhiteSpace(folder) && Directory.Exists(folder))
		{
			string[] files = Directory.GetFiles(folder, "*." + GlobalizedApplication.Instance.GetResourceString("GameDataWindow_GameDataDefaultExtension"));
			foreach (string file in files)
			{
				DeleteGameDataFile(file, updateList: false);
			}
			LoadGameDataFiles(GameData.UserDataFolder, isUserData: true, ClearExisting: true);
			LoadGameDataFiles(GameData.MainDataFolder, isUserData: false, ClearExisting: false);
		}
	}

	private void DeleteGameDataFile(string file, bool updateList)
	{
		if (string.IsNullOrWhiteSpace(file) || !File.Exists(file))
		{
			return;
		}
		File.Delete(file);
		if (!updateList)
		{
			return;
		}
		foreach (GameDataFile item in GameDataFiles.Where((GameDataFile f) => f.File == file).ToList())
		{
			GameDataFiles.Remove(item);
		}
	}

	private void LoadGameDataFile(string file, bool isUserData)
	{
		if (!string.IsNullOrWhiteSpace(file) && File.Exists(file))
		{
			BaseGameData baseGameData = null;
			try
			{
				baseGameData = BaseGameData.Load(file);
			}
			catch
			{
			}
			GameDataFile item = new GameDataFile
			{
				CreatedDate = (baseGameData?.Created ?? DateTime.MinValue),
				File = file,
				FileName = (string.IsNullOrWhiteSpace(file) ? string.Empty : Path.GetFileNameWithoutExtension(file)),
				IsUserData = isUserData,
				Version = (baseGameData?.Version ?? "0.0.0"),
				HasError = (baseGameData == null)
			};
			GameDataFiles.Add(item);
		}
	}

	private void LoadGameDataFiles(string folder, bool isUserData, bool ClearExisting)
	{
		if (ClearExisting)
		{
			GameDataFiles.Clear();
		}
		if (!string.IsNullOrWhiteSpace(folder) && Directory.Exists(folder))
		{
			string[] files = Directory.GetFiles(folder, "*." + GlobalizedApplication.Instance.GetResourceString("GameDataWindow_GameDataDefaultExtension"));
			foreach (string file in files)
			{
				LoadGameDataFile(file, isUserData);
			}
		}
	}

	private void ReloadGameDataFiles()
	{
		if (!GameData.UserDataFolder.Equals(GameData.MainDataFolder, StringComparison.OrdinalIgnoreCase))
		{
			LoadGameDataFiles(GameData.UserDataFolder, isUserData: true, ClearExisting: true);
		}
		LoadGameDataFiles(GameData.MainDataFolder, isUserData: false, ClearExisting: false);
	}

	private void ValidateAllGameDataFiles(string folder)
	{
		if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
		{
			MessageBox.Show(_globalizer.GetResourceString("GameDataWindow_ValidateSuccessLabel"), _globalizer.GetResourceString("GameDataWindow_ValidateSuccessTitle"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		string[] files = Directory.GetFiles(folder, "*." + GlobalizedApplication.Instance.GetResourceString("GameDataWindow_GameDataDefaultExtension"));
		List<string> list = new List<string>();
		string[] array = files;
		foreach (string text in array)
		{
			try
			{
				ValidateGameDataFile(text);
			}
			catch (Exception ex)
			{
				list.Add(Path.GetFileNameWithoutExtension(text) + " - " + ex.Message);
			}
		}
		if (list.Count > 0)
		{
			CommandLineWindow commandLineWindow = new CommandLineWindow(_globalizer.GetResourceString("GameDataWindow_ValidateErrorLabel") + Environment.NewLine + string.Join(Environment.NewLine, list));
			commandLineWindow.OutputTextWrapping = TextWrapping.NoWrap;
			commandLineWindow.Height = 300.0;
			commandLineWindow.Width = 600.0;
			commandLineWindow.Title = _globalizer.GetResourceString("GameDataWindow_ValidateErrorTitle");
			commandLineWindow.Owner = this;
			commandLineWindow.ShowDialog();
		}
		else
		{
			MessageBox.Show(_globalizer.GetResourceString("GameDataWindow_ValidateSuccessLabel"), _globalizer.GetResourceString("GameDataWindow_ValidateSuccessTitle"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void ValidateGameDataFile(string file)
	{
		if (!string.IsNullOrWhiteSpace(file) && File.Exists(file))
		{
			MainGameData mainGameData = null;
			try
			{
				mainGameData = MainGameData.Load(file, isUserData: true);
			}
			catch (Exception innerException)
			{
				throw new Exception(_globalizer.GetResourceString("GameDataWindow_ValidateErrorMessage"), innerException);
			}
			if (mainGameData == null)
			{
				throw new Exception(_globalizer.GetResourceString("GameDataWindow_ValidateErrorMessage"));
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/gamedatawindow.xaml", UriKind.Relative);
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
			((GameDataWindow)target).Loaded += Window_Loaded;
			break;
		case 2:
			((Button)target).Click += AddGameData_Click;
			break;
		case 3:
			((Button)target).Click += ClearGameData_Click;
			break;
		case 4:
			((Button)target).Click += ReloadGameData_Click;
			break;
		case 5:
			((Button)target).Click += ValidateGameData_Click;
			break;
		case 6:
			((Button)target).Click += OpenGameDataFolder_Click;
			break;
		case 7:
			((Button)target).Click += GameDataForum_Click;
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
		if (connectionId == 8)
		{
			((Button)target).Click += RemoveGameData_Click;
		}
	}
}
