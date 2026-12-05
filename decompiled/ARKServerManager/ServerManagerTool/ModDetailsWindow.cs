using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Navigation;
using NLog;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Lib;
using ServerManagerTool.Lib.Model;
using ServerManagerTool.Utils;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class ModDetailsWindow : Window, IComponentConnector, IStyleConnector
{
	private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

	public EventHandler<ProfileEventArgs> SavePerformed;

	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	private readonly ServerProfile _profile;

	private WorkshopFilesWindow _workshopFilesWindow;

	public static readonly DependencyProperty ModDetailsProperty = DependencyProperty.Register("ModDetails", typeof(ModDetailList), typeof(ModDetailsWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty ModDetailsChangedProperty = DependencyProperty.Register("ModDetailsChanged", typeof(bool), typeof(ModDetailsWindow), new PropertyMetadata(false));

	public static readonly DependencyProperty ModDetailsViewProperty = DependencyProperty.Register("ModDetailsView", typeof(ICollectionView), typeof(ModDetailsWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty ModDetailsFilterStringProperty = DependencyProperty.Register("ModDetailsFilterString", typeof(string), typeof(ModDetailsWindow), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ModDetailsStatusMessageProperty = DependencyProperty.Register("ModDetailsStatusMessage", typeof(string), typeof(ModDetailsWindow), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty WorkshopFilesProperty = DependencyProperty.Register("WorkshopFiles", typeof(WorkshopFileList), typeof(ModDetailsWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty DraggedItemProperty = DependencyProperty.Register("DraggedItem", typeof(ModDetail), typeof(ModDetailsWindow), new PropertyMetadata(null));

	internal ModDetailsWindow ModDetailsUI;

	internal TextBox ModDetailsFilterStringTextBox;

	internal DataGrid ModDetailsGrid;

	internal Popup popup;

	private bool _contentLoaded;

	public ModDetailList ModDetails
	{
		get
		{
			return GetValue(ModDetailsProperty) as ModDetailList;
		}
		set
		{
			SetValue(ModDetailsProperty, value);
			ModDetailsView = CollectionViewSource.GetDefaultView(ModDetails);
			ModDetailsView.Filter = Filter;
			if (_workshopFilesWindow != null)
			{
				_workshopFilesWindow.UpdateModDetailsList(value);
			}
		}
	}

	public bool ModDetailsChanged
	{
		get
		{
			return (bool)GetValue(ModDetailsChangedProperty);
		}
		set
		{
			SetValue(ModDetailsChangedProperty, value);
		}
	}

	public ICollectionView ModDetailsView
	{
		get
		{
			return GetValue(ModDetailsViewProperty) as ICollectionView;
		}
		set
		{
			SetValue(ModDetailsViewProperty, value);
		}
	}

	public string ModDetailsFilterString
	{
		get
		{
			return (string)GetValue(ModDetailsFilterStringProperty);
		}
		set
		{
			SetValue(ModDetailsFilterStringProperty, value);
		}
	}

	public string ModDetailsStatusMessage
	{
		get
		{
			return (string)GetValue(ModDetailsStatusMessageProperty);
		}
		set
		{
			SetValue(ModDetailsStatusMessageProperty, value);
		}
	}

	public WorkshopFileList WorkshopFiles
	{
		get
		{
			return GetValue(WorkshopFilesProperty) as WorkshopFileList;
		}
		set
		{
			SetValue(WorkshopFilesProperty, value);
		}
	}

	public ModDetail DraggedItem
	{
		get
		{
			return (ModDetail)GetValue(DraggedItemProperty);
		}
		set
		{
			SetValue(DraggedItemProperty, value);
		}
	}

	public bool IsDragging { get; set; }

	public ModDetailsWindow(ServerProfile profile)
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		_profile = profile;
		base.Title = string.Format(_globalizer.GetResourceString("ModDetails_ProfileTitle"), _profile?.ProfileName);
		base.DataContext = this;
	}

	private async void Window_Loaded(object sender, RoutedEventArgs e)
	{
		_ = 1;
		try
		{
			WorkshopFiles = await LoadWorkshopItemsAsync();
			await LoadModsFromProfile();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ModDetails_Load_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void Window_Closing(object sender, CancelEventArgs e)
	{
		if (ModDetailsChanged && MessageBox.Show(_globalizer.GetResourceString("ModDetails_Unsaved_Label"), _globalizer.GetResourceString("ModDetails_Unsaved_Title"), MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.No)
		{
			e.Cancel = true;
		}
	}

	private async void ModDetails_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		Cursor cursor = base.Cursor;
		try
		{
			ModDetailsChanged = true;
			if (e.Action == NotifyCollectionChangedAction.Add)
			{
				Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
				await Task.Delay(500);
				await LoadModsFromList();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ModDetails_Refresh_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private async void WorkshopFilesWindow_Closed(object sender, EventArgs e)
	{
		_workshopFilesWindow = null;
		Activate();
		try
		{
			WorkshopFiles = await LoadWorkshopItemsAsync();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ModDetails_Load_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void Mod_RequestNavigate(object sender, RequestNavigateEventArgs e)
	{
		Process.Start(new ProcessStartInfo(((ModDetail)((Hyperlink)e.Source).DataContext).ModUrl));
		e.Handled = true;
	}

	private void AddMods_Click(object sender, RoutedEventArgs e)
	{
		if (_workshopFilesWindow == null)
		{
			_workshopFilesWindow = new WorkshopFilesWindow(this, _profile);
			_workshopFilesWindow.Owner = this;
			_workshopFilesWindow.Closed += WorkshopFilesWindow_Closed;
			_workshopFilesWindow.Show();
		}
	}

	private async void LoadMods_Click(object sender, RoutedEventArgs e)
	{
		if (_profile == null)
		{
			return;
		}
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			await LoadModsFromServerFolder();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ModDetails_Load_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private void MoveModDown_Click(object sender, RoutedEventArgs e)
	{
		ModDetail mod = (ModDetail)((Button)e.Source).DataContext;
		ModDetails.MoveDown(mod);
	}

	private void MoveModUp_Click(object sender, RoutedEventArgs e)
	{
		ModDetail mod = (ModDetail)((Button)e.Source).DataContext;
		ModDetails.MoveUp(mod);
	}

	private void OpenModFolder_Click(object sender, RoutedEventArgs e)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(_profile.InstallDirectory, Config.Default.ServerModsRelativePath));
		Process.Start("explorer.exe", directoryInfo.FullName);
	}

	private async void PurgeModsFolder_Click(object sender, RoutedEventArgs e)
	{
		if (_profile == null)
		{
			return;
		}
		Cursor cursor = base.Cursor;
		try
		{
			if (MessageBox.Show(_globalizer.GetResourceString("ModDetails_Purge_Label"), _globalizer.GetResourceString("ModDetails_Purge_Title"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
				await Task.Delay(500);
				PurgeModsFromServerFolder(out var folderCount, out var fileCount);
				MessageBox.Show(_globalizer.GetResourceString("ModDetails_Purge_SuccessLabel").Replace("{folderCount}", folderCount.ToString()).Replace("{fileCount}", fileCount.ToString()), _globalizer.GetResourceString("ModDetails_Purge_Title"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ModDetails_Purge_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private async void RefreshMods_Click(object sender, RoutedEventArgs e)
	{
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			await LoadModsFromList();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ModDetails_Refresh_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private async void ReloadMods_Click(object sender, RoutedEventArgs e)
	{
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			await LoadModsFromProfile();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ModDetails_Reload_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private void RemoveMod_Click(object sender, RoutedEventArgs e)
	{
		ModDetail mod = (ModDetail)((Button)e.Source).DataContext;
		ModDetails.Remove(mod);
	}

	private void RemoveAllMods_Click(object sender, RoutedEventArgs e)
	{
		ModDetails.Clear();
	}

	private async void SaveMods_Click(object sender, RoutedEventArgs e)
	{
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			if (ModDetails.AnyUnknownModTypes && MessageBox.Show(_globalizer.GetResourceString("ModDetails_Save_UnknownLabel"), _globalizer.GetResourceString("ModDetails_Save_UnknownTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
			if (ModDetails.GetModStrings(out var mapString, out var totalConversionString, out var modIdString))
			{
				if (mapString != null)
				{
					_profile.ServerMap = mapString;
				}
				else if (_profile.ServerMap.Contains('/'))
				{
					_profile.ServerMap = string.Empty;
				}
				if (string.IsNullOrWhiteSpace(totalConversionString))
				{
					if (!ModUtils.IsOfficialMod(_profile.TotalConversionModId))
					{
						_profile.TotalConversionModId = string.Empty;
					}
				}
				else
				{
					_profile.TotalConversionModId = totalConversionString;
				}
				_profile.ServerModIds = modIdString ?? string.Empty;
			}
			await LoadModsFromProfile();
			OnSavePerformed();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("ModDetails_Save_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private void SaveModDetails_Click(object sender, RoutedEventArgs e)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		foreach (ModDetail modDetail in ModDetails)
		{
			text = text + text2 + modDetail.Title + " (" + modDetail.ModId + ")" + Environment.NewLine + modDetail.ModUrl;
			text2 = Environment.NewLine;
		}
		CommandLineWindow commandLineWindow = new CommandLineWindow(text);
		commandLineWindow.OutputTextWrapping = TextWrapping.NoWrap;
		commandLineWindow.Height = 500.0;
		commandLineWindow.Title = _globalizer.GetResourceString("ModDetails_Clipboard_SaveTitle");
		commandLineWindow.Owner = Window.GetWindow(this);
		commandLineWindow.ShowDialog();
	}

	private async void WriteTimestampMod_Click(object sender, RoutedEventArgs e)
	{
		ModDetail mod = (ModDetail)((Button)e.Source).DataContext;
		if (mod == null || MessageBox.Show(_globalizer.GetResourceString("ModDetails_WriteTimestamp_ConfirmLabel"), _globalizer.GetResourceString("ModDetails_WriteTimestamp_ConfirmTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			string latestModTimeFile = ModUtils.GetLatestModTimeFile(_profile?.InstallDirectory, mod.ModId);
			string contents = mod?.TimeUpdated.ToString() ?? string.Empty;
			File.WriteAllText(latestModTimeFile, contents);
			mod.PopulateExtended(Path.Combine(_profile.InstallDirectory, Config.Default.ServerModsRelativePath));
			ModDetailsView?.Refresh();
		}
		catch (DirectoryNotFoundException)
		{
			MessageBox.Show(_globalizer.GetResourceString("ModDetails_WriteTimestamp_FailedLabel"), _globalizer.GetResourceString("ModDetails_WriteTimestamp_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		catch (Exception ex2)
		{
			MessageBox.Show(ex2.Message, _globalizer.GetResourceString("ModDetails_WriteTimestamp_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	protected void OnSavePerformed()
	{
		SavePerformed?.Invoke(this, new ProfileEventArgs(_profile));
	}

	public int SelectedRowIndex()
	{
		return ModDetailsGrid.SelectedIndex;
	}

	private async Task LoadModsFromList()
	{
		List<string> modIdList = new List<string>();
		modIdList.AddRange(ModDetails.Select((ModDetail m) => m.ModId));
		modIdList = ModUtils.ValidateModList(modIdList);
		PublishedFileDetailsResponse publishedFileDetailsResponse = await Task.Run(() => SteamUtils.GetSteamModDetails(modIdList));
		WorkshopFileList workshopFiles = WorkshopFiles;
		string modsRootFolder = Path.Combine(_profile.InstallDirectory, Config.Default.ServerModsRelativePath);
		ModDetailList modDetails = ModDetailList.GetModDetails(modIdList, modsRootFolder, workshopFiles, publishedFileDetailsResponse);
		UpdateModDetailsList(modDetails);
		ModDetailsStatusMessage = ((modDetails.Count > 0 && publishedFileDetailsResponse?.publishedfiledetails == null) ? _globalizer.GetResourceString("ModDetails_ModDetailFetchFailed_Label") : string.Empty);
		ModDetailsChanged = true;
	}

	private async Task LoadModsFromProfile()
	{
		List<string> modIdList = new List<string>();
		string profileMapModId = ServerProfile.GetProfileMapModId(_profile);
		if (!string.IsNullOrWhiteSpace(profileMapModId))
		{
			modIdList.Add(profileMapModId);
		}
		if (!string.IsNullOrWhiteSpace(_profile.TotalConversionModId))
		{
			modIdList.Add(_profile.TotalConversionModId);
		}
		modIdList.AddRange(ModUtils.GetModIdList(_profile.ServerModIds));
		modIdList = ModUtils.ValidateModList(modIdList);
		PublishedFileDetailsResponse publishedFileDetailsResponse = await Task.Run(() => SteamUtils.GetSteamModDetails(modIdList));
		WorkshopFileList workshopFiles = WorkshopFiles;
		string modsRootFolder = Path.Combine(_profile.InstallDirectory, Config.Default.ServerModsRelativePath);
		ModDetailList modDetails = ModDetailList.GetModDetails(modIdList, modsRootFolder, workshopFiles, publishedFileDetailsResponse);
		UpdateModDetailsList(modDetails);
		ModDetailsStatusMessage = ((modDetails.Count > 0 && publishedFileDetailsResponse?.publishedfiledetails == null) ? _globalizer.GetResourceString("ModDetails_ModDetailFetchFailed_Label") : string.Empty);
		ModDetailsChanged = false;
	}

	private async Task LoadModsFromServerFolder()
	{
		List<string> modIdList = new List<string>();
		FileInfo[] files = new DirectoryInfo(Path.Combine(_profile.InstallDirectory, Config.Default.ServerModsRelativePath)).GetFiles("*.mod");
		for (int i = 0; i < files.Length; i++)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(files[i].Name);
			if (!ModUtils.IsOfficialMod(fileNameWithoutExtension))
			{
				modIdList.Add(fileNameWithoutExtension);
			}
		}
		modIdList = ModUtils.ValidateModList(modIdList);
		PublishedFileDetailsResponse publishedFileDetailsResponse = await Task.Run(() => SteamUtils.GetSteamModDetails(modIdList));
		WorkshopFileList workshopFiles = WorkshopFiles;
		string modsRootFolder = Path.Combine(_profile.InstallDirectory, Config.Default.ServerModsRelativePath);
		ModDetailList modDetails = ModDetailList.GetModDetails(modIdList, modsRootFolder, workshopFiles, publishedFileDetailsResponse);
		UpdateModDetailsList(modDetails);
		ModDetailsStatusMessage = ((modDetails.Count > 0 && publishedFileDetailsResponse?.publishedfiledetails == null) ? _globalizer.GetResourceString("ModDetails_ModDetailFetchFailed_Label") : string.Empty);
		ModDetailsChanged = true;
	}

	private async Task<WorkshopFileList> LoadWorkshopItemsAsync()
	{
		WorkshopFileDetailResponse localCache = null;
		string arg = (_profile.SOTF_Enabled ? Config.Default.AppId_SotF : Config.Default.AppId);
		string workshopCacheFile = string.Format(Config.Default.WorkshopCacheFile, arg);
		await Task.Run(delegate
		{
			string file = Path.Combine(Config.Default.DataDir, workshopCacheFile);
			localCache = WorkshopFileDetailResponse.Load(file);
		});
		return WorkshopFileList.GetList(localCache);
	}

	private void PurgeModsFromServerFolder(out int folderCount, out int fileCount)
	{
		folderCount = 0;
		fileCount = 0;
		List<string> list = ModDetails.Select((ModDetail m) => m.ModId).ToList();
		DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(_profile.InstallDirectory, Config.Default.ServerModsRelativePath));
		if (!Directory.Exists(directoryInfo.FullName))
		{
			return;
		}
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		foreach (DirectoryInfo directoryInfo2 in directories)
		{
			string name = directoryInfo2.Name;
			if (!ModUtils.IsOfficialMod(name) && !list.Contains(name))
			{
				directoryInfo2.Delete(recursive: true);
				folderCount++;
			}
		}
		FileInfo[] files = directoryInfo.GetFiles("*.mod");
		foreach (FileInfo fileInfo in files)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileInfo.Name);
			if (!ModUtils.IsOfficialMod(fileNameWithoutExtension) && !list.Contains(fileNameWithoutExtension))
			{
				fileInfo.Delete();
				fileCount++;
			}
		}
	}

	private void UpdateModDetailsList(ModDetailList modDetails)
	{
		if (ModDetails != null)
		{
			ModDetails.CollectionChanged -= ModDetails_CollectionChanged;
		}
		ModDetails = modDetails ?? new ModDetailList();
		if (ModDetails != null)
		{
			ModDetails.CollectionChanged += ModDetails_CollectionChanged;
		}
		ModDetailsView?.Refresh();
	}

	private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		DataGridCell dataGridCell = WindowUtils.TryFindFromPoint<DataGridCell>((UIElement)sender, e.GetPosition(ModDetailsGrid));
		if (dataGridCell != null && !(dataGridCell.Column is DataGridTemplateColumn))
		{
			DataGridRow dataGridRow = WindowUtils.TryFindFromPoint<DataGridRow>((UIElement)sender, e.GetPosition(ModDetailsGrid));
			if (dataGridRow != null)
			{
				IsDragging = true;
				DraggedItem = (ModDetail)dataGridRow.Item;
			}
		}
	}

	private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (!IsDragging)
		{
			if (popup.IsOpen)
			{
				popup.IsOpen = false;
			}
			return;
		}
		ModDetail modDetail = (ModDetail)ModDetailsGrid.SelectedItem;
		if (modDetail == null || DraggedItem != modDetail)
		{
			int newIndex = ModDetails.IndexOf(modDetail);
			ModDetails.Move(DraggedItem, newIndex);
			ModDetailsGrid.SelectedItem = DraggedItem;
		}
		ResetDragDrop();
	}

	private void OnMouseMove(object sender, MouseEventArgs e)
	{
		if (!IsDragging || e.LeftButton != MouseButtonState.Pressed)
		{
			if (popup.IsOpen)
			{
				popup.IsOpen = false;
			}
			return;
		}
		if (!popup.IsOpen)
		{
			ModDetailsGrid.IsReadOnly = true;
			popup.IsOpen = true;
		}
		Size size = new Size(popup.ActualWidth, popup.ActualHeight);
		popup.PlacementRectangle = new Rect(e.GetPosition(this), size);
		Point position = e.GetPosition(ModDetailsGrid);
		DataGridRow dataGridRow = WindowUtils.TryFindFromPoint<DataGridRow>(ModDetailsGrid, position);
		if (dataGridRow != null)
		{
			ModDetailsGrid.SelectedItem = dataGridRow.Item;
		}
	}

	private void ResetDragDrop()
	{
		IsDragging = false;
		popup.IsOpen = false;
		ModDetailsGrid.IsReadOnly = false;
	}

	private void FilterMods_Click(object sender, RoutedEventArgs e)
	{
		ModDetailsView?.Refresh();
	}

	public bool Filter(object obj)
	{
		if (!(obj is ModDetail modDetail))
		{
			return false;
		}
		string value = ModDetailsFilterString.ToLower();
		if (string.IsNullOrWhiteSpace(value))
		{
			return true;
		}
		if (!modDetail.ModId.Contains(value))
		{
			return modDetail.TitleFilterString.Contains(value);
		}
		return true;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/moddetailswindow.xaml", UriKind.Relative);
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
			ModDetailsUI = (ModDetailsWindow)target;
			ModDetailsUI.Loaded += Window_Loaded;
			ModDetailsUI.Closing += Window_Closing;
			break;
		case 2:
			((Grid)target).MouseLeftButtonUp += OnMouseLeftButtonUp;
			((Grid)target).MouseMove += OnMouseMove;
			break;
		case 3:
			((Button)target).Click += SaveMods_Click;
			break;
		case 4:
			((Button)target).Click += AddMods_Click;
			break;
		case 5:
			((Button)target).Click += RemoveAllMods_Click;
			break;
		case 6:
			((Button)target).Click += RefreshMods_Click;
			break;
		case 7:
			((Button)target).Click += ReloadMods_Click;
			break;
		case 8:
			((Button)target).Click += LoadMods_Click;
			break;
		case 9:
			((Button)target).Click += PurgeModsFolder_Click;
			break;
		case 10:
			((Button)target).Click += SaveModDetails_Click;
			break;
		case 11:
			((Button)target).Click += OpenModFolder_Click;
			break;
		case 12:
			ModDetailsFilterStringTextBox = (TextBox)target;
			break;
		case 13:
			((Button)target).Click += FilterMods_Click;
			break;
		case 14:
			ModDetailsGrid = (DataGrid)target;
			ModDetailsGrid.PreviewMouseLeftButtonDown += OnMouseLeftButtonDown;
			break;
		case 20:
			popup = (Popup)target;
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
		case 15:
			((Hyperlink)target).RequestNavigate += Mod_RequestNavigate;
			break;
		case 16:
			((Button)target).Click += MoveModUp_Click;
			break;
		case 17:
			((Button)target).Click += MoveModDown_Click;
			break;
		case 18:
			((Button)target).Click += RemoveMod_Click;
			break;
		case 19:
			((Button)target).Click += WriteTimestampMod_Click;
			break;
		}
	}
}
