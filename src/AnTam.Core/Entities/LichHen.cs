namespace AnTam;

internal sealed record AnhHuongLichHen(int MaLichHen, bool ChiemCho, bool ThamChieuLichSu);

public sealed record LichHen(int Ma, int BenhNhan, string NguoiKham, int Khung, string MaBacSi, string BacSi, DateTime BatDau, DateTime KetThuc, string TrangThai)
{
    public int MaLichHen => Ma;
    public int MaBenhNhan => BenhNhan;
    public int MaKhungGio => Khung;
    public IReadOnlyList<SuKienLichHen> LichSuThayDoi { get; init; } = [];
    public IReadOnlyList<LichNhac> LichSuNhac { get; init; } = [];
    public LichNhac? NhacLichHienTai => LichSuNhac.LastOrDefault(reminder => reminder.TrangThai == "CHO");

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
        layLichHenConHieuLuc(s, slot).Any(id => id != skip);

    internal static List<int> layLichHenConHieuLuc(Store s, int slot) =>
        s.Read("SELECT MaLichHen FROM LICHHEN WHERE MaKhungGio=@p0 AND TrangThai IN ('XACNHAN','TIEPNHAN')",
            row => row.GetInt32(0), slot);

    internal static LichHen? layChiTietVaTrangThaiHienTai(Store s, TaiKhoan actor, int id)
    {
        var item = layLichDeKiemTraQuyen(s, actor, id);
        return item == null ? null : item with
        {
            LichSuThayDoi = SuKienLichHen.DocTheoLich(s, id),
            LichSuNhac = LichNhac.DocTheoLich(s, id)
        };
    }

    internal static List<LichHen> timLichTrongPhamViCongViec(Store s, TaiKhoan actor, string term)
    {
        if (actor.VaiTro != "NV") throw new NghiepVuException("Chỉ nhân viên được tra cứu theo phạm vi công việc.");
        return timLichTheoPhamViVaTieuChi(s, actor, term);
    }

    internal static LichHen? layLichDeKiemTraQuyen(Store s, TaiKhoan actor, int id) =>
        timLichTheoPhamViVaTieuChi(s, actor, "", id).SingleOrDefault();

    internal static LichHen? layLichVaTrangThaiHienTai(Store s, TaiKhoan actor, int id) =>
        layLichDeKiemTraQuyen(s, actor, id);

    internal static LichHen? layTrangThaiVaGioKetThuc(Store s, TaiKhoan actor, int id) =>
        layLichVaTrangThaiHienTai(s, actor, id);

    internal static int? timKetQuaYeuCauDat(Store s, int actor, Guid request, string payload) =>
        NhatKy.Tim(s, actor, "DAT", request, payload);

    internal static List<AnhHuongLichHen> layLichHenLienQuan(Store s, int shift) =>
        DocAnhHuong(s, shift, null, null, null, null);

    internal static List<AnhHuongLichHen> xacDinhLichBiAnhHuong(Store s, int shift) =>
        layLichHenLienQuan(s, shift);

    internal static List<int> layLichDangChiemTrongPhamVi(Store s, PhamViCa scope) =>
        DocAnhHuong(s, scope.MaCa, scope.MaKhung, null, null, null)
            .Where(row => row.ChiemCho).Select(row => row.MaLichHen).ToList();

    internal static List<AnhHuongLichHen> xacDinhLichBiAnhHuongBoiBacSi(Store s, string doctor, DateTime now) =>
        DocAnhHuong(s, null, null, doctor, null, now);

    internal static List<AnhHuongLichHen> xacDinhLichBiAnhHuongBoiChuyenKhoa(Store s, string khoa, DateTime now) =>
        DocAnhHuong(s, null, null, null, khoa, now);

    private static List<AnhHuongLichHen> DocAnhHuong(Store s, int? shift, int? slot, string? doctor, string? khoa, DateTime? now) =>
        s.Read("""
            WITH PhamVi AS (
                SELECT k.MaKhungGio,k.KetThuc FROM KHUNGGIO k
                JOIN CATHEONGAY c ON c.MaCaNgay=k.MaCaNgay JOIN BACSI b ON b.MaBacSi=c.MaBacSi
                WHERE (@p0 IS NULL OR c.MaCaNgay=@p0) AND (@p1 IS NULL OR k.MaKhungGio=@p1)
                  AND (@p2 IS NULL OR b.MaBacSi=@p2) AND (@p3 IS NULL OR b.MaChuyenKhoa=@p3)
            ), AnhHuong AS (
                SELECT l.MaLichHen,CASE WHEN l.TrangThai IN ('XACNHAN','TIEPNHAN')
                    AND (@p4 IS NULL OR k.KetThuc>@p4) THEN 1 ELSE 0 END ChiemCho,0 LichSu
                FROM LICHHEN l JOIN PhamVi k ON l.MaKhungGio=k.MaKhungGio
                UNION ALL
                SELECT e.MaLichHen,0,1 FROM SUKIENLICHHEN e
                JOIN PhamVi k ON k.MaKhungGio=e.MaKhungGioTruoc OR k.MaKhungGio=e.MaKhungGioSau
            )
            SELECT MaLichHen,MAX(ChiemCho),MAX(LichSu) FROM AnhHuong GROUP BY MaLichHen ORDER BY MaLichHen
            """, row => new AnhHuongLichHen(row.GetInt32(0), row.GetInt32(1) == 1, row.GetInt32(2) == 1),
            shift, slot, doctor, khoa, now);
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
        var saved = timKetQuaYeuCauDat(s, actor.Ma, request, payload);
        if (saved.HasValue) return saved.Value;
        DieuKhienDieuKienDat.kiemTraDieuKienDat(s, patient, slot, null);
        int id = s.Count("INSERT LICHHEN OUTPUT INSERTED.MaLichHen VALUES(@p0,@p1,N'XACNHAN')", patient, slot);
        var ev = SuKienLichHen.ghiNhan(s, id, actor.Ma, "DAT", null, "XACNHAN", null, slot, null);
        ThongBao.taoXacNhanVaLapNhacTheoBR10(s, id, ev, slot);
        NhatKy.Ghi(s, actor.Ma, "DAT", request, payload, "LICHHEN", id.ToString(), id, ev);
        return id;
    }

    internal static int doiLichChuyenChoVaGhiLichSuNeuHopLe(Store s, TaiKhoan actor, int id, int? slot, string? reason, Guid request, int patient) =>
        ThayDoi(s, actor, id, "DOI", slot, reason, request, patient);

    internal static int huyNeuDuQuyenVaBR06(Store s, TaiKhoan actor, int id, string? reason, Guid request, int patient) =>
        ThayDoi(s, actor, id, "HUY", null, reason, request, patient);

    internal static int tiepNhanNeuVanDuDieuKien(Store s, TaiKhoan actor, int id, Guid request, int patient) =>
        ThayDoi(s, actor, id, "TIEPNHAN", null, null, request, patient);

    internal static int ghiKhongDenNeuVanDuDieuKien(Store s, TaiKhoan actor, int id, Guid request, int patient) =>
        ThayDoi(s, actor, id, "KHONGDEN", null, null, request, patient);

    private static int ThayDoi(Store s, TaiKhoan actor, int id, string op, int? slot, string? reason, Guid request, int patient)
    {
        bool reception = op is "TIEPNHAN" or "KHONGDEN";
        var appt = op switch
        {
            "TIEPNHAN" => layLichVaTrangThaiHienTai(s, actor, id),
            "KHONGDEN" => layTrangThaiVaGioKetThuc(s, actor, id),
            _ => layLichDeKiemTraQuyen(s, actor, id)
        };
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
        int ev = SuKienLichHen.ghiNhan(s, id, actor.Ma, op, appt.TrangThai, next, appt.Khung, op == "HUY" ? null : target, reason);
        if (op == "DOI") ThongBao.taoThongBaoDoiVaCapNhatNhac(s, id, ev, slot!.Value);
        else if (op == "HUY") ThongBao.taoThongBaoHuyVaBoNhacChuaGui(s, id, ev);
        else LichNhac.ngungNeuDangCho(s, id);
        NhatKy.Ghi(s, actor.Ma, op, request, payload, "LICHHEN", id.ToString(), id, ev);
        return id;
    }
}
