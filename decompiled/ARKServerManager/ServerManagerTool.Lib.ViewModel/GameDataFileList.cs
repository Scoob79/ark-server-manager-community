using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib.ViewModel;

public class GameDataFileList : SortableObservableCollection<GameDataFile>
{
	public override string ToString()
	{
		return string.Format("{0} - {1}", "GameDataFile", base.Count);
	}
}
