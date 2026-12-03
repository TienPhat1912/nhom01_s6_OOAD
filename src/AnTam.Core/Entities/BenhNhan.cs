namespace AnTam;

public sealed record ThongTinBenhNhan(string HoTen, DateOnly? NgaySinh);

public sealed record BenhNhan(int Ma, string HoTen, string PhanBiet)
{
    public int MaBenhNhan => Ma;
    public int MaTaiKhoan { get; init; }
    public DateOnly? NgaySinh { get; init; }

    public override string ToString() => $"{HoTen} · BN{Ma} {PhanBiet}";
    internal static BenhNhan? DocTheoMa(Store s, int maBenhNhan) => s.Read("""
        SELECT MaBenhNhan,HoTen,MaTaiKhoan,NgaySinh FROM BENHNHAN WHERE MaBenhNhan=@p0
        """, row => new BenhNhan(row.GetInt32(0), row.GetString(1), "")
        {
            MaTaiKhoan = row.GetInt32(2),
            NgaySinh = row.IsDBNull(3) ? null : DateOnly.FromDateTime(row.GetDateTime(3))
        }, maBenhNhan).SingleOrDefault();

    internal static KetQua<int> taoHoSoBenhNhan(Store s, int maTaiKhoan, ThongTinBenhNhan thongTin)
    {
        if (thongTin.NgaySinh > DateOnly.FromDateTime(GioKham.DiaPhuong(s.UtcNow())))
            return KetQua<int>.TuChoi("Ngày sinh vượt quá hôm nay.");
        return KetQua<int>.Dat(s.Count(
            "INSERT BENHNHAN(MaTaiKhoan,HoTen,NgaySinh) OUTPUT INSERTED.MaBenhNhan VALUES(@p0,@p1,@p2)",
            maTaiKhoan, thongTin.HoTen.Trim(), thongTin.NgaySinh));
    }
}
