using System.Net.Mail;
using System.Text.Json;

namespace AnTam;

public sealed record ThongTinTaiKhoan(int Ma, string Login, string Ten, string Email, string DienThoai, string VaiTro, bool HoatDong, string? BacSi)
{
    public override string ToString() => $"{Login} · {Ten} · {VaiTro} · {(HoatDong ? "Hoạt động" : "Ngừng hoạt động")}";
}
public sealed record MucDanhMuc(string Ma, string Ten, string MoTa, bool HoatDong, string? Khoa)
{
    public override string ToString() => $"{Ma} · {Ten} · {(HoatDong ? "Hoạt động" : "Ngừng hoạt động")}";
}

public sealed partial class PhongKham
{
    static List<ThongTinTaiKhoan> TaiKhoanTrongPhamVi(Store s, int? id) => s.Read("""
        SELECT t.MaTaiKhoan,t.TenDangNhap,t.TenHienThi,COALESCE(t.Email,''),COALESCE(t.SoDienThoai,''),t.MaVaiTro,t.DangHoatDong,b.MaBacSi
        FROM TAIKHOAN t LEFT JOIN BACSI b ON b.MaTaiKhoan=t.MaTaiKhoan WHERE @p0 IS NULL OR t.MaTaiKhoan=@p0 ORDER BY t.TenDangNhap
        """, r => new ThongTinTaiKhoan(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4), r.GetString(5), r.GetBoolean(6), r.IsDBNull(7) ? null : r.GetString(7)), id);
    public List<ThongTinTaiKhoan> DanhBa(PhienDangNhap session, bool personal = false) => db.Run(s =>
    {
        session.KiemTra(s, personal ? ["QTV", "BN", "BS", "NV"] : ["QTV"]);
        return TaiKhoanTrongPhamVi(s, personal ? session.TaiKhoan.Ma : null);
    });
    internal static void KiemTraLienHe(string name, string? email, string? phone)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 120) throw new NghiepVuException("Họ tên cần từ 1 đến 120 ký tự.");
        if (!string.IsNullOrWhiteSpace(email) && (email.Length > 254 || !MailAddress.TryCreate(email, out var address) || address.Address != email))
            throw new NghiepVuException("Email chưa hợp lệ.");
        if (!string.IsNullOrWhiteSpace(phone) && (phone.Length > 20 || !phone.All(c => char.IsDigit(c) || " +-.()".Contains(c))))
            throw new NghiepVuException("Số điện thoại chưa hợp lệ.");
    }
    public void DoiMatKhau(PhienDangNhap session, string old, string value) => db.Run(s =>
    {
        session.KiemTra(s, "QTV", "BN", "BS", "NV");
        var id = session.TaiKhoan.Ma;
        var encoded = s.Read("SELECT MatKhauBam FROM TAIKHOAN WHERE MaTaiKhoan=@p0", r => r.GetString(0), id).Single();
        if (!TaiKhoan.KiemTra(old, encoded) || value.Length < 8) throw new NghiepVuException("Kiểm tra mật khẩu hiện tại và mật khẩu mới (ít nhất 8 ký tự).");
        return s.Exec("UPDATE TAIKHOAN SET MatKhauBam=@p0 WHERE MaTaiKhoan=@p1", TaiKhoan.Bam(value), id);
    }, true);
    public int LuuTaiKhoan(PhienDangNhap session, ThongTinTaiKhoan? before, ThongTinTaiKhoan after, string? password, bool personal = false) => db.Run(s =>
    {
        if (personal)
        {
            session.KiemTra(s, "QTV", "BN", "BS", "NV");
            if (before == null || before.Ma != session.TaiKhoan.Ma || after != before with { Ten = after.Ten, Email = after.Email, DienThoai = after.DienThoai })
                throw new NghiepVuException("Thông tin nằm ngoài phạm vi hồ sơ.");
        }
        else session.KiemTra(s, "QTV");
        KiemTraLienHe(after.Ten, after.Email, after.DienThoai);
        if (before != null && (after.Ma != before.Ma || TaiKhoanTrongPhamVi(s, before.Ma).SingleOrDefault() != before))
            throw new NghiepVuException("Tài khoản vừa thay đổi. Hãy tải lại trước khi lưu.");
        if (after.VaiTro is not ("BS" or "NV" or "BN" or "QTV") || (before == null && after.VaiTro == "BN")) throw new NghiepVuException("Chọn vai trò nội bộ hợp lệ.");
        if (before is { VaiTro: "QTV", HoatDong: true } && (!after.HoatDong || after.VaiTro != "QTV") && s.Count("SELECT COUNT(*) FROM TAIKHOAN WHERE MaVaiTro='QTV' AND DangHoatDong=1") <= 1)
            throw new NghiepVuException("Cần giữ ít nhất một quản trị viên hoạt động.");
        int id = before?.Ma ?? 0;
        var login = after.Login.Trim().ToLowerInvariant();
        if (login.Length is 0 or > 100 || s.Count("SELECT COUNT(*) FROM TAIKHOAN WHERE TenDangNhap=@p0 AND MaTaiKhoan<>@p1", login, id) > 0)
            throw new NghiepVuException("Tên đăng nhập trống, quá dài hoặc đã được sử dụng.");
        if (after.VaiTro == "BS" && s.Count("SELECT COUNT(*) FROM BACSI WHERE MaBacSi=@p0 AND (MaTaiKhoan IS NULL OR MaTaiKhoan=@p1)", after.BacSi, id) != 1)
            throw new NghiepVuException("Chọn hồ sơ bác sĩ có thể liên kết.");
        if (before == null) id = TaiKhoan.taoTaiKhoan(s, login, password ?? "", after.Ten, after.VaiTro, after.Email, after.DienThoai);
        else s.Exec("UPDATE TAIKHOAN SET TenDangNhap=@p0,TenHienThi=@p1,Email=@p2,SoDienThoai=@p3,MaVaiTro=@p4,DangHoatDong=@p5 WHERE MaTaiKhoan=@p6",
            login, after.Ten.Trim(), after.Email, after.DienThoai, after.VaiTro, after.HoatDong, id);
        if (!personal)
        {
            s.Exec("UPDATE BACSI SET MaTaiKhoan=NULL WHERE MaTaiKhoan=@p0", id);
            if (after.VaiTro == "BS") s.Exec("UPDATE BACSI SET MaTaiKhoan=@p0 WHERE MaBacSi=@p1", id, after.BacSi);
            if (after.VaiTro == "BN" && s.Count("SELECT COUNT(*) FROM BENHNHAN WHERE MaTaiKhoan=@p0", id) == 0)
                BenhNhan.taoHoSoBenhNhan(s, id, after.Ten, null);
        }
        NhatKy.Ghi(s, session.TaiKhoan.Ma, before == null ? "CAPTK" : before.VaiTro == after.VaiTro ? "SUATK" : "PHANQUYEN", Guid.NewGuid(), JsonSerializer.Serialize(after), "TAIKHOAN", id.ToString(), id, null);
        return id;
    }, true);

    static List<MucDanhMuc> DocDanhMuc(Store s, bool doctors) => doctors ?
        s.Read("SELECT MaBacSi,HoTen,COALESCE(GioiThieu,''),DangHoatDong,MaChuyenKhoa FROM BACSI ORDER BY HoTen",
            r => new MucDanhMuc(r.GetString(0), r.GetString(1), r.GetString(2), r.GetBoolean(3), r.GetString(4))) :
        s.Read("SELECT MaChuyenKhoa,TenChuyenKhoa,COALESCE(MoTa,''),DangHoatDong FROM CHUYENKHOA ORDER BY TenChuyenKhoa",
            r => new MucDanhMuc(r.GetString(0), r.GetString(1), r.GetString(2), r.GetBoolean(3), null));
    public List<MucDanhMuc> DanhMuc(PhienDangNhap session, bool doctors) => db.Run(s => { session.KiemTra(s, "QTV"); return DocDanhMuc(s, doctors); });
    public string LuuDanhMuc(PhienDangNhap session, bool doctors, MucDanhMuc? before, MucDanhMuc after, bool apply) => db.Run(s =>
    {
        session.KiemTra(s, "QTV");
        if (after.Ma.Trim().Length is 0 or > 20 || after.Ten.Trim().Length is 0 or > 120) throw new NghiepVuException("Kiểm tra mã và tên danh mục.");
        var current = DocDanhMuc(s, doctors).SingleOrDefault(x => string.Equals(x.Ma, after.Ma, StringComparison.OrdinalIgnoreCase));
        if (current != before || (before != null && before.Ma != after.Ma)) throw new NghiepVuException("Mã đã tồn tại hoặc dữ liệu đã thay đổi. Hãy tải lại.");
        if (doctors && (before == null || after.Khoa != before.Khoa || after.HoatDong) && s.Count("SELECT COUNT(*) FROM CHUYENKHOA WHERE MaChuyenKhoa=@p0 AND DangHoatDong=1", after.Khoa) != 1)
            throw new NghiepVuException("Chọn chuyên khoa đang hoạt động.");
        bool impact = before != null && ((before.HoatDong && !after.HoatDong) || before.Khoa != after.Khoa);
        int shifts = 0;
        if (impact)
        {
            const string scope = "((@p0=1 AND b.MaBacSi=@p1) OR (@p0=0 AND b.MaChuyenKhoa=@p1))";
            shifts = s.Count("SELECT COUNT(*) FROM CATHEONGAY c JOIN BACSI b ON b.MaBacSi=c.MaBacSi WHERE c.KetThuc>SYSUTCDATETIME() AND " + scope, doctors, after.Ma);
            var blocks = s.Read("""
                SELECT DISTINCT l.MaLichHen FROM LICHHEN l JOIN KHUNGGIO k ON k.MaKhungGio=l.MaKhungGio
                JOIN CATHEONGAY c ON c.MaCaNgay=k.MaCaNgay JOIN BACSI b ON b.MaBacSi=c.MaBacSi
                WHERE l.TrangThai IN ('XACNHAN','TIEPNHAN') AND k.KetThuc>SYSUTCDATETIME() AND
                """ + " " + scope, r => r.GetInt32(0), doctors, after.Ma);
            if (blocks.Count > 0) throw new NghiepVuException("Lịch bị ảnh hưởng: " + string.Join(", ", blocks.Select(x => "LH" + x)));
        }
        if (apply)
        {
            if (doctors)
            {
                if (before == null) s.Exec("INSERT BACSI VALUES(@p0,@p1,NULL,@p2,@p3,@p4)", after.Ma, after.Khoa, after.Ten, after.MoTa, after.HoatDong);
                else s.Exec("UPDATE BACSI SET MaChuyenKhoa=@p1,HoTen=@p2,GioiThieu=@p3,DangHoatDong=@p4 WHERE MaBacSi=@p0", after.Ma, after.Khoa, after.Ten, after.MoTa, after.HoatDong);
            }
            else
            {
                if (before == null) s.Exec("INSERT CHUYENKHOA VALUES(@p0,@p1,@p2,@p3)", after.Ma, after.Ten, after.MoTa, after.HoatDong);
                else s.Exec("UPDATE CHUYENKHOA SET TenChuyenKhoa=@p1,MoTa=@p2,DangHoatDong=@p3 WHERE MaChuyenKhoa=@p0", after.Ma, after.Ten, after.MoTa, after.HoatDong);
            }
            if (impact && !after.HoatDong) s.Exec("""
                UPDATE q SET DangApDung=0 FROM QUYTACLICH q JOIN BACSI b ON b.MaBacSi=q.MaBacSi
                WHERE q.DangApDung=1 AND ((@p0=1 AND b.MaBacSi=@p1) OR (@p0=0 AND b.MaChuyenKhoa=@p1))
                """, doctors, after.Ma);
            NhatKy.Ghi(s, session.TaiKhoan.Ma, before == null ? "THEM" : "CAPNHAT", Guid.NewGuid(), JsonSerializer.Serialize(after), doctors ? "BACSI" : "CHUYENKHOA", after.Ma, 1, null);
        }
        return $"{after.Ma} · {after.Ten}\n{(after.HoatDong ? "Hoạt động" : "Ngừng hoạt động")}\nCa làm việc liên quan: {shifts}";
    }, apply);
}
