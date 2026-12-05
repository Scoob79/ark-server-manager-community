using System;
using System.IO;

namespace ServerManagerTool.Common.Utils;

public static class VersionUtils
{
	public static Version GetVersionFromFile(string versionFile)
	{
		if (!string.IsNullOrWhiteSpace(versionFile) && File.Exists(versionFile))
		{
			string text = File.ReadAllText(versionFile);
			if (!string.IsNullOrWhiteSpace(text))
			{
				string text2 = text.ToString();
				if (text2.IndexOf('.') == -1)
				{
					text2 += ".0";
				}
				if (Version.TryParse(text2, out var result))
				{
					return result;
				}
			}
		}
		return new Version(0, 0);
	}
}
