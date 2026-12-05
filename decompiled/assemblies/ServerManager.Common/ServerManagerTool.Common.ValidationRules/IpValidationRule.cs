using System;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Windows.Controls;

namespace ServerManagerTool.Common.ValidationRules;

public class IpValidationRule : ValidationRule
{
	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		if (ValidateIP((string)value))
		{
			return ValidationResult.ValidResult;
		}
		return new ValidationResult(isValid: false, "Invalid IP address or host name");
	}

	private static bool ValidateIP(string source)
	{
		if (string.IsNullOrWhiteSpace(source))
		{
			return false;
		}
		if (IPAddress.TryParse(source, out var _))
		{
			return true;
		}
		try
		{
			if (Dns.GetHostAddresses(source).FirstOrDefault((IPAddress a) => a.AddressFamily == AddressFamily.InterNetwork) != null)
			{
				return true;
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
