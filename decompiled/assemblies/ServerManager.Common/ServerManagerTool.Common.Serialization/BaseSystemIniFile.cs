using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Enums;
using ServerManagerTool.Common.Extensions;
using ServerManagerTool.Common.Interfaces;
using ServerManagerTool.Common.Utils;

namespace ServerManagerTool.Common.Serialization;

public abstract class BaseSystemIniFile
{
	public string BasePath { get; private set; }

	public abstract Dictionary<Enum, string> FileNames { get; }

	public abstract Dictionary<Enum, string> SectionNames { get; }

	protected BaseSystemIniFile(string iniPath)
	{
		BasePath = iniPath;
	}

	public void Deserialize(object obj, IEnumerable<Enum> exclusions)
	{
		Dictionary<string, IniFile> iniFiles = new Dictionary<string, IniFile>();
		IEnumerable<PropertyInfo> enumerable = from f in obj.GetType().GetProperties()
			where f.IsDefined(typeof(BaseIniFileEntryAttribute), inherit: false)
			select f;
		if (exclusions == null)
		{
			exclusions = new Enum[0];
		}
		foreach (PropertyInfo item in enumerable)
		{
			foreach (BaseIniFileEntryAttribute item2 in from a in item.GetCustomAttributes(typeof(BaseIniFileEntryAttribute), inherit: false).OfType<BaseIniFileEntryAttribute>()
				where !exclusions.Contains(a.Category)
				select a)
			{
				if (exclusions.Contains(item2.Category))
				{
					continue;
				}
				try
				{
					if (item2.IsCustom)
					{
						if (!(item.GetValue(obj) is IIniSectionCollection iniSectionCollection))
						{
							continue;
						}
						ReadFile(iniFiles, item2.File);
						foreach (string item3 in ReadCustomSectionNames(iniFiles, item2.File))
						{
							IEnumerable<string> values = ReadSection(iniFiles, item2.File, item3);
							iniSectionCollection.Add(item3, values);
						}
						continue;
					}
					string text = (string.IsNullOrWhiteSpace(item2.Key) ? item.Name : item2.Key);
					if (item2.WriteBoolValueIfNonEmpty)
					{
						continue;
					}
					object value = item.GetValue(obj);
					IIniValuesCollection collection = value as IIniValuesCollection;
					if (collection != null)
					{
						IEnumerable<string> source = ReadSection(iniFiles, item2.File, item2.Section);
						IEnumerable<string> values2 = (collection.IsArray ? source.Where((string s) => s.StartsWith(collection.IniCollectionKey + "[")) : source.Where((string s) => s.StartsWith(collection.IniCollectionKey + "=")));
						collection.FromIniValues(values2);
						continue;
					}
					string text2 = ReadValue(iniFiles, item2.File, item2.Section, text);
					Type propertyType = item.PropertyType;
					if (propertyType == typeof(string))
					{
						string text3 = text2;
						if (item2.QuotedString == QuotedStringType.True)
						{
							if (text3.StartsWith("\""))
							{
								text3 = text3.Substring(1);
							}
							if (text3.EndsWith("\""))
							{
								text3 = text3.Substring(0, text3.Length - 1);
							}
						}
						else if (item2.QuotedString == QuotedStringType.Remove)
						{
							if (text3.StartsWith("\""))
							{
								text3 = text3.Substring(1);
							}
							if (text3.EndsWith("\""))
							{
								text3 = text3.Substring(0, text3.Length - 1);
							}
						}
						if (item2.Multiline)
						{
							text3 = text3.Replace(item2.MultilineSeparator, Environment.NewLine);
						}
						item.SetValue(obj, text3);
					}
					else if (!string.IsNullOrWhiteSpace(text2))
					{
						if (!string.IsNullOrWhiteSpace(item2.ConditionedOn))
						{
							obj.GetType().GetProperty(item2.ConditionedOn).SetValue(obj, true);
						}
						if (!StringUtils.SetPropertyValue(text2, obj, item, item2))
						{
							throw new ArgumentException($"Unexpected field type {propertyType} for INI key {text} in section {item2.Section}.");
						}
					}
				}
				catch (Exception)
				{
					throw;
				}
			}
		}
	}

	public void Serialize(object obj, IEnumerable<Enum> exclusions)
	{
		Dictionary<string, IniFile> iniFiles = new Dictionary<string, IniFile>();
		IEnumerable<PropertyInfo> enumerable = from f in obj.GetType().GetProperties()
			where f.IsDefined(typeof(BaseIniFileEntryAttribute), inherit: false)
			select f;
		if (exclusions == null)
		{
			exclusions = new Enum[0];
		}
		foreach (PropertyInfo item in enumerable)
		{
			foreach (BaseIniFileEntryAttribute item2 in from a in item.GetCustomAttributes(typeof(BaseIniFileEntryAttribute), inherit: false).OfType<BaseIniFileEntryAttribute>()
				where !exclusions.Contains(a.Category)
				select a)
			{
				try
				{
					if (item2.IsCustom)
					{
						if (item.GetValue(obj) is IIniSectionCollection iniSectionCollection)
						{
							iniSectionCollection.Update();
							IIniValuesCollection[] sections = iniSectionCollection.Sections;
							foreach (IIniValuesCollection iniValuesCollection in sections)
							{
								WriteValue(iniFiles, item2.File, iniValuesCollection.IniCollectionKey, null, null);
								if (iniValuesCollection.IsEnabled)
								{
									WriteSection(iniFiles, item2.File, iniValuesCollection.IniCollectionKey, iniValuesCollection.ToIniValues());
								}
							}
						}
						goto IL_05da;
					}
					object value = item.GetValue(obj);
					string keyName = (string.IsNullOrWhiteSpace(item2.Key) ? item.Name : item2.Key);
					if (item2.ClearSection)
					{
						WriteValue(iniFiles, item2.File, item2.Section, null, null);
						ClearSectionIfEmpty(iniFiles, item2);
					}
					IIniValuesCollection collection = value as IIniValuesCollection;
					if (collection != null)
					{
						IEnumerable<string> values = from s in ReadSection(iniFiles, item2.File, item2.Section)
							where !s.StartsWith(collection.IniCollectionKey + (collection.IsArray ? "[" : "="))
							select s;
						WriteSection(iniFiles, item2.File, item2.Section, values);
					}
					if (string.IsNullOrEmpty(item2.ConditionedOn))
					{
						goto IL_025e;
					}
					object value2 = obj.GetType().GetProperty(item2.ConditionedOn).GetValue(obj);
					if (!(value2 is bool) || (bool)value2)
					{
						goto IL_025e;
					}
					WriteValue(iniFiles, item2.File, item2.Section, keyName, null);
					ClearSectionIfEmpty(iniFiles, item2);
					goto end_IL_00b9;
					IL_05da:
					ClearSectionIfEmpty(iniFiles, item2);
					goto end_IL_00b9;
					IL_025e:
					if (!string.IsNullOrEmpty(item2.ClearWhenOff))
					{
						object value3 = obj.GetType().GetProperty(item2.ClearWhenOff).GetValue(obj);
						if (value3 is bool && !(bool)value3)
						{
							WriteValue(iniFiles, item2.File, item2.Section, keyName, null);
							ClearSectionIfEmpty(iniFiles, item2);
						}
						continue;
					}
					if (item2.WriteBoolValueIfNonEmpty)
					{
						if (value == null)
						{
							string empty = string.Empty;
							WriteValue(keyValue: (!item2.WriteBooleanAsInteger) ? "False" : "0", iniFiles: iniFiles, iniFile: item2.File, section: item2.Section, keyName: keyName);
						}
						else
						{
							if (!(value is string))
							{
								throw new NotSupportedException("Unexpected IniFileEntry value type.");
							}
							string value4 = value as string;
							string empty2 = string.Empty;
							WriteValue(keyValue: (!item2.WriteBooleanAsInteger) ? (string.IsNullOrEmpty(value4) ? "False" : "True") : (string.IsNullOrEmpty(value4) ? "0" : "1"), iniFiles: iniFiles, iniFile: item2.File, section: item2.Section, keyName: keyName);
						}
						goto IL_05da;
					}
					if (collection != null)
					{
						if (collection.IsEnabled)
						{
							IEnumerable<string> source = ReadSection(iniFiles, item2.File, item2.Section);
							IEnumerable<string> first = (collection.IsArray ? source.Where((string s) => !s.StartsWith(keyName + "[")) : source.Where((string s) => !s.StartsWith(keyName + "=")));
							object writeIfNotValue = item2.WriteIfNotValue;
							WriteSection(values: (writeIfNotValue == null || !(collection is IIniValuesList iniValuesList)) ? first.Concat(collection.ToIniValues()) : first.Concat(iniValuesList.ToIniValues(writeIfNotValue)), iniFiles: iniFiles, iniFile: item2.File, section: item2.Section);
						}
						goto IL_05da;
					}
					if (value is INullableValue { HasValue: false })
					{
						WriteValue(iniFiles, item2.File, item2.Section, keyName, null);
						ClearSectionIfEmpty(iniFiles, item2);
						continue;
					}
					string text = StringUtils.GetPropertyValue(value, item, item2);
					object writeIfNotValue2 = item2.WriteIfNotValue;
					if (writeIfNotValue2 == null)
					{
						goto IL_0505;
					}
					string propertyValue = StringUtils.GetPropertyValue(writeIfNotValue2, item, item2);
					if (!string.Equals(text, propertyValue, StringComparison.OrdinalIgnoreCase))
					{
						goto IL_0505;
					}
					WriteValue(iniFiles, item2.File, item2.Section, keyName, null);
					ClearSectionIfEmpty(iniFiles, item2);
					goto end_IL_00b9;
					IL_0505:
					if (item2.QuotedString == QuotedStringType.True)
					{
						if (text.IsEmpty())
						{
							text = "\"\"";
						}
						else
						{
							if (!text.StartsWith("\""))
							{
								text = "\"" + text;
							}
							if (!text.EndsWith("\""))
							{
								text += "\"";
							}
						}
					}
					else if (item2.QuotedString == QuotedStringType.Remove)
					{
						if (text.StartsWith("\""))
						{
							text = text.Substring(1);
						}
						if (text.EndsWith("\""))
						{
							text = text.Substring(0, text.Length - 1);
						}
					}
					if (item2.Multiline)
					{
						text = text.Replace(Environment.NewLine, item2.MultilineSeparator);
					}
					WriteValue(iniFiles, item2.File, item2.Section, keyName, text);
					goto IL_05da;
					end_IL_00b9:;
				}
				catch (Exception)
				{
					throw;
				}
			}
		}
		SaveFiles(iniFiles);
	}

	private void ClearSectionIfEmpty(Dictionary<string, IniFile> iniFiles, BaseIniFileEntryAttribute attr)
	{
		if (attr.ClearSectionIfEmpty)
		{
			IEnumerable<string> enumerable = ReadSection(iniFiles, attr.File, attr.Section);
			if (enumerable == null || !enumerable.Any())
			{
				WriteValue(iniFiles, attr.File, attr.Section, null, null);
			}
		}
	}

	public IEnumerable<string> ReadSection(Enum iniFile, Enum section)
	{
		return ReadSection(iniFile, SectionNames[section]);
	}

	public IEnumerable<string> ReadSection(Enum iniFile, string sectionName)
	{
		return IniFileUtils.ReadSection(Path.Combine(BasePath, FileNames[iniFile]), sectionName);
	}

	public void WriteSection(Enum iniFile, Enum section, IEnumerable<string> values)
	{
		WriteSection(iniFile, SectionNames[section], values);
	}

	public void WriteSection(Enum iniFile, string sectionName, IEnumerable<string> values)
	{
		IniFileUtils.WriteSection(Path.Combine(BasePath, FileNames[iniFile]), sectionName, values);
	}

	private IEnumerable<string> ReadCustomSectionNames(Dictionary<string, IniFile> iniFiles, Enum iniFile)
	{
		if (!iniFiles.ContainsKey(FileNames[iniFile]))
		{
			ReadFile(iniFiles, iniFile);
			if (!iniFiles.ContainsKey(FileNames[iniFile]))
			{
				return new string[0];
			}
		}
		return from s in iniFiles[FileNames[iniFile]].Sections
			select s.SectionName into s
			where !SectionNames.ContainsValue(s)
			select s;
	}

	private IEnumerable<string> ReadSection(Dictionary<string, IniFile> iniFiles, Enum iniFile, Enum section)
	{
		return ReadSection(iniFiles, iniFile, SectionNames[section]);
	}

	private IEnumerable<string> ReadSection(Dictionary<string, IniFile> iniFiles, Enum iniFile, string sectionName)
	{
		if (!iniFiles.ContainsKey(FileNames[iniFile]))
		{
			ReadFile(iniFiles, iniFile);
			if (!iniFiles.ContainsKey(FileNames[iniFile]))
			{
				return new string[0];
			}
		}
		return iniFiles[FileNames[iniFile]].GetSection(sectionName)?.KeysToStringEnumerable() ?? new string[0];
	}

	private string ReadValue(Dictionary<string, IniFile> iniFiles, Enum iniFile, Enum section, string keyName)
	{
		if (!iniFiles.ContainsKey(FileNames[iniFile]))
		{
			ReadFile(iniFiles, iniFile);
			if (!iniFiles.ContainsKey(FileNames[iniFile]))
			{
				return string.Empty;
			}
		}
		return iniFiles[FileNames[iniFile]].GetKey(SectionNames[section], keyName)?.KeyValue ?? string.Empty;
	}

	private void WriteSection(Dictionary<string, IniFile> iniFiles, Enum iniFile, Enum section, IEnumerable<string> values)
	{
		WriteSection(iniFiles, iniFile, SectionNames[section], values);
	}

	private void WriteSection(Dictionary<string, IniFile> iniFiles, Enum iniFile, string sectionName, IEnumerable<string> values)
	{
		if (!iniFiles.ContainsKey(FileNames[iniFile]))
		{
			ReadFile(iniFiles, iniFile);
			if (!iniFiles.ContainsKey(FileNames[iniFile]))
			{
				return;
			}
		}
		iniFiles[FileNames[iniFile]].WriteSection(sectionName, values);
	}

	private void WriteValue(Dictionary<string, IniFile> iniFiles, Enum iniFile, Enum section, string keyName, string keyValue)
	{
		WriteValue(iniFiles, iniFile, SectionNames[section], keyName, keyValue);
	}

	private void WriteValue(Dictionary<string, IniFile> iniFiles, Enum iniFile, string sectionName, string keyName, string keyValue)
	{
		if (!iniFiles.ContainsKey(FileNames[iniFile]))
		{
			ReadFile(iniFiles, iniFile);
			if (!iniFiles.ContainsKey(FileNames[iniFile]))
			{
				return;
			}
		}
		iniFiles[FileNames[iniFile]].WriteKey(sectionName, keyName, keyValue);
	}

	private void ReadFile(Dictionary<string, IniFile> iniFiles, Enum iniFile)
	{
		if (!iniFiles.ContainsKey(FileNames[iniFile]))
		{
			string file = Path.Combine(BasePath, FileNames[iniFile]);
			iniFiles.Add(FileNames[iniFile], IniFileUtils.ReadFromFile(file));
		}
	}

	private void SaveFiles(Dictionary<string, IniFile> iniFiles)
	{
		foreach (KeyValuePair<string, IniFile> iniFile in iniFiles)
		{
			IniFileUtils.SaveToFile(Path.Combine(BasePath, iniFile.Key), iniFile.Value);
		}
	}
}
