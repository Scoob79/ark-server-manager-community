using System.Runtime.Serialization;
using System.Windows;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class StackSizeOverride : AggregateIniValue
{
	public static readonly DependencyProperty ItemClassStringProperty = DependencyProperty.Register("ItemClassString", typeof(string), typeof(StackSizeOverride), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty IgnoreMultiplierProperty = DependencyProperty.Register("IgnoreMultiplier", typeof(bool), typeof(StackSizeOverride), new PropertyMetadata(true));

	public static readonly DependencyProperty MaxItemQuantityProperty = DependencyProperty.Register("MaxItemQuantity", typeof(int), typeof(StackSizeOverride), new PropertyMetadata(1));

	public static readonly DependencyProperty ValidStatusProperty = DependencyProperty.Register("ValidStatus", typeof(string), typeof(StackSizeOverride), new PropertyMetadata("N"));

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

	public bool IgnoreMultiplier
	{
		get
		{
			return (bool)GetValue(IgnoreMultiplierProperty);
		}
		set
		{
			SetValue(IgnoreMultiplierProperty, value);
		}
	}

	public int MaxItemQuantity
	{
		get
		{
			return (int)GetValue(MaxItemQuantityProperty);
		}
		set
		{
			SetValue(MaxItemQuantityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public StackSizeQuantity Quantity { get; set; }

	public string DisplayName => GameData.FriendlyItemNameForClass(ItemClassString);

	public bool IsValid => !string.IsNullOrWhiteSpace(ItemClassString);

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

	public StackSizeOverride()
	{
		Quantity = new StackSizeQuantity();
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
		if (Quantity != null)
		{
			IgnoreMultiplier = Quantity.IgnoreMultiplier;
			MaxItemQuantity = Quantity.MaxItemQuantity;
		}
	}

	public override string ToINIValue()
	{
		if (Quantity != null)
		{
			Quantity.IgnoreMultiplier = IgnoreMultiplier;
			Quantity.MaxItemQuantity = MaxItemQuantity;
		}
		return base.ToComplexINIValue(resultWithinBrackets: true);
	}

	public override bool ShouldSave()
	{
		return IsValid;
	}

	public void Update()
	{
		ValidStatus = ((!IsValid) ? "N" : (GameData.HasItemForClass(ItemClassString) ? "Y" : "W"));
	}
}
