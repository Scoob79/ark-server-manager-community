using System;
using ServerManagerTool.Common.Enums;

namespace ServerManagerTool.Common.Attibutes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public abstract class BaseIniFileEntryAttribute : Attribute
{
	public string Key;

	public object WriteIfNotValue;

	public bool InvertBoolean;

	public bool WriteBoolValueIfNonEmpty;

	public bool WriteBooleanAsInteger;

	public bool ClearSection;

	public bool ClearSectionIfEmpty;

	public QuotedStringType QuotedString;

	public string ConditionedOn;

	public bool Multiline;

	public string MultilineSeparator;

	public string ClearWhenOff;

	public bool IsCustom;

	public Enum File { get; set; }

	public Enum Section { get; set; }

	public Enum Category { get; set; }

	protected BaseIniFileEntryAttribute(Enum file, Enum section, Enum category, string key = "")
	{
		File = file;
		Section = section;
		Category = category;
		Key = key;
		QuotedString = QuotedStringType.False;
		Multiline = false;
		MultilineSeparator = "\\n";
	}
}
