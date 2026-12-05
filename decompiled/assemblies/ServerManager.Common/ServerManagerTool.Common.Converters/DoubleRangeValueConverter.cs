using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace ServerManagerTool.Common.Converters;

public class DoubleRangeValueConverter : MarkupExtension, IValueConverter
{
	protected double MinValue { get; set; }

	protected double MaxValue { get; set; }

	public DoubleRangeValueConverter()
	{
		MinValue = -2147483648.0;
		MaxValue = 2147483647.0;
	}

	public DoubleRangeValueConverter(double minValue)
	{
		MinValue = minValue;
		MaxValue = 2147483647.0;
	}

	public DoubleRangeValueConverter(double minValue, double maxValue)
	{
		MinValue = minValue;
		MaxValue = maxValue;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double val = System.Convert.ToDouble(value);
		val = Math.Max(MinValue, val);
		val = Math.Min(MaxValue, val);
		return val;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double val = System.Convert.ToDouble(value);
		val = Math.Max(MinValue, val);
		val = Math.Min(MaxValue, val);
		return val;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		return this;
	}
}
