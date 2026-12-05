using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace ServerManagerTool.Common.Converters;

public class IntRangeValueConverter : MarkupExtension, IValueConverter
{
	public const string DEFAULT_CULTURE_CODE = "en-US";

	protected int MinValue { get; set; }

	protected int MaxValue { get; set; }

	public IntRangeValueConverter()
	{
		MinValue = int.MinValue;
		MaxValue = int.MaxValue;
	}

	public IntRangeValueConverter(int minValue)
	{
		MinValue = minValue;
		MaxValue = int.MaxValue;
	}

	public IntRangeValueConverter(int minValue, int maxValue)
	{
		MinValue = minValue;
		MaxValue = maxValue;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int val = System.Convert.ToInt32(value);
		val = Math.Max(MinValue, val);
		val = Math.Min(MaxValue, val);
		return val;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null || value.ToString() == string.Empty)
		{
			return null;
		}
		if (!int.TryParse(value.ToString(), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"), out var result))
		{
			return null;
		}
		result = Math.Max(MinValue, result);
		result = Math.Min(MaxValue, result);
		return result;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		return this;
	}
}
