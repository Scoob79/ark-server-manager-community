using System;
using System.Collections.Generic;
using System.Linq;
using NeXt.Vdf;

namespace ServerManagerTool.Common.Model;

public class SteamCmdManifestDetailsResult
{
	public static bool ClearUserConfigBetaKeys(VdfValue data)
	{
		bool result = false;
		if (data is VdfTable source && source.FirstOrDefault((VdfValue v) => v.Name.Equals("UserConfig", StringComparison.OrdinalIgnoreCase)) is VdfTable { Count: >0 } vdfTable)
		{
			VdfValue[] array = vdfTable.Where((VdfValue v) => v.Name.Equals("betakey", StringComparison.OrdinalIgnoreCase)).ToArray();
			foreach (VdfValue item in array)
			{
				vdfTable.Remove(item);
				result = true;
			}
		}
		return result;
	}

	public static SteamCmdAppManifest Deserialize(VdfValue data)
	{
		SteamCmdAppManifest steamCmdAppManifest = new SteamCmdAppManifest();
		if (data is VdfTable source)
		{
			VdfValue vdfValue = source.FirstOrDefault((VdfValue v) => v.Name.Equals("appid", StringComparison.OrdinalIgnoreCase));
			if (vdfValue != null)
			{
				steamCmdAppManifest.appid = GetValue(vdfValue);
			}
			vdfValue = source.FirstOrDefault((VdfValue v) => v.Name.Equals("UserConfig", StringComparison.OrdinalIgnoreCase));
			if (vdfValue is VdfTable { Count: >0 } vdfTable)
			{
				steamCmdAppManifest.UserConfig = new List<SteamCmdManifestUserConfig>();
				foreach (VdfValue item in vdfTable)
				{
					if (item is VdfTable)
					{
						SteamCmdManifestUserConfig steamCmdManifestUserConfig = new SteamCmdManifestUserConfig();
						steamCmdManifestUserConfig.betakey = item.Name;
						steamCmdAppManifest.UserConfig.Add(steamCmdManifestUserConfig);
					}
				}
			}
		}
		return steamCmdAppManifest;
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
