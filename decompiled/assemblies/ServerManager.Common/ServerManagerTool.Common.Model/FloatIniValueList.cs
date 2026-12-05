using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ServerManagerTool.Common.Interfaces;

namespace ServerManagerTool.Common.Model;

public class FloatIniValueList : IniValueList<float>, IIniValuesList
{
	public override bool IsArray => false;

	public FloatIniValueList(string iniKeyName, Func<IEnumerable<float>> resetFunc)
		: base(iniKeyName, resetFunc, (Func<float, float, bool>)((float a, float b) => a == b), (Func<float, object>)((float m) => m), (Func<float, string>)ToIniValueInternal, (Func<string, float>)FromIniValueInternal)
	{
	}

	private static string ToIniValueInternal(float val)
	{
		return val.ToString("0.0#########", CultureInfo.GetCultureInfo("en-US"));
	}

	private static float FromIniValueInternal(string iniVal)
	{
		return float.Parse(iniVal, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"));
	}

	public IEnumerable<string> ToIniValues(object excludeIfValue)
	{
		float excludeIfFloatValue = ((excludeIfValue is float) ? ((float)excludeIfValue) : float.NaN);
		List<string> list = new List<string>();
		if (string.IsNullOrWhiteSpace(base.IniCollectionKey))
		{
			list.AddRange(from d in this
				where !base.EquivalencyFunc(d, excludeIfFloatValue)
				select ToIniValueInternal(d));
		}
		else
		{
			list.AddRange(from d in this
				where !base.EquivalencyFunc(d, excludeIfFloatValue)
				select base.IniCollectionKey + "=" + ToIniValueInternal(d));
		}
		return list;
	}
}
