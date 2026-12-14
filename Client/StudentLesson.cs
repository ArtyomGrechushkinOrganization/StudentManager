using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace Client
{
    public class StudentLesson : INotifyPropertyChanged
    {
        public bool IsHuman { get; set; } = false;
        public string StudentName { get; set; }
        public OptionButton CancelButton { get; set; } = new OptionButton();
        public OptionButton CompletedButton { get; set; } = new OptionButton();
        public OptionButton PaidButton { get; set; } = new OptionButton();
        public DateTime LessonTime { get; set; }
        public string LessonTimeString => LessonTime.ToShortTimeString();
        public bool IsCompleted { get; set; } // Сюда же можно добавить статусы для кнопок 
        public string IconStudent => IsHuman ? "/Assets/humanIcon.png" : "/Assets/botIcon.png";
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
