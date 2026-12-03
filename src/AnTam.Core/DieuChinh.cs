namespace AnTam;

public sealed record PhamViCa(int MaCa, int? MaKhung, bool Mo, string LyDo);
public sealed partial class PhongKham
{
    public string DoiTrangThaiCa(PhienDangNhap session, PhamViCa phamVi, Guid request, bool apply) => db.Run(s =>
    {
        session.KiemTra(s, "QTV");
        return LichLamViec.DoiTrangThai(s, phamVi, session.MaTaiKhoan, request, apply);
    }, apply);
}
