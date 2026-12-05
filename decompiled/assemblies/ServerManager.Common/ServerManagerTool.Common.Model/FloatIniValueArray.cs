using System;
using System.Collections.Generic;
using System.Globalization;
using ServerManagerTool.Common.Interfaces;

namespace ServerManagerTool.Common.Model;

public class FloatIniValueArray : IniValueList<float>, IIniValuesList
{
	public override bool IsArray => true;

	public FloatIniValueArray(string iniKeyName, Func<IEnumerable<float>> resetFunc)
		: base(iniKeyName, resetFunc, (Func<float, float, bool>)((float a, float b) => a == b), (Func<float, object>)((float m) => m), (Func<float, string>)ToIniValueInternal, (Func<string, float>)FromIniValueInternal)
	{
	}

	private static string ToIniValueInternal(float val)
	{
		return val.ToString("0.0#########", CultureInfo.GetCultureInfo("en-US"));
	}

	private static float FromIniValueInternal(string iniVal)
	{
		return float.Parse(iniVal.Replace("f", ""), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"));
	}

	public IEnumerable<string> ToIniValues(object excludeIfValue)
	{
		float arg = ((excludeIfValue is float) ? ((float)excludeIfValue) : float.NaN);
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
