using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using Client.Controls.Menu;
using Contracts.MainMenu;
using UserControl = System.Windows.Controls.UserControl;

namespace Client.Views;

public partial class StudentsView : UserControl, INotifyPropertyChanged
{
    public ObservableCollection<UserMenuButton> Users
    {
        get => field;
        set { field = value; OnPropertyChanged(nameof(Users)); }
    }

    public StudentsView()
    {
        InitializeComponent();

        DataContext = this;
        _ = LoadStudentsAsync();
    }

    private async Task LoadStudentsAsync()
    {
        try
        {
            using var httpClient = new HttpClient();
            var response = await httpClient.GetFromJsonAsync<GetStudentsForMainMenuResponse>(
                "http://localhost:5298/api/Students/GetStudentsForMainMenu");

            if (response != null)
            {
                Users = new ObservableCollection<UserMenuButton>(response.Students.Select(s => new UserMenuButton
                {
                    Name = s.Name,
                    IsTemporary = s.IsTemporary,
                    Id = s.Id,
                    Description = s.Description
                }));
            }
            // обработать response
        }
        catch (Exception ex)
        {
            // логирование / показать ошибку пользователю
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}