namespace AnTam;

public sealed record PhamViCa(int MaCa, int? MaKhung, bool Mo, string LyDo);
public sealed partial class PhongKham
{
    public string DoiTrangThaiCa(PhienDangNhap session, PhamViCa phamVi, Guid request, bool apply) => db.Run(s =>
    {
        session.KiemTra(s, "QTV");
        string payload = System.Text.Json.JsonSerializer.Serialize(phamVi);
        if (apply && NhatKy.Tim(s, session.TaiKhoan.Ma, "TRANGTHAICA", request, payload) != null) return "Đã áp dụng.";
        if (string.IsNullOrWhiteSpace(phamVi.LyDo)) throw new NghiepVuException("Nhập lý do thay đổi.");
        var slots = s.Read("""
            SELECT k.MaKhungGio,k.BatDau,k.DangMo,c.DangMo,c.BatDau,c.MaBacSi FROM KHUNGGIO k JOIN CATHEONGAY c ON c.MaCaNgay=k.MaCaNgay
            WHERE c.MaCaNgay=@p0 AND (@p1 IS NULL OR k.MaKhungGio=@p1)
            """, r => (Slot: r.GetInt32(0), Time: r.GetDateTime(1), Open: r.GetBoolean(2), Shift: r.GetBoolean(3), Start: r.GetDateTime(4), Doctor: r.GetString(5)), phamVi.MaCa, phamVi.MaKhung);
        var now = s.UtcNow();
        if (slots.Count == 0 || slots.Any(x => (phamVi.MaKhung.HasValue ? x.Time : x.Start) <= now)) throw new NghiepVuException("Phạm vi không tồn tại hoặc đã bắt đầu.");
        var first = slots[0];
        if (phamVi.Mo) BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(s, first.Doctor);
        if (phamVi.MaKhung.HasValue && !first.Shift) throw new NghiepVuException("Hãy mở ca trước khi thay đổi một khung.");
        if ((phamVi.MaKhung.HasValue ? first.Open : first.Shift) == phamVi.Mo) throw new NghiepVuException("Phạm vi đã ở trạng thái yêu cầu.");
        var blocking = s.Read("""
            SELECT l.MaLichHen FROM LICHHEN l JOIN KHUNGGIO k ON k.MaKhungGio=l.MaKhungGio
            WHERE k.MaCaNgay=@p0 AND (@p1 IS NULL OR k.MaKhungGio=@p1) AND l.TrangThai IN ('XACNHAN','TIEPNHAN')
            """, r => r.GetInt32(0), phamVi.MaCa, phamVi.MaKhung);
        if (!phamVi.Mo && blocking.Count > 0) throw new NghiepVuException("Không thể đóng. Lịch bị ảnh hưởng: " + string.Join(", ", blocking.Select(x => "LH" + x)));
        if (apply)
        {
            if (phamVi.MaKhung.HasValue) s.Exec("UPDATE KHUNGGIO SET DangMo=@p0 WHERE MaKhungGio=@p1", phamVi.Mo, phamVi.MaKhung);
            s.Exec("UPDATE CATHEONGAY SET DaChinhRieng=1,DangMo=CASE WHEN @p0 IS NULL THEN @p1 ELSE DangMo END WHERE MaCaNgay=@p2", phamVi.MaKhung, phamVi.Mo, phamVi.MaCa);
            NhatKy.Ghi(s, session.TaiKhoan.Ma, "TRANGTHAICA", request, payload, "CATHEONGAY", phamVi.MaCa.ToString(), slots.Count, null);
        }
        return $"{(phamVi.Mo ? "Mở lại" : "Đóng")} {(phamVi.MaKhung.HasValue ? "khung" : "ca")} · {slots.Count} khung trong phạm vi.\nLý do: {phamVi.LyDo}";
    }, apply);
}
