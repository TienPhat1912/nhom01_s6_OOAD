using System.Data;
using System.Net.Mail;

namespace ClinicBooking.Domain;

public sealed record PersonalInfo(string Name,string? Email,string? Phone,DateOnly? Birth);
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
    public static void Contact(PersonalInfo info,DateTime now)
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
public sealed partial class NhatKyThaoTac
{
    public static NhatKyThaoTac tao(TaiKhoan nguoi,string thaoTac,string maDoiTuong) =>
        new() {maTaiKhoan=nguoi.maTaiKhoan,thaoTac=thaoTac,maDoiTuong=maDoiTuong,thoiDiem=DateTime.UtcNow};
    public bool khopYeuCau(string ma) => maYeuCau!=null && maYeuCau==ma;
}
public sealed partial class BenhNhan
{
    public void capNhatHoTen(string hoTen) => this.hoTen=hoTen.Trim();
    public void capNhatNgaySinh(DateOnly? ngaySinh) => this.ngaySinh=ngaySinh;
}
public sealed partial class TaiKhoan
{
    public void capNhatLienHe(string? email,string? sdt)
    {
        this.email=string.IsNullOrWhiteSpace(email)?null:email.Trim();
        soDienThoai=string.IsNullOrWhiteSpace(sdt)?null:sdt.Trim();
    }
    public void doiMatKhau(string bamMoi) => matKhauBam=bamMoi;
    public void ganVaiTro(VaiTro vaiTro) => maVaiTro=vaiTro.maVaiTro;
    public void ngungHoatDong() => dangHoatDong=false;
    public static bool kiemTraTonTai(IClinicData d,string username) => d.Query("AccountByLogin",("login",username.Trim().ToLowerInvariant())).Rows.Count>0;
    public static int taoTaiKhoan(IClinicData d,string login,string hash,string role,PersonalInfo info) =>
        d.Query("AddAccount",("role",role),("login",login.Trim().ToLowerInvariant()),("hash",hash),("name",info.Name.Trim()),("email",info.Email),("phone",info.Phone)).Rows[0].Field<int>("MaTaiKhoan");
    public static DataRow layHoSoCaNhan(IClinicData d,int account) => d.Query("Profile",("account",account)).First() ?? throw new InvalidOperationException("Không tìm thấy hồ sơ.");
    public static void capNhatThongTinCaNhan(IClinicData d,int account,PersonalInfo info)
    {
        var model=new TaiKhoan {maTaiKhoan=account}; model.capNhatLienHe(info.Email,info.Phone);
        var patient=new BenhNhan(); patient.capNhatHoTen(info.Name); patient.capNhatNgaySinh(info.Birth);
        d.Query("UpdateProfile",("account",account),("name",patient.hoTen),("email",model.email),("phone",model.soDienThoai),("birth",patient.ngaySinh));
    }
    public static bool kiemTraMatKhauHienTai(IClinicData d,int account,string current) =>
        d.VerifyPassword(current,d.Query("CurrentPassword",("account",account)).Rows[0].Field<string>("MatKhauBam")!);
    public static void doiThongTinXacThucAnToan(IClinicData d,int account,string password)
    {
        var model=new TaiKhoan(); model.doiMatKhau(d.HashPassword(password));
        d.Query("UpdatePassword",("account",account),("hash",model.matKhauBam));
    }
}
public static class HoSoBenhNhan
{
    public static int taoHoSoBenhNhan(IClinicData d,int account,PersonalInfo info) =>
        d.Query("AddPatient",("account",account),("name",info.Name.Trim()),("birth",info.Birth)).Rows[0].Field<int>("MaBenhNhan");
}
