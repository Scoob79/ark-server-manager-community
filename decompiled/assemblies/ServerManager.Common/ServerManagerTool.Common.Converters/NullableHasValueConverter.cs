using System;
using System.Globalization;
using System.Windows.Data;

namespace ServerManagerTool.Common.Converters;

public class NullableHasValueConverter : IValueConverter
{
	public object convertValue;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		convertValue = value;
		return value != null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool && (bool)value)
		{
			if (targetType == typeof(bool) || targetType == typeof(bool?))
			{
				return false;
			}
			if (targetType == typeof(int) || targetType == typeof(int?))
			{
				return 0;
			}
			if (targetType == typeof(float) || targetType == typeof(float?))
			{
				return 0f;
			}
			return string.Empty;
		}
		return null;
	}
}
