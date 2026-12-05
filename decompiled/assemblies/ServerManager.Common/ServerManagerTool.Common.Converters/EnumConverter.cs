using System;
using System.Globalization;
using System.Windows.Data;

namespace ServerManagerTool.Common.Converters;

public class EnumConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null || parameter == null)
		{
			return false;
		}
		string text = value.ToString();
		string value2 = parameter.ToString();
		return text.Equals(value2, StringComparison.InvariantCultureIgnoreCase);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null || parameter == null)
		{
			return null;
		}
		bool num = System.Convert.ToBoolean(value);
		string value2 = parameter.ToString();
		if (num)
		{
			return Enum.Parse(targetType, value2);
		}
		return null;
	}
}
