using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace AnTam;

public sealed record LichLamViec(
    string MaBacSi,
    IReadOnlyList<QuyTacLich> QuyTacLich,
    IReadOnlyList<CaTheoNgay> CaTheoNgay,
    IReadOnlyList<DauVetCapNhat> LichSuApDung)
{
    private const string SlotQuery = """
        SELECT k.MaKhungGio,c.MaCaNgay,k.BatDau,k.KetThuc,c.DangMo,k.DangMo,
            CAST(CASE WHEN EXISTS(SELECT 1 FROM LICHHEN l WHERE l.MaKhungGio=k.MaKhungGio AND l.TrangThai IN ('XACNHAN','TIEPNHAN')) THEN 1 ELSE 0 END AS bit),c.MaBacSi
        FROM KHUNGGIO k JOIN CATHEONGAY c ON c.MaCaNgay=k.MaCaNgay
        """;

    private static KhungGio ReadSlot(SqlDataReader row) => new(
        row.GetInt32(0), row.GetInt32(1), row.GetDateTime(2), row.GetDateTime(3),
        row.GetBoolean(4), row.GetBoolean(5), row.GetBoolean(6), row.GetString(7));

    internal static KhungGio? kiemTraCaTheoNgayVaTrangThaiKhungGio(Store s, int slot) =>
        s.Read(SlotQuery + " WHERE k.MaKhungGio=@p0", ReadSlot, slot).SingleOrDefault();

    internal static List<KhungGio> layCaVaTrangThaiTheoNgay(Store s, string doctor, DateOnly date) =>
        s.Read(SlotQuery + " WHERE c.MaBacSi=@p0 AND c.NgayLamViec=@p1 ORDER BY k.BatDau", ReadSlot, doctor, date);

    internal static List<KhungGio> layCaKhungGioVaTrangThai(Store s, string doctor, DateOnly date) =>
        layCaVaTrangThaiTheoNgay(s, doctor, date);

    internal static LichLamViec layQuyTacVaCaTheoNgay(Store s, string doctor, DateOnly from, DateOnly to)
    {
        var shifts = s.Read("""
            SELECT MaCaNgay,MaQuyTacNguon,NgayLamViec,MaCa,BatDau,KetThuc,DangMo,DaChinhRieng
            FROM CATHEONGAY WHERE MaBacSi=@p0 AND NgayLamViec BETWEEN @p1 AND @p2 ORDER BY NgayLamViec,BatDau
            """, r => new CaTheoNgay(DateOnly.FromDateTime(r.GetDateTime(2)), r.GetString(3), r.GetDateTime(4), r.GetDateTime(5))
            {
                MaCaNgay = r.GetInt32(0), MaQuyTacNguon = r.IsDBNull(1) ? null : r.GetInt32(1),
                DangMo = r.GetBoolean(6), DaChinhRieng = r.GetBoolean(7)
            }, doctor, from, to);
        var slots = s.Read(SlotQuery + " WHERE c.MaBacSi=@p0 AND c.NgayLamViec BETWEEN @p1 AND @p2 ORDER BY k.BatDau",
            ReadSlot, doctor, from, to).ToLookup(slot => slot.Ca);
        return new(doctor, DocQuyTac(s, doctor, from, to),
            shifts.Select(shift => shift with { KhungGio = slots[shift.MaCaNgay].ToArray() }).ToArray(),
            NhatKy.LichSuLichLamViec(s, doctor));
    }

    internal static List<QuyTacLich> DocQuyTac(Store s, string doctor, DateOnly from, DateOnly to) => s.Read("""
        SELECT q.MaQuyTac,q.TuNgay,q.DenNgay,q.DangApDung,m.ThuTrongTuan,m.MaCa
        FROM QUYTACLICH q JOIN MAULAPTUAN m ON m.MaQuyTac=q.MaQuyTac
        WHERE q.MaBacSi=@p0 AND q.TuNgay<=@p2 AND q.DenNgay>=@p1 ORDER BY q.MaQuyTac,m.ThuTrongTuan,m.MaCa
        """, row => (Id: row.GetInt32(0), From: DateOnly.FromDateTime(row.GetDateTime(1)),
            To: DateOnly.FromDateTime(row.GetDateTime(2)), Active: row.GetBoolean(3), Pattern: new MauLap(row.GetInt32(4), row.GetString(5))),
        doctor, from, to).GroupBy(row => new { row.Id, row.From, row.To, row.Active }).Select(rule =>
            new QuyTacLich(doctor, rule.Key.From, rule.Key.To, rule.Select(row => row.Pattern.ThuTrongTuan).Distinct().ToArray(),
                rule.Select(row => row.Pattern.Ca).Distinct().ToArray(), true)
            {
                MaQuyTac = rule.Key.Id, DangApDung = rule.Key.Active, MauDaLuu = rule.Select(row => row.Pattern).ToArray()
            }).ToList();

    internal static int? timKetQuaYeuCau(Store s, int actor, Guid request, string operation, string payload) =>
        NhatKy.Tim(s, actor, operation, request, payload);

    internal static List<CaTheoNgay> lapPhuongAnTheoQuyUoc(Store s, QuyTacLich choice)
    {
        BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(s, choice.BacSi);
        var now = s.UtcNow();
        if (choice.TuNgay < DateOnly.FromDateTime(GioKham.DiaPhuong(now)) || choice.DenNgay < choice.TuNgay ||
            choice.Ca.Length == 0 || choice.Ca.Any(x => x is not ("SANG" or "CHIEU")) ||
            (choice.DinhKy && (choice.Thu.Length == 0 || choice.Thu.Any(x => x < 1 || x > 7))) ||
            (!choice.DinhKy && choice.DenNgay != choice.TuNgay))
            throw new NghiepVuException("Kiểm tra khoảng ngày, thứ trong tuần và ca đã chọn.");

        var shifts = choice.lietKeNgayVaCa(choice.TuNgay, choice.DenNgay)
            .Select(item => CaChuan(item.Ngay, item.Ca)).ToList();
        kiemTraToanBoPhuongAn(s, choice.BacSi, shifts, now);
        return shifts;
    }

    private static CaTheoNgay CaChuan(DateOnly date, string period)
    {
        var start = GioKham.Utc(date, new TimeOnly(period == "SANG" ? 7 : 13, 0));
        return new(date, period, start, start.AddHours(4));
    }

    internal static void kiemTraToanBoPhuongAn(Store s, string doctor, List<CaTheoNgay> shifts, DateTime now)
    {
        if (shifts.Count == 0) throw new NghiepVuException("Khoảng đã chọn không có ca phù hợp.");
        foreach (var shift in shifts)
        {
            if (shift.BatDau <= now || s.Count("""
                SELECT COUNT(*) FROM CATHEONGAY WHERE MaBacSi=@p0 AND
                ((NgayLamViec=@p1 AND MaCa=@p2) OR (BatDau<@p4 AND KetThuc>@p3))
                """, doctor, shift.Ngay, shift.Ca, shift.BatDau, shift.KetThuc) > 0)
                throw new NghiepVuException($"Ca {shift.Ca} ngày {shift.Ngay:dd/MM/yyyy} đã bắt đầu hoặc trùng lịch.");
        }
    }

    internal static int taoToanBoNeuConHopLe(Store s, QuyTacLich choice, int actor, Guid request)
    {
        var replay = timKetQuaYeuCau(s, actor, request, "TAOLICH", choice.NoiDung);
        if (replay.HasValue) return replay.Value;
        var shifts = lapPhuongAnTheoQuyUoc(s, choice);
        int? rule = choice.DinhKy ? AnTam.QuyTacLich.Luu(s, choice.BacSi, choice.TuNgay, choice.DenNgay, choice.MauLap) : null;
        foreach (var shift in shifts) AnTam.CaTheoNgay.taoCa(s, choice.BacSi, shift, rule);
        NhatKy.Ghi(s, actor, "TAOLICH", request, choice.NoiDung, "BACSI", choice.BacSi, shifts.Count, null);
        return shifts.Count;
    }

    internal static void TaoKhung(Store s, int id, DateTime start, DateTime end)
    {
        for (var time = start; time.AddMinutes(20) <= end; time = time.AddMinutes(20))
            s.Exec("INSERT KHUNGGIO VALUES(@p0,@p1,@p2,1)", id, time, time.AddMinutes(20));
    }

    internal static List<QuyTacDaLuu> QuyTacHienHanh(Store s, string doctor) =>
        DocQuyTac(s, doctor, DateOnly.MinValue, DateOnly.MaxValue).Where(rule => rule.DangApDung)
            .Select(rule => new QuyTacDaLuu(rule.MaQuyTac, doctor, rule.TuNgay, rule.DenNgay,
                string.Join(",", rule.MauLap.Select(item => $"{item.ThuTrongTuan}/{item.Ca}")))).ToList();

    private static void KiemTraThamChieu(Store s, int shift)
    {
        if (LichHen.xacDinhLichBiAnhHuong(s, shift).Count > 0)
            throw new NghiepVuException($"Ca {shift} có lịch hẹn hoặc tham chiếu lịch sử. Giữ giờ khám hiện tại.");
    }

    private sealed record PhuongAnMotNgay(DateTime BatDau, DateTime KetThuc, XemTruocLich XemTruoc);

    private static PhuongAnMotNgay lapPhuongAnMotNgay(Store s, int shift, TimeOnly start, TimeOnly end)
    {
        var old = s.Read("SELECT NgayLamViec,BatDau,KetThuc,DangMo,MaBacSi FROM CATHEONGAY WHERE MaCaNgay=@p0",
            row => (Date: DateOnly.FromDateTime(row.GetDateTime(0)), Begin: row.GetDateTime(1), End: row.GetDateTime(2),
                Open: row.GetBoolean(3), Doctor: row.GetString(4)), shift).SingleOrDefault();
        if (old.Doctor == null) throw new NghiepVuException("Ca làm việc không tồn tại.");
        var a = GioKham.Utc(old.Date, start);
        var b = GioKham.Utc(old.Date, end);
        BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(s, old.Doctor);
        kiemTraPhamViTrangThaiVaChongLan(s, old.Doctor, shift, old.Open, old.Begin, a, b, s.UtcNow());
        if (old.Begin == a && old.End == b) throw new NghiepVuException("Giờ đề xuất trùng với ca hiện tại.");
        KiemTraThamChieu(s, shift);
        var slots = layCaKhungGioVaTrangThai(s, old.Doctor, old.Date).Where(item => item.Ca == shift)
            .Select(item => $"{item.Ma}:{item.DangMo}").ToArray();
        var preview = new XemTruocLich(
            $"Ca {shift} · {old.Date:dd/MM/yyyy}\n{GioKham.DiaPhuong(old.Begin):HH:mm}–{GioKham.DiaPhuong(old.End):HH:mm} → {start:HH:mm}–{end:HH:mm}",
            $"{old.Begin:O}/{old.End:O}/{string.Join("/", slots)}");
        return new(a, b, preview);
    }

    private static void kiemTraPhamViTrangThaiVaChongLan(Store s, string doctor, int shift, bool open, DateTime currentBegin,
        DateTime start, DateTime end, DateTime now)
    {
        if (!open || currentBegin <= now || start <= now || start >= end || (end - start).Ticks % TimeSpan.FromMinutes(20).Ticks != 0 ||
            s.Count("SELECT COUNT(*) FROM CATHEONGAY WHERE MaBacSi=@p0 AND MaCaNgay<>@p1 AND BatDau<@p3 AND KetThuc>@p2",
                doctor, shift, start, end) != 0)
            throw new NghiepVuException("Giờ ca phải còn hiệu lực, chia hết thành lượt 20 phút và không chồng ca khác.");
    }

    internal static XemTruocLich SuaGioMotNgay(Store s, int shift, TimeOnly start, TimeOnly end, int actor, Guid key, XemTruocLich? accepted)
    {
        string payload = JsonSerializer.Serialize(new { shift, start, end });
        if (accepted != null && timKetQuaYeuCau(s, actor, key, "SUAGIOCA", payload) != null) return accepted;
        var plan = lapPhuongAnMotNgay(s, shift, start, end);
        return apDungToanBoNeuConHopLe(plan.XemTruoc, accepted, () =>
        {
            AnTam.CaTheoNgay.apDungThayDoiKhung(s, shift, plan.BatDau, plan.KetThuc);
            NhatKy.Ghi(s, actor, "SUAGIOCA", key, payload, "CATHEONGAY", shift.ToString(), shift, null);
        });
    }

    private static XemTruocLich apDungToanBoNeuConHopLe(XemTruocLich preview, XemTruocLich? accepted, Action apply)
    {
        if (accepted == null) return preview;
        if (accepted != preview) throw new NghiepVuException("Lịch vừa thay đổi. Xem lại phương án.");
        apply();
        return preview;
    }

    private sealed record PhuongAnDinhKy(DateOnly Tu, MauLap[] MauLap, CaTheoNgay[] Them, CaTheoNgay[] Bo,
        CaTheoNgay[] ChuyenQuyTac, XemTruocLich XemTruoc);

    private static PhuongAnDinhKy lapPhuongAnDinhKy(Store s, SuaQuyTac edit, DateTime now) =>
        LapPhuongAnQuyTac(s, edit, edit.HieuLuc,
            edit.Thu.Distinct().SelectMany(day => edit.Ca.Distinct().Select(period => new MauLap(day, period))).ToArray(), now);

    private static PhuongAnDinhKy lapPhuongAnGiaHan(Store s, SuaQuyTac edit, DateTime now)
    {
        var pattern = edit.BanCu.Mau.Split(',').Select(pair =>
        {
            var entries = pair.Split('/');
            return new MauLap(int.Parse(entries[0], System.Globalization.CultureInfo.InvariantCulture), entries[1]);
        }).ToArray();
        return LapPhuongAnQuyTac(s, edit, edit.BanCu.Den.AddDays(1), pattern, now);
    }

    private static PhuongAnDinhKy LapPhuongAnQuyTac(Store s, SuaQuyTac edit, DateOnly from, MauLap[] pattern, DateTime now)
    {
        var rule = edit.BanCu;
        var today = DateOnly.FromDateTime(GioKham.DiaPhuong(now));
        if (from < today || from < rule.Tu || edit.Den < from || (!edit.GiaHan && from > rule.Den))
            throw new NghiepVuException("Kiểm tra mốc hiệu lực và ngày kết thúc mới.");
        if (pattern.Length == 0 || pattern.Any(item => item.ThuTrongTuan is < 1 or > 7 || item.Ca is not ("SANG" or "CHIEU")))
            throw new NghiepVuException("Chọn thứ và ca cho quy tắc.");

        var calendar = layQuyTacVaCaTheoNgay(s, rule.BacSi, from, edit.Den > rule.Den ? edit.Den : rule.Den);
        var shifts = calendar.CaTheoNgay;
        var proposed = new QuyTacLich(rule.BacSi, from, edit.Den, edit.Thu, edit.Ca, true) { MauDaLuu = pattern };
        var wanted = proposed.lietKeNgayVaCa(from, edit.Den).ToHashSet();
        bool CanReplace(CaTheoNgay shift) => !edit.GiaHan && shift.MaQuyTacNguon == rule.Ma && !shift.DaChinhRieng && shift.DangMo;
        var remove = shifts.Where(shift => CanReplace(shift) && !wanted.Contains((shift.Ngay, shift.Ca))).ToArray();
        var keepWithNewRule = shifts.Where(shift => CanReplace(shift) && wanted.Contains((shift.Ngay, shift.Ca))).ToArray();
        foreach (var shift in remove)
        {
            if (shift.BatDau <= now) throw new NghiepVuException("Ca cần sửa đã bắt đầu.");
            KiemTraThamChieu(s, shift.MaCaNgay);
        }
        var add = new List<CaTheoNgay>();
        var existingShifts = shifts.ToDictionary(shift => (shift.Ngay, shift.Ca));
        var retained = shifts.Except(remove).ToLookup(shift => shift.Ngay);
        foreach (var item in wanted.OrderBy(item => item.Ngay).ThenBy(item => item.Ca == "SANG" ? 0 : 1))
        {
            if (existingShifts.TryGetValue(item, out var existing))
            {
                if (existing.DangMo && !existing.DaChinhRieng &&
                    existing.MaQuyTacNguon.HasValue && existing.MaQuyTacNguon != rule.Ma)
                    throw new NghiepVuException($"Trùng quy tắc khác ngày {item.Ngay:dd/MM/yyyy}.");
                continue;
            }
            var shift = CaChuan(item.Ngay, item.Ca);
            if (shift.BatDau <= now ||
                retained[item.Ngay].Any(current => current.BatDau < shift.KetThuc && current.KetThuc > shift.BatDau))
                throw new NghiepVuException("Ca mới chồng giờ hoặc đã bắt đầu.");
            add.Add(shift);
        }

        var preview = new XemTruocLich(
            $"QT{rule.Ma} · {from:dd/MM/yyyy} đến {edit.Den:dd/MM/yyyy}\nThêm {add.Count} ca, bỏ {remove.Length} ca, giữ {shifts.Count - remove.Length} ca trong phạm vi.",
            JsonSerializer.Serialize(shifts));
        return new(from, pattern, add.ToArray(), remove, keepWithNewRule, preview);
    }

    internal static XemTruocLich SuaQuyTacLich(Store s, SuaQuyTac edit, int actor, Guid key, XemTruocLich? accepted)
    {
        var rule = edit.BanCu;
        string payload = JsonSerializer.Serialize(edit);
        if (accepted != null && timKetQuaYeuCau(s, actor, key, "SUATUAN", payload) != null) return accepted;
        if (QuyTacHienHanh(s, rule.BacSi).SingleOrDefault(item => item.Ma == rule.Ma) != rule)
            throw new NghiepVuException("Quy tắc đã thay đổi. Tải lại lịch.");

        BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(s, rule.BacSi);
        var now = s.UtcNow();
        var plan = edit.GiaHan ? lapPhuongAnGiaHan(s, edit, now) : lapPhuongAnDinhKy(s, edit, now);
        return apDungToanBoNeuConHopLe(plan.XemTruoc, accepted, () =>
        {
            foreach (var shift in plan.Bo)
                s.Exec("DELETE KHUNGGIO WHERE MaCaNgay=@p0; DELETE CATHEONGAY WHERE MaCaNgay=@p0", shift.MaCaNgay);
            int ruleId;
            if (edit.GiaHan)
            {
                AnTam.QuyTacLich.giaHan(s, rule.Ma, edit.Den);
                ruleId = rule.Ma;
            }
            else
            {
                AnTam.QuyTacLich.ketThucTu(s, rule, plan.Tu);
                ruleId = AnTam.QuyTacLich.Luu(s, rule.BacSi, plan.Tu, edit.Den, plan.MauLap);
                foreach (var shift in plan.ChuyenQuyTac)
                    s.Exec("UPDATE CATHEONGAY SET MaQuyTacNguon=@p1 WHERE MaCaNgay=@p0", shift.MaCaNgay, ruleId);
            }
            foreach (var shift in plan.Them) AnTam.CaTheoNgay.taoCa(s, rule.BacSi, shift, ruleId);
            NhatKy.Ghi(s, actor, "SUATUAN", key, payload, "QUYTACLICH", ruleId.ToString(), ruleId, null);
        });
    }

    private static int kiemTraPhamViThoiDiemVaTrangThai(Store s, PhamViCa scope, DateTime now)
    {
        if (string.IsNullOrWhiteSpace(scope.LyDo)) throw new NghiepVuException("Nhập lý do thay đổi.");
        var slots = s.Read("""
            SELECT k.BatDau,k.DangMo,c.DangMo,c.BatDau,c.MaBacSi FROM KHUNGGIO k JOIN CATHEONGAY c ON k.MaCaNgay=c.MaCaNgay
            WHERE c.MaCaNgay=@p0 AND (@p1 IS NULL OR k.MaKhungGio=@p1)
            """, row => (Time: row.GetDateTime(0), Open: row.GetBoolean(1), ShiftOpen: row.GetBoolean(2),
                Start: row.GetDateTime(3), Doctor: row.GetString(4)), scope.MaCa, scope.MaKhung);
        if (slots.Count == 0 || slots.Any(item => (scope.MaKhung.HasValue ? item.Time : item.Start) <= now))
            throw new NghiepVuException("Phạm vi không tồn tại hoặc đã bắt đầu.");
        var first = slots[0];
        if (scope.MaKhung.HasValue && !first.ShiftOpen) throw new NghiepVuException("Hãy mở ca trước khi thay đổi một khung.");
        if ((scope.MaKhung.HasValue ? first.Open : first.ShiftOpen) == scope.Mo)
            throw new NghiepVuException("Phạm vi đã ở trạng thái yêu cầu.");
        if (scope.Mo) BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(s, first.Doctor);
        else
        {
            var blocking = LichHen.layLichDangChiemTrongPhamVi(s, scope);
            if (blocking.Count > 0)
                throw new NghiepVuException("Không thể đóng. Lịch bị ảnh hưởng: " + string.Join(", ", blocking.Select(id => "LH" + id)));
        }
        return slots.Count;
    }

    private static int lapPhuongAnMoLai(Store s, PhamViCa scope, DateTime now) =>
        kiemTraPhamViThoiDiemVaTrangThai(s, scope, now);

    private static void dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng(Store s, PhamViCa scope) =>
        DoiTrangThaiVaGhiNhan(s, scope, false);

    private static void DoiTrangThaiVaGhiNhan(Store s, PhamViCa scope, bool open)
    {
        if (scope.MaKhung is int slot) KhungGio.doiTrangThai(s, slot, open);
        else AnTam.CaTheoNgay.doiTrangThai(s, scope.MaCa, open);
        AnTam.CaTheoNgay.ghiNhanChinhRieng(s, scope.MaCa);
    }

    internal static string DoiTrangThai(Store s, PhamViCa scope, int actor, Guid request, bool apply)
    {
        string payload = JsonSerializer.Serialize(scope);
        if (apply && timKetQuaYeuCau(s, actor, request, "TRANGTHAICA", payload) != null) return "Đã áp dụng.";
        var now = s.UtcNow();
        int slots = scope.Mo ? lapPhuongAnMoLai(s, scope, now) : kiemTraPhamViThoiDiemVaTrangThai(s, scope, now);
        if (apply)
        {
            if (scope.Mo) DoiTrangThaiVaGhiNhan(s, scope, true);
            else dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng(s, scope);
            NhatKy.Ghi(s, actor, "TRANGTHAICA", request, payload, "CATHEONGAY", scope.MaCa.ToString(), slots, null);
        }
        return $"{(scope.Mo ? "Mở lại" : "Đóng")} {(scope.MaKhung.HasValue ? "khung" : "ca")} · {slots} khung trong phạm vi.\nLý do: {scope.LyDo}";
    }
}
