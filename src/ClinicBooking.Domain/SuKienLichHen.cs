namespace ClinicBooking.Domain;

public sealed class SuKienLichHen
{
    public int maSuKien { get; set; }
    public int maLichHen { get; set; }
    public int maTaiKhoan { get; set; }
    public string loaiSuKien { get; set; } = string.Empty;
    public DateTime thoiDiem { get; set; }
    public string? trangThaiTruoc { get; set; }
    public string trangThaiSau { get; set; } = string.Empty;
    public int? maKhungGioTruoc { get; set; }
    public int? maKhungGioSau { get; set; }
    public string? lyDo { get; set; }

    public static SuKienLichHen tao(LichHen lh,TaiKhoan nguoi,string loai,KhungGio? truoc) =>
        new() {maLichHen=lh.maLichHen,maTaiKhoan=nguoi.maTaiKhoan,loaiSuKien=loai,
            trangThaiTruoc=loai=="DAT"?null:"Đã xác nhận",trangThaiSau=lh.trangThai,maKhungGioTruoc=truoc?.maKhungGio,
            maKhungGioSau=loai=="HUY"?null:lh.maKhungGio,thoiDiem=DateTime.UtcNow};

    public bool laThayDoiKhungGio() => loaiSuKien=="DOI" && maKhungGioTruoc!=maKhungGioSau;
}
