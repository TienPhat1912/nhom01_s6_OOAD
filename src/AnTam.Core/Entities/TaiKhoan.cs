using System.Net.Mail;
using System.Security.Cryptography;
using System.Text.Json;

namespace AnTam;

public sealed record TaiKhoan(int Ma, string Ten, string VaiTro)
{
    public int MaTaiKhoan => Ma;
    public string TenHienThi => Ten;
    public string TenDangNhap { get; init; } = "";
    internal string MatKhauBam { get; init; } = "";
    internal string MuoiBam => MatKhauBam.Split('$').ElementAtOrDefault(2) ?? "";
    public string? Email { get; init; }
    public string? SoDienThoai { get; init; }
    public bool DangHoatDong { get; init; }
    public IReadOnlyList<DauVetCapNhat> LichSuQuanTri { get; init; } = [];

    internal static string Bam(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 210000, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2-sha256$210000${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }
    internal static bool KiemTra(string password, string encoded)
    {
        var parts = encoded.Split('$');
        if (parts.Length != 4 || parts[0] != "pbkdf2-sha256" || !int.TryParse(parts[1], out int rounds) || rounds != 210000) return false;
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromBase64String(parts[2]), rounds, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(actual, Convert.FromBase64String(parts[3]));
    }

    internal static TaiKhoan xacThucVaKiemTraTrangThai(Store s, string login, string password)
    {
        var account = s.Read("""
            SELECT MaTaiKhoan,TenHienThi,MaVaiTro,MatKhauBam,DangHoatDong,TenDangNhap,Email,SoDienThoai
            FROM TAIKHOAN WHERE TenDangNhap=@p0
            """, r => new TaiKhoan(r.GetInt32(0), r.GetString(1), r.GetString(2))
            {
                MatKhauBam = r.GetString(3),
                DangHoatDong = r.GetBoolean(4),
                TenDangNhap = r.GetString(5),
                Email = r.IsDBNull(6) ? null : r.GetString(6),
                SoDienThoai = r.IsDBNull(7) ? null : r.GetString(7)
            },
            login.Trim().ToLowerInvariant()).SingleOrDefault();
        if (account == null || !KiemTra(password, account.MatKhauBam)) throw new NghiepVuException("Tên đăng nhập hoặc mật khẩu chưa đúng.");
        if (!account.DangHoatDong) throw new NghiepVuException("Tài khoản đã ngừng hoạt động.");
        return account with { MatKhauBam = "", LichSuQuanTri = NhatKy.LichSu(s, "TAIKHOAN", account.Ma.ToString()) };
    }

    internal static bool kiemTraTonTai(Store s, string login) =>
        s.Count("SELECT COUNT(*) FROM TAIKHOAN WHERE TenDangNhap=@p0", login.Trim().ToLowerInvariant()) > 0;

    internal static int taoTaiKhoan(Store s, string login, string password, string name, string role, string? email = null, string? phone = null)
    {
        login = login.Trim().ToLowerInvariant();
        name = name.Trim();
        if (login.Length is 0 or > 100 || name.Length is 0 or > 120 || password.Length < 8)
            throw new NghiepVuException("Nhập tên đăng nhập, họ tên và mật khẩu ít nhất 8 ký tự.");
        if (kiemTraTonTai(s, login))
            throw new NghiepVuException("Tên đăng nhập đã được sử dụng.");
        return s.Count("""
            INSERT TAIKHOAN(MaVaiTro,TenDangNhap,MatKhauBam,TenHienThi,Email,SoDienThoai,DangHoatDong)
            OUTPUT INSERTED.MaTaiKhoan VALUES(@p0,@p1,@p2,@p3,@p4,@p5,1)
            """, role, login, Bam(password), name, email, phone);
    }

    internal static PhamViTruyCap xacDinhPhamViTheoVaiTro(Store s, TaiKhoan account, string[] roles)
    {
        KiemTraQuyenHienHanh(s, account, roles);
        int? patient = account.VaiTro == "BN" ? s.Read("SELECT MaBenhNhan FROM BENHNHAN WHERE MaTaiKhoan=@p0",
            row => (int?)row.GetInt32(0), account.Ma).SingleOrDefault() : null;
        string? doctor = account.VaiTro == "BS" ? s.Read("SELECT MaBacSi FROM BACSI WHERE MaTaiKhoan=@p0",
            row => row.GetString(0), account.Ma).SingleOrDefault() : null;
        return new(account.Ma, account.VaiTro, patient, doctor);
    }

    internal static void KiemTraQuyenHienHanh(Store s, TaiKhoan account, string[] roles)
    {
        if (!roles.Contains(account.VaiTro) ||
            s.Count("SELECT COUNT(*) FROM TAIKHOAN WHERE MaTaiKhoan=@p0 AND MaVaiTro=@p1 AND DangHoatDong=1", account.Ma, account.VaiTro) != 1)
            throw new NghiepVuException("Phiên hết hạn hoặc tài khoản không có quyền thao tác.");
    }

    internal static List<ThongTinTaiKhoan> DocDanhBa(Store s, int? id) => s.Read("""
        SELECT t.MaTaiKhoan,t.TenDangNhap,t.TenHienThi,COALESCE(t.Email,''),COALESCE(t.SoDienThoai,''),t.MaVaiTro,t.DangHoatDong,b.MaBacSi
        FROM TAIKHOAN t LEFT JOIN BACSI b ON b.MaTaiKhoan=t.MaTaiKhoan WHERE @p0 IS NULL OR t.MaTaiKhoan=@p0 ORDER BY t.TenDangNhap
        """, r => new ThongTinTaiKhoan(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4),
            r.GetString(5), r.GetBoolean(6), r.IsDBNull(7) ? null : r.GetString(7)), id);

    internal static ThongTinTaiKhoan layHoSoCaNhan(Store s, int owner) =>
        DocDanhBa(s, owner).Single();

    internal static ThongTinTaiKhoan? layThongTinQuanLyTaiKhoan(Store s, int id) =>
        DocDanhBa(s, id).SingleOrDefault();

    internal static ThongTinTaiKhoan? layTaiKhoanVaVaiTro(Store s, int id) =>
        layThongTinQuanLyTaiKhoan(s, id);

    internal static int capNhatThongTinCaNhan(Store s, int owner, ThongTinTaiKhoan? before, ThongTinTaiKhoan after)
    {
        if (before == null || before.Ma != owner || after != before with { Ten = after.Ten, Email = after.Email, DienThoai = after.DienThoai })
            throw new NghiepVuException("Thông tin nằm ngoài phạm vi hồ sơ.");
        if (layHoSoCaNhan(s, owner) != before)
            throw new NghiepVuException("Tài khoản vừa thay đổi. Hãy tải lại trước khi lưu.");
        KiemTraLienHe(after.Ten, after.Email, after.DienThoai);
        s.Exec("UPDATE TAIKHOAN SET TenHienThi=@p0,Email=@p1,SoDienThoai=@p2 WHERE MaTaiKhoan=@p3",
            after.Ten.Trim(), after.Email, after.DienThoai, owner);
        GhiCapNhat(s, owner, owner, "SUATK", after);
        return owner;
    }

    internal static bool kiemTraMatKhauHienTai(Store s, int id, string password)
    {
        var hash = s.Read("SELECT MatKhauBam FROM TAIKHOAN WHERE MaTaiKhoan=@p0", r => r.GetString(0), id).Single();
        return KiemTra(password, hash);
    }

    internal static int doiThongTinXacThucAnToan(Store s, int id, string old, string value)
    {
        if (!kiemTraMatKhauHienTai(s, id, old) || value.Length < 8)
            throw new NghiepVuException("Kiểm tra mật khẩu hiện tại và mật khẩu mới (ít nhất 8 ký tự).");
        return s.Exec("UPDATE TAIKHOAN SET MatKhauBam=@p0 WHERE MaTaiKhoan=@p1", Bam(value), id);
    }

    internal static string kiemTraDangNhapDuyNhat(Store s, string login, int except = 0)
    {
        login = login.Trim().ToLowerInvariant();
        if (login.Length is 0 or > 100 || s.Count("SELECT COUNT(*) FROM TAIKHOAN WHERE TenDangNhap=@p0 AND MaTaiKhoan<>@p1", login, except) > 0)
            throw new NghiepVuException("Tên đăng nhập trống, quá dài hoặc đã được sử dụng.");
        return login;
    }

    internal static void kiemTraQuanTriCuoiCungVaVaiTro(Store s, ThongTinTaiKhoan? before, ThongTinTaiKhoan after)
    {
        if (after.VaiTro is not ("BS" or "NV" or "BN" or "QTV") || (before == null && after.VaiTro == "BN"))
            throw new NghiepVuException("Chọn vai trò nội bộ hợp lệ.");
        if (before is { VaiTro: "QTV", HoatDong: true } && (!after.HoatDong || after.VaiTro != "QTV") &&
            s.Count("SELECT COUNT(*) FROM TAIKHOAN WHERE MaVaiTro='QTV' AND DangHoatDong=1") <= 1)
            throw new NghiepVuException("Cần giữ ít nhất một quản trị viên hoạt động.");
    }

    internal static string kiemTraTrungPhamViVaQuanTriCuoiCung(Store s, ThongTinTaiKhoan before, ThongTinTaiKhoan after)
    {
        if (after.Ma != before.Ma || layTaiKhoanVaVaiTro(s, before.Ma) != before)
            throw new NghiepVuException("Tài khoản vừa thay đổi. Hãy tải lại trước khi lưu.");
        kiemTraQuanTriCuoiCungVaVaiTro(s, before, after);
        return kiemTraDangNhapDuyNhat(s, after.Login, before.Ma);
    }

    internal static int capTaiKhoanVaGanVaiTro(Store s, int actor, ThongTinTaiKhoan after, string password)
    {
        KiemTraLienHe(after.Ten, after.Email, after.DienThoai);
        kiemTraQuanTriCuoiCungVaVaiTro(s, null, after);
        var login = kiemTraDangNhapDuyNhat(s, after.Login);
        if (after.VaiTro == "BS") BacSi.kiemTraHoSoBacSiVaLienKetTaiKhoan(s, after.BacSi);
        int id = taoTaiKhoan(s, login, password, after.Ten, after.VaiTro, after.Email, after.DienThoai);
        LienKetHoSo(s, id, after);
        GhiCapNhat(s, actor, id, "CAPTK", after);
        return id;
    }

    internal static int capNhatNeuDuLieuVanHienHanh(Store s, int actor, ThongTinTaiKhoan before, ThongTinTaiKhoan after) =>
        CapNhatQuanTri(s, actor, before, after, "SUATK");

    internal static int ganVaiTroVaGhiLichSu(Store s, int actor, ThongTinTaiKhoan before, ThongTinTaiKhoan after) =>
        CapNhatQuanTri(s, actor, before, after, "PHANQUYEN");

    private static int CapNhatQuanTri(Store s, int actor, ThongTinTaiKhoan before, ThongTinTaiKhoan after, string operation)
    {
        KiemTraLienHe(after.Ten, after.Email, after.DienThoai);
        var login = kiemTraTrungPhamViVaQuanTriCuoiCung(s, before, after);
        if (after.VaiTro == "BS") BacSi.kiemTraHoSoBacSiTuongUng(s, after.BacSi, before.Ma);
        s.Exec("""
            UPDATE TAIKHOAN SET TenDangNhap=@p0,TenHienThi=@p1,Email=@p2,SoDienThoai=@p3,MaVaiTro=@p4,DangHoatDong=@p5
            WHERE MaTaiKhoan=@p6
            """, login, after.Ten.Trim(), after.Email, after.DienThoai, after.VaiTro, after.HoatDong, before.Ma);
        LienKetHoSo(s, before.Ma, after);
        GhiCapNhat(s, actor, before.Ma, operation, after);
        return before.Ma;
    }

    private static void LienKetHoSo(Store s, int id, ThongTinTaiKhoan after)
    {
        s.Exec("UPDATE BACSI SET MaTaiKhoan=NULL WHERE MaTaiKhoan=@p0", id);
        if (after.VaiTro == "BS") s.Exec("UPDATE BACSI SET MaTaiKhoan=@p0 WHERE MaBacSi=@p1", id, after.BacSi);
        if (after.VaiTro == "BN" && s.Count("SELECT COUNT(*) FROM BENHNHAN WHERE MaTaiKhoan=@p0", id) == 0)
            BenhNhan.taoHoSoBenhNhan(s, id, after.Ten, null);
    }

    private static void GhiCapNhat(Store s, int actor, int id, string operation, ThongTinTaiKhoan after) =>
        NhatKy.Ghi(s, actor, operation, Guid.NewGuid(), JsonSerializer.Serialize(after), "TAIKHOAN", id.ToString(), id, null);

    internal static void KiemTraLienHe(string name, string? email, string? phone)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 120) throw new NghiepVuException("Họ tên cần từ 1 đến 120 ký tự.");
        if (!string.IsNullOrWhiteSpace(email) && (email.Length > 254 || !MailAddress.TryCreate(email, out var address) || address.Address != email))
            throw new NghiepVuException("Email chưa hợp lệ.");
        if (!string.IsNullOrWhiteSpace(phone) && (phone.Length > 20 || !phone.All(c => char.IsDigit(c) || " +-.()".Contains(c))))
            throw new NghiepVuException("Số điện thoại chưa hợp lệ.");
    }
}
