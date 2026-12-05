using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Lib;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class WorldSaveRestoreWindow : Window, IComponentConnector, IStyleConnector
{
	public class WorldSaveFileList : SortableObservableCollection<WorldSaveFile>
	{
		public new void Add(WorldSaveFile item)
		{
			if (item != null && !this.Any((WorldSaveFile m) => m.FileName.Equals(item.FileName)))
			{
				base.Add(item);
			}
		}

		public override string ToString()
		{
			return string.Format("{0} - {1}", "WorldSaveFile", base.Count);
		}
	}

	public class WorldSaveFile : DependencyObject
	{
		public static readonly DependencyProperty CreatedDateProperty = DependencyProperty.Register("CreatedDate", typeof(DateTime), typeof(WorldSaveFile), new PropertyMetadata(DateTime.MinValue));

		public static readonly DependencyProperty FileProperty = DependencyProperty.Register("File", typeof(string), typeof(WorldSaveFile), new PropertyMetadata(string.Empty));

		public static readonly DependencyProperty FileNameProperty = DependencyProperty.Register("FileName", typeof(string), typeof(WorldSaveFile), new PropertyMetadata(string.Empty));

		public static readonly DependencyProperty FileSizeProperty = DependencyProperty.Register("FileSize", typeof(long), typeof(WorldSaveFile), new PropertyMetadata());

		public static readonly DependencyProperty UpdatedDateProperty = DependencyProperty.Register("UpdatedDate", typeof(DateTime), typeof(WorldSaveFile), new PropertyMetadata(DateTime.MinValue));

		public static readonly DependencyProperty IsActiveFileProperty = DependencyProperty.Register("IsActiveFile", typeof(bool), typeof(WorldSaveFile), new PropertyMetadata(false));

		public static readonly DependencyProperty IsArchiveFileProperty = DependencyProperty.Register("IsArchiveFile", typeof(bool), typeof(WorldSaveFile), new PropertyMetadata(false));

		public DateTime CreatedDate
		{
			get
			{
				return (DateTime)GetValue(CreatedDateProperty);
			}
			set
			{
				SetValue(CreatedDateProperty, value);
			}
		}

		public string File
		{
			get
			{
				return (string)GetValue(FileProperty);
			}
			set
			{
				SetValue(FileProperty, value);
			}
		}

		public string FileName
		{
			get
			{
				return (string)GetValue(FileNameProperty);
			}
			set
			{
				SetValue(FileNameProperty, value);
			}
		}

		public long FileSize
		{
			get
			{
				return (long)GetValue(FileSizeProperty);
			}
			set
			{
				SetValue(FileSizeProperty, value);
			}
		}

		public DateTime UpdatedDate
		{
			get
			{
				return (DateTime)GetValue(UpdatedDateProperty);
			}
			set
			{
				SetValue(UpdatedDateProperty, value);
			}
		}

		public bool IsActiveFile
		{
			get
			{
				return (bool)GetValue(IsActiveFileProperty);
			}
			set
			{
				SetValue(IsActiveFileProperty, value);
			}
		}

		public bool IsArchiveFile
		{
			get
			{
				return (bool)GetValue(IsArchiveFileProperty);
			}
			set
			{
				SetValue(IsArchiveFileProperty, value);
			}
		}

		public override string ToString()
		{
			return FileName;
		}
	}

	public class WorldSaveFileComparer : IComparer<WorldSaveFile>
	{
		public int Compare(WorldSaveFile x, WorldSaveFile y)
		{
			if (x == null && y == null)
			{
				return 0;
			}
			if (x == null)
			{
				return 1;
			}
			if (y == null)
			{
				return -1;
			}
			if (x.IsActiveFile && y.IsActiveFile)
			{
				if (x.UpdatedDate == y.UpdatedDate)
				{
					return 0;
				}
				if (!(x.UpdatedDate < y.UpdatedDate))
				{
					return -1;
				}
				return 1;
			}
			if (x.IsActiveFile)
			{
				return -1;
			}
			if (y.IsActiveFile)
			{
				return 1;
			}
			if (x.UpdatedDate == y.UpdatedDate)
			{
				return 0;
			}
			if (!(x.UpdatedDate < y.UpdatedDate))
			{
				return -1;
			}
			return 1;
		}
	}

	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	private readonly ServerProfile _profile;

	public static readonly DependencyProperty WorldSaveFilesProperty = DependencyProperty.Register("WorldSaveFiles", typeof(WorldSaveFileList), typeof(WorldSaveRestoreWindow), new PropertyMetadata(null));

	private bool _contentLoaded;

	public WorldSaveFileList WorldSaveFiles
	{
		get
		{
			return GetValue(WorldSaveFilesProperty) as WorldSaveFileList;
		}
		set
		{
			SetValue(WorldSaveFilesProperty, value);
		}
	}

	public WorldSaveRestoreWindow(ServerProfile profile)
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		_profile = profile;
		base.Title = string.Format(_globalizer.GetResourceString("WorldSaveRestore_ProfileTitle"), _profile?.ProfileName);
		WorldSaveFiles = new WorldSaveFileList();
		base.DataContext = this;
	}

	private async void Window_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			await LoadWorldSaveFiles();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("WorldSaveRestore_Load_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private async void Delete_Click(object sender, RoutedEventArgs e)
	{
		WorldSaveFile item = (WorldSaveFile)((Button)e.Source).DataContext;
		if (item == null)
		{
			return;
		}
		string resourceString = _globalizer.GetResourceString("WorldSaveRestore_DeleteConfirmationLabel");
		resourceString = resourceString.Replace("{fileName}", item.FileName);
		if (MessageBox.Show(this, resourceString, _globalizer.GetResourceString("WorldSaveRestore_DeleteConfirmationTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			File.Delete(item.File);
			MessageBox.Show(this, _globalizer.GetResourceString("WorldSaveRestore_DeleteSuccessLabel"), _globalizer.GetResourceString("WorldSaveRestore_DeleteSuccessTitle"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, ex.Message, _globalizer.GetResourceString("WorldSaveRestore_DeleteErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			await LoadWorldSaveFiles();
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private async void Reload_Click(object sender, RoutedEventArgs e)
	{
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			await LoadWorldSaveFiles();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("WorldSaveRestore_Refresh_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private async void Restore_Click(object sender, RoutedEventArgs e)
	{
		WorldSaveFile item = (WorldSaveFile)((Button)e.Source).DataContext;
		if (item == null)
		{
			return;
		}
		bool restoreAll = true;
		if (item.IsArchiveFile)
		{
			string resourceString = _globalizer.GetResourceString("WorldSaveRestore_RestoreConfirmationFullLabel");
			resourceString = resourceString.Replace("{fileName}", item.FileName);
			MessageBoxResult messageBoxResult = MessageBox.Show(this, resourceString, _globalizer.GetResourceString("WorldSaveRestore_RestoreConfirmationTitle"), MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
			if (messageBoxResult == MessageBoxResult.Cancel)
			{
				return;
			}
			restoreAll = messageBoxResult == MessageBoxResult.Yes;
		}
		else
		{
			string resourceString2 = _globalizer.GetResourceString("WorldSaveRestore_RestoreConfirmationLabel");
			resourceString2 = resourceString2.Replace("{fileName}", item.FileName);
			if (MessageBox.Show(this, resourceString2, _globalizer.GetResourceString("WorldSaveRestore_RestoreConfirmationTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
		}
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			int num = _profile.RestoreSaveFiles(item.File, item.IsArchiveFile, restoreAll);
			string resourceString3 = _globalizer.GetResourceString("WorldSaveRestore_RestoreSuccessLabel");
			resourceString3 = resourceString3.Replace("{fileCount}", num.ToString());
			MessageBox.Show(this, resourceString3, _globalizer.GetResourceString("WorldSaveRestore_RestoreSuccessTitle"), MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, ex.Message, _globalizer.GetResourceString("WorldSaveRestore_RestoreErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			await LoadWorldSaveFiles();
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private async Task LoadWorldSaveFiles()
	{
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			WorldSaveFiles.Clear();
			string profileSavePath = ServerProfile.GetProfileSavePath(_profile);
			if (!Directory.Exists(profileSavePath))
			{
				return;
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(profileSavePath);
			string profileMapFileName = ServerProfile.GetProfileMapFileName(_profile);
			string value = profileMapFileName + Config.Default.MapExtension;
			string searchPattern = profileMapFileName + "*" + Config.Default.MapExtension;
			FileInfo[] files = directoryInfo.GetFiles(searchPattern);
			foreach (FileInfo fileInfo in files)
			{
				WorldSaveFiles.Add(new WorldSaveFile
				{
					File = fileInfo.FullName,
					FileName = fileInfo.Name,
					FileSize = fileInfo.Length,
					CreatedDate = fileInfo.CreationTime,
					UpdatedDate = fileInfo.LastWriteTime,
					IsArchiveFile = false,
					IsActiveFile = fileInfo.Name.Equals(value, StringComparison.OrdinalIgnoreCase)
				});
			}
			string serverBackupFolder = ServerApp.GetServerBackupFolder(_profile);
			if (Directory.Exists(serverBackupFolder))
			{
				DirectoryInfo directoryInfo2 = new DirectoryInfo(serverBackupFolder);
				searchPattern = profileMapFileName + "*" + Config.Default.BackupExtension;
				files = directoryInfo2.GetFiles(searchPattern);
				foreach (FileInfo fileInfo2 in files)
				{
					WorldSaveFiles.Add(new WorldSaveFile
					{
						File = fileInfo2.FullName,
						FileName = fileInfo2.Name,
						FileSize = fileInfo2.Length,
						CreatedDate = fileInfo2.CreationTime,
						UpdatedDate = fileInfo2.LastWriteTime,
						IsArchiveFile = true,
						IsActiveFile = false
					});
				}
			}
			WorldSaveFiles.Sort((WorldSaveFile f) => f, new WorldSaveFileComparer());
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/worldsaverestorewindow.xaml", UriKind.Relative);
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
			((WorldSaveRestoreWindow)target).Loaded += Window_Loaded;
			break;
		case 2:
			((Button)target).Click += Reload_Click;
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
		case 3:
			((Button)target).Click += Restore_Click;
			break;
		case 4:
			((Button)target).Click += Delete_Click;
			break;
		}
	}
}
