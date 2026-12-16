using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Client
{
    public class DaySchedule
    {
        public string DateText { get; set; } // Например, "2 ноября"
        public string LessonCountText { get; set; }        
        public ObservableCollection<StudentLesson> Lessons { get; set; } 
    }
}
