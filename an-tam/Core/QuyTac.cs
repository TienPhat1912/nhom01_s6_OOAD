using System.Text.Json;

namespace AnTam;

public sealed record QuyTacDaLuu(int Ma, string BacSi, DateOnly Tu, DateOnly Den, string Mau)
{
    public override string ToString() => $"QT{Ma} · {Tu:dd/MM/yyyy} – {Den:dd/MM/yyyy} · {Mau}";
}
public sealed record SuaQuyTac(QuyTacDaLuu BanCu, DateOnly HieuLuc, DateOnly Den, int[] Thu, string[] Ca, bool GiaHan);
public sealed record XemTruocLich(string NoiDung, string DauVet);
public sealed partial class PhongKham
{
    static List<QuyTacDaLuu> Rules(Store s, string doctor) => s.Read("""
        SELECT q.MaQuyTac,q.MaBacSi,q.TuNgay,q.DenNgay,STRING_AGG(CONCAT(m.ThuTrongTuan,'/',m.MaCa),',') WITHIN GROUP(ORDER BY m.ThuTrongTuan,m.MaCa)
        FROM QUYTACLICH q JOIN MAULAPTUAN m ON q.MaQuyTac=m.MaQuyTac WHERE q.MaBacSi=@p0 AND q.DangApDung=1
        GROUP BY q.MaQuyTac,q.MaBacSi,q.TuNgay,q.DenNgay ORDER BY q.MaQuyTac
        """, r => new QuyTacDaLuu(r.GetInt32(0), r.GetString(1), DateOnly.FromDateTime(r.GetDateTime(2)), DateOnly.FromDateTime(r.GetDateTime(3)), r.GetString(4)), doctor);
    public List<QuyTacDaLuu> QuyTac(PhienDangNhap session, string doctor) => db.Run(s => { session.KiemTra(s, "QTV"); return Rules(s, doctor); });
    static void KiemTraThamChieu(Store s, int shift)
    {
        if (s.Count("""
            SELECT COUNT(*) FROM KHUNGGIO k WHERE k.MaCaNgay=@p0 AND
              (EXISTS(SELECT 1 FROM LICHHEN l WHERE l.MaKhungGio=k.MaKhungGio) OR
               EXISTS(SELECT 1 FROM SUKIENLICHHEN e WHERE e.MaKhungGioTruoc=k.MaKhungGio OR e.MaKhungGioSau=k.MaKhungGio))
            """, shift) > 0) throw new NghiepVuException($"Ca {shift} có lịch hẹn hoặc tham chiếu lịch sử. Giữ giờ khám hiện tại.");
    }
    public XemTruocLich SuaGioCa(PhienDangNhap session, int shift, TimeOnly start, TimeOnly end, Guid key, XemTruocLich? accepted = null) => db.Run(s =>
    {
        session.KiemTra(s, "QTV");
        string payload = JsonSerializer.Serialize(new { shift, start, end });
        if (accepted != null && NhatKy.Tim(s, session.TaiKhoan.Ma, "SUAGIOCA", key, payload) != null) return accepted;
        var old = s.Read("SELECT NgayLamViec,BatDau,KetThuc,DangMo,MaBacSi FROM CATHEONGAY WHERE MaCaNgay=@p0",
            r => (date: DateOnly.FromDateTime(r.GetDateTime(0)), begin: r.GetDateTime(1), end: r.GetDateTime(2), open: r.GetBoolean(3), doctor: r.GetString(4)), shift).Single();
        DateTime a = GioKham.Utc(old.date, start), b = GioKham.Utc(old.date, end); var now = s.UtcNow();
        BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(s, old.doctor);
        if (!old.open || old.begin <= now || a <= now || a >= b || (b - a).Ticks % TimeSpan.FromMinutes(20).Ticks != 0 ||
            s.Count("SELECT COUNT(*) FROM CATHEONGAY WHERE MaBacSi=@p0 AND MaCaNgay<>@p1 AND BatDau<@p3 AND KetThuc>@p2", old.doctor, shift, a, b) != 0)
            throw new NghiepVuException("Giờ ca phải còn hiệu lực, chia hết thành lượt 20 phút và không chồng ca khác.");
        if (old.begin == a && old.end == b) throw new NghiepVuException("Giờ đề xuất trùng với ca hiện tại.");
        KiemTraThamChieu(s, shift);
        var oldSlots = s.Read("SELECT MaKhungGio,DangMo FROM KHUNGGIO WHERE MaCaNgay=@p0 ORDER BY BatDau", r => (r.GetInt32(0), r.GetBoolean(1)), shift);
        var preview = new XemTruocLich($"Ca {shift} · {old.date:dd/MM/yyyy}\n{GioKham.DiaPhuong(old.begin):HH:mm}–{GioKham.DiaPhuong(old.end):HH:mm} → {start:HH:mm}–{end:HH:mm}", string.Join("/", oldSlots));
        if (accepted != null)
        {
            if (accepted != preview) throw new NghiepVuException("Ca vừa thay đổi. Xem lại phương án.");
            // Retain IDs and opening flags of the slots shared with the original interval.
            s.Exec("DELETE KHUNGGIO WHERE MaCaNgay=@p0 AND (BatDau<@p1 OR KetThuc>@p2 OR DATEDIFF_BIG(second,@p1,BatDau)%1200<>0)", shift, a, b);
            for (var slot = a; slot < b; slot = slot.AddMinutes(20))
                s.Exec("IF NOT EXISTS(SELECT 1 FROM KHUNGGIO WHERE MaCaNgay=@p0 AND BatDau=@p1) INSERT KHUNGGIO VALUES(@p0,@p1,@p2,1)", shift, slot, slot.AddMinutes(20));
            s.Exec("UPDATE CATHEONGAY SET BatDau=@p1,KetThuc=@p2,DaChinhRieng=1 WHERE MaCaNgay=@p0", shift, a, b);
            NhatKy.Ghi(s, session.TaiKhoan.Ma, "SUAGIOCA", key, payload, "CATHEONGAY", shift.ToString(), shift, null);
        }
        return preview;
    }, accepted != null);
    public XemTruocLich SuaLichTuan(PhienDangNhap session, SuaQuyTac edit, Guid key, XemTruocLich? accepted = null) => db.Run(s =>
    {
        session.KiemTra(s, "QTV"); var rule = edit.BanCu;
        string payload = JsonSerializer.Serialize(edit);
        if (accepted != null && NhatKy.Tim(s, session.TaiKhoan.Ma, "SUATUAN", key, payload) != null) return accepted;
        if (Rules(s, rule.BacSi).SingleOrDefault(x => x.Ma == rule.Ma) != rule) throw new NghiepVuException("Quy tắc đã thay đổi. Tải lại lịch.");
        BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(s, rule.BacSi);
        var now = s.UtcNow(); var today = DateOnly.FromDateTime(GioKham.DiaPhuong(now));
        var from = edit.GiaHan ? rule.Den.AddDays(1) : edit.HieuLuc;
        if (from < today || from < rule.Tu || edit.Den < from || (!edit.GiaHan && from > rule.Den))
            throw new NghiepVuException("Kiểm tra mốc hiệu lực và ngày kết thúc mới.");
        var pattern = edit.GiaHan ? rule.Mau.Split(',').ToHashSet() :
            edit.Thu.SelectMany(d => edit.Ca.Select(c => $"{d}/{c}")).ToHashSet();
        if (pattern.Count == 0 || (!edit.GiaHan && (edit.Thu.Any(d => d < 1 || d > 7) || edit.Ca.Any(c => c is not ("SANG" or "CHIEU")))))
            throw new NghiepVuException("Chọn thứ và ca cho quy tắc.");
        var shifts = s.Read("""
            SELECT MaCaNgay,NgayLamViec,MaCa,MaQuyTacNguon,DaChinhRieng,DangMo,BatDau,KetThuc
            FROM CATHEONGAY WHERE MaBacSi=@p0 AND NgayLamViec BETWEEN @p1 AND @p2 ORDER BY NgayLamViec,MaCa
            """, r => new { Id = r.GetInt32(0), Date = DateOnly.FromDateTime(r.GetDateTime(1)), Ca = r.GetString(2), Rule = r.IsDBNull(3) ? (int?)null : r.GetInt32(3), Adjusted = r.GetBoolean(4), Open = r.GetBoolean(5), Start = r.GetDateTime(6), End = r.GetDateTime(7) },
            rule.BacSi, from, edit.Den > rule.Den ? edit.Den : rule.Den);
        bool Wanted(DateOnly date, string ca) => date <= edit.Den && pattern.Contains($"{((int)date.DayOfWeek + 6) % 7 + 1}/{ca}");
        var remove = shifts.Where(c => !edit.GiaHan && c.Rule == rule.Ma && !c.Adjusted && c.Open && !Wanted(c.Date, c.Ca)).ToList();
        foreach (var c in remove)
        {
            if (c.Start <= now) throw new NghiepVuException("Ca cần sửa đã bắt đầu.");
            KiemTraThamChieu(s, c.Id);
        }
        List<CaTheoNgay> add = [];
        for (var d = from; ; d = d.AddDays(1))
        {
            foreach (var period in new[] { "SANG", "CHIEU" })
            {
                if (!Wanted(d, period)) continue;
                var existing = shifts.FirstOrDefault(x => x.Date == d && x.Ca == period);
                if (existing != null)
                {
                    if (existing.Rule.HasValue && existing.Rule != rule.Ma) throw new NghiepVuException($"Trùng quy tắc khác ngày {d:dd/MM/yyyy}.");
                    continue;
                }
                var start = GioKham.Utc(d, new TimeOnly(period == "SANG" ? 7 : 13, 0)); var end = start.AddHours(4);
                if (start <= now || shifts.Any(x => !remove.Contains(x) && x.Start < end && x.End > start)) throw new NghiepVuException("Ca mới chồng giờ hoặc đã bắt đầu.");
                add.Add(new(d, period, start, end));
            }
            if (d == edit.Den) break;
        }
        var preview = new XemTruocLich($"QT{rule.Ma} · {from:dd/MM/yyyy} đến {edit.Den:dd/MM/yyyy}\nThêm {add.Count} ca, bỏ {remove.Count} ca, giữ {shifts.Count - remove.Count} ca trong phạm vi.", JsonSerializer.Serialize(shifts));
        if (accepted != null)
        {
            if (accepted != preview) throw new NghiepVuException("Lịch vừa thay đổi. Xem lại phương án.");
            foreach (var c in remove) s.Exec("DELETE KHUNGGIO WHERE MaCaNgay=@p0; DELETE CATHEONGAY WHERE MaCaNgay=@p0", c.Id);
            s.Exec("UPDATE QUYTACLICH SET DenNgay=@p1 WHERE MaQuyTac=@p0", rule.Ma, edit.Den);
            if (!edit.GiaHan)
            {
                s.Exec("DELETE MAULAPTUAN WHERE MaQuyTac=@p0", rule.Ma);
                foreach (var pair in pattern) { var parts = pair.Split('/'); s.Exec("INSERT MAULAPTUAN VALUES(@p0,@p1,@p2)", rule.Ma, int.Parse(parts[0]), parts[1]); }
            }
            foreach (var c in add)
            {
                int id = s.Count("INSERT CATHEONGAY OUTPUT INSERTED.MaCaNgay VALUES(@p0,@p1,@p2,@p3,@p4,@p5,1,0)", rule.BacSi, rule.Ma, c.Ngay, c.Ca, c.BatDau, c.KetThuc);
                LichLamViec.TaoKhung(s, id, c.BatDau, c.KetThuc);
            }
            NhatKy.Ghi(s, session.TaiKhoan.Ma, "SUATUAN", key, payload, "QUYTACLICH", rule.Ma.ToString(), rule.Ma, null);
        }
        return preview;
    }, accepted != null);
}
