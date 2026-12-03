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
    public IReadOnlyList<ThayDoiQuanTriTaiKhoan> LichSuQuanTri { get; init; } = [];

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

    internal static KetQua<TaiKhoan> xacThucVaKiemTraTrangThai(Store s, string tenDangNhap, string matKhau)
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
            tenDangNhap.Trim().ToLowerInvariant()).SingleOrDefault();
        if (account == null || !KiemTra(matKhau, account.MatKhauBam))
            return KetQua<TaiKhoan>.TuChoi("Tên đăng nhập hoặc mật khẩu chưa đúng.");
        if (!account.DangHoatDong) return KetQua<TaiKhoan>.TuChoi("Tài khoản đã ngừng hoạt động.");
        return KetQua<TaiKhoan>.Dat(account with { MatKhauBam = "", LichSuQuanTri = NhatKy.LichSuQuanTriTaiKhoan(s, account.Ma) });
    }

    internal static bool kiemTraTonTai(Store s, string login) =>
        s.Count("SELECT COUNT(*) FROM TAIKHOAN WHERE TenDangNhap=@p0", login.Trim().ToLowerInvariant()) > 0;

    internal static KetQua<int> taoTaiKhoan(Store s, DuLieuDangKyTaiKhoan duLieu) =>
        KetQua<int>.ThucHien(() => LuuTaiKhoanMoi(s, duLieu, "BN"));

    internal static int LuuTaiKhoanMoi(Store s, DuLieuDangKyTaiKhoan duLieu, string vaiTro)
    {
        string login = duLieu.TenDangNhap.Trim().ToLowerInvariant();
        var (name, email, phone) = duLieu.ThongTinCaNhan;
        name = name.Trim();
        if (login.Length is 0 or > 100 || name.Length is 0 or > 120 || duLieu.MatKhau.Length < 8)
            throw new NghiepVuException("Nhập tên đăng nhập, họ tên và mật khẩu ít nhất 8 ký tự.");
        KiemTraLienHe(name, email, phone);
        if (kiemTraTonTai(s, login))
            throw new NghiepVuException("Tên đăng nhập đã được sử dụng.");
        return s.Count("""
            INSERT TAIKHOAN(MaVaiTro,TenDangNhap,MatKhauBam,TenHienThi,Email,SoDienThoai,DangHoatDong)
            OUTPUT INSERTED.MaTaiKhoan VALUES(@p0,@p1,@p2,@p3,@p4,@p5,1)
            """, vaiTro, login, Bam(duLieu.MatKhau), name, email, phone);
    }

    internal static KetQua<PhamViTruyCap> xacDinhPhamViTheoVaiTro(Store s, int nguoiThucHien, string nghiepVu)
    {
        var scope = s.Read("""
            SELECT t.MaTaiKhoan,t.MaVaiTro,n.MaBenhNhan,b.MaBacSi FROM TAIKHOAN t
            LEFT JOIN BENHNHAN n ON n.MaTaiKhoan=t.MaTaiKhoan AND t.MaVaiTro='BN'
            LEFT JOIN BACSI b ON b.MaTaiKhoan=t.MaTaiKhoan AND t.MaVaiTro='BS'
            WHERE t.MaTaiKhoan=@p0 AND t.DangHoatDong=1
            """, row => new PhamViTruyCap(row.GetInt32(0), row.GetString(1),
                row.IsDBNull(2) ? null : row.GetInt32(2), row.IsDBNull(3) ? null : row.GetString(3)), nguoiThucHien).SingleOrDefault();
        bool duQuyen = scope != null && nghiepVu switch
        {
            "DANGNHAP" => scope.VaiTro is "BN" or "BS" or "NV" or "QTV",
            "LICHHEN" => scope.VaiTro is "BN" or "BS" or "NV",
            "QUANTRI" => scope.VaiTro == "QTV",
            _ => false
        };
        return duQuyen ? KetQua<PhamViTruyCap>.Dat(scope!) :
            KetQua<PhamViTruyCap>.TuChoi("Phiên hết hạn hoặc tài khoản không có quyền thao tác.");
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

    internal static KetQua<ThongTinCaNhan> layHoSoCaNhan(Store s, int nguoiThucHien)
    {
        var item = DocDanhBa(s, nguoiThucHien).SingleOrDefault();
        return item == null ? KetQua<ThongTinCaNhan>.TuChoi("Không tìm thấy hồ sơ cá nhân.") :
            KetQua<ThongTinCaNhan>.Dat(new(item.Ten, item.Email, item.DienThoai));
    }

    internal static KetQua<ThongTinQuanLyTaiKhoan> layThongTinQuanLyTaiKhoan(Store s, int maTaiKhoan, int nguoiThucHien) =>
        KetQua<ThongTinQuanLyTaiKhoan>.ThucHien(() =>
        {
            xacDinhPhamViTheoVaiTro(s, nguoiThucHien, "QUANTRI").LayGiaTri();
            return DocThongTinQuanLy(s, maTaiKhoan);
        });

    internal static KetQua<ThongTinQuanLyTaiKhoan> layTaiKhoanVaVaiTro(Store s, int maTaiKhoan, int nguoiThucHien) =>
        layThongTinQuanLyTaiKhoan(s, maTaiKhoan, nguoiThucHien);

    private static ThongTinQuanLyTaiKhoan DocThongTinQuanLy(Store s, int maTaiKhoan) =>
        ThongTinQuanLyTaiKhoan.Tu(DocDanhBa(s, maTaiKhoan).SingleOrDefault() ??
            throw new NghiepVuException("Không tìm thấy tài khoản."));

    internal static KetQua<ThongTinCaNhan> capNhatThongTinCaNhan(Store s, int nguoiThucHien, ThongTinCaNhan thongTin) =>
        KetQua<ThongTinCaNhan>.ThucHien(() =>
        {
            var (name, email, phone) = thongTin;
            KiemTraLienHe(name, email, phone);
            s.Exec("UPDATE TAIKHOAN SET TenHienThi=@p0,Email=@p1,SoDienThoai=@p2 WHERE MaTaiKhoan=@p3",
                name.Trim(), email, phone, nguoiThucHien);
            var saved = DocThongTinQuanLy(s, nguoiThucHien);
            GhiCapNhat(s, nguoiThucHien, nguoiThucHien, "SUATK", saved.SangThongTinTaiKhoan());
            return saved.ThongTinCaNhan;
        });

    internal static bool kiemTraMatKhauHienTai(Store s, int id, string password)
    {
        var hash = s.Read("SELECT MatKhauBam FROM TAIKHOAN WHERE MaTaiKhoan=@p0", r => r.GetString(0), id).Single();
        return KiemTra(password, hash);
    }

    internal static KetQuaKiemTra doiThongTinXacThucAnToan(Store s, int nguoiThucHien, string matKhauHienTai, string matKhauMoi)
    {
        if (!kiemTraMatKhauHienTai(s, nguoiThucHien, matKhauHienTai) || matKhauMoi.Length < 8)
            return new("Kiểm tra mật khẩu hiện tại và mật khẩu mới (ít nhất 8 ký tự).");
        s.Exec("UPDATE TAIKHOAN SET MatKhauBam=@p0 WHERE MaTaiKhoan=@p1", Bam(matKhauMoi), nguoiThucHien);
        return new();
    }

    internal static KetQuaKiemTra kiemTraDangNhapDuyNhat(Store s, string tenDangNhap, int? maTaiKhoanBoQua)
    {
        string login = tenDangNhap.Trim().ToLowerInvariant();
        return login.Length is 0 or > 100 ||
            s.Count("SELECT COUNT(*) FROM TAIKHOAN WHERE TenDangNhap=@p0 AND (@p1 IS NULL OR MaTaiKhoan<>@p1)",
                login, maTaiKhoanBoQua) > 0 ? new("Tên đăng nhập trống, quá dài hoặc đã được sử dụng.") : new();
    }

    internal static KetQuaKiemTra kiemTraQuanTriCuoiCungVaVaiTro(Store s, int maTaiKhoan, string vaiTroMoi, int nguoiThucHien) =>
        KetQuaKiemTra.KiemTra(() =>
        {
            var current = layTaiKhoanVaVaiTro(s, maTaiKhoan, nguoiThucHien).LayGiaTri();
            KiemTraQuanTriCuoiCung(s, current, vaiTroMoi, current.DangHoatDong);
        });

    private static void KiemTraQuanTriCuoiCung(Store s, ThongTinQuanLyTaiKhoan before, string vaiTroMoi, bool dangHoatDong)
    {
        if (vaiTroMoi is not ("BS" or "NV" or "BN" or "QTV"))
            throw new NghiepVuException("Chọn vai trò nội bộ hợp lệ.");
        if (before is { VaiTro: "QTV", DangHoatDong: true } && (!dangHoatDong || vaiTroMoi != "QTV") &&
            s.Count("SELECT COUNT(*) FROM TAIKHOAN WHERE MaVaiTro='QTV' AND DangHoatDong=1") <= 1)
            throw new NghiepVuException("Cần giữ ít nhất một quản trị viên hoạt động.");
    }

    internal static KetQuaKiemTra kiemTraTrungPhamViVaQuanTriCuoiCung(Store s, int maTaiKhoan,
        DuLieuCapNhatTaiKhoan deXuat, int nguoiThucHien) => KetQuaKiemTra.KiemTra(() =>
        {
            var current = layThongTinQuanLyTaiKhoan(s, maTaiKhoan, nguoiThucHien).LayGiaTri();
            KiemTraQuanTriCuoiCung(s, current, current.VaiTro, deXuat.DangHoatDong);
            kiemTraDangNhapDuyNhat(s, deXuat.TenDangNhap, maTaiKhoan).XacNhan();
        });

    internal static KetQua<ThongTinQuanLyTaiKhoan> capTaiKhoanVaGanVaiTro(Store s, DuLieuCapTaiKhoan duLieu, int nguoiThucHien) =>
        KetQua<ThongTinQuanLyTaiKhoan>.ThucHien(() =>
        {
            xacDinhPhamViTheoVaiTro(s, nguoiThucHien, "QUANTRI").LayGiaTri();
            if (duLieu.VaiTro is not ("BS" or "NV" or "QTV"))
                throw new NghiepVuException("Chọn vai trò nội bộ hợp lệ.");
            kiemTraDangNhapDuyNhat(s, duLieu.ThongTinDangKy.TenDangNhap, null).XacNhan();
            if (duLieu.VaiTro == "BS") BacSi.kiemTraHoSoBacSiVaLienKetTaiKhoan(s, duLieu.MaBacSiLienKet).XacNhan();
            int id = LuuTaiKhoanMoi(s, duLieu.ThongTinDangKy, duLieu.VaiTro);
            var item = new ThongTinQuanLyTaiKhoan(id, duLieu.ThongTinDangKy.TenDangNhap,
                duLieu.ThongTinDangKy.ThongTinCaNhan, duLieu.VaiTro, true, duLieu.MaBacSiLienKet);
            LienKetHoSo(s, id, item.SangThongTinTaiKhoan());
            var saved = DocThongTinQuanLy(s, id);
            GhiCapNhat(s, nguoiThucHien, id, "CAPTK", saved.SangThongTinTaiKhoan());
            return saved;
        });

    internal static KetQua<ThongTinQuanLyTaiKhoan> capNhatNeuDuLieuVanHienHanh(Store s, int maTaiKhoan,
        ThongTinQuanLyTaiKhoan daXem, DuLieuCapNhatTaiKhoan deXuat, int nguoiThucHien) =>
        KetQua<ThongTinQuanLyTaiKhoan>.ThucHien(() =>
        {
            if (layThongTinQuanLyTaiKhoan(s, maTaiKhoan, nguoiThucHien).LayGiaTri() != daXem)
                throw new NghiepVuException("Tài khoản vừa thay đổi. Hãy tải lại trước khi lưu.");
            kiemTraTrungPhamViVaQuanTriCuoiCung(s, maTaiKhoan, deXuat, nguoiThucHien).XacNhan();
            return CapNhatQuanTri(s, nguoiThucHien, daXem with
            {
                TenDangNhap = deXuat.TenDangNhap,
                ThongTinCaNhan = deXuat.ThongTinCaNhan,
                DangHoatDong = deXuat.DangHoatDong
            }, "SUATK");
        });

    internal static KetQua<ThongTinQuanLyTaiKhoan> ganVaiTroVaGhiLichSu(Store s, ThongTinQuanLyTaiKhoan daXem,
        string vaiTroMoi, string? maBacSiLienKet, int nguoiThucHien) =>
        KetQua<ThongTinQuanLyTaiKhoan>.ThucHien(() =>
        {
            if (layTaiKhoanVaVaiTro(s, daXem.MaTaiKhoan, nguoiThucHien).LayGiaTri() != daXem)
                throw new NghiepVuException("Tài khoản vừa thay đổi. Hãy tải lại trước khi lưu.");
            kiemTraQuanTriCuoiCungVaVaiTro(s, daXem.MaTaiKhoan, vaiTroMoi, nguoiThucHien).XacNhan();
            return CapNhatQuanTri(s, nguoiThucHien, daXem with
            {
                VaiTro = vaiTroMoi,
                MaBacSiLienKet = vaiTroMoi == "BS" ? maBacSiLienKet : null
            }, "PHANQUYEN", daXem.VaiTro);
        });

    private static ThongTinQuanLyTaiKhoan CapNhatQuanTri(Store s, int actor, ThongTinQuanLyTaiKhoan item, string operation, string? vaiTroTruoc = null)
    {
        var after = item.SangThongTinTaiKhoan();
        KiemTraLienHe(after.Ten, after.Email, after.DienThoai);
        if (after.VaiTro == "BS") BacSi.kiemTraHoSoBacSiTuongUng(s, after.BacSi, item.MaTaiKhoan).XacNhan();
        s.Exec("""
            UPDATE TAIKHOAN SET TenDangNhap=@p0,TenHienThi=@p1,Email=@p2,SoDienThoai=@p3,MaVaiTro=@p4,DangHoatDong=@p5
            WHERE MaTaiKhoan=@p6
            """, after.Login.Trim().ToLowerInvariant(), after.Ten.Trim(), after.Email, after.DienThoai, after.VaiTro,
            after.HoatDong, item.MaTaiKhoan);
        LienKetHoSo(s, item.MaTaiKhoan, after);
        var saved = DocThongTinQuanLy(s, item.MaTaiKhoan);
        GhiCapNhat(s, actor, item.MaTaiKhoan, operation, saved.SangThongTinTaiKhoan(), vaiTroTruoc);
        return saved;
    }

    private static void LienKetHoSo(Store s, int id, ThongTinTaiKhoan after)
    {
        s.Exec("UPDATE BACSI SET MaTaiKhoan=NULL WHERE MaTaiKhoan=@p0", id);
        if (after.VaiTro == "BS") s.Exec("UPDATE BACSI SET MaTaiKhoan=@p0 WHERE MaBacSi=@p1", id, after.BacSi);
        if (after.VaiTro == "BN" && s.Count("SELECT COUNT(*) FROM BENHNHAN WHERE MaTaiKhoan=@p0", id) == 0)
            BenhNhan.taoHoSoBenhNhan(s, id, new(after.Ten, null)).LayGiaTri();
    }

    private static void GhiCapNhat(Store s, int actor, int id, string operation, ThongTinTaiKhoan after, string? vaiTroTruoc = null) =>
        NhatKy.Ghi(s, actor, operation, Guid.NewGuid(), JsonSerializer.Serialize(after), "TAIKHOAN", id.ToString(), id, null,
            vaiTroTruoc: vaiTroTruoc);

    internal static void KiemTraLienHe(string name, string? email, string? phone)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 120) throw new NghiepVuException("Họ tên cần từ 1 đến 120 ký tự.");
        if (!string.IsNullOrWhiteSpace(email) && (email.Length > 254 || !MailAddress.TryCreate(email, out var address) || address.Address != email))
            throw new NghiepVuException("Email chưa hợp lệ.");
        if (!string.IsNullOrWhiteSpace(phone) && (phone.Length > 20 || !phone.All(c => char.IsDigit(c) || " +-.()".Contains(c))))
            throw new NghiepVuException("Số điện thoại chưa hợp lệ.");
    }
}
