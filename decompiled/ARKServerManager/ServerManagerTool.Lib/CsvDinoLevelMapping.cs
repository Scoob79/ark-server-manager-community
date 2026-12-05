using TinyCsvParser.Mapping;

namespace ServerManagerTool.Lib;

public class CsvDinoLevelMapping : CsvMapping<ImportLevel>
{
	public CsvDinoLevelMapping()
	{
		MapProperty(0, (ImportLevel x) => x.LevelIndex);
		MapProperty(1, (ImportLevel x) => x.XPRequired);
	}
}
