using System.Windows;

namespace ServerManagerTool.Common.Model;

public class CustomItem : DependencyObject
{
	public static readonly DependencyProperty ItemKeyProperty = DependencyProperty.Register("ItemKey", typeof(string), typeof(CustomItem), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ItemValueProperty = DependencyProperty.Register("ItemValue", typeof(string), typeof(CustomItem), new PropertyMetadata(string.Empty));

	public string ItemKey
	{
		get
		{
			return (string)GetValue(ItemKeyProperty);
		}
		set
		{
			SetValue(ItemKeyProperty, value);
		}
	}

	public string ItemValue
	{
		get
		{
			return (string)GetValue(ItemValueProperty);
		}
		set
		{
			SetValue(ItemValueProperty, value);
		}
	}

	public static CustomItem FromINIValue(string value)
	{
		CustomItem customItem = new CustomItem();
		customItem.InitializeFromINIValue(value);
		return customItem;
	}

	protected virtual void InitializeFromINIValue(string value)
	{
		string[] array = value.Split(new char[1] { '=' }, 2);
		if (array.Length > 1)
		{
			ItemKey = array[0];
			ItemValue = array[1];
		}
		else if (array.Length != 0)
		{
			ItemKey = array[0];
			ItemValue = string.Empty;
		}
	}

	public virtual string ToINIValue()
	{
		return ToString();
	}

	public override string ToString()
	{
		if (string.IsNullOrWhiteSpace(ItemKey))
		{
			return null;
		}
		return ItemKey + "=" + ItemValue;
	}
}
