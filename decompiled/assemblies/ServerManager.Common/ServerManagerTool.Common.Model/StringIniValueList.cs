using System;
using System.Collections.Generic;
using System.Linq;
using ServerManagerTool.Common.Interfaces;

namespace ServerManagerTool.Common.Model;

public class StringIniValueList : IniValueList<string>, IIniValuesList
{
	public override bool IsArray => false;

	public StringIniValueList(string iniKeyName, Func<IEnumerable<string>> resetFunc)
		: base(iniKeyName, resetFunc, (Func<string, string, bool>)string.Equals, (Func<string, object>)((string m) => m), (Func<string, string>)ToIniValueInternal, (Func<string, string>)FromIniValueInternal)
	{
	}

	private static string ToIniValueInternal(string val)
	{
		return "\"" + val + "\"";
	}

	private static string FromIniValueInternal(string iniVal)
	{
		return iniVal.Trim('"');
	}

	public IEnumerable<string> ToIniValues(object excludeIfValue)
	{
		string excludeIfStringValue = ((excludeIfValue is string) ? ((string)excludeIfValue) : null);
		List<string> list = new List<string>();
		if (string.IsNullOrWhiteSpace(base.IniCollectionKey))
		{
			list.AddRange(from d in this
				where !base.EquivalencyFunc(d, excludeIfStringValue)
				select ToIniValueInternal(d));
		}
		else
		{
			list.AddRange(from d in this
				where !base.EquivalencyFunc(d, excludeIfStringValue)
				select base.IniCollectionKey + "=" + ToIniValueInternal(d));
		}
		return list;
	}
}
