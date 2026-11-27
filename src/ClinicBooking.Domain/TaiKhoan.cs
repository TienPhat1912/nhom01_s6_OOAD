namespace ClinicBooking.Domain;

public sealed partial class TaiKhoan
{
    public int maTaiKhoan { get; set; }
    public string maVaiTro { get; set; } = string.Empty;
    public string tenDangNhap { get; set; } = string.Empty;
    public string matKhauBam { get; set; } = string.Empty;
    public string tenHienThi { get; set; } = string.Empty;
    public string? email { get; set; }
    public string? soDienThoai { get; set; }
    public bool dangHoatDong { get; set; }
}
