using System;
using System.Globalization;
using System.Windows.Data;
using ServerManagerTool.Common.Utils;

namespace ServerManagerTool.Common.Converters;

public class UnixTimeToDateTimeConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return DateTimeUtils.UnixTimeStampToDateTime(System.Convert.ToInt32(value)).ToString(culture);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return 0;
	}
}
