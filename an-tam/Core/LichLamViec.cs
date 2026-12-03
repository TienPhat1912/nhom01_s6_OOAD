using System.Globalization;
using System.Text.Json;

namespace AnTam;

public sealed record ChuyenKhoa(string Ma, string Ten)
{
    public override string ToString() => Ten;
}
public sealed record BacSi(string Ma, string Ten, string Khoa, string GioiThieu)
{
    internal static bool kiemTraHoatDongBacSiVaKhoa(Store s, int slot) => s.Count("""
        SELECT COUNT(*) FROM KHUNGGIO k JOIN CATHEONGAY c ON c.MaCaNgay=k.MaCaNgay
        JOIN BACSI b ON b.MaBacSi=c.MaBacSi JOIN CHUYENKHOA ck ON ck.MaChuyenKhoa=b.MaChuyenKhoa
        WHERE k.MaKhungGio=@p0 AND b.DangHoatDong=1 AND ck.DangHoatDong=1
        """, slot) == 1;
    public override string ToString() => Ten;
    internal static void kiemTraBacSiVaChuyenKhoaHoatDong(Store s, string doctor)
    {
        if (s.Count("""
            SELECT COUNT(*) FROM BACSI b JOIN CHUYENKHOA c ON c.MaChuyenKhoa=b.MaChuyenKhoa
            WHERE b.MaBacSi=@p0 AND b.DangHoatDong=1 AND c.DangHoatDong=1
            """, doctor) != 1) throw new NghiepVuException("Bác sĩ hoặc chuyên khoa đã ngừng hoạt động.");
    }
}
public sealed record KhungGio(int Ma, int Ca, DateTime BatDau, DateTime KetThuc, bool CaMo, bool DangMo, bool DaDat, string BacSi)
{
    public override string ToString() => $"{GioKham.DiaPhuong(BatDau):HH:mm} – {GioKham.DiaPhuong(KetThuc):HH:mm}";
}
public sealed record CaTheoNgay(DateOnly Ngay, string Ca, DateTime BatDau, DateTime KetThuc);
public sealed record QuyTacLich(string BacSi, DateOnly TuNgay, DateOnly DenNgay, int[] Thu, string[] Ca, bool DinhKy)
{
    internal string NoiDung => JsonSerializer.Serialize(new { BacSi, TuNgay, DenNgay, Thu = Thu.Distinct().Order(), Ca = Ca.Distinct().Order(), DinhKy });
}
public static class LichLamViec
{
    internal static bool kiemTraCaTheoNgayVaTrangThaiKhungGio(Store s, int slot) => s.Count("""
        SELECT COUNT(*) FROM KHUNGGIO k JOIN CATHEONGAY c ON c.MaCaNgay=k.MaCaNgay
        WHERE k.MaKhungGio=@p0 AND k.BatDau>SYSUTCDATETIME() AND k.DangMo=1 AND c.DangMo=1
        """, slot) == 1;
    internal const string SlotFrom = """
        FROM KHUNGGIO k JOIN CATHEONGAY c ON c.MaCaNgay=k.MaCaNgay
        JOIN BACSI b ON b.MaBacSi=c.MaBacSi JOIN CHUYENKHOA ck ON ck.MaChuyenKhoa=b.MaChuyenKhoa
        """;
    internal static List<KhungGio> layCaVaTrangThaiTheoNgay(Store s, string doctor, DateOnly date) =>
        s.Read("""
            SELECT k.MaKhungGio,c.MaCaNgay,k.BatDau,k.KetThuc,c.DangMo,k.DangMo,
              CAST(CASE WHEN EXISTS(SELECT 1 FROM LICHHEN l WHERE l.MaKhungGio=k.MaKhungGio AND l.TrangThai IN ('XACNHAN','TIEPNHAN')) THEN 1 ELSE 0 END AS bit),c.MaBacSi
            """ + " " + SlotFrom + " WHERE c.MaBacSi=@p0 AND c.NgayLamViec=@p1 ORDER BY k.BatDau",
            r => new KhungGio(r.GetInt32(0), r.GetInt32(1), r.GetDateTime(2), r.GetDateTime(3), r.GetBoolean(4), r.GetBoolean(5), r.GetBoolean(6), r.GetString(7)), doctor, date);

    internal static List<CaTheoNgay> lapPhuongAnTheoQuyUoc(Store s, QuyTacLich choice)
    {
        BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(s, choice.BacSi);
        var now = s.UtcNow();
        if (choice.TuNgay < DateOnly.FromDateTime(GioKham.DiaPhuong(now)) || choice.DenNgay < choice.TuNgay ||
            choice.Ca.Length == 0 || choice.Ca.Any(x => x is not ("SANG" or "CHIEU")) ||
            (choice.DinhKy && (choice.Thu.Length == 0 || choice.Thu.Any(x => x < 1 || x > 7))) ||
            (!choice.DinhKy && choice.DenNgay != choice.TuNgay))
            throw new NghiepVuException("Kiểm tra khoảng ngày, thứ trong tuần và ca đã chọn.");
        var list = new List<CaTheoNgay>();
        for (var date = choice.TuNgay; ; date = date.AddDays(1))
        {
            int weekday = ((int)date.DayOfWeek + 6) % 7 + 1;
            if (!choice.DinhKy || choice.Thu.Contains(weekday))
                foreach (var period in choice.Ca.Distinct())
                {
                    var start = GioKham.Utc(date, new TimeOnly(period == "SANG" ? 7 : 13, 0));
                    var end = start.AddHours(4);
                    if (start <= now || s.Count("""
                        SELECT COUNT(*) FROM CATHEONGAY WHERE MaBacSi=@p0 AND
                        ((NgayLamViec=@p1 AND MaCa=@p2) OR (BatDau<@p4 AND KetThuc>@p3))
                        """, choice.BacSi, date, period, start, end) > 0)
                        throw new NghiepVuException($"Ca {period} ngày {date:dd/MM/yyyy} đã bắt đầu hoặc trùng lịch.");
                    list.Add(new(date, period, start, end));
                }
            if (date == choice.DenNgay) break;
        }
        if (list.Count == 0) throw new NghiepVuException("Khoảng đã chọn không có ca phù hợp.");
        return list;
    }

    internal static int taoToanBoNeuConHopLe(Store s, QuyTacLich choice, int actor, Guid request)
    {
        var replay = NhatKy.Tim(s, actor, "TAOLICH", request, choice.NoiDung);
        if (replay.HasValue) return replay.Value;
        var shifts = lapPhuongAnTheoQuyUoc(s, choice);
        int? rule = null;
        if (choice.DinhKy)
        {
            rule = s.Count("INSERT QUYTACLICH OUTPUT INSERTED.MaQuyTac VALUES(@p0,@p1,@p2,1)", choice.BacSi, choice.TuNgay, choice.DenNgay);
            foreach (int weekday in choice.Thu.Distinct())
                foreach (string period in choice.Ca.Distinct())
                    s.Exec("INSERT MAULAPTUAN VALUES(@p0,@p1,@p2)", rule, weekday, period);
        }
        foreach (var ca in shifts)
        {
            var id = s.Count("INSERT CATHEONGAY OUTPUT INSERTED.MaCaNgay VALUES(@p0,@p1,@p2,@p3,@p4,@p5,1,0)",
                choice.BacSi, rule, ca.Ngay, ca.Ca, ca.BatDau, ca.KetThuc);
            TaoKhung(s, id, ca.BatDau, ca.KetThuc);
        }
        NhatKy.Ghi(s, actor, "TAOLICH", request, choice.NoiDung, "BACSI", choice.BacSi, shifts.Count, null);
        return shifts.Count;
    }
    internal static void TaoKhung(Store s, int id, DateTime start, DateTime end)
    {
        for (var time = start; time.AddMinutes(20) <= end; time = time.AddMinutes(20))
            s.Exec("INSERT KHUNGGIO VALUES(@p0,@p1,@p2,1)", id, time, time.AddMinutes(20));
    }
}
internal static class NhatKy
{
    internal static int? Tim(Store s, int actor, string op, Guid id, string payload)
    {
        var row = s.Read("SELECT ChiTiet FROM NHATKYTHAOTAC WHERE MaTaiKhoan=@p0 AND ThaoTac=@p1 AND MaYeuCau=@p2", r => r.GetString(0), actor, op, id.ToString("D")).SingleOrDefault();
        if (row == null) return null;
        var entry = JsonSerializer.Deserialize<Entry>(row)!;
        if (entry.Payload != payload) throw new NghiepVuException("Mã yêu cầu đã dùng cho dữ liệu khác.");
        return entry.Result;
    }
    private sealed record Entry(string Payload, int Result);
    internal static void Ghi(Store s, int actor, string op, Guid id, string payload, string kind, string target, int result, int? ev) =>
        s.Exec("INSERT NHATKYTHAOTAC VALUES(@p0,@p1,SYSUTCDATETIME(),@p2,@p3,@p4,@p5,@p6)",
            actor, op, kind, target, JsonSerializer.Serialize(new Entry(payload, result)), id.ToString("D"), ev);
}
public sealed partial class PhongKham
{
    public List<ChuyenKhoa> Khoa(PhienDangNhap session) => db.Run(s =>
    {
        session.KiemTra(s, "BN", "NV", "QTV", "BS");
        return s.Read("SELECT MaChuyenKhoa,TenChuyenKhoa FROM CHUYENKHOA WHERE DangHoatDong=1 ORDER BY TenChuyenKhoa",
            r => new ChuyenKhoa(r.GetString(0), r.GetString(1)));
    });
    public List<BacSi> DanhSachBacSi(PhienDangNhap session, string? khoa) => db.Run(s =>
    {
        session.KiemTra(s, "BN", "NV", "QTV", "BS");
        return s.Read("""
            SELECT b.MaBacSi,b.HoTen,c.TenChuyenKhoa,COALESCE(b.GioiThieu,'') FROM BACSI b JOIN CHUYENKHOA c ON c.MaChuyenKhoa=b.MaChuyenKhoa
            WHERE b.DangHoatDong=1 AND c.DangHoatDong=1 AND (@p0 IS NULL OR b.MaChuyenKhoa=@p0)
            AND (@p1<>'BS' OR b.MaTaiKhoan=@p2) ORDER BY b.HoTen
            """, r => new BacSi(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3)), khoa, session.TaiKhoan.VaiTro, session.TaiKhoan.Ma);
    });
    public List<KhungGio> LichNgay(PhienDangNhap session, string doctor, DateOnly date) => db.Run(s =>
    {
        session.KiemTra(s, "BN", "NV", "QTV", "BS");
        if (session.TaiKhoan.VaiTro == "BS" && s.Count("SELECT COUNT(*) FROM BACSI WHERE MaBacSi=@p0 AND MaTaiKhoan=@p1", doctor, session.TaiKhoan.Ma) != 1)
            throw new NghiepVuException("Ngoài phạm vi lịch làm việc.");
        if (session.TaiKhoan.VaiTro is "BN" or "NV") BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(s, doctor);
        return LichLamViec.layCaVaTrangThaiTheoNgay(s, doctor, date);
    });
    public List<CaTheoNgay> XemTruoc(PhienDangNhap session, QuyTacLich choice) => db.Run(s =>
    {
        session.KiemTra(s, "QTV");
        return LichLamViec.lapPhuongAnTheoQuyUoc(s, choice);
    });
    public int TaoLich(PhienDangNhap session, QuyTacLich choice, Guid request) => db.Run(s =>
    {
        session.KiemTra(s, "QTV");
        return LichLamViec.taoToanBoNeuConHopLe(s, choice, session.TaiKhoan.Ma, request);
    }, true);
}
