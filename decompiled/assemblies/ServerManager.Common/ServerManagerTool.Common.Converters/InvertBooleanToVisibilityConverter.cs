using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ServerManagerTool.Common.Converters;

public class InvertBooleanToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool flag = false;
		if (value is bool)
		{
			flag = (bool)value;
		}
		else if (value is bool? flag2)
		{
			flag = flag2.HasValue && flag2.Value;
		}
		return flag ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Visibility)
		{
			return (Visibility)value == Visibility.Collapsed;
		}
		return false;
	}
}
