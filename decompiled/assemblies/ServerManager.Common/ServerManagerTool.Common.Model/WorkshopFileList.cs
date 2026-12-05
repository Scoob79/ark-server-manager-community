using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace ServerManagerTool.Common.Model;

public class WorkshopFileList : ObservableCollection<WorkshopFileItem>
{
	public DateTime CachedTime { get; set; }

	public string CachedTimeFormatted
	{
		get
		{
			if (CachedTime == DateTime.MinValue)
			{
				return "";
			}
			return CachedTime.ToString("G");
		}
	}

	public new void Add(WorkshopFileItem item)
	{
		if (item != null && !this.Any((WorkshopFileItem m) => m.WorkshopId.Equals(item.WorkshopId)))
		{
			base.Add(item);
		}
	}

	public static WorkshopFileList GetList(WorkshopFileDetailResponse response)
	{
		WorkshopFileList workshopFileList = new WorkshopFileList();
		if (response != null)
		{
			workshopFileList.CachedTime = response.cached.ToLocalTime();
			if (response.publishedfiledetails != null)
			{
				foreach (WorkshopFileDetail publishedfiledetail in response.publishedfiledetails)
				{
					workshopFileList.Add(WorkshopFileItem.GetItem(publishedfiledetail));
				}
			}
		}
		return workshopFileList;
	}

	public override string ToString()
	{
		return string.Format("{0} - {1}", "WorkshopFileList", base.Count);
	}
}
