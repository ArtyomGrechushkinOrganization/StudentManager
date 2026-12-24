using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Client.Controls.Menu;

public class UserMenuButton : INotifyPropertyChanged
{
    public string Name { get; set; }
    public bool IsTemporary { get; set; }
    public int Id { get; set; }
    public List<string> Description { get; set; } = new List<string>();
    
    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}