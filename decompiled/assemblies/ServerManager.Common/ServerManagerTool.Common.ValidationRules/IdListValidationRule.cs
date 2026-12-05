using System.Globalization;
using System.Linq;
using System.Windows.Controls;

namespace ServerManagerTool.Common.ValidationRules;

public class IdListValidationRule : ValidationRule
{
	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		string text = (string)value;
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (text.Contains(" "))
			{
				return new ValidationResult(isValid: false, "Spaces are not permitted");
			}
			if (text.Split(',').FirstOrDefault((string e) => !long.TryParse(e, out var _)) != null)
			{
				return new ValidationResult(isValid: false, "Must be a comma-separated list of ids");
			}
		}
		return new ValidationResult(isValid: true, null);
	}
}
