using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace Client
{
    public class OptionButton : INotifyPropertyChanged
    {
        public bool IsPressed { get; set; }
        public double Width 
        { 
            get => field;
            set { field = value; OnPropertyChanged(nameof(Width)); }
        } = 40;
        public ICommand ClickCommand { get; set; }
        public ICommand ExitCommand { get; set; }
        public ICommand EnterCommand { get; set; }
        public event PropertyChangedEventHandler? PropertyChanged;
        public OptionButton()
        {
            ClickCommand = new RelayCommand(_ => IncreaseButton());
            EnterCommand = new RelayCommand(_ => IncreaseButton());
            ExitCommand = new RelayCommand(_ => DecreaseButton());
        }
        private async Task IncreaseButton()
        {
            while (Width < 81) 
            {
                Width++;
                await Task.Delay(5);
            }
        }
        private async Task DecreaseButton()
        {
            while (Width > 39)
            {
                Width--;
                await Task.Delay(5);
            }
        }
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
