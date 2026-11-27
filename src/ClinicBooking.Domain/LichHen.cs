namespace ClinicBooking.Domain;

public sealed partial class LichHen(KhungGio? currentSlot=null)
{
    public int maLichHen { get; set; }
    public int maBenhNhan { get; set; }
    public int maKhungGio { get; set; } = currentSlot?.maKhungGio ?? 0;
    public string trangThai { get; set; } = string.Empty;
}
