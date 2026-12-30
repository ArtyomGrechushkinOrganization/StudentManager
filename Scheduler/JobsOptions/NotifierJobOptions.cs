namespace Scheduler.JobsOptions;

public class NotifierJobOptions : JobOptions
{
    public LogLevel IsNotificationsEnabled { get; set; }
    public bool IsSleepNotificationsEnabled { get; set; }
    public bool IsShortTimeNotificationsEnabled { get; set; }
    public TimeSpan ShortTimeBeforeLesson { get; set; }
    public TimeSpan SleepTime { get; set; }
}