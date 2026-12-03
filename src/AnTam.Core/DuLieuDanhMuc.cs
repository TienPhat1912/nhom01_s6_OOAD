namespace AnTam;

public sealed record DuLieuChuyenKhoa(string TenChuyenKhoa, string? MoTa, bool DangHoatDong);
public sealed record ThongTinChuyenKhoa(string MaChuyenKhoa, DuLieuChuyenKhoa DuLieu)
{
    internal MucDanhMuc SangDanhMuc() => new(MaChuyenKhoa, DuLieu.TenChuyenKhoa, DuLieu.MoTa ?? "", DuLieu.DangHoatDong, null);
}

public sealed record DuLieuBacSi(string HoTen, string? MaChuyenKhoa, string? GioiThieu, bool DangHoatDong);
public sealed record ThongTinBacSi(string MaBacSi, DuLieuBacSi DuLieu, int? MaTaiKhoan)
{
    internal MucDanhMuc SangDanhMuc() => new(MaBacSi, DuLieu.HoTen, DuLieu.GioiThieu ?? "", DuLieu.DangHoatDong, DuLieu.MaChuyenKhoa);
}

public sealed record TrangThaiBacSiVaKhoa(bool BacSiHoatDong, bool ChuyenKhoaHoatDong);
public sealed record ThongTinBacSiCongKhai(string MaBacSi, string HoTen, string MaChuyenKhoa, string? GioiThieu)
{
    internal string TenChuyenKhoa { get; init; } = "";
}
