using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Client.Controls.Menu;

public class UserNavigationBarButton : INotifyPropertyChanged
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ICommand CloseCommand { get; set; }
    public ICommand OpenCommand { get; set; }

    public char GetFirstLetter => Name.ToUpper()[0];

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}