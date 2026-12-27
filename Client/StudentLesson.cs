using System.ComponentModel;
using System.Windows.Media;
using System.Windows;
using Database.Enums;
using Contracts.LessonControllers.Responses;

namespace Client
{
    public class StudentLesson : INotifyPropertyChanged
    {
        public StudentLesson(Func<ELessonStatus, Guid, Task<UpdateLessonResponse?>> ChangeStatus)         
        {
            CancelButton.ClickCommand = new RelayCommand(_ => StatusChanger(ChangeStatus, CancelButton), _ => !IsLocked);
            CompletedButton.ClickCommand = new RelayCommand(_ => StatusChanger(ChangeStatus, CompletedButton), _ => !IsLocked);
            PaidButton.ClickCommand = new RelayCommand(_ => StatusChanger(ChangeStatus, PaidButton), _ => !IsLocked);
        }
        private async Task StatusChanger(Func<ELessonStatus, Guid, Task<UpdateLessonResponse?>> ChangeStatus, OptionButton optionButton) 
        {
            IsLocked = true;
            optionButton.IsLocked = true;            
            var x = await ChangeStatus.Invoke(optionButton.Status, Id);
            if (x != null)
            {

                //событие на очищенихе урока в DayResultViewModel.cs
            }
            optionButton.IsLocked = false;            
        }
        public bool IsTemporary { get; set; }
        private bool IsLocked
        {
            get => field;
            set
            {
                if (field == value) return;
                field = value;
                OnPropertyChanged(nameof(IsLocked));
            }
        }
        public string StudentName { get; set; }
        public DateTime LessonTime { get; set; }
        public Guid Id { get; set; }
        public int StudentId { get; set; }
        public OptionButton CancelButton { get; } = new(new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 97, 97)), new Thickness(6, -4, 0, 0), new Thickness(2, -4, 0, 0), 20, 10, 40, 90, ELessonStatus.Cancelled);
        public OptionButton CompletedButton { get; } = new(new SolidColorBrush(System.Windows.Media.Color.FromRgb(184, 134, 11)), new Thickness(7.5, -3.5, 0, 0), new Thickness(6, -5, 0, 0), 20, 12, 40, 90, ELessonStatus.PaymentPending);
        public OptionButton PaidButton { get; } = new(new SolidColorBrush(System.Windows.Media.Color.FromRgb(91, 230, 79)), new Thickness(4, -4, 0, 0), new Thickness(6, -3.5, 0, 0), 20,12, 40, 110, ELessonStatus.PaymentCompleted);        
        public string LessonTimeString => LessonTime.ToShortTimeString();
        public bool IsCompleted { get; set; } // Сюда же можно добавить статусы для кнопок 
        public string IconStudent => !IsTemporary ? "/Assets/HumanIcon.png" : "/Assets/RobotIcon.png";
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
