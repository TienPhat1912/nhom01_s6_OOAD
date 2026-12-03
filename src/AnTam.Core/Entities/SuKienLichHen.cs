namespace AnTam;

public sealed record ThayDoiLichHen(int MaTaiKhoan, string Loai, DateTime ThoiDiem,
    string? TrangThaiTruoc, string TrangThaiSau, int? MaKhungGioTruoc, int? MaKhungGioSau, string? LyDo, Guid? MaYeuCau = null);

public sealed record SuKienLichHen(int MaThayDoi, int MaLichHen, ThayDoiLichHen DuLieu)
{
    internal static KetQua<SuKienLichHen> ghiNhan(Store s, int maLichHen, ThayDoiLichHen thayDoi)
    {
        int id = s.Count("INSERT SUKIENLICHHEN OUTPUT INSERTED.MaSuKien VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8)",
            maLichHen, thayDoi.MaTaiKhoan, thayDoi.Loai, thayDoi.ThoiDiem, thayDoi.TrangThaiTruoc,
            thayDoi.TrangThaiSau, thayDoi.MaKhungGioTruoc, thayDoi.MaKhungGioSau, thayDoi.LyDo);
        return KetQua<SuKienLichHen>.Dat(new(id, maLichHen, thayDoi));
    }

    internal static List<SuKienLichHen> DocTheoLich(Store s, int id) => s.Read("""
        SELECT e.MaSuKien,e.MaLichHen,e.MaTaiKhoan,e.LoaiSuKien,e.ThoiDiem,e.TrangThaiTruoc,e.TrangThaiSau,
            e.MaKhungGioTruoc,e.MaKhungGioSau,e.LyDo,n.MaYeuCau
        FROM SUKIENLICHHEN e LEFT JOIN NHATKYTHAOTAC n ON n.MaSuKien=e.MaSuKien
        WHERE e.MaLichHen=@p0 ORDER BY e.MaSuKien
        """, row => new SuKienLichHen(row.GetInt32(0), row.GetInt32(1),
            new ThayDoiLichHen(row.GetInt32(2), row.GetString(3), row.GetDateTime(4),
                row.IsDBNull(5) ? null : row.GetString(5), row.GetString(6), row.IsDBNull(7) ? null : row.GetInt32(7),
                row.IsDBNull(8) ? null : row.GetInt32(8), row.IsDBNull(9) ? null : row.GetString(9),
                !row.IsDBNull(10) && Guid.TryParse(row.GetString(10), out var request) ? request : null)), id);
}
