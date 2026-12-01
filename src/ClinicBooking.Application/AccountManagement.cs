using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public sealed class DieuKhienTaiKhoan(ClinicContext context)
{
    internal static void kiemTraThongTinBatBuocVaVaiTro(AccountIssue e,string password,DateTime now)
    {
        IdentityRules.LoginName(e.Login);IdentityRules.Password(password);IdentityRules.Contact(new(e.Name,e.Email,e.Phone,null),now);
        if (e.Role is not ("QTV" or "BS" or "NV")) throw new InvalidOperationException("Chọn vai trò nội bộ.");
    }
    public void deXuatCapTaiKhoan(AccountIssue e,string password) => context.Read((d,_)=>AccountReview.Issue(d,e,password),"QTV");
    public int xacNhanCapTaiKhoan(AccountIssue e,string password) => context.Write((d,s)=>
    {
        AccountReview.Issue(d,e,password);
        var result = new TaiKhoan(d).capTaiKhoanVaGanVaiTro(new(e.Login,password,new(e.Name,e.Email,e.Phone,null)), new VaiTro {maVaiTro=e.Role}, e.Doctor is {} doctorId ? new BacSi {maBacSi=doctorId} : null, s.Account());
        result.KiemTra();
        return int.Parse(result.MaDoiTuong!);
    },"QTV");
    public ThongTinQuanLyTaiKhoan xemTaiKhoan(int id) => context.Read((d,_)=>new TaiKhoan(d).layThongTinQuanLyTaiKhoan(new TaiKhoan {maTaiKhoan=id}),"QTV");
    public void deXuatCapNhatTaiKhoan(DuLieuSuaTaiKhoan c) => context.Read((d,s)=>{new TaiKhoan(d).kiemTraTrungPhamViVaQuanTriCuoiCung(new TaiKhoan {maTaiKhoan=c.Original.Id}, c, s.Account()).KiemTra();return true;},"QTV");
    public void xacNhanCapNhatTaiKhoan(DuLieuSuaTaiKhoan c) => context.Write((d,s)=>{new TaiKhoan(d).capNhatNeuDuLieuVanHienHanh(new TaiKhoan {maTaiKhoan=c.Original.Id}, c.Original, c, s.Account()).KiemTra(); return true;},"QTV");
    public ThongTinQuanLyTaiKhoan xemVaiTroTaiKhoan(int id) => context.Read((d,_)=>new TaiKhoan(d).layTaiKhoanVaVaiTro(new TaiKhoan {maTaiKhoan=id}),"QTV");
    internal static void kiemTraPhienVaQuyenPhanQuyen(AccessScope scope)
    {if (scope.Role!="QTV") throw new UnauthorizedAccessException("Cần quyền quản trị.");}
    public void deXuatPhanQuyen(DuLieuSuaTaiKhoan c) => context.Read((d,s)=>AccountReview.Role(d,s,c),"QTV");
    public void xacNhanPhanQuyen(DuLieuSuaTaiKhoan c) => context.Write((d,s)=>
    {
        AccountReview.Role(d,s,c);new TaiKhoan(d).ganVaiTroVaGhiLichSu(new TaiKhoan {maTaiKhoan=c.Original.Id}, new VaiTro {maVaiTro=c.Updated.Role}, c.Updated.Doctor is {} doctorId ? new BacSi {maBacSi=doctorId} : null, s.Account()).KiemTra();return true;
    },"QTV");
}
internal static class AccountReview
{
    internal static bool Issue(IClinicData d,AccountIssue e,string password)
    {
        DieuKhienTaiKhoan.kiemTraThongTinBatBuocVaVaiTro(e,password,d.UtcNow);
        if (!new TaiKhoan(d).kiemTraDangNhapDuyNhat(e.Login)) throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
        if (e.Role=="BS") new BacSi(d).kiemTraHoSoBacSiVaLienKetTaiKhoan(new BacSi {maBacSi=e.Doctor ?? string.Empty}).KiemTra();return true;
    }
    internal static bool Role(IClinicData d,AccessScope s,DuLieuSuaTaiKhoan c)
    {
        DieuKhienTaiKhoan.kiemTraPhienVaQuyenPhanQuyen(s);
        if (ManagedAccounts.Get(d,c.Original.Id)!=c.Original) throw new InvalidOperationException("Tài khoản vừa thay đổi.");
        new TaiKhoan(d).kiemTraQuanTriCuoiCungVaVaiTro(new TaiKhoan {maTaiKhoan=c.Original.Id}, new VaiTro {maVaiTro=c.Updated.Role}).KiemTra();
        if (c.Updated.Role=="BS" && !new BacSi(d).kiemTraHoSoBacSiTuongUng(new TaiKhoan {maTaiKhoan=c.Original.Id}, new BacSi {maBacSi=c.Updated.Doctor ?? string.Empty})) throw new InvalidOperationException("Cần hồ sơ bác sĩ tương ứng.");
        return true;
    }
}
