using System;
using System.Globalization;
using System.Windows.Data;

namespace ServerManagerTool.Lib.ViewModel;

public class OfficialDifficultyValueConverter : IValueConverter
{
	public const double DINO_LEVELS = 30.0;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double val = System.Convert.ToDouble(value);
		val = Math.Max(1.0, val);
		double val2 = val * 30.0;
		val2 = Math.Max(30.0, val2);
		return (int)val2;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double val = System.Convert.ToDouble(value);
		val = Math.Max(30.0, val);
		double val2 = val / 30.0;
		val2 = Math.Max(1.0, val2);
		return val2;
	}
}
