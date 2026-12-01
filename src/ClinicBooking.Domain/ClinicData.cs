using System.Data;

namespace ClinicBooking.Domain;

// A unit of work supplies the connection (and the transaction for mutations).
public interface IClinicData
{
    DataTable Query(string command, params (string Name, object? Value)[] parameters);
    bool VerifyPassword(string password, string encoded);
    string HashPassword(string password);
    DateTime UtcNow { get; }
}

public static class Rows
{
    public static DataRow? First(this DataTable rows) => rows.Rows.Count == 0 ? null : rows.Rows[0];
}

// Storage belongs to the receiver for the duration of one read or write transaction.
public abstract class StoredEntity(IClinicData? storage)
{
    protected IClinicData Data => storage ?? throw new InvalidOperationException("Thao tác này cần ngữ cảnh dữ liệu.");
}

// Joined columns used by the WinForms grids accompany the typed domain objects.
// Keeping the projection avoids querying a second time to populate the screen.
public sealed class EntityRows<T>(DataTable table,IList<T> items) : System.Collections.ObjectModel.ReadOnlyCollection<T>(items)
{
    public DataTable Table { get; } = table;
}
