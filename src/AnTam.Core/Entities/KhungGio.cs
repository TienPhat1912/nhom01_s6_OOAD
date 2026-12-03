namespace AnTam;

public sealed record KhungGio(int Ma, int Ca, DateTime BatDau, DateTime KetThuc, bool CaMo, bool DangMo, bool DaDat, string BacSi)
{
    public int MaKhungGio => Ma;
    public KhoangGio GioKhung => new(BatDau, KetThuc);

    internal KetQuaKiemTra kiemTraMoVaChuaBatDau(DateTime hienTai) =>
        DangMo && BatDau > hienTai ? new() : new("Khung đã đóng hoặc đã đến giờ bắt đầu.");

    internal KetQuaKiemTra doiTrangThai(Store s, bool dangMo)
    {
        s.Exec("UPDATE KHUNGGIO SET DangMo=@p1 WHERE MaKhungGio=@p0", Ma, dangMo);
        return new();
    }

    public override string ToString() => $"{GioKham.DiaPhuong(BatDau):HH:mm} – {GioKham.DiaPhuong(KetThuc):HH:mm}";
}
