using System;
using System.Linq;

namespace ServerManagerTool.Common.Extensions;

public static class StringExtensions
{
	public static bool Contains(this string value, string substring, StringComparison comparisonType)
	{
		if (substring == null)
		{
			throw new ArgumentNullException("substring", "substring cannot be null.");
		}
		if (!Enum.IsDefined(typeof(StringComparison), comparisonType))
		{
			throw new ArgumentException("comparisonType is not a member of StringComparison", "comparisonType");
		}
		return value.IndexOf(substring, comparisonType) >= 0;
	}

	public static bool IsNumeric(this string value)
	{
		return value.All(char.IsNumber);
	}
}
