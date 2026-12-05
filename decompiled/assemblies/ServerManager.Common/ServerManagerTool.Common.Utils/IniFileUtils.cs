using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using ServerManagerTool.Common.Serialization;

namespace ServerManagerTool.Common.Utils;

public static class IniFileUtils
{
	public static IEnumerable<string> ReadSection(string file, string sectionName)
	{
		if (sectionName == null)
		{
			return new string[0];
		}
		return ReadFromFile(file)?.GetSection(sectionName)?.KeysToStringEnumerable() ?? new string[0];
	}

	public static string ReadValue(string file, string sectionName, string keyName, string defaultValue)
	{
		if (sectionName == null || keyName == null)
		{
			return defaultValue ?? string.Empty;
		}
		return ReadFromFile(file)?.GetSection(sectionName)?.GetKey(keyName)?.KeyValue ?? defaultValue ?? string.Empty;
	}

	public static bool WriteSection(string file, string sectionName, IEnumerable<string> keysValuePairs)
	{
		if (sectionName == null)
		{
			return false;
		}
		IniFile iniFile = ReadFromFile(file) ?? new IniFile();
		if (!iniFile.WriteSection(sectionName, keysValuePairs))
		{
			return false;
		}
		return SaveToFile(file, iniFile);
	}

	public static bool WriteValue(string file, string sectionName, string keyName, string keyValue)
	{
		if (sectionName == null)
		{
			return false;
		}
		IniFile iniFile = ReadFromFile(file) ?? new IniFile();
		if (!iniFile.WriteKey(sectionName, keyName, keyValue))
		{
			return false;
		}
		return SaveToFile(file, iniFile);
	}

	public static IniFile ReadFromFile(string file)
	{
		if (string.IsNullOrWhiteSpace(file))
		{
			return null;
		}
		if (!File.Exists(file))
		{
			return new IniFile();
		}
		IniFile iniFile = new IniFile();
		using StreamReader streamReader = new StreamReader(file);
		while (!streamReader.EndOfStream)
		{
			string text = streamReader.ReadLine().Trim();
			if (!string.IsNullOrWhiteSpace(text) && !text.StartsWith(";") && !text.StartsWith("#"))
			{
				string sectionName = string.Empty;
				if (text.StartsWith("[") && text.EndsWith("]"))
				{
					sectionName = Regex.Match(text, "(?<=^\\[).*(?=\\]$)").Value.Trim();
				}
				if (iniFile.AddSection(sectionName) == null)
				{
					iniFile.AddKey(text);
				}
			}
		}
		streamReader.Close();
		return iniFile;
	}

	public static IniFile ReadString(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return new IniFile();
		}
		IniFile iniFile = new IniFile();
		string[] array = text.Split(new string[2] { "\r\n", "\n" }, StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (!string.IsNullOrWhiteSpace(text2) && !text2.StartsWith(";") && !text2.StartsWith("#"))
			{
				string sectionName = Regex.Match(text2, "(?<=^\\[).*(?=\\]$)").Value.Trim();
				if (iniFile.AddSection(sectionName) == null)
				{
					iniFile.AddKey(text2);
				}
			}
		}
		return iniFile;
	}

	public static bool SaveToFile(string file, IniFile iniFile)
	{
		if (string.IsNullOrWhiteSpace(file) || iniFile == null)
		{
			return false;
		}
		using (StreamWriter streamWriter = new StreamWriter(file, append: false))
		{
			foreach (IniSection section in iniFile.Sections)
			{
				streamWriter.WriteLine("[" + section.SectionName + "]");
				foreach (string item in section.KeysToStringEnumerable())
				{
					streamWriter.WriteLine(item);
				}
				streamWriter.WriteLine();
			}
			streamWriter.Close();
		}
		return true;
	}
}
