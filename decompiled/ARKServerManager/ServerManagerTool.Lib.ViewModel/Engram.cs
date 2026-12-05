using System.Reflection;
using System.Windows;

namespace ServerManagerTool.Lib.ViewModel;

public class Engram : DependencyObject
{
	public static readonly DependencyProperty EngramClassNameProperty = DependencyProperty.Register("EngramClassName", typeof(string), typeof(Engram), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty EngramLevelRequirementProperty = DependencyProperty.Register("EngramLevelRequirement", typeof(int), typeof(Engram), new PropertyMetadata(0));

	public static readonly DependencyProperty EngramPointsCostProperty = DependencyProperty.Register("EngramPointsCost", typeof(int), typeof(Engram), new PropertyMetadata(0));

	public static readonly DependencyProperty ModProperty = DependencyProperty.Register("Mod", typeof(string), typeof(Engram), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty KnownEngramProperty = DependencyProperty.Register("KnownEngram", typeof(bool), typeof(Engram), new PropertyMetadata(false));

	public static readonly DependencyProperty IsTekgramProperty = DependencyProperty.Register("IsTekgram", typeof(bool), typeof(EngramEntry), new PropertyMetadata(false));

	public string EngramClassName
	{
		get
		{
			return (string)GetValue(EngramClassNameProperty);
		}
		set
		{
			SetValue(EngramClassNameProperty, value);
		}
	}

	public int EngramLevelRequirement
	{
		get
		{
			return (int)GetValue(EngramLevelRequirementProperty);
		}
		set
		{
			SetValue(EngramLevelRequirementProperty, value);
		}
	}

	public int EngramPointsCost
	{
		get
		{
			return (int)GetValue(EngramPointsCostProperty);
		}
		set
		{
			SetValue(EngramPointsCostProperty, value);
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

	public bool KnownEngram
	{
		get
		{
			return (bool)GetValue(KnownEngramProperty);
		}
		set
		{
			SetValue(KnownEngramProperty, value);
		}
	}

	public bool IsTekgram
	{
		get
		{
			return (bool)GetValue(IsTekgramProperty);
		}
		set
		{
			SetValue(IsTekgramProperty, value);
		}
	}

	public string DisplayName => GameData.FriendlyEngramNameForClass(EngramClassName);

	public string DisplayMod => GameData.FriendlyNameForClass("Mod_" + Mod, returnNullIfNotFound: true) ?? Mod;

	public Engram Duplicate()
	{
		PropertyInfo[] properties = GetType().GetProperties();
		Engram engram = new Engram();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			if (propertyInfo.CanWrite)
			{
				propertyInfo.SetValue(engram, propertyInfo.GetValue(this));
			}
		}
		return engram;
	}
}
