namespace ResponsiJunpro.Models;

public class FulltimeDeveloper : Developer
{
    private const long GAJI_POKOK = 5_000_000;
    private const long BONUS_PER_SKOR = 20_000;

    public override string StatusKontrak => FULLTIME;

    public override long GajiPokok => GAJI_POKOK;

    // ===== POLYMORPHISM =====
    // skor = 10 x fitur - 5 x bug, bernilai 0 bila hasilnya negatif
    public override double HitungSkor()
    {
        PastikanDataKinerjaValid();
        double skor = 10.0 * FiturSelesai - 5.0 * JumlahBug;
        return Math.Max(0, skor);
    }

    // total gaji = gaji pokok + skor x 20.000
    public override long HitungGaji() =>
        GajiPokok + (long)Math.Round(HitungSkor() * BONUS_PER_SKOR);
}
