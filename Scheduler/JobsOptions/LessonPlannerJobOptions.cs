using System;
using System.Collections.Generic;
using System.Text;

namespace Scheduler.JobsOptions
{
    public class LessonPlannerJobOptions : JobOptions
    {
        public string CallendarUrl { get; set; }
        public DateTime SchedulerStartTime { get; set; }
        public TimeSpan Interval { get; set; }
        public DateTime SchedulerEndTime { get; set; }
        public TimeSpan DaysAgo { get; set; }
        public int HourCost { get; set; }

    }
}
