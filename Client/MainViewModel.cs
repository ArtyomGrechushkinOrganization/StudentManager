using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Client
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ICommand CloseCommand { get; set; }
        public Action OnClose;
        public MainViewModel() 
        {
            CloseCommand = new RelayCommand(_ => CloseWindow());
        }        
        private void CloseWindow()
        {
            OnClose.Invoke();
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}