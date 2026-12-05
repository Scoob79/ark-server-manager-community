using System;
using System.Globalization;
using System.Windows.Data;

namespace ServerManagerTool.Lib.ViewModel;

public class DifficultyOffsetValueConverter : IValueConverter
{
	public const double MinValue = 50.0;

	public const double MaxValue = 400.0;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = System.Convert.ToDouble(value);
		double val = 50.0 + num * 350.0;
		val = Math.Max(50.0, val);
		return val;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double val = (System.Convert.ToDouble(value) - 50.0) / 350.0;
		val = Math.Max(0.01, val);
		return val;
	}
}
