using System.Runtime.Serialization;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class StackSizeQuantity : AggregateIniValue
{
	[DataMember]
	[AggregateIniValueEntry("")]
	public int MaxItemQuantity { get; set; }

	[DataMember]
	[AggregateIniValueEntry("", Key = "bIgnoreMultiplier")]
	public bool IgnoreMultiplier { get; set; }

	public override string GetSortKey()
	{
		return null;
	}

	public override bool IsEquivalent(AggregateIniValue other)
	{
		return false;
	}

	public override void InitializeFromINIValue(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			string text = value;
			if (text.StartsWith("("))
			{
				text = text.Substring(1);
			}
			if (text.EndsWith(")"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			base.FromComplexINIValue(text);
		}
	}

	public override string ToINIValue()
	{
		return base.ToComplexINIValue(resultWithinBrackets: true);
	}
}
