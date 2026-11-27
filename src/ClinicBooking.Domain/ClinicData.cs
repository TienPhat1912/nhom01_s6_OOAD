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
