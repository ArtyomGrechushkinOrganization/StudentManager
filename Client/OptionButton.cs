using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using Client.Extensions;
using Database.Enums;

namespace Client
{
    public class OptionButton : INotifyPropertyChanged
    {
        public bool IsPressed { get; set; }
        public ELessonStatus Status { get; set; }
        public string LoadingVisible => IsLocked ? "Visible" : "Collapsed";
        public string IconVisible => IsLocked ? "Collapsed" : "Visible";
        public bool IsLocked
        {
            get => field;
            set
            {
                if (field == value) return;
                field = value;
                OnPropertyChanged(nameof(IsLocked));
                OnPropertyChanged(nameof(LoadingVisible));
                OnPropertyChanged(nameof(IconVisible));
            }
        }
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
        public OptionButton(System.Windows.Media.Brush background, Thickness decreasedMargin, Thickness increasedMargin, double decreasedDistance, double increasedDistance, double decreasedWidth, double increasedWidth, ELessonStatus status)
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
            Status = status;
            EnterCommand = new RelayCommand(_ => IncreaseButton());
            ExitCommand = new RelayCommand(_ => DecreaseButton());
        }
        private async Task AnimateTo(double targetWidth, double targetDistance, Thickness targetMargin)
        {
            _animationToken?.Cancel();
            _animationToken = new CancellationTokenSource();
            var token = _animationToken.Token;

            var startWidth = Width;
            var startDistance = Distance;
            var startMargin = Margin;

            var durationMs = 300;
            var sw = Stopwatch.StartNew();
            try
            {
                while (true)
                {
                    token.ThrowIfCancellationRequested();
                    var t = (float)Math.Min(sw.Elapsed.TotalMilliseconds / durationMs, 1.0);

                    Width = CommonExtensions.Lerp(startWidth, targetWidth, t);
                    Distance = CommonExtensions.Lerp(startDistance, targetDistance, t);
                    Margin = CommonExtensions.Lerp(startMargin, targetMargin, t);

                    if (t >= 1f) break;

                    await Task.Delay(16, token);
                }
            }
            catch (OperationCanceledException) { }
        }

        private Task IncreaseButton() => AnimateTo(IncreasedWidth, IncreasedDistance, IncreasedMargin);
        private Task DecreaseButton() => AnimateTo(DecreasedWidth, DecreasedDistance, DecreasedMargin);
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}