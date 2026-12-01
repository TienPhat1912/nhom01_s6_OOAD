namespace ClinicBooking.Domain;

public sealed class SuKienLichHen
{
    public int maSuKien { get; set; }
    public int maLichHen { get; set; }
    public int maTaiKhoan { get; set; }
    public string loaiSuKien { get; set; } = string.Empty;
    public DateTime thoiDiem { get; set; }
    public TrangThaiLichHen? trangThaiTruoc { get; set; }
    public TrangThaiLichHen trangThaiSau { get; set; }
    public int? maKhungGioTruoc { get; set; }
    public int? maKhungGioSau { get; set; }
    public string? lyDo { get; set; }

    public static SuKienLichHen tao(LichHen lh,TaiKhoan nguoi,string loai,KhungGio? truoc) =>
        new() {maLichHen=lh.maLichHen,maTaiKhoan=nguoi.maTaiKhoan,loaiSuKien=loai,
            trangThaiTruoc=loai=="DAT"?null:TrangThaiLichHen.DaXacNhan,trangThaiSau=lh.trangThai,maKhungGioTruoc=truoc?.maKhungGio,
            maKhungGioSau=loai=="HUY"?null:lh.maKhungGio,thoiDiem=DateTime.UtcNow};

    public bool laThayDoiKhungGio() => loaiSuKien=="DOI" && maKhungGioTruoc!=maKhungGioSau;
}
