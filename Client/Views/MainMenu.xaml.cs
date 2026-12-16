using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace Client;

public partial class MainMenu : Window, INotifyPropertyChanged
{
    public ObservableCollection<object> CollectionCheck { get; set; }
    public ICommand StudentsCommand { get; set; }
    public ICommand AnalyticsCommand{ get; set; }
    public ICommand TaxesCommand { get; set; }
    public object CurrentView
    {
        get => field;
        set { field = value; OnPropertyChanged(); }
    }

    
    public MainMenu()
    {
        InitializeComponent();
        StudentsCommand  = new RelayCommand(_ => CurrentView = new StudentsView());
        AnalyticsCommand = new RelayCommand(_ => CurrentView = new AnalyticsView());
        TaxesCommand     = new RelayCommand(_ => CurrentView = new TaxesView());
        
        CollectionCheck = new ObservableCollection<object> { new object(), new object()};
        DataContext = this;
    }

    private void StudentsMethod()
    {
        
    }

    private void AnalyticsMethod()
    {
        
    }

    private void TaxesMethod()
    {
        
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