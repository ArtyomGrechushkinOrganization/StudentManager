using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Client
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        MainViewModel mvm = new MainViewModel();
        public MainWindow()
        {
            InitializeComponent();
            WindowStartupLocation = WindowStartupLocation.Manual; // ВАЖНО
            Loaded += MainWindow_Loaded;
            DataContext = mvm;
            mvm.OnClose += this.Close;
        }
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var helper = new WindowInteropHelper(this);
            var screen = Screen.FromHandle(helper.Handle);
            var dpi = VisualTreeHelper.GetDpi(this);

            // Рабочая область в физических пикселях → в WPF-единицы
            var workArea = screen.WorkingArea;

            Left = workArea.Right / dpi.DpiScaleX - Width - 400;
            Top = workArea.Bottom / dpi.DpiScaleY - Height - 400;
        }
    }
}