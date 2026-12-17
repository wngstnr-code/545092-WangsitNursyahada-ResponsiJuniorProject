using Avalonia.Controls;
using Avalonia.Interactivity;
using ResponsiJunpro.Data;
using ResponsiJunpro.Models;

namespace ResponsiJunpro;

public partial class MainWindow : Window
{
    private readonly DeveloperRepository _developerRepo = new(DatabaseConfig.ConnectionString);
    private readonly ProyekRepository _proyekRepo = new(DatabaseConfig.ConnectionString);

    private List<Proyek> _proyekList = new();
    private Developer? _selected;

    public MainWindow()
    {
        InitializeComponent();

        CmbStatus.ItemsSource = new[] { Developer.FULLTIME, Developer.FREELANCE };

        BtnInsert.Click += BtnInsert_Click;
        BtnUpdate.Click += BtnUpdate_Click;
        BtnDelete.Click += BtnDelete_Click;
        BtnClear.Click += (_, _) => ClearForm();
        DgDeveloper.SelectionChanged += DgDeveloper_SelectionChanged;

        TxtFitur.TextChanged += (_, _) => UpdatePreviewGaji();
        TxtBug.TextChanged += (_, _) => UpdatePreviewGaji();
        CmbStatus.SelectionChanged += (_, _) => UpdatePreviewGaji();

        Opened += async (_, _) => await LoadAllAsync();
    }

    private async Task LoadAllAsync()
    {
        try
        {
            _proyekList = await _proyekRepo.GetAllAsync();
            CmbProyek.ItemsSource = _proyekList;
            await LoadDevelopersAsync();
        }
        catch (Exception ex)
        {
            SetStatus($"Gagal terhubung ke database: {ex.Message}");
            await Dialog.ShowAsync(this, "Error", $"Gagal terhubung ke database.\n\n{ex.Message}");
        }
    }

    private async Task LoadDevelopersAsync()
    {
        var developers = await _developerRepo.GetAllAsync();
        DgDeveloper.ItemsSource = developers;
        SetStatus($"Terhubung ke PostgreSQL - {developers.Count} developer, {_proyekList.Count} proyek.");
    }

    private async void BtnInsert_Click(object? sender, RoutedEventArgs e)
    {
        var dev = BuildDeveloperFromForm();
        if (dev is null) return;

        try
        {
            if (!await CekBudgetAsync(dev)) return;
            int newId = await _developerRepo.InsertAsync(dev);
            await LoadDevelopersAsync();
            ClearForm();
            await Dialog.ShowAsync(this, "Sukses", $"Data berhasil ditambahkan (ID {newId}).\n{dev.GetInfo()}");
        }
        catch (Exception ex)
        {
            await Dialog.ShowAsync(this, "Error", $"Gagal menambah data:\n{ex.Message}");
        }
    }

    private async void BtnUpdate_Click(object? sender, RoutedEventArgs e)
    {
        if (_selected is null)
        {
            await Dialog.ShowAsync(this, "Peringatan", "Pilih data developer di tabel terlebih dahulu.");
            return;
        }

        var dev = BuildDeveloperFromForm();
        if (dev is null) return;
        dev.IdDev = _selected.IdDev;

        try
        {
            if (!await CekBudgetAsync(dev)) return;
            bool ok = await _developerRepo.UpdateAsync(dev);
            await LoadDevelopersAsync();
            ClearForm();
            await Dialog.ShowAsync(this, ok ? "Sukses" : "Gagal",
                ok ? $"Data berhasil diupdate.\n{dev.GetInfo()}" : "Data tidak ditemukan.");
        }
        catch (Exception ex)
        {
            await Dialog.ShowAsync(this, "Error", $"Gagal mengupdate data:\n{ex.Message}");
        }
    }

    private async void BtnDelete_Click(object? sender, RoutedEventArgs e)
    {
        if (_selected is null)
        {
            await Dialog.ShowAsync(this, "Peringatan", "Pilih data developer di tabel terlebih dahulu.");
            return;
        }

        bool yakin = await Dialog.ShowAsync(this, "Konfirmasi",
            $"Yakin ingin menghapus developer \"{_selected.NamaDev}\"?", confirm: true);
        if (!yakin) return;

        try
        {
            bool ok = await _developerRepo.DeleteAsync(_selected.IdDev);
            await LoadDevelopersAsync();
            ClearForm();
            await Dialog.ShowAsync(this, ok ? "Sukses" : "Gagal",
                ok ? "Data berhasil dihapus." : "Data tidak ditemukan.");
        }
        catch (Exception ex)
        {
            await Dialog.ShowAsync(this, "Error", $"Gagal menghapus data:\n{ex.Message}");
        }
    }

    private void DgDeveloper_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _selected = DgDeveloper.SelectedItem as Developer;
        if (_selected is null) return;

        TxtNama.Text = _selected.NamaDev;
        CmbStatus.SelectedItem = _selected.StatusKontrak;
        CmbProyek.SelectedItem = _proyekList.FirstOrDefault(p => p.IdProyek == _selected.IdProyek);
        TxtFitur.Text = _selected.FiturSelesai.ToString();
        TxtBug.Text = _selected.JumlahBug.ToString();
        SetStatus($"Dipilih: {_selected.GetInfo()}");
    }

    // Total gaji semua developer di proyek (setelah insert/update) tidak boleh melebihi budget proyek.
    private async Task<bool> CekBudgetAsync(Developer dev)
    {
        var proyek = _proyekList.First(p => p.IdProyek == dev.IdProyek);

        var developers = await _developerRepo.GetAllAsync();
        developers.RemoveAll(d => d.IdDev == dev.IdDev && dev.IdDev != 0);
        developers.Add(dev);

        long totalGaji = proyek.HitungTotalGaji(developers);
        if (totalGaji <= proyek.Budget) return true;

        long gajiLain = totalGaji - dev.HitungGaji();
        await Dialog.ShowAsync(this, "Melebihi Budget",
            $"Proyek \"{proyek.NamaProyek}\" akan underbudget.\n\n" +
            $"Budget proyek        : {proyek.BudgetText}\n" +
            $"Gaji developer lain  : {Rupiah.Format(gajiLain)}\n" +
            $"Gaji developer ini   : {dev.GajiText}\n" +
            $"Total                : {Rupiah.Format(totalGaji)}\n\n" +
            $"Sisa budget hanya {Rupiah.Format(Math.Max(0, proyek.Budget - gajiLain))}.");
        return false;
    }

    private Developer? BuildDeveloperFromForm()
    {
        string? error = null;
        if (string.IsNullOrWhiteSpace(TxtNama.Text)) error = "Nama developer wajib diisi.";
        else if (CmbStatus.SelectedItem is not string) error = "Pilih status kontrak.";
        else if (CmbProyek.SelectedItem is not Proyek) error = "Pilih proyek.";
        else if (!int.TryParse(TxtFitur.Text, out int f) || f < 0) error = "Fitur selesai harus angka >= 0.";
        else if (!int.TryParse(TxtBug.Text, out int b) || b < 0) error = "Jumlah bug harus angka >= 0.";

        if (error is not null)
        {
            _ = Dialog.ShowAsync(this, "Validasi", error);
            return null;
        }

        var dev = Developer.Create((string)CmbStatus.SelectedItem!);
        dev.NamaDev = TxtNama.Text!;
        dev.IdProyek = ((Proyek)CmbProyek.SelectedItem!).IdProyek;
        dev.FiturSelesai = int.Parse(TxtFitur.Text!);
        dev.JumlahBug = int.Parse(TxtBug.Text!);
        return dev;
    }

    private void UpdatePreviewGaji()
    {
        if (CmbStatus.SelectedItem is string status
            && int.TryParse(TxtFitur.Text, out int f) && f >= 0
            && int.TryParse(TxtBug.Text, out int b) && b >= 0)
        {
            var dev = Developer.Create(status);
            dev.FiturSelesai = f;
            dev.JumlahBug = b;
            TxtPreviewGaji.Text = $"Skor: {dev.SkorText}  |  Total gaji ({status}): {dev.GajiText}";
        }
        else
        {
            TxtPreviewGaji.Text = "Skor: -  |  Total gaji: -";
        }
    }

    private void ClearForm()
    {
        _selected = null;
        DgDeveloper.SelectedItem = null;
        TxtNama.Text = string.Empty;
        CmbStatus.SelectedItem = null;
        CmbProyek.SelectedItem = null;
        TxtFitur.Text = string.Empty;
        TxtBug.Text = string.Empty;
    }

    private void SetStatus(string text) => TxtStatus.Text = text;
}
