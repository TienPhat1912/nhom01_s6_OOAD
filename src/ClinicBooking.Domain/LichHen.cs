namespace ClinicBooking.Domain;

public sealed partial class LichHen
{
    public int maLichHen { get; set; }
    public int maBenhNhan { get; set; }
    public int maKhungGio { get; set; }
    public string trangThai { get; set; } = string.Empty;
}
