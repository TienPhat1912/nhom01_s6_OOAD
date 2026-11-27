using System.Data;
using System.Reflection;
using ClinicBooking.Infrastructure;
using Microsoft.Data.SqlClient;

if (args.Length != 1 || args[0] is not ("migrate" or "seed" or "provision"))
{
    Console.Error.WriteLine("DbTool migrate | seed | provision");
    return 2;
}
try
{
    using var connection = Database.FromEnvironment(admin: true).Open();
    if (connection.Database is "master" or "model" or "msdb" or "tempdb")
        throw new InvalidOperationException("Cần chọn database ứng dụng.");
    var result = WriteTransaction.Run(connection, transaction =>
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        switch (args[0])
        {
            case "migrate":
                command.CommandText = """
                    if object_id('dbo.SchemaMigration','U') is null
                        create table dbo.SchemaMigration(Version int primary key, AppliedAt datetime2 not null default sysutcdatetime());
                    select coalesce(max(Version),0) from dbo.SchemaMigration;
                    """;
                var version = (int)command.ExecuteScalar()!;
                if (version > 1) throw new InvalidOperationException("Database mới hơn phiên bản công cụ.");
                if (version == 1) return "Database đã ở phiên bản 1.";
                command.CommandText = Script("001-schema") + "\ninsert dbo.SchemaMigration(Version) values(1);";
                command.ExecuteNonQuery();
                return "Đã áp dụng migration 001.";
            case "provision":
                var password = Secret("CLINICBOOKING_APP_PASSWORD");
                if (password.Length > 128) throw new InvalidOperationException("Mật khẩu login vượt 128 ký tự.");
                command.Parameters.Add("@password", SqlDbType.NVarChar,128).Value = password;
                command.CommandText = Script("provision");
                command.ExecuteNonQuery();
                return "Đã cấp quyền runtime.";
            default:
                if (!connection.Database.StartsWith("ClinicBookingDemo",StringComparison.OrdinalIgnoreCase) &&
                    !connection.Database.StartsWith("ClinicBookingTest",StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Seed chỉ áp dụng cho ClinicBookingDemo* hoặc ClinicBookingTest*.");
                var demo = Secret("CLINICBOOKING_DEMO_PASSWORD");
                for (int i=0; i<6; i++)
                    command.Parameters.Add("@hash"+i, SqlDbType.NVarChar,255).Value = PasswordHash.Create(demo);
                command.CommandText = Script("seed");
                return Convert.ToString(command.ExecuteScalar());
        }
    });
    Console.WriteLine(result);
    return 0;
}
catch (Exception ex) when (ex is SqlException or InvalidOperationException or ArgumentException)
{
    Console.Error.WriteLine(ex is SqlException sql ? $"SQL {sql.Number}, dòng {sql.LineNumber}: {sql.Message}" : ex.Message);
    return 1;
}

static string Secret(string key) => Environment.GetEnvironmentVariable(key) is { Length: > 0 } value
    ? value : throw new InvalidOperationException($"Chưa cấu hình {key}.");

static string Script(string name)
{
    using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"ClinicBooking.DbTool.Sql.{name}.sql")
        ?? throw new InvalidOperationException($"Thiếu script {name}.");
    using var reader = new StreamReader(stream);
    return reader.ReadToEnd();
}
