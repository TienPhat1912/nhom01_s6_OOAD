namespace AnTam;

public sealed record ThongBao(int Ma, int Lich, string NoiDung, DateTime Tao)
{
    public int MaThongBao => Ma;
    public int MaLichHen => Lich;
    public int MaThayDoi { get; init; }
    public string LoaiThongBao { get; init; } = "";
    public DateTime ThoiDiemTao => Tao;

    internal static void taoXacNhanVaLapNhacTheoBR10(Store s, int id, int ev, int slot) => CapNhat(s, id, ev, "DAT", slot);
    internal static void taoThongBaoDoiVaCapNhatNhac(Store s, int id, int ev, int slot) => CapNhat(s, id, ev, "DOI", slot);
    internal static void taoThongBaoHuyVaBoNhacChuaGui(Store s, int id, int ev) => CapNhat(s, id, ev, "HUY", null);

    private static void CapNhat(Store s, int id, int ev, string op, int? slot)
    {
        LichNhac.ngungNeuDangCho(s, id);
        var action = op switch { "DAT" => "Đã xác nhận", "DOI" => "Đã đổi giờ", _ => "Đã hủy" };
        var time = s.Read("SELECT BatDau FROM KHUNGGIO WHERE MaKhungGio=@p0", r => r.GetDateTime(0), slot).SingleOrDefault();
        var detail = slot.HasValue ? $" · {GioKham.DiaPhuong(time):HH:mm dd/MM/yyyy}" : "";
        s.Exec("INSERT THONGBAO VALUES(@p0,@p1,@p2,SYSUTCDATETIME())", ev, op == "DAT" ? "XACNHAN" : op, $"{action} lịch LH{id}{detail}.");
        if (slot.HasValue) LichNhac.lapNeuConDuThoiGian(s, ev, slot.Value);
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

    internal static List<ThongBao> layThongBaoTheoChuSoHuuVaThoiGian(Store s, int owner, DateOnly? from, DateOnly? to) =>
        s.Read(TruyVan + """
             WHERE b.MaTaiKhoan=@p0 AND (@p1 IS NULL OR t.ThoiDiemTao>=@p1) AND (@p2 IS NULL OR t.ThoiDiemTao<@p2)
             ORDER BY t.ThoiDiemTao DESC,t.MaThongBao DESC
            """, DocDong, owner, from.HasValue ? GioKham.Utc(from.Value, TimeOnly.MinValue) : null,
            to.HasValue ? GioKham.Utc(to.Value.AddDays(1), TimeOnly.MinValue) : null);

    internal static int? layThongTinChuSoHuu(Store s, int id) => s.Read("""
        SELECT b.MaTaiKhoan FROM THONGBAO t
        JOIN SUKIENLICHHEN e ON e.MaSuKien=t.MaSuKien JOIN LICHHEN l ON l.MaLichHen=e.MaLichHen
        JOIN BENHNHAN b ON b.MaBenhNhan=l.MaBenhNhan WHERE t.MaThongBao=@p0
        """, row => (int?)row.GetInt32(0), id).SingleOrDefault();

    internal static ThongBao layNoiDungVaThoiDiemTao(Store s, int id, int owner)
    {
        if (layThongTinChuSoHuu(s, id) != owner) throw new NghiepVuException("Không tìm thấy thông báo trong phạm vi tài khoản.");
        return s.Read(TruyVan + " WHERE t.MaThongBao=@p0 AND b.MaTaiKhoan=@p1", DocDong, id, owner).Single();
    }

    internal static int TaoNhacDenHan(Store s)
    {
        var now = s.UtcNow();
        int changed = 0;
        foreach (var reminder in LichNhac.DocChoDenHan(s, now).Where(item => item.kiemTraDenHan(now)))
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
            changed += inserted + (hasMessage ? reminder.danhDauDaTaoThongBao(s) : reminder.ngungNeuDangCho(s));
        }
        return changed;
    }
}
