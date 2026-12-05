using System;
using System.Globalization;
using System.Windows.Data;

namespace ServerManagerTool.Lib.ViewModel;

public class ExtinctionEventTimeIntervalConverter : IValueConverter
{
	public const int MIN_VALUE = 1;

	public const int MAX_VALUE = 1000;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int val = (int)TimeSpan.FromSeconds(System.Convert.ToInt32(value)).TotalDays;
		val = Math.Max(1, val);
		val = Math.Min(1000, val);
		return val;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int val = System.Convert.ToInt32(value);
		val = Math.Max(1, val);
		val = Math.Min(1000, val);
		return (int)TimeSpan.FromDays(val).TotalSeconds;
	}
}
