using System.Data;

namespace ClinicBooking.Domain;

// A unit of work supplies the connection (and the transaction for mutations).
public interface IClinicData
{
    DataTable Query(string command, params (string Name, object? Value)[] parameters);
    bool VerifyPassword(string password, string encoded);
    string HashPassword(string password);
    DateTime UtcNow { get; }
}

public static class Rows
{
    public static DataRow? First(this DataTable rows) => rows.Rows.Count == 0 ? null : rows.Rows[0];
}

public sealed partial class TaiKhoan
{
    public static TaiKhoan xacThucVaKiemTraTrangThai(IClinicData data, string username, string password)
    {
        var row = data.Query("AccountByLogin", ("login", username.Trim().ToLowerInvariant())).First();
        if (row == null || !data.VerifyPassword(password, row.Field<string>("MatKhauBam")!))
            throw new InvalidOperationException("Thông tin đăng nhập không hợp lệ.");
        if (!row.Field<bool>("DangHoatDong"))
            throw new InvalidOperationException("Tài khoản đã ngừng hoạt động. Vui lòng liên hệ người phụ trách.");
        return new TaiKhoan
        {
            maTaiKhoan = row.Field<int>("MaTaiKhoan"),
            maVaiTro = row.Field<string>("MaVaiTro")!,
            tenDangNhap = row.Field<string>("TenDangNhap")!,
            tenHienThi = row.Field<string>("TenHienThi")!,
            dangHoatDong = true
        };
    }
}

public sealed partial class VaiTro
{
    public bool khopMa(string ma) => maVaiTro == ma;
}
