using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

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
        public double Distance
        {
            get => field;
            set { field = value; OnPropertyChanged(nameof(Distance)); }
        } = 4;
        public Thickness Margin
        {
            get => field;
            set { field = value; OnPropertyChanged(nameof(Margin)); }
        } = new Thickness(5.8, -4, 0, 0);
        public System.Windows.Media.Brush Background
        {
            get => field;
            set { field = value; OnPropertyChanged(nameof(Background)); }
        } = new SolidColorBrush(System.Windows.Media.Color.FromRgb(184, 134, 11));
        public ICommand ClickCommand { get; set; }
        public ICommand ExitCommand { get; set; }
        public ICommand EnterCommand { get; set; }        
        public event PropertyChangedEventHandler? PropertyChanged;
        private CancellationTokenSource? _animationToken;
        public OptionButton()
        {
            ClickCommand = new RelayCommand(_ => IncreaseButton());
            EnterCommand = new RelayCommand(_ => IncreaseButton());
            ExitCommand = new RelayCommand(_ => DecreaseButton());
        }
        private async Task IncreaseButton()
        {
            _animationToken?.Cancel();
            _animationToken = new CancellationTokenSource();
            var token = _animationToken.Token;
            try
            {
                while (Width < 81 || Distance > 0 || Margin.Left > 2)
                {
                    if (Width < 81) Width++;
                    if (Distance > 0) Distance--;
                    if (Margin.Left > 2)
                        Margin = new Thickness(Margin.Left - 0.2, -4, 0, 0);

                    await Task.Delay(1, token);
                }
            }
            catch (OperationCanceledException) { }
        }

        private async Task DecreaseButton()
        {
            _animationToken?.Cancel();
            _animationToken = new CancellationTokenSource();
            var token = _animationToken.Token;
            try
            {
                while (Width > 39 || Distance < 5 || Margin.Left < 5.9)
                {
                    if (Width > 39) Width--;
                    if (Distance < 5) Distance++;
                    if (Margin.Left < 5.9)
                        Margin = new Thickness(Margin.Left + 0.2, -4, 0, 0);

                    await Task.Delay(1, token);
                }
            }
            catch (OperationCanceledException) { }
        }
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
