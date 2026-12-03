namespace AnTam;

public sealed partial class PhongKham
{
    public bool TaoDuLieuDemo(string password) => db.Run(s =>
    {
        if (s.Count("SELECT COUNT(*) FROM TAIKHOAN") != 0) return false;
        TaiKhoan.taoTaiKhoan(s, "quantri", password, "Quản trị An Tâm", "QTV");
        TaiKhoan.taoTaiKhoan(s, "nhanvien", password, "Nhân viên tiếp nhận", "NV");
        var doctor = TaiKhoan.taoTaiKhoan(s, "bacsi", password, "Trần Minh An", "BS");
        var patient = TaiKhoan.taoTaiKhoan(s, "benhnhan", password, "Nguyễn Minh Anh", "BN");
        BenhNhan.taoHoSoBenhNhan(s, patient, "Nguyễn Minh Anh", new DateOnly(1995, 5, 10));
        s.Exec("""
            INSERT CHUYENKHOA VALUES(N'NOI',N'Nội tổng quát',N'Khám nội tổng quát.',1);
            INSERT BACSI VALUES(N'BS01',N'NOI',@p0,N'Trần Minh An',N'Bác sĩ Nội tổng quát.',1);
            INSERT BACSI VALUES(N'BS02',N'NOI',NULL,N'Lê Thu Hà',N'Khám bệnh nội khoa.',1);
            """, doctor);
        return true;
    }, true);
}
