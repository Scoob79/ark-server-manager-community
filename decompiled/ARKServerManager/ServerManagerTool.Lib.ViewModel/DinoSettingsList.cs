using System;
using System.Collections.Generic;
using System.Linq;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Enums;

namespace ServerManagerTool.Lib.ViewModel;

public class DinoSettingsList : SortableObservableCollection<DinoSettings>
{
	public AggregateIniValueList<DinoSpawn> DinoSpawnWeightMultipliers { get; }

	public StringIniValueList PreventDinoTameClassNames { get; }

	public StringIniValueList PreventBreedingForClassNames { get; }

	public AggregateIniValueList<NPCReplacement> NpcReplacements { get; }

	public AggregateIniValueList<ClassMultiplier> TamedDinoClassDamageMultipliers { get; }

	public AggregateIniValueList<ClassMultiplier> TamedDinoClassResistanceMultipliers { get; }

	public AggregateIniValueList<ClassMultiplier> DinoClassDamageMultipliers { get; }

	public AggregateIniValueList<ClassMultiplier> DinoClassResistanceMultipliers { get; }

	public DinoSettingsList()
	{
		Reset();
	}

	public DinoSettingsList(AggregateIniValueList<DinoSpawn> dinoSpawnWeightMultipliers, StringIniValueList preventDinoTameClassNames, StringIniValueList preventBreedingForClassNames, AggregateIniValueList<NPCReplacement> npcReplacements, AggregateIniValueList<ClassMultiplier> tamedDinoClassDamageMultipliers, AggregateIniValueList<ClassMultiplier> tamedDinoClassResistanceMultipliers, AggregateIniValueList<ClassMultiplier> dinoClassDamageMultipliers, AggregateIniValueList<ClassMultiplier> dinoClassResistanceMultipliers)
	{
		DinoSpawnWeightMultipliers = dinoSpawnWeightMultipliers;
		PreventDinoTameClassNames = preventDinoTameClassNames;
		PreventBreedingForClassNames = preventBreedingForClassNames;
		NpcReplacements = npcReplacements;
		TamedDinoClassDamageMultipliers = tamedDinoClassDamageMultipliers;
		TamedDinoClassResistanceMultipliers = tamedDinoClassResistanceMultipliers;
		DinoClassDamageMultipliers = dinoClassDamageMultipliers;
		DinoClassResistanceMultipliers = dinoClassResistanceMultipliers;
		Reset();
	}

	private DinoSettings CreateDinoSetting(string className, string mod, bool knownDino, bool hasNameTag, bool hasClassName)
	{
		string nameTag = GameData.NameTagForClass(className);
		bool isSpawnable = GameData.IsSpawnableForClass(className);
		DinoTamable dinoTamable = GameData.IsTameableForClass(className);
		DinoBreedingable dinoBreedingable = GameData.IsBreedingableForClass(className);
		return new DinoSettings
		{
			ClassName = className,
			Mod = mod,
			KnownDino = knownDino,
			NameTag = nameTag,
			CanSpawn = true,
			CanTame = (dinoTamable != DinoTamable.False),
			CanBreeding = (dinoBreedingable != DinoBreedingable.False),
			ReplacementClass = className,
			SpawnWeightMultiplier = 1f,
			OverrideSpawnLimitPercentage = true,
			SpawnLimitPercentage = 1f,
			OriginalSpawnWeightMultiplier = 1f,
			OriginalOverrideSpawnLimitPercentage = true,
			OriginalSpawnLimitPercentage = 1f,
			TamedDamageMultiplier = 1f,
			TamedResistanceMultiplier = 1f,
			WildDamageMultiplier = 1f,
			WildResistanceMultiplier = 1f,
			HasClassName = hasClassName,
			HasNameTag = hasNameTag,
			IsSpawnable = isSpawnable,
			IsTameable = dinoTamable,
			IsBreedingable = dinoBreedingable
		};
	}

	public void Reset()
	{
		Clear();
		foreach (DinoSpawn dinoSpawn in GameData.GetDinoSpawns())
		{
			Add(CreateDinoSetting(dinoSpawn.ClassName, dinoSpawn.Mod, dinoSpawn.KnownDino, dinoSpawn.DinoNameTag != null, hasClassName: true));
		}
		Sort((DinoSettings d) => d.NameSort);
	}

	public void RenderToView()
	{
		Reset();
		foreach (DinoSpawn entry in DinoSpawnWeightMultipliers.Where((DinoSpawn e) => !string.IsNullOrWhiteSpace(e.DinoNameTag)))
		{
			if (this.Any((DinoSettings d) => d.NameTag == entry.DinoNameTag))
			{
				foreach (DinoSettings item in this.Where((DinoSettings d) => d.NameTag == entry.DinoNameTag))
				{
					item.SpawnWeightMultiplier = entry.SpawnWeightMultiplier;
					item.OverrideSpawnLimitPercentage = entry.OverrideSpawnLimitPercentage;
					item.SpawnLimitPercentage = entry.SpawnLimitPercentage;
					item.OriginalSpawnWeightMultiplier = entry.SpawnWeightMultiplier;
					item.OriginalOverrideSpawnLimitPercentage = entry.OverrideSpawnLimitPercentage;
					item.OriginalSpawnLimitPercentage = entry.SpawnLimitPercentage;
				}
			}
			else
			{
				DinoSettings dinoSettings = CreateDinoSetting(entry.DinoNameTag, entry.Mod, entry.KnownDino, hasNameTag: true, hasClassName: false);
				dinoSettings.SpawnWeightMultiplier = entry.SpawnWeightMultiplier;
				dinoSettings.OverrideSpawnLimitPercentage = entry.OverrideSpawnLimitPercentage;
				dinoSettings.SpawnLimitPercentage = entry.SpawnLimitPercentage;
				dinoSettings.OriginalSpawnWeightMultiplier = entry.SpawnWeightMultiplier;
				dinoSettings.OriginalOverrideSpawnLimitPercentage = entry.OverrideSpawnLimitPercentage;
				dinoSettings.OriginalSpawnLimitPercentage = entry.SpawnLimitPercentage;
				Add(dinoSettings);
			}
		}
		foreach (string entry2 in PreventDinoTameClassNames.Where((string e) => !string.IsNullOrWhiteSpace(e)))
		{
			if (this.Any((DinoSettings d) => d.ClassName == entry2))
			{
				foreach (DinoSettings item2 in this.Where((DinoSettings d) => d.ClassName == entry2 && d.CanTame))
				{
					item2.CanTame = false;
				}
			}
			else
			{
				DinoSettings dinoSettings2 = CreateDinoSetting(entry2, "Unknown", knownDino: false, hasNameTag: false, hasClassName: true);
				dinoSettings2.CanTame = false;
				Add(dinoSettings2);
			}
		}
		foreach (string entry3 in PreventBreedingForClassNames.Where((string e) => !string.IsNullOrWhiteSpace(e)))
		{
			if (this.Any((DinoSettings d) => d.ClassName == entry3))
			{
				foreach (DinoSettings item3 in this.Where((DinoSettings d) => d.ClassName == entry3 && d.CanBreeding))
				{
					item3.CanBreeding = false;
				}
			}
			else
			{
				DinoSettings dinoSettings3 = CreateDinoSetting(entry3, "Unknown", knownDino: false, hasNameTag: false, hasClassName: true);
				dinoSettings3.CanBreeding = false;
				Add(dinoSettings3);
			}
		}
		foreach (NPCReplacement entry4 in NpcReplacements.Where((NPCReplacement e) => !string.IsNullOrWhiteSpace(e.FromClassName)))
		{
			if (this.Any((DinoSettings d) => d.ClassName == entry4.FromClassName))
			{
				foreach (DinoSettings item4 in this.Where((DinoSettings d) => d.ClassName == entry4.FromClassName))
				{
					item4.CanSpawn = !string.IsNullOrWhiteSpace(entry4.ToClassName);
					item4.ReplacementClass = (item4.CanSpawn ? entry4.ToClassName : item4.ClassName);
				}
			}
			else
			{
				DinoSettings dinoSettings4 = CreateDinoSetting(entry4.FromClassName, "Unknown", knownDino: false, hasNameTag: false, hasClassName: true);
				dinoSettings4.CanSpawn = !string.IsNullOrWhiteSpace(entry4.ToClassName);
				dinoSettings4.ReplacementClass = (dinoSettings4.CanSpawn ? entry4.ToClassName : dinoSettings4.ClassName);
				Add(dinoSettings4);
			}
		}
		foreach (ClassMultiplier entry5 in TamedDinoClassDamageMultipliers.Where((ClassMultiplier e) => !string.IsNullOrWhiteSpace(e.ClassName)))
		{
			if (this.Any((DinoSettings d) => d.ClassName == entry5.ClassName))
			{
				foreach (DinoSettings item5 in this.Where((DinoSettings d) => d.ClassName == entry5.ClassName && d.TamedDamageMultiplier != entry5.Multiplier))
				{
					item5.TamedDamageMultiplier = entry5.Multiplier;
				}
			}
			else
			{
				DinoSettings dinoSettings5 = CreateDinoSetting(entry5.ClassName, "Unknown", knownDino: false, hasNameTag: false, hasClassName: true);
				dinoSettings5.TamedDamageMultiplier = entry5.Multiplier;
				Add(dinoSettings5);
			}
		}
		foreach (ClassMultiplier entry6 in TamedDinoClassResistanceMultipliers.Where((ClassMultiplier e) => !string.IsNullOrWhiteSpace(e.ClassName)))
		{
			if (this.Any((DinoSettings d) => d.ClassName == entry6.ClassName))
			{
				foreach (DinoSettings item6 in this.Where((DinoSettings d) => d.ClassName == entry6.ClassName && d.TamedResistanceMultiplier != entry6.Multiplier))
				{
					item6.TamedResistanceMultiplier = entry6.Multiplier;
				}
			}
			else
			{
				DinoSettings dinoSettings6 = CreateDinoSetting(entry6.ClassName, "Unknown", knownDino: false, hasNameTag: false, hasClassName: true);
				dinoSettings6.TamedResistanceMultiplier = entry6.Multiplier;
				Add(dinoSettings6);
			}
		}
		foreach (ClassMultiplier entry7 in DinoClassDamageMultipliers.Where((ClassMultiplier e) => !string.IsNullOrWhiteSpace(e.ClassName)))
		{
			if (this.Any((DinoSettings d) => d.ClassName == entry7.ClassName))
			{
				foreach (DinoSettings item7 in this.Where((DinoSettings d) => d.ClassName == entry7.ClassName && d.WildDamageMultiplier != entry7.Multiplier))
				{
					item7.WildDamageMultiplier = entry7.Multiplier;
				}
			}
			else
			{
				DinoSettings dinoSettings7 = CreateDinoSetting(entry7.ClassName, "Unknown", knownDino: false, hasNameTag: false, hasClassName: true);
				dinoSettings7.WildDamageMultiplier = entry7.Multiplier;
				Add(dinoSettings7);
			}
		}
		foreach (ClassMultiplier entry8 in DinoClassResistanceMultipliers.Where((ClassMultiplier e) => !string.IsNullOrWhiteSpace(e.ClassName)))
		{
			if (this.Any((DinoSettings d) => d.ClassName == entry8.ClassName))
			{
				foreach (DinoSettings item8 in this.Where((DinoSettings d) => d.ClassName == entry8.ClassName && d.WildResistanceMultiplier != entry8.Multiplier))
				{
					item8.WildResistanceMultiplier = entry8.Multiplier;
				}
			}
			else
			{
				DinoSettings dinoSettings8 = CreateDinoSetting(entry8.ClassName, "Unknown", knownDino: false, hasNameTag: false, hasClassName: true);
				dinoSettings8.WildResistanceMultiplier = entry8.Multiplier;
				Add(dinoSettings8);
			}
		}
		Sort((DinoSettings d) => d.NameSort);
	}

	public void RenderToModel()
	{
		DinoSpawnWeightMultipliers.Clear();
		PreventDinoTameClassNames.Clear();
		PreventDinoTameClassNames.IsEnabled = true;
		PreventBreedingForClassNames.Clear();
		PreventBreedingForClassNames.IsEnabled = true;
		NpcReplacements.Clear();
		NpcReplacements.IsEnabled = true;
		TamedDinoClassDamageMultipliers.Clear();
		TamedDinoClassResistanceMultipliers.Clear();
		DinoClassDamageMultipliers.Clear();
		DinoClassResistanceMultipliers.Clear();
		using IEnumerator<DinoSettings> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			DinoSettings entry = enumerator.Current;
			if (entry.HasNameTag && !string.IsNullOrWhiteSpace(entry.NameTag) && (!entry.KnownDino || !entry.OverrideSpawnLimitPercentage.Equals(obj: true) || !entry.SpawnLimitPercentage.Equals(1f) || !entry.SpawnWeightMultiplier.Equals(1f)))
			{
				if (DinoSpawnWeightMultipliers.Any((DinoSpawn d) => d.DinoNameTag.Equals(entry.NameTag, StringComparison.OrdinalIgnoreCase)))
				{
					foreach (DinoSpawn item in DinoSpawnWeightMultipliers.Where((DinoSpawn d) => d.DinoNameTag.Equals(entry.NameTag, StringComparison.OrdinalIgnoreCase)))
					{
						if (entry.SpawnWeightMultiplier != entry.OriginalSpawnWeightMultiplier || entry.OverrideSpawnLimitPercentage != entry.OriginalOverrideSpawnLimitPercentage || entry.SpawnLimitPercentage != entry.OriginalSpawnLimitPercentage)
						{
							item.OverrideSpawnLimitPercentage = entry.OverrideSpawnLimitPercentage;
							item.SpawnLimitPercentage = entry.SpawnLimitPercentage;
							item.SpawnWeightMultiplier = entry.SpawnWeightMultiplier;
						}
					}
				}
				else
				{
					DinoSpawnWeightMultipliers.Add(new DinoSpawn
					{
						ClassName = entry.ClassName,
						DinoNameTag = entry.NameTag,
						OverrideSpawnLimitPercentage = entry.OverrideSpawnLimitPercentage,
						SpawnLimitPercentage = entry.SpawnLimitPercentage,
						SpawnWeightMultiplier = entry.SpawnWeightMultiplier
					});
				}
			}
			if (!entry.HasClassName || string.IsNullOrWhiteSpace(entry.ClassName))
			{
				continue;
			}
			if (entry.IsTameable != DinoTamable.False && !entry.CanTame)
			{
				PreventDinoTameClassNames.Add(entry.ClassName);
			}
			if (entry.IsBreedingable != DinoBreedingable.False && !entry.CanBreeding)
			{
				PreventBreedingForClassNames.Add(entry.ClassName);
			}
			NpcReplacements.Add(new NPCReplacement
			{
				FromClassName = entry.ClassName,
				ToClassName = (entry.CanSpawn ? entry.ReplacementClass : string.Empty)
			});
			if (entry.IsTameable != DinoTamable.False)
			{
				if (!entry.TamedDamageMultiplier.Equals(1f))
				{
					TamedDinoClassDamageMultipliers.Add(new ClassMultiplier
					{
						ClassName = entry.ClassName,
						Multiplier = entry.TamedDamageMultiplier
					});
				}
				if (!entry.TamedResistanceMultiplier.Equals(1f))
				{
					TamedDinoClassResistanceMultipliers.Add(new ClassMultiplier
					{
						ClassName = entry.ClassName,
						Multiplier = entry.TamedResistanceMultiplier
					});
				}
			}
			if (!entry.WildDamageMultiplier.Equals(1f))
			{
				DinoClassDamageMultipliers.Add(new ClassMultiplier
				{
					ClassName = entry.ClassName,
					Multiplier = entry.WildDamageMultiplier
				});
			}
			if (!entry.WildResistanceMultiplier.Equals(1f))
			{
				DinoClassResistanceMultipliers.Add(new ClassMultiplier
				{
					ClassName = entry.ClassName,
					Multiplier = entry.WildResistanceMultiplier
				});
			}
		}
	}
}
