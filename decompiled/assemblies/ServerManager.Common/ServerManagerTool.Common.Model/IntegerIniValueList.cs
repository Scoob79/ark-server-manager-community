using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ServerManagerTool.Common.Interfaces;

namespace ServerManagerTool.Common.Model;

public class IntegerIniValueList : IniValueList<int>, IIniValuesList
{
	public override bool IsArray => false;

	public IntegerIniValueList(string iniKeyName, Func<IEnumerable<int>> resetFunc)
		: base(iniKeyName, resetFunc, (Func<int, int, bool>)((int a, int b) => a == b), (Func<int, object>)((int m) => m), (Func<int, string>)ToIniValueInternal, (Func<string, int>)FromIniValueInternal)
	{
	}

	private static string ToIniValueInternal(int val)
	{
		return val.ToString(CultureInfo.GetCultureInfo("en-US"));
	}

	private static int FromIniValueInternal(string iniVal)
	{
		return int.Parse(iniVal, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"));
	}

	public IEnumerable<string> ToIniValues(object excludeIfValue)
	{
		int excludeIfIntegerValue = ((excludeIfValue is int) ? ((int)excludeIfValue) : int.MinValue);
		List<string> list = new List<string>();
		if (string.IsNullOrWhiteSpace(base.IniCollectionKey))
		{
			list.AddRange(from d in this
				where !base.EquivalencyFunc(d, excludeIfIntegerValue)
				select ToIniValueInternal(d));
		}
		else
		{
			list.AddRange(from d in this
				where !base.EquivalencyFunc(d, excludeIfIntegerValue)
				select base.IniCollectionKey + "=" + ToIniValueInternal(d));
		}
		return list;
	}
}
