namespace ClinicBooking.Domain;

public sealed partial class QuyTacLich
{
    public int maQuyTac { get; set; }
    public string maBacSi { get; set; } = string.Empty;
    public DateOnly tuNgay { get; set; }
    public DateOnly denNgay { get; set; }
    public bool dangApDung { get; set; }
}
