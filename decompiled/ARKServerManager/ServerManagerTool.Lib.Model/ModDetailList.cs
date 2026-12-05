using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib.Model;

public class ModDetailList : ObservableCollection<ModDetail>
{
	public bool AnyUnknownModTypes => this.Any((ModDetail m) => !m.IsValidModType);

	public new void Add(ModDetail mod)
	{
		if (mod != null && !this.Any((ModDetail m) => m.ModId.Equals(mod.ModId)))
		{
			base.Add(mod);
			SetPublishedFileIndex();
		}
	}

	public void AddRange(ModDetail[] mods)
	{
		foreach (ModDetail mod in mods)
		{
			if (mod != null && !this.Any((ModDetail m) => m.ModId.Equals(mod.ModId)))
			{
				base.Add(mod);
			}
		}
		SetPublishedFileIndex();
	}

	public new void Insert(int index, ModDetail mod)
	{
		if (mod != null && !this.Any((ModDetail m) => m.ModId.Equals(mod.ModId)))
		{
			base.Insert(index, mod);
			SetPublishedFileIndex();
		}
	}

	public void Move(ModDetail mod, int newIndex)
	{
		if (mod != null)
		{
			int num = IndexOf(mod);
			if (num > 0)
			{
				Move(num, newIndex);
				SetPublishedFileIndex();
			}
		}
	}

	public void MoveDown(ModDetail mod)
	{
		if (mod != null)
		{
			int num = IndexOf(mod);
			if (num < base.Count - 1)
			{
				Move(num, num + 1);
				SetPublishedFileIndex();
			}
		}
	}

	public void MoveUp(ModDetail mod)
	{
		if (mod != null)
		{
			int num = IndexOf(mod);
			if (num > 0)
			{
				Move(num, num - 1);
				SetPublishedFileIndex();
			}
		}
	}

	public void PopulateExtended(string modsRootFolder)
	{
		Dictionary<ModDetail, ModDetailExtended> dictionary = new Dictionary<ModDetail, ModDetailExtended>();
		using (IEnumerator<ModDetail> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ModDetail current = enumerator.Current;
				dictionary.Add(current, new ModDetailExtended(current.ModId));
			}
		}
		Parallel.ForEach(dictionary, delegate(KeyValuePair<ModDetail, ModDetailExtended> kvp)
		{
			kvp.Value.PopulateExtended(modsRootFolder);
		});
		foreach (KeyValuePair<ModDetail, ModDetailExtended> item in dictionary)
		{
			item.Key.PopulateExtended(item.Value);
		}
	}

	public new bool Remove(ModDetail mod)
	{
		if (mod == null)
		{
			return false;
		}
		bool result = base.Remove(mod);
		SetPublishedFileIndex();
		return result;
	}

	public void SetPublishedFileIndex()
	{
		using (IEnumerator<ModDetail> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ModDetail current = enumerator.Current;
				current.Index = IndexOf(current) + 1;
				current.IsFirst = false;
				current.IsLast = false;
			}
		}
		if (base.Count != 0)
		{
			base[0].IsFirst = true;
			base[base.Count - 1].IsLast = true;
		}
	}

	public bool GetModStrings(out string mapString, out string totalConversionString, out string modIdString)
	{
		mapString = null;
		totalConversionString = null;
		modIdString = string.Empty;
		string text = "";
		using (IEnumerator<ModDetail> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ModDetail current = enumerator.Current;
				switch (current.ModType)
				{
				case "2":
					mapString = "/Game/Mods/" + current.ModId + "/" + current.MapName;
					break;
				case "3":
					totalConversionString = current.ModId;
					break;
				default:
					modIdString = modIdString + text + current.ModId;
					text = ",";
					break;
				}
			}
		}
		return true;
	}

	public static ModDetailList GetModDetails(List<string> modIdList, string modsRootFolder, WorkshopFileList workshopFiles, PublishedFileDetailsResponse response)
	{
		ModDetailList modDetailList = new ModDetailList();
		if (modIdList != null)
		{
			foreach (string modId in modIdList)
			{
				WorkshopFileItem workshopFileItem = workshopFiles?.FirstOrDefault((WorkshopFileItem w) => w.WorkshopId.Equals(modId));
				modDetailList.Add(new ModDetail
				{
					AppId = (workshopFileItem?.AppId ?? string.Empty),
					ModId = modId,
					TimeUpdated = -1,
					Title = (workshopFileItem?.Title ?? "Mod name not available"),
					IsValid = false
				});
			}
		}
		if (response?.publishedfiledetails != null)
		{
			foreach (ModDetail item in modDetailList)
			{
				PublishedFileDetail publishedFileDetail = response.publishedfiledetails.FirstOrDefault((PublishedFileDetail w) => w.publishedfileid.Equals(item.ModId));
				if (publishedFileDetail != null)
				{
					item.AppId = publishedFileDetail?.creator_app_id ?? string.Empty;
					item.ModId = publishedFileDetail?.publishedfileid ?? item.ModId;
					item.TimeUpdated = publishedFileDetail?.time_updated ?? item.TimeUpdated;
					item.Title = publishedFileDetail?.title ?? item.Title;
					item.IsValid = publishedFileDetail?.creator_app_id != null;
				}
			}
		}
		modDetailList.SetPublishedFileIndex();
		modDetailList.PopulateExtended(modsRootFolder);
		return modDetailList;
	}

	public override string ToString()
	{
		return string.Format("{0} - {1}", "ModDetailList", base.Count);
	}
}
