namespace AnTam;

public sealed record ThongBao(int Ma, int Lich, string NoiDung, DateTime Tao)
{
    public int MaThongBao => Ma;
    public int MaLichHen => Lich;
    public int MaThayDoi { get; init; }
    public string LoaiThongBao { get; init; } = "";
    public DateTime ThoiDiemTao => Tao;

    internal static KetQua<ThongBaoVaLichNhac> taoXacNhanVaLapNhacTheoBR10(Store s, ThayDoiLichDaGhi thayDoi) =>
        CapNhat(s, thayDoi, "DAT", "XACNHAN", "Đã xác nhận");

    internal static KetQua<ThongBaoVaLichNhac> taoThongBaoDoiVaCapNhatNhac(Store s, ThayDoiLichDaGhi thayDoi) =>
        CapNhat(s, thayDoi, "DOI", "DOI", "Đã đổi giờ");

    internal static KetQua<ThongBaoVaLichNhac> taoThongBaoHuyVaBoNhacChuaGui(Store s, ThayDoiLichDaGhi thayDoi) =>
        CapNhat(s, thayDoi, "HUY", "HUY", "Đã hủy");

    private static KetQua<ThongBaoVaLichNhac> CapNhat(Store s, ThayDoiLichDaGhi thayDoi, string operation,
        string loaiThongBao, string action)
    {
        if (!thayDoi.CoThayDoi || thayDoi.ThayDoi is not { } suKien || suKien.DuLieu.Loai != operation ||
            suKien.MaLichHen != thayDoi.LichHen.MaLichHen)
            return KetQua<ThongBaoVaLichNhac>.TuChoi("Sự kiện lịch hẹn không hợp lệ.");

        int id = thayDoi.LichHen.MaLichHen;
        var reminders = LichNhac.NgungTheoLich(s, id);
        var now = s.UtcNow();
        var time = thayDoi.LichHen.KhungDat.BatDau;
        bool hasSlot = suKien.DuLieu.MaKhungGioSau.HasValue;
        var detail = hasSlot ? $" · {GioKham.DiaPhuong(time):HH:mm dd/MM/yyyy}" : "";
        string content = $"{action} lịch LH{id}{detail}.";
        int messageId = s.Count("INSERT THONGBAO OUTPUT INSERTED.MaThongBao VALUES(@p0,@p1,@p2,@p3)",
            suKien.MaThayDoi, loaiThongBao, content, now);
        if (hasSlot && LichNhac.lapNeuConDuThoiGian(s, suKien, time, now) is { } reminder)
            reminders.Add(reminder);
        return KetQua<ThongBaoVaLichNhac>.Dat(new(new(messageId, id, content, now)
            { MaThayDoi = suKien.MaThayDoi, LoaiThongBao = loaiThongBao }, reminders));
    }

    private const string TruyVan = """
        SELECT t.MaThongBao,l.MaLichHen,t.NoiDung,t.ThoiDiemTao,t.MaSuKien,t.LoaiThongBao FROM THONGBAO t
        JOIN SUKIENLICHHEN e ON e.MaSuKien=t.MaSuKien JOIN LICHHEN l ON l.MaLichHen=e.MaLichHen
        JOIN BENHNHAN b ON b.MaBenhNhan=l.MaBenhNhan
        """;

    private static ThongBao DocDong(Microsoft.Data.SqlClient.SqlDataReader row) =>
        new(row.GetInt32(0), row.GetInt32(1), row.GetString(2), row.GetDateTime(3))
        {
            MaThayDoi = row.GetInt32(4),
            LoaiThongBao = row.GetString(5)
        };

    internal static KetQua<DanhSachThongBao> layThongBaoTheoChuSoHuuVaThoiGian(Store s, int maTaiKhoan, DateOnly? tuNgay, DateOnly? denNgay) =>
        KetQua<DanhSachThongBao>.Dat(new(s.Read(TruyVan + """
             WHERE b.MaTaiKhoan=@p0 AND (@p1 IS NULL OR t.ThoiDiemTao>=@p1) AND (@p2 IS NULL OR t.ThoiDiemTao<@p2)
             ORDER BY t.ThoiDiemTao DESC,t.MaThongBao DESC
            """, DocDong, maTaiKhoan, tuNgay.HasValue ? GioKham.Utc(tuNgay.Value, TimeOnly.MinValue) : null,
            denNgay.HasValue && denNgay != DateOnly.MaxValue ? GioKham.Utc(denNgay.Value.AddDays(1), TimeOnly.MinValue) : null)
            .Select(ChiTietThongBao.Tu).ToList()));

    internal static int? layThongTinChuSoHuu(Store s, int id) => s.Read("""
        SELECT b.MaTaiKhoan FROM THONGBAO t
        JOIN SUKIENLICHHEN e ON e.MaSuKien=t.MaSuKien JOIN LICHHEN l ON l.MaLichHen=e.MaLichHen
        JOIN BENHNHAN b ON b.MaBenhNhan=l.MaBenhNhan WHERE t.MaThongBao=@p0
        """, row => (int?)row.GetInt32(0), id).SingleOrDefault();

    internal static KetQua<ChiTietThongBao> layNoiDungVaThoiDiemTao(Store s, int maThongBao, int maTaiKhoan)
    {
        if (layThongTinChuSoHuu(s, maThongBao) != maTaiKhoan)
            return KetQua<ChiTietThongBao>.TuChoi("Không tìm thấy thông báo trong phạm vi tài khoản.");
        var item = s.Read(TruyVan + " WHERE t.MaThongBao=@p0 AND b.MaTaiKhoan=@p1", DocDong, maThongBao, maTaiKhoan).Single();
        return KetQua<ChiTietThongBao>.Dat(ChiTietThongBao.Tu(item));
    }

    internal static int TaoNhacDenHan(Store s)
    {
        var now = s.UtcNow();
        int changed = 0;
        foreach (var reminder in LichNhac.DocChoDenHan(s, now).Where(item => item.kiemTraDenHan(now).Dat))
        {
            int inserted = s.Exec("""
                INSERT THONGBAO(MaSuKien,LoaiThongBao,NoiDung,ThoiDiemTao)
                SELECT n.MaSuKien,'NHAC',CONCAT(N'Nhắc khám LH',l.MaLichHen,N' lúc ',CONVERT(char(5),DATEADD(hour,7,k.BatDau),108)),SYSUTCDATETIME()
                FROM LICHNHAC n JOIN SUKIENLICHHEN e ON e.MaSuKien=n.MaSuKien JOIN LICHHEN l ON l.MaLichHen=e.MaLichHen
                JOIN KHUNGGIO k ON k.MaKhungGio=l.MaKhungGio WHERE n.MaSuKien=@p0 AND n.TrangThaiNhac='CHO'
                AND l.TrangThai='XACNHAN' AND k.BatDau>SYSUTCDATETIME() AND e.MaKhungGioSau=k.MaKhungGio
                AND NOT EXISTS(SELECT 1 FROM SUKIENLICHHEN later WHERE later.MaLichHen=l.MaLichHen AND later.MaSuKien>e.MaSuKien AND later.LoaiSuKien IN ('DAT','DOI'))
                AND NOT EXISTS(SELECT 1 FROM THONGBAO t WHERE t.MaSuKien=n.MaSuKien AND t.LoaiThongBao='NHAC')
                """, reminder.MaThayDoiDatHoacDoi);
            bool hasMessage = inserted > 0 || s.Count("SELECT COUNT(*) FROM THONGBAO WHERE MaSuKien=@p0 AND LoaiThongBao='NHAC'",
                reminder.MaThayDoiDatHoacDoi) > 0;
            bool changedStatus = hasMessage ? reminder.danhDauDaTaoThongBao(s).Dat : reminder.ngungNeuDangCho(s);
            changed += inserted + (changedStatus ? 1 : 0);
        }
        return changed;
    }
}
