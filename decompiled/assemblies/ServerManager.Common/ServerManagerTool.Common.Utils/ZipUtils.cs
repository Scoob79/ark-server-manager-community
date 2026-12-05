using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ionic.Zip;
using Ionic.Zlib;
using ServerManagerTool.Common.Extensions;

namespace ServerManagerTool.Common.Utils;

public static class ZipUtils
{
	public static bool DoesFileExist(string zipFile, string entryName)
	{
		if (string.IsNullOrWhiteSpace(zipFile))
		{
			throw new ArgumentNullException("zipFile");
		}
		if (string.IsNullOrWhiteSpace(entryName))
		{
			throw new ArgumentNullException("entryName");
		}
		if (!File.Exists(zipFile))
		{
			throw new FileNotFoundException();
		}
		using ZipFile zipFile2 = Ionic.Zip.ZipFile.Read(zipFile);
		return zipFile2.Entries.Any((ZipEntry e) => !e.IsDirectory && Path.GetFileName(e.FileName).Equals(entryName, StringComparison.OrdinalIgnoreCase));
	}

	public static bool DoesFolderExist(string zipFile, string folderName)
	{
		if (string.IsNullOrWhiteSpace(zipFile))
		{
			throw new ArgumentNullException("zipFile");
		}
		if (string.IsNullOrWhiteSpace(folderName))
		{
			throw new ArgumentNullException("folderName");
		}
		if (!File.Exists(zipFile))
		{
			throw new FileNotFoundException();
		}
		using ZipFile zipFile2 = Ionic.Zip.ZipFile.Read(zipFile);
		return zipFile2.Entries.Any((ZipEntry e) => e.IsDirectory && e.FileName.EndsWith(folderName + "/", StringComparison.OrdinalIgnoreCase)) || zipFile2.Entries.Any((ZipEntry e) => !e.IsDirectory && (e.FileName.StartsWith(folderName.ToLower() + "/", StringComparison.OrdinalIgnoreCase) || e.FileName.ToLower().Contains("/" + folderName.ToLower() + "/")));
	}

	public static int ExtractAFile(string zipFile, string entryName, string destinationPath)
	{
		if (string.IsNullOrWhiteSpace(zipFile))
		{
			throw new ArgumentNullException("zipFile");
		}
		if (string.IsNullOrWhiteSpace(entryName))
		{
			throw new ArgumentNullException("entryName");
		}
		if (string.IsNullOrWhiteSpace(destinationPath))
		{
			throw new ArgumentNullException("destinationPath");
		}
		if (!File.Exists(zipFile))
		{
			throw new FileNotFoundException();
		}
		if (!Directory.Exists(destinationPath))
		{
			Directory.CreateDirectory(destinationPath);
		}
		using ZipFile zipFile2 = Ionic.Zip.ZipFile.Read(zipFile);
		List<ZipEntry> list = zipFile2.Entries.Where((ZipEntry e) => Path.GetFileName(e.FileName).Equals(entryName, StringComparison.OrdinalIgnoreCase)).ToList();
		foreach (ZipEntry item in list)
		{
			item.Extract(destinationPath, ExtractExistingFileAction.OverwriteSilently);
		}
		return list.Count;
	}

	public static int ExtractAllFiles(string zipFile, string destinationPath)
	{
		if (string.IsNullOrWhiteSpace(zipFile))
		{
			throw new ArgumentNullException("zipFile");
		}
		if (string.IsNullOrWhiteSpace(destinationPath))
		{
			throw new ArgumentNullException("destinationPath");
		}
		if (!Directory.Exists(destinationPath))
		{
			Directory.CreateDirectory(destinationPath);
		}
		using ZipFile zipFile2 = Ionic.Zip.ZipFile.Read(zipFile);
		zipFile2.ExtractAll(destinationPath, ExtractExistingFileAction.OverwriteSilently);
		return zipFile2.Entries.Count;
	}

	public static int ExtractFiles(string zipFile, string destinationPath, string sourceFolder = "", bool recurseFolders = false)
	{
		if (string.IsNullOrWhiteSpace(zipFile))
		{
			throw new ArgumentNullException("zipFile");
		}
		if (string.IsNullOrWhiteSpace(destinationPath))
		{
			throw new ArgumentNullException("destinationPath");
		}
		if (!Directory.Exists(destinationPath))
		{
			Directory.CreateDirectory(destinationPath);
		}
		if (sourceFolder == null)
		{
			sourceFolder = string.Empty;
		}
		if (sourceFolder.EndsWith("/"))
		{
			sourceFolder = sourceFolder.TrimEnd('/');
		}
		using ZipFile zipFile2 = Ionic.Zip.ZipFile.Read(zipFile);
		List<ZipEntry> list = new List<ZipEntry>();
		if (recurseFolders)
		{
			list.AddRange(zipFile2.Entries.Where((ZipEntry e) => !e.IsDirectory && (e.FileName.StartsWith(sourceFolder.ToLower() + "/", StringComparison.OrdinalIgnoreCase) || e.FileName.ToLower().Contains("/" + sourceFolder.ToLower() + "/"))));
		}
		else
		{
			list.AddRange(zipFile2.Entries.Where((ZipEntry e) => !e.IsDirectory && Path.GetDirectoryName(e.FileName).Equals(sourceFolder, StringComparison.OrdinalIgnoreCase)));
		}
		foreach (ZipEntry item in list)
		{
			item.Extract(destinationPath, ExtractExistingFileAction.OverwriteSilently);
		}
		return list.Count;
	}

	public static void UpdateFiles(string zipFile, IEnumerable<string> filesToZip, string comment = "", bool preserveDirHierarchy = true, string directoryPathInArchive = "")
	{
		if (string.IsNullOrWhiteSpace(zipFile))
		{
			throw new ArgumentNullException("zipFile");
		}
		if (filesToZip == null || filesToZip.IsEmpty())
		{
			return;
		}
		if (!File.Exists(zipFile))
		{
			ZipFiles(zipFile, filesToZip, comment, preserveDirHierarchy, directoryPathInArchive);
			return;
		}
		using ZipFile zipFile2 = Ionic.Zip.ZipFile.Read(zipFile);
		zipFile2.AddFiles(filesToZip.Where((string f) => !string.IsNullOrWhiteSpace(f) && File.Exists(f)), preserveDirHierarchy, directoryPathInArchive);
		if (!string.IsNullOrWhiteSpace(comment))
		{
			zipFile2.Comment = comment;
		}
		zipFile2.Save();
	}

	public static void ZipContent(string zipFile, string entryName, string content)
	{
		if (string.IsNullOrWhiteSpace(zipFile))
		{
			throw new ArgumentNullException("zipFile");
		}
		if (string.IsNullOrWhiteSpace(entryName))
		{
			throw new ArgumentNullException("entryName");
		}
		if (string.IsNullOrWhiteSpace(content))
		{
			throw new ArgumentNullException("content");
		}
		if (!File.Exists(zipFile))
		{
			using (ZipFile zipFile2 = new ZipFile())
			{
				zipFile2.AddEntry(entryName, content);
				zipFile2.CompressionLevel = CompressionLevel.Default;
				zipFile2.Save(zipFile);
				return;
			}
		}
		using ZipFile zipFile3 = Ionic.Zip.ZipFile.Read(zipFile);
		zipFile3.AddEntry(entryName, content);
		zipFile3.Save();
	}

	public static void ZipContents(string zipFile, Dictionary<string, List<(string entryName, string content)>> contentsToZip, string comment = "")
	{
		if (string.IsNullOrWhiteSpace(zipFile))
		{
			throw new ArgumentNullException("zipFile");
		}
		if (contentsToZip == null || contentsToZip.IsEmpty())
		{
			throw new ArgumentNullException("contentsToZip");
		}
		if (!File.Exists(zipFile))
		{
			ZipFile zip = new ZipFile(zipFile);
			try
			{
				foreach (string zipFolder in contentsToZip.Keys)
				{
					contentsToZip[zipFolder].Where(((string entryName, string content) c) => !string.IsNullOrWhiteSpace(c.entryName) && !string.IsNullOrWhiteSpace(c.content)).ToList().ForEach(delegate((string entryName, string content) c)
					{
						ZipEntry zipEntry = zip.AddEntry(c.entryName, c.content);
						if (string.IsNullOrWhiteSpace(zipFolder))
						{
							(zipEntry.FileName, _) = c;
						}
						else
						{
							zipEntry.FileName = zipFolder + "/" + c.entryName;
						}
					});
				}
				zip.CompressionLevel = CompressionLevel.Default;
				if (!string.IsNullOrWhiteSpace(comment))
				{
					zip.Comment = comment;
				}
				zip.Save();
				return;
			}
			finally
			{
				if (zip != null)
				{
					((IDisposable)zip).Dispose();
				}
			}
		}
		ZipFile zip2 = Ionic.Zip.ZipFile.Read(zipFile);
		try
		{
			foreach (string zipFolder2 in contentsToZip.Keys)
			{
				contentsToZip[zipFolder2].Where(((string entryName, string content) c) => !string.IsNullOrWhiteSpace(c.entryName) && !string.IsNullOrWhiteSpace(c.content)).ToList().ForEach(delegate((string entryName, string content) c)
				{
					ZipEntry zipEntry = zip2.AddEntry(c.entryName, c.content);
					if (string.IsNullOrWhiteSpace(zipFolder2))
					{
						(zipEntry.FileName, _) = c;
					}
					else
					{
						zipEntry.FileName = zipFolder2 + "/" + c.entryName;
					}
				});
			}
			if (!string.IsNullOrWhiteSpace(comment))
			{
				zip2.Comment = comment;
			}
			zip2.Save();
		}
		finally
		{
			if (zip2 != null)
			{
				((IDisposable)zip2).Dispose();
			}
		}
	}

	public static void ZipFile(string zipFile, string directoryPath, string fileToZip)
	{
		ZipFile(zipFile, directoryPath, fileToZip, null);
	}

	public static void ZipFile(string zipFile, string directoryPath, string fileToZip, string comment)
	{
		if (string.IsNullOrWhiteSpace(zipFile))
		{
			throw new ArgumentNullException("zipFile");
		}
		if (string.IsNullOrWhiteSpace(fileToZip))
		{
			throw new ArgumentNullException("fileToZip");
		}
		if (!File.Exists(fileToZip))
		{
			throw new ArgumentException(fileToZip + " does not exist or could not be found.");
		}
		if (!File.Exists(zipFile))
		{
			using (ZipFile zipFile2 = new ZipFile())
			{
				zipFile2.AddFile(fileToZip, directoryPath);
				zipFile2.CompressionLevel = CompressionLevel.Default;
				if (!string.IsNullOrWhiteSpace(comment))
				{
					zipFile2.Comment = comment;
				}
				zipFile2.Save(zipFile);
				return;
			}
		}
		using ZipFile zipFile3 = Ionic.Zip.ZipFile.Read(zipFile);
		zipFile3.AddFile(fileToZip, directoryPath);
		if (!string.IsNullOrWhiteSpace(comment))
		{
			zipFile3.Comment = comment;
		}
		zipFile3.Save();
	}

	public static void ZipFiles(string zipFile, IEnumerable<string> filesToZip, string comment = "", bool preserveDirHierarchy = true, string directoryPathInArchive = "")
	{
		if (string.IsNullOrWhiteSpace(zipFile))
		{
			throw new ArgumentNullException("zipFile");
		}
		if (filesToZip == null || filesToZip.IsEmpty())
		{
			throw new ArgumentNullException("filesToZip");
		}
		using ZipFile zipFile2 = new ZipFile(zipFile);
		zipFile2.AddFiles(filesToZip.Where((string f) => !string.IsNullOrWhiteSpace(f) && File.Exists(f)), preserveDirHierarchy, directoryPathInArchive);
		zipFile2.CompressionLevel = CompressionLevel.Default;
		if (!string.IsNullOrWhiteSpace(comment))
		{
			zipFile2.Comment = comment;
		}
		zipFile2.Save();
	}

	public static void ZipFiles(string zipFile, Dictionary<string, List<string>> filesToZip, string comment = "")
	{
		if (string.IsNullOrWhiteSpace(zipFile))
		{
			throw new ArgumentNullException("zipFile");
		}
		if (filesToZip == null || filesToZip.IsEmpty())
		{
			throw new ArgumentNullException("filesToZip");
		}
		using ZipFile zipFile2 = new ZipFile(zipFile);
		foreach (string key in filesToZip.Keys)
		{
			zipFile2.AddFiles(filesToZip[key].Where((string f) => !string.IsNullOrWhiteSpace(f) && File.Exists(f)), preserveDirHierarchy: false, key);
		}
		zipFile2.CompressionLevel = CompressionLevel.Default;
		if (!string.IsNullOrWhiteSpace(comment))
		{
			zipFile2.Comment = comment;
		}
		zipFile2.Save();
	}

	public static void ZipFiles(string zipFile, Dictionary<string, List<(string file, string entryName)>> filesToZip, string comment = "")
	{
		if (string.IsNullOrWhiteSpace(zipFile))
		{
			throw new ArgumentNullException("zipFile");
		}
		if (filesToZip == null || filesToZip.IsEmpty())
		{
			throw new ArgumentNullException("filesToZip");
		}
		ZipFile zip = new ZipFile(zipFile);
		try
		{
			foreach (string zipFolder in filesToZip.Keys)
			{
				filesToZip[zipFolder].Where(((string file, string entryName) f) => !string.IsNullOrWhiteSpace(f.file) && File.Exists(f.file)).ToList().ForEach(delegate((string file, string entryName) f)
				{
					ZipEntry zipEntry = zip.AddFile(f.file, zipFolder);
					string text = (string.IsNullOrWhiteSpace(f.entryName) ? Path.GetFileName(f.file) : f.entryName);
					if (string.IsNullOrWhiteSpace(zipFolder))
					{
						zipEntry.FileName = text;
					}
					else
					{
						zipEntry.FileName = zipFolder + "/" + text;
					}
				});
			}
			zip.CompressionLevel = CompressionLevel.Default;
			if (!string.IsNullOrWhiteSpace(comment))
			{
				zip.Comment = comment;
			}
			zip.Save();
		}
		finally
		{
			if (zip != null)
			{
				((IDisposable)zip).Dispose();
			}
		}
	}
}
