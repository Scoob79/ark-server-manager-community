using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ServerManagerTool.Common.Serialization;

public class IniFile
{
	public List<IniSection> Sections;

	public IniFile()
	{
		Sections = new List<IniSection>();
	}

	public IniSection AddSection(string sectionName, bool allowEmptyName = false)
	{
		if (!allowEmptyName && string.IsNullOrWhiteSpace(sectionName))
		{
			return null;
		}
		IniSection iniSection = Sections.FirstOrDefault((IniSection s) => s.SectionName.Equals(sectionName, StringComparison.OrdinalIgnoreCase));
		if (iniSection == null)
		{
			iniSection = new IniSection
			{
				SectionName = sectionName
			};
			Sections.Add(iniSection);
		}
		return iniSection;
	}

	public IniKey AddKey(string keyName, string keyValue)
	{
		IniSection iniSection = Sections.LastOrDefault();
		if (iniSection == null)
		{
			iniSection = AddSection(string.Empty, allowEmptyName: true);
		}
		return iniSection.AddKey(keyName, keyValue);
	}

	public IniKey AddKey(string keyValuePair)
	{
		IniSection iniSection = Sections.LastOrDefault();
		if (iniSection == null)
		{
			iniSection = AddSection(string.Empty, allowEmptyName: true);
		}
		return iniSection.AddKey(keyValuePair);
	}

	public IniSection GetSection(string sectionName)
	{
		return Sections?.FirstOrDefault((IniSection s) => s.SectionName.Equals(sectionName, StringComparison.OrdinalIgnoreCase));
	}

	public IniKey GetKey(string sectionName, string keyName)
	{
		return GetSection(sectionName)?.GetKey(keyName);
	}

	public void RemoveSection(string sectionName)
	{
		IniSection section = GetSection(sectionName);
		RemoveSection(section);
	}

	public void RemoveSection(IniSection section)
	{
		if (Sections.Contains(section))
		{
			Sections.Remove(section);
		}
	}

	public bool WriteSection(string sectionName, IEnumerable<string> keysValuePairs)
	{
		if (sectionName == null)
		{
			return false;
		}
		bool result = true;
		IniSection section = GetSection(sectionName);
		if (section != null)
		{
			RemoveSection(section);
		}
		section = AddSection(sectionName);
		if (section != null)
		{
			foreach (string keysValuePair in keysValuePairs)
			{
				section.AddKey(keysValuePair);
			}
		}
		return result;
	}

	public bool WriteKey(string sectionName, string keyName, string keyValue)
	{
		if (sectionName == null)
		{
			return false;
		}
		IniSection iniSection = GetSection(sectionName);
		if (iniSection == null)
		{
			if (keyName != null)
			{
				iniSection = AddSection(sectionName);
			}
		}
		else if (keyName == null)
		{
			RemoveSection(iniSection);
			iniSection = null;
		}
		if (iniSection != null)
		{
			IniKey key = iniSection.GetKey(keyName);
			if (key == null)
			{
				if (keyValue != null)
				{
					key = iniSection.AddKey(keyName, keyValue);
					return true;
				}
			}
			else
			{
				if (keyValue == null)
				{
					iniSection.RemoveKey(key);
					key = null;
					return true;
				}
				key.KeyValue = keyValue;
			}
		}
		return true;
	}

	public string ToOutputString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (IniSection section in Sections)
		{
			stringBuilder.AppendLine("[" + section.SectionName + "]");
			foreach (string item in section.KeysToStringEnumerable())
			{
				stringBuilder.AppendLine(item);
			}
			stringBuilder.AppendLine();
		}
		return stringBuilder.ToString();
	}
}
