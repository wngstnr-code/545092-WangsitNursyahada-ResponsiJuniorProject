# Responsi Junior Project – Developer Team Performance Tracker

| | |
|---|---|
| **Nama** | Wangsit Nursyahada |
| **NIM** | 24/545092/TK/60594 |

Aplikasi desktop CRUD untuk mencatat kinerja developer pada setiap proyek dan menghitung gaji berdasarkan status kontrak. Dibuat dengan **C# .NET + Avalonia UI** dan database **PostgreSQL**.

## Fitur

- **Create, Read, Update, Delete** data developer, semua lewat function PostgreSQL
- Pilih proyek dari tabel master `proyek` (relasi foreign key)
- Skor performa dan total gaji dihitung otomatis oleh aplikasi saat data ditampilkan (tidak disimpan di database):

  | | Fulltime | Freelance |
  |---|---|---|
  | Gaji pokok | 5.000.000 | 0 |
  | Skor (min. 0) | 10 × fitur − 5 × bug | 100 × (1 − 2 × bug / (3 × fitur)); fitur = 0 → skor 0 |
  | Total gaji | gaji pokok + skor × 20.000 | skor ≥ 80: 500.000 × fitur; 50–79: 400.000 × fitur; < 50: 250.000 × fitur |

- Validasi budget: INSERT/UPDATE ditolak bila total gaji developer di satu proyek melebihi budget proyek
- Skor dan estimasi gaji tampil langsung saat data diisi

## Teknologi

- .NET 10
- Avalonia UI 11.3 (cross-platform: Windows, macOS, Linux)
- PostgreSQL + Npgsql

## Struktur Project

```
ResponsiJunpro/
├── Models/
│   ├── BaseEntity.cs           abstract class
│   ├── Developer.cs            abstract class, enkapsulasi
│   ├── FulltimeDeveloper.cs    turunan Developer
│   ├── FreelanceDeveloper.cs   turunan Developer
│   ├── Proyek.cs               budget & total gaji proyek
│   └── Rupiah.cs               format mata uang
├── Data/
│   ├── IRepository.cs          interface baca & CRUD
│   ├── DeveloperRepository.cs  CRUD via function PostgreSQL
│   ├── ProyekRepository.cs     baca proyek via function PostgreSQL
│   └── DatabaseConfig.cs       connection string
├── MainWindow.axaml(.cs)       tampilan dan event tombol
├── Dialog.cs                   dialog pesan / konfirmasi
├── database.sql                tabel, data awal, function
└── run.command                 skrip setup DB + run (macOS)
```

## Database

**Tabel**
- `proyek` (id_proyek PK, nama_proyek, client, budget)
- `developer` (id_dev PK, nama_dev, status_kontrak, fitur_selesai, jumlah_bug, id_proyek FK → proyek)

**Function PostgreSQL**

| Function | Kegunaan |
|---|---|
| `dev_select()` | Menampilkan semua developer beserta nama proyek |
| `dev_insert(...)` | Menambah developer, mengembalikan id baru |
| `dev_update(...)` | Mengubah data developer |
| `dev_delete(id)` | Menghapus developer |
| `proyek_select()` | Menampilkan semua proyek beserta budget |

## Konsep OOP

| Konsep | Penerapan |
|---|---|
| Enkapsulasi | Field `private` di `Developer` dan `Proyek`, diakses lewat property yang memvalidasi nilai |
| Inheritance | `FulltimeDeveloper` dan `FreelanceDeveloper` mewarisi `Developer`; `Developer` dan `Proyek` mewarisi `BaseEntity` |
| Polimorfisme | `HitungSkor()`, `HitungGaji()` dan `GajiPokok` di-override dengan rumus berbeda per status kontrak; `Validate()` dan `GetInfo()` di-override |
| Abstraksi | `BaseEntity` dan `Developer` adalah abstract class (method abstract `HitungSkor()`, `HitungGaji()`); `IReadRepository<T>` dan `IRepository<T>` adalah interface |

## Cara Menjalankan

1. Buat database dan jalankan skrip:
   ```bash
   createdb responsi_junpro
   psql -d responsi_junpro -f database.sql
   ```
   Atau lewat pgAdmin: buat database `responsi_junpro`, buka Query Tool, lalu jalankan isi `database.sql`.

2. Sesuaikan username/password PostgreSQL di `Data/DatabaseConfig.cs`.

3. Jalankan aplikasi:
   ```bash
   dotnet run
   ```

Di macOS, langkah 1–3 bisa diganti dengan menjalankan `./run.command`.


