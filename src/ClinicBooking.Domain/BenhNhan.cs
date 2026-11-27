namespace ClinicBooking.Domain;

public sealed partial class BenhNhan
{
    public int maBenhNhan { get; set; }
    public int maTaiKhoan { get; set; }
    public string hoTen { get; set; } = string.Empty;
    public DateOnly? ngaySinh { get; set; }
}
