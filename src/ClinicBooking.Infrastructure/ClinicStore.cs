using System.Data;
using ClinicBooking.Application;
using ClinicBooking.Domain;
using Microsoft.Data.SqlClient;

namespace ClinicBooking.Infrastructure;

public sealed class ClinicStore(Database database, TimeProvider clock) : IClinicStore
{
    public T Read<T>(Func<IClinicData,T> action)
    {
        using var connection = database.Open();
        return action(new SqlData(connection,null,clock));
    }

    public T Write<T>(Func<IClinicData,T> action)
    {
        using var connection = database.Open();
        return WriteTransaction.Run(connection, tx => action(new SqlData(connection,tx,clock)));
    }
}

internal sealed class SqlData(SqlConnection connection,SqlTransaction? transaction,TimeProvider clock) : IClinicData
{
    private static readonly IReadOnlyDictionary<string,string> Commands = LoadCommands();

    private static Dictionary<string,string> LoadCommands()
    {
        var assembly = typeof(SqlData).Assembly;
        var result = new Dictionary<string,string>(StringComparer.Ordinal);
        foreach (var resource in assembly.GetManifestResourceNames().Where(n => n.EndsWith(".sql")))
        {
            using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
            foreach (var section in reader.ReadToEnd().Split("-- query ",StringSplitOptions.RemoveEmptyEntries))
            {
                if (string.IsNullOrWhiteSpace(section)) continue;
                var split = section.IndexOf('\n');
                result.Add(section[..split].Trim(),section[(split+1)..].Trim());
            }
        }
        return result;
    }

    public DateTime UtcNow => clock.GetUtcNow().UtcDateTime;
    public bool VerifyPassword(string password,string encoded) => PasswordHash.Verify(password,encoded);
    public string HashPassword(string password) => PasswordHash.Create(password);

    public DataTable Query(string command, params (string Name,object? Value)[] parameters)
    {
        using var sql = new SqlCommand(Commands[command],connection,transaction);
        foreach (var (name,value) in parameters)
        {
            var type = value switch
            {
                int => SqlDbType.Int, bool => SqlDbType.Bit, DateTime => SqlDbType.DateTime2,
                DateOnly => SqlDbType.Date, Guid => SqlDbType.UniqueIdentifier,
                string or null => SqlDbType.NVarChar,
                _ => throw new ArgumentException("Kiểu tham số không được hỗ trợ.",name)
            };
            var parameter = sql.Parameters.Add("@"+name,type);
            if (type == SqlDbType.NVarChar) parameter.Size = -1;
            parameter.Value = value is DateOnly date ? date.ToDateTime(TimeOnly.MinValue) : value ?? DBNull.Value;
        }
        using var reader = sql.ExecuteReader();
        var result = new DataTable();
        if (reader.FieldCount > 0) result.Load(reader);
        return result;
    }
}
