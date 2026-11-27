namespace ClinicBooking.Domain;

public sealed partial class CaTheoNgay
{
    public int maCaNgay { get; set; }
    public string maBacSi { get; set; } = string.Empty;
    public int? maQuyTacNguon { get; set; }
    public DateOnly ngayLamViec { get; set; }
    public string maCa { get; set; } = string.Empty;
    public DateTime batDau { get; set; }
    public DateTime ketThuc { get; set; }
    public bool dangMo { get; set; }
    public bool daChinhRieng { get; set; }
}
