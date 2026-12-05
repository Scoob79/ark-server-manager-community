using System.Runtime.Serialization;
using System.Windows;
using ServerManagerTool.Common.Attibutes;

namespace ServerManagerTool.Lib;

[DataContract]
public class PGMTerrainXYZ : PGMTerrainXY
{
	public static readonly DependencyProperty ZProperty = DependencyProperty.Register("Z", typeof(float), typeof(PGMTerrainXYZ), new PropertyMetadata(1f));

	[DataMember]
	[AggregateIniValueEntry("")]
	public float Z
	{
		get
		{
			return (float)GetValue(ZProperty);
		}
		set
		{
			SetValue(ZProperty, value);
		}
	}

	public PGMTerrainXYZ()
	{
	}

	public PGMTerrainXYZ(float x, float y, float z)
		: base(x, y)
	{
		Z = z;
	}
}
