namespace AnTam;

public sealed partial class PhongKham(Database db)
{
    public PhienDangNhap DangNhap(string login, string password) => db.Run(s =>
        PhienDangNhap.thietLapPhien(s, TaiKhoan.xacThucVaKiemTraTrangThai(s, login, password).LayGiaTri()).LayGiaTri());

    public void DangKy(string login, string password, string name, DateOnly? birth, string? email = null, string? phone = null) => db.Run(s =>
    {
        var id = TaiKhoan.taoTaiKhoan(s, new(login, password, new(name, email, phone))).LayGiaTri();
        return BenhNhan.taoHoSoBenhNhan(s, id, new(name, birth)).LayGiaTri();
    }, true);

    public List<BenhNhan> BenhNhanDuocChon(PhienDangNhap session, string search = "") => db.Run(s =>
    {
        session.KiemTra(s, "BN", "NV");
        return s.Read("""
            SELECT b.MaBenhNhan,b.HoTen,CONCAT(CONVERT(varchar(10),b.NgaySinh,103),'  ',a.SoDienThoai),b.MaTaiKhoan,b.NgaySinh
            FROM BENHNHAN b JOIN TAIKHOAN a ON a.MaTaiKhoan=b.MaTaiKhoan
            WHERE (@p0='NV' OR b.MaTaiKhoan=@p1) AND (b.HoTen LIKE '%'+@p2+'%' OR CONVERT(nvarchar(20),b.MaBenhNhan)=@p2 OR a.SoDienThoai=@p2)
            ORDER BY b.HoTen,b.MaBenhNhan
            """, r => new BenhNhan(r.GetInt32(0), r.GetString(1), r.GetString(2))
            {
                MaTaiKhoan = r.GetInt32(3),
                NgaySinh = r.IsDBNull(4) ? null : DateOnly.FromDateTime(r.GetDateTime(4))
            }, session.TaiKhoan.VaiTro, session.TaiKhoan.Ma, search.Trim());
    });
}
