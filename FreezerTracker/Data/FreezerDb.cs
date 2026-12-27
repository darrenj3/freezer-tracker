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
            DataSource = DatabasePath,
            ForeignKeys = true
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
            pragmaCommand.CommandText = """
                PRAGMA journal_mode = WAL;
                PRAGMA foreign_keys = ON;
                """;
            pragmaCommand.ExecuteNonQuery();
        }

        using (var tableCommand = connection.CreateCommand())
        {
            tableCommand.CommandText = """
                CREATE TABLE IF NOT EXISTS items (
                    id TEXT PRIMARY KEY,
                    name TEXT NOT NULL,
                    state INTEGER NOT NULL DEFAULT 1 CHECK (state > 0),
                    quantity INTEGER NOT NULL DEFAULT 1
                );

                CREATE TABLE IF NOT EXISTS item_events (
                    event_id INTEGER PRIMARY KEY AUTOINCREMENT,
                    item_id TEXT NOT NULL REFERENCES items(id),
                    event_type INTEGER NOT NULL CHECK (event_type > 0),
                    from_state INTEGER NULL,
                    to_state INTEGER NULL,
                    note TEXT NULL,
                    occurred_at TEXT NOT NULL
                );

                CREATE INDEX IF NOT EXISTS idx_item_events_item_time
                    ON item_events (item_id, occurred_at DESC);
                """;
            tableCommand.ExecuteNonQuery();
        }

        EnsureQuantityColumn(connection);
    }

    private static void EnsureQuantityColumn(SqliteConnection connection)
    {
        var hasQuantity = false;
        using (var infoCommand = connection.CreateCommand())
        {
            infoCommand.CommandText = "PRAGMA table_info(items);";
            using var reader = infoCommand.ExecuteReader();
            while (reader.Read())
            {
                if (string.Equals(reader.GetString(1), "quantity", StringComparison.OrdinalIgnoreCase))
                {
                    hasQuantity = true;
                    break;
                }
            }
        }

        if (!hasQuantity)
        {
            using var alterCommand = connection.CreateCommand();
            alterCommand.CommandText = "ALTER TABLE items ADD COLUMN quantity INTEGER NOT NULL DEFAULT 1;";
            alterCommand.ExecuteNonQuery();
        }
    }
}
