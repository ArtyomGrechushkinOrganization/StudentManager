using Contracts.DayResults;
using Microsoft.AspNetCore.SignalR.Client;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Client
{
    public partial class DayResultView : Window
    {
        private const double MarginRight = 20;
        private const double MarginBottom = 20;
        private readonly MainViewModel mvm = new MainViewModel();
        public DayResultView()
        {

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