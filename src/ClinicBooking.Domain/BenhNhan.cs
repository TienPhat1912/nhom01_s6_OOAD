namespace ClinicBooking.Domain;

public sealed class BenhNhan
{
    public int maBenhNhan { get; set; }
    public int maTaiKhoan { get; set; }
    public string hoTen { get; set; } = string.Empty;
    public DateOnly? ngaySinh { get; set; }

    public void capNhatHoTen(string hoTen) => this.hoTen=hoTen.Trim();

    public void capNhatNgaySinh(DateOnly? ngaySinh) => this.ngaySinh=ngaySinh;
}
