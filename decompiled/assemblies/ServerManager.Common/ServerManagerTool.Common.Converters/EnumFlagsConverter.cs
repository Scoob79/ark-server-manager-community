using System;
using System.Globalization;
using System.Windows.Data;

namespace ServerManagerTool.Common.Converters;

public class EnumFlagsConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null || parameter == null)
		{
			return false;
		}
		int num = (int)value;
		int num2 = (int)Enum.Parse(value.GetType(), parameter.ToString());
		return (num & num2) == num2;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException("Cannot convert flags value back");
	}
}
