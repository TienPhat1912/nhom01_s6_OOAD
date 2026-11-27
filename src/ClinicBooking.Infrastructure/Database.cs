using Microsoft.Data.SqlClient;

namespace ClinicBooking.Infrastructure;

public sealed class Database(string connectionString)
{
    public static Database FromEnvironment(bool admin = false)
    {
        var key = admin ? "CLINICBOOKING_SQLSERVER_ADMIN" : "CLINICBOOKING_SQLSERVER";
        var connection = Environment.GetEnvironmentVariable(key);
        if (string.IsNullOrWhiteSpace(connection))
            throw new InvalidOperationException($"Chưa cấu hình {key}.");
        var settings = new SqlConnectionStringBuilder(connection);
        if (string.IsNullOrWhiteSpace(settings.InitialCatalog))
            throw new InvalidOperationException("Cần chỉ định database.");
        return new Database(settings.ConnectionString);
    }

    public SqlConnection Open()
    {
        var connection = new SqlConnection(connectionString);
        try { connection.Open(); return connection; }
        catch { connection.Dispose(); throw; }
    }
}
