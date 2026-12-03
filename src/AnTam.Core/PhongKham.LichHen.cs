namespace AnTam;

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
        if (id is int appointment && search.Length == 0)
        {
            var item = LichHen.layChiTietVaTrangThaiHienTai(s, session.TaiKhoan, appointment);
            return item == null ? [] : [item];
        }
        if (session.VaiTro == "NV" && id == null)
            return LichHen.timLichTrongPhamViCongViec(s, session.TaiKhoan, search);
        return LichHen.timLichTheoPhamViVaTieuChi(s, session.TaiKhoan, search, id);
    });
    public int XuLyLich(PhienDangNhap session, int id, string op, int? slot, string? reason, Guid request, int patient) => db.Run(s =>
    {
        bool reception = op is "TIEPNHAN" or "KHONGDEN";
        if (!reception && op is not ("DOI" or "HUY")) throw new NghiepVuException("Thao tác chưa hợp lệ.");
        session.KiemTra(s, reception ? ["NV"] : ["NV", "BN"]);
        var actor = session.TaiKhoan;
        return op switch
        {
            "DOI" => LichHen.doiLichChuyenChoVaGhiLichSuNeuHopLe(s, actor, id, slot, reason, request, patient),
            "HUY" => LichHen.huyNeuDuQuyenVaBR06(s, actor, id, reason, request, patient),
            "TIEPNHAN" => LichHen.tiepNhanNeuVanDuDieuKien(s, actor, id, request, patient),
            _ => LichHen.ghiKhongDenNeuVanDuDieuKien(s, actor, id, request, patient)
        };
    }, true);
    public int XuLyNhacDenHan() => db.Run(ThongBao.TaoNhacDenHan, true);

    public List<ThongBao> HopThu(PhienDangNhap session, DateOnly? from = null, DateOnly? to = null) => db.Run(s =>
    {
        session.KiemTra(s, "BN");
        return ThongBao.layThongBaoTheoChuSoHuuVaThoiGian(s, session.MaTaiKhoan, from, to);
    });

    public ThongBao DocThongBao(PhienDangNhap session, int id) => db.Run(s =>
    {
        session.KiemTra(s, "BN");
        return ThongBao.layNoiDungVaThoiDiemTao(s, id, session.MaTaiKhoan);
    });
}
