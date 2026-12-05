using System.Runtime.Serialization;
using System.Windows;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class ExcludeItemIndicesOverride : AggregateIniValue
{
	public static readonly DependencyProperty ItemIdProperty = DependencyProperty.Register("ItemId", typeof(long), typeof(ExcludeItemIndicesOverride), new PropertyMetadata(0L));

	public static readonly DependencyProperty ValidStatusProperty = DependencyProperty.Register("ValidStatus", typeof(string), typeof(ExcludeItemIndicesOverride), new PropertyMetadata("N"));

	[DataMember]
	[AggregateIniValueEntry("", QuotedString = false, ExcludePropertyName = true)]
	public long ItemId
	{
		get
		{
			return (long)GetValue(ItemIdProperty);
		}
		set
		{
			SetValue(ItemIdProperty, value);
		}
	}

	public bool IsValid => ItemId > 0;

	public string ValidStatus
	{
		get
		{
			return (string)GetValue(ValidStatusProperty);
		}
		set
		{
			SetValue(ValidStatusProperty, value);
		}
	}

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
		if (string.IsNullOrWhiteSpace(value))
		{
			Update();
			return;
		}
		long.TryParse(value.Split(new char[1] { '=' }, 2)[1].Trim(' '), out var result);
		if (result <= 0)
		{
			Update();
		}
		else
		{
			ItemId = result;
		}
	}

	public override string ToINIValue()
	{
		return base.ToComplexINIValue(resultWithinBrackets: false);
	}

	public override bool ShouldSave()
	{
		return IsValid;
	}

	public void Update()
	{
		ValidStatus = (IsValid ? "Y" : "W");
	}
}
