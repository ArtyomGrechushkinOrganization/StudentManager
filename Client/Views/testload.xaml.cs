using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using UserControl = System.Windows.Controls.UserControl;

namespace Client.Views
{
    public partial class testload : UserControl
    {
        private const int DotCount = 8;
        private const double DotSize = 10;
        private const double Radius = 25; // (Canvas 60 - DotSize 10) / 2
        private readonly Ellipse[] _dots = new Ellipse[DotCount];
        private readonly DispatcherTimer _timer;
        private int _step = 0;
        public testload()
        {
            InitializeComponent();
            BuildSpinner();

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(100) // скорость шага (8 * 100мс = 0.8с на круг)
            };
            _timer.Tick += OnTimerTick;

            Loaded += (s, e) => _timer.Start();
            Unloaded += (s, e) => _timer.Stop();
        }
        private void BuildSpinner()
        {
            SpinnerCanvas.Children.Clear();
            double center = SpinnerCanvas.Width / 2.0;
            System.Windows.Media.Brush dotColor = System.Windows.Media.Brushes.White; // один цвет для всех точек

            for (int i = 0; i < DotCount; i++)
            {
                // Начинаем с верха (-90°) и идём по часовой стрелке
                double angle = (2 * Math.PI * i / DotCount) - (Math.PI / 2);

                double x = center + Radius * Math.Cos(angle) - (DotSize / 2.0);
                double y = center + Radius * Math.Sin(angle) - (DotSize / 2.0);

                var dot = new Ellipse
                {
                    Width = DotSize,
                    Height = DotSize,
                    Fill = dotColor
                };

                Canvas.SetLeft(dot, x);
                Canvas.SetTop(dot, y);

                _dots[i] = dot;
                SpinnerCanvas.Children.Add(dot);
            }
            UpdateOpacities();
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            _step = (_step + 1) % DotCount;
            UpdateOpacities();
        }

        private void UpdateOpacities()
        {
            for (int i = 0; i < DotCount; i++)
            {
                // Позиция точки относительно текущего "хвоста" (0..7)
                int pos = (i - _step + DotCount) % DotCount;

                // pos = 0 -> 0.0 (полностью невидима)
                // pos = 7 -> 1.0 (максимально видима / непрозрачна)
                _dots[i].Opacity = (double)pos / (DotCount - 1);
            }
        }
    }
}