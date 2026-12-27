using Client.Controls.Menu;
using Contracts.DayResults;
using Contracts.LessonControllers.Requests;
using Contracts.LessonControllers.Responses;
using Contracts.MainMenu;
using Database.Enums;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace Client
{
    public class DayResultViewModel : INotifyPropertyChanged
    {
        public ICommand CloseCommand { get; set; }        
        public ObservableCollection<DaySchedule> LessonsDays
        {
            get => field;
            set { field = value; OnPropertyChanged(nameof(LessonsDays)); }
        }     
        public Action OnClose;
        public DayResultViewModel() 
        {
            CloseCommand = new RelayCommand(_ => CloseWindow());            
        }        
        private void CloseWindow()
        {
            OnClose.Invoke();
        }
        public async Task<UpdateLessonResponse?> ChangeStatus(ELessonStatus status, Guid id)
        {
            var httpClient = new HttpClient();
            var dto = new UpdateLessonRequest() { Id = id, Status = status };
            var response = await httpClient.PutAsJsonAsync($"http://localhost:5298/api/Lesson", dto);

            if (response.IsSuccessStatusCode)
            {
                var updatedLesson = await response.Content.ReadFromJsonAsync<UpdateLessonResponse>();
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    var lesson = LessonsDays
                        .SelectMany(d => d.Lessons)
                        .FirstOrDefault(l => l.Id == id);

                    if (lesson != null)
                    {
                        // находим день, которому принадлежит урок
                        var day = LessonsDays.First(d => d.Lessons.Contains(lesson));
                        day.Lessons.Remove(lesson);
                    }
                });

                return updatedLesson;
            }
            else
            {
                // можно прочитать текст ошибки
                var errorText = await response.Content.ReadAsStringAsync();
                System.Windows.MessageBox.Show(errorText);
                return null;
            }
        }
        public void HandleDayResult(DayResultMessage drm)
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                LessonsDays = new ObservableCollection<DaySchedule>(drm.DayResults.Select(s => new DaySchedule
                {
                    DateText = s.Day.ToShortDateString(),
                    LessonCountText = s.Count.ToString(),
                    Lessons = new ObservableCollection<StudentLesson>(s.Lessons.Select(l => new StudentLesson(ChangeStatus)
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
    }
}