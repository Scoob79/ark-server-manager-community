using System;
using System.ComponentModel;
using System.Globalization;
using WPFSharp.Globalizer;

namespace ServerManagerTool.Lib.ViewModel;

public class EnumDescriptionTypeConverter : EnumConverter
{
	public EnumDescriptionTypeConverter(Type type)
		: base(type)
	{
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (destinationType == typeof(string))
		{
			if (value != null)
			{
				string name = value.GetType().Name;
				string text = value.ToString();
				return GlobalizedApplication.Instance.GetResourceString(name + "_" + text) ?? text;
			}
			return string.Empty;
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}
}
