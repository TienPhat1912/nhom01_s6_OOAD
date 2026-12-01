using System.Data;

namespace ClinicBooking.Domain;

public sealed record ThongTinQuanLyTaiKhoan(int Id,string Login,string Name,string Role,bool Active,string? Email,string? Phone,int? Patient,string? Doctor);
public sealed record DuLieuSuaTaiKhoan(ThongTinQuanLyTaiKhoan Original,ThongTinQuanLyTaiKhoan Updated);
public sealed record AccountIssue(string Login,string Name,string Role,string? Doctor,string? Email,string? Phone);

public static class ManagedAccounts
{
    public static ThongTinQuanLyTaiKhoan Get(IClinicData d,int id)
    {
        var r=d.Query("ManagedAccount",("id",id)).First()??throw new InvalidOperationException("Không tìm thấy tài khoản.");
        return new(id,(string)r["TenDangNhap"],(string)r["TenHienThi"],(string)r["MaVaiTro"],(bool)r["DangHoatDong"],
            r.Field<string>("Email"),r.Field<string>("SoDienThoai"),r.Field<int?>("MaBenhNhan"),r.Field<string>("MaBacSi"));
    }
    public static KetQuaThaoTac LastAdmin(IClinicData d,ThongTinQuanLyTaiKhoan old,string role,bool active)
    {
        if (old.Role=="QTV" && old.Active && (!active || role!="QTV") && (int)d.Query("OtherAdmins",("id",old.Id)).Rows[0]["Total"]==0)
            return new("Quản trị viên cuối cùng",LyDo:"Phải duy trì ít nhất một quản trị viên hoạt động.");
        return new("Hợp lệ");
    }
}
