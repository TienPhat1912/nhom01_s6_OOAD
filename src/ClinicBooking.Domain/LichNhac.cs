namespace ClinicBooking.Domain;

public sealed partial class LichNhac
{
    public int maSuKien { get; set; }
    public DateTime thoiDiemNhac { get; set; }
    public string trangThaiNhac { get; set; } = string.Empty;
}
