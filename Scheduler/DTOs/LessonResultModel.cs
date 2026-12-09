using System;
using Database.Enums;
using System.Collections.Generic;
using System.Text;

namespace Scheduler.DTOs
{
    public class LessonResultModel
    {
        public string Name  { get; set; }
        public DateTime StartAt { get; set; }
        public ELessonStatus Status { get; set; }
    }
}
