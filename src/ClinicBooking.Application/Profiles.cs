using System.Data;
using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public sealed class DieuKhienDangKy(IClinicStore store)
{
    public int dangKy(string login,string password,PersonalInfo info) => store.Write(d=>
    {
        kiemTraThongTin(login,password,info,d.UtcNow);
        if (TaiKhoan.kiemTraTonTai(d,login)) throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
        var account=TaiKhoan.taoTaiKhoan(d,login,d.HashPassword(password),"BN",info);
        return HoSoBenhNhan.taoHoSoBenhNhan(d,account,info);
    });
    private static void kiemTraThongTin(string login,string password,PersonalInfo info,DateTime now)
    {IdentityRules.LoginName(login);IdentityRules.Password(password);IdentityRules.Contact(info,now);}
}
public sealed class DieuKhienHoSo(ClinicContext context)
{
    public DataRow xemHoSoCaNhan() => context.Read((d,s)=>TaiKhoan.layHoSoCaNhan(d,s.AccountId));
    public void capNhatHoSo(int account,PersonalInfo info) => context.Write((d,s)=>
    {
        kiemTraChuSoHuuVaThongTin(account,s,info,d.UtcNow);
        TaiKhoan.capNhatThongTinCaNhan(d,account,info);
        Audit.Save(d,account,"HOSO","TaiKhoan",account.ToString());
        return true;
    });
    private static void kiemTraChuSoHuuVaThongTin(int account,AccessScope s,PersonalInfo info,DateTime now)
    {
        if (account!=s.AccountId) throw new UnauthorizedAccessException("Chỉ được sửa hồ sơ của mình.");
        IdentityRules.Contact(info,now);
    }
}
public sealed class DieuKhienMatKhau(ClinicContext context)
{
    public void doiMatKhau(string current,string password) => context.Write((d,s)=>
    {
        if (!TaiKhoan.kiemTraMatKhauHienTai(d,s.AccountId,current)) throw new InvalidOperationException("Mật khẩu hiện tại không đúng.");
        kiemTraChinhSachMatKhauMoi(current,password);
        TaiKhoan.doiThongTinXacThucAnToan(d,s.AccountId,password);
        Audit.Save(d,s.AccountId,"MATKHAU","TaiKhoan",s.AccountId.ToString());
        return true;
    });
    private static void kiemTraChinhSachMatKhauMoi(string current,string password)
    {
        IdentityRules.Password(password);
        if (current==password) throw new InvalidOperationException("Chọn mật khẩu mới khác mật khẩu hiện tại.");
    }
}
