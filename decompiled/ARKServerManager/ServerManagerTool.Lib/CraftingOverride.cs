using System.Linq;
using System.Runtime.Serialization;
using System.Windows;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class CraftingOverride : AggregateIniValue
{
	public static readonly DependencyProperty ItemClassStringProperty = DependencyProperty.Register("ItemClassString", typeof(string), typeof(CraftingOverride), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty BaseCraftingResourceRequirementsProperty = DependencyProperty.Register("BaseCraftingResourceRequirements", typeof(AggregateIniValueList<CraftingResourceRequirement>), typeof(CraftingOverride), new PropertyMetadata(null));

	public static readonly DependencyProperty ValidStatusProperty = DependencyProperty.Register("ValidStatus", typeof(string), typeof(CraftingOverride), new PropertyMetadata("N"));

	[DataMember]
	[AggregateIniValueEntry("")]
	public string ItemClassString
	{
		get
		{
			return (string)GetValue(ItemClassStringProperty);
		}
		set
		{
			SetValue(ItemClassStringProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", ValueWithinBrackets = true, ListValueWithinBrackets = true)]
	public AggregateIniValueList<CraftingResourceRequirement> BaseCraftingResourceRequirements
	{
		get
		{
			return (AggregateIniValueList<CraftingResourceRequirement>)GetValue(BaseCraftingResourceRequirementsProperty);
		}
		set
		{
			SetValue(BaseCraftingResourceRequirementsProperty, value);
		}
	}

	public string DisplayName => GameData.FriendlyItemNameForClass(ItemClassString);

	public bool IsValid
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(ItemClassString))
			{
				return BaseCraftingResourceRequirements.Count > 0;
			}
			return false;
		}
	}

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

	public CraftingOverride()
	{
		BaseCraftingResourceRequirements = new AggregateIniValueList<CraftingResourceRequirement>(null, null);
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
		string text = value.Split(new char[1] { '=' }, 2)[1].Trim(' ');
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

	public override string ToINIValue()
	{
		return base.ToComplexINIValue(resultWithinBrackets: true);
	}

	public void Update(bool recursive = true)
	{
		if (recursive && BaseCraftingResourceRequirements != null)
		{
			foreach (CraftingResourceRequirement baseCraftingResourceRequirement in BaseCraftingResourceRequirements)
			{
				baseCraftingResourceRequirement.Update();
			}
		}
		ValidStatus = ((!IsValid) ? "N" : (BaseCraftingResourceRequirements.Any((CraftingResourceRequirement i) => i.ValidStatus == "N") ? "N" : (BaseCraftingResourceRequirements.Any((CraftingResourceRequirement i) => i.ValidStatus == "W") ? "W" : (GameData.HasItemForClass(ItemClassString) ? "Y" : "W"))));
	}
}
