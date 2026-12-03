using System.Security.Cryptography;

namespace AnTam;

public sealed record TaiKhoan(int Ma, string Ten, string VaiTro)
{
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
        var row = s.Read("SELECT MaTaiKhoan,TenHienThi,MaVaiTro,MatKhauBam,DangHoatDong FROM TAIKHOAN WHERE TenDangNhap=@p0",
            r => (Account: new TaiKhoan(r.GetInt32(0), r.GetString(1), r.GetString(2)), Hash: r.GetString(3), Active: r.GetBoolean(4)),
            login.Trim().ToLowerInvariant()).SingleOrDefault();
        if (row.Account == null || !KiemTra(password, row.Hash)) throw new NghiepVuException("Tên đăng nhập hoặc mật khẩu chưa đúng.");
        if (!row.Active) throw new NghiepVuException("Tài khoản đã ngừng hoạt động.");
        return row.Account;
    }
    internal static int taoTaiKhoan(Store s, string login, string password, string name, string role, string? email = null, string? phone = null)
    {
        login = login.Trim().ToLowerInvariant();
        name = name.Trim();
        if (login.Length is 0 or > 100 || name.Length is 0 or > 120 || password.Length < 8)
            throw new NghiepVuException("Nhập tên đăng nhập, họ tên và mật khẩu ít nhất 8 ký tự.");
        if (s.Count("SELECT COUNT(*) FROM TAIKHOAN WHERE TenDangNhap=@p0", login) > 0)
            throw new NghiepVuException("Tên đăng nhập đã được sử dụng.");
        return s.Count("""
            INSERT TAIKHOAN(MaVaiTro,TenDangNhap,MatKhauBam,TenHienThi,Email,SoDienThoai,DangHoatDong)
            OUTPUT INSERTED.MaTaiKhoan VALUES(@p0,@p1,@p2,@p3,@p4,@p5,1)
            """, role, login, Bam(password), name, email, phone);
    }
}

public sealed class PhienDangNhap
{
    public TaiKhoan TaiKhoan { get; }
    private readonly DateTime expires;
    private bool ended;
    private PhienDangNhap(TaiKhoan user, DateTime now) { TaiKhoan = user; expires = now.AddHours(8); }
    internal static PhienDangNhap thietLapPhien(TaiKhoan user, DateTime now) => new(user, now);
    public void DangXuat() => ended = true;
    internal void KiemTra(Store s, params string[] roles)
    {
        if (ended || s.UtcNow() >= expires || !roles.Contains(TaiKhoan.VaiTro) ||
            s.Count("SELECT COUNT(*) FROM TAIKHOAN WHERE MaTaiKhoan=@p0 AND MaVaiTro=@p1 AND DangHoatDong=1", TaiKhoan.Ma, TaiKhoan.VaiTro) != 1)
            throw new NghiepVuException("Phiên hết hạn hoặc tài khoản không có quyền thao tác.");
    }
}

public sealed record BenhNhan(int Ma, string HoTen, string PhanBiet)
{
    public override string ToString() => $"{HoTen} · BN{Ma} {PhanBiet}";
    internal static int taoHoSoBenhNhan(Store s, int account, string name, DateOnly? birth) =>
        s.Count("INSERT BENHNHAN(MaTaiKhoan,HoTen,NgaySinh) OUTPUT INSERTED.MaBenhNhan VALUES(@p0,@p1,@p2)", account, name.Trim(), birth);
}

public sealed partial class PhongKham(Database db)
{
    public PhienDangNhap DangNhap(string login, string password) => db.Run(s =>
        PhienDangNhap.thietLapPhien(TaiKhoan.xacThucVaKiemTraTrangThai(s, login, password), s.UtcNow()));

    public void DangKy(string login, string password, string name, DateOnly? birth, string? email = null, string? phone = null) => db.Run(s =>
    {
        if (birth > GioKham.HomNay) throw new NghiepVuException("Ngày sinh vượt quá hôm nay.");
        KiemTraLienHe(name, email, phone);
        var id = TaiKhoan.taoTaiKhoan(s, login, password, name, "BN", email, phone);
        return BenhNhan.taoHoSoBenhNhan(s, id, name, birth);
    }, true);

    public List<BenhNhan> BenhNhanDuocChon(PhienDangNhap session, string search = "") => db.Run(s =>
    {
        session.KiemTra(s, "BN", "NV");
        return s.Read("""
            SELECT b.MaBenhNhan,b.HoTen,CONCAT(CONVERT(varchar(10),b.NgaySinh,103),'  ',a.SoDienThoai)
            FROM BENHNHAN b JOIN TAIKHOAN a ON a.MaTaiKhoan=b.MaTaiKhoan
            WHERE (@p0='NV' OR b.MaTaiKhoan=@p1) AND (b.HoTen LIKE '%'+@p2+'%' OR CONVERT(nvarchar(20),b.MaBenhNhan)=@p2 OR a.SoDienThoai=@p2)
            ORDER BY b.HoTen,b.MaBenhNhan
            """, r => new BenhNhan(r.GetInt32(0), r.GetString(1), r.GetString(2)), session.TaiKhoan.VaiTro, session.TaiKhoan.Ma, search.Trim());
    });
}
