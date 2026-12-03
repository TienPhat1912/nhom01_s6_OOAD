namespace AnTam;

public sealed partial class PhongKham
{
    public bool TaoDuLieuDemo(string password, bool capNhatLichMau = false) => db.Run(s =>
    {
        bool taoTaiKhoan = s.Count("SELECT COUNT(*) FROM TAIKHOAN") == 0;
        if (taoTaiKhoan)
        {
            TaiKhoan.LuuTaiKhoanMoi(s, new("quantri", password, new("Quản trị An Tâm", null, null)), "QTV");
            TaiKhoan.LuuTaiKhoanMoi(s, new("nhanvien", password, new("Nhân viên tiếp nhận", null, null)), "NV");
            var doctor = TaiKhoan.LuuTaiKhoanMoi(s, new("bacsi", password, new("Trần Minh An", null, null)), "BS");
            var patient = TaiKhoan.taoTaiKhoan(s, new("benhnhan", password, new("Nguyễn Minh Anh", null, null))).LayGiaTri();
            BenhNhan.taoHoSoBenhNhan(s, patient, new("Nguyễn Minh Anh", new DateOnly(1995, 5, 10))).LayGiaTri();
            s.Exec("""
                INSERT CHUYENKHOA VALUES(N'NOI',N'Nội tổng quát',N'Khám nội tổng quát.',1);
                INSERT BACSI VALUES(N'BS01',N'NOI',@p0,N'Trần Minh An',N'Bác sĩ Nội tổng quát.',1);
                INSERT BACSI VALUES(N'BS02',N'NOI',NULL,N'Lê Thu Hà',N'Khám bệnh nội khoa.',1);
                """, doctor);
        }

        if (capNhatLichMau) BoSungLichLamViecMau(s);
        return taoTaiKhoan;
    }, true);

    private static void BoSungLichLamViecMau(Store s)
    {
        var admin = s.Read("""
            SELECT MaTaiKhoan FROM TAIKHOAN
            WHERE TenDangNhap=N'quantri' AND MaVaiTro=N'QTV' AND DangHoatDong=1
            """, row => row.GetInt32(0)).SingleOrDefault();
        if (admin == 0) return;

        var doctors = s.Read("""
            SELECT b.MaBacSi FROM BACSI b JOIN CHUYENKHOA c ON c.MaChuyenKhoa=b.MaChuyenKhoa
            WHERE b.MaBacSi IN (N'BS01',N'BS02') AND b.DangHoatDong=1 AND c.DangHoatDong=1
            """, row => row.GetString(0));
        var tomorrow = DateOnly.FromDateTime(GioKham.DiaPhuong(s.UtcNow())).AddDays(1);
        foreach (var doctor in doctors)
        {
            for (int offset = 0; offset < 3; offset++)
            {
                var date = tomorrow.AddDays(offset);
                // Keep days already scheduled by the clinic, including closed shifts.
                if (s.Count("SELECT COUNT(*) FROM CATHEONGAY WHERE MaBacSi=@p0 AND NgayLamViec=@p1", doctor, date) > 0)
                    continue;

                var shift = new QuyTacLich(doctor, date, date, [], ["SANG"], false);
                LichLamViec.TaoLichTuYeuCau(s, shift, admin, Guid.NewGuid());
            }
        }
    }
}
