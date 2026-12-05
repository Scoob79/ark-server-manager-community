using System.ComponentModel;

namespace ServerManagerTool.Common.Enums;

[DefaultValue(QuotedStringType.False)]
public enum QuotedStringType
{
	False,
	True,
	Remove
}
