using ClinicBooking.Application;
using ClinicBooking.Domain;
using Xunit;

namespace ClinicBooking.Tests;

[CollectionDefinition("Administrative changes", DisableParallelization=true)]
public class AdministrativeChanges { }

[Collection("Administrative changes")]
public class AccountTests
{
    [SqlFact]
    public async Task ConcurrentDemotionsPreserveAnActiveAdminAndRevokeOldSession()
    {
        var admin=TestContext.Login("admin");
        var c=new DieuKhienTaiKhoan(admin);
        var me=c.xemTaiKhoan(admin.Read((_,s)=>s.AccountId));
        Assert.Throws<InvalidOperationException>(()=>c.xacNhanCapNhatTaiKhoan(new(me,me with {Active=false})));
        var issue=new AccountIssue("test-second-admin","QTV kiểm thử","QTV",null,null,null);
        var secret=Environment.GetEnvironmentVariable("CLINICBOOKING_DEMO_PASSWORD")!;
        Assert.Throws<InvalidOperationException>(()=>c.xacNhanCapTaiKhoan(issue with {Role="BS"},secret));
        var id=c.xacNhanCapTaiKhoan(issue,secret);
        Assert.Throws<InvalidOperationException>(()=>c.xacNhanCapTaiKhoan(issue,secret));
        var other=TestContext.Login(issue.Login);
        var second=c.xemVaiTroTaiKhoan(id);
        async Task<bool> Demote(ClinicContext ctx,ThongTinQuanLyTaiKhoan user)
        {
            try { await Task.Run(()=>new DieuKhienTaiKhoan(ctx).xacNhanPhanQuyen(new(user,user with {Role="NV"}))); return true; }
            catch(InvalidOperationException) {return false;}
        }
        try
        {
            var result=await Task.WhenAll(Demote(admin,me),Demote(other,second));
            Assert.Single(result,r=>r);
            Assert.Throws<UnauthorizedAccessException>(()=>(result[0]?admin:other).Read((_,s)=>s.Role,"QTV"));
        }
        finally
        {
            using var db=TestDatabase.Open();using var reset=db.CreateCommand();
            reset.CommandText="update TAIKHOAN set MaVaiTro='QTV' where TenDangNhap='admin';update TAIKHOAN set MaVaiTro='NV' where TenDangNhap='test-second-admin'";
            reset.ExecuteNonQuery();
        }
    }
}
