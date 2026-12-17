namespace ResponsiJunpro.Data;

public static class DatabaseConfig
{
    private const string DefaultConnection =
        "Host=localhost;Port=5432;Database=responsi_junpro;Username=postgres;Password=postgres";

    public static string ConnectionString =>
        Environment.GetEnvironmentVariable("RESPONSI_DB") is { Length: > 0 } fromEnv
            ? fromEnv
            : DefaultConnection;
}
