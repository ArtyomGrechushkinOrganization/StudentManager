using System.ComponentModel;
using System.Windows.Media;
using System.Windows;
using Database.Enums;

namespace Client
{
    public class StudentLesson : INotifyPropertyChanged
    {
        public StudentLesson(Func<ELessonStatus, Guid, Task> ChangeStatus)         
        {
            CancelButton.ClickCommand = new RelayCommand(_ => StatusChanger(ChangeStatus));
            CompletedButton.ClickCommand = new RelayCommand(_ => StatusChanger(ChangeStatus));
            PaidButton.ClickCommand = new RelayCommand(_ => StatusChanger(ChangeStatus));
        }
        private void StatusChanger(Func<ELessonStatus, Guid, Task> ChangeStatus) { ChangeStatus.Invoke(ELessonStatus.Cancelled, Id); }
        public bool IsTemporary { get; set; }
        public string StudentName { get; set; }
        public DateTime LessonTime { get; set; }
        public Guid Id { get; set; }
        public int StudentId { get; set; }
        public OptionButton CancelButton { get; } = new(new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 97, 97)), new Thickness(6, -4, 0, 0), new Thickness(2, -4, 0, 0), 20, 10, 40, 90);
        public OptionButton CompletedButton { get; } = new(new SolidColorBrush(System.Windows.Media.Color.FromRgb(184, 134, 11)), new Thickness(7.5, -3.5, 0, 0) ,new Thickness(6, -5, 0, 0), 20,12, 40,90 );
        public OptionButton PaidButton { get; } = new(new SolidColorBrush(System.Windows.Media.Color.FromRgb(91, 230, 79)), new Thickness(4, -4, 0, 0), new Thickness(6, -3.5, 0, 0), 20,12, 40, 110);        
        public string LessonTimeString => LessonTime.ToShortTimeString();
        public bool IsCompleted { get; set; } // Сюда же можно добавить статусы для кнопок 
        public string IconStudent => !IsTemporary ? "/Assets/HumanIcon.png" : "/Assets/RobotIcon.png";
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
