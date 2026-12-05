using System.Globalization;
using System.IO;
using System.Windows.Controls;

namespace ServerManagerTool.Common.ValidationRules;

public class ProfileNameValidationRule : ValidationRule
{
	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		string text = (string)value;
		char[] invalidPathChars = Path.GetInvalidPathChars();
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (text.IndexOfAny(invalidPathChars) >= 0)
			{
				return new ValidationResult(isValid: false, "Contains an invalid folder character");
			}
			if (text.IndexOfAny(invalidFileNameChars) >= 0)
			{
				return new ValidationResult(isValid: false, "Contains an invalid file character");
			}
		}
		return new ValidationResult(isValid: true, null);
	}
}
