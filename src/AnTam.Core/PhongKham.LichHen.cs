namespace AnTam;

public sealed partial class PhongKham
{
    public int DatLich(PhienDangNhap session, int patient, int slot, Guid request) => db.Run(s =>
    {
        session.KiemTra(s, "BN", "NV");
        return LichHen.datLichVaChiemChoNeuConHopLe(s, patient, slot, session.MaTaiKhoan, request).LayGiaTri().LichHen.MaLichHen;
    }, true);
    public List<LichHen> LichHenCuaToi(PhienDangNhap session, string search = "", int? id = null) => db.Run(s =>
    {
        session.KiemTra(s, "BN", "NV", "BS");
        if (id is int appointment && search.Length == 0)
        {
            var item = LichHen.layChiTietVaTrangThaiHienTai(s, appointment, session.PhamVi);
            return !item.ThanhCong ? [] :
            [
                item.LayGiaTri().SangLichHen() with
                {
                    LichSuThayDoi = SuKienLichHen.DocTheoLich(s, appointment),
                    LichSuNhac = LichNhac.DocTheoLich(s, appointment)
                }
            ];
        }
        var criteria = new TieuChiLichHen(MaLichHen: id, TuKhoaBenhNhan: search);
        if (session.VaiTro == "NV" && id == null)
            return LichHen.timLichTrongPhamViCongViec(s, session.MaTaiKhoan, criteria).LayGiaTri().LichHen.Select(item => item.SangLichHen()).ToList();
        return LichHen.timLichTheoPhamViVaTieuChi(s, session.PhamVi, criteria).LayGiaTri().LichHen.Select(item => item.SangLichHen()).ToList();
    });
    public int XuLyLich(PhienDangNhap session, int id, string op, int? slot, string? reason, Guid request, int patient) => db.Run(s =>
    {
        bool reception = op is "TIEPNHAN" or "KHONGDEN";
        if (!reception && op is not ("DOI" or "HUY")) throw new NghiepVuException("Thao tác chưa hợp lệ.");
        session.KiemTra(s, reception ? ["NV"] : ["NV", "BN"]);
        int actor = session.MaTaiKhoan;
        var current = LichHen.layLichDeKiemTraQuyen(s, id, actor);
        if (!current.ThanhCong || current.LayGiaTri().MaBenhNhan != patient)
            throw new NghiepVuException("Kiểm tra lại hồ sơ người khám.");
        if (reception) return XuLyTiepNhan(s, actor, id, op, request, patient);
        var changed = op == "DOI" ?
            LichHen.doiLichChuyenChoVaGhiLichSuNeuHopLe(s, id, slot ?? throw new NghiepVuException("Chọn giờ khám mới."), reason, actor, request) :
            LichHen.huyNeuDuQuyenVaBR06(s, id, reason, actor, request);
        return changed.LayGiaTri().LichHen.MaLichHen;
    }, true);

    private static int XuLyTiepNhan(Store s, int actor, int id, string op, Guid request, int patient)
    {
        string payload = $"{id}/{patient}//";
        if (NhatKy.Tim(s, actor, op, request, payload) is int saved) return saved;
        var now = s.UtcNow();
        var result = (op == "TIEPNHAN" ?
            LichHen.tiepNhanNeuVanDuDieuKien(s, id, patient, actor, now) :
            LichHen.ghiKhongDenNeuVanDuDieuKien(s, id, actor, now)).LayGiaTri();
        if (result.ThayDoi is { } change)
        {
            NhatKy.Ghi(s, actor, op, request, payload, "LICHHEN", id.ToString(), id, change.MaThayDoi);
        }
        return id;
    }
    public int XuLyNhacDenHan() => db.Run(ThongBao.TaoNhacDenHan, true);

    public List<ThongBao> HopThu(PhienDangNhap session, DateOnly? from = null, DateOnly? to = null) => db.Run(s =>
    {
        session.KiemTra(s, "BN");
        return ThongBao.layThongBaoTheoChuSoHuuVaThoiGian(s, session.MaTaiKhoan, from, to)
            .LayGiaTri().ThongBao.Select(item => item.SangThongBao()).ToList();
    });

    public ThongBao DocThongBao(PhienDangNhap session, int id) => db.Run(s =>
    {
        session.KiemTra(s, "BN");
        return ThongBao.layNoiDungVaThoiDiemTao(s, id, session.MaTaiKhoan).LayGiaTri().SangThongBao();
    });
}
