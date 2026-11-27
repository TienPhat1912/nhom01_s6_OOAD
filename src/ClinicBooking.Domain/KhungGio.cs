namespace ClinicBooking.Domain;

public sealed partial class KhungGio
{
    public int maKhungGio { get; set; }
    public int maCaNgay { get; set; }
    public DateTime batDau { get; set; }
    public DateTime ketThuc { get; set; }
    public bool dangMo { get; set; }
}
