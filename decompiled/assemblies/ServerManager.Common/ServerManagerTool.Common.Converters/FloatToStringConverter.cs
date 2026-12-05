using System;
using System.Globalization;
using System.Windows.Data;

namespace ServerManagerTool.Common.Converters;

public class FloatToStringConverter : IValueConverter
{
	public const string DEFAULT_CULTURE_CODE = "en-US";

	public const int MIN_VALUE = 0;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		float val = System.Convert.ToSingle(value);
		val = Math.Max(0f, val);
		return val.ToString("0.000000####", CultureInfo.GetCultureInfo("en-US"));
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		float val = System.Convert.ToSingle(value);
		val = Math.Max(0f, val);
		return val;
	}
}
