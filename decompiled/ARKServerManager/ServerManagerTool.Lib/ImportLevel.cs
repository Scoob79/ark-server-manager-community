namespace ServerManagerTool.Lib;

public class ImportLevel
{
	public int LevelIndex { get; set; }

	public long XPRequired { get; set; }

	public long EngramPoints { get; set; }

	public Level AsLevel()
	{
		return new Level
		{
			LevelIndex = LevelIndex,
			XPRequired = XPRequired,
			EngramPoints = EngramPoints
		};
	}
}
