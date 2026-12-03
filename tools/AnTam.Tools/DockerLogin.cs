using Microsoft.Data.SqlClient;
using System.Data;

internal static class DockerLogin
{
    internal static void Provision()
    {
        var password = Environment.GetEnvironmentVariable("ANTAM_RUNTIME_PASSWORD");
        if (string.IsNullOrEmpty(password) || password.Length > 128)
            throw new InvalidOperationException("Thiếu mật khẩu SQL cho ứng dụng.");

        var admin = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("ANTAM_SQL"))
        {
            InitialCatalog = AnTam.Database.Demo
        };
        using var connection = new SqlConnection(admin.ConnectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            IF SUSER_ID(N'antam_app') IS NULL
            BEGIN
                DECLARE @sql nvarchar(max) = N'CREATE LOGIN [antam_app] WITH PASSWORD = ' + QUOTENAME(@password, '''');
                EXEC (@sql);
            END;
            IF DATABASE_PRINCIPAL_ID(N'antam_app') IS NULL CREATE USER [antam_app] FOR LOGIN [antam_app];
            IF IS_ROLEMEMBER('db_datareader','antam_app') = 0 ALTER ROLE db_datareader ADD MEMBER [antam_app];
            IF IS_ROLEMEMBER('db_datawriter','antam_app') = 0 ALTER ROLE db_datawriter ADD MEMBER [antam_app];
            """;
        command.Parameters.Add("@password", SqlDbType.NVarChar, 128).Value = password;
        command.ExecuteNonQuery();
        transaction.Commit();

        admin.UserID = "antam_app";
        admin.Password = password;
        using var runtime = new SqlConnection(admin.ConnectionString);
        runtime.Open();
    }
}
