namespace AnTam;

public sealed record KhungGio(int Ma, int Ca, DateTime BatDau, DateTime KetThuc, bool CaMo, bool DangMo, bool DaDat, string BacSi)
{
    public int MaKhungGio => Ma;
    public KhoangGio GioKhung => new(BatDau, KetThuc);

    internal bool kiemTraMoVaChuaBatDau(DateTime now) => DangMo && BatDau > now;

    internal static void doiTrangThai(Store s, int slot, bool open) =>
        s.Exec("UPDATE KHUNGGIO SET DangMo=@p1 WHERE MaKhungGio=@p0", slot, open);

    public override string ToString() => $"{GioKham.DiaPhuong(BatDau):HH:mm} – {GioKham.DiaPhuong(KetThuc):HH:mm}";
}
