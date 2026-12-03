namespace AnTam;

public sealed record LichHen(int Ma, int BenhNhan, string NguoiKham, int Khung, string MaBacSi, string BacSi, DateTime BatDau, DateTime KetThuc, string TrangThai)
{
    public string TenTrangThai => TrangThai switch { "XACNHAN" => "Đã xác nhận", "TIEPNHAN" => "Đã tiếp nhận", "HUY" => "Đã hủy", _ => "Không đến" };
    internal static List<LichHen> timLichTheoPhamViVaTieuChi(Store s, TaiKhoan user, string search, int? id = null) =>
        s.Read("""
            SELECT l.MaLichHen,n.MaBenhNhan,n.HoTen,k.MaKhungGio,b.MaBacSi,b.HoTen,k.BatDau,k.KetThuc,l.TrangThai
            FROM LICHHEN l JOIN BENHNHAN n ON l.MaBenhNhan=n.MaBenhNhan JOIN TAIKHOAN t ON t.MaTaiKhoan=n.MaTaiKhoan
            JOIN KHUNGGIO k ON l.MaKhungGio=k.MaKhungGio JOIN CATHEONGAY c ON c.MaCaNgay=k.MaCaNgay JOIN BACSI b ON b.MaBacSi=c.MaBacSi
            WHERE (@p0='NV' OR (@p0='BN' AND n.MaTaiKhoan=@p1) OR (@p0='BS' AND b.MaTaiKhoan=@p1))
            AND (@p2='' OR n.HoTen LIKE '%'+@p2+'%' OR CONVERT(nvarchar(20),l.MaLichHen)=@p2 OR t.SoDienThoai=@p2)
            AND (@p3 IS NULL OR l.MaLichHen=@p3) ORDER BY k.BatDau DESC,l.MaLichHen DESC
            """, r => new LichHen(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetInt32(3), r.GetString(4), r.GetString(5), r.GetDateTime(6), r.GetDateTime(7), r.GetString(8)),
            user.VaiTro, user.Ma, search.Trim(), id);

    internal static bool kiemTraLichDangChiemKhungGio(Store s, int slot, int? skip) =>
        s.Count("SELECT COUNT(*) FROM LICHHEN WHERE MaKhungGio=@p0 AND TrangThai IN ('XACNHAN','TIEPNHAN') AND (@p1 IS NULL OR MaLichHen<>@p1)", slot, skip) > 0;
    internal static bool kiemTraGiaoNhau(Store s, int patient, int slot, int? skip) =>
        s.Count("""
            SELECT COUNT(*) FROM LICHHEN l JOIN KHUNGGIO a ON a.MaKhungGio=l.MaKhungGio JOIN KHUNGGIO b ON b.MaKhungGio=@p1
            WHERE l.MaBenhNhan=@p0 AND l.TrangThai IN ('XACNHAN','TIEPNHAN') AND (@p2 IS NULL OR l.MaLichHen<>@p2)
            AND a.BatDau<b.KetThuc AND a.KetThuc>b.BatDau
            """, patient, slot, skip) > 0;

    internal static int datLichVaChiemChoNeuConHopLe(Store s, TaiKhoan actor, int patient, int slot, Guid request)
    {
        if (s.Count("SELECT COUNT(*) FROM BENHNHAN WHERE MaBenhNhan=@p0 AND (@p1='NV' OR MaTaiKhoan=@p2)", patient, actor.VaiTro, actor.Ma) != 1)
            throw new NghiepVuException("Hồ sơ bệnh nhân ngoài phạm vi.");
        string payload = $"{patient}/{slot}";
        var saved = NhatKy.Tim(s, actor.Ma, "DAT", request, payload);
        if (saved.HasValue) return saved.Value;
        DieuKhienDieuKienDat.kiemTraDieuKienDat(s, patient, slot, null);
        int id = s.Count("INSERT LICHHEN OUTPUT INSERTED.MaLichHen VALUES(@p0,@p1,N'XACNHAN')", patient, slot);
        var ev = SuKienLichHen.Ghi(s, id, actor.Ma, "DAT", null, "XACNHAN", null, slot, null);
        ThongBao.taoXacNhanVaLapNhacTheoBR10(s, id, ev, slot);
        NhatKy.Ghi(s, actor.Ma, "DAT", request, payload, "LICHHEN", id.ToString(), id, ev);
        return id;
    }
}

internal static class SuKienLichHen
{
    internal static int Ghi(Store s, int id, int actor, string op, string? before, string after, int? oldSlot, int? newSlot, string? reason) =>
        s.Count("INSERT SUKIENLICHHEN OUTPUT INSERTED.MaSuKien VALUES(@p0,@p1,@p2,SYSUTCDATETIME(),@p3,@p4,@p5,@p6,@p7)", id, actor, op, before, after, oldSlot, newSlot, reason);
}

public sealed record ThongBao(int Ma, int Lich, string NoiDung, DateTime Tao)
{
    internal static void taoXacNhanVaLapNhacTheoBR10(Store s, int id, int ev, int slot) => CapNhat(s, id, ev, "DAT", slot);
    internal static void CapNhat(Store s, int id, int ev, string op, int? slot)
    {
        s.Exec("""
            UPDATE n SET TrangThaiNhac='DA_NGUNG' FROM LICHNHAC n JOIN SUKIENLICHHEN e ON e.MaSuKien=n.MaSuKien
            WHERE e.MaLichHen=@p0 AND n.TrangThaiNhac='CHO'
            """, id);
        if (op is not ("DAT" or "DOI" or "HUY")) return;
        var action = op switch { "DAT" => "Đã xác nhận", "DOI" => "Đã đổi giờ", _ => "Đã hủy" };
        var time = s.Read("SELECT BatDau FROM KHUNGGIO WHERE MaKhungGio=@p0", r => r.GetDateTime(0), slot).SingleOrDefault();
        var detail = slot.HasValue ? $" · {GioKham.DiaPhuong(time):HH:mm dd/MM/yyyy}" : "";
        s.Exec("INSERT THONGBAO VALUES(@p0,@p1,@p2,SYSUTCDATETIME())", ev, op == "DAT" ? "XACNHAN" : op, $"{action} lịch LH{id}{detail}.");
        if (slot.HasValue) LichNhac.lapNeuConDuThoiGian(s, ev, slot.Value);
    }
}
internal static class LichNhac
{
    internal static void lapNeuConDuThoiGian(Store s, int ev, int slot) => s.Exec("""
            INSERT LICHNHAC SELECT @p0, DATEADD(hour,-1,BatDau),'CHO' FROM KHUNGGIO
            WHERE MaKhungGio=@p1 AND DATEADD(hour,-1,BatDau)>=SYSUTCDATETIME()
            """, ev, slot);
}
public sealed partial class PhongKham
{
    public int DatLich(PhienDangNhap session, int patient, int slot, Guid request) => db.Run(s =>
    {
        session.KiemTra(s, "BN", "NV");
        return LichHen.datLichVaChiemChoNeuConHopLe(s, session.TaiKhoan, patient, slot, request);
    }, true);
    public List<LichHen> LichHenCuaToi(PhienDangNhap session, string search = "", int? id = null) => db.Run(s =>
    {
        session.KiemTra(s, "BN", "NV", "BS");
        return LichHen.timLichTheoPhamViVaTieuChi(s, session.TaiKhoan, search, id);
    });
    public int XuLyLich(PhienDangNhap session, int id, string op, int? slot, string? reason, Guid request, int patient) => db.Run(s =>
    {
        bool reception = op is "TIEPNHAN" or "KHONGDEN";
        if (!reception && op is not ("DOI" or "HUY")) throw new NghiepVuException("Thao tác chưa hợp lệ.");
        session.KiemTra(s, reception ? ["NV"] : ["NV", "BN"]);
        var actor = session.TaiKhoan;
        var appt = LichHen.timLichTheoPhamViVaTieuChi(s, actor, "", id).SingleOrDefault();
        if (appt == null || appt.BenhNhan != patient) throw new NghiepVuException("Kiểm tra lại hồ sơ người khám.");
        string payload = $"{id}/{patient}/{slot}/{reason?.Trim()}";
        if (NhatKy.Tim(s, actor.Ma, op, request, payload) is int saved) return saved;
        string next = op == "DOI" ? "XACNHAN" : op;
        if (appt.TrangThai == next && op != "DOI") return id;
        if (appt.TrangThai != "XACNHAN") throw new NghiepVuException("Lịch hiện tại không còn ở trạng thái Đã xác nhận.");
        var now = s.UtcNow();
        if (reception)
        {
            if (op == "TIEPNHAN" && (GioKham.DiaPhuong(now).Date != GioKham.DiaPhuong(appt.BatDau).Date || now >= appt.KetThuc))
                throw new NghiepVuException("Chỉ tiếp nhận trong ngày khám và trước giờ kết thúc.");
            if (op == "KHONGDEN" && now < appt.KetThuc) throw new NghiepVuException("Chưa đến giờ kết thúc lịch khám.");
        }
        else
        {
            if (actor.VaiTro == "BN" ? appt.BatDau < now.AddHours(2) : appt.BatDau <= now || string.IsNullOrWhiteSpace(reason))
                throw new NghiepVuException("Kiểm tra hạn đổi/hủy và lý do hỗ trợ của nhân viên.");
            if (op == "DOI")
            {
                if (slot == null) throw new NghiepVuException("Chọn giờ khám mới.");
                if (slot == appt.Khung)
                {
                    NhatKy.Ghi(s, actor.Ma, op, request, payload, "LICHHEN", id.ToString(), id, null);
                    return id;
                }
                DieuKhienDieuKienDat.kiemTraDieuKienDat(s, patient, slot.Value, id);
            }
        }
        int target = op == "DOI" ? slot!.Value : appt.Khung;
        s.Exec("UPDATE LICHHEN SET MaKhungGio=@p0,TrangThai=@p1 WHERE MaLichHen=@p2", target, next, id);
        int ev = SuKienLichHen.Ghi(s, id, actor.Ma, op, appt.TrangThai, next, appt.Khung, op == "HUY" ? null : target, reason);
        ThongBao.CapNhat(s, id, ev, op, op == "DOI" ? slot : null);
        NhatKy.Ghi(s, actor.Ma, op, request, payload, "LICHHEN", id.ToString(), id, ev);
        return id;
    }, true);
    public int XuLyNhacDenHan() => db.Run(s => s.Exec("""
        INSERT THONGBAO(MaSuKien,LoaiThongBao,NoiDung,ThoiDiemTao)
        SELECT n.MaSuKien,'NHAC',CONCAT(N'Nhắc khám LH',l.MaLichHen,N' lúc ',CONVERT(char(5),DATEADD(hour,7,k.BatDau),108)),SYSUTCDATETIME()
        FROM LICHNHAC n JOIN SUKIENLICHHEN e ON e.MaSuKien=n.MaSuKien JOIN LICHHEN l ON l.MaLichHen=e.MaLichHen
        JOIN KHUNGGIO k ON k.MaKhungGio=l.MaKhungGio WHERE n.TrangThaiNhac='CHO' AND n.ThoiDiemNhac<=SYSUTCDATETIME()
        AND l.TrangThai='XACNHAN' AND k.BatDau>SYSUTCDATETIME() AND e.MaKhungGioSau=k.MaKhungGio
        AND NOT EXISTS(SELECT 1 FROM SUKIENLICHHEN later WHERE later.MaLichHen=l.MaLichHen AND later.MaSuKien>e.MaSuKien AND later.LoaiSuKien IN ('DAT','DOI'));
        UPDATE n SET TrangThaiNhac=CASE WHEN t.MaThongBao IS NULL THEN 'DA_NGUNG' ELSE 'DA_TAO' END
        FROM LICHNHAC n LEFT JOIN THONGBAO t ON t.MaSuKien=n.MaSuKien AND t.LoaiThongBao='NHAC'
        WHERE n.TrangThaiNhac='CHO' AND n.ThoiDiemNhac<=SYSUTCDATETIME();
        """), true);
    public List<ThongBao> HopThu(PhienDangNhap session, DateOnly? from = null, DateOnly? to = null) => db.Run(s =>
    {
        session.KiemTra(s, "BN");
        return s.Read("""
            SELECT t.MaThongBao,l.MaLichHen,t.NoiDung,t.ThoiDiemTao FROM THONGBAO t JOIN SUKIENLICHHEN e ON e.MaSuKien=t.MaSuKien
            JOIN LICHHEN l ON l.MaLichHen=e.MaLichHen JOIN BENHNHAN b ON b.MaBenhNhan=l.MaBenhNhan
            WHERE b.MaTaiKhoan=@p0 AND (@p1 IS NULL OR t.ThoiDiemTao>=@p1) AND (@p2 IS NULL OR t.ThoiDiemTao<@p2)
            ORDER BY t.ThoiDiemTao DESC,t.MaThongBao DESC
            """, r => new ThongBao(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetDateTime(3)), session.TaiKhoan.Ma,
            from.HasValue ? GioKham.Utc(from.Value, TimeOnly.MinValue) : null, to.HasValue ? GioKham.Utc(to.Value.AddDays(1), TimeOnly.MinValue) : null);
    });
}
