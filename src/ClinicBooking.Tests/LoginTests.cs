using ClinicBooking.Application;
using ClinicBooking.Infrastructure;
using Xunit;

namespace ClinicBooking.Tests;

public class LoginTests
{
    private sealed class Clock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = DateTimeOffset.UtcNow;
        public override DateTimeOffset GetUtcNow() => Now;
    }

    [SqlFact]
    public void LoginChecksPasswordThenStatusAndRevalidatesEverySession()
    {
        var clock = new Clock();
        var store = new ClinicStore(new Database(Environment.GetEnvironmentVariable("CLINICBOOKING_TEST_SQL")!),clock);
        var sessions = new SessionRegistry(clock,TimeSpan.FromMinutes(1));
        var login = new DieuKhienDangNhap(store,sessions);
        var secret = Environment.GetEnvironmentVariable("CLINICBOOKING_DEMO_PASSWORD")!;
        foreach (var (name, role) in new[] { ("admin","QTV"), ("bacsi1","BS"), ("benhnhan1","BN"), ("nhanvien","NV") })
        {
            var ticket = login.dangNhap("  "+name.ToUpperInvariant()+"  ",secret);
            var context = new ClinicContext(store,sessions,ticket);
            Assert.Equal(role,context.Read((_,scope)=>scope.Role,role));
            Assert.Throws<UnauthorizedAccessException>(()=>context.Read((_,scope)=>scope.AccountId,"INVALID"));
            sessions.SignOut(ticket);
            Assert.Throws<UnauthorizedAccessException>(()=>context.Read((_,scope)=>scope.AccountId));
        }
        var active = login.dangNhap("bacsi2",secret);
        var protectedCall = new ClinicContext(store,sessions,active);
        using var connection = TestDatabase.Open();
        using var change = connection.CreateCommand();
        try
        {
            change.CommandText="update TAIKHOAN set DangHoatDong=0 where TenDangNhap='bacsi2'";
            change.ExecuteNonQuery();
            Assert.Contains("không hợp lệ", Assert.Throws<InvalidOperationException>(()=>login.dangNhap("bacsi2","wrong")).Message);
            Assert.Contains("ngừng hoạt động",Assert.Throws<InvalidOperationException>(()=>login.dangNhap("bacsi2",secret)).Message);
            Assert.Throws<UnauthorizedAccessException>(()=>protectedCall.Read((_,scope)=>scope.Role));
        }
        finally
        {
            change.CommandText="update TAIKHOAN set DangHoatDong=1 where TenDangNhap='bacsi2'";
            change.ExecuteNonQuery();
        }
        var renewed = login.dangNhap("bacsi2",secret);
        clock.Now += TimeSpan.FromMinutes(1);
        Assert.Throws<UnauthorizedAccessException>(()=>new ClinicContext(store,sessions,renewed).Read((_,scope)=>scope.Role));
    }
}
