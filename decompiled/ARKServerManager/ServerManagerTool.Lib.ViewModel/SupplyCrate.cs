using System.Reflection;
using System.Windows;

namespace ServerManagerTool.Lib.ViewModel;

public class SupplyCrate : DependencyObject
{
	public static readonly DependencyProperty ClassNameProperty = DependencyProperty.Register("ClassName", typeof(string), typeof(SupplyCrate), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ModProperty = DependencyProperty.Register("Mod", typeof(string), typeof(SupplyCrate), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty KnownSupplyCrateProperty = DependencyProperty.Register("KnownSupplyCrate", typeof(bool), typeof(SupplyCrate), new PropertyMetadata(false));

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

	public bool KnownSupplyCrate
	{
		get
		{
			return (bool)GetValue(KnownSupplyCrateProperty);
		}
		set
		{
			SetValue(KnownSupplyCrateProperty, value);
		}
	}

	public string DisplayName => GameData.FriendlySupplyCrateNameForClass(ClassName);

	public string DisplayMod => GameData.FriendlyNameForClass("Mod_" + Mod, returnNullIfNotFound: true) ?? Mod;

	public SupplyCrate Duplicate()
	{
		PropertyInfo[] properties = GetType().GetProperties();
		SupplyCrate supplyCrate = new SupplyCrate();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			if (propertyInfo.CanWrite)
			{
				propertyInfo.SetValue(supplyCrate, propertyInfo.GetValue(this));
			}
		}
		return supplyCrate;
	}
}
