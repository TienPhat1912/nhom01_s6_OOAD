using System.Data;
using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public sealed class DieuKhienDangKy(IClinicStore store)
{
    public int dangKy(string login,string password,ThongTinLienHe info) => store.Write(d=>
    {
        kiemTraThongTin(login,password,info,d.UtcNow);
        if (new TaiKhoan(d).kiemTraTonTai(login)) throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
        var account=new TaiKhoan(d).taoTaiKhoan(login, password, new VaiTro {maVaiTro="BN"}, info);
        return new HoSoBenhNhan(d).taoHoSoBenhNhan(account, new(info.Name,info.Birth)).maBenhNhan;
    });
    private static void kiemTraThongTin(string login,string password,ThongTinLienHe info,DateTime now)
    {IdentityRules.LoginName(login);IdentityRules.Password(password);IdentityRules.Contact(info,now);}
}
public sealed class DieuKhienHoSo(ClinicContext context)
{
    public HoSoCaNhan xemHoSoCaNhan() => context.Read((d,s)=>new TaiKhoan(d).layHoSoCaNhan(s.Account()));
    public void capNhatHoSo(int account,ThongTinLienHe info) => context.Write((d,s)=>
    {
        kiemTraChuSoHuuVaThongTin(account,s,info,d.UtcNow);
        new TaiKhoan(d).capNhatThongTinCaNhan(new TaiKhoan {maTaiKhoan=account}, new(info)).KiemTra();
        Audit.Save(d,account,"HOSO","TaiKhoan",account.ToString());
        return true;
    });
    private static void kiemTraChuSoHuuVaThongTin(int account,AccessScope s,ThongTinLienHe info,DateTime now)
    {
        if (account!=s.AccountId) throw new UnauthorizedAccessException("Chỉ được sửa hồ sơ của mình.");
        IdentityRules.Contact(info,now);
    }
}
public sealed class DieuKhienMatKhau(ClinicContext context)
{
    public void doiMatKhau(string current,string password) => context.Write((d,s)=>
    {
        if (!new TaiKhoan(d).kiemTraMatKhauHienTai(s.Account(), current)) throw new InvalidOperationException("Mật khẩu hiện tại không đúng.");
        kiemTraChinhSachMatKhauMoi(current,password);
        new TaiKhoan(d).doiThongTinXacThucAnToan(s.Account(), password).KiemTra();
        Audit.Save(d,s.AccountId,"MATKHAU","TaiKhoan",s.AccountId.ToString());
        return true;
    });
    private static void kiemTraChinhSachMatKhauMoi(string current,string password)
    {
        IdentityRules.Password(password);
        if (current==password) throw new InvalidOperationException("Chọn mật khẩu mới khác mật khẩu hiện tại.");
    }
}
