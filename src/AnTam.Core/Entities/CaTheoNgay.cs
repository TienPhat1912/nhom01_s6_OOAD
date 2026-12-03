namespace AnTam;

public sealed record KhoangGio(DateTime BatDau, DateTime KetThuc);
public sealed record DuLieuKhung(int? MaKhungGio, KhoangGio GioKhung, bool DangMo);

public sealed record CaTheoNgay(DateOnly Ngay, string Ca, DateTime BatDau, DateTime KetThuc)
{
    public int MaCaNgay { get; init; }
    public int? MaQuyTacNguon { get; init; }
    public DateOnly NgayLamViec => Ngay;
    public KhoangGio GioCa => new(BatDau, KetThuc);
    public bool DangMo { get; init; } = true;
    public bool DaChinhRieng { get; init; }
    public IReadOnlyList<KhungGio> KhungGio { get; init; } = [];
    internal string MaBacSi { get; init; } = "";

    internal KetQua<CaTheoNgay> taoCa(Store s, NgayVaCa ngayVaCa, int? maQuyTacNguon)
    {
        var shift = CaChuan(MaBacSi, ngayVaCa);
        var id = s.Count("INSERT CATHEONGAY OUTPUT INSERTED.MaCaNgay VALUES(@p0,@p1,@p2,@p3,@p4,@p5,1,0)",
            MaBacSi, maQuyTacNguon, shift.Ngay, shift.Ca, shift.BatDau, shift.KetThuc);
        var slots = new List<KhungGio>();
        for (var time = shift.BatDau; time.AddMinutes(20) <= shift.KetThuc; time = time.AddMinutes(20))
        {
            var end = time.AddMinutes(20);
            int slot = s.Count("INSERT KHUNGGIO OUTPUT INSERTED.MaKhungGio VALUES(@p0,@p1,@p2,1)", id, time, end);
            slots.Add(new(slot, id, time, end, true, true, false, MaBacSi));
        }
        return KetQua<CaTheoNgay>.Dat(shift with { MaCaNgay = id, MaQuyTacNguon = maQuyTacNguon, KhungGio = slots });
    }

    internal static CaTheoNgay CaChuan(string maBacSi, NgayVaCa ngayVaCa)
    {
        var start = GioKham.Utc(ngayVaCa.Ngay, new TimeOnly(ngayVaCa.Ca == "SANG" ? 7 : 13, 0));
        return new(ngayVaCa.Ngay, ngayVaCa.Ca, start, start.AddHours(4)) { MaBacSi = maBacSi };
    }

    internal KetQuaKiemTra apDungThayDoiKhung(Store s, KhoangGio gioMoi, IReadOnlyList<ThayDoiDuKien<DuLieuKhung>> thayDoiKhung)
    {
        foreach (var change in thayDoiKhung)
        {
            if (change.Truoc?.MaKhungGio is int oldId && change.Sau == null)
                s.Exec("DELETE KHUNGGIO WHERE MaCaNgay=@p0 AND MaKhungGio=@p1", MaCaNgay, oldId);
            if (change.Truoc == null && change.Sau is { } newSlot)
                s.Exec("INSERT KHUNGGIO VALUES(@p0,@p1,@p2,@p3)", MaCaNgay, newSlot.GioKhung.BatDau,
                    newSlot.GioKhung.KetThuc, newSlot.DangMo);
        }
        s.Exec("UPDATE CATHEONGAY SET BatDau=@p1,KetThuc=@p2 WHERE MaCaNgay=@p0", MaCaNgay, gioMoi.BatDau, gioMoi.KetThuc);
        return ghiNhanChinhRieng(s);
    }

    internal KetQuaKiemTra doiTrangThai(Store s, bool dangMo)
    {
        s.Exec("UPDATE CATHEONGAY SET DangMo=@p1 WHERE MaCaNgay=@p0", MaCaNgay, dangMo);
        s.Exec("UPDATE KHUNGGIO SET DangMo=@p1 WHERE MaCaNgay=@p0", MaCaNgay, dangMo);
        return new();
    }

    internal KetQuaKiemTra ghiNhanChinhRieng(Store s)
    {
        s.Exec("UPDATE CATHEONGAY SET DaChinhRieng=1 WHERE MaCaNgay=@p0", MaCaNgay);
        return new();
    }
}
