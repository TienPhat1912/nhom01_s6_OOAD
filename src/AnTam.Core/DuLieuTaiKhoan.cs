namespace AnTam;

public sealed record ThongTinCaNhan(string TenHienThi, string? Email, string? SoDienThoai);

public sealed record DuLieuDangKyTaiKhoan(string TenDangNhap, string MatKhau, ThongTinCaNhan ThongTinCaNhan);

public sealed record DuLieuCapTaiKhoan(DuLieuDangKyTaiKhoan ThongTinDangKy, string VaiTro, string? MaBacSiLienKet);

public sealed record DuLieuCapNhatTaiKhoan(string TenDangNhap, ThongTinCaNhan ThongTinCaNhan, bool DangHoatDong);
public sealed record ThayDoiQuanTriTaiKhoan(DauVetCapNhat DauVet, string? VaiTroTruoc, string? VaiTroSau);

public sealed record ThongTinQuanLyTaiKhoan(int MaTaiKhoan, string TenDangNhap, ThongTinCaNhan ThongTinCaNhan,
    string VaiTro, bool DangHoatDong, string? MaBacSiLienKet)
{
    internal static ThongTinQuanLyTaiKhoan Tu(ThongTinTaiKhoan item) =>
        new(item.Ma, item.Login, new(item.Ten, item.Email, item.DienThoai), item.VaiTro, item.HoatDong, item.BacSi);

    internal ThongTinTaiKhoan SangThongTinTaiKhoan() => new(MaTaiKhoan, TenDangNhap, ThongTinCaNhan.TenHienThi,
        ThongTinCaNhan.Email ?? "", ThongTinCaNhan.SoDienThoai ?? "", VaiTro, DangHoatDong, MaBacSiLienKet);
}
