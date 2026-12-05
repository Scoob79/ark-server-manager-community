using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using Microsoft.Win32.TaskScheduler;
using NLog;
using ServerManagerTool.Common.Extensions;

namespace ServerManagerTool.Common.Utils;

public static class TaskSchedulerUtils
{
	public enum ShutdownType
	{
		Shutdown1,
		Shutdown2
	}

	public enum TaskType
	{
		AutoBackup,
		AutoShutdown,
		AutoStart,
		AutoUpdate
	}

	private const string PREFIX_BACKUP = "AutoBackup";

	private const string PREFIX_SHUTDOWN = "AutoShutdown";

	private const string PREFIX_START = "AutoStart";

	private const string PREFIX_UPDATE = "AutoUpdate";

	private const int EXECUTION_TIME_LIMIT = 3;

	private static readonly Logger _logger;

	public static string TaskFolder { get; set; }

	static TaskSchedulerUtils()
	{
		_logger = LogManager.GetCurrentClassLogger();
		TaskFolder = "ServerManager";
	}

	public static string ComputeKey(string folder)
	{
		try
		{
			using MD5 mD = MD5.Create();
			byte[] bytes = Encoding.UTF8.GetBytes(folder);
			byte[] array = mD.ComputeHash(bytes);
			StringBuilder stringBuilder = new StringBuilder();
			byte[] array2 = array;
			foreach (byte b in array2)
			{
				stringBuilder.Append(b.ToString("x2"));
			}
			return stringBuilder.ToString();
		}
		catch (TargetInvocationException ex)
		{
			_logger.Debug("Unable to calculate the ComputeKey (MD5).\r\n" + ex.Message + ".");
		}
		using SHA1 sHA = SHA1.Create();
		byte[] bytes2 = Encoding.UTF8.GetBytes(folder);
		byte[] array3 = sHA.ComputeHash(bytes2);
		StringBuilder stringBuilder2 = new StringBuilder(array3.Length * 2);
		byte[] array2 = array3;
		foreach (byte b2 in array2)
		{
			stringBuilder2.Append(b2.ToString("x2"));
		}
		return stringBuilder2.ToString();
	}

	public static string GetScheduleTaskInformation(TaskType taskType, string taskKey, string taskSuffix)
	{
		string scheduledTaskName = GetScheduledTaskName(taskType, taskKey, taskSuffix);
		TaskFolder taskFolder = (TaskService.Instance.RootFolder.SubFolders.Exists(TaskFolder) ? TaskService.Instance.RootFolder.SubFolders[TaskFolder] : null);
		if (taskFolder == null)
		{
			return null;
		}
		return (taskFolder.Tasks.Exists(scheduledTaskName) ? taskFolder.Tasks[scheduledTaskName] : null)?.Xml;
	}

	public static string GetScheduledTaskName(TaskType taskType, string taskKey, string taskSuffix)
	{
		string text = string.Empty;
		switch (taskType)
		{
		case TaskType.AutoBackup:
			text = "AutoBackup_" + taskKey;
			break;
		case TaskType.AutoShutdown:
			text = "AutoShutdown_" + taskKey;
			break;
		case TaskType.AutoStart:
			text = "AutoStart_" + taskKey;
			break;
		case TaskType.AutoUpdate:
			text = "AutoUpdate_" + taskKey;
			break;
		}
		if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(taskSuffix))
		{
			text = text + "_" + taskSuffix;
		}
		return text;
	}

	public static void RunAutoBackup(string taskKey, string taskSuffix)
	{
		string scheduledTaskName = GetScheduledTaskName(TaskType.AutoBackup, taskKey, taskSuffix);
		TaskFolder taskFolder = (TaskService.Instance.RootFolder.SubFolders.Exists(TaskFolder) ? TaskService.Instance.RootFolder.SubFolders[TaskFolder] : null);
		if (taskFolder != null)
		{
			(taskFolder.Tasks.Exists(scheduledTaskName) ? taskFolder.Tasks[scheduledTaskName] : null)?.Run();
		}
	}

	public static void RunAutoUpdate(string taskKey, string taskSuffix)
	{
		string scheduledTaskName = GetScheduledTaskName(TaskType.AutoUpdate, taskKey, taskSuffix);
		TaskFolder taskFolder = (TaskService.Instance.RootFolder.SubFolders.Exists(TaskFolder) ? TaskService.Instance.RootFolder.SubFolders[TaskFolder] : null);
		if (taskFolder != null)
		{
			(taskFolder.Tasks.Exists(scheduledTaskName) ? taskFolder.Tasks[scheduledTaskName] : null)?.Run();
		}
	}

	public static bool ScheduleAutoBackup(string taskKey, string taskSuffix, string command, int autoBackupPeriod, ProcessPriorityClass priority)
	{
		string scheduledTaskName = GetScheduledTaskName(TaskType.AutoBackup, taskKey, taskSuffix);
		TaskFolder taskFolder = (TaskService.Instance.RootFolder.SubFolders.Exists(TaskFolder) ? TaskService.Instance.RootFolder.SubFolders[TaskFolder] : null);
		if (autoBackupPeriod > 0)
		{
			if (taskFolder == null)
			{
				try
				{
					taskFolder = TaskService.Instance.RootFolder.CreateFolder(TaskFolder, null, exceptionOnExists: false);
				}
				catch (Exception ex)
				{
					_logger.Error("ScheduleAutoBackup - Unable to create the Server Manager task folder. " + ex.Message + "\r\n" + ex.StackTrace);
					return false;
				}
			}
			if (taskFolder == null)
			{
				return false;
			}
			TaskDefinition taskDefinition = null;
			TaskLogonType logonType = TaskLogonType.InteractiveToken;
			try
			{
				taskDefinition = (taskFolder.Tasks.Exists(scheduledTaskName) ? taskFolder.Tasks[scheduledTaskName] : null)?.Definition ?? TaskService.Instance.NewTask();
			}
			catch (Exception ex2)
			{
				_logger.Error("ScheduleAutoBackup - Unable to fetch the task definition. " + ex2.Message + "\r\n" + ex2.StackTrace);
				taskDefinition = TaskService.Instance.NewTask();
			}
			if (taskDefinition == null)
			{
				return false;
			}
			Version.TryParse(AppUtils.GetDeployedVersion(), out var result);
			taskDefinition.Principal.LogonType = logonType;
			taskDefinition.Principal.RunLevel = TaskRunLevel.Highest;
			taskDefinition.Principal.UserId = null;
			taskDefinition.RegistrationInfo.Description = "Server Auto-Backup";
			taskDefinition.RegistrationInfo.Source = "Server Manager";
			taskDefinition.RegistrationInfo.Version = result;
			taskDefinition.Settings.ExecutionTimeLimit = TimeSpan.FromHours(3.0);
			taskDefinition.Settings.Priority = priority;
			IEnumerable<TimeTrigger> enumerable = taskDefinition.Triggers.OfType<TimeTrigger>();
			if (enumerable.IsEmpty())
			{
				TimeTrigger unboundTrigger = new TimeTrigger
				{
					StartBoundary = DateTime.Today.AddHours(DateTime.Now.Hour + 1),
					ExecutionTimeLimit = TimeSpan.FromHours(3.0),
					Repetition = 
					{
						Interval = TimeSpan.FromMinutes(autoBackupPeriod)
					}
				};
				taskDefinition.Triggers.Add(unboundTrigger);
			}
			else
			{
				foreach (TimeTrigger item in enumerable)
				{
					item.Repetition.Interval = TimeSpan.FromMinutes(autoBackupPeriod);
				}
			}
			taskDefinition.Actions.Clear();
			ExecAction action = new ExecAction
			{
				Path = command,
				Arguments = "-ab"
			};
			taskDefinition.Actions.Add(action);
			try
			{
				return taskFolder.RegisterTaskDefinition(scheduledTaskName, taskDefinition, TaskCreation.CreateOrUpdate, null, null, logonType) != null;
			}
			catch (Exception ex3)
			{
				_logger.Error("ScheduleAutoBackup - Unable to create the ScheduleAutoBackup task. " + ex3.Message + "\r\n" + ex3.StackTrace);
			}
		}
		else
		{
			if (taskFolder == null)
			{
				return true;
			}
			if ((taskFolder.Tasks.Exists(scheduledTaskName) ? taskFolder.Tasks[scheduledTaskName] : null) == null)
			{
				return true;
			}
			try
			{
				taskFolder.DeleteTask(scheduledTaskName, exceptionOnNotExists: false);
				return true;
			}
			catch (Exception ex4)
			{
				_logger.Error("ScheduleAutoBackup - Unable to delete the ScheduleAutoBackup task. " + ex4.Message + "\r\n" + ex4.StackTrace);
			}
		}
		return false;
	}

	public static bool ScheduleAutoShutdown(string taskKey, string taskSuffix, string command, TimeSpan? restartTime, string profileName, ShutdownType type, ProcessPriorityClass priority)
	{
		return ScheduleAutoShutdown(taskKey, taskSuffix, command, restartTime, DaysOfTheWeek.AllDays, profileName, type, priority);
	}

	public static bool ScheduleAutoShutdown(string taskKey, string taskSuffix, string command, TimeSpan? restartTime, DaysOfTheWeek daysOfTheWeek, string profileName, ShutdownType type, ProcessPriorityClass priority)
	{
		string scheduledTaskName = GetScheduledTaskName(TaskType.AutoShutdown, taskKey, taskSuffix);
		TaskFolder taskFolder = (TaskService.Instance.RootFolder.SubFolders.Exists(TaskFolder) ? TaskService.Instance.RootFolder.SubFolders[TaskFolder] : null);
		if (restartTime.HasValue)
		{
			if (taskFolder == null)
			{
				try
				{
					taskFolder = TaskService.Instance.RootFolder.CreateFolder(TaskFolder, null, exceptionOnExists: false);
				}
				catch (Exception ex)
				{
					_logger.Error("ScheduleAutoShutdown - Unable to create the Server Manager task folder. " + ex.Message + "\r\n" + ex.StackTrace);
					return false;
				}
			}
			if (taskFolder == null)
			{
				return false;
			}
			TaskDefinition taskDefinition = null;
			TaskLogonType logonType = TaskLogonType.InteractiveToken;
			try
			{
				taskDefinition = (taskFolder.Tasks.Exists(scheduledTaskName) ? taskFolder.Tasks[scheduledTaskName] : null)?.Definition ?? TaskService.Instance.NewTask();
			}
			catch (Exception ex2)
			{
				_logger.Error("ScheduleAutoBackup - Unable to fetch the task definition. " + ex2.Message + "\r\n" + ex2.StackTrace);
				taskDefinition = TaskService.Instance.NewTask();
			}
			if (taskDefinition == null)
			{
				return false;
			}
			Version.TryParse(AppUtils.GetDeployedVersion(), out var result);
			taskDefinition.Principal.LogonType = logonType;
			taskDefinition.Principal.RunLevel = TaskRunLevel.Highest;
			taskDefinition.Principal.UserId = null;
			taskDefinition.RegistrationInfo.Description = "Server Auto-Shutdown - " + profileName;
			taskDefinition.RegistrationInfo.Source = "Server Manager";
			taskDefinition.RegistrationInfo.Version = result;
			taskDefinition.Settings.ExecutionTimeLimit = TimeSpan.FromHours(3.0);
			taskDefinition.Settings.Priority = priority;
			List<WeeklyTrigger> list = taskDefinition.Triggers.OfType<WeeklyTrigger>().ToList();
			if (list.Count == 0)
			{
				WeeklyTrigger unboundTrigger = new WeeklyTrigger(DaysOfTheWeek.Sunday, 1)
				{
					StartBoundary = DateTime.Today.Add(restartTime.Value),
					ExecutionTimeLimit = TimeSpan.FromHours(3.0),
					DaysOfWeek = daysOfTheWeek
				};
				taskDefinition.Triggers.Add(unboundTrigger);
			}
			else
			{
				foreach (WeeklyTrigger item in list)
				{
					item.StartBoundary = DateTime.Today.Add(restartTime.Value);
					item.DaysOfWeek = daysOfTheWeek;
				}
			}
			List<DailyTrigger> list2 = taskDefinition.Triggers.OfType<DailyTrigger>().ToList();
			if (list2.Count > 0)
			{
				foreach (DailyTrigger item2 in list2)
				{
					taskDefinition.Triggers.Remove(item2);
				}
			}
			string empty = string.Empty;
			switch (type)
			{
			case ShutdownType.Shutdown1:
				empty = "-as1";
				break;
			case ShutdownType.Shutdown2:
				empty = "-as2";
				break;
			default:
				return false;
			}
			taskDefinition.Actions.Clear();
			ExecAction action = new ExecAction
			{
				Path = command,
				Arguments = empty + taskKey
			};
			taskDefinition.Actions.Add(action);
			try
			{
				return taskFolder.RegisterTaskDefinition(scheduledTaskName, taskDefinition, TaskCreation.CreateOrUpdate, null, null, logonType) != null;
			}
			catch (Exception ex3)
			{
				_logger.Error("ScheduleAutoShutdown - Unable to create the ScheduleAutoShutdown task. " + ex3.Message + "\r\n" + ex3.StackTrace);
			}
		}
		else
		{
			if (taskFolder == null)
			{
				return true;
			}
			if ((taskFolder.Tasks.Exists(scheduledTaskName) ? taskFolder.Tasks[scheduledTaskName] : null) == null)
			{
				return true;
			}
			try
			{
				taskFolder.DeleteTask(scheduledTaskName, exceptionOnNotExists: false);
				return true;
			}
			catch (Exception ex4)
			{
				_logger.Error("ScheduleAutoShutdown - Unable to delete the ScheduleAutoShutdown task. " + ex4.Message + "\r\n" + ex4.StackTrace);
			}
		}
		return false;
	}

	public static bool ScheduleAutoStart(string taskKey, string taskSuffix, bool enableAutoStart, string command, string profileName, bool onLogin, string username, string password, ProcessPriorityClass priority)
	{
		string scheduledTaskName = GetScheduledTaskName(TaskType.AutoStart, taskKey, taskSuffix);
		TaskFolder taskFolder = (TaskService.Instance.RootFolder.SubFolders.Exists(TaskFolder) ? TaskService.Instance.RootFolder.SubFolders[TaskFolder] : null);
		if (enableAutoStart)
		{
			if (taskFolder == null)
			{
				try
				{
					taskFolder = TaskService.Instance.RootFolder.CreateFolder(TaskFolder, null, exceptionOnExists: false);
				}
				catch (Exception ex)
				{
					_logger.Error("ScheduleAutoStart - Unable to create the Server Manager task folder. " + ex.Message + "\r\n" + ex.StackTrace);
					return false;
				}
			}
			if (taskFolder == null)
			{
				return false;
			}
			TaskDefinition taskDefinition = null;
			string text = ((!string.IsNullOrWhiteSpace(username)) ? username : null);
			string password2 = ((!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password)) ? password : null);
			try
			{
				taskDefinition = (taskFolder.Tasks.Exists(scheduledTaskName) ? taskFolder.Tasks[scheduledTaskName] : null)?.Definition ?? TaskService.Instance.NewTask();
			}
			catch (Exception ex2)
			{
				_logger.Error("ScheduleAutoBackup - Unable to fetch the task definition. " + ex2.Message + "\r\n" + ex2.StackTrace);
				taskDefinition = TaskService.Instance.NewTask();
			}
			if (taskDefinition == null)
			{
				return false;
			}
			Version.TryParse(AppUtils.GetDeployedVersion(), out var result);
			taskDefinition.Principal.RunLevel = TaskRunLevel.Highest;
			taskDefinition.RegistrationInfo.Description = "Server Auto-Start - " + profileName;
			taskDefinition.RegistrationInfo.Source = "Server Manager";
			taskDefinition.RegistrationInfo.Version = result;
			taskDefinition.Settings.ExecutionTimeLimit = TimeSpan.FromHours(3.0);
			taskDefinition.Settings.Priority = priority;
			TaskLogonType logonType;
			if (onLogin)
			{
				text = null;
				password2 = null;
				logonType = TaskLogonType.InteractiveToken;
				taskDefinition.Principal.LogonType = logonType;
				taskDefinition.Principal.UserId = null;
				foreach (BootTrigger item in taskDefinition.Triggers.OfType<BootTrigger>())
				{
					taskDefinition.Triggers.Remove(item);
				}
				IEnumerable<LogonTrigger> enumerable = taskDefinition.Triggers.OfType<LogonTrigger>();
				if (enumerable.IsEmpty())
				{
					LogonTrigger unboundTrigger = new LogonTrigger
					{
						Delay = TimeSpan.FromMinutes(1.0),
						ExecutionTimeLimit = TimeSpan.FromHours(3.0),
						UserId = WindowsIdentity.GetCurrent().Name
					};
					taskDefinition.Triggers.Add(unboundTrigger);
				}
				else
				{
					foreach (LogonTrigger item2 in enumerable)
					{
						item2.Delay = TimeSpan.FromMinutes(1.0);
						item2.UserId = WindowsIdentity.GetCurrent().Name;
					}
				}
			}
			else
			{
				if (!string.IsNullOrWhiteSpace(text))
				{
					logonType = TaskLogonType.Password;
				}
				else
				{
					text = "SYSTEM";
					password2 = null;
					logonType = TaskLogonType.ServiceAccount;
				}
				taskDefinition.Principal.LogonType = logonType;
				taskDefinition.Principal.UserId = null;
				foreach (LogonTrigger item3 in taskDefinition.Triggers.OfType<LogonTrigger>())
				{
					taskDefinition.Triggers.Remove(item3);
				}
				IEnumerable<BootTrigger> enumerable2 = taskDefinition.Triggers.OfType<BootTrigger>();
				if (enumerable2.IsEmpty())
				{
					BootTrigger unboundTrigger2 = new BootTrigger
					{
						Delay = TimeSpan.FromMinutes(1.0),
						ExecutionTimeLimit = TimeSpan.FromHours(3.0)
					};
					taskDefinition.Triggers.Add(unboundTrigger2);
				}
				else
				{
					foreach (BootTrigger item4 in enumerable2)
					{
						item4.Delay = TimeSpan.FromMinutes(1.0);
					}
				}
			}
			taskDefinition.Actions.Clear();
			ExecAction action = new ExecAction
			{
				Path = command,
				Arguments = string.Empty
			};
			taskDefinition.Actions.Add(action);
			try
			{
				return taskFolder.RegisterTaskDefinition(scheduledTaskName, taskDefinition, TaskCreation.CreateOrUpdate, text, password2, logonType) != null;
			}
			catch (Exception ex3)
			{
				_logger.Error("ScheduleAutoStart - Unable to create the ScheduleAutoStart task. " + ex3.Message + "\r\n" + ex3.StackTrace);
			}
		}
		else
		{
			if (taskFolder == null)
			{
				return true;
			}
			if ((taskFolder.Tasks.Exists(scheduledTaskName) ? taskFolder.Tasks[scheduledTaskName] : null) == null)
			{
				return true;
			}
			try
			{
				taskFolder.DeleteTask(scheduledTaskName, exceptionOnNotExists: false);
				return true;
			}
			catch (Exception ex4)
			{
				_logger.Error("ScheduleAutoStart - Unable to delete the ScheduleAutoStart task. " + ex4.Message + "\r\n" + ex4.StackTrace);
			}
		}
		return false;
	}

	public static bool ScheduleAutoUpdate(string taskKey, string taskSuffix, string command, int autoUpdatePeriod, ProcessPriorityClass priority)
	{
		string scheduledTaskName = GetScheduledTaskName(TaskType.AutoUpdate, taskKey, taskSuffix);
		TaskFolder taskFolder = (TaskService.Instance.RootFolder.SubFolders.Exists(TaskFolder) ? TaskService.Instance.RootFolder.SubFolders[TaskFolder] : null);
		if (autoUpdatePeriod > 0)
		{
			if (taskFolder == null)
			{
				try
				{
					taskFolder = TaskService.Instance.RootFolder.CreateFolder(TaskFolder, null, exceptionOnExists: false);
				}
				catch (Exception ex)
				{
					_logger.Error("ScheduleAutoUpdate - Unable to create the Server Manager task folder. " + ex.Message + "\r\n" + ex.StackTrace);
					return false;
				}
			}
			if (taskFolder == null)
			{
				return false;
			}
			TaskDefinition taskDefinition = null;
			TaskLogonType logonType = TaskLogonType.InteractiveToken;
			try
			{
				taskDefinition = (taskFolder.Tasks.Exists(scheduledTaskName) ? taskFolder.Tasks[scheduledTaskName] : null)?.Definition ?? TaskService.Instance.NewTask();
			}
			catch (Exception ex2)
			{
				_logger.Error("ScheduleAutoBackup - Unable to fetch the task definition. " + ex2.Message + "\r\n" + ex2.StackTrace);
				taskDefinition = TaskService.Instance.NewTask();
			}
			if (taskDefinition == null)
			{
				return false;
			}
			Version.TryParse(AppUtils.GetDeployedVersion(), out var result);
			taskDefinition.Principal.LogonType = logonType;
			taskDefinition.Principal.RunLevel = TaskRunLevel.Highest;
			taskDefinition.Principal.UserId = null;
			taskDefinition.RegistrationInfo.Description = "Server Auto-Update";
			taskDefinition.RegistrationInfo.Source = "Server Manager";
			taskDefinition.RegistrationInfo.Version = result;
			taskDefinition.Settings.ExecutionTimeLimit = TimeSpan.FromHours(3.0);
			taskDefinition.Settings.Priority = priority;
			IEnumerable<TimeTrigger> enumerable = taskDefinition.Triggers.OfType<TimeTrigger>();
			if (enumerable.IsEmpty())
			{
				TimeTrigger unboundTrigger = new TimeTrigger
				{
					StartBoundary = DateTime.Today.AddHours(DateTime.Now.Hour + 1),
					ExecutionTimeLimit = TimeSpan.FromHours(3.0),
					Repetition = 
					{
						Interval = TimeSpan.FromMinutes(autoUpdatePeriod)
					}
				};
				taskDefinition.Triggers.Add(unboundTrigger);
			}
			else
			{
				foreach (TimeTrigger item in enumerable)
				{
					item.Repetition.Interval = TimeSpan.FromMinutes(autoUpdatePeriod);
				}
			}
			taskDefinition.Actions.Clear();
			ExecAction action = new ExecAction
			{
				Path = command,
				Arguments = "-au"
			};
			taskDefinition.Actions.Add(action);
			try
			{
				return taskFolder.RegisterTaskDefinition(scheduledTaskName, taskDefinition, TaskCreation.CreateOrUpdate, null, null, logonType) != null;
			}
			catch (Exception ex3)
			{
				_logger.Error("ScheduleAutoUpdate - Unable to create the ScheduleAutoUpdate task. " + ex3.Message + "\r\n" + ex3.StackTrace);
			}
		}
		else
		{
			if (taskFolder == null)
			{
				return true;
			}
			if ((taskFolder.Tasks.Exists(scheduledTaskName) ? taskFolder.Tasks[scheduledTaskName] : null) == null)
			{
				return true;
			}
			try
			{
				taskFolder.DeleteTask(scheduledTaskName, exceptionOnNotExists: false);
				return true;
			}
			catch (Exception ex4)
			{
				_logger.Error("ScheduleAutoUpdate - Unable to delete the ScheduleAutoUpdate task. " + ex4.Message + "\r\n" + ex4.StackTrace);
			}
		}
		return false;
	}

	public static void SetAutoBackupState(string taskKey, string taskSuffix, bool? enable)
	{
		string scheduledTaskName = GetScheduledTaskName(TaskType.AutoBackup, taskKey, taskSuffix);
		TaskFolder taskFolder = (TaskService.Instance.RootFolder.SubFolders.Exists(TaskFolder) ? TaskService.Instance.RootFolder.SubFolders[TaskFolder] : null);
		if (taskFolder != null)
		{
			Task task = (taskFolder.Tasks.Exists(scheduledTaskName) ? taskFolder.Tasks[scheduledTaskName] : null);
			if (task != null && (task.State == TaskState.Disabled || task.State == TaskState.Ready))
			{
				task.Definition.Settings.Enabled = enable ?? (!task.Enabled);
				task.RegisterChanges();
			}
		}
	}

	public static void SetAutoUpdateState(string taskKey, string taskSuffix, bool? enable)
	{
		string scheduledTaskName = GetScheduledTaskName(TaskType.AutoUpdate, taskKey, taskSuffix);
		TaskFolder taskFolder = (TaskService.Instance.RootFolder.SubFolders.Exists(TaskFolder) ? TaskService.Instance.RootFolder.SubFolders[TaskFolder] : null);
		if (taskFolder != null)
		{
			Task task = (taskFolder.Tasks.Exists(scheduledTaskName) ? taskFolder.Tasks[scheduledTaskName] : null);
			if (task != null && (task.State == TaskState.Disabled || task.State == TaskState.Ready))
			{
				task.Definition.Settings.Enabled = enable ?? (!task.Enabled);
				task.RegisterChanges();
			}
		}
	}

	public static TaskState TaskStateAutoBackup(string taskKey, string taskSuffix, out DateTime nextRunTime)
	{
		nextRunTime = DateTime.MinValue;
		string scheduledTaskName = GetScheduledTaskName(TaskType.AutoBackup, taskKey, taskSuffix);
		TaskFolder taskFolder = (TaskService.Instance.RootFolder.SubFolders.Exists(TaskFolder) ? TaskService.Instance.RootFolder.SubFolders[TaskFolder] : null);
		if (taskFolder == null)
		{
			return TaskState.Unknown;
		}
		Task task = (taskFolder.Tasks.Exists(scheduledTaskName) ? taskFolder.Tasks[scheduledTaskName] : null);
		if (task == null)
		{
			return TaskState.Unknown;
		}
		nextRunTime = task.NextRunTime;
		return task.State;
	}

	public static TaskState TaskStateAutoUpdate(string taskKey, string taskSuffix, out DateTime nextRunTime)
	{
		nextRunTime = DateTime.MinValue;
		string scheduledTaskName = GetScheduledTaskName(TaskType.AutoUpdate, taskKey, taskSuffix);
		TaskFolder taskFolder = (TaskService.Instance.RootFolder.SubFolders.Exists(TaskFolder) ? TaskService.Instance.RootFolder.SubFolders[TaskFolder] : null);
		if (taskFolder == null)
		{
			return TaskState.Unknown;
		}
		Task task = (taskFolder.Tasks.Exists(scheduledTaskName) ? taskFolder.Tasks[scheduledTaskName] : null);
		if (task == null)
		{
			return TaskState.Unknown;
		}
		nextRunTime = task.NextRunTime;
		return task.State;
	}
}
