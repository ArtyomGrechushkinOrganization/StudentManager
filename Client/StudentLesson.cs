using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Client
{
    public class StudentLesson : INotifyPropertyChanged
    {
        public bool IsHuman { get; set; } = false;
        public string StudentName { get; set; }
        public OptionButton CancelButton { get; set; } = new OptionButton(new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 97, 97)), new Thickness(6.4, -4, 0, 0));
        public OptionButton CompletedButton { get; set; } = new OptionButton(new SolidColorBrush(System.Windows.Media.Color.FromRgb(184, 134, 11)), new Thickness(6.4, -4, 0, 0));
        public OptionButton PaidButton { get; set; } = new OptionButton(new SolidColorBrush(System.Windows.Media.Color.FromRgb(91, 230, 79)), new Thickness(4, -8, 0, 0));
        public DateTime LessonTime { get; set; }
        public string LessonTimeString => LessonTime.ToShortTimeString();
        public bool IsCompleted { get; set; } // Сюда же можно добавить статусы для кнопок 
        public string IconStudent => IsHuman ? "/Assets/humanIcon.png" : "/Assets/botIcon.png";
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
