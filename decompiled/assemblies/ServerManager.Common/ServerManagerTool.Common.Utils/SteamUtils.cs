using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using NLog;
using NeXt.Vdf;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Common.Utils;

public static class SteamUtils
{
	private const string KEYWORK_QUIT = "+quit";

	private static readonly Logger _logger = LogManager.GetCurrentClassLogger();

	public static string SteamWebApiKey
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(CommonConfig.Default.SteamAPIKey))
			{
				return CommonConfig.Default.SteamAPIKey;
			}
			return CommonConfig.Default.DefaultSteamAPIKey;
		}
	}

	public static WorkshopFileDetailResponse GetSteamModDetails(string appId)
	{
		int num = 0;
		int num2 = 1;
		WorkshopFileDetailResponse workshopFileDetailResponse = new WorkshopFileDetailResponse();
		if (string.IsNullOrWhiteSpace(SteamWebApiKey))
		{
			return workshopFileDetailResponse;
		}
		try
		{
			do
			{
				WebRequest webRequest = WebRequest.Create($"https://api.steampowered.com/IPublishedFileService/QueryFiles/v1/?key={SteamWebApiKey}&format=json&query_type=1&page={num2}&numperpage={100}&appid={appId}&match_all_tags=0&include_recent_votes_only=0&totalonly=0&return_vote_data=0&return_tags=0&return_kv_tags=0&return_previews=0&return_children=0&return_short_description=0&return_for_sale_data=0&return_metadata=1");
				webRequest.Timeout = 30000;
				WorkshopFileDetailResult workshopFileDetailResult = JsonUtils.Deserialize<WorkshopFileDetailResult>(new StreamReader(webRequest.GetResponse().GetResponseStream()).ReadToEnd());
				if (workshopFileDetailResult == null || workshopFileDetailResult.response == null)
				{
					break;
				}
				if (num == 0)
				{
					num = 1;
					workshopFileDetailResponse = workshopFileDetailResult.response;
					if (workshopFileDetailResponse.total > 100)
					{
						num = Math.DivRem(workshopFileDetailResponse.total, 100, out var result);
						if (result > 0)
						{
							num++;
						}
					}
				}
				else if (workshopFileDetailResult.response.publishedfiledetails != null)
				{
					workshopFileDetailResponse.publishedfiledetails.AddRange(workshopFileDetailResult.response.publishedfiledetails);
				}
				num2++;
			}
			while (num2 <= num);
			return workshopFileDetailResponse;
		}
		catch (Exception ex)
		{
			_logger.Error("GetSteamModDetails. " + ex.Message + "\r\n" + ex.StackTrace);
			return null;
		}
	}

	public static PublishedFileDetailsResponse GetSteamModDetails(List<string> modIdList)
	{
		return GetSteamModDetails(new List<(string, List<string>)> { ("", modIdList) });
	}

	public static PublishedFileDetailsResponse GetSteamModDetails(List<(string AppId, List<string> ModIdList)> appMods)
	{
		PublishedFileDetailsResponse publishedFileDetailsResponse = null;
		if (string.IsNullOrWhiteSpace(SteamWebApiKey))
		{
			return publishedFileDetailsResponse;
		}
		try
		{
			if (appMods == null || appMods.Count == 0)
			{
				return new PublishedFileDetailsResponse();
			}
			foreach (var appMod in appMods)
			{
				if (appMod.ModIdList.Count == 0)
				{
					continue;
				}
				int result;
				int num = Math.DivRem(appMod.ModIdList.Count, 20, out result);
				if (result > 0)
				{
					num++;
				}
				for (int i = 0; i < num; i++)
				{
					int num2 = 0;
					string text = "";
					int num3 = i * 20;
					while (num2 < 20 && num3 < appMod.ModIdList.Count)
					{
						text += $"&publishedfileids[{num2}]={appMod.ModIdList[num3]}";
						num2++;
						num3++;
					}
					text = $"key={SteamWebApiKey}&format=json&itemcount={num2}{text}";
					byte[] bytes = Encoding.ASCII.GetBytes(text);
					WebRequest webRequest = WebRequest.Create("https://api.steampowered.com/ISteamRemoteStorage/GetPublishedFileDetails/v1/");
					webRequest.Timeout = 30000;
					webRequest.Method = "POST";
					webRequest.ContentType = "application/x-www-form-urlencoded";
					webRequest.ContentLength = bytes.Length;
					using (Stream stream = webRequest.GetRequestStream())
					{
						stream.Write(bytes, 0, bytes.Length);
					}
					PublishedFileDetailsResult publishedFileDetailsResult = JsonUtils.Deserialize<PublishedFileDetailsResult>(new StreamReader(((HttpWebResponse)webRequest.GetResponse()).GetResponseStream()).ReadToEnd());
					if (publishedFileDetailsResult != null && publishedFileDetailsResult.response != null)
					{
						if (publishedFileDetailsResponse == null)
						{
							publishedFileDetailsResponse = publishedFileDetailsResult.response;
							continue;
						}
						publishedFileDetailsResponse.resultcount += publishedFileDetailsResult.response.resultcount;
						publishedFileDetailsResponse.publishedfiledetails.AddRange(publishedFileDetailsResult.response.publishedfiledetails);
					}
				}
			}
			return publishedFileDetailsResponse ?? new PublishedFileDetailsResponse();
		}
		catch (Exception ex)
		{
			_logger.Error("GetSteamModDetails. " + ex.Message + "\r\n" + ex.StackTrace);
			return null;
		}
	}

	public static SteamUserDetailResponse GetSteamUserDetails(List<string> steamIdList)
	{
		SteamUserDetailResponse steamUserDetailResponse = null;
		if (string.IsNullOrWhiteSpace(SteamWebApiKey))
		{
			return steamUserDetailResponse;
		}
		try
		{
			if (steamIdList.Count == 0)
			{
				return new SteamUserDetailResponse();
			}
			steamIdList = steamIdList.Distinct().ToList();
			steamIdList = steamIdList.Where((string i) => long.TryParse(i, out var _)).ToList();
			if (steamIdList.Count == 0)
			{
				return new SteamUserDetailResponse();
			}
			int result;
			int num = Math.DivRem(steamIdList.Count, 100, out result);
			if (result > 0)
			{
				num++;
			}
			for (int num2 = 0; num2 < num; num2++)
			{
				int num3 = 0;
				string text = "";
				string text2 = "";
				int num4 = num2 * 100;
				while (num3 < 100 && num4 < steamIdList.Count)
				{
					text = text + text2 + steamIdList[num4];
					text2 = ",";
					num3++;
					num4++;
				}
				WebRequest webRequest = WebRequest.Create("https://api.steampowered.com/ISteamUser/GetPlayerSummaries/v2/?key=" + SteamWebApiKey + "&format=json&steamids=" + text);
				webRequest.Timeout = 30000;
				SteamUserDetailResult steamUserDetailResult = JsonUtils.Deserialize<SteamUserDetailResult>(new StreamReader(((HttpWebResponse)webRequest.GetResponse()).GetResponseStream()).ReadToEnd());
				if (steamUserDetailResult != null && steamUserDetailResult.response != null)
				{
					if (steamUserDetailResponse == null)
					{
						steamUserDetailResponse = steamUserDetailResult.response;
					}
					else
					{
						steamUserDetailResponse.players.AddRange(steamUserDetailResult.response.players);
					}
				}
			}
			return steamUserDetailResponse ?? new SteamUserDetailResponse();
		}
		catch (Exception ex)
		{
			_logger.Error("GetSteamUserDetails. " + ex.Message + "\r\n" + ex.StackTrace);
			return null;
		}
	}

	public static SteamCmdAppManifest ReadSteamCmdAppManifestFile(string file)
	{
		if (string.IsNullOrWhiteSpace(file) || !File.Exists(file))
		{
			return null;
		}
		return SteamCmdManifestDetailsResult.Deserialize(VdfDeserializer.FromFile(file).Deserialize());
	}

	public static SteamCmdAppWorkshop ReadSteamCmdAppWorkshopFile(string file)
	{
		if (string.IsNullOrWhiteSpace(file) || !File.Exists(file))
		{
			return null;
		}
		return SteamCmdWorkshopDetailsResult.Deserialize(VdfDeserializer.FromFile(file).Deserialize());
	}

	public static Process GetSteamProcess()
	{
		if (string.IsNullOrWhiteSpace(CommonConfig.Default.SteamClientFile) || !File.Exists(CommonConfig.Default.SteamClientFile))
		{
			return null;
		}
		string a = IOUtils.NormalizePath(CommonConfig.Default.SteamClientFile);
		Process[] processesByName = Process.GetProcessesByName(CommonConfig.Default.SteamProcessName);
		Process result = null;
		Process[] array = processesByName;
		foreach (Process process in array)
		{
			string mainModuleFilepath = ProcessUtils.GetMainModuleFilepath(process.Id);
			if (string.Equals(a, mainModuleFilepath, StringComparison.OrdinalIgnoreCase))
			{
				result = process;
				break;
			}
		}
		return result;
	}

	public static string BuildSteamCmdArguments(bool removeQuit, string argumentString)
	{
		if (string.IsNullOrWhiteSpace(argumentString))
		{
			return argumentString;
		}
		string text = argumentString.TrimEnd(' ');
		if (text.ToLower().EndsWith("+quit") && removeQuit)
		{
			return text.Substring(0, text.Length - "+quit".Length);
		}
		if (!text.ToLower().EndsWith("+quit") && !removeQuit)
		{
			return text += " +quit";
		}
		return text.TrimEnd(' ');
	}

	public static string BuildSteamCmdArguments(bool removeQuit, string argumentFormatString, params string[] argumentValues)
	{
		if (string.IsNullOrWhiteSpace(argumentFormatString) || argumentValues == null || argumentValues.Length == 0)
		{
			return argumentFormatString;
		}
		string argumentString = string.Format(argumentFormatString, argumentValues);
		return BuildSteamCmdArguments(removeQuit, argumentString);
	}

	public static List<int> GetExitStatusList(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return new List<int>();
		}
		return new List<int>(Array.ConvertAll(value.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries), int.Parse));
	}
}
