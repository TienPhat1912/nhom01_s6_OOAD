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

    internal static List<ThayDoiQuanTriTaiKhoan> LichSuQuanTriTaiKhoan(Store s, int maTaiKhoan)
    {
        var history = new List<ThayDoiQuanTriTaiKhoan>();
        string? previousRole = null;
        foreach (var change in LichSu(s, "TAIKHOAN", maTaiKhoan.ToString()))
        {
            var entry = change.ChiTiet == null ? null : JsonSerializer.Deserialize<Entry>(change.ChiTiet);
            string? role = entry == null ? null : JsonSerializer.Deserialize<ThongTinTaiKhoan>(entry.Payload)?.VaiTro;
            history.Add(change.ThaoTac switch
            {
                "CAPTK" => new(change, null, role),
                "PHANQUYEN" => new(change, entry?.VaiTroTruoc ?? previousRole, role),
                _ => new(change, null, null)
            });
            previousRole = role ?? previousRole;
        }
        return history;
    }

    internal static List<LanApDungLich> LichSuLichLamViec(Store s, string doctor) => s.Read("""
        SELECT n.MaTaiKhoan,n.ThaoTac,n.ThoiDiem,n.MaYeuCau,n.ChiTiet
        FROM NHATKYTHAOTAC n WHERE
            ((n.ThaoTac='TAOLICH' AND n.LoaiDoiTuong='BACSI' AND n.MaDoiTuong=@p0)
            OR (n.LoaiDoiTuong='CATHEONGAY' AND EXISTS (
                SELECT 1 FROM CATHEONGAY c WHERE c.MaCaNgay=TRY_CONVERT(int,n.MaDoiTuong) AND c.MaBacSi=@p0))
            OR (n.LoaiDoiTuong='QUYTACLICH' AND EXISTS (
                SELECT 1 FROM QUYTACLICH q WHERE q.MaQuyTac=TRY_CONVERT(int,n.MaDoiTuong) AND q.MaBacSi=@p0)))
            AND n.MaYeuCau IS NOT NULL AND n.ChiTiet IS NOT NULL
        ORDER BY n.MaNhatKy
        """, row =>
        {
            Guid request = Guid.Parse(row.GetString(3));
            string op = row.GetString(1);
            string details = row.GetString(4);
            var entry = JsonSerializer.Deserialize<Entry>(details)!;
            var result = entry.Lich ?? new(doctor, op == "SUATUAN" ? [entry.Result] : [],
                op == "SUAGIOCA" ? [entry.Result] : [], [], true);
            return new LanApDungLich(request, new(row.GetInt32(0), op, row.GetDateTime(2), request, details), result);
        }, doctor);

    internal static int? Tim(Store s, int actor, string op, Guid id, string payload)
    {
        var entry = DocYeuCau(s, actor, op, id);
        if (entry == null) return null;
        if (entry.Payload != payload) throw new NghiepVuException("Mã yêu cầu đã dùng cho dữ liệu khác.");
        return entry.Result;
    }
    internal sealed record KetQuaYeuCau(string Payload, int Result, int? MaSuKien);

    internal static KetQuaYeuCau? DocYeuCau(Store s, int actor, string op, Guid id) => s.Read("""
        SELECT ChiTiet,MaSuKien FROM NHATKYTHAOTAC WHERE MaTaiKhoan=@p0 AND ThaoTac=@p1 AND MaYeuCau=@p2
        """, row =>
        {
            var entry = JsonSerializer.Deserialize<Entry>(row.GetString(0))!;
            return new KetQuaYeuCau(entry.Payload, entry.Result, row.IsDBNull(1) ? null : row.GetInt32(1));
        }, actor, op, id.ToString("D")).SingleOrDefault();
    internal static LichDaApDung? DocKetQuaLich(Store s, int nguoiThucHien, Guid maYeuCau)
    {
        var rows = s.Read("""
            SELECT TOP (2) ChiTiet FROM NHATKYTHAOTAC WHERE MaTaiKhoan=@p0 AND MaYeuCau=@p1
                AND ThaoTac IN ('TAOLICH','SUATUAN','SUAGIOCA','TRANGTHAICA') ORDER BY MaNhatKy DESC
            """, row => JsonSerializer.Deserialize<Entry>(row.GetString(0))?.Lich, nguoiThucHien, maYeuCau.ToString("D"));
        return rows.Count == 1 ? rows[0] : null;
    }

    private sealed record Entry(string Payload, int Result, LichDaApDung? Lich = null, string? VaiTroTruoc = null);
    internal static void Ghi(Store s, int actor, string op, Guid id, string payload, string kind, string target, int result,
        int? ev, LichDaApDung? lich = null, string? vaiTroTruoc = null) =>
        s.Exec("INSERT NHATKYTHAOTAC VALUES(@p0,@p1,SYSUTCDATETIME(),@p2,@p3,@p4,@p5,@p6)",
            actor, op, kind, target, JsonSerializer.Serialize(new Entry(payload, result, lich, vaiTroTruoc)), id.ToString("D"), ev);
}
