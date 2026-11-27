namespace ClinicBooking.Domain;

public sealed partial class BacSi
{
    public string maBacSi { get; set; } = string.Empty;
    public string maChuyenKhoa { get; set; } = string.Empty;
    public int? maTaiKhoan { get; set; }
    public string hoTen { get; set; } = string.Empty;
    public string? gioiThieu { get; set; }
    public bool dangHoatDong { get; set; }
}
