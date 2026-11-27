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
        return TaiKhoan.capTaiKhoanVaGanVaiTro(d,s.AccountId,e,password);
    },"QTV");
    public ManagedAccount xemTaiKhoan(int id) => context.Read((d,_)=>TaiKhoan.layThongTinQuanLyTaiKhoan(d,id),"QTV");
    public void deXuatCapNhatTaiKhoan(AccountChange c) => context.Read((d,_)=>{TaiKhoan.kiemTraTrungPhamViVaQuanTriCuoiCung(d,c);return true;},"QTV");
    public void xacNhanCapNhatTaiKhoan(AccountChange c) => context.Write((d,s)=>{TaiKhoan.capNhatNeuDuLieuVanHienHanh(d,s.AccountId,c); return true;},"QTV");
    public ManagedAccount xemVaiTroTaiKhoan(int id) => context.Read((d,_)=>TaiKhoan.layTaiKhoanVaVaiTro(d,id),"QTV");
    internal static void kiemTraPhienVaQuyenPhanQuyen(AccessScope scope)
    {if (scope.Role!="QTV") throw new UnauthorizedAccessException("Cần quyền quản trị.");}
    public void deXuatPhanQuyen(AccountChange c) => context.Read((d,s)=>AccountReview.Role(d,s,c),"QTV");
    public void xacNhanPhanQuyen(AccountChange c) => context.Write((d,s)=>
    {
        AccountReview.Role(d,s,c);TaiKhoan.ganVaiTroVaGhiLichSu(d,s.AccountId,c);return true;
    },"QTV");
}
internal static class AccountReview
{
    internal static bool Issue(IClinicData d,AccountIssue e,string password)
    {
        DieuKhienTaiKhoan.kiemTraThongTinBatBuocVaVaiTro(e,password,d.UtcNow);
        if (!TaiKhoan.kiemTraDangNhapDuyNhat(d,e.Login)) throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
        if (e.Role=="BS") BacSi.kiemTraHoSoBacSiVaLienKetTaiKhoan(d,e.Doctor);return true;
    }
    internal static bool Role(IClinicData d,AccessScope s,AccountChange c)
    {
        DieuKhienTaiKhoan.kiemTraPhienVaQuyenPhanQuyen(s);
        TaiKhoan.kiemTraQuanTriCuoiCungVaVaiTro(d,c);
        if (c.Updated.Role=="BS") BacSi.kiemTraHoSoBacSiTuongUng(d,c.Original.Id,c.Updated.Doctor);
        return true;
    }
}
