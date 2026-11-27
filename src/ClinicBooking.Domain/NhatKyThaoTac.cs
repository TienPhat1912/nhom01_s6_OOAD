namespace ClinicBooking.Domain;

public sealed partial class NhatKyThaoTac
{
    public int maNhatKy { get; set; }
    public int maTaiKhoan { get; set; }
    public string thaoTac { get; set; } = string.Empty;
    public DateTime thoiDiem { get; set; }
    public string loaiDoiTuong { get; set; } = string.Empty;
    public string maDoiTuong { get; set; } = string.Empty;
    public string? chiTiet { get; set; }
    public string? maYeuCau { get; set; }
}
