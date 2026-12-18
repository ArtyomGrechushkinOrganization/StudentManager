using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using Client.Extensions;

namespace Client
{
    public class OptionButton : INotifyPropertyChanged
    {
        public bool IsPressed { get; set; }

        public double Width
        {
            get;
            set
            { field = value; OnPropertyChanged(nameof(Width)); }
        } = 90;

        public double Distance
        {
            get;
            set
            { field = value; OnPropertyChanged(nameof(Distance)); }
        }

        public Thickness Margin
        {
            get;
            set
            { field = value; OnPropertyChanged(nameof(Margin)); }
        }

        public Thickness DecreasedMargin { get; }
        public Thickness IncreasedMargin { get; }
        
        public double DecreasedDistance { get; }
        public double IncreasedDistance { get; }
        
        public double DecreasedWidth { get; }
        public double IncreasedWidth { get; }

        public System.Windows.Media.Brush Background
        {
            get => field;
            set { field = value; OnPropertyChanged(nameof(Background)); }
        }
        public ICommand ClickCommand { get; set; }
        public ICommand EnterCommand { get; set; }
        public ICommand ExitCommand { get; set; }
        public event PropertyChangedEventHandler? PropertyChanged;
        private CancellationTokenSource? _animationToken;
        public OptionButton(System.Windows.Media.Brush background, Thickness decreasedMargin, Thickness increasedMargin, double decreasedDistance, double increasedDistance, double decreasedWidth, double increasedWidth)
        {
            Distance = decreasedDistance;
            Margin = decreasedMargin;
            Width = decreasedWidth;
            Background = background;
            DecreasedMargin = decreasedMargin;
            IncreasedMargin = increasedMargin;
            IncreasedDistance = increasedDistance;
            DecreasedWidth = decreasedWidth;
            IncreasedWidth = increasedWidth;
            DecreasedDistance = decreasedDistance;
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
                var currentTime = 0f;
                var startWidth = Width;
                var startDistance = Distance;
                var startMargin = Margin;
                while (currentTime < 1)
                {
                    currentTime += 5 / 100f;

                    Width = CommonExtensions.Lerp(startWidth, IncreasedWidth, currentTime);
                    Distance = CommonExtensions.Lerp(startDistance, IncreasedDistance, currentTime);
                    Margin = CommonExtensions.Lerp(startMargin, IncreasedMargin, currentTime);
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
                var currentTime = 0f;
                var startWidth = Width;
                var startDistance = Distance;
                var startMargin = Margin;
                while (currentTime < 1)
                {
                    currentTime += 5 / 100f;

                    Width = CommonExtensions.Lerp(startWidth, DecreasedWidth, currentTime);
                    Distance = CommonExtensions.Lerp(startDistance, DecreasedDistance, currentTime);
                    Margin = CommonExtensions.Lerp(startMargin, DecreasedMargin, currentTime);
                    await Task.Delay(1, token);
                }
            }
            catch (OperationCanceledException) { }
        }
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}