using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace AnTam;

public sealed record LichLamViec(
    string MaBacSi,
    IReadOnlyList<QuyTacLich> QuyTacLich,
    IReadOnlyList<CaTheoNgay> CaTheoNgay,
    IReadOnlyList<LanApDungLich> LichSuApDung)
{
    private const string SlotQuery = """
        SELECT k.MaKhungGio,c.MaCaNgay,k.BatDau,k.KetThuc,c.DangMo,k.DangMo,
            CAST(CASE WHEN EXISTS(SELECT 1 FROM LICHHEN l WHERE l.MaKhungGio=k.MaKhungGio AND l.TrangThai IN ('XACNHAN','TIEPNHAN')) THEN 1 ELSE 0 END AS bit),c.MaBacSi
        FROM KHUNGGIO k JOIN CATHEONGAY c ON c.MaCaNgay=k.MaCaNgay
        """;

    private static KhungGio ReadSlot(SqlDataReader row) => new(
        row.GetInt32(0), row.GetInt32(1), row.GetDateTime(2), row.GetDateTime(3),
        row.GetBoolean(4), row.GetBoolean(5), row.GetBoolean(6), row.GetString(7));

    internal static ThongTinKhungDat? kiemTraCaTheoNgayVaTrangThaiKhungGio(Store s, int maKhungGio)
    {
        var slot = s.Read(SlotQuery + " WHERE k.MaKhungGio=@p0", ReadSlot, maKhungGio).SingleOrDefault();
        return slot == null ? null : ThongTinKhungDat.Tu(slot);
    }

    internal static IReadOnlyList<CaTheoNgay> layCaVaTrangThaiTheoNgay(Store s, string maBacSi, DateOnly ngay) =>
        DocCa(s, maBacSi, ngay, ngay);

    internal static IReadOnlyList<CaTheoNgay> layCaKhungGioVaTrangThai(Store s, string maBacSi, DateOnly ngay) =>
        layCaVaTrangThaiTheoNgay(s, maBacSi, ngay);

    internal static KetQua<DuLieuLichTheoKhoang> layQuyTacVaCaTheoNgay(Store s, string maBacSi, DateOnly tuNgay, DateOnly denNgay)
    {
        if (denNgay < tuNgay) return KetQua<DuLieuLichTheoKhoang>.TuChoi("Ngày kết thúc phải từ ngày bắt đầu.");
        var rules = DocQuyTac(s, maBacSi, tuNgay, denNgay);
        var shifts = DocCa(s, maBacSi, tuNgay, denNgay);
        return KetQua<DuLieuLichTheoKhoang>.Dat(new(rules, shifts, shifts.Count == 0 ?
            rules.Count == 0 ? "Chưa có ca trong khoảng chọn." : "Quy tắc chưa sinh ca trong khoảng chọn." : null));
    }

    private static IReadOnlyList<CaTheoNgay> DocCa(Store s, string doctor, DateOnly from, DateOnly to)
    {
        var shifts = s.Read("""
            SELECT MaCaNgay,MaQuyTacNguon,NgayLamViec,MaCa,BatDau,KetThuc,DangMo,DaChinhRieng
            FROM CATHEONGAY WHERE MaBacSi=@p0 AND NgayLamViec BETWEEN @p1 AND @p2 ORDER BY NgayLamViec,BatDau
            """, r => new CaTheoNgay(DateOnly.FromDateTime(r.GetDateTime(2)), r.GetString(3), r.GetDateTime(4), r.GetDateTime(5))
            {
                MaCaNgay = r.GetInt32(0), MaQuyTacNguon = r.IsDBNull(1) ? null : r.GetInt32(1),
                DangMo = r.GetBoolean(6), DaChinhRieng = r.GetBoolean(7), MaBacSi = doctor
            }, doctor, from, to);
        var slots = s.Read(SlotQuery + " WHERE c.MaBacSi=@p0 AND c.NgayLamViec BETWEEN @p1 AND @p2 ORDER BY k.BatDau",
            ReadSlot, doctor, from, to).ToLookup(slot => slot.Ca);
        return shifts.Select(shift => shift with { KhungGio = slots[shift.MaCaNgay].ToArray() }).ToArray();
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

    internal static LichDaApDung? timKetQuaYeuCau(Store s, int nguoiThucHien, Guid maYeuCau) =>
        NhatKy.DocKetQuaLich(s, nguoiThucHien, maYeuCau);

    internal static KetQua<PhuongAnLich> lapPhuongAnTheoQuyUoc(Store s, string maBacSi, YeuCauLapLich yeuCau) =>
        KetQua<PhuongAnLich>.ThucHien(() =>
        {
            var choice = yeuCau switch
            {
                YeuCauLapLich.DinhKy rule => new QuyTacLich(maBacSi, rule.TuNgay, rule.DenNgay,
                    rule.MauLap.Select(item => item.ThuTrongTuan).Distinct().ToArray(),
                    rule.MauLap.Select(item => item.Ca).Distinct().ToArray(), true) { MauDaLuu = rule.MauLap },
                YeuCauLapLich.BoSung shift => new QuyTacLich(maBacSi, shift.Ngay, shift.Ngay, [], shift.Ca.ToArray(), false),
                _ => throw new NghiepVuException("Chọn loại lịch cần tạo.")
            };
            return LapPhuongAnTao(s, choice);
        });

    private static PhuongAnLich LapPhuongAnTao(Store s, QuyTacLich choice)
    {
        BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(s, choice.BacSi).XacNhan();
        var now = s.UtcNow();
        if (choice.TuNgay < DateOnly.FromDateTime(GioKham.DiaPhuong(now)) || choice.DenNgay < choice.TuNgay ||
            choice.Ca.Length == 0 || choice.Ca.Any(x => x is not ("SANG" or "CHIEU")) ||
            (choice.DinhKy && (choice.Thu.Length == 0 || choice.Thu.Any(x => x < 1 || x > 7))) ||
            (!choice.DinhKy && choice.DenNgay != choice.TuNgay))
            throw new NghiepVuException("Kiểm tra khoảng ngày, thứ trong tuần và ca đã chọn.");

        var calendar = layQuyTacVaCaTheoNgay(s, choice.BacSi, choice.TuNgay, choice.DenNgay).LayGiaTri();
        var shifts = choice.lietKeNgayVaCa(choice.TuNgay, choice.DenNgay).Select(item => AnTam.CaTheoNgay.CaChuan(choice.BacSi, item))
            .Select(item => new ThayDoiDuKien<CaTheoNgay>("THEM", null, item)).ToArray();
        IReadOnlyList<ThayDoiDuKien<QuyTacLich>> rules = choice.DinhKy ? [new("THEM", null, choice)] : [];
        var plan = new PhuongAnLich(choice.BacSi, "TAOLICH", calendar, rules, shifts,
            calendar.Ca.Select(item => item.MaCaNgay).ToArray(), [], null) { NoiDungYeuCau = choice.NoiDung };
        kiemTraToanBoPhuongAn(s, plan, now).XacNhan();
        return plan;
    }

    internal static KetQuaKiemTra kiemTraToanBoPhuongAn(Store s, PhuongAnLich phuongAn, DateTime hienTai)
    {
        if (phuongAn.LoaiThaoTac == "TAOLICH" && phuongAn.ThayDoiCa.Count == 0)
            return new("Khoảng đã chọn không có ca phù hợp.");
        var replaced = phuongAn.ThayDoiCa.Where(item => item.Truoc != null && item.Sau == null)
            .Select(item => item.Truoc!.MaCaNgay).ToHashSet();
        foreach (var shift in phuongAn.ThayDoiCa.Where(item => item.Truoc == null && item.Sau != null).Select(item => item.Sau!))
        {
            if (shift.BatDau <= hienTai || s.Read("""
                SELECT MaCaNgay FROM CATHEONGAY WHERE MaBacSi=@p0 AND
                    ((NgayLamViec=@p1 AND MaCa=@p2) OR (BatDau<@p4 AND KetThuc>@p3))
                """, row => row.GetInt32(0), phuongAn.MaBacSi, shift.Ngay, shift.Ca, shift.BatDau, shift.KetThuc)
                    .Any(id => !replaced.Contains(id)))
                return new($"Ca {shift.Ca} ngày {shift.Ngay:dd/MM/yyyy} đã bắt đầu hoặc trùng lịch.");
        }
        return new();
    }

    internal static int TaoLichTuYeuCau(Store s, QuyTacLich choice, int actor, Guid request)
    {
        if (NhatKy.Tim(s, actor, "TAOLICH", request, choice.NoiDung) is int count)
            return timKetQuaYeuCau(s, actor, request)?.CaDaXuLy.Count ?? count;
        if (!choice.DinhKy && choice.DenNgay != choice.TuNgay) throw new NghiepVuException("Ca bổ sung chỉ áp dụng cho một ngày.");
        var plan = lapPhuongAnTheoQuyUoc(s, choice.BacSi, YeuCauLapLich.Tu(choice)).LayGiaTri();
        return taoToanBoNeuConHopLe(s, plan with { NoiDungYeuCau = choice.NoiDung }, actor, request).LayGiaTri().CaDaXuLy.Count;
    }

    internal static KetQua<LichDaApDung> taoToanBoNeuConHopLe(Store s, PhuongAnLich phuongAn, int nguoiThucHien, Guid maYeuCau) =>
        KetQua<LichDaApDung>.ThucHien(() =>
        {
            string payload = phuongAn.NoiDungYeuCau ?? throw new NghiepVuException("Thiếu dữ liệu yêu cầu lập lịch.");
            if (NhatKy.Tim(s, nguoiThucHien, "TAOLICH", maYeuCau, payload).HasValue)
                return timKetQuaYeuCau(s, nguoiThucHien, maYeuCau) ?? new(phuongAn.MaBacSi, [], [], [], false);
            BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(s, phuongAn.MaBacSi).XacNhan();
            kiemTraToanBoPhuongAn(s, phuongAn, s.UtcNow()).XacNhan();
            var rule = phuongAn.ThayDoiQuyTac.SingleOrDefault()?.Sau;
            int? ruleId = rule == null ? null : AnTam.QuyTacLich.Luu(s, phuongAn.MaBacSi, rule.TuNgay, rule.DenNgay, rule.MauLap);
            var shifts = phuongAn.ThayDoiCa.Select(item => item.Sau!).Select(item =>
                item.taoCa(s, new(item.Ngay, item.Ca), ruleId).LayGiaTri()).ToArray();
            var saved = new LichDaApDung(phuongAn.MaBacSi, ruleId is int id ? [id] : [], shifts.Select(item => item.MaCaNgay).ToArray(),
                shifts.SelectMany(item => item.KhungGio).Select(item => item.Ma).ToArray(), true);
            NhatKy.Ghi(s, nguoiThucHien, "TAOLICH", maYeuCau, payload, "BACSI", phuongAn.MaBacSi, shifts.Length, null, saved);
            return saved;
        });

    internal static List<QuyTacDaLuu> QuyTacHienHanh(Store s, string doctor) =>
        DocQuyTac(s, doctor, DateOnly.MinValue, DateOnly.MaxValue).Where(rule => rule.DangApDung).Select(SangQuyTacDaLuu).ToList();

    private static QuyTacDaLuu SangQuyTacDaLuu(QuyTacLich rule) => new(rule.MaQuyTac, rule.BacSi, rule.TuNgay, rule.DenNgay,
        string.Join(",", rule.MauLap.Select(item => $"{item.ThuTrongTuan}/{item.Ca}")));

    private static QuyTacLich DocQuyTacTheoMa(Store s, int maQuyTac)
    {
        var doctor = s.Read("SELECT MaBacSi FROM QUYTACLICH WHERE MaQuyTac=@p0 AND DangApDung=1",
            row => row.GetString(0), maQuyTac).SingleOrDefault();
        return doctor == null ? throw new NghiepVuException("Quy tắc đã thay đổi. Tải lại lịch.") :
            DocQuyTac(s, doctor, DateOnly.MinValue, DateOnly.MaxValue).Single(rule => rule.MaQuyTac == maQuyTac);
    }

    private static (string BacSi, CaTheoNgay Ca) DocCaTheoMa(Store s, int maCaNgay)
    {
        var item = s.Read("SELECT MaBacSi,NgayLamViec FROM CATHEONGAY WHERE MaCaNgay=@p0",
            row => (BacSi: row.GetString(0), Ngay: DateOnly.FromDateTime(row.GetDateTime(1))), maCaNgay).SingleOrDefault();
        if (item.BacSi == null) throw new NghiepVuException("Ca làm việc không tồn tại.");
        return (item.BacSi, layCaKhungGioVaTrangThai(s, item.BacSi, item.Ngay).Single(shift => shift.MaCaNgay == maCaNgay));
    }

    private static KetQua<PhuongAnLich> lapPhuongAnMotNgay(Store s, int maCaNgay, KhoangGio gioMoi) =>
        KetQua<PhuongAnLich>.ThucHien(() =>
        {
            var (doctor, old) = DocCaTheoMa(s, maCaNgay);
            BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(s, doctor).XacNhan();
            if (old.GioCa == gioMoi) throw new NghiepVuException("Giờ đề xuất trùng với ca hiện tại.");
            var changed = old with { BatDau = gioMoi.BatDau, KetThuc = gioMoi.KetThuc, DaChinhRieng = true };
            var preview = new XemTruocLich(
                $"Ca {maCaNgay} · {old.Ngay:dd/MM/yyyy}\n{GioKham.DiaPhuong(old.BatDau):HH:mm}–{GioKham.DiaPhuong(old.KetThuc):HH:mm} → {GioKham.DiaPhuong(gioMoi.BatDau):HH:mm}–{GioKham.DiaPhuong(gioMoi.KetThuc):HH:mm}",
                JsonSerializer.Serialize(old));
            var plan = new PhuongAnLich(doctor, "SUAGIOCA", new([], [old]), [], [new("SUA", old, changed)], [],
                old.KhungGio.Select(slot => slot.Ma).ToArray(), null) { XemTruoc = preview };
            kiemTraPhamViTrangThaiVaChongLan(s, plan, s.UtcNow()).XacNhan();
            KiemTraThamChieu(s, plan);
            return plan;
        });

    private static KetQuaKiemTra kiemTraPhamViTrangThaiVaChongLan(Store s, PhuongAnLich phuongAn, DateTime hienTai)
    {
        if (phuongAn.LoaiThaoTac != "SUAGIOCA") return kiemTraToanBoPhuongAn(s, phuongAn, hienTai);
        var change = phuongAn.ThayDoiCa.Single();
        var before = change.Truoc!;
        var after = change.Sau!;
        if (!before.DangMo || before.BatDau <= hienTai || after.BatDau <= hienTai || after.BatDau >= after.KetThuc ||
            DateOnly.FromDateTime(GioKham.DiaPhuong(after.BatDau)) != before.Ngay ||
            DateOnly.FromDateTime(GioKham.DiaPhuong(after.KetThuc)) != before.Ngay ||
            (after.KetThuc - after.BatDau).Ticks % TimeSpan.FromMinutes(20).Ticks != 0 ||
            s.Count("SELECT COUNT(*) FROM CATHEONGAY WHERE MaBacSi=@p0 AND MaCaNgay<>@p1 AND BatDau<@p3 AND KetThuc>@p2",
                phuongAn.MaBacSi, before.MaCaNgay, after.BatDau, after.KetThuc) != 0)
            return new("Giờ ca phải còn hiệu lực, chia hết thành lượt 20 phút và không chồng ca khác.");
        return new();
    }

    private static void KiemTraThamChieu(Store s, PhuongAnLich plan)
    {
        if (LichHen.xacDinhLichBiAnhHuong(s, plan).Count > 0)
            throw new NghiepVuException("Ca cần sửa có lịch hẹn hoặc tham chiếu lịch sử. Giữ giờ khám hiện tại.");
    }

    internal static XemTruocLich SuaGioMotNgay(Store s, int shift, TimeOnly start, TimeOnly end, int actor, Guid key, XemTruocLich? accepted)
    {
        string payload = JsonSerializer.Serialize(new { shift, start, end });
        if (accepted != null && NhatKy.Tim(s, actor, "SUAGIOCA", key, payload) != null) return accepted;
        var (_, ca) = DocCaTheoMa(s, shift);
        var plan = lapPhuongAnMotNgay(s, shift, new(GioKham.Utc(ca.Ngay, start), GioKham.Utc(ca.Ngay, end))).LayGiaTri();
        if (accepted == null) return plan.XemTruoc!;
        if (accepted != plan.XemTruoc) throw new NghiepVuException("Lịch vừa thay đổi. Xem lại phương án.");
        apDungToanBoNeuConHopLe(s, plan with { NoiDungYeuCau = payload }, actor, key).LayGiaTri();
        return plan.XemTruoc!;
    }

    private static KetQua<PhuongAnLich> lapPhuongAnDinhKy(Store s, int maQuyTac, DateOnly ngayHieuLuc, DateOnly ketThucMoi,
        IReadOnlyList<MauLap> mauLapMoi) => KetQua<PhuongAnLich>.ThucHien(() =>
        LapPhuongAnQuyTac(s, DocQuyTacTheoMa(s, maQuyTac), ngayHieuLuc, ketThucMoi, mauLapMoi, giaHan: false));

    private static KetQua<PhuongAnLich> lapPhuongAnGiaHan(Store s, int maQuyTac, DateOnly denNgayMoi) =>
        KetQua<PhuongAnLich>.ThucHien(() =>
        {
            var rule = DocQuyTacTheoMa(s, maQuyTac);
            if (denNgayMoi <= rule.DenNgay) throw new NghiepVuException("Ngày kết thúc mới phải sau ngày kết thúc hiện hành.");
            return LapPhuongAnQuyTac(s, rule, rule.DenNgay.AddDays(1), denNgayMoi, rule.MauLap, giaHan: true);
        });

    private static PhuongAnLich LapPhuongAnQuyTac(Store s, QuyTacLich rule, DateOnly from, DateOnly to,
        IReadOnlyList<MauLap> pattern, bool giaHan)
    {
        var now = s.UtcNow();
        var today = DateOnly.FromDateTime(GioKham.DiaPhuong(now));
        if (from < today || from < rule.TuNgay || to < from || (!giaHan && from > rule.DenNgay))
            throw new NghiepVuException("Kiểm tra mốc hiệu lực và ngày kết thúc mới.");
        if (pattern.Count == 0 || pattern.Any(item => item.ThuTrongTuan is < 1 or > 7 || item.Ca is not ("SANG" or "CHIEU")))
            throw new NghiepVuException("Chọn thứ và ca cho quy tắc.");

        var calendar = layQuyTacVaCaTheoNgay(s, rule.BacSi, from, to > rule.DenNgay ? to : rule.DenNgay).LayGiaTri();
        var proposed = new QuyTacLich(rule.BacSi, giaHan ? rule.TuNgay : from, to,
            pattern.Select(item => item.ThuTrongTuan).Distinct().ToArray(), pattern.Select(item => item.Ca).Distinct().ToArray(), true)
        {
            MaQuyTac = giaHan ? rule.MaQuyTac : 0,
            MauDaLuu = pattern
        };
        var wanted = proposed.lietKeNgayVaCa(from, to).ToHashSet();
        var changes = new List<ThayDoiDuKien<CaTheoNgay>>();
        var removed = new List<CaTheoNgay>();
        foreach (var shift in calendar.Ca.Where(shift => !giaHan && shift.MaQuyTacNguon == rule.MaQuyTac && !shift.DaChinhRieng && shift.DangMo))
        {
            if (wanted.Contains(new(shift.Ngay, shift.Ca)))
            {
                changes.Add(new("CHUYEN_QUY_TAC", shift, shift with { MaQuyTacNguon = null }));
                continue;
            }
            if (shift.BatDau <= now) throw new NghiepVuException("Ca cần sửa đã bắt đầu.");
            removed.Add(shift);
            changes.Add(new("BO", shift, null));
        }
        var existingShifts = calendar.Ca.ToDictionary(shift => new NgayVaCa(shift.Ngay, shift.Ca));
        foreach (var item in wanted.OrderBy(item => item.Ngay).ThenBy(item => item.Ca == "SANG" ? 0 : 1))
        {
            if (existingShifts.TryGetValue(item, out var existing))
            {
                if (existing.DangMo && !existing.DaChinhRieng &&
                    existing.MaQuyTacNguon.HasValue && existing.MaQuyTacNguon != rule.MaQuyTac)
                    throw new NghiepVuException($"Trùng quy tắc khác ngày {item.Ngay:dd/MM/yyyy}.");
                continue;
            }
            changes.Add(new("THEM", null, AnTam.CaTheoNgay.CaChuan(rule.BacSi, item)));
        }
        var kept = calendar.Ca.Except(removed).Select(item => item.MaCaNgay).ToArray();
        var lockedSlots = removed.SelectMany(item => item.KhungGio).Select(item => item.Ma).ToArray();
        var preview = new XemTruocLich(
            $"QT{rule.MaQuyTac} · {from:dd/MM/yyyy} đến {to:dd/MM/yyyy}\nThêm {changes.Count(item => item.Loai == "THEM")} ca, bỏ {removed.Count} ca, giữ {kept.Length} ca trong phạm vi.",
            JsonSerializer.Serialize(calendar.Ca));
        var plan = new PhuongAnLich(rule.BacSi, "SUATUAN", calendar, [new(giaHan ? "GIA_HAN" : "THAY_THE", rule, proposed)],
            changes, kept, lockedSlots, null) { XemTruoc = preview };
        kiemTraPhamViTrangThaiVaChongLan(s, plan, now).XacNhan();
        KiemTraThamChieu(s, plan);
        return plan;
    }

    internal static XemTruocLich SuaQuyTacLich(Store s, SuaQuyTac edit, int actor, Guid key, XemTruocLich? accepted)
    {
        string payload = JsonSerializer.Serialize(edit);
        if (accepted != null && NhatKy.Tim(s, actor, "SUATUAN", key, payload) != null) return accepted;
        var rule = DocQuyTacTheoMa(s, edit.BanCu.Ma);
        if (SangQuyTacDaLuu(rule) != edit.BanCu) throw new NghiepVuException("Quy tắc đã thay đổi. Tải lại lịch.");
        BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(s, rule.BacSi).XacNhan();
        var plan = (edit.GiaHan ? lapPhuongAnGiaHan(s, rule.MaQuyTac, edit.Den) :
            lapPhuongAnDinhKy(s, rule.MaQuyTac, edit.HieuLuc, edit.Den,
                edit.Thu.Distinct().SelectMany(day => edit.Ca.Distinct().Select(period => new MauLap(day, period))).ToArray())).LayGiaTri();
        if (accepted == null) return plan.XemTruoc!;
        if (accepted != plan.XemTruoc) throw new NghiepVuException("Lịch vừa thay đổi. Xem lại phương án.");
        apDungToanBoNeuConHopLe(s, plan with { NoiDungYeuCau = payload }, actor, key).LayGiaTri();
        return plan.XemTruoc!;
    }

    private static KetQua<LichDaApDung> apDungToanBoNeuConHopLe(Store s, PhuongAnLich phuongAn, int nguoiThucHien, Guid maYeuCau) =>
        KetQua<LichDaApDung>.ThucHien(() =>
        {
            string payload = phuongAn.NoiDungYeuCau ?? throw new NghiepVuException("Thiếu dữ liệu yêu cầu áp dụng lịch.");
            if (NhatKy.Tim(s, nguoiThucHien, phuongAn.LoaiThaoTac, maYeuCau, payload).HasValue)
                return timKetQuaYeuCau(s, nguoiThucHien, maYeuCau) ?? new(phuongAn.MaBacSi, [], [], [], false);
            if (phuongAn.PhamVi is { } scope)
            {
                kiemTraPhamViThoiDiemVaTrangThai(s, scope, s.UtcNow()).XacNhan();
                return LuuTrangThai(s, phuongAn, scope, nguoiThucHien, maYeuCau, payload);
            }
            BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(s, phuongAn.MaBacSi).XacNhan();
            kiemTraPhamViTrangThaiVaChongLan(s, phuongAn, s.UtcNow()).XacNhan();
            KiemTraThamChieu(s, phuongAn);
            return phuongAn.LoaiThaoTac switch
            {
                "SUAGIOCA" => LuuGioCa(s, phuongAn, nguoiThucHien, maYeuCau, payload),
                "SUATUAN" => LuuQuyTac(s, phuongAn, nguoiThucHien, maYeuCau, payload),
                _ => throw new NghiepVuException("Phương án lịch làm việc không hợp lệ.")
            };
        });

    private static LichDaApDung LuuGioCa(Store s, PhuongAnLich plan, int actor, Guid request, string payload)
    {
        var change = plan.ThayDoiCa.Single();
        var before = change.Truoc!;
        var after = change.Sau!;
        var wanted = new HashSet<KhoangGio>();
        for (var start = after.BatDau; start < after.KetThuc; start = start.AddMinutes(20))
            wanted.Add(new(start, start.AddMinutes(20)));
        var current = before.KhungGio.Select(slot => slot.GioKhung).ToHashSet();
        var removed = before.KhungGio.Where(slot => !wanted.Contains(slot.GioKhung))
            .Select(slot => new ThayDoiDuKien<DuLieuKhung>("BO", new(slot.Ma, slot.GioKhung, slot.DangMo), null));
        var added = wanted.Except(current).OrderBy(slot => slot.BatDau)
            .Select(slot => new ThayDoiDuKien<DuLieuKhung>("THEM", null, new(null, slot, true)));
        before.apDungThayDoiKhung(s, after.GioCa, removed.Concat(added).ToArray()).XacNhan();
        var saved = DocCaTheoMa(s, before.MaCaNgay).Ca;
        var result = new LichDaApDung(plan.MaBacSi, [], [before.MaCaNgay],
            before.KhungGio.Concat(saved.KhungGio).Select(slot => slot.Ma).Distinct().ToArray(), true);
        NhatKy.Ghi(s, actor, "SUAGIOCA", request, payload, "CATHEONGAY", before.MaCaNgay.ToString(), before.MaCaNgay, null, result);
        return result;
    }

    private static LichDaApDung LuuQuyTac(Store s, PhuongAnLich plan, int actor, Guid request, string payload)
    {
        var change = plan.ThayDoiQuyTac.Single();
        var before = change.Truoc!;
        var after = change.Sau!;
        int ruleId = before.MaQuyTac;
        if (change.Loai == "GIA_HAN")
        {
            before.giaHan(s, after.DenNgay).XacNhan();
        }
        else
        {
            before.ketThucTu(s, after.TuNgay).XacNhan();
            ruleId = AnTam.QuyTacLich.Luu(s, plan.MaBacSi, after.TuNgay, after.DenNgay, after.MauLap);
        }
        var shiftIds = new List<int>();
        var slotIds = new List<int>(plan.MaKhungBiTacDong);
        foreach (var shift in plan.ThayDoiCa)
        {
            if (shift.Truoc is { } old)
            {
                shiftIds.Add(old.MaCaNgay);
                if (shift.Sau == null) s.Exec("DELETE KHUNGGIO WHERE MaCaNgay=@p0; DELETE CATHEONGAY WHERE MaCaNgay=@p0", old.MaCaNgay);
                else s.Exec("UPDATE CATHEONGAY SET MaQuyTacNguon=@p1 WHERE MaCaNgay=@p0", old.MaCaNgay, ruleId);
            }
            else if (shift.Sau is { } added)
            {
                var saved = added.taoCa(s, new(added.Ngay, added.Ca), ruleId).LayGiaTri();
                shiftIds.Add(saved.MaCaNgay);
                slotIds.AddRange(saved.KhungGio.Select(slot => slot.Ma));
            }
        }
        var result = new LichDaApDung(plan.MaBacSi, ruleId == before.MaQuyTac ? [ruleId] : [before.MaQuyTac, ruleId], shiftIds, slotIds, true);
        NhatKy.Ghi(s, actor, "SUATUAN", request, payload, "QUYTACLICH", ruleId.ToString(), ruleId, null, result);
        return result;
    }

    private static KetQuaKiemTra kiemTraPhamViThoiDiemVaTrangThai(Store s, PhamViCa phamVi, DateTime hienTai) =>
        KetQuaKiemTra.KiemTra(() =>
        {
            if (string.IsNullOrWhiteSpace(phamVi.LyDo)) throw new NghiepVuException("Nhập lý do thay đổi.");
            var (doctor, shift) = DocCaTheoMa(s, phamVi.MaCa);
            var slot = shift.KhungGio.SingleOrDefault(item => item.Ma == phamVi.MaKhung);
            if ((phamVi.MaKhung.HasValue && slot == null) || (slot?.BatDau ?? shift.BatDau) <= hienTai)
                throw new NghiepVuException("Phạm vi không tồn tại hoặc đã bắt đầu.");
            if (slot != null && !shift.DangMo) throw new NghiepVuException("Hãy mở ca trước khi thay đổi một khung.");
            if ((slot?.DangMo ?? shift.DangMo) == phamVi.Mo) throw new NghiepVuException("Phạm vi đã ở trạng thái yêu cầu.");
            if (phamVi.Mo) BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(s, doctor).XacNhan();
            else
            {
                var blocking = LichHen.layLichDangChiemTrongPhamVi(s, phamVi);
                if (blocking.Count > 0)
                    throw new NghiepVuException("Không thể đóng. Lịch bị ảnh hưởng: " + string.Join(", ", blocking.Select(item => "LH" + item.MaLichHen)));
            }
        });

    private static KetQua<PhuongAnLich> lapPhuongAnMoLai(Store s, PhamViCa phamVi, string lyDo) =>
        KetQua<PhuongAnLich>.ThucHien(() => LapPhuongAnTrangThai(s, phamVi with { Mo = true, LyDo = lyDo }));

    private static PhuongAnLich LapPhuongAnTrangThai(Store s, PhamViCa scope)
    {
        kiemTraPhamViThoiDiemVaTrangThai(s, scope, s.UtcNow()).XacNhan();
        var (doctor, shift) = DocCaTheoMa(s, scope.MaCa);
        var affected = shift.KhungGio.Where(slot => scope.MaKhung == null || slot.Ma == scope.MaKhung).Select(slot => slot.Ma).ToArray();
        var saved = shift with
        {
            DaChinhRieng = true,
            DangMo = scope.MaKhung.HasValue ? shift.DangMo : scope.Mo,
            KhungGio = shift.KhungGio.Select(slot => affected.Contains(slot.Ma) ? slot with
            {
                DangMo = scope.Mo,
                CaMo = scope.MaKhung.HasValue ? shift.DangMo : scope.Mo
            } : slot).ToArray()
        };
        return new(doctor, "TRANGTHAICA", new([], [shift]), [], [new(scope.Mo ? "MO" : "DONG", shift, saved)], [], affected, scope.LyDo)
        {
            PhamVi = scope,
            NoiDungYeuCau = JsonSerializer.Serialize(scope)
        };
    }

    private static KetQua<LichDaApDung> dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng(Store s, PhamViCa phamVi, string lyDo,
        int nguoiThucHien, Guid maYeuCau) => KetQua<LichDaApDung>.ThucHien(() =>
        {
            var plan = LapPhuongAnTrangThai(s, phamVi with { Mo = false, LyDo = lyDo });
            return apDungToanBoNeuConHopLe(s, plan, nguoiThucHien, maYeuCau).LayGiaTri();
        });

    private static LichDaApDung LuuTrangThai(Store s, PhuongAnLich plan, PhamViCa scope, int actor, Guid request, string payload)
    {
        var ca = plan.ThayDoiCa.Single().Truoc!;
        if (scope.MaKhung is int id) ca.KhungGio.Single(slot => slot.Ma == id).doiTrangThai(s, scope.Mo).XacNhan();
        else ca.doiTrangThai(s, scope.Mo).XacNhan();
        ca.ghiNhanChinhRieng(s).XacNhan();
        var result = new LichDaApDung(plan.MaBacSi, [], [scope.MaCa], plan.MaKhungBiTacDong, true);
        NhatKy.Ghi(s, actor, "TRANGTHAICA", request, payload, "CATHEONGAY", scope.MaCa.ToString(), plan.MaKhungBiTacDong.Count, null, result);
        return result;
    }

    internal static string DoiTrangThai(Store s, PhamViCa scope, int actor, Guid request, bool apply)
    {
        string payload = JsonSerializer.Serialize(scope);
        if (apply && NhatKy.Tim(s, actor, "TRANGTHAICA", request, payload).HasValue) return "Đã áp dụng.";
        int count;
        if (apply && !scope.Mo)
            count = dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng(s, scope, scope.LyDo, actor, request).LayGiaTri().KhungDaXuLy.Count;
        else
        {
            var plan = scope.Mo ? lapPhuongAnMoLai(s, scope, scope.LyDo).LayGiaTri() : LapPhuongAnTrangThai(s, scope);
            count = plan.MaKhungBiTacDong.Count;
            if (apply) apDungToanBoNeuConHopLe(s, plan, actor, request).LayGiaTri();
        }
        return $"{(scope.Mo ? "Mở lại" : "Đóng")} {(scope.MaKhung.HasValue ? "khung" : "ca")} · {count} khung trong phạm vi.\nLý do: {scope.LyDo}";
    }
}
