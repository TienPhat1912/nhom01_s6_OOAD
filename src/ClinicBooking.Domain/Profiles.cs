using System.Net.Mail;

namespace ClinicBooking.Domain;

public sealed record ThongTinLienHe(string Name,string? Email,string? Phone,DateOnly? Birth);
public sealed record DuLieuSuaCaNhan(ThongTinLienHe Contact);
public sealed record ThongTinBenhNhan(string Name,DateOnly? Birth);
public sealed record HoSoCaNhan(int MaTaiKhoan,string TenHienThi,string? Email,string? SoDienThoai,string MaVaiTro,string? HoTen,DateTime? NgaySinh);
public sealed record KetQuaXacThuc(TaiKhoan? TaiKhoan,string? LyDo=null);
public sealed record NghiepVuXem(string? MaBacSi=null);
public sealed record ThongTinTaiKhoanMoi(string TenDangNhap,string MatKhau,ThongTinLienHe LienHe);

public sealed record KetQuaThaoTac(string Ma,string? MaDoiTuong=null,string? LyDo=null)
{
    internal static KetQuaThaoTac Validate(Action check)
    {
        try { check(); return new("Hợp lệ"); }
        catch (InvalidOperationException e) { return new("Từ chối",LyDo:e.Message); }
    }

    public void KiemTra()
    {
        if (LyDo!=null) throw new InvalidOperationException(LyDo);
    }
}

public static class IdentityRules
{
    public static void LoginName(string login)
    {
        if (string.IsNullOrWhiteSpace(login) || login.Trim().Length>100) throw new InvalidOperationException("Tên đăng nhập bắt buộc, tối đa 100 ký tự.");
    }
    public static void Password(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length is <8 or >256) throw new InvalidOperationException("Mật khẩu cần từ 8 đến 256 ký tự.");
    }
    public static void Contact(ThongTinLienHe info,DateTime now)
    {
        if (string.IsNullOrWhiteSpace(info.Name) || info.Name.Length>120) throw new InvalidOperationException("Họ tên bắt buộc, tối đa 120 ký tự.");
        if (!string.IsNullOrWhiteSpace(info.Email) && (info.Email.Length>254 || !MailAddress.TryCreate(info.Email,out var parsed) || parsed.Address!=info.Email))
            throw new InvalidOperationException("Email không hợp lệ.");
        if (!string.IsNullOrWhiteSpace(info.Phone) && (info.Phone.Length>20 || !info.Phone.All(c=>char.IsDigit(c)||"+ -()".Contains(c))))
            throw new InvalidOperationException("Điện thoại không hợp lệ.");
        if (info.Birth>DateOnly.FromDateTime(now.AddHours(7))) throw new InvalidOperationException("Ngày sinh nằm trong tương lai.");
    }
}
public static class Audit
{
    public static void Save(IClinicData d,int user,string op,string kind,string id,string? details=null)
    {
        var log=NhatKyThaoTac.tao(new TaiKhoan {maTaiKhoan=user},op,id);
        log.loaiDoiTuong=kind; log.chiTiet=details; log.thoiDiem=d.UtcNow;
        d.Query("LogWrite",("account",user),("op",log.thaoTac),("kind",kind),("result",id),("payload",details),("request",null),("now",log.thoiDiem));
    }
}
