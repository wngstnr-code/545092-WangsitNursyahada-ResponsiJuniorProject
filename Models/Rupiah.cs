using System.Globalization;

namespace ResponsiJunpro.Models;

public static class Rupiah
{
    public static readonly CultureInfo Culture = new("id-ID");

    public static string Format(long nilai) => "Rp " + nilai.ToString("N0", Culture);
}
