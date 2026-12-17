using Npgsql;
using NpgsqlTypes;
using ResponsiJunpro.Models;

namespace ResponsiJunpro.Data;

public class DeveloperRepository : IRepository<Developer>
{
    private readonly string _connectionString;

    public DeveloperRepository(string connectionString) => _connectionString = connectionString;

    public async Task<List<Developer>> GetAllAsync()
    {
        var list = new List<Developer>();
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT * FROM dev_select()", conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            Developer dev = Developer.Create(reader.GetString(2));
            dev.IdDev = reader.GetInt32(0);
            dev.NamaDev = reader.GetString(1);
            dev.FiturSelesai = reader.GetInt32(3);
            dev.JumlahBug = reader.GetInt32(4);
            dev.IdProyek = reader.IsDBNull(5) ? null : reader.GetInt32(5);
            dev.NamaProyek = reader.IsDBNull(6) ? "-" : reader.GetString(6);
            list.Add(dev);
        }
        return list;
    }

    public async Task<int> InsertAsync(Developer dev)
    {
        if (!dev.Validate()) throw new InvalidOperationException("Data developer tidak valid.");

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "SELECT dev_insert(@nama, @status, @fitur, @bug, @proyek)", conn);
        AddDeveloperParameters(cmd, dev);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<bool> UpdateAsync(Developer dev)
    {
        if (!dev.Validate()) throw new InvalidOperationException("Data developer tidak valid.");

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "SELECT dev_update(@id, @nama, @status, @fitur, @bug, @proyek)", conn);
        cmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = dev.IdDev });
        AddDeveloperParameters(cmd, dev);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT dev_delete(@id)", conn);
        cmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = id });
        return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
    }

    private static void AddDeveloperParameters(NpgsqlCommand cmd, Developer dev)
    {
        cmd.Parameters.Add(new NpgsqlParameter("nama", NpgsqlDbType.Text) { Value = dev.NamaDev });
        cmd.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Text) { Value = dev.StatusKontrak });
        cmd.Parameters.Add(new NpgsqlParameter("fitur", NpgsqlDbType.Integer) { Value = dev.FiturSelesai });
        cmd.Parameters.Add(new NpgsqlParameter("bug", NpgsqlDbType.Integer) { Value = dev.JumlahBug });
        cmd.Parameters.Add(new NpgsqlParameter("proyek", NpgsqlDbType.Integer)
        {
            Value = dev.IdProyek.HasValue ? dev.IdProyek.Value : DBNull.Value
        });
    }
}