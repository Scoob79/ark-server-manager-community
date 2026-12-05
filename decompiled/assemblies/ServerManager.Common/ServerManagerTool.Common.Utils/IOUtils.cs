using System;
using System.IO;
using System.Runtime.InteropServices;

namespace ServerManagerTool.Common.Utils;

public static class IOUtils
{
	[DllImport("kernel32", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool DeleteFile(string name);

	public static bool IsUnc(string path)
	{
		return new Uri(path).IsUnc;
	}

	public static string NormalizeFolder(string path)
	{
		string text = path.TrimEnd('\\') + "\\";
		if (IsUnc(text))
		{
			return text.TrimEnd('\\');
		}
		string text2 = Path.GetPathRoot(text);
		if (!text2.EndsWith("\\"))
		{
			text2 += "\\";
		}
		if (!string.Equals(text2, text, StringComparison.OrdinalIgnoreCase))
		{
			text = text.TrimEnd('\\');
		}
		return text;
	}

	public static string NormalizePath(string path)
	{
		return Path.GetFullPath(new Uri(path).LocalPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).ToLowerInvariant();
	}

	public static bool Unblock(string fileName)
	{
		return DeleteFile(fileName + ":Zone.Identifier");
	}
}
