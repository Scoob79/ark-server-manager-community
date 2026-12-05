using System;
using System.ServiceModel.Syndication;
using System.Xml;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Common.Utils;

public static class VersionFeedUtils
{
	public static VersionFeed LoadVersionFeed(string inputUri, string currentVersion)
	{
		try
		{
			SyndicationFeed syndicationFeed = SyndicationFeed.Load(XmlReader.Create(inputUri));
			VersionFeed versionFeed = new VersionFeed
			{
				Id = syndicationFeed.Id,
				Title = syndicationFeed.Title?.Text,
				SubTitle = syndicationFeed.Description?.Text,
				Link = syndicationFeed.Links?[0].Uri,
				Updated = syndicationFeed.LastUpdatedTime.ToLocalTime()
			};
			foreach (SyndicationItem item2 in syndicationFeed.Items)
			{
				TextSyndicationContent textSyndicationContent = item2.Content as TextSyndicationContent;
				VersionFeedEntry item = new VersionFeedEntry
				{
					Id = item2.Id,
					Title = item2.Title?.Text,
					Summary = item2.Summary?.Text,
					Link = item2.Links?[0].Uri,
					Updated = item2.LastUpdatedTime.ToLocalTime(),
					Content = textSyndicationContent?.Text,
					Author = item2.Authors?[0].Name,
					IsCurrent = (item2.Summary?.Text ?? string.Empty).Equals(currentVersion)
				};
				versionFeed.Entries.Add(item);
			}
			return versionFeed;
		}
		catch (Exception)
		{
			return new VersionFeed();
		}
	}
}
