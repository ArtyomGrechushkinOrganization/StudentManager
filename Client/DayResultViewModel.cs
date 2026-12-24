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
        public void HandleDayResult(DayResultMessage drm)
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
    }
}