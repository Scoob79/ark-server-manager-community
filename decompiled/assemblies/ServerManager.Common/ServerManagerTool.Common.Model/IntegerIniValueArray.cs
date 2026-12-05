using System;
using System.Collections.Generic;
using System.Globalization;
using ServerManagerTool.Common.Interfaces;

namespace ServerManagerTool.Common.Model;

public class IntegerIniValueArray : IniValueList<int>, IIniValuesList
{
	public override bool IsArray => true;

	public IntegerIniValueArray(string iniKeyName, Func<IEnumerable<int>> resetFunc)
		: base(iniKeyName, resetFunc, (Func<int, int, bool>)((int a, int b) => a == b), (Func<int, object>)((int m) => m), (Func<int, string>)ToIniValueInternal, (Func<string, int>)FromIniValueInternal)
	{
	}

	private static string ToIniValueInternal(int val)
	{
		return val.ToString("0", CultureInfo.GetCultureInfo("en-US"));
	}

	private static int FromIniValueInternal(string iniVal)
	{
		return int.Parse(iniVal, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"));
	}

	public IEnumerable<string> ToIniValues(object excludeIfValue)
	{
		int arg = ((excludeIfValue is int) ? ((int)excludeIfValue) : int.MinValue);
		List<string> list = new List<string>();
		for (int i = 0; i < base.Count; i++)
		{
			if (!base.EquivalencyFunc(base[i], arg))
			{
				if (string.IsNullOrWhiteSpace(base.IniCollectionKey))
				{
					list.Add(base.ToIniValue(base[i]));
				}
				else
				{
					list.Add($"{base.IniCollectionKey}[{i}]={base.ToIniValue(base[i])}");
				}
			}
		}
		return list;
	}
}
