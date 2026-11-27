namespace ClinicBooking.Domain;

public sealed partial class SuKienLichHen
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
}
