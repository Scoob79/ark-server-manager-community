using System.Runtime.Serialization;
using System.Windows;
using System.Xml.Serialization;

namespace ServerManagerTool.Lib;

[DataContract]
public class Level : DependencyObject
{
	public static readonly DependencyProperty LevelIndexProperty = DependencyProperty.Register("LevelIndex", typeof(int), typeof(Level), new PropertyMetadata(0));

	public static readonly DependencyProperty XPRequiredProperty = DependencyProperty.Register("XPRequired", typeof(long), typeof(Level), new PropertyMetadata(0L));

	public static readonly DependencyProperty EngramPointsProperty = DependencyProperty.Register("EngramPoints", typeof(long), typeof(Level), new PropertyMetadata(0L));

	public static readonly DependencyProperty XPTotalProperty = DependencyProperty.Register("XPTotal", typeof(long), typeof(Level), new PropertyMetadata(0L));

	public static readonly DependencyProperty EngramTotalProperty = DependencyProperty.Register("EngramTotal", typeof(long), typeof(Level), new PropertyMetadata(0L));

	public static readonly DependencyProperty ShowColoredProperty = DependencyProperty.Register("ShowColored", typeof(bool), typeof(Level), new PropertyMetadata(false));

	[DataMember]
	public int LevelIndex
	{
		get
		{
			return (int)GetValue(LevelIndexProperty);
		}
		set
		{
			SetValue(LevelIndexProperty, value);
		}
	}

	[DataMember]
	public long XPRequired
	{
		get
		{
			return (long)GetValue(XPRequiredProperty);
		}
		set
		{
			SetValue(XPRequiredProperty, value);
		}
	}

	[DataMember]
	public long EngramPoints
	{
		get
		{
			return (long)GetValue(EngramPointsProperty);
		}
		set
		{
			SetValue(EngramPointsProperty, value);
		}
	}

	[XmlIgnore]
	public long XPTotal
	{
		get
		{
			return (long)GetValue(XPTotalProperty);
		}
		set
		{
			SetValue(XPTotalProperty, value);
		}
	}

	[XmlIgnore]
	public long EngramTotal
	{
		get
		{
			return (long)GetValue(EngramTotalProperty);
		}
		set
		{
			SetValue(EngramTotalProperty, value);
		}
	}

	public bool ShowColored
	{
		get
		{
			return (bool)GetValue(ShowColoredProperty);
		}
		set
		{
			SetValue(ShowColoredProperty, value);
		}
	}

	public string GetINISubValueForXP()
	{
		return $"ExperiencePointsForLevel[{LevelIndex}]={XPRequired}";
	}

	public string GetINIValueForEngramPointsEarned()
	{
		return $"OverridePlayerLevelEngramPoints={EngramPoints}";
	}

	internal Level Duplicate()
	{
		return new Level
		{
			XPRequired = XPRequired,
			EngramPoints = EngramPoints
		};
	}
}
