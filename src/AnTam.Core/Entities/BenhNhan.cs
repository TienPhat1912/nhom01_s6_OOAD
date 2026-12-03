namespace AnTam;

public sealed record BenhNhan(int Ma, string HoTen, string PhanBiet)
{
    public int MaBenhNhan => Ma;
    public int MaTaiKhoan { get; init; }
    public DateOnly? NgaySinh { get; init; }

    public override string ToString() => $"{HoTen} · BN{Ma} {PhanBiet}";
    internal static int taoHoSoBenhNhan(Store s, int account, string name, DateOnly? birth) =>
        s.Count("INSERT BENHNHAN(MaTaiKhoan,HoTen,NgaySinh) OUTPUT INSERTED.MaBenhNhan VALUES(@p0,@p1,@p2)", account, name.Trim(), birth);
}
