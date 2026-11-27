namespace ClinicBooking.Domain;

public sealed partial class ChuyenKhoa
{
    public string maChuyenKhoa { get; set; } = string.Empty;
    public string tenChuyenKhoa { get; set; } = string.Empty;
    public string? moTa { get; set; }
    public bool dangHoatDong { get; set; }
}
