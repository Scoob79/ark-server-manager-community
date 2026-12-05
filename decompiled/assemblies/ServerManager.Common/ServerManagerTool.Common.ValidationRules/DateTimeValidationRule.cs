using System;
using System.Globalization;
using System.Windows.Controls;
using ServerManagerTool.Common.Extensions;

namespace ServerManagerTool.Common.ValidationRules;

public class DateTimeValidationRule : ValidationRule
{
	private static readonly DateTime MinUnixDate = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);

	private static readonly DateTime MaxUnixDate = new DateTime(2038, 1, 19, 3, 14, 7, 0, DateTimeKind.Utc);

	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		string text = (string)value;
		if (text.IsEmpty())
		{
			return new ValidationResult(isValid: true, null);
		}
		if (!DateTime.TryParse(text, out var result))
		{
			return new ValidationResult(isValid: false, "Invalid Date. Date must be formatted as yyyy.mm.dd hh:mm:ss");
		}
		if (result.ToUniversalTime() < MinUnixDate)
		{
			return new ValidationResult(isValid: false, "Invalid Date. The Date must be after " + MinUnixDate.ToLocalTime().ToString("yyyy.MM.dd HH:mm:ss"));
		}
		if (result.ToUniversalTime() > MaxUnixDate)
		{
			return new ValidationResult(isValid: false, "Invalid Date. The Date must be before " + MaxUnixDate.ToLocalTime().ToString("yyyy.MM.dd HH:mm:ss"));
		}
		return new ValidationResult(isValid: true, null);
	}
}
