using System.Data;
using Microsoft.Data.SqlClient;

namespace AnTam;

public sealed class NghiepVuException(string message) : Exception(message);

public sealed class Database
{
    private readonly string connectionString;
    public const string Demo = "AnTam_Demo";
    public Database(string? name = null)
    {
        var config = Environment.GetEnvironmentVariable("ANTAM_SQL") ?? DockerRuntimeConnection();
        var builder = new SqlConnectionStringBuilder(config);
        builder.InitialCatalog = name ?? Demo;
        if (builder.InitialCatalog != Demo && !System.Text.RegularExpressions.Regex.IsMatch(builder.InitialCatalog, "^AnTam_Test_[a-f0-9]{32}$"))
            throw new InvalidOperationException("Chỉ sử dụng cơ sở dữ liệu của bản An Tâm mới.");
        connectionString = builder.ConnectionString;
    }

    // Visual Studio starts the desktop project directly, outside the PowerShell launcher.
    private static string DockerRuntimeConnection()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null && !File.Exists(Path.Combine(directory.FullName, "AnTam.sln")))
            directory = directory.Parent;
        if (directory != null)
        {
            var envFile = Path.Combine(directory.FullName, ".env");
            const string key = "ANTAM_RUNTIME_PASSWORD=";
            if (File.Exists(envFile) && File.ReadLines(envFile).FirstOrDefault(line => line.StartsWith(key, StringComparison.Ordinal)) is string entry)
            {
                string password = entry[key.Length..].Trim();
                if (password.Length > 0)
                    return new SqlConnectionStringBuilder
                    {
                        DataSource = "127.0.0.1,14332",
                        UserID = "antam_app",
                        Password = password,
                        Encrypt = true,
                        TrustServerCertificate = true
                    }.ConnectionString;
            }
        }
        throw new NghiepVuException(@"Hãy chạy .\Start-AnTam.ps1 -PrepareOnly tại thư mục dự án để khởi tạo SQL Server trong Docker.");
    }

    public T Run<T>(Func<Store, T> action, bool write = false)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        var store = new Store(connection, transaction);
        if (write) store.Lock();
        var result = action(store);
        transaction.Commit();
        return result;
    }

    public void Initialize()
    {
        var target = new SqlConnectionStringBuilder(connectionString);
        string name = target.InitialCatalog;
        target.InitialCatalog = "master";
        using var connection = new SqlConnection(target.ConnectionString);
        connection.Open();
        using var create = connection.CreateCommand();
        create.CommandText = $"IF DB_ID(@name) IS NULL CREATE DATABASE [{name}]";
        create.Parameters.Add("@name", SqlDbType.NVarChar, 128).Value = name;
        create.ExecuteNonQuery();
        Run(s =>
        {
            if (s.Count("SELECT COUNT(*) FROM sys.extended_properties WHERE class=0 AND name=N'AnTam.SchemaVersion' AND CAST(value AS int)=1") == 1) return true;
            if (s.Count("SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped=0") != 0)
                throw new InvalidOperationException("Database đã chứa bảng khác. Kiểm tra tên database.");
            using var stream = typeof(Database).Assembly.GetManifestResourceStream("AnTam.Core.Schema.sql")!;
            using var reader = new StreamReader(stream);
            s.Exec(reader.ReadToEnd());
            return true;
        }, true);
    }
}

public sealed class Store(SqlConnection connection, SqlTransaction transaction)
{
    internal void Lock() => Exec("""
        DECLARE @result int;
        EXEC @result=sys.sp_getapplock @Resource=N'AnTam.Ghi', @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=12000;
        IF @result < 0 THROW 51000, N'Hệ thống đang bận. Vui lòng thử lại.', 1;
        """);

    private SqlCommand Command(string sql, object?[] args)
    {
        var cmd = new SqlCommand(sql, connection, transaction);
        for (int i = 0; i < args.Length; i++)
        {
            var type = args[i] switch
            {
                int => SqlDbType.Int,
                DateTime => SqlDbType.DateTime2,
                DateOnly => SqlDbType.Date,
                bool => SqlDbType.Bit,
                _ => SqlDbType.NVarChar
            };
            var p = cmd.Parameters.Add("@p" + i, type);
            if (type == SqlDbType.NVarChar) p.Size = -1;
            p.Value = args[i] is DateOnly date ? date.ToDateTime(TimeOnly.MinValue) : args[i] ?? DBNull.Value;
        }
        return cmd;
    }

    internal int Exec(string sql, params object?[] args)
    {
        using var cmd = Command(sql, args);
        return cmd.ExecuteNonQuery();
    }
    internal int Count(string sql, params object?[] args)
    {
        using var cmd = Command(sql, args);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
    internal List<T> Read<T>(string sql, Func<SqlDataReader, T> map, params object?[] args)
    {
        using var cmd = Command(sql, args);
        using var reader = cmd.ExecuteReader();
        var rows = new List<T>();
        while (reader.Read()) rows.Add(map(reader));
        return rows;
    }
    internal DateTime UtcNow() => Read("SELECT SYSUTCDATETIME()", r => DateTime.SpecifyKind(r.GetDateTime(0), DateTimeKind.Utc)).Single();
}

public static class GioKham
{
    public static DateTime DiaPhuong(DateTime utc) => DateTime.SpecifyKind(utc.AddHours(7), DateTimeKind.Unspecified);
    public static DateTime Utc(DateOnly date, TimeOnly time) => DateTime.SpecifyKind(date.ToDateTime(time).AddHours(-7), DateTimeKind.Utc);
    public static DateOnly HomNay => DateOnly.FromDateTime(DiaPhuong(DateTime.UtcNow));
}
