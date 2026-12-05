using System;
using System.Collections.Generic;
using System.Linq;

namespace ServerManagerTool.Common.Serialization;

public class IniSection
{
	public string SectionName;

	public List<IniKey> Keys;

	public IniSection()
	{
		SectionName = string.Empty;
		Keys = new List<IniKey>();
	}

	public IniKey AddKey(string keyName, string keyValue)
	{
		IniKey iniKey = new IniKey
		{
			KeyName = keyName,
			KeyValue = keyValue
		};
		Keys.Add(iniKey);
		return iniKey;
	}

	public IniKey AddKey(string keyValuePair)
	{
		string[] array = keyValuePair?.Split(new char[1] { '=' }, 2) ?? new string[1];
		if (string.IsNullOrWhiteSpace(array[0]))
		{
			return null;
		}
		IniKey iniKey = new IniKey
		{
			KeyName = array[0]
		};
		if (array.Length > 1)
		{
			iniKey.KeyValue = array[1];
		}
		Keys.Add(iniKey);
		return iniKey;
	}

	public IniKey GetKey(string keyName)
	{
		return Keys?.FirstOrDefault((IniKey s) => s.KeyName.Equals(keyName, StringComparison.OrdinalIgnoreCase));
	}

	public IEnumerable<string> KeysToStringEnumerable()
	{
		return Keys.Select((IniKey k) => k.ToString());
	}

	public void RemoveKey(string keyName)
	{
		IniKey key = GetKey(keyName);
		RemoveKey(key);
	}

	public void RemoveKey(IniKey key)
	{
		if (Keys.Contains(key))
		{
			Keys.Remove(key);
		}
	}

	public override string ToString()
	{
		return "[" + SectionName + "]";
	}
}
