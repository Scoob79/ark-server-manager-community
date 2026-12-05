using System;
using System.Globalization;
using System.Windows.Data;

namespace ServerManagerTool.Common.Converters;

public class MinutesToTimeValueConverter : IValueConverter
{
	public const int MAX_VALUE_HOURS = 8760;

	public const int MAX_VALUE_MINUTES = 59;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = (int)value;
		int num2 = Math.Min(Math.Max(num / 60, 0), 8760);
		int num3 = Math.Min(Math.Max(num % 60, 0), 59);
		return $"{num2:00}:{num3:00}";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string[] array = ((string)value).Split(':');
		if (array.Length != 2)
		{
			return 0;
		}
		int.TryParse(array[0], out var result);
		int.TryParse(array[1], out var result2);
		return result * 60 + result2;
	}
}
