namespace AnTam;

public sealed partial class PhongKham
{
    public List<ChuyenKhoa> Khoa(PhienDangNhap session, string term = "") => db.Run(s =>
    {
        session.KiemTra(s, "BN", "NV", "QTV", "BS");
        return ChuyenKhoa.timChuyenKhoaHoatDong(s, term);
    });
    public List<BacSi> DanhSachBacSi(PhienDangNhap session, string? khoa, string? term = null) => db.Run(s =>
    {
        session.KiemTra(s, "BN", "NV", "QTV", "BS");
        var doctors = BacSi.timBacSiTheoChuyenKhoa(s, khoa, term);
        if (session.VaiTro == "BS") return doctors.Where(item => item.MaTaiKhoan == session.MaTaiKhoan).ToList();
        return session.VaiTro is "BN" or "NV" ? doctors.Select(item => item with { MaTaiKhoan = null }).ToList() : doctors;
    });
    public BacSi ThongTinBacSi(PhienDangNhap session, string doctor) => db.Run(s =>
    {
        session.KiemTra(s, "BN", "NV");
        var item = BacSi.layThongTinCongKhai(s, doctor).LayGiaTri();
        return new BacSi(item.MaBacSi, item.HoTen, item.TenChuyenKhoa, item.GioiThieu ?? "")
            { MaChuyenKhoa = item.MaChuyenKhoa, DangHoatDong = true };
    });
    public List<KhungGio> LichNgay(PhienDangNhap session, string doctor, DateOnly date) => db.Run(s =>
    {
        KiemTraPhamViLichLamViec(s, session, doctor);
        return LichLamViec.layCaKhungGioVaTrangThai(s, doctor, date).SelectMany(item => item.KhungGio).ToList();
    });
    public LichLamViec XemLichLamViec(PhienDangNhap session, string doctor, DateOnly from, DateOnly to) => db.Run(s =>
    {
        session.KiemTra(s, "QTV", "BS");
        KiemTraBacSiSoHuuLich(s, session, doctor);
        var schedule = LichLamViec.layQuyTacVaCaTheoNgay(s, doctor, from, to).LayGiaTri();
        return new LichLamViec(doctor, schedule.QuyTac, schedule.Ca,
            session.VaiTro == "BS" ? [] : NhatKy.LichSuLichLamViec(s, doctor));
    });

    private static void KiemTraPhamViLichLamViec(Store s, PhienDangNhap session, string doctor)
    {
        session.KiemTra(s, "BN", "NV", "QTV", "BS");
        KiemTraBacSiSoHuuLich(s, session, doctor);
        if (session.VaiTro is "BN" or "NV") BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(s, doctor).XacNhan();
    }

    private static void KiemTraBacSiSoHuuLich(Store s, PhienDangNhap session, string doctor)
    {
        if (session.VaiTro == "BS" && s.Count("SELECT COUNT(*) FROM BACSI WHERE MaBacSi=@p0 AND MaTaiKhoan=@p1", doctor, session.MaTaiKhoan) != 1)
            throw new NghiepVuException("Ngoài phạm vi lịch làm việc.");
    }
    public List<CaTheoNgay> XemTruoc(PhienDangNhap session, QuyTacLich choice) => db.Run(s =>
    {
        session.KiemTra(s, "QTV");
        if (!choice.DinhKy && choice.DenNgay != choice.TuNgay) throw new NghiepVuException("Ca bổ sung chỉ áp dụng cho một ngày.");
        return LichLamViec.lapPhuongAnTheoQuyUoc(s, choice.BacSi, YeuCauLapLich.Tu(choice)).LayGiaTri()
            .ThayDoiCa.Select(item => item.Sau!).ToList();
    });
    public int TaoLich(PhienDangNhap session, QuyTacLich choice, Guid request) => db.Run(s =>
    {
        session.KiemTra(s, "QTV");
        return LichLamViec.TaoLichTuYeuCau(s, choice, session.TaiKhoan.Ma, request);
    }, true);
}
