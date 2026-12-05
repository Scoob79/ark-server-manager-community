using System.Runtime.Serialization;
using System.Windows;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class CraftingResourceRequirement : AggregateIniValue
{
	public static readonly DependencyProperty ResourceItemTypeStringProperty = DependencyProperty.Register("ResourceItemTypeString", typeof(string), typeof(CraftingResourceRequirement), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty BaseResourceRequirementProperty = DependencyProperty.Register("BaseResourceRequirement", typeof(float), typeof(CraftingResourceRequirement), new PropertyMetadata(1f));

	public static readonly DependencyProperty CraftingRequireExactResourceTypeProperty = DependencyProperty.Register("CraftingRequireExactResourceType", typeof(bool), typeof(CraftingResourceRequirement), new PropertyMetadata(false));

	public static readonly DependencyProperty ValidStatusProperty = DependencyProperty.Register("ValidStatus", typeof(string), typeof(CraftingResourceRequirement), new PropertyMetadata("N"));

	[DataMember]
	[AggregateIniValueEntry("")]
	public string ResourceItemTypeString
	{
		get
		{
			return (string)GetValue(ResourceItemTypeStringProperty);
		}
		set
		{
			SetValue(ResourceItemTypeStringProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float BaseResourceRequirement
	{
		get
		{
			return (float)GetValue(BaseResourceRequirementProperty);
		}
		set
		{
			SetValue(BaseResourceRequirementProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", Key = "bCraftingRequireExactResourceType")]
	public bool CraftingRequireExactResourceType
	{
		get
		{
			return (bool)GetValue(CraftingRequireExactResourceTypeProperty);
		}
		set
		{
			SetValue(CraftingRequireExactResourceTypeProperty, value);
		}
	}

	public string DisplayName => GameData.FriendlyItemNameForClass(ResourceItemTypeString);

	public bool IsValid => !string.IsNullOrWhiteSpace(ResourceItemTypeString);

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
		base.FromComplexINIValue(value);
	}

	public override string ToINIValue()
	{
		return base.ToComplexINIValue(resultWithinBrackets: false);
	}

	public void Update()
	{
		ValidStatus = ((!IsValid) ? "N" : (GameData.HasItemForClass(ResourceItemTypeString) ? "Y" : "W"));
	}
}
