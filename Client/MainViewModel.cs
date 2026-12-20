using Client.Controls.Menu;
using Contracts.DayResults;
using Contracts.MainMenu;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Client
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ICommand CloseCommand { get; set; }        
        public ObservableCollection<DaySchedule> LessonsDays
        {
            get => field;
            set { field = value; OnPropertyChanged(nameof(LessonsDays)); }
        }     
        public Action OnClose;
        public MainViewModel() 
        {
            InitializeLessonsDays();
            CloseCommand = new RelayCommand(_ => CloseWindow());
            _ = InitializeSignalRAsync();
        }        
        private void CloseWindow()
        {
            OnClose.Invoke();
        }
        private async Task InitializeSignalRAsync()
        {
            var connection = new HubConnectionBuilder().WithUrl("http://localhost:5000/LessonHub").Build(); // адрес Hub, настроенный на сервере
            // Зарегистрируйте метод, который будет вызываться сервером (имя метода должно совпадать с именем в SendAsync на сервере)
            connection.On<DayResultMessage>("DayResultJob", HandleDayResult);
            await connection.StartAsync();
            // Отправка сообщения на сервер (если нужно)
            // await connection.SendAsync("SendMessage", "ClientUser", "Hello");
        }
        private void HandleDayResult(DayResultMessage drm)
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                LessonsDays = new ObservableCollection<DaySchedule>(drm.DayResults.Select(s => new DaySchedule
                {
                    DateText = s.Day.ToShortDateString(),
                    LessonCountText = s.Count.ToString(),
                    Lessons = new ObservableCollection<StudentLesson>(s.Lessons.Select(l => new StudentLesson
                    {
                        IsTemporary = l.IsTemporary,
                        StudentName = l.Name,
                        LessonTime = l.StartAt,
                        Id = l.Id,
                        StudentId = l.StudentId,
                    }))
                }));
            });
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        private void InitializeLessonsDays()
        {
            //List<DaySchedule> tempLessonsDays = Enumerable.Range(0, 2).Select(reward => new DaySchedule
            //{
            //    DateText = DateTime.UtcNow.AddDays(reward).ToShortDateString(),
            //    LessonCountText = Random.Shared.Next(1, 100).ToString() + " урока",
            //    Lessons = new ObservableCollection<StudentLesson>(Enumerable.Range(0, 3).Select(reward1 => new StudentLesson 
            //    { StudentName = "Васян", LessonTime = DateTime.UtcNow, IsCompleted = false }))
            //}).ToList();
            //  LessonsDays = new ObservableCollection<DaySchedule>(tempLessonsDays);                            
        }
    }
}