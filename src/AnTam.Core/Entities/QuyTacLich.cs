using System.Text.Json;

namespace AnTam;

public sealed record QuyTacLich(string BacSi, DateOnly TuNgay, DateOnly DenNgay, int[] Thu, string[] Ca, bool DinhKy)
{
    public int MaQuyTac { get; init; }
    public bool DangApDung { get; init; } = true;
    public IReadOnlyList<MauLap> MauLap => MauDaLuu ?? Thu.Distinct().SelectMany(day => Ca.Distinct().Select(period => new MauLap(day, period))).ToArray();
    internal IReadOnlyList<MauLap>? MauDaLuu { get; init; }

    internal string NoiDung => JsonSerializer.Serialize(new { BacSi, TuNgay, DenNgay, Thu = Thu.Distinct().Order(), Ca = Ca.Distinct().Order(), DinhKy });

    internal IEnumerable<(DateOnly Ngay, string Ca)> lietKeNgayVaCa(DateOnly from, DateOnly to)
    {
        var pattern = MauLap;
        for (var date = from; date <= to; date = date.AddDays(1))
        {
            int weekday = ((int)date.DayOfWeek + 6) % 7 + 1;
            var periods = DinhKy ? pattern.Where(item => item.ThuTrongTuan == weekday).Select(item => item.Ca) : Ca.Distinct();
            foreach (var period in periods) yield return (date, period);
            if (date == to) yield break;
        }
    }

    internal static int Luu(Store s, string doctor, DateOnly from, DateOnly to, IEnumerable<MauLap> pattern)
    {
        int id = s.Count("INSERT QUYTACLICH OUTPUT INSERTED.MaQuyTac VALUES(@p0,@p1,@p2,1)", doctor, from, to);
        foreach (var item in pattern)
            s.Exec("INSERT MAULAPTUAN VALUES(@p0,@p1,@p2)", id, item.ThuTrongTuan, item.Ca);
        return id;
    }

    internal static void giaHan(Store s, int id, DateOnly end) =>
        s.Exec("UPDATE QUYTACLICH SET DenNgay=@p1 WHERE MaQuyTac=@p0", id, end);

    internal static void ketThucTu(Store s, QuyTacDaLuu rule, DateOnly effective)
    {
        if (effective == rule.Tu) s.Exec("UPDATE QUYTACLICH SET DangApDung=0 WHERE MaQuyTac=@p0", rule.Ma);
        else s.Exec("UPDATE QUYTACLICH SET DenNgay=@p1 WHERE MaQuyTac=@p0", rule.Ma, effective.AddDays(-1));
    }

    internal static void ngungApDung(Store s, string doctor) =>
        s.Exec("UPDATE QUYTACLICH SET DangApDung=0 WHERE MaBacSi=@p0 AND DangApDung=1", doctor);
}

public sealed record MauLap(int ThuTrongTuan, string Ca);
