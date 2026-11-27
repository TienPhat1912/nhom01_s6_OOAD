using System.Data;
using System.Text.Json;

namespace ClinicBooking.Domain;

public sealed record ManagedAccount(int Id,string Login,string Name,string Role,bool Active,string? Email,string? Phone,int? Patient,string? Doctor);
public sealed record AccountChange(ManagedAccount Original,ManagedAccount Updated);
public sealed record AccountIssue(string Login,string Name,string Role,string? Doctor,string? Email,string? Phone);

public static class ManagedAccounts
{
    public static ManagedAccount Get(IClinicData d,int id)
    {
        var r=d.Query("ManagedAccount",("id",id)).First()??throw new InvalidOperationException("Không tìm thấy tài khoản.");
        return new(id,(string)r["TenDangNhap"],(string)r["TenHienThi"],(string)r["MaVaiTro"],(bool)r["DangHoatDong"],
            r.Field<string>("Email"),r.Field<string>("SoDienThoai"),r.Field<int?>("MaBenhNhan"),r.Field<string>("MaBacSi"));
    }
    public static void LastAdmin(IClinicData d,ManagedAccount old,string role,bool active)
    {
        if (old.Role=="QTV" && old.Active && (!active || role!="QTV") && (int)d.Query("OtherAdmins",("id",old.Id)).Rows[0]["Total"]==0)
            throw new InvalidOperationException("Phải duy trì ít nhất một quản trị viên hoạt động.");
    }
}
public sealed partial class BacSi
{
    public static void kiemTraHoSoBacSiVaLienKetTaiKhoan(IClinicData d,string? doctor)
    {
        var r=d.Query("DoctorLink",("doctor",doctor)).First();
        if (r==null || !r.IsNull("MaTaiKhoan")) throw new InvalidOperationException("Chọn hồ sơ bác sĩ chưa liên kết tài khoản.");
    }
    public static void kiemTraHoSoBacSiTuongUng(IClinicData d,int account,string? doctor)
    {
        var r=d.Query("DoctorLink",("doctor",doctor)).First();
        if (r==null || r.Field<int?>("MaTaiKhoan") is int linked && linked!=account)
            throw new InvalidOperationException("Cần hồ sơ bác sĩ tương ứng.");
    }
}

public sealed partial class TaiKhoan
{
    public static bool kiemTraDangNhapDuyNhat(IClinicData d,string login) => !kiemTraTonTai(d,login);
    public static int capTaiKhoanVaGanVaiTro(IClinicData d,int actor,AccountIssue e,string password)
    {
        var model=new TaiKhoan(); model.ganVaiTro(new VaiTro {maVaiTro=e.Role});
        int account=taoTaiKhoan(d,e.Login,d.HashPassword(password),model.maVaiTro,new(e.Name,e.Email,e.Phone,null));
        if (e.Role=="BS") d.Query("LinkDoctor",("doctor",e.Doctor),("account",account));
        Audit.Save(d,actor,"CAPTAIKHOAN","TaiKhoan",account.ToString(),e.Role);return account;
    }
    public static ManagedAccount layThongTinQuanLyTaiKhoan(IClinicData d,int id) => ManagedAccounts.Get(d,id);
    public static ManagedAccount layTaiKhoanVaVaiTro(IClinicData d,int id) => ManagedAccounts.Get(d,id);
    public static void kiemTraTrungPhamViVaQuanTriCuoiCung(IClinicData d,AccountChange c)
    {
        if (ManagedAccounts.Get(d,c.Original.Id)!=c.Original) throw new InvalidOperationException("Tài khoản vừa thay đổi. Hãy tải lại.");
        var n=c.Updated;
        IdentityRules.LoginName(n.Login);IdentityRules.Contact(new(n.Name,n.Email,n.Phone,null),d.UtcNow);
        var other=d.Query("AccountByLogin",("login",n.Login.Trim().ToLowerInvariant())).First();
        if (other!=null && other.Field<int>("MaTaiKhoan")!=c.Original.Id) throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
        if (n.Role!=c.Original.Role) throw new InvalidOperationException("Đổi vai trò qua chức năng Phân quyền.");
        ManagedAccounts.LastAdmin(d,c.Original,n.Role,n.Active);
    }
    public static void capNhatNeuDuLieuVanHienHanh(IClinicData d,int actor,AccountChange c)
    {
        kiemTraTrungPhamViVaQuanTriCuoiCung(d,c);
        var n=c.Updated; var account=new TaiKhoan {dangHoatDong=true};if (!n.Active) account.ngungHoatDong();
        d.Query("SetAccount",("id",c.Original.Id),("login",n.Login.Trim().ToLowerInvariant()),("name",n.Name.Trim()),
            ("email",n.Email),("phone",n.Phone),("active",account.dangHoatDong));
        Audit.Save(d,actor,"SUA_TAIKHOAN","TaiKhoan",c.Original.Id.ToString(),JsonSerializer.Serialize(c));
    }
    public static void kiemTraQuanTriCuoiCungVaVaiTro(IClinicData d,AccountChange c)
    {
        if (ManagedAccounts.Get(d,c.Original.Id)!=c.Original) throw new InvalidOperationException("Tài khoản vừa thay đổi.");
        var role=c.Updated.Role;
        if (role is not ("BN" or "QTV" or "NV" or "BS") || role=="BN" && c.Original.Patient==null)
            throw new InvalidOperationException("Vai trò không phù hợp với hồ sơ.");
        ManagedAccounts.LastAdmin(d,c.Original,role,c.Original.Active);
    }
    public static void ganVaiTroVaGhiLichSu(IClinicData d,int actor,AccountChange c)
    {
        var model=new TaiKhoan();model.ganVaiTro(new VaiTro {maVaiTro=c.Updated.Role});
        var doctor=model.maVaiTro=="BS"?c.Updated.Doctor:null;
        d.Query("SetRole",("id",c.Original.Id),("role",model.maVaiTro),("doctor",doctor));
        if (doctor!=null) d.Query("LinkDoctor",("doctor",doctor),("account",c.Original.Id));
        Audit.Save(d,actor,"PHANQUYEN","TaiKhoan",c.Original.Id.ToString(),$"{c.Original.Role} → {model.maVaiTro}");
    }
}
