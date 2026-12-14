using System.Collections.ObjectModel;
using System.Windows;

namespace Client;

public partial class MainMenu : Window
{
    public ObservableCollection<object> CollectionCheck { get; set; }
    
    public MainMenu()
    {
        InitializeComponent();
        CollectionCheck = new ObservableCollection<object> { new object(), new object()};
        DataContext = this;
    }
}