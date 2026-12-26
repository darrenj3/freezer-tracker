using Microsoft.Data.Sqlite;

namespace FreezerTracker.Data;

public sealed class FreezerDb
{
    private readonly string _connectionString;

    public string DatabasePath { get; }

    public FreezerDb(IConfiguration configuration)
    {
        var configuredPath = configuration["Database:Path"];
        if (string.IsNullOrWhiteSpace(configuredPath))
        {
            configuredPath = "freezer.db";
        }

        DatabasePath = Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.GetFullPath(configuredPath, AppContext.BaseDirectory);

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath
        }.ToString();
    }

    public SqliteConnection CreateConnection() => new(_connectionString);

    public void Initialize()
    {
        var directory = Path.GetDirectoryName(DatabasePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var connection = CreateConnection();
        connection.Open();

        using (var pragmaCommand = connection.CreateCommand())
        {
            pragmaCommand.CommandText = "PRAGMA journal_mode = WAL;";
            pragmaCommand.ExecuteNonQuery();
        }

        using (var tableCommand = connection.CreateCommand())
        {
            tableCommand.CommandText = """
                CREATE TABLE IF NOT EXISTS items (
                    id TEXT PRIMARY KEY,
                    name TEXT NOT NULL,
                    state INTEGER NOT NULL DEFAULT 1 CHECK (state > 0)
                );
                """;
            tableCommand.ExecuteNonQuery();
        }
    }
}
