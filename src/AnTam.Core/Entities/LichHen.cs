namespace AnTam;

internal sealed record AnhHuongLichHen(int MaLichHen, int MaKhungGio, string TrangThai, string LyDo)
{
    internal bool ChiemCho { get; init; }
}

public sealed record LichHen(int Ma, int BenhNhan, string NguoiKham, int Khung, string MaBacSi, string BacSi, DateTime BatDau, DateTime KetThuc, string TrangThai)
{
    public int MaLichHen => Ma;
    public int MaBenhNhan => BenhNhan;
    public int MaKhungGio => Khung;
    public IReadOnlyList<SuKienLichHen> LichSuThayDoi { get; init; } = [];
    public IReadOnlyList<LichNhac> LichSuNhac { get; init; } = [];
    public LichNhac? NhacLichHienTai => LichSuNhac.LastOrDefault(reminder => reminder.TrangThai == "CHO");

    public string TenTrangThai => TrangThai switch { "XACNHAN" => "Đã xác nhận", "TIEPNHAN" => "Đã tiếp nhận", "HUY" => "Đã hủy", _ => "Không đến" };
    internal static KetQua<DanhSachLichHen> timLichTheoPhamViVaTieuChi(Store s, PhamViTruyCap phamVi, TieuChiLichHen tieuChi) =>
        KetQua<DanhSachLichHen>.Dat(new(DocLich(s, phamVi, tieuChi)));

    private const string TruyVanLich = """
        SELECT l.MaLichHen,n.MaBenhNhan,n.HoTen,k.MaKhungGio,b.MaBacSi,b.HoTen,k.BatDau,k.KetThuc,l.TrangThai,
            c.MaCaNgay,c.DangMo,k.DangMo
        FROM LICHHEN l JOIN BENHNHAN n ON l.MaBenhNhan=n.MaBenhNhan JOIN TAIKHOAN t ON t.MaTaiKhoan=n.MaTaiKhoan
        JOIN KHUNGGIO k ON l.MaKhungGio=k.MaKhungGio JOIN CATHEONGAY c ON c.MaCaNgay=k.MaCaNgay JOIN BACSI b ON b.MaBacSi=c.MaBacSi
        """;

    private static ThongTinLichHen DocDong(Microsoft.Data.SqlClient.SqlDataReader row) =>
        new(row.GetInt32(0), row.GetInt32(1), row.GetString(2),
            new(row.GetString(4), row.GetInt32(9), row.GetInt32(3), row.GetDateTime(6), row.GetDateTime(7),
                row.GetBoolean(10), row.GetBoolean(11)), row.GetString(5), row.GetString(8));

    private static List<ThongTinLichHen> DocLich(Store s, PhamViTruyCap? phamVi, TieuChiLichHen tieuChi) =>
        s.Read(TruyVanLich + """
             WHERE (@p0 IS NULL OR @p0='NV' OR (@p0='BN' AND n.MaTaiKhoan=@p1) OR (@p0='BS' AND b.MaTaiKhoan=@p1))
            AND (@p2='' OR n.HoTen LIKE '%'+@p2+'%' OR CONVERT(nvarchar(20),l.MaLichHen)=@p2 OR t.SoDienThoai=@p2)
            AND (@p3 IS NULL OR l.MaLichHen=@p3) AND (@p4 IS NULL OR l.MaBenhNhan=@p4)
            AND (@p5 IS NULL OR b.MaBacSi=@p5) AND (@p6 IS NULL OR c.NgayLamViec>=@p6)
            AND (@p7 IS NULL OR c.NgayLamViec<=@p7) AND (@p8 IS NULL OR l.TrangThai=@p8)
            ORDER BY k.BatDau DESC,l.MaLichHen DESC
            """, DocDong,
            phamVi?.VaiTro, phamVi?.MaTaiKhoan, tieuChi.TuKhoaBenhNhan?.Trim() ?? "", tieuChi.MaLichHen, tieuChi.MaBenhNhan,
            tieuChi.MaBacSi, tieuChi.TuNgay, tieuChi.DenNgay, tieuChi.TrangThai);

    internal static bool kiemTraLichDangChiemKhungGio(Store s, int maKhungGio, int? maLichLoaiTru) =>
        layLichHenConHieuLuc(s, [maKhungGio]).Any(item => item.MaLichHen != maLichLoaiTru);

    internal static IReadOnlyList<ThongTinLichHen> layLichHenConHieuLuc(Store s, IReadOnlyList<int> maKhungGio)
    {
        var scope = maKhungGio.ToHashSet();
        if (scope.Count == 0) return [];
        return s.Read(TruyVanLich +
            " WHERE k.MaKhungGio IN (SELECT CONVERT(int,[value]) FROM OPENJSON(@p0)) AND l.TrangThai IN ('XACNHAN','TIEPNHAN')",
            DocDong, System.Text.Json.JsonSerializer.Serialize(scope));
    }

    internal static KetQua<ThongTinLichHen> layChiTietVaTrangThaiHienTai(Store s, int maLichHen, PhamViTruyCap phamVi)
    {
        var item = timLichTheoPhamViVaTieuChi(s, phamVi, new(MaLichHen: maLichHen)).LayGiaTri().LichHen.SingleOrDefault();
        return item == null ? KetQua<ThongTinLichHen>.TuChoi("Lịch hẹn không nằm trong phạm vi truy cập.") :
            KetQua<ThongTinLichHen>.Dat(item);
    }

    internal static KetQua<DanhSachLichHen> timLichTrongPhamViCongViec(Store s, int nguoiThucHien, TieuChiLichHen tieuChi) =>
        KetQua<DanhSachLichHen>.ThucHien(() =>
        {
            var scope = TaiKhoan.xacDinhPhamViTheoVaiTro(s, nguoiThucHien, "LICHHEN").LayGiaTri();
            if (scope.VaiTro != "NV") throw new NghiepVuException("Chỉ nhân viên được tra cứu theo phạm vi công việc.");
            return timLichTheoPhamViVaTieuChi(s, scope, tieuChi).LayGiaTri();
        });

    internal static KetQua<ThongTinLichHen> layLichDeKiemTraQuyen(Store s, int maLichHen, int nguoiThucHien) =>
        KetQua<ThongTinLichHen>.ThucHien(() =>
        {
            var scope = TaiKhoan.xacDinhPhamViTheoVaiTro(s, nguoiThucHien, "LICHHEN").LayGiaTri();
            return layChiTietVaTrangThaiHienTai(s, maLichHen, scope).LayGiaTri();
        });

    internal static KetQua<ThongTinLichHen> layLichVaTrangThaiHienTai(Store s, int maLichHen, int nguoiThucHien) =>
        layLichDeKiemTraQuyen(s, maLichHen, nguoiThucHien);

    internal static KetQua<TrangThaiVaGioKetThuc> layTrangThaiVaGioKetThuc(Store s, int maLichHen, int nguoiThucHien) =>
        KetQua<TrangThaiVaGioKetThuc>.ThucHien(() =>
        {
            var item = layLichDeKiemTraQuyen(s, maLichHen, nguoiThucHien).LayGiaTri();
            return new(item.TrangThai, item.KhungDat.KetThuc);
        });

    internal static ThayDoiLichDaGhi? timKetQuaYeuCauDat(Store s, int nguoiThucHien, Guid maYeuCau)
    {
        var saved = NhatKy.DocYeuCau(s, nguoiThucHien, "DAT", maYeuCau);
        return saved == null ? null : DocKetQua(s, saved.Result, saved.MaSuKien);
    }

    private static ThayDoiLichDaGhi DocKetQua(Store s, int id, int? maSuKien) =>
        new(DocLich(s, null, new(MaLichHen: id)).Single(),
            maSuKien.HasValue ? SuKienLichHen.DocTheoLich(s, id).Single(item => item.MaThayDoi == maSuKien) : null, false);

    internal static List<AnhHuongLichHen> layLichHenLienQuan(Store s, IReadOnlyList<int> maKhungGio) =>
        maKhungGio.Count == 0 ? [] : DocAnhHuong(s, null, null, null, maKhungGio);

    internal static List<AnhHuongLichHen> xacDinhLichBiAnhHuong(Store s, PhuongAnLich phuongAn) =>
        layLichHenLienQuan(s, phuongAn.MaKhungBiTacDong);

    internal static List<ThongTinLichHen> layLichDangChiemTrongPhamVi(Store s, PhamViCa phamVi)
    {
        var slots = s.Read("""
            SELECT MaKhungGio FROM KHUNGGIO WHERE MaCaNgay=@p0 AND (@p1 IS NULL OR MaKhungGio=@p1)
            """, row => row.GetInt32(0), phamVi.MaCa, phamVi.MaKhung);
        return layLichHenConHieuLuc(s, slots).ToList();
    }

    internal static List<AnhHuongLichHen> xacDinhLichBiAnhHuongBoiBacSi(Store s, string doctor, DateTime now) =>
        DocAnhHuong(s, doctor, null, now);

    internal static List<AnhHuongLichHen> xacDinhLichBiAnhHuongBoiChuyenKhoa(Store s, string khoa, DateTime now) =>
        DocAnhHuong(s, null, khoa, now);

    private static List<AnhHuongLichHen> DocAnhHuong(Store s, string? doctor, string? khoa, DateTime? now,
        IReadOnlyList<int>? maKhungGio = null) =>
        s.Read("""
            WITH PhamVi AS (
                SELECT k.MaKhungGio,k.KetThuc FROM KHUNGGIO k
                JOIN CATHEONGAY c ON c.MaCaNgay=k.MaCaNgay JOIN BACSI b ON b.MaBacSi=c.MaBacSi
                WHERE (@p0 IS NULL OR b.MaBacSi=@p0) AND (@p1 IS NULL OR b.MaChuyenKhoa=@p1)
                  AND (@p3 IS NULL OR k.MaKhungGio IN (SELECT CONVERT(int,[value]) FROM OPENJSON(@p3)))
            ), AnhHuong AS (
                SELECT l.MaLichHen,k.MaKhungGio,l.TrangThai,CASE WHEN l.TrangThai IN ('XACNHAN','TIEPNHAN')
                    AND (@p2 IS NULL OR k.KetThuc>@p2) THEN 1 ELSE 0 END ChiemCho,0 LichSu
                FROM LICHHEN l JOIN PhamVi k ON l.MaKhungGio=k.MaKhungGio
                UNION ALL
                SELECT e.MaLichHen,k.MaKhungGio,l.TrangThai,0,1 FROM SUKIENLICHHEN e JOIN LICHHEN l ON l.MaLichHen=e.MaLichHen
                JOIN PhamVi k ON k.MaKhungGio=e.MaKhungGioTruoc OR k.MaKhungGio=e.MaKhungGioSau
            )
            SELECT MaLichHen,MaKhungGio,TrangThai,MAX(ChiemCho),MAX(LichSu)
            FROM AnhHuong GROUP BY MaLichHen,MaKhungGio,TrangThai ORDER BY MaLichHen,MaKhungGio
            """, row =>
        {
            bool occupied = row.GetInt32(3) == 1;
            string reason = occupied ? "Đang chiếm khung" : row.GetInt32(4) == 1 ? "Tham chiếu lịch sử" : "Tham chiếu khung hiện tại";
            return new AnhHuongLichHen(row.GetInt32(0), row.GetInt32(1), row.GetString(2), reason) { ChiemCho = occupied };
        }, doctor, khoa, now, maKhungGio == null ? null : System.Text.Json.JsonSerializer.Serialize(maKhungGio));
    internal static bool kiemTraGiaoNhau(Store s, BenhNhan benhNhan, KhungGio khungGio, int? maLichLoaiTru) =>
        s.Count("""
            SELECT COUNT(*) FROM LICHHEN l JOIN KHUNGGIO a ON a.MaKhungGio=l.MaKhungGio
            WHERE l.MaBenhNhan=@p0 AND l.TrangThai IN ('XACNHAN','TIEPNHAN') AND (@p2 IS NULL OR l.MaLichHen<>@p2)
            AND a.BatDau<@p3 AND a.KetThuc>@p1
            """, benhNhan.Ma, khungGio.BatDau, maLichLoaiTru, khungGio.KetThuc) > 0;

    internal static KetQua<ThayDoiLichDaGhi> datLichVaChiemChoNeuConHopLe(Store s, int maBenhNhan, int maKhungGio,
        int nguoiThucHien, Guid maYeuCau) => KetQua<ThayDoiLichDaGhi>.ThucHien(() =>
    {
        var scope = TaiKhoan.xacDinhPhamViTheoVaiTro(s, nguoiThucHien, "LICHHEN").LayGiaTri();
        var patient = AnTam.BenhNhan.DocTheoMa(s, maBenhNhan);
        if (patient == null || (scope.VaiTro != "NV" && (scope.VaiTro != "BN" || patient.MaTaiKhoan != nguoiThucHien)))
            throw new NghiepVuException("Hồ sơ bệnh nhân ngoài phạm vi.");
        string payload = $"{maBenhNhan}/{maKhungGio}";
        if (NhatKy.Tim(s, nguoiThucHien, "DAT", maYeuCau, payload).HasValue)
            return timKetQuaYeuCauDat(s, nguoiThucHien, maYeuCau)!;
        DieuKhienDieuKienDat.kiemTraDieuKienDat(s, patient, maKhungGio, null);
        int id = s.Count("INSERT LICHHEN OUTPUT INSERTED.MaLichHen VALUES(@p0,@p1,N'XACNHAN')", maBenhNhan, maKhungGio);
        var suKien = SuKienLichHen.ghiNhan(s, id,
            new(nguoiThucHien, "DAT", s.UtcNow(), null, "XACNHAN", null, maKhungGio, null, maYeuCau)).LayGiaTri();
        var changed = new ThayDoiLichDaGhi(DocLich(s, scope, new(MaLichHen: id)).Single(), suKien, true);
        ThongBao.taoXacNhanVaLapNhacTheoBR10(s, changed).LayGiaTri();
        NhatKy.Ghi(s, nguoiThucHien, "DAT", maYeuCau, payload, "LICHHEN", id.ToString(), id, suKien.MaThayDoi);
        return changed;
    });

    internal static KetQua<ThayDoiLichDaGhi> doiLichChuyenChoVaGhiLichSuNeuHopLe(Store s, int maLichHen, int maKhungGioMoi,
        string? lyDo, int nguoiThucHien, Guid maYeuCau) =>
        KetQua<ThayDoiLichDaGhi>.ThucHien(() => DoiHoacHuy(s, maLichHen, nguoiThucHien, "DOI", maKhungGioMoi, lyDo, maYeuCau));

    internal static KetQua<ThayDoiLichDaGhi> huyNeuDuQuyenVaBR06(Store s, int maLichHen, string? lyDo,
        int nguoiThucHien, Guid maYeuCau) =>
        KetQua<ThayDoiLichDaGhi>.ThucHien(() => DoiHoacHuy(s, maLichHen, nguoiThucHien, "HUY", null, lyDo, maYeuCau));

    internal static KetQua<ThayDoiLichDaGhi> tiepNhanNeuVanDuDieuKien(Store s, int maLichHen, int maBenhNhanDoiChieu,
        int nguoiThucHien, DateTime hienTai) => KetQua<ThayDoiLichDaGhi>.ThucHien(() =>
    {
        KiemTraQuyenTiepNhan(s, nguoiThucHien);
        var appt = layLichVaTrangThaiHienTai(s, maLichHen, nguoiThucHien).LayGiaTri();
        if (appt.MaBenhNhan != maBenhNhanDoiChieu) throw new NghiepVuException("Kiểm tra lại hồ sơ người khám.");
        if (appt.TrangThai == "TIEPNHAN") return new(appt, null, false);
        KiemTraDaXacNhan(appt.TrangThai);
        if (GioKham.DiaPhuong(hienTai).Date != GioKham.DiaPhuong(appt.KhungDat.BatDau).Date || hienTai >= appt.KhungDat.KetThuc)
            throw new NghiepVuException("Chỉ tiếp nhận trong ngày khám và trước giờ kết thúc.");
        return GhiThayDoi(s, appt, nguoiThucHien, "TIEPNHAN", appt.KhungDat.MaKhungGio, null, hienTai, null);
    });

    internal static KetQua<ThayDoiLichDaGhi> ghiKhongDenNeuVanDuDieuKien(Store s, int maLichHen, int nguoiThucHien, DateTime hienTai) =>
        KetQua<ThayDoiLichDaGhi>.ThucHien(() =>
        {
            KiemTraQuyenTiepNhan(s, nguoiThucHien);
            var status = layTrangThaiVaGioKetThuc(s, maLichHen, nguoiThucHien).LayGiaTri();
            var appt = layLichDeKiemTraQuyen(s, maLichHen, nguoiThucHien).LayGiaTri();
            if (status.TrangThai == "KHONGDEN") return new(appt, null, false);
            KiemTraDaXacNhan(status.TrangThai);
            if (hienTai < status.KetThuc) throw new NghiepVuException("Chưa đến giờ kết thúc lịch khám.");
            return GhiThayDoi(s, appt, nguoiThucHien, "KHONGDEN", appt.KhungDat.MaKhungGio, null, hienTai, null);
        });

    private static void KiemTraQuyenTiepNhan(Store s, int actor)
    {
        if (TaiKhoan.xacDinhPhamViTheoVaiTro(s, actor, "LICHHEN").LayGiaTri().VaiTro != "NV")
            throw new NghiepVuException("Chỉ nhân viên được tiếp nhận hoặc ghi không đến.");
    }

    private static void KiemTraDaXacNhan(string trangThai)
    {
        if (trangThai != "XACNHAN") throw new NghiepVuException("Lịch hiện tại không còn ở trạng thái Đã xác nhận.");
    }

    private static ThayDoiLichDaGhi DoiHoacHuy(Store s, int id, int actor, string op, int? slot, string? reason, Guid request)
    {
        var scope = TaiKhoan.xacDinhPhamViTheoVaiTro(s, actor, "LICHHEN").LayGiaTri();
        if (scope.VaiTro is not ("BN" or "NV")) throw new NghiepVuException("Tài khoản không có quyền đổi hoặc hủy lịch.");
        var appt = layLichDeKiemTraQuyen(s, id, actor).LayGiaTri();
        string payload = $"{id}/{appt.MaBenhNhan}/{slot}/{reason?.Trim()}";
        if (NhatKy.Tim(s, actor, op, request, payload).HasValue)
            return DocKetQua(s, id, NhatKy.DocYeuCau(s, actor, op, request)?.MaSuKien);
        if (op == "HUY" && appt.TrangThai == "HUY") return new(appt, null, false);
        KiemTraDaXacNhan(appt.TrangThai);
        var now = s.UtcNow();
        if (scope.VaiTro == "BN" ? appt.KhungDat.BatDau < now.AddHours(2) :
            appt.KhungDat.BatDau <= now || string.IsNullOrWhiteSpace(reason))
            throw new NghiepVuException("Kiểm tra hạn đổi/hủy và lý do hỗ trợ của nhân viên.");
        if (slot == appt.KhungDat.MaKhungGio)
        {
            NhatKy.Ghi(s, actor, op, request, payload, "LICHHEN", id.ToString(), id, null);
            return new(appt, null, false);
        }
        if (slot is int nextSlot)
        {
            var patient = AnTam.BenhNhan.DocTheoMa(s, appt.MaBenhNhan)!;
            DieuKhienDieuKienDat.kiemTraDieuKienDat(s, patient, nextSlot, id);
        }
        var changed = GhiThayDoi(s, appt, actor, op, slot ?? appt.KhungDat.MaKhungGio, reason, now, request);
        NhatKy.Ghi(s, actor, op, request, payload, "LICHHEN", id.ToString(), id, changed.ThayDoi!.MaThayDoi);
        return changed;
    }

    private static ThayDoiLichDaGhi GhiThayDoi(Store s, ThongTinLichHen appt, int actor, string op, int target,
        string? reason, DateTime now, Guid? request)
    {
        int id = appt.MaLichHen;
        string next = op == "DOI" ? "XACNHAN" : op;
        s.Exec("UPDATE LICHHEN SET MaKhungGio=@p0,TrangThai=@p1 WHERE MaLichHen=@p2", target, next, id);
        var ev = SuKienLichHen.ghiNhan(s, id, new(actor, op, now, appt.TrangThai, next, appt.KhungDat.MaKhungGio,
            op == "HUY" ? null : target, reason, request)).LayGiaTri();
        var changed = new ThayDoiLichDaGhi(DocLich(s, null, new(MaLichHen: id)).Single(), ev, true);
        if (op == "DOI") ThongBao.taoThongBaoDoiVaCapNhatNhac(s, changed).LayGiaTri();
        else if (op == "HUY") ThongBao.taoThongBaoHuyVaBoNhacChuaGui(s, changed).LayGiaTri();
        else LichNhac.NgungTheoLich(s, id);
        return changed;
    }
}
