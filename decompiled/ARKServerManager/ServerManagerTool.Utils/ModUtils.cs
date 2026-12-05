using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Ionic.Zlib;
using ServerManagerTool.Common.Lib;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Utils;

namespace ServerManagerTool.Utils;

public static class ModUtils
{
	private class FCompressedChunkInfo
	{
		public const uint LOADING_COMPRESSION_CHUNK_SIZE = 131072u;

		public const uint PACKAGE_FILE_TAG = 2653586369u;

		public const uint PACKAGE_FILE_TAG_SWAPPED = 3246598814u;

		public long CompressedSize;

		public long UncompressedSize;

		public void Serialize(BinaryReader reader)
		{
			CompressedSize = reader.ReadInt64();
			UncompressedSize = reader.ReadInt64();
		}
	}

	public const string MODTYPE_UNKNOWN = "0";

	public const string MODTYPE_MAP = "2";

	public const string MODTYPE_MAPEXT = "4";

	public const string MODTYPE_MOD = "1";

	public const string MODTYPE_TOTCONV = "3";

	private static List<string> OfficialMods { get; set; } = new List<string>();

	public static void AddOfficialMod(string modId)
	{
		if (OfficialMods == null)
		{
			OfficialMods = new List<string>();
		}
		if (!string.IsNullOrWhiteSpace(modId) && !OfficialMods.Contains(modId))
		{
			OfficialMods.Add(modId);
		}
	}

	public static void AddOfficialMods(List<string> modIds)
	{
		if (OfficialMods == null)
		{
			OfficialMods = new List<string>();
		}
		if (modIds != null)
		{
			IEnumerable<string> enumerable = modIds.Where((string m) => !string.IsNullOrWhiteSpace(m) && !OfficialMods.Contains(m)).Distinct();
			if (enumerable.Any())
			{
				OfficialMods.AddRange(enumerable);
			}
		}
	}

	public static void CopyMod(string sourceFolder, string destinationFolder, string modId, ProgressDelegate progressCallback)
	{
		if (string.IsNullOrWhiteSpace(sourceFolder) || !Directory.Exists(sourceFolder))
		{
			throw new DirectoryNotFoundException("Source folder was not found.\r\n" + sourceFolder);
		}
		string text = sourceFolder;
		progressCallback?.Invoke(0, "Reading mod base information.");
		string fileName = IOUtils.NormalizePath(Path.Combine(text, "mod.info"));
		List<string> mapNames = new List<string>();
		ParseBaseInformation(fileName, mapNames);
		progressCallback?.Invoke(0, "Reading mod meta information.");
		fileName = IOUtils.NormalizePath(Path.Combine(text, "modmeta.info"));
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (ParseMetaInformation(fileName, dictionary))
		{
			text = IOUtils.NormalizePath(Path.Combine(text, "WindowsNoEditor"));
		}
		string text2 = destinationFolder + ".mod";
		progressCallback?.Invoke(0, "Deleting existing mod files.");
		if (Directory.Exists(destinationFolder))
		{
			Directory.Delete(destinationFolder, recursive: true);
		}
		if (File.Exists(text2))
		{
			File.Delete(text2);
		}
		progressCallback?.Invoke(0, "Copying mod files.");
		bool flag = Copy(text, destinationFolder, copySubFolders: true);
		if (dictionary.Count == 0 && flag)
		{
			dictionary["ModType"] = "1";
		}
		progressCallback?.Invoke(0, "Creating mod file.");
		WriteModFile(text2, modId, dictionary, mapNames);
		fileName = IOUtils.NormalizePath(Path.Combine(sourceFolder, Config.Default.LastUpdatedTimeFile));
		if (File.Exists(fileName))
		{
			progressCallback?.Invoke(0, "Copying mod version file.");
			string destFileName = IOUtils.NormalizePath(fileName.Replace(sourceFolder, destinationFolder));
			File.Copy(fileName, destFileName, overwrite: true);
		}
	}

	public static bool Copy(string sourceFolder, string destinationFolder, bool copySubFolders)
	{
		if (!Directory.Exists(sourceFolder))
		{
			return false;
		}
		bool result = false;
		string[] files = Directory.GetFiles(sourceFolder, "*.*", copySubFolders ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
		foreach (string obj in files)
		{
			string directoryName = Path.GetDirectoryName(IOUtils.NormalizePath(obj.Replace(sourceFolder, destinationFolder)));
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			if (Path.GetFileNameWithoutExtension(obj).Contains("PrimalGameData"))
			{
				result = true;
			}
			Copy(obj, directoryName);
		}
		return result;
	}

	public static void Copy(string sourceFile, string destinationFolder)
	{
		string strA = Path.GetExtension(sourceFile).ToUpper();
		if (string.Compare(strA, ".uncompressed_size", StringComparison.OrdinalIgnoreCase) != 0)
		{
			string text = Path.Combine(destinationFolder, Path.GetFileName(sourceFile));
			if (string.Compare(strA, ".z", StringComparison.OrdinalIgnoreCase) == 0)
			{
				UE4ChunkUnzip(sourceFile, text.Substring(0, text.Length - 2));
			}
			else
			{
				File.Copy(sourceFile, text, overwrite: true);
			}
		}
	}

	public static double DateTimeToUnixTimestamp(DateTime dateTime)
	{
		return (dateTime.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
	}

	public static string GetLatestModCacheTimeFile(string modId, string appId)
	{
		return IOUtils.NormalizePath(Path.Combine(GetModCachePath(modId, appId), Config.Default.LastUpdatedTimeFile));
	}

	public static string GetLatestModTimeFile(string installDirectory, string modId)
	{
		return IOUtils.NormalizePath(Path.Combine(installDirectory, Config.Default.ServerModsRelativePath, modId, Config.Default.LastUpdatedTimeFile));
	}

	public static string GetMapModId(string serverMap)
	{
		if (string.IsNullOrWhiteSpace(serverMap))
		{
			return string.Empty;
		}
		string[] array = serverMap.Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 1 && long.TryParse(array[0], out var result))
		{
			return result.ToString();
		}
		if (array.Length != 4)
		{
			return string.Empty;
		}
		if (!array[0].Equals("game", StringComparison.OrdinalIgnoreCase) || !array[1].Equals("mods", StringComparison.OrdinalIgnoreCase))
		{
			return string.Empty;
		}
		return array[2].ToString();
	}

	public static string GetMapName(string serverMap)
	{
		if (string.IsNullOrWhiteSpace(serverMap))
		{
			return string.Empty;
		}
		string[] array = serverMap.Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 1)
		{
			return serverMap;
		}
		if (array.Length != 4)
		{
			return string.Empty;
		}
		if (!array[0].Equals("game", StringComparison.OrdinalIgnoreCase) || !array[1].Equals("mods", StringComparison.OrdinalIgnoreCase))
		{
			return string.Empty;
		}
		return array[3];
	}

	public static string GetMapName(string installDirectory, string modId)
	{
		if (string.IsNullOrWhiteSpace(modId))
		{
			return string.Empty;
		}
		string text = GetModPath(installDirectory, modId) + ".mod";
		if (!File.Exists(text))
		{
			return string.Empty;
		}
		ReadModFile(text, out modId, out var _, out var mapNames);
		if (mapNames == null || mapNames.Count <= 0)
		{
			return string.Empty;
		}
		return mapNames[0];
	}

	public static string GetModCachePath(string modId, string appId)
	{
		string path = string.Format(Config.Default.AppSteamWorkshopFolderRelativePath, appId);
		return IOUtils.NormalizePath(Path.Combine(Config.Default.DataDir, Config.Default.SteamCmdDir, path, modId));
	}

	public static List<string> GetModIdList(string modIds)
	{
		if (string.IsNullOrWhiteSpace(modIds))
		{
			return new List<string>();
		}
		return modIds.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
	}

	public static int GetModLatestTime(string timeFile)
	{
		try
		{
			if (!File.Exists(timeFile))
			{
				return 0;
			}
			int result;
			return int.TryParse(File.ReadAllText(timeFile), out result) ? result : 0;
		}
		catch
		{
			return 0;
		}
	}

	public static string GetModPath(string installDirectory, string modId)
	{
		return IOUtils.NormalizePath(Path.Combine(installDirectory, Config.Default.ServerModsRelativePath, modId));
	}

	public static string GetModType(string installDirectory, string modId)
	{
		if (string.IsNullOrWhiteSpace(modId))
		{
			return string.Empty;
		}
		ReadModFile(GetModPath(installDirectory, modId) + ".mod", out var _, out var metaInformation, out var _);
		if (metaInformation == null || !metaInformation.ContainsKey("ModType"))
		{
			return "0";
		}
		return metaInformation["ModType"];
	}

	public static string GetSteamManifestFile(string installDirectory, string appIdServer)
	{
		string path = string.Format(Config.Default.AppSteamManifestFile, appIdServer);
		return IOUtils.NormalizePath(Path.Combine(installDirectory, Config.Default.SteamManifestFolderRelativePath, path));
	}

	public static string GetSteamWorkshopFile(string appId)
	{
		string path = string.Format(Config.Default.AppSteamWorkshopFile, appId);
		return IOUtils.NormalizePath(Path.Combine(Config.Default.DataDir, Config.Default.SteamCmdDir, Config.Default.SteamWorkshopFolderRelativePath, path));
	}

	public static int GetSteamWorkshopLatestTime(string workshopFile, string modId)
	{
		try
		{
			SteamCmdAppWorkshop steamCmdAppWorkshop = SteamUtils.ReadSteamCmdAppWorkshopFile(workshopFile);
			if (steamCmdAppWorkshop == null)
			{
				return 0;
			}
			SteamCmdWorkshopItemDetails steamCmdWorkshopItemDetails = steamCmdAppWorkshop.WorkshopItemDetails.FirstOrDefault((SteamCmdWorkshopItemDetails v) => v.publishedfileid.Equals(modId));
			if (steamCmdWorkshopItemDetails == null)
			{
				return 0;
			}
			int result;
			return int.TryParse(steamCmdWorkshopItemDetails.timeupdated, out result) ? result : 0;
		}
		catch
		{
			return 0;
		}
	}

	public static bool IsOfficialMod(string modId)
	{
		if (OfficialMods == null || OfficialMods.Count == 0)
		{
			return false;
		}
		return OfficialMods.Contains(modId);
	}

	public static bool ParseBaseInformation(string fileName, List<string> mapNames)
	{
		if (!File.Exists(fileName))
		{
			return false;
		}
		using (BinaryReader binaryReader = new BinaryReader(File.Open(fileName, FileMode.Open)))
		{
			ReadUE4String(binaryReader, out var _);
			int num = binaryReader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				ReadUE4String(binaryReader, out var readString2);
				mapNames.Add(readString2);
			}
		}
		return true;
	}

	public static bool ParseMetaInformation(string fileName, Dictionary<string, string> metaInformation)
	{
		if (!File.Exists(fileName))
		{
			return false;
		}
		using (BinaryReader binaryReader = new BinaryReader(File.Open(fileName, FileMode.Open)))
		{
			int num = binaryReader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				string key = string.Empty;
				int num2 = binaryReader.ReadInt32();
				bool flag = false;
				if (num2 < 0)
				{
					flag = true;
					num2 = -num2;
				}
				if (!flag && num2 > 0)
				{
					byte[] array = binaryReader.ReadBytes(num2);
					key = Encoding.UTF8.GetString(array, 0, array.Length - 1);
				}
				string value = string.Empty;
				int num3 = binaryReader.ReadInt32();
				bool flag2 = false;
				if (num3 < 0)
				{
					flag2 = true;
					num3 = -num3;
				}
				if (!flag2 && num3 > 0)
				{
					byte[] array2 = binaryReader.ReadBytes(num3);
					value = Encoding.UTF8.GetString(array2, 0, array2.Length - 1);
				}
				metaInformation[key] = value;
			}
		}
		return true;
	}

	public static void ReadModFile(string fileName, out string modId, out Dictionary<string, string> metaInformation, out List<string> mapNames)
	{
		modId = null;
		metaInformation = new Dictionary<string, string>();
		mapNames = new List<string>();
		if (!File.Exists(fileName))
		{
			return;
		}
		using BinaryReader binaryReader = new BinaryReader(File.Open(fileName, FileMode.Open));
		modId = binaryReader.ReadUInt64().ToString();
		ReadUE4String(binaryReader, out var _);
		ReadUE4String(binaryReader, out var _);
		int num = binaryReader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			ReadUE4String(binaryReader, out var readString3);
			mapNames.Add(readString3);
		}
		binaryReader.ReadUInt32();
		binaryReader.ReadInt32();
		binaryReader.ReadByte();
		int num2 = binaryReader.ReadInt32();
		for (int j = 0; j < num2; j++)
		{
			ReadUE4String(binaryReader, out var readString4);
			ReadUE4String(binaryReader, out var readString5);
			metaInformation.Add(readString4, readString5);
		}
	}

	private static void ReadUE4String(BinaryReader reader, out string readString)
	{
		readString = string.Empty;
		int num = reader.ReadInt32();
		bool flag = false;
		if (num < 0)
		{
			flag = true;
			num = -num;
		}
		if (!flag && num > 0)
		{
			byte[] array = reader.ReadBytes(num);
			readString = Encoding.UTF8.GetString(array, 0, array.Length - 1);
		}
	}

	private static void UE4ChunkUnzip(string source, string destination)
	{
		using BinaryReader binaryReader = new BinaryReader(File.Open(source, FileMode.Open));
		using BinaryWriter binaryWriter = new BinaryWriter(File.Open(destination, FileMode.Create));
		FCompressedChunkInfo fCompressedChunkInfo = new FCompressedChunkInfo();
		fCompressedChunkInfo.Serialize(binaryReader);
		FCompressedChunkInfo fCompressedChunkInfo2 = new FCompressedChunkInfo();
		fCompressedChunkInfo2.Serialize(binaryReader);
		_ = fCompressedChunkInfo.CompressedSize;
		long num = fCompressedChunkInfo.UncompressedSize;
		if (num == 2653586369u)
		{
			num = 131072L;
		}
		long num2 = (fCompressedChunkInfo2.UncompressedSize + num - 1) / num;
		FCompressedChunkInfo[] array = new FCompressedChunkInfo[num2];
		long val = 0L;
		for (int i = 0; i < num2; i++)
		{
			array[i] = new FCompressedChunkInfo();
			array[i].Serialize(binaryReader);
			val = Math.Max(array[i].CompressedSize, val);
		}
		for (long num3 = 0L; num3 < num2; num3++)
		{
			FCompressedChunkInfo fCompressedChunkInfo3 = array[num3];
			byte[] buffer = ZlibStream.UncompressBuffer(binaryReader.ReadBytes((int)fCompressedChunkInfo3.CompressedSize));
			binaryWriter.Write(buffer);
		}
	}

	public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(unixTimeStamp).ToLocalTime();
	}

	public static List<string> ValidateModList(List<string> modIdList)
	{
		if (modIdList == null || modIdList.Count == 0)
		{
			return new List<string>();
		}
		return modIdList.Where((string m) => !string.IsNullOrWhiteSpace(m) && !IsOfficialMod(m)).Distinct().ToList();
	}

	public static void WriteModFile(string fileName, string modId, Dictionary<string, string> metaInformation, List<string> mapNames)
	{
		using BinaryWriter binaryWriter = new BinaryWriter(File.Open(fileName, FileMode.Create));
		ulong value = ulong.Parse(modId);
		binaryWriter.Write(value);
		WriteUE4String("ModName", binaryWriter);
		WriteUE4String(string.Empty, binaryWriter);
		int count = mapNames.Count;
		binaryWriter.Write(count);
		for (int i = 0; i < mapNames.Count; i++)
		{
			WriteUE4String(mapNames[i], binaryWriter);
		}
		uint value2 = 4280483635u;
		binaryWriter.Write(value2);
		int value3 = 2;
		binaryWriter.Write(value3);
		byte value4 = (metaInformation.ContainsKey("ModType") ? ((byte)1) : ((byte)0));
		binaryWriter.Write(value4);
		int count2 = metaInformation.Count;
		binaryWriter.Write(count2);
		foreach (KeyValuePair<string, string> item in metaInformation)
		{
			WriteUE4String(item.Key, binaryWriter);
			WriteUE4String(item.Value, binaryWriter);
		}
	}

	private static void WriteUE4String(string writeString, BinaryWriter writer)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(writeString);
		int value = bytes.Length + 1;
		writer.Write(value);
		writer.Write(bytes);
		byte value2 = 0;
		writer.Write(value2);
	}
}
