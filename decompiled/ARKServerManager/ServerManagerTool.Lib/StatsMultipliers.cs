using System.Runtime.Serialization;

namespace ServerManagerTool.Lib;

[DataContract]
public class StatsMultipliers
{
	[DataMember]
	public float Player { get; set; }

	[DataMember]
	public float WildDino { get; set; }

	[DataMember]
	public float TamedDino { get; set; }
}
