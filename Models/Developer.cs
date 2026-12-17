namespace ResponsiJunpro.Models;

public abstract class Developer : BaseEntity
{
    public const string FULLTIME = "Fulltime";
    public const string FREELANCE = "Freelance";

    private int _idDev;
    private string _namaDev = string.Empty;
    private int _fiturSelesai;
    private int _jumlahBug;
    private int? _idProyek;

    public int IdDev
    {
        get => _idDev;
        set => _idDev = value;
    }

    public string NamaDev
    {
        get => _namaDev;
        set => _namaDev = value?.Trim() ?? string.Empty;
    }

    public int FiturSelesai
    {
        get => _fiturSelesai;
        set
        {
            if (value < 0) throw new ArgumentException("Fitur selesai tidak boleh negatif.");
            _fiturSelesai = value;
        }
    }

    public int JumlahBug
    {
        get => _jumlahBug;
        set
        {
            if (value < 0) throw new ArgumentException("Jumlah bug tidak boleh negatif.");
            _jumlahBug = value;
        }
    }

    public int? IdProyek
    {
        get => _idProyek;
        set => _idProyek = value;
    }

    public string NamaProyek { get; set; } = "-";

    public abstract string StatusKontrak { get; }

    // ===== ABSTRACTION =====
    // Developer hanya mendefinisikan "apa" yang harus dimiliki setiap jenis developer.
    // "Bagaimana" menghitungnya diserahkan ke class turunan (Fulltime / Freelance).
    public abstract long GajiPokok { get; }

    public abstract double HitungSkor();

    public abstract long HitungGaji();

    // Nilai di bawah ini dihitung langsung saat ditampilkan, TIDAK disimpan di database.
    public double Skor => HitungSkor();

    public string SkorText => Skor.ToString("0.##", Rupiah.Culture);

    public string GajiText => Rupiah.Format(HitungGaji());

    // Error handling: perhitungan hanya boleh dilakukan pada data kinerja yang valid.
    protected void PastikanDataKinerjaValid()
    {
        if (FiturSelesai < 0 || JumlahBug < 0)
            throw new InvalidOperationException(
                $"Data kinerja {NamaDev} tidak valid: fitur dan bug tidak boleh negatif.");
    }

    public override bool Validate() =>
        !string.IsNullOrWhiteSpace(NamaDev) && FiturSelesai >= 0 && JumlahBug >= 0;

    public override string GetInfo() =>
        $"{NamaDev} ({StatusKontrak}) - Skor: {SkorText}, Total Gaji: {GajiText}";

    public static Developer Create(string statusKontrak) => statusKontrak switch
    {
        FULLTIME => new FulltimeDeveloper(),
        FREELANCE => new FreelanceDeveloper(),
        _ => throw new ArgumentException($"Status kontrak tidak dikenal: {statusKontrak}")
    };
}
