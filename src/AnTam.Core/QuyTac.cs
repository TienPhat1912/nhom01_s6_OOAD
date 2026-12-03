namespace AnTam;

public sealed record QuyTacDaLuu(int Ma, string BacSi, DateOnly Tu, DateOnly Den, string Mau)
{
    public override string ToString() => $"QT{Ma} · {Tu:dd/MM/yyyy} – {Den:dd/MM/yyyy} · {Mau}";
}
public sealed record SuaQuyTac(QuyTacDaLuu BanCu, DateOnly HieuLuc, DateOnly Den, int[] Thu, string[] Ca, bool GiaHan);
public sealed record XemTruocLich(string NoiDung, string DauVet);
public sealed partial class PhongKham
{
    public List<QuyTacDaLuu> QuyTac(PhienDangNhap session, string doctor) => db.Run(s =>
    {
        session.KiemTra(s, "QTV");
        return LichLamViec.QuyTacHienHanh(s, doctor);
    });

    public XemTruocLich SuaGioCa(PhienDangNhap session, int shift, TimeOnly start, TimeOnly end, Guid key, XemTruocLich? accepted = null) =>
        db.Run(s =>
        {
            session.KiemTra(s, "QTV");
            return LichLamViec.SuaGioMotNgay(s, shift, start, end, session.MaTaiKhoan, key, accepted);
        }, accepted != null);

    public XemTruocLich SuaLichTuan(PhienDangNhap session, SuaQuyTac edit, Guid key, XemTruocLich? accepted = null) =>
        db.Run(s =>
        {
            session.KiemTra(s, "QTV");
            return LichLamViec.SuaQuyTacLich(s, edit, session.MaTaiKhoan, key, accepted);
        }, accepted != null);
}
