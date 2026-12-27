using Contracts.DayResults;
using Contracts.LessonControllers.Requests;
using Contracts.LessonControllers.Responses;
using Database.Enums;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace Client
{
    public partial class DayResultView : Window
    {
        private const double MarginRight = 20;
        private const double MarginBottom = 20;
        public readonly DayResultViewModel mvm;
        public DayResultView(DayResultViewModel dayResultViewModel)
        {
            mvm = dayResultViewModel;
            InitializeComponent();

            WindowStartupLocation = WindowStartupLocation.Manual;
            DataContext = mvm;
            mvm.OnClose += Close;

            SizeChanged += (_, __) => PositionWindow();
        }
        private void PositionWindow()
        {
            var workArea = SystemParameters.WorkArea;

            Left = workArea.Right - ActualWidth - MarginRight;
            Top = workArea.Bottom - ActualHeight - MarginBottom;
        }
    }
}