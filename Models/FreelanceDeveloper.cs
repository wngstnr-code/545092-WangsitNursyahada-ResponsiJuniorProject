namespace ResponsiJunpro.Models;

public class FreelanceDeveloper : Developer
{
    private const long TARIF_TINGGI = 500_000;
    private const long TARIF_SEDANG = 400_000;
    private const long TARIF_RENDAH = 250_000;

    public override string StatusKontrak => FREELANCE;

    // Freelance tidak memiliki gaji pokok.
    public override long GajiPokok => 0;

    // ===== POLYMORPHISM =====
    // skor = 100 x (1 - (2 x bug) / (3 x fitur)), bernilai 0 bila hasilnya negatif
    public override double HitungSkor()
    {
        PastikanDataKinerjaValid();

        // Error handling: fitur = 0 membuat pembagian dengan nol, skor dianggap 0.
        if (FiturSelesai == 0) return 0;

        double skor = 100.0 * (1 - (2.0 * JumlahBug) / (3.0 * FiturSelesai));
        return Math.Max(0, skor);
    }

    // total gaji = tarif per fitur (ditentukan skor) x jumlah fitur
    public override long HitungGaji()
    {
        double skor = HitungSkor();
        long tarif = skor >= 80 ? TARIF_TINGGI
                   : skor >= 50 ? TARIF_SEDANG
                   : TARIF_RENDAH;
        return GajiPokok + tarif * FiturSelesai;
    }
}
