namespace ClinicBooking.Domain;

public sealed partial class ThongBao
{
    public int maThongBao { get; set; }
    public int maSuKien { get; set; }
    public string loaiThongBao { get; set; } = string.Empty;
    public string noiDung { get; set; } = string.Empty;
    public DateTime thoiDiemTao { get; set; }
}
