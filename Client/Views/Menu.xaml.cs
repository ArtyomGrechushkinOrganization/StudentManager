using Client.Controls.Menu;
using Contracts.DayResults;
using Contracts.MainMenu;
using Microsoft.AspNetCore.SignalR.Client;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Client.Views;

public partial class Menu : Window, INotifyPropertyChanged
{
    public ObservableCollection<UserNavigationBarButton> CollectionCheck { get; set; }
    public ICommand StudentsCommand { get; set; }
    public ICommand AnalyticsCommand { get; set; }
    public ICommand TaxesCommand { get; set; }
    DayResultViewModel DRVDataContext;
    public object CurrentView
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged();
        }
    }

    public Menu()
    {
        InitializeComponent();
        StudentsCommand = new RelayCommand(_ => CurrentView = new StudentsView());
        AnalyticsCommand = new RelayCommand(_ => CurrentView = new AnalyticsView());
        TaxesCommand = new RelayCommand(_ => CurrentView = new TaxesView());
        _ = InitializeSignalRAsync();

        CollectionCheck = new ObservableCollection<UserNavigationBarButton>
        {
            new UserNavigationBarButton
            {
                Id = 0,
                Name = "User",
                CloseCommand = new RelayCommand(id => CloseTab((int)id)),
                OpenCommand = new RelayCommand(id => OpenTab((int)id))
            },
            new UserNavigationBarButton()
            {
                Id = 2,
                Name = "Artyom",
                CloseCommand = new RelayCommand(id => CloseTab((int)id)),
                OpenCommand = new RelayCommand(id => OpenTab((int)id))
            },
        };
        DataContext = this;
    }

    private void OpenDayResults(DayResultMessage drm)
    {
        if (DRVDataContext == null) 
        {
            DRVDataContext = new DayResultViewModel();
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                var child = new DayResultView()
                {
                    Owner = this,
                    DataContext = DRVDataContext
                };
                //child.DataContext.
                //tempDataContext.OnSubmitData += (str1, str2, dat) =>
                //{
                //    vm.AddTask(str1, str2, dat);
                //    child.Close();
                //};
                //tempDataContext.OnCancel += () =>
                //{
                //    child.Close();
                //};                
                child.Show();                
            });            
        }
        DRVDataContext.HandleDayResult(drm);
    }
    private async Task InitializeSignalRAsync()
    {
        var connection = new HubConnectionBuilder().WithUrl("http://localhost:5000/LessonHub").Build(); // адрес Hub, настроенный на сервере
                                                                                                        // Зарегистрируйте метод, который будет вызываться сервером (имя метода должно совпадать с именем в SendAsync на сервере)
        connection.On<DayResultMessage>("DayResultJob", OpenDayResults);
        await connection.StartAsync();
        // Отправка сообщения на сервер (если нужно)
        // await connection.SendAsync("SendMessage", "ClientUser", "Hello");
    }

    public void CloseTab(int id)
    {
        var item = CollectionCheck.FirstOrDefault(b => b.Id == id);

        if (item != null)
        {
            CollectionCheck.Remove(item);
        }
    }

    public void OpenTab(int id)
    {
        Console.WriteLine("Открывается вкладка пользователя " + id);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}