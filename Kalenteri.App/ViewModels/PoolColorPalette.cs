using System.Windows.Media;

namespace Kalenteri.App.ViewModels;

public static class PoolColorPalette
{
    private static readonly IReadOnlyDictionary<string, Brush> Colors = new Dictionary<string, Brush>(StringComparer.Ordinal)
        {
            // Linnanmaa
            ["linnanmaa-kunto"] = CreateBrush("#F27B73"),
            ["linnanmaa-lasten"] = CreateBrush("#F5A958"),
            ["linnanmaa-monitoimi"] = CreateBrush("#F4D965"),
            ["linnanmaa-opetus"] = CreateBrush("#D169A1"),

            // Raatti
            ["raatti-ka-rata"] = CreateBrush("#9A6ECD"),
            ["raatti-lasten"] = CreateBrush("#5EC8CA"),
            ["raatti-opetus"] = CreateBrush("#E99CC2"),
            ["raatti-syva"] = CreateBrush("#B38168"),

            // Jatuli
            ["jatuli-monitoimi"] = CreateBrush("#B6DE9C"),
            ["jatuli-opetus"] = CreateBrush("#DAB3EB"),
            ["jatuli-paa"] = CreateBrush("#E4B3AE")
        };

    public static Brush GetColor(string poolId)
    {
        return Colors[poolId];
    }

    private static Brush CreateBrush(string color)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));

        brush.Freeze();
        return brush;
    }
}