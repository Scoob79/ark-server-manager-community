using System;
using System.Globalization;
using System.Windows.Data;

namespace ServerManagerTool.Common.Converters;

public class FloatToPercentageConverter : IValueConverter
{
	public const int MIN_VALUE = 0;

	public const int MAX_VALUE = 100;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		float val = System.Convert.ToSingle(value) * 100f;
		val = Math.Max(0f, val);
		return $"{val}%";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value.GetType() == typeof(string))
		{
			string text = (string)value;
			if (text.EndsWith("%"))
			{
				text = text.Replace("%", "");
				value = text;
			}
		}
		float val = System.Convert.ToSingle(value);
		val = Math.Max(0f, val);
		return val / 100f;
	}
}
