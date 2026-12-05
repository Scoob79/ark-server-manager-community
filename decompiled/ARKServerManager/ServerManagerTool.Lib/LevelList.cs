using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class LevelList : SortableObservableCollection<Level>
{
	private const bool WORKAROUND_FOR_ENGRAM_LIST = true;

	public static readonly Regex XPRegex = new Regex("ExperiencePointsForLevel\\[(?<level>\\d*)]=(?<xp>\\d*)", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Compiled);

	public static readonly Regex EngramRegex = new Regex("OverridePlayerLevelEngramPoints=(?<points>\\d*)", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Compiled);

	public static int AdditionalLevels = GameData.LevelsPlayerAdditional;

	public void RemoveLevel(Level level)
	{
		Remove(level);
		UpdateTotals();
	}

	public void AddRange(IEnumerable<Level> levels)
	{
		foreach (Level level in levels)
		{
			Add(level);
		}
		UpdateTotals();
	}

	public void AddNewLevel(Level afterLevel)
	{
		AddNewLevel(afterLevel, 1);
	}

	public void AddNewLevel(Level afterLevel, int xpIncrease)
	{
		Level item = new Level
		{
			LevelIndex = 0,
			XPRequired = afterLevel.XPRequired + xpIncrease,
			EngramPoints = afterLevel.EngramPoints
		};
		Insert(IndexOf(afterLevel) + 1, item);
		UpdateTotals();
	}

	public void UpdateTotals()
	{
		int num = 0;
		long num2 = 0L;
		long num3 = 0L;
		foreach (Level item in this.OrderBy((Level l) => l.XPRequired))
		{
			num2 += item.XPRequired;
			num3 += item.EngramPoints;
			item.XPTotal = num2;
			item.EngramTotal = num3;
			item.LevelIndex = num;
			item.ShowColored = num >= base.Count - AdditionalLevels;
			num++;
		}
		Sort((Level f) => f.LevelIndex);
	}

	public string ToINIValueForXP()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelExperienceRampOverrides=(");
		stringBuilder.Append(string.Join(",", from l in this
			orderby l.XPRequired
			select l.GetINISubValueForXP()));
		stringBuilder.Append(')');
		return stringBuilder.ToString();
	}

	public List<string> ToINIValuesForEngramPoints()
	{
		List<string> list = new List<string>();
		list.Add(new Level().GetINIValueForEngramPointsEarned());
		foreach (Level item in this.OrderBy((Level l) => l.XPRequired))
		{
			list.Add(item.GetINIValueForEngramPointsEarned());
		}
		return list;
	}

	public static LevelList FromINIValues(string xpValue, IEnumerable<string> engramValues = null)
	{
		LevelList levelList = new LevelList();
		Match match = XPRegex.Match(xpValue);
		Match match2 = ((engramValues == null) ? null : EngramRegex.Match(string.Join(" ", engramValues)));
		if (match2 != null)
		{
			match2 = match2.NextMatch();
		}
		int result;
		long result2;
		while (match.Success && (engramValues == null || match2.Success) && int.TryParse(match.Groups["level"].Value, out result) && long.TryParse(match.Groups["xp"].Value, out result2))
		{
			long result3 = 0L;
			if (match2 != null && !long.TryParse(match2.Groups["points"].Value, out result3))
			{
				break;
			}
			levelList.Add(new Level
			{
				LevelIndex = result,
				XPRequired = result2,
				EngramPoints = result3
			});
			match = match.NextMatch();
			if (match2 != null)
			{
				match2 = match2.NextMatch();
			}
		}
		levelList.UpdateTotals();
		return levelList;
	}
}
