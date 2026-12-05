using System.Reflection;
using System.Windows;

namespace ServerManagerTool.Lib.ViewModel;

public class PrimalItem : DependencyObject
{
	public static readonly DependencyProperty ClassNameProperty = DependencyProperty.Register("ClassName", typeof(string), typeof(PrimalItem), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ModProperty = DependencyProperty.Register("Mod", typeof(string), typeof(PrimalItem), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty KnownItemProperty = DependencyProperty.Register("KnownItem", typeof(bool), typeof(PrimalItem), new PropertyMetadata(false));

	public static readonly DependencyProperty CategoryProperty = DependencyProperty.Register("Category", typeof(string), typeof(PrimalItem), new PropertyMetadata(string.Empty));

	public string ClassName
	{
		get
		{
			return (string)GetValue(ClassNameProperty);
		}
		set
		{
			SetValue(ClassNameProperty, value);
		}
	}

	public string Mod
	{
		get
		{
			return (string)GetValue(ModProperty);
		}
		set
		{
			SetValue(ModProperty, value);
		}
	}

	public bool KnownItem
	{
		get
		{
			return (bool)GetValue(KnownItemProperty);
		}
		set
		{
			SetValue(KnownItemProperty, value);
		}
	}

	public string Category
	{
		get
		{
			return (string)GetValue(CategoryProperty);
		}
		set
		{
			SetValue(CategoryProperty, value);
		}
	}

	public string DisplayName => GameData.FriendlyItemNameForClass(ClassName);

	public string DisplayMod => GameData.FriendlyNameForClass("Mod_" + Mod, returnNullIfNotFound: true) ?? Mod;

	public PrimalItem Duplicate()
	{
		PropertyInfo[] properties = GetType().GetProperties();
		PrimalItem primalItem = new PrimalItem();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			if (propertyInfo.CanWrite)
			{
				propertyInfo.SetValue(primalItem, propertyInfo.GetValue(this));
			}
		}
		return primalItem;
	}
}
