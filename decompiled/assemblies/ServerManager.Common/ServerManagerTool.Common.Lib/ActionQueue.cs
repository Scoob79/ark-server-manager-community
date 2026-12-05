using System;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace ServerManagerTool.Common.Lib;

public class ActionQueue : IAsyncDisposable
{
	public ActionBlock<Action> workQueue;

	public ActionQueue(TaskScheduler scheduler = null)
	{
		workQueue = new ActionBlock<Action>(delegate(Action a)
		{
			a();
		}, new ExecutionDataflowBlockOptions
		{
			MaxDegreeOfParallelism = 1,
			TaskScheduler = (scheduler ?? TaskScheduler.Default)
		});
	}

	public Task<T> PostAction<T>(Func<T> action)
	{
		TaskCompletionSource<T> tcs = new TaskCompletionSource<T>();
		workQueue.Post(delegate
		{
			try
			{
				T result = action();
				Task.Run(() => tcs.TrySetResult(result));
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				Task.Run(() => tcs.TrySetException(ex3));
			}
		});
		return tcs.Task;
	}

	public Task PostAction(Action action)
	{
		return PostAction(delegate
		{
			action();
			return true;
		});
	}

	public async ValueTask DisposeAsync()
	{
		await PostAction(delegate
		{
			workQueue.Complete();
		});
	}
}
