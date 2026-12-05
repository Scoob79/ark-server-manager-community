using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace ServerManagerTool.Common.Converters;

public class FloatRangeValueConverter : MarkupExtension, IValueConverter
{
	public const string DEFAULT_CULTURE_CODE = "en-US";

	protected float MinValue { get; set; }

	protected float MaxValue { get; set; }

	public FloatRangeValueConverter()
	{
		MinValue = float.MinValue;
		MaxValue = float.MaxValue;
	}

	public FloatRangeValueConverter(float minValue)
	{
		MinValue = minValue;
		MaxValue = float.MaxValue;
	}

	public FloatRangeValueConverter(float minValue, float maxValue)
	{
		MinValue = minValue;
		MaxValue = maxValue;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		float val = System.Convert.ToSingle(value);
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
		if (!float.TryParse(value.ToString(), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"), out var result))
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
