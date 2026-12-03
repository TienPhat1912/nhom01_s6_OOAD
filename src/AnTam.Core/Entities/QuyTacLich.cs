using System.Text.Json;

namespace AnTam;

public sealed record QuyTacLich(string BacSi, DateOnly TuNgay, DateOnly DenNgay, int[] Thu, string[] Ca, bool DinhKy)
{
    public int MaQuyTac { get; init; }
    public bool DangApDung { get; init; } = true;
    public IReadOnlyList<MauLap> MauLap => MauDaLuu ?? Thu.Distinct().SelectMany(day => Ca.Distinct().Select(period => new MauLap(day, period))).ToArray();
    internal IReadOnlyList<MauLap>? MauDaLuu { get; init; }

    internal string NoiDung => JsonSerializer.Serialize(new { BacSi, TuNgay, DenNgay, Thu = Thu.Distinct().Order(), Ca = Ca.Distinct().Order(), DinhKy });

    internal IEnumerable<NgayVaCa> lietKeNgayVaCa(DateOnly tuNgay, DateOnly denNgay)
    {
        var pattern = MauLap;
        for (var date = tuNgay; date <= denNgay; date = date.AddDays(1))
        {
            int weekday = ((int)date.DayOfWeek + 6) % 7 + 1;
            var periods = DinhKy ? pattern.Where(item => item.ThuTrongTuan == weekday).Select(item => item.Ca) : Ca.Distinct();
            foreach (var period in periods) yield return new(date, period);
            if (date == denNgay) yield break;
        }
    }

    internal static int Luu(Store s, string doctor, DateOnly from, DateOnly to, IEnumerable<MauLap> pattern)
    {
        int id = s.Count("INSERT QUYTACLICH OUTPUT INSERTED.MaQuyTac VALUES(@p0,@p1,@p2,1)", doctor, from, to);
        foreach (var item in pattern)
            s.Exec("INSERT MAULAPTUAN VALUES(@p0,@p1,@p2)", id, item.ThuTrongTuan, item.Ca);
        return id;
    }

    internal KetQuaKiemTra giaHan(Store s, DateOnly denNgayMoi)
    {
        if (denNgayMoi <= DenNgay) return new("Ngày kết thúc mới phải sau ngày kết thúc hiện hành.");
        s.Exec("UPDATE QUYTACLICH SET DenNgay=@p1 WHERE MaQuyTac=@p0", MaQuyTac, denNgayMoi);
        return new();
    }

    internal KetQuaKiemTra ketThucTu(Store s, DateOnly ngayHieuLuc)
    {
        if (ngayHieuLuc < TuNgay || ngayHieuLuc > DenNgay) return new("Ngày hiệu lực nằm ngoài quy tắc.");
        if (ngayHieuLuc == TuNgay) return ngungApDung(s);
        s.Exec("UPDATE QUYTACLICH SET DenNgay=@p1 WHERE MaQuyTac=@p0", MaQuyTac, ngayHieuLuc.AddDays(-1));
        return new();
    }

    internal KetQuaKiemTra ngungApDung(Store s)
    {
        s.Exec("UPDATE QUYTACLICH SET DangApDung=0 WHERE MaQuyTac=@p0", MaQuyTac);
        return new();
    }

    internal static void NgungTheoBacSi(Store s, string doctor)
    {
        foreach (var rule in LichLamViec.DocQuyTac(s, doctor, DateOnly.MinValue, DateOnly.MaxValue).Where(item => item.DangApDung))
            rule.ngungApDung(s).XacNhan();
    }
}

public sealed record MauLap(int ThuTrongTuan, string Ca);
