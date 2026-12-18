using System.Windows;

namespace Client.Extensions;

public class CommonExtensions
{
    public static double Lerp(double a, double b, float t)
    {
        t = Math.Clamp(t, 0, 1);
        return a + (b - a) * t;
    }

    public static Thickness Lerp(Thickness a, Thickness b, float t)
    {
        t = Math.Clamp(t, 0, 1);
        return new Thickness(
            a.Left   + (b.Left   - a.Left)   * t,
            a.Top    + (b.Top    - a.Top)    * t,
            a.Right  + (b.Right  - a.Right)  * t,
            a.Bottom + (b.Bottom - a.Bottom) * t);
    }
}