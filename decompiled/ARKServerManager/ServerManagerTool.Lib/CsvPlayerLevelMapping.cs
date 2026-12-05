using TinyCsvParser.Mapping;

namespace ServerManagerTool.Lib;

public class CsvPlayerLevelMapping : CsvMapping<ImportLevel>
{
	public CsvPlayerLevelMapping()
	{
		MapProperty(0, (ImportLevel x) => x.LevelIndex);
		MapProperty(1, (ImportLevel x) => x.XPRequired);
		MapProperty(2, (ImportLevel x) => x.EngramPoints);
	}
}
