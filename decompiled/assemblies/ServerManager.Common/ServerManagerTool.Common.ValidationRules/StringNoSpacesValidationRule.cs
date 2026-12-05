using System.Globalization;
using System.Windows.Controls;

namespace ServerManagerTool.Common.ValidationRules;

public class StringNoSpacesValidationRule : ValidationRule
{
	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		string text = (string)value;
		if (!string.IsNullOrWhiteSpace(text) && text.Contains(" "))
		{
			return new ValidationResult(isValid: false, "Spaces are not permitted");
		}
		return new ValidationResult(isValid: true, null);
	}
}
