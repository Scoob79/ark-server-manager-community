using System;
using System.Collections.Generic;
using System.Linq;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib.Model;

public class StatsMultiplierIntegerArray : IntegerIniValueArray
{
	public bool[] Inclusions { get; private set; }

	private StatsMultiplierIntegerArray DefaultValues { get; set; }

	protected StatsMultiplierIntegerArray(string iniKeyName, Func<IEnumerable<int>> resetFunc, bool[] inclusions)
		: base(iniKeyName, resetFunc)
	{
		Inclusions = inclusions;
	}

	public StatsMultiplierIntegerArray(string iniKeyName, Func<IEnumerable<int>> resetFunc, bool[] inclusions, bool onlyWriteNonDefaults)
		: base(iniKeyName, resetFunc)
	{
		Inclusions = inclusions;
		if (onlyWriteNonDefaults && resetFunc != null)
		{
			DefaultValues = new StatsMultiplierIntegerArray(iniKeyName, null, inclusions);
			DefaultValues.AddRange(resetFunc());
		}
	}

	public override void FromIniValues(IEnumerable<string> values)
	{
		Clear();
		List<int> list = new List<int>();
		if (base.ResetFunc != null)
		{
			list.AddRange(base.ResetFunc());
		}
		foreach (string value in values)
		{
			int num = value.IndexOf('[');
			int num2 = value.IndexOf(']');
			if (num < num2 && int.TryParse(value.Substring(num + 1, num2 - num - 1), out var result) && result < list.Count)
			{
				list[result] = base.FromIniValue(value.Substring(value.IndexOf('=') + 1).Trim());
				base.IsEnabled = true;
			}
		}
		AddRange(list);
	}

	public override IEnumerable<string> ToIniValues()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < base.Count; i++)
		{
			bool[] inclusions = Inclusions;
			if ((inclusions == null || inclusions.ElementAtOrDefault(i)) && (DefaultValues == null || !object.Equals(DefaultValues[i], base[i])))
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
