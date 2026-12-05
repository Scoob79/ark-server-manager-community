using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace ServerManagerTool.Common.Converters;

public class BooleanEqualsConverter : MarkupExtension, IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool flag = System.Convert.ToBoolean(value);
		bool obj = System.Convert.ToBoolean(parameter);
		return flag.Equals(obj);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool num = System.Convert.ToBoolean(value);
		bool flag = System.Convert.ToBoolean(parameter);
		if (!num)
		{
			return Binding.DoNothing;
		}
		return flag;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		return this;
	}
}
