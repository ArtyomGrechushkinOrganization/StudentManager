using Contracts.LessonControllers.Requests;
using Contracts.LessonControllers.Responses;
using Database.Enums;
using System.Buffers.Text;
using System.Net.Http;
using System.Net.Http.Json;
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

        private async Task ChangeStatus()
        {

            var httpClient = new HttpClient();

            var dto = new UpdateLessonRequest() { Id = Guid.Parse("01a28da4-0790-7f4f-847f-3903e106b69a") , Status = ELessonStatus.PaymentCompleted};
            var response = await httpClient.PutAsJsonAsync($"http://localhost:5000/api/Lesson", dto);

            if (response.IsSuccessStatusCode)
            {
                var updatedLesson = await response.Content.ReadFromJsonAsync<UpdateLessonResponse>();
                // updatedLesson — твоя модель
            }
            else
            {
                // можно прочитать текст ошибки
                var errorText = await response.Content.ReadAsStringAsync();
            }
        }
    }
}