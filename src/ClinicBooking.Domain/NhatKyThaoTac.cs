namespace ClinicBooking.Domain;

public sealed class NhatKyThaoTac
{
    public int maNhatKy { get; set; }
    public int maTaiKhoan { get; set; }
    public string thaoTac { get; set; } = string.Empty;
    public DateTime thoiDiem { get; set; }
    public string loaiDoiTuong { get; set; } = string.Empty;
    public string maDoiTuong { get; set; } = string.Empty;
    public string? chiTiet { get; set; }
    public string? maYeuCau { get; set; }

    public static NhatKyThaoTac tao(TaiKhoan nguoi,string thaoTac,string maDoiTuong) =>
        new() {maTaiKhoan=nguoi.maTaiKhoan,thaoTac=thaoTac,maDoiTuong=maDoiTuong,thoiDiem=DateTime.UtcNow};

    public bool khopYeuCau(string ma) => maYeuCau!=null && maYeuCau==ma;
}
