using System;
using System.Collections.Generic;
using System.Linq;
using NeXt.Vdf;

namespace ServerManagerTool.Common.Model;

public class SteamCmdWorkshopDetailsResult
{
	public static SteamCmdAppWorkshop Deserialize(VdfValue data)
	{
		SteamCmdAppWorkshop steamCmdAppWorkshop = new SteamCmdAppWorkshop();
		if (data is VdfTable source)
		{
			VdfValue vdfValue = source.FirstOrDefault((VdfValue v) => v.Name.Equals("appid", StringComparison.OrdinalIgnoreCase));
			if (vdfValue != null)
			{
				steamCmdAppWorkshop.appid = GetValue(vdfValue);
			}
			vdfValue = source.FirstOrDefault((VdfValue v) => v.Name.Equals("SizeOnDisk", StringComparison.OrdinalIgnoreCase));
			if (vdfValue != null)
			{
				steamCmdAppWorkshop.SizeOnDisk = GetValue(vdfValue);
			}
			vdfValue = source.FirstOrDefault((VdfValue v) => v.Name.Equals("NeedsUpdate", StringComparison.OrdinalIgnoreCase));
			if (vdfValue != null)
			{
				steamCmdAppWorkshop.NeedsUpdate = GetValue(vdfValue);
			}
			vdfValue = source.FirstOrDefault((VdfValue v) => v.Name.Equals("NeedsDownload", StringComparison.OrdinalIgnoreCase));
			if (vdfValue != null)
			{
				steamCmdAppWorkshop.NeedsDownload = GetValue(vdfValue);
			}
			vdfValue = source.FirstOrDefault((VdfValue v) => v.Name.Equals("TimeLastUpdated", StringComparison.OrdinalIgnoreCase));
			if (vdfValue != null)
			{
				steamCmdAppWorkshop.TimeLastUpdated = GetValue(vdfValue);
			}
			vdfValue = source.FirstOrDefault((VdfValue v) => v.Name.Equals("TimeLastAppRan", StringComparison.OrdinalIgnoreCase));
			if (vdfValue != null)
			{
				steamCmdAppWorkshop.TimeLastAppRan = GetValue(vdfValue);
			}
			vdfValue = source.FirstOrDefault((VdfValue v) => v.Name.Equals("WorkshopItemsInstalled", StringComparison.OrdinalIgnoreCase));
			if (vdfValue is VdfTable { Count: >0 } vdfTable)
			{
				steamCmdAppWorkshop.WorkshopItemsInstalled = new List<SteamCmdWorkshopItemsInstalled>();
				foreach (VdfValue item in vdfTable)
				{
					if (item is VdfTable)
					{
						SteamCmdWorkshopItemsInstalled steamCmdWorkshopItemsInstalled = new SteamCmdWorkshopItemsInstalled();
						steamCmdWorkshopItemsInstalled.publishedfileid = item.Name;
						vdfValue = ((VdfTable)item).FirstOrDefault((VdfValue v) => v.Name.Equals("manifest", StringComparison.OrdinalIgnoreCase));
						if (vdfValue != null)
						{
							steamCmdWorkshopItemsInstalled.manifest = GetValue(vdfValue);
						}
						vdfValue = ((VdfTable)item).FirstOrDefault((VdfValue v) => v.Name.Equals("size", StringComparison.OrdinalIgnoreCase));
						if (vdfValue != null)
						{
							steamCmdWorkshopItemsInstalled.size = GetValue(vdfValue);
						}
						vdfValue = ((VdfTable)item).FirstOrDefault((VdfValue v) => v.Name.Equals("timeupdated", StringComparison.OrdinalIgnoreCase));
						if (vdfValue != null)
						{
							steamCmdWorkshopItemsInstalled.timeupdated = GetValue(vdfValue);
						}
						steamCmdAppWorkshop.WorkshopItemsInstalled.Add(steamCmdWorkshopItemsInstalled);
					}
				}
			}
			vdfValue = source.FirstOrDefault((VdfValue v) => v.Name.Equals("WorkshopItemDetails", StringComparison.OrdinalIgnoreCase));
			if (vdfValue is VdfTable { Count: >0 } vdfTable2)
			{
				steamCmdAppWorkshop.WorkshopItemDetails = new List<SteamCmdWorkshopItemDetails>();
				foreach (VdfValue item2 in vdfTable2)
				{
					if (item2 is VdfTable)
					{
						SteamCmdWorkshopItemDetails steamCmdWorkshopItemDetails = new SteamCmdWorkshopItemDetails();
						steamCmdWorkshopItemDetails.publishedfileid = item2.Name;
						vdfValue = ((VdfTable)item2).FirstOrDefault((VdfValue v) => v.Name.Equals("manifest", StringComparison.OrdinalIgnoreCase));
						if (vdfValue != null)
						{
							steamCmdWorkshopItemDetails.manifest = GetValue(vdfValue);
						}
						vdfValue = ((VdfTable)item2).FirstOrDefault((VdfValue v) => v.Name.Equals("timeupdated", StringComparison.OrdinalIgnoreCase));
						if (vdfValue != null)
						{
							steamCmdWorkshopItemDetails.timeupdated = GetValue(vdfValue);
						}
						vdfValue = ((VdfTable)item2).FirstOrDefault((VdfValue v) => v.Name.Equals("timetouched", StringComparison.OrdinalIgnoreCase));
						if (vdfValue != null)
						{
							steamCmdWorkshopItemDetails.timetouched = GetValue(vdfValue);
						}
						steamCmdAppWorkshop.WorkshopItemDetails.Add(steamCmdWorkshopItemDetails);
					}
				}
			}
		}
		return steamCmdAppWorkshop;
	}

	public static string GetValue(VdfValue data)
	{
		if (data == null)
		{
			return null;
		}
		return data.Type switch
		{
			VdfValueType.Decimal => ((VdfDecimal)data).Content.ToString("G0"), 
			VdfValueType.Long => ((VdfLong)data).Content.ToString("G0"), 
			VdfValueType.String => ((VdfString)data).Content, 
			_ => null, 
		};
	}
}
