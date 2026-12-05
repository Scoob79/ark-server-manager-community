using System;
using System.IO;
using ServerManagerTool.Utils;

namespace ServerManagerTool.Lib.Model;

public class ModDetailExtended
{
	public string MapName { get; set; }

	private string ModId { get; set; }

	public string ModType { get; set; }

	public DateTime LastWriteTime { get; set; }

	public int LastTimeUpdated { get; set; }

	public long FolderSize { get; set; }

	public ModDetailExtended(string modId)
	{
		ModId = modId;
	}

	public void PopulateExtended(string modsRootFolder)
	{
		try
		{
			string text = Path.Combine(modsRootFolder, ModId);
			string text2 = text + ".mod";
			if (!string.IsNullOrWhiteSpace(text) && Directory.Exists(text) && !string.IsNullOrWhiteSpace(text2) && File.Exists(text2))
			{
				LastWriteTime = File.GetLastWriteTime(text2);
				string text3 = Path.Combine(text, Config.Default.LastUpdatedTimeFile);
				if (!string.IsNullOrWhiteSpace(text3) && File.Exists(text3))
				{
					LastTimeUpdated = ModUtils.GetModLatestTime(text3);
				}
				ModUtils.ReadModFile(text2, out var _, out var metaInformation, out var mapNames);
				ModType = ((metaInformation != null && metaInformation.ContainsKey("ModType")) ? metaInformation["ModType"] : "0");
				MapName = ((mapNames != null && mapNames.Count > 0) ? mapNames[0] : string.Empty);
				FolderSize = 0L;
				FileInfo[] files = new DirectoryInfo(text).GetFiles("*.*", SearchOption.AllDirectories);
				foreach (FileInfo fileInfo in files)
				{
					FolderSize += fileInfo.Length;
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
