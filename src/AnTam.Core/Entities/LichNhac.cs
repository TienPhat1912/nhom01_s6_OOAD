namespace AnTam;

public sealed record LichNhac(int MaThayDoiDatHoacDoi, DateTime ThoiDiemNhac, string TrangThai)
{
    internal static void lapNeuConDuThoiGian(Store s, int ev, int slot) => s.Exec("""
            INSERT LICHNHAC SELECT @p0, DATEADD(hour,-1,BatDau),'CHO' FROM KHUNGGIO
            WHERE MaKhungGio=@p1 AND DATEADD(hour,-1,BatDau)>=SYSUTCDATETIME()
            """, ev, slot);

    internal static int ngungNeuDangCho(Store s, int appointment) => s.Exec("""
        UPDATE n SET TrangThaiNhac='DA_NGUNG' FROM LICHNHAC n JOIN SUKIENLICHHEN e ON e.MaSuKien=n.MaSuKien
        WHERE e.MaLichHen=@p0 AND n.TrangThaiNhac='CHO'
        """, appointment);

    internal bool kiemTraDenHan(DateTime now) => TrangThai == "CHO" && ThoiDiemNhac <= now;

    internal int danhDauDaTaoThongBao(Store s) => doiTrangThaiCho(s, "DA_TAO");

    internal int ngungNeuDangCho(Store s) => doiTrangThaiCho(s, "DA_NGUNG");

    private int doiTrangThaiCho(Store s, string status) =>
        s.Exec("UPDATE LICHNHAC SET TrangThaiNhac=@p1 WHERE MaSuKien=@p0 AND TrangThaiNhac='CHO'",
            MaThayDoiDatHoacDoi, status);

    internal static List<LichNhac> DocTheoLich(Store s, int appointment) => s.Read("""
        SELECT n.MaSuKien,n.ThoiDiemNhac,n.TrangThaiNhac FROM LICHNHAC n
        JOIN SUKIENLICHHEN e ON e.MaSuKien=n.MaSuKien WHERE e.MaLichHen=@p0 ORDER BY n.MaSuKien
        """, row => new LichNhac(row.GetInt32(0), row.GetDateTime(1), row.GetString(2)), appointment);

    internal static List<LichNhac> DocChoDenHan(Store s, DateTime now) => s.Read("""
        SELECT MaSuKien,ThoiDiemNhac,TrangThaiNhac FROM LICHNHAC WHERE TrangThaiNhac='CHO' AND ThoiDiemNhac<=@p0
        """, row => new LichNhac(row.GetInt32(0), row.GetDateTime(1), row.GetString(2)), now);
}
