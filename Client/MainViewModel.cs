using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Client
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ICommand CloseCommand { get; set; }        
        public ObservableCollection<DaySchedule> LessonsDays { get; set; }        
        public Action OnClose;
        public MainViewModel() 
        {
            InitializeLessonsDays();
            CloseCommand = new RelayCommand(_ => CloseWindow());
        }        
        private void CloseWindow()
        {
            OnClose.Invoke();
        }        
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        private void InitializeLessonsDays()
        {
            List<DaySchedule> tempLessonsDays = Enumerable.Range(0, 2).Select(reward => new DaySchedule
            {
                DateText = DateTime.UtcNow.AddDays(reward).ToShortDateString(),
                LessonCountText = Random.Shared.Next(1, 100).ToString() + " урока",
                Lessons = new ObservableCollection<StudentLesson>(Enumerable.Range(0, 3).Select(reward1 => new StudentLesson 
                { StudentName = "Васян", LessonTime = DateTime.UtcNow, IsCompleted = false }))
            }).ToList();
              LessonsDays = new ObservableCollection<DaySchedule>(tempLessonsDays);
        }
    }
}