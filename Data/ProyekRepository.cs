using Npgsql;
using ResponsiJunpro.Models;

namespace ResponsiJunpro.Data;

// Proyek bersifat tetap (fixed), jadi repository ini hanya membaca data.
public class ProyekRepository : IReadRepository<Proyek>
{
    private readonly string _connectionString;

    public ProyekRepository(string connectionString) => _connectionString = connectionString;

    public async Task<List<Proyek>> GetAllAsync()
    {
        var list = new List<Proyek>();
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT * FROM proyek_select()", conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Proyek
            {
                IdProyek = reader.GetInt32(0),
                NamaProyek = reader.GetString(1),
                Client = reader.GetString(2),
                Budget = reader.GetInt64(3)
            });
        }
        return list;
    }
}
