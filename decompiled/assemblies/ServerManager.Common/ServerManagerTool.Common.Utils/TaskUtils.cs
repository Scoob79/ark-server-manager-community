using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace ServerManagerTool.Common.Utils;

public static class TaskUtils
{
	public static readonly Task FinishedTask = Task.FromResult(result: true);

	public static void DoNotWait(this Task task)
	{
	}

	public static void DoNotWait(this ValueTask task)
	{
	}

	public static async Task RunOnUIThreadAsync(Action action)
	{
		Application current = Application.Current;
		if (current != null)
		{
			await current.Dispatcher.InvokeAsync(action);
		}
	}

	public static async Task TimeoutAfterAsync(this Task task, int millisecondsDelay)
	{
		using CancellationTokenSource timeoutCancellationTokenSource = new CancellationTokenSource();
		if (await Task.WhenAny(task, Task.Delay(millisecondsDelay, timeoutCancellationTokenSource.Token)) == task)
		{
			timeoutCancellationTokenSource.Cancel();
			await task;
			return;
		}
		throw new TimeoutException("The operation has timed out.");
	}

	public static async Task<TResult> TimeoutAfterAsync<TResult>(this Task<TResult> task, int millisecondsDelay)
	{
		using CancellationTokenSource timeoutCancellationTokenSource = new CancellationTokenSource();
		if (await Task.WhenAny(task, Task.Delay(millisecondsDelay, timeoutCancellationTokenSource.Token)) == task)
		{
			timeoutCancellationTokenSource.Cancel();
			return await task;
		}
		throw new TimeoutException("The operation has timed out.");
	}
}
