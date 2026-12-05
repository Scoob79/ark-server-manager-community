using System;
using System.Globalization;
using System.Windows.Data;
using ServerManagerTool.Utils;

namespace ServerManagerTool.Lib.ViewModel;

public class ExtinctionEventDateConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = System.Convert.ToInt32(value);
		if (num <= 0.0)
		{
			return string.Empty;
		}
		return ModUtils.UnixTimeStampToDateTime(num).ToString(CultureInfo.CurrentCulture);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
