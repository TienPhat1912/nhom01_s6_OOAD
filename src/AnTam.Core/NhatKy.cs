using System.Text.Json;

namespace AnTam;

public sealed record DauVetCapNhat(int MaNguoiThucHien, string ThaoTac, DateTime ThoiDiem, Guid? MaYeuCau, string? ChiTiet);

internal static class NhatKy
{
    internal static List<DauVetCapNhat> LichSu(Store s, string kind, string target) => s.Read("""
        SELECT MaTaiKhoan,ThaoTac,ThoiDiem,MaYeuCau,ChiTiet
        FROM NHATKYTHAOTAC WHERE LoaiDoiTuong=@p0 AND MaDoiTuong=@p1 ORDER BY MaNhatKy
        """, row => new DauVetCapNhat(row.GetInt32(0), row.GetString(1), row.GetDateTime(2),
            row.IsDBNull(3) || !Guid.TryParse(row.GetString(3), out var request) ? null : request,
            row.IsDBNull(4) ? null : row.GetString(4)), kind, target);

    internal static List<DauVetCapNhat> LichSuLichLamViec(Store s, string doctor) => s.Read("""
        SELECT n.MaTaiKhoan,n.ThaoTac,n.ThoiDiem,n.MaYeuCau,n.ChiTiet
        FROM NHATKYTHAOTAC n WHERE
            (n.ThaoTac='TAOLICH' AND n.LoaiDoiTuong='BACSI' AND n.MaDoiTuong=@p0)
            OR (n.LoaiDoiTuong='CATHEONGAY' AND EXISTS (
                SELECT 1 FROM CATHEONGAY c WHERE c.MaCaNgay=TRY_CONVERT(int,n.MaDoiTuong) AND c.MaBacSi=@p0))
            OR (n.LoaiDoiTuong='QUYTACLICH' AND EXISTS (
                SELECT 1 FROM QUYTACLICH q WHERE q.MaQuyTac=TRY_CONVERT(int,n.MaDoiTuong) AND q.MaBacSi=@p0))
        ORDER BY n.MaNhatKy
        """, row => new DauVetCapNhat(row.GetInt32(0), row.GetString(1), row.GetDateTime(2),
            row.IsDBNull(3) || !Guid.TryParse(row.GetString(3), out var request) ? null : request,
            row.IsDBNull(4) ? null : row.GetString(4)), doctor);

    internal static int? Tim(Store s, int actor, string op, Guid id, string payload)
    {
        var row = s.Read("SELECT ChiTiet FROM NHATKYTHAOTAC WHERE MaTaiKhoan=@p0 AND ThaoTac=@p1 AND MaYeuCau=@p2", r => r.GetString(0), actor, op, id.ToString("D")).SingleOrDefault();
        if (row == null) return null;
        var entry = JsonSerializer.Deserialize<Entry>(row)!;
        if (entry.Payload != payload) throw new NghiepVuException("Mã yêu cầu đã dùng cho dữ liệu khác.");
        return entry.Result;
    }
    private sealed record Entry(string Payload, int Result);
    internal static void Ghi(Store s, int actor, string op, Guid id, string payload, string kind, string target, int result, int? ev) =>
        s.Exec("INSERT NHATKYTHAOTAC VALUES(@p0,@p1,SYSUTCDATETIME(),@p2,@p3,@p4,@p5,@p6)",
            actor, op, kind, target, JsonSerializer.Serialize(new Entry(payload, result)), id.ToString("D"), ev);
}
