using System.Globalization;
using Microsoft.Data.Sqlite;

namespace FreezerTracker.Data;

public enum MutationStatus
{
    Success,
    NotFound,
    AlreadyExists,
    InvalidState
}

public sealed record ItemMutationResult(MutationStatus Status, FreezerItem? Item = null);

public sealed record ItemEventRecord(
    long EventId,
    ItemEventType EventType,
    DateTimeOffset? OccurredAt,
    int? Quantity,
    int? Delta,
    string? Note);

public sealed class FreezerRepository
{
    private readonly FreezerDb _db;

    public FreezerRepository(FreezerDb db)
    {
        _db = db;
    }

    public IReadOnlyList<FreezerItem> GetInFreezerItems()
    {
        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, name, state, quantity, date
            FROM items
            WHERE state = $state
            ORDER BY name COLLATE NOCASE, id;
            """;
        command.Parameters.AddWithValue("$state", (int)ItemState.InFreezer);

        return ReadItems(command);
    }

    public IReadOnlyList<FreezerItem> GetAllItems()
    {
        using var connection = _db.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, name, state, quantity, date
            FROM items
            ORDER BY state ASC, name COLLATE NOCASE, id;
            """;

        return ReadItems(command);
    }

    public IReadOnlyList<ItemEventRecord> GetItemEvents(string id)
    {
        using var connection = _db.CreateConnection();
        connection.Open();

        var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var infoCommand = connection.CreateCommand())
        {
            infoCommand.CommandText = "PRAGMA table_info(item_events);";
            using var infoReader = infoCommand.ExecuteReader();
            while (infoReader.Read())
            {
                columns.Add(infoReader.GetString(1));
            }
        }

        var idColumn = columns.Contains("event_id") ? "event_id" : "id";
        var timeColumn = columns.Contains("occurred_at") ? "occurred_at" : "created_at";
        var qtyExpr = columns.Contains("quantity_after")
            ? "quantity_after"
            : columns.Contains("quantity")
                ? "quantity"
                : "NULL";
        var deltaExpr = columns.Contains("delta") ? "delta" : "NULL";
        var noteExpr = columns.Contains("note") ? "note" : "NULL";

        var events = new List<ItemEventRecord>();
        using (var command = connection.CreateCommand())
        {
            command.CommandText = $"""
                SELECT {idColumn}, event_type, {timeColumn}, {qtyExpr}, {deltaExpr}, {noteExpr}
                FROM item_events
                WHERE item_id = $id
                ORDER BY {timeColumn} DESC, {idColumn} DESC;
                """;
            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var eventId = reader.GetInt64(0);
                var eventType = (ItemEventType)reader.GetInt32(1);
                var occurredAt = reader.IsDBNull(2) ? null : ParseUtcTimestamp(reader.GetString(2));
                int? quantity = reader.IsDBNull(3) ? null : reader.GetInt32(3);
                int? delta = reader.IsDBNull(4) ? null : reader.GetInt32(4);
                var note = reader.IsDBNull(5) ? null : reader.GetString(5);

                events.Add(new ItemEventRecord(eventId, eventType, occurredAt, quantity, delta, note));
            }
        }

        // Derive quantity delta from the immediately preceding (older) event when no explicit delta column exists.
        for (var i = 0; i + 1 < events.Count; i++)
        {
            var current = events[i];
            if (current.Delta is null &&
                current.Quantity is int currQty &&
                current.EventType is ItemEventType.Updated or ItemEventType.Reused &&
                events[i + 1].Quantity is int prevQty)
            {
                events[i] = current with { Delta = currQty - prevQty };
            }
        }

        return events;
    }

    public FreezerItem? GetItem(string id)
    {
        using var connection = _db.CreateConnection();
        connection.Open();

        return GetItemCore(connection, transaction: null, id);
    }

    public ItemMutationResult AddItem(string id, string trimmedName, int quantity = 1, DateOnly? date = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);

        using var connection = _db.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        var existing = GetItemCore(connection, transaction, id);
        if (existing is not null)
        {
            return new ItemMutationResult(MutationStatus.AlreadyExists, existing);
        }

        using (var insertItem = connection.CreateCommand())
        {
            insertItem.Transaction = transaction;
            insertItem.CommandText = """
                INSERT INTO items (id, name, state, quantity, date)
                VALUES ($id, $name, $state, $quantity, $date);
                """;
            insertItem.Parameters.AddWithValue("$id", id);
            insertItem.Parameters.AddWithValue("$name", trimmedName);
            insertItem.Parameters.AddWithValue("$state", (int)ItemState.InFreezer);
            insertItem.Parameters.AddWithValue("$quantity", quantity);
            insertItem.Parameters.AddWithValue("$date", (object?)FormatStoredDate(date) ?? DBNull.Value);
            insertItem.ExecuteNonQuery();
        }

        var addNote = date.HasValue ? $"date: {FormatDisplayDate(date.Value)}" : null;

        InsertEvent(
            connection,
            transaction,
            id,
            ItemEventType.Added,
            fromState: null,
            toState: ItemState.InFreezer,
            quantity: quantity,
            note: addNote);

        transaction.Commit();

        return new ItemMutationResult(
            MutationStatus.Success,
            new FreezerItem(id, trimmedName, ItemState.InFreezer, quantity, date));
    }

    public ItemMutationResult UpdateItem(string id, string trimmedName, int quantity, DateOnly? date)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);

        using var connection = _db.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        var existing = GetItemCore(connection, transaction, id);
        if (existing is null)
        {
            return new ItemMutationResult(MutationStatus.NotFound);
        }

        if (existing.State != ItemState.InFreezer)
        {
            return new ItemMutationResult(MutationStatus.InvalidState, existing);
        }

        using (var updateItem = connection.CreateCommand())
        {
            updateItem.Transaction = transaction;
            updateItem.CommandText = """
                UPDATE items
                SET name = $name, quantity = $quantity, date = $date
                WHERE id = $id;
                """;
            updateItem.Parameters.AddWithValue("$name", trimmedName);
            updateItem.Parameters.AddWithValue("$quantity", quantity);
            updateItem.Parameters.AddWithValue("$date", (object?)FormatStoredDate(date) ?? DBNull.Value);
            updateItem.Parameters.AddWithValue("$id", id);
            updateItem.ExecuteNonQuery();
        }

        var note = BuildChangeNote(existing.Name, trimmedName, existing.Quantity, quantity, existing.Date, date);

        InsertEvent(
            connection,
            transaction,
            id,
            ItemEventType.Updated,
            fromState: ItemState.InFreezer,
            toState: ItemState.InFreezer,
            quantity: quantity,
            note: note);

        transaction.Commit();

        return new ItemMutationResult(
            MutationStatus.Success,
            existing with { Name = trimmedName, Quantity = quantity, Date = date });
    }

    public ItemMutationResult RemoveItem(string id)
    {
        using var connection = _db.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        var existing = GetItemCore(connection, transaction, id);
        if (existing is null)
        {
            return new ItemMutationResult(MutationStatus.NotFound);
        }

        if (existing.State != ItemState.InFreezer)
        {
            return new ItemMutationResult(MutationStatus.InvalidState, existing);
        }

        using (var updateItem = connection.CreateCommand())
        {
            updateItem.Transaction = transaction;
            updateItem.CommandText = """
                UPDATE items
                SET state = $state
                WHERE id = $id;
                """;
            updateItem.Parameters.AddWithValue("$state", (int)ItemState.Removed);
            updateItem.Parameters.AddWithValue("$id", id);
            updateItem.ExecuteNonQuery();
        }

        InsertEvent(
            connection,
            transaction,
            id,
            ItemEventType.Removed,
            fromState: ItemState.InFreezer,
            toState: ItemState.Removed,
            quantity: existing.Quantity,
            note: null);

        transaction.Commit();

        return new ItemMutationResult(
            MutationStatus.Success,
            existing with { State = ItemState.Removed });
    }

    public ItemMutationResult ReaddItem(string id, string trimmedName, int quantity, DateOnly? date)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);

        using var connection = _db.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        var existing = GetItemCore(connection, transaction, id);
        if (existing is null)
        {
            return new ItemMutationResult(MutationStatus.NotFound);
        }

        if (existing.State != ItemState.Removed)
        {
            return new ItemMutationResult(MutationStatus.InvalidState, existing);
        }

        using (var updateItem = connection.CreateCommand())
        {
            updateItem.Transaction = transaction;
            updateItem.CommandText = """
                UPDATE items
                SET name = $name, state = $state, quantity = $quantity, date = $date
                WHERE id = $id;
                """;
            updateItem.Parameters.AddWithValue("$name", trimmedName);
            updateItem.Parameters.AddWithValue("$state", (int)ItemState.InFreezer);
            updateItem.Parameters.AddWithValue("$quantity", quantity);
            updateItem.Parameters.AddWithValue("$date", (object?)FormatStoredDate(date) ?? DBNull.Value);
            updateItem.Parameters.AddWithValue("$id", id);
            updateItem.ExecuteNonQuery();
        }

        var note = BuildChangeNote(existing.Name, trimmedName, existing.Quantity, quantity, existing.Date, date);

        InsertEvent(
            connection,
            transaction,
            id,
            ItemEventType.Reused,
            fromState: ItemState.Removed,
            toState: ItemState.InFreezer,
            quantity: quantity,
            note: note);

        transaction.Commit();

        return new ItemMutationResult(
            MutationStatus.Success,
            existing with { Name = trimmedName, State = ItemState.InFreezer, Quantity = quantity, Date = date });
    }

    private static FreezerItem? GetItemCore(SqliteConnection connection, SqliteTransaction? transaction, string id)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            SELECT id, name, state, quantity, date
            FROM items
            WHERE id = $id;
            """;
        command.Parameters.AddWithValue("$id", id);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new FreezerItem(
            reader.GetString(0),
            reader.GetString(1),
            (ItemState)reader.GetInt32(2),
            reader.GetInt32(3),
            reader.IsDBNull(4) ? null : ParseStoredDate(reader.GetString(4)));
    }

    private static string? BuildChangeNote(
        string oldName,
        string newName,
        int oldQuantity,
        int newQuantity,
        DateOnly? oldDate,
        DateOnly? newDate)
    {
        var changes = new List<string>(3);

        if (!string.Equals(oldName, newName, StringComparison.Ordinal))
        {
            changes.Add($"{oldName} -> {newName}");
        }

        if (oldQuantity != newQuantity)
        {
            changes.Add($"qty: {oldQuantity} -> {newQuantity}");
        }

        if (oldDate != newDate)
        {
            changes.Add($"date: {FormatDisplayDateOrNone(oldDate)} -> {FormatDisplayDateOrNone(newDate)}");
        }

        return changes.Count == 0 ? null : string.Join("; ", changes);
    }

    private static void InsertEvent(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string itemId,
        ItemEventType eventType,
        ItemState? fromState,
        ItemState? toState,
        int? quantity,
        string? note)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO item_events (item_id, event_type, from_state, to_state, quantity, note, occurred_at)
            VALUES ($item_id, $event_type, $from_state, $to_state, $quantity, $note, $occurred_at);
            """;
        command.Parameters.AddWithValue("$item_id", itemId);
        command.Parameters.AddWithValue("$event_type", (int)eventType);
        command.Parameters.AddWithValue("$from_state", fromState.HasValue ? (int)fromState.Value : DBNull.Value);
        command.Parameters.AddWithValue("$to_state", toState.HasValue ? (int)toState.Value : DBNull.Value);
        command.Parameters.AddWithValue("$quantity", quantity.HasValue ? quantity.Value : DBNull.Value);
        command.Parameters.AddWithValue("$note", (object?)note ?? DBNull.Value);
        command.Parameters.AddWithValue("$occurred_at", DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture));
        command.ExecuteNonQuery();
    }

    private static IReadOnlyList<FreezerItem> ReadItems(SqliteCommand command)
    {
        var items = new List<FreezerItem>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new FreezerItem(
                reader.GetString(0),
                reader.GetString(1),
                (ItemState)reader.GetInt32(2),
                reader.GetInt32(3),
                reader.IsDBNull(4) ? null : ParseStoredDate(reader.GetString(4))));
        }

        return items;
    }

    private static string? FormatStoredDate(DateOnly? date) =>
        date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string FormatDisplayDate(DateOnly date) =>
        date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string FormatDisplayDateOrNone(DateOnly? date) =>
        date.HasValue ? FormatDisplayDate(date.Value) : "(none)";

    private static DateOnly? ParseStoredDate(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        return DateOnly.TryParseExact(
            raw.Trim(),
            ["yyyy-MM-dd", "MM-dd-yyyy"],
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var parsed)
            ? parsed
            : null;
    }

    private static DateTimeOffset? ParseUtcTimestamp(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        return DateTimeOffset.TryParse(
            raw,
            CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind | DateTimeStyles.AssumeUniversal,
            out var parsed)
            ? parsed
            : null;
    }
}
