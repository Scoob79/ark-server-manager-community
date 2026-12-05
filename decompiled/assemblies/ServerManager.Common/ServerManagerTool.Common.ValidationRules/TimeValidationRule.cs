using System.Globalization;
using System.Windows.Controls;

namespace ServerManagerTool.Common.ValidationRules;

public class TimeValidationRule : ValidationRule
{
	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		string[] array = ((string)value).Split(':');
		if (array.Length != 2)
		{
			return new ValidationResult(isValid: false, "Invalid time.  Time must be formatted as hh:mm");
		}
		if (!int.TryParse(array[0], out var result))
		{
			return new ValidationResult(isValid: false, "Invalid hours.  Time must be formatted as hh:mm");
		}
		if (result < 0 || result > 23)
		{
			return new ValidationResult(isValid: false, "Hours must be a value from 00 to 23");
		}
		if (!int.TryParse(array[1], out var result2))
		{
			return new ValidationResult(isValid: false, "Invalid hours.  Time must be formatted as hh:mm");
		}
		if (result2 < 0 || result2 > 59)
		{
			return new ValidationResult(isValid: false, "Miunutes must be a value from 00 to 59");
		}
		return new ValidationResult(isValid: true, null);
	}
}
