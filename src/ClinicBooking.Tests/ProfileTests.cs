using ClinicBooking.Application;
using ClinicBooking.Domain;
using ClinicBooking.Infrastructure;
using Xunit;

namespace ClinicBooking.Tests;

public class ProfileTests
{
    [SqlFact]
    public void RegisterUpdateAndChangePassword()
    {
        var store=new ClinicStore(new Database(Environment.GetEnvironmentVariable("CLINICBOOKING_TEST_SQL")!),TimeProvider.System);
        var register=new DieuKhienDangKy(store);
        var username="uc01-"+Guid.NewGuid().ToString("N");
        var info=new PersonalInfo("Hồ sơ thử","demo@example.test",null,null);
        Assert.Throws<InvalidOperationException>(()=>register.dangKy(username,"short",info));
        register.dangKy(username,"password-test-1",info);
        Assert.Throws<InvalidOperationException>(()=>register.dangKy(username.ToUpper(),"password-test-1",info));
        var sessions=new SessionRegistry(TimeProvider.System,TimeSpan.FromHours(1));
        var login=new DieuKhienDangNhap(store,sessions);
        var context=new ClinicContext(store,sessions,login.dangNhap(username,"password-test-1"));
        var profile=new DieuKhienHoSo(context);
        var account=(int)profile.xemHoSoCaNhan()["MaTaiKhoan"];
        Assert.Throws<UnauthorizedAccessException>(()=>profile.capNhatHoSo(-1,info));
        profile.capNhatHoSo(account,info with {Name="Tên mới"});
        Assert.Equal("Tên mới",profile.xemHoSoCaNhan()["TenHienThi"]);
        var change=new DieuKhienMatKhau(context);
        Assert.Throws<InvalidOperationException>(()=>change.doiMatKhau("wrong","password-test-2"));
        change.doiMatKhau("password-test-1","password-test-2");
        Assert.Throws<InvalidOperationException>(()=>login.dangNhap(username,"password-test-1"));
        Assert.Equal("BN",login.dangNhap(username,"password-test-2").Role);
    }
}
