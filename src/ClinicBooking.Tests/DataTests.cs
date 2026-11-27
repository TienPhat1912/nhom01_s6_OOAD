using ClinicBooking.Infrastructure;
using Microsoft.Data.SqlClient;
using Xunit;

namespace ClinicBooking.Tests;

public class DataTests
{
    [Fact]
    public void SaltedPasswordHashesVerifyIndependently()
    {
        var first = PasswordHash.Create("test-only");
        var second = PasswordHash.Create("test-only");
        Assert.NotEqual(first, second);
        Assert.True(PasswordHash.Verify("test-only", first));
        Assert.False(PasswordHash.Verify("wrong", first));
        Assert.False(PasswordHash.Verify("wrong", "invalid"));
    }

    [SqlFact]
    public void OccupiedSlotIsUniqueAndCancellationRetainsReference()
    {
        using var connection = TestDatabase.Open();
        using var tx = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = tx;
        command.CommandText = """
            declare @slot int=(select min(MaKhungGio) from KHUNGGIO);
            declare @patient int=(select min(MaBenhNhan) from BENHNHAN);
            insert LICHHEN values(@patient,@slot,N'Đã xác nhận');
            begin try
                insert LICHHEN values(@patient,@slot,N'Đã tiếp nhận');
                throw 51001,'Duplicate active slot accepted',1;
            end try
            begin catch
                if error_number() not in (2601,2627) throw;
            end catch;
            update LICHHEN set TrangThai=N'Đã hủy' where MaKhungGio=@slot;
            insert LICHHEN values(@patient,@slot,N'Đã xác nhận');
            select count(*) from LICHHEN where MaKhungGio=@slot;
            """;
        Assert.Equal(2,command.ExecuteScalar());
        tx.Rollback();
    }

    [SqlFact]
    public void RepeatedSeedPreservesCardinalityAndForeignKeys()
    {
        using var connection = TestDatabase.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            select (select count(*) from TAIKHOAN where TenDangNhap in ('admin','nhanvien','benhnhan1','benhnhan2','bacsi1','bacsi2'))
                 + (select count(*) from BENHNHAN b join TAIKHOAN t on b.MaTaiKhoan=t.MaTaiKhoan where t.TenDangNhap in ('benhnhan1','benhnhan2'))
                 + (select count(*) from BACSI where MaBacSi in ('BS-DEMO-A','BS-DEMO-B'));
            """;
        Assert.Equal(10,command.ExecuteScalar());
        command.CommandText = "insert BENHNHAN(MaTaiKhoan,HoTen) values(-1,N'Test FK')";
        Assert.Equal(547,Assert.Throws<SqlException>(() => command.ExecuteNonQuery()).Number);
        command.CommandText = "insert BENHNHAN(MaTaiKhoan,HoTen) select top(1) MaTaiKhoan,HoTen from BENHNHAN";
        Assert.Contains(Assert.Throws<SqlException>(() => command.ExecuteNonQuery()).Number,new[] {2601,2627});
    }

    [SqlFact]
    public void RuntimeCannotDeleteHistoryOrAlterSchema()
    {
        using var connection = TestDatabase.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            select has_perms_by_name('dbo.SUKIENLICHHEN','OBJECT','DELETE')+
                   has_perms_by_name('dbo.TAIKHOAN','OBJECT','ALTER');
            """;
        Assert.Equal(0,command.ExecuteScalar());
    }
}

public sealed class SqlFactAttribute : FactAttribute
{
    public SqlFactAttribute()
    {
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CLINICBOOKING_TEST_SQL")))
            Skip = "Chạy scripts/Start-Demo.ps1 -IntegrationTest trên SQL Server Compose.";
    }
}

internal static class TestDatabase
{
    internal static SqlConnection Open()
    {
        var settings = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("CLINICBOOKING_TEST_SQL"));
        if (!settings.InitialCatalog.StartsWith("ClinicBookingTest",StringComparison.Ordinal))
            throw new InvalidOperationException("Cần database kiểm thử riêng.");
        return new Database(settings.ConnectionString).Open();
    }
}
