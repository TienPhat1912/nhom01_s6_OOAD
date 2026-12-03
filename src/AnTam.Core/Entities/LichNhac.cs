namespace AnTam;

public sealed record LichNhac(int MaThayDoiDatHoacDoi, DateTime ThoiDiemNhac, string TrangThai)
{
    internal static LichNhac? lapNeuConDuThoiGian(Store s, SuKienLichHen thayDoi, DateTime batDauKham, DateTime hienTai)
    {
        DateTime thoiDiemNhac = batDauKham.AddHours(-1);
        if (thoiDiemNhac < hienTai) return null;
        s.Exec("INSERT LICHNHAC VALUES(@p0,@p1,N'CHO')", thayDoi.MaThayDoi, thoiDiemNhac);
        return new(thayDoi.MaThayDoi, thoiDiemNhac, "CHO");
    }

    internal static List<LichNhac> NgungTheoLich(Store s, int maLichHen)
    {
        var stopped = new List<LichNhac>();
        foreach (var item in DocTheoLich(s, maLichHen).Where(item => item.TrangThai == "CHO"))
            if (item.ngungNeuDangCho(s)) stopped.Add(item with { TrangThai = "DA_NGUNG" });
        return stopped;
    }

    internal KetQuaKiemTra kiemTraDenHan(DateTime hienTai) =>
        TrangThai == "CHO" && ThoiDiemNhac <= hienTai ? new() : new("Lần nhắc chưa đến hạn hoặc không còn chờ.");

    internal KetQuaKiemTra danhDauDaTaoThongBao(Store s) =>
        doiTrangThaiCho(s, "DA_TAO") == 1 ? new() : new("Lần nhắc không còn ở trạng thái chờ.");

    internal bool ngungNeuDangCho(Store s) => doiTrangThaiCho(s, "DA_NGUNG") == 1;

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
