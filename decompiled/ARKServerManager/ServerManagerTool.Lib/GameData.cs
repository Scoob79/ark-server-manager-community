using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Enums;
using ServerManagerTool.Lib.ViewModel;
using ServerManagerTool.Utils;
using WPFSharp.Globalizer;

namespace ServerManagerTool.Lib;

public static class GameData
{
	public const string MOD_ALL = "All";

	public const string MOD_UNKNOWN = "Unknown";

	public const string RCONINPUTMODE_COMMAND = "Command";

	public static string MainDataFolder = Path.Combine(Environment.CurrentDirectory, Config.Default.GameDataDir);

	public static string UserDataFolder = Path.Combine(Config.Default.DataDir, Config.Default.GameDataDir);

	public static long DefaultMaxExperiencePointsDino = 10L;

	public static long DefaultMaxExperiencePointsPlayer = 5L;

	private static MainGameData gameData = null;

	private static DinoSpawn[] dinoSpawns = new DinoSpawn[0];

	private static ClassMultiplier[] dinoMultipliers = new ClassMultiplier[0];

	private static Engram[] engrams = new Engram[0];

	private static PrimalItem[] items = new PrimalItem[0];

	private static ResourceClassMultiplier[] resourceMultipliers = new ResourceClassMultiplier[0];

	private static MapSpawner[] mapSpawners = new MapSpawner[0];

	private static SupplyCrate[] supplyCrates = new SupplyCrate[0];

	private static ComboBoxItem[] gameMaps = new ComboBoxItem[1]
	{
		new ComboBoxItem
		{
			ValueMember = "",
			DisplayMember = ""
		}
	};

	private static ComboBoxItem[] gameMapsSotF = new ComboBoxItem[1]
	{
		new ComboBoxItem
		{
			ValueMember = "",
			DisplayMember = ""
		}
	};

	private static ComboBoxItem[] totalConversions = new ComboBoxItem[1]
	{
		new ComboBoxItem
		{
			ValueMember = "",
			DisplayMember = ""
		}
	};

	private static ComboBoxItem[] totalConversionsSotF = new ComboBoxItem[1]
	{
		new ComboBoxItem
		{
			ValueMember = "",
			DisplayMember = ""
		}
	};

	private static Level[] levelsDino = new Level[1]
	{
		new Level
		{
			XPRequired = 10L
		}
	};

	private static Level[] levelsPlayer = new Level[1]
	{
		new Level
		{
			XPRequired = 5L,
			EngramPoints = 8L
		}
	};

	public static int LevelsPlayerAdditional = 0;

	private static ComboBoxItem[] branches = new ComboBoxItem[1]
	{
		new ComboBoxItem
		{
			ValueMember = "",
			DisplayMember = FriendlyNameForClass(Config.Default.DefaultServerBranchName)
		}
	};

	private static ComboBoxItem[] branchesSotF = new ComboBoxItem[1]
	{
		new ComboBoxItem
		{
			ValueMember = "",
			DisplayMember = FriendlyNameForClass(Config.Default.DefaultServerBranchName)
		}
	};

	private static ComboBoxItem[] events = new ComboBoxItem[1]
	{
		new ComboBoxItem
		{
			ValueMember = "",
			DisplayMember = string.Empty
		}
	};

	private static ComboBoxItem[] eventsSotF = new ComboBoxItem[1]
	{
		new ComboBoxItem
		{
			ValueMember = "",
			DisplayMember = string.Empty
		}
	};

	private static ComboBoxItem[] rconInputModes = new ComboBoxItem[1]
	{
		new ComboBoxItem
		{
			ValueMember = "Command",
			DisplayMember = FriendlyNameForClass("InputMode_Command")
		}
	};

	public static IEnumerable<Level> LevelsDino => levelsDino.Select((Level l) => l.Duplicate());

	public static IEnumerable<Level> LevelsPlayer => levelsPlayer.Select((Level l) => l.Duplicate());

	public static event EventHandler GameDataLoaded;

	public static void Initialize()
	{
		Load();
		OnGameDataLoaded();
	}

	private static void Load()
	{
		GameDataUtils.ReadAllData(out gameData, MainDataFolder, Config.Default.GameDataExtension, Config.Default.GameDataApplication);
		MainGameData data = new MainGameData();
		if (!UserDataFolder.Equals(MainDataFolder, StringComparison.OrdinalIgnoreCase))
		{
			GameDataUtils.ReadAllData(out data, UserDataFolder, Config.Default.GameDataExtension, Config.Default.GameDataApplication, isUserData: true);
		}
		gameData.Creatures.AddRange(data.Creatures);
		dinoSpawns = gameData.Creatures.ConvertAll((CreatureDataItem item) => new DinoSpawn
		{
			ClassName = item.ClassName,
			Mod = item.Mod,
			KnownDino = true,
			DinoNameTag = item.NameTag
		}).ToArray();
		dinoMultipliers = gameData.Creatures.ConvertAll((CreatureDataItem item) => new ClassMultiplier
		{
			ClassName = item.ClassName
		}).ToArray();
		gameData.Engrams.AddRange(data.Engrams);
		engrams = gameData.Engrams.ConvertAll((EngramDataItem item) => new Engram
		{
			EngramClassName = item.ClassName,
			EngramLevelRequirement = item.Level,
			EngramPointsCost = item.Points,
			Mod = item.Mod,
			KnownEngram = true,
			IsTekgram = item.IsTekGram
		}).ToArray();
		gameData.Items.AddRange(data.Items);
		items = gameData.Items.ConvertAll((ItemDataItem item) => new PrimalItem
		{
			ClassName = item.ClassName,
			Mod = item.Mod,
			KnownItem = true,
			Category = item.Category
		}).ToArray();
		resourceMultipliers = (from item in gameData.Items
			where item.IsHarvestable
			select new ResourceClassMultiplier
			{
				ClassName = item.ClassName,
				Mod = item.Mod,
				KnownResource = true
			}).ToArray();
		gameData.MapSpawners.AddRange(data.MapSpawners);
		mapSpawners = gameData.MapSpawners.ConvertAll((MapSpawnerDataItem item) => new MapSpawner
		{
			ClassName = item.ClassName,
			Mod = item.Mod,
			KnownSpawner = true
		}).ToArray();
		gameData.SupplyCrates.AddRange(data.SupplyCrates);
		List<SupplyCrate> list = gameData.SupplyCrates.ConvertAll((SupplyCrateDataItem item) => new SupplyCrate
		{
			ClassName = item.ClassName,
			Mod = item.Mod,
			KnownSupplyCrate = true
		});
		gameData.Inventories.AddRange(data.Inventories);
		list.AddRange(gameData.Inventories.ConvertAll((InventoryDataItem item) => new SupplyCrate
		{
			ClassName = item.ClassName,
			Mod = item.Mod,
			KnownSupplyCrate = true
		}));
		supplyCrates = list.ToArray();
		gameData.GameMaps.AddRange(data.GameMaps);
		if (gameData.GameMaps.Count > 0)
		{
			List<ComboBoxItem> list2 = gameMaps.ToList();
			list2.AddRange(from item in gameData.GameMaps
				where !item.IsSotF
				select new ComboBoxItem
				{
					ValueMember = item.ClassName,
					DisplayMember = item.Description
				});
			List<ComboBoxItem> list3 = gameMapsSotF.ToList();
			list3.AddRange(from item in gameData.GameMaps
				where item.IsSotF
				select new ComboBoxItem
				{
					ValueMember = item.ClassName,
					DisplayMember = item.Description
				});
			gameMaps = list2.ToArray();
			gameMapsSotF = list3.ToArray();
		}
		gameData.TotalConversions.AddRange(data.TotalConversions);
		if (gameData.TotalConversions.Count > 0)
		{
			List<ComboBoxItem> list4 = totalConversions.ToList();
			list4.AddRange(from item in gameData.TotalConversions
				where !item.IsSotF
				select new ComboBoxItem
				{
					ValueMember = item.ClassName,
					DisplayMember = item.Description
				});
			List<ComboBoxItem> list5 = totalConversionsSotF.ToList();
			list5.AddRange(from item in gameData.TotalConversions
				where item.IsSotF
				select new ComboBoxItem
				{
					ValueMember = item.ClassName,
					DisplayMember = item.Description
				});
			totalConversions = list4.ToArray();
			totalConversionsSotF = list5.ToArray();
		}
		if (data.CreatureLevels.Count > 0)
		{
			gameData.CreatureLevels = data.CreatureLevels;
		}
		if (gameData.CreatureLevels.Count > 0)
		{
			levelsDino = gameData.CreatureLevels.ConvertAll((CreatureLevelDataItem item) => new Level
			{
				XPRequired = item.XPRequired
			}).ToArray();
			DefaultMaxExperiencePointsDino = levelsDino.Max((Level l) => l.XPRequired) + 1;
		}
		if (data.PlayerLevels.Count > 0)
		{
			gameData.PlayerLevels = data.PlayerLevels;
		}
		LevelsPlayerAdditional = data.PlayerAdditionalLevels;
		if (gameData.PlayerLevels.Count > 0)
		{
			levelsPlayer = gameData.PlayerLevels.ConvertAll((PlayerLevelDataItem item) => new Level
			{
				EngramPoints = item.EngramPoints,
				XPRequired = item.XPRequired
			}).ToArray();
			DefaultMaxExperiencePointsPlayer = levelsPlayer.Max((Level l) => l.XPRequired) + 1;
		}
		if (gameData.PlayerAdditionalLevels > LevelsPlayerAdditional)
		{
			LevelsPlayerAdditional = gameData.PlayerAdditionalLevels;
		}
		gameData.Branches.AddRange(data.Branches);
		if (gameData.Branches.Count > 0)
		{
			List<ComboBoxItem> list6 = branches.ToList();
			list6.AddRange(from item in gameData.Branches
				where !item.IsSotF
				select new ComboBoxItem
				{
					ValueMember = item.BranchName,
					DisplayMember = item.Description
				});
			List<ComboBoxItem> list7 = branchesSotF.ToList();
			list7.AddRange(from item in gameData.Branches
				where item.IsSotF
				select new ComboBoxItem
				{
					ValueMember = item.BranchName,
					DisplayMember = item.Description
				});
			branches = list6.ToArray();
			branchesSotF = list7.ToArray();
		}
		gameData.Events.AddRange(data.Events);
		if (gameData.Events.Count > 0)
		{
			List<ComboBoxItem> list8 = events.ToList();
			list8.AddRange(from item in gameData.Events
				where !item.IsSotF
				select new ComboBoxItem
				{
					ValueMember = item.EventName,
					DisplayMember = item.Description
				});
			List<ComboBoxItem> list9 = eventsSotF.ToList();
			list9.AddRange(from item in gameData.Events
				where item.IsSotF
				select new ComboBoxItem
				{
					ValueMember = item.EventName,
					DisplayMember = item.Description
				});
			events = list8.ToArray();
			eventsSotF = list9.ToArray();
		}
		gameData.OfficialMods.AddRange(data.OfficialMods);
		if (gameData.OfficialMods.Count > 0)
		{
			ModUtils.AddOfficialMods((from m in gameData.OfficialMods
				where !string.IsNullOrWhiteSpace(m.ModId)
				select m.ModId).ToList());
		}
		gameData.RconInputModes.AddRange(data.RconInputModes);
		if (gameData.RconInputModes.Count > 0)
		{
			List<ComboBoxItem> list10 = rconInputModes.ToList();
			list10.AddRange(gameData.RconInputModes.Select((RconInputModeItem item) => new ComboBoxItem
			{
				ValueMember = item.Command,
				DisplayMember = item.Description
			}));
			rconInputModes = list10.ToArray();
		}
	}

	private static void OnGameDataLoaded()
	{
		GameData.GameDataLoaded?.Invoke(null, EventArgs.Empty);
	}

	public static void Reload()
	{
		gameData = null;
		Load();
		OnGameDataLoaded();
	}

	public static string FriendlyNameForClass(string className, bool returnNullIfNotFound = false)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(className))
		{
			obj = GlobalizedApplication.Instance.GetResourceString(className);
			if (obj == null)
			{
				if (!returnNullIfNotFound)
				{
					return className;
				}
				return null;
			}
		}
		else
		{
			if (!returnNullIfNotFound)
			{
				return string.Empty;
			}
			obj = null;
		}
		return (string)obj;
	}

	public static IEnumerable<DinoSpawn> GetDinoSpawns()
	{
		return dinoSpawns.Select((DinoSpawn d) => d.Duplicate<DinoSpawn>());
	}

	public static IEnumerable<NPCReplacement> GetNPCReplacements()
	{
		return dinoSpawns.Select((DinoSpawn d) => new NPCReplacement
		{
			FromClassName = d.ClassName,
			ToClassName = d.ClassName
		});
	}

	public static bool HasCreatureForClass(string className)
	{
		if (!string.IsNullOrWhiteSpace(className))
		{
			return dinoSpawns.Any((DinoSpawn e) => e.ClassName.Equals(className));
		}
		return false;
	}

	public static bool IsSpawnableForClass(string className)
	{
		return gameData?.Creatures?.FirstOrDefault((CreatureDataItem c) => c.ClassName.Equals(className))?.IsSpawnable ?? true;
	}

	public static DinoTamable IsTameableForClass(string className)
	{
		return gameData?.Creatures?.FirstOrDefault((CreatureDataItem c) => c.ClassName.Equals(className))?.IsTameable ?? DinoTamable.True;
	}

	public static DinoBreedingable IsBreedingableForClass(string className)
	{
		return gameData?.Creatures?.FirstOrDefault((CreatureDataItem c) => c.ClassName.Equals(className))?.IsBreedingable ?? DinoBreedingable.True;
	}

	public static string NameTagForClass(string className, bool returnEmptyIfNotFound = false)
	{
		object obj = gameData?.Creatures?.FirstOrDefault((CreatureDataItem c) => c.ClassName.Equals(className))?.NameTag;
		if (obj == null)
		{
			if (!returnEmptyIfNotFound)
			{
				return className;
			}
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static string FriendlyCreatureNameForClass(string className, bool returnEmptyIfNotFound = false)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(className))
		{
			obj = GlobalizedApplication.Instance.GetResourceString(className);
			if (obj == null)
			{
				obj = gameData?.Creatures?.FirstOrDefault((CreatureDataItem i) => i.ClassName.Equals(className))?.Description;
				if (obj == null)
				{
					if (!returnEmptyIfNotFound)
					{
						return className;
					}
					return string.Empty;
				}
			}
		}
		else
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static IEnumerable<ClassMultiplier> GetDinoMultipliers()
	{
		return dinoMultipliers.Select((ClassMultiplier d) => d.Duplicate<ClassMultiplier>());
	}

	public static IEnumerable<Engram> GetEngrams()
	{
		return engrams.Select((Engram d) => d.Duplicate());
	}

	public static IEnumerable<EngramEntry> GetEngramEntries()
	{
		return engrams.Select((Engram d) => new EngramEntry
		{
			EngramClassName = d.EngramClassName,
			EngramLevelRequirement = d.EngramLevelRequirement,
			EngramPointsCost = d.EngramPointsCost
		});
	}

	public static Engram GetEngramForClass(string className)
	{
		return engrams.FirstOrDefault((Engram e) => e.EngramClassName.Equals(className));
	}

	public static bool HasEngramForClass(string className)
	{
		if (!string.IsNullOrWhiteSpace(className))
		{
			return engrams.Any((Engram e) => e.EngramClassName.Equals(className));
		}
		return false;
	}

	public static bool IsTekgram(string className)
	{
		return engrams.Any((Engram e) => e.EngramClassName.Equals(className) && e.IsTekgram);
	}

	public static string FriendlyEngramNameForClass(string className, bool returnEmptyIfNotFound = false)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(className))
		{
			obj = GlobalizedApplication.Instance.GetResourceString(className);
			if (obj == null)
			{
				obj = gameData?.Engrams?.FirstOrDefault((EngramDataItem i) => i.ClassName.Equals(className))?.Description;
				if (obj == null)
				{
					if (!returnEmptyIfNotFound)
					{
						return className;
					}
					return string.Empty;
				}
			}
		}
		else
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static IEnumerable<PrimalItem> GetItems()
	{
		return items.Select((PrimalItem d) => d.Duplicate());
	}

	public static PrimalItem GetItemForClass(string className)
	{
		return items.FirstOrDefault((PrimalItem e) => e.ClassName.Equals(className));
	}

	public static bool HasItemForClass(string className)
	{
		if (!string.IsNullOrWhiteSpace(className))
		{
			return items.Any((PrimalItem e) => e.ClassName.Equals(className));
		}
		return false;
	}

	public static string FriendlyItemNameForClass(string className, bool returnEmptyIfNotFound = false)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(className))
		{
			obj = GlobalizedApplication.Instance.GetResourceString(className);
			if (obj == null)
			{
				obj = gameData?.Items?.FirstOrDefault((ItemDataItem i) => i.ClassName.Equals(className))?.Description;
				if (obj == null)
				{
					if (!returnEmptyIfNotFound)
					{
						return className;
					}
					return string.Empty;
				}
			}
		}
		else
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static string FriendlyItemModNameForClass(string className)
	{
		string text;
		if (!string.IsNullOrWhiteSpace(className))
		{
			text = FriendlyNameForClass("Mod_" + gameData?.Items?.FirstOrDefault((ItemDataItem i) => i.ClassName.Equals(className))?.Mod, returnNullIfNotFound: true);
			if (text == null)
			{
				return string.Empty;
			}
		}
		else
		{
			text = string.Empty;
		}
		return text;
	}

	public static IEnumerable<ResourceClassMultiplier> GetResourceMultipliers()
	{
		return resourceMultipliers.Select((ResourceClassMultiplier d) => d.Duplicate<ResourceClassMultiplier>());
	}

	public static ResourceClassMultiplier GetResourceMultiplierForClass(string className)
	{
		return resourceMultipliers.FirstOrDefault((ResourceClassMultiplier e) => e.ClassName.Equals(className));
	}

	public static bool HasResourceMultiplierForClass(string className)
	{
		if (!string.IsNullOrWhiteSpace(className))
		{
			return resourceMultipliers.Any((ResourceClassMultiplier e) => e.ClassName.Equals(className));
		}
		return false;
	}

	public static string FriendlyResourceNameForClass(string className)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(className))
		{
			obj = GlobalizedApplication.Instance.GetResourceString(className);
			if (obj == null)
			{
				obj = gameData?.Items?.FirstOrDefault((ItemDataItem i) => i.ClassName.Equals(className) && i.IsHarvestable)?.Description;
				if (obj == null)
				{
					return className;
				}
			}
		}
		else
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static IEnumerable<MapSpawner> GetMapSpawners()
	{
		return mapSpawners.Select((MapSpawner d) => d.Duplicate());
	}

	public static MapSpawner GetMapSpawnerForClass(string className)
	{
		return mapSpawners.FirstOrDefault((MapSpawner e) => e.ClassName.Equals(className));
	}

	public static bool HasMapSpawnerForClass(string className)
	{
		if (!string.IsNullOrWhiteSpace(className))
		{
			return mapSpawners.Any((MapSpawner e) => e.ClassName.Equals(className));
		}
		return false;
	}

	public static string FriendlyMapSpawnerNameForClass(string className, bool returnEmptyIfNotFound = false)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(className))
		{
			obj = GlobalizedApplication.Instance.GetResourceString(className);
			if (obj == null)
			{
				obj = gameData?.MapSpawners?.FirstOrDefault((MapSpawnerDataItem i) => i.ClassName.Equals(className))?.Description;
				if (obj == null)
				{
					if (!returnEmptyIfNotFound)
					{
						return className;
					}
					return string.Empty;
				}
			}
		}
		else
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static IEnumerable<SupplyCrate> GetSupplyCrates()
	{
		return supplyCrates.Select((SupplyCrate d) => d.Duplicate());
	}

	public static SupplyCrate GetSupplyCrateForClass(string className)
	{
		return supplyCrates.FirstOrDefault((SupplyCrate e) => e.ClassName.Equals(className));
	}

	public static bool HasSupplyCrateForClass(string className)
	{
		if (!string.IsNullOrWhiteSpace(className))
		{
			return supplyCrates.Any((SupplyCrate e) => e.ClassName.Equals(className));
		}
		return false;
	}

	public static string FriendlySupplyCrateNameForClass(string className, bool returnEmptyIfNotFound = false)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(className))
		{
			obj = GlobalizedApplication.Instance.GetResourceString(className);
			if (obj == null)
			{
				obj = gameData?.SupplyCrates?.FirstOrDefault((SupplyCrateDataItem i) => i.ClassName.Equals(className))?.Description;
				if (obj == null)
				{
					if (!returnEmptyIfNotFound)
					{
						return className;
					}
					return string.Empty;
				}
			}
		}
		else
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static string FriendlySupplyCrateModNameForClass(string className)
	{
		string text;
		if (!string.IsNullOrWhiteSpace(className))
		{
			text = FriendlyNameForClass("Mod_" + gameData?.SupplyCrates?.FirstOrDefault((SupplyCrateDataItem i) => i.ClassName.Equals(className))?.Mod, returnNullIfNotFound: true);
			if (text == null)
			{
				return string.Empty;
			}
		}
		else
		{
			text = string.Empty;
		}
		return text;
	}

	public static IEnumerable<ComboBoxItem> GetGameMaps()
	{
		return gameMaps.Select((ComboBoxItem d) => d.Duplicate());
	}

	public static string FriendlyMapNameForClass(string className, bool returnEmptyIfNotFound = false)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(className))
		{
			obj = GlobalizedApplication.Instance.GetResourceString("Map_" + className);
			if (obj == null)
			{
				obj = gameData?.GameMaps?.FirstOrDefault((GameMapDataItem i) => i.ClassName.Equals(className) && !i.IsSotF)?.Description;
				if (obj == null)
				{
					if (!returnEmptyIfNotFound)
					{
						return className;
					}
					return string.Empty;
				}
			}
		}
		else
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static IEnumerable<ComboBoxItem> GetGameMapsSotF()
	{
		return gameMapsSotF.Select((ComboBoxItem d) => d.Duplicate());
	}

	public static string FriendlyMapSotFNameForClass(string className, bool returnEmptyIfNotFound = false)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(className))
		{
			obj = GlobalizedApplication.Instance.GetResourceString("Map_" + className);
			if (obj == null)
			{
				obj = gameData?.GameMaps?.FirstOrDefault((GameMapDataItem i) => i.ClassName.Equals(className) && i.IsSotF)?.Description;
				if (obj == null)
				{
					if (!returnEmptyIfNotFound)
					{
						return className;
					}
					return string.Empty;
				}
			}
		}
		else
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static IEnumerable<ComboBoxItem> GetTotalConversions()
	{
		return totalConversions.Select((ComboBoxItem d) => d.Duplicate());
	}

	public static string FriendlyTotalConversionNameForClass(string className, bool returnEmptyIfNotFound = false)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(className))
		{
			obj = GlobalizedApplication.Instance.GetResourceString("TotalConv_" + className);
			if (obj == null)
			{
				obj = gameData?.TotalConversions?.FirstOrDefault((TotalConversionDataItem i) => i.ClassName.Equals(className) && !i.IsSotF)?.Description;
				if (obj == null)
				{
					if (!returnEmptyIfNotFound)
					{
						return className;
					}
					return string.Empty;
				}
			}
		}
		else
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static IEnumerable<ComboBoxItem> GetTotalConversionsSotF()
	{
		return totalConversionsSotF.Select((ComboBoxItem d) => d.Duplicate());
	}

	public static string FriendlyTotalConversionSotFNameForClass(string className, bool returnEmptyIfNotFound = false)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(className))
		{
			obj = GlobalizedApplication.Instance.GetResourceString("TotalConv_" + className);
			if (obj == null)
			{
				obj = gameData?.TotalConversions?.FirstOrDefault((TotalConversionDataItem i) => i.ClassName.Equals(className) && i.IsSotF)?.Description;
				if (obj == null)
				{
					if (!returnEmptyIfNotFound)
					{
						return className;
					}
					return string.Empty;
				}
			}
		}
		else
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	internal static IEnumerable<float> GetPerLevelStatsMultipliers_DinoWild()
	{
		return new float[12]
		{
			1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f,
			1f, 1f
		};
	}

	internal static IEnumerable<float> GetPerLevelStatsMultipliers_DinoTamed()
	{
		return new float[12]
		{
			0.2f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 0.17f, 1f,
			1f, 1f
		};
	}

	internal static IEnumerable<float> GetPerLevelStatsMultipliers_DinoTamedAdd()
	{
		return new float[12]
		{
			0.14f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 0.14f, 1f,
			1f, 1f
		};
	}

	internal static IEnumerable<float> GetPerLevelStatsMultipliers_DinoTamedAffinity()
	{
		return new float[12]
		{
			0.44f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 0.44f, 1f,
			1f, 1f
		};
	}

	internal static IEnumerable<float> GetBaseStatMultipliers_Player()
	{
		return new float[12]
		{
			1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f,
			1f, 1f
		};
	}

	internal static IEnumerable<float> GetPerLevelStatsMultipliers_Player()
	{
		return new float[12]
		{
			1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f,
			1f, 1f
		};
	}

	internal static IEnumerable<int> GetPerLevelMutagenLevelBoost_DinoWild()
	{
		return new int[12]
		{
			5, 5, 0, 0, 0, 0, 0, 5, 5, 0,
			0, 0
		};
	}

	internal static IEnumerable<int> GetPerLevelMutagenLevelBoost_DinoTamed()
	{
		return new int[12]
		{
			1, 1, 0, 0, 0, 0, 0, 1, 1, 0,
			0, 0
		};
	}

	internal static bool[] GetStatMultiplierInclusions_DinoWildPerLevel()
	{
		return new bool[12]
		{
			true, true, false, true, true, false, true, true, true, true,
			false, true
		};
	}

	internal static bool[] GetStatMultiplierInclusions_DinoTamedPerLevel()
	{
		return new bool[12]
		{
			true, true, false, true, true, false, true, true, true, true,
			false, true
		};
	}

	internal static bool[] GetStatMultiplierInclusions_DinoTamedAdd()
	{
		return new bool[12]
		{
			true, true, true, true, true, true, true, true, true, true,
			true, true
		};
	}

	internal static bool[] GetStatMultiplierInclusions_DinoTamedAffinity()
	{
		return new bool[12]
		{
			true, true, true, true, true, true, true, true, true, true,
			true, true
		};
	}

	internal static bool[] GetStatMultiplierInclusions_PlayerBase()
	{
		return new bool[12]
		{
			true, true, true, true, true, true, true, true, true, true,
			true, true
		};
	}

	internal static bool[] GetStatMultiplierInclusions_PlayerPerLevel()
	{
		return new bool[12]
		{
			true, true, false, true, true, true, true, true, true, true,
			true, true
		};
	}

	internal static bool[] GetMutagenLevelBoostInclusions_DinoWild()
	{
		return new bool[12]
		{
			true, true, true, true, true, true, true, true, true, true,
			true, true
		};
	}

	internal static bool[] GetMutagenLevelBoostInclusions_DinoTamed()
	{
		return new bool[12]
		{
			true, true, true, true, true, true, true, true, true, true,
			true, true
		};
	}

	public static IEnumerable<ComboBoxItem> GetBranches()
	{
		return branches.Select((ComboBoxItem d) => d.Duplicate());
	}

	public static string FriendlyBranchName(string branchName, bool returnEmptyIfNotFound = false)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(branchName))
		{
			obj = GlobalizedApplication.Instance.GetResourceString("Branch_" + branchName);
			if (obj == null)
			{
				obj = gameData?.Branches?.FirstOrDefault((BranchDataItem i) => i.BranchName.Equals(branchName) && !i.IsSotF)?.Description;
				if (obj == null)
				{
					if (!returnEmptyIfNotFound)
					{
						return branchName;
					}
					return string.Empty;
				}
			}
		}
		else
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static IEnumerable<ComboBoxItem> GetBranchesSotF()
	{
		return branchesSotF.Select((ComboBoxItem d) => d.Duplicate());
	}

	public static string FriendlyBranchSotFName(string branchName, bool returnEmptyIfNotFound = false)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(branchName))
		{
			obj = GlobalizedApplication.Instance.GetResourceString("Branch_" + branchName);
			if (obj == null)
			{
				obj = gameData?.Branches?.FirstOrDefault((BranchDataItem i) => i.BranchName.Equals(branchName) && i.IsSotF)?.Description;
				if (obj == null)
				{
					if (!returnEmptyIfNotFound)
					{
						return branchName;
					}
					return string.Empty;
				}
			}
		}
		else
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static IEnumerable<ComboBoxItem> GetEvents()
	{
		return events.Select((ComboBoxItem d) => d.Duplicate());
	}

	public static string FriendlyEventName(string eventName, bool returnEmptyIfNotFound = false)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(eventName))
		{
			obj = GlobalizedApplication.Instance.GetResourceString("Event_" + eventName);
			if (obj == null)
			{
				obj = gameData?.Events?.FirstOrDefault((EventDataItem i) => i.EventName.Equals(eventName) && !i.IsSotF)?.Description;
				if (obj == null)
				{
					if (!returnEmptyIfNotFound)
					{
						return eventName;
					}
					return string.Empty;
				}
			}
		}
		else
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static IEnumerable<ComboBoxItem> GetEventsSotF()
	{
		return eventsSotF.Select((ComboBoxItem d) => d.Duplicate());
	}

	public static string FriendlyEventSotFName(string eventName, bool returnEmptyIfNotFound = false)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(eventName))
		{
			obj = GlobalizedApplication.Instance.GetResourceString("Event_" + eventName);
			if (obj == null)
			{
				obj = gameData?.Events?.FirstOrDefault((EventDataItem i) => i.EventName.Equals(eventName) && i.IsSotF)?.Description;
				if (obj == null)
				{
					if (!returnEmptyIfNotFound)
					{
						return eventName;
					}
					return string.Empty;
				}
			}
		}
		else
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static IEnumerable<ComboBoxItem> GetAllRconInputModes()
	{
		return rconInputModes.Select((ComboBoxItem m) => m.Duplicate());
	}

	public static IEnumerable<ComboBoxItem> GetMessageRconInputModes()
	{
		return from m in rconInputModes
			where !m.ValueMember.Equals("Command", StringComparison.OrdinalIgnoreCase)
			select m.Duplicate();
	}

	public static string FriendlyRconInputModeName(string rconInputMode, bool returnEmptyIfNotFound = false)
	{
		object obj;
		if (!string.IsNullOrWhiteSpace(rconInputMode))
		{
			obj = GlobalizedApplication.Instance.GetResourceString("InputMode_" + rconInputMode);
			if (obj == null)
			{
				obj = gameData?.RconInputModes?.FirstOrDefault((RconInputModeItem i) => i.Command.Equals(rconInputMode))?.Description;
				if (obj == null)
				{
					if (!returnEmptyIfNotFound)
					{
						return rconInputMode;
					}
					return string.Empty;
				}
			}
		}
		else
		{
			obj = string.Empty;
		}
		return (string)obj;
	}
}
