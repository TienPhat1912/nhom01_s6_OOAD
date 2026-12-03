namespace AnTam;

public sealed record KhoangGio(DateTime BatDau, DateTime KetThuc);

public sealed record CaTheoNgay(DateOnly Ngay, string Ca, DateTime BatDau, DateTime KetThuc)
{
    public int MaCaNgay { get; init; }
    public int? MaQuyTacNguon { get; init; }
    public DateOnly NgayLamViec => Ngay;
    public KhoangGio GioCa => new(BatDau, KetThuc);
    public bool DangMo { get; init; } = true;
    public bool DaChinhRieng { get; init; }
    public IReadOnlyList<KhungGio> KhungGio { get; init; } = [];

    internal static int taoCa(Store s, string doctor, CaTheoNgay shift, int? rule)
    {
        var id = s.Count("INSERT CATHEONGAY OUTPUT INSERTED.MaCaNgay VALUES(@p0,@p1,@p2,@p3,@p4,@p5,1,0)",
            doctor, rule, shift.Ngay, shift.Ca, shift.BatDau, shift.KetThuc);
        LichLamViec.TaoKhung(s, id, shift.BatDau, shift.KetThuc);
        return id;
    }

    internal static void apDungThayDoiKhung(Store s, int shift, DateTime start, DateTime end)
    {
        // Preserve the identifiers of slots that remain at the same time.
        s.Exec("DELETE KHUNGGIO WHERE MaCaNgay=@p0 AND (BatDau<@p1 OR KetThuc>@p2 OR DATEDIFF_BIG(second,@p1,BatDau)%1200<>0)", shift, start, end);
        for (var slot = start; slot < end; slot = slot.AddMinutes(20))
            s.Exec("IF NOT EXISTS(SELECT 1 FROM KHUNGGIO WHERE MaCaNgay=@p0 AND BatDau=@p1) INSERT KHUNGGIO VALUES(@p0,@p1,@p2,1)",
                shift, slot, slot.AddMinutes(20));
        s.Exec("UPDATE CATHEONGAY SET BatDau=@p1,KetThuc=@p2 WHERE MaCaNgay=@p0", shift, start, end);
        ghiNhanChinhRieng(s, shift);
    }

    internal static void doiTrangThai(Store s, int shift, bool open) =>
        s.Exec("UPDATE CATHEONGAY SET DangMo=@p1 WHERE MaCaNgay=@p0", shift, open);

    internal static void ghiNhanChinhRieng(Store s, int shift) =>
        s.Exec("UPDATE CATHEONGAY SET DaChinhRieng=1 WHERE MaCaNgay=@p0", shift);
}
