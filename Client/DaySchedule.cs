using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;

namespace Client
{
    public class DaySchedule : INotifyPropertyChanged
    {
        public string DateText { get; set; } // Например, "2 ноября"

        public string LessonCountText
        {
            get => field;
            set
            {
                field = value;
                OnPropertyChanged(nameof(LessonCountText));
            }
        }

        public ObservableCollection<StudentLesson> Lessons
        {
            get;
            set
            {
                field = value;
                OnPropertyChanged(nameof(Lessons));
            }
        }

        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}