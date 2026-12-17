namespace ResponsiJunpro.Models;

public class Proyek : BaseEntity
{
    private int _idProyek;
    private string _namaProyek = string.Empty;
    private string _client = string.Empty;
    private long _budget;

    public int IdProyek
    {
        get => _idProyek;
        set => _idProyek = value;
    }

    public string NamaProyek
    {
        get => _namaProyek;
        set => _namaProyek = value?.Trim() ?? string.Empty;
    }

    public string Client
    {
        get => _client;
        set => _client = value?.Trim() ?? string.Empty;
    }

    public long Budget
    {
        get => _budget;
        set
        {
            if (value < 0) throw new ArgumentException("Budget tidak boleh negatif.");
            _budget = value;
        }
    }

    public override bool Validate() =>
        !string.IsNullOrWhiteSpace(NamaProyek) && !string.IsNullOrWhiteSpace(Client);

    public string BudgetText => Rupiah.Format(Budget);

    // Total gaji semua developer di proyek ini (dihitung, tidak disimpan).
    public long HitungTotalGaji(IEnumerable<Developer> developers) =>
        developers.Where(d => d.IdProyek == IdProyek).Sum(d => d.HitungGaji());

    public override string GetInfo() => $"{NamaProyek} ({Client}) - Budget {BudgetText}";

    public override string ToString() => $"{NamaProyek} (Budget {BudgetText})";
}

