namespace Scheduler.JobsOptions
{
    public class DayResultJobOptions: JobOptions
    {
        public DateTime ReminderTime { get; set; }
        public TimeSpan StartOffset { get; set; }
    }
}
