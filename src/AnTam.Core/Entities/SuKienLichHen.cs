namespace AnTam;

public sealed record DuLieuThayDoiLichHen(int MaTaiKhoan, string Loai, DateTime ThoiDiem,
    string? TrangThaiTruoc, string TrangThaiSau, int? MaKhungGioTruoc, int? MaKhungGioSau, string? LyDo);

public sealed record SuKienLichHen(int MaThayDoi, int MaLichHen, DuLieuThayDoiLichHen DuLieu)
{
    internal static int ghiNhan(Store s, int id, int actor, string op, string? before, string after, int? oldSlot, int? newSlot, string? reason) =>
        s.Count("INSERT SUKIENLICHHEN OUTPUT INSERTED.MaSuKien VALUES(@p0,@p1,@p2,SYSUTCDATETIME(),@p3,@p4,@p5,@p6,@p7)", id, actor, op, before, after, oldSlot, newSlot, reason);

    internal static List<SuKienLichHen> DocTheoLich(Store s, int id) => s.Read("""
        SELECT MaSuKien,MaLichHen,MaTaiKhoan,LoaiSuKien,ThoiDiem,TrangThaiTruoc,TrangThaiSau,MaKhungGioTruoc,MaKhungGioSau,LyDo
        FROM SUKIENLICHHEN WHERE MaLichHen=@p0 ORDER BY MaSuKien
        """, row => new SuKienLichHen(row.GetInt32(0), row.GetInt32(1),
            new DuLieuThayDoiLichHen(row.GetInt32(2), row.GetString(3), row.GetDateTime(4),
                row.IsDBNull(5) ? null : row.GetString(5), row.GetString(6), row.IsDBNull(7) ? null : row.GetInt32(7),
                row.IsDBNull(8) ? null : row.GetInt32(8), row.IsDBNull(9) ? null : row.GetString(9))), id);
}
