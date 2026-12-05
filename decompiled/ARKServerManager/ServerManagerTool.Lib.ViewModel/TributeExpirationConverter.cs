using System;
using System.Globalization;
using System.Windows.Data;

namespace ServerManagerTool.Lib.ViewModel;

public class TributeExpirationConverter : IValueConverter
{
	public const int MIN_VALUE = 0;

	public const int MAX_VALUE = 525600;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int val = (int)TimeSpan.FromSeconds(System.Convert.ToInt32(value)).TotalMinutes;
		val = Math.Max(0, val);
		val = Math.Min(525600, val);
		return val;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int val = System.Convert.ToInt32(value);
		val = Math.Max(0, val);
		val = Math.Min(525600, val);
		return (int)TimeSpan.FromMinutes(val).TotalSeconds;
	}
}
