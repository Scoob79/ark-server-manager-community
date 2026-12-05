using System;
using System.Configuration;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using ServerManagerTool.Common.Lib;

namespace ServerManagerTool.Common.Utils;

public static class SettingsUtils
{
	public static void BackupUserConfigSettings(ApplicationSettingsBase settings, string fileName, string settingsPath, string backupPath)
	{
		if (settings == null || string.IsNullOrWhiteSpace(fileName))
		{
			return;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
		string extension = Path.GetExtension(fileName);
		string text = IOUtils.NormalizePath(Path.Combine(settingsPath, fileName ?? ""));
		try
		{
			JsonSerializerSettings settings2 = new JsonSerializerSettings
			{
				ContractResolver = new UserScopedSettingContractResolver()
			};
			JsonUtils.SerializeToFile(settings, text, settings2);
		}
		catch (Exception)
		{
		}
		if (string.IsNullOrWhiteSpace(backupPath))
		{
			return;
		}
		string destFileName = IOUtils.NormalizePath(Path.Combine(backupPath, fileNameWithoutExtension + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + extension));
		try
		{
			if (!Directory.Exists(backupPath))
			{
				Directory.CreateDirectory(backupPath);
			}
			File.Copy(text, destFileName);
		}
		catch (Exception)
		{
		}
	}

	public static void DeleteBackupUserConfigFiles(string fileName, string backupPath, int interval)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
		string extension = Path.GetExtension(fileName);
		string searchPattern = fileNameWithoutExtension + "_*" + extension;
		DateTime backupDateFilter = DateTime.Now.AddDays(-interval);
		try
		{
			FileInfo[] array = (from f in new DirectoryInfo(backupPath).GetFiles(searchPattern)
				where f.LastWriteTime < backupDateFilter
				select f).ToArray();
			foreach (FileInfo fileInfo in array)
			{
				try
				{
					fileInfo.Delete();
				}
				catch
				{
				}
			}
		}
		catch (Exception)
		{
		}
		finally
		{
		}
	}

	public static void MigrateSettings(ApplicationSettingsBase settings, string settingsFile)
	{
		if (settings == null || string.IsNullOrWhiteSpace(settingsFile) || !File.Exists(settingsFile))
		{
			return;
		}
		try
		{
			JsonSerializerSettings settings2 = new JsonSerializerSettings();
			JsonUtils.PopulateFromFile(settingsFile, settings, settings2);
		}
		catch (Exception)
		{
		}
	}
}
