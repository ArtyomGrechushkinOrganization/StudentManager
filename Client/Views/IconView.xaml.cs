using System.Windows;
using System.Windows.Media;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using UserControl = System.Windows.Controls.UserControl;

namespace Client.Views;

public partial class IconView : UserControl
{
    public IconView() => InitializeComponent();

    public Brush CircleBrush
    {
        get => (Brush)GetValue(CircleBrushProperty);
        set => SetValue(CircleBrushProperty, value);
    }
    public static readonly DependencyProperty CircleBrushProperty =
        DependencyProperty.Register(nameof(CircleBrush), typeof(Brush), typeof(IconView),
            new PropertyMetadata(Brushes.Blue));

    public ImageSource Source
    {
        get => (ImageSource)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }
    public static readonly DependencyProperty SourceProperty =
        DependencyProperty.Register(nameof(Source), typeof(ImageSource), typeof(IconView));
}