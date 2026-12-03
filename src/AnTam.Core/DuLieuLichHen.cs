namespace AnTam;

public sealed record TieuChiLichHen(int? MaLichHen = null, int? MaBenhNhan = null, string? TuKhoaBenhNhan = null,
    string? MaBacSi = null, DateOnly? TuNgay = null, DateOnly? DenNgay = null, string? TrangThai = null);

public sealed record ThongTinKhungDat(string MaBacSi, int MaCaNgay, int MaKhungGio, DateTime BatDau, DateTime KetThuc,
    bool CaDangMo, bool KhungDangMo)
{
    internal static ThongTinKhungDat Tu(KhungGio slot) =>
        new(slot.BacSi, slot.Ca, slot.Ma, slot.BatDau, slot.KetThuc, slot.CaMo, slot.DangMo);
}

public sealed record ThongTinLichHen(int MaLichHen, int MaBenhNhan, string HoTenBenhNhan, ThongTinKhungDat KhungDat,
    string HoTenBacSi, string TrangThai)
{
    internal LichHen SangLichHen() => new(MaLichHen, MaBenhNhan, HoTenBenhNhan, KhungDat.MaKhungGio, KhungDat.MaBacSi,
        HoTenBacSi, KhungDat.BatDau, KhungDat.KetThuc, TrangThai);
}

public sealed record TrangThaiVaGioKetThuc(string TrangThai, DateTime KetThuc);
public sealed record DanhSachLichHen(IReadOnlyList<ThongTinLichHen> LichHen);
public sealed record ThayDoiLichDaGhi(ThongTinLichHen LichHen, SuKienLichHen? ThayDoi, bool CoThayDoi);

public sealed record ThongBaoVaLichNhac(ThongBao ThongBao, IReadOnlyList<LichNhac> CacLanNhacDaXuLy);
public sealed record ChiTietThongBao(int MaThongBao, int MaLichHen, string Loai, string NoiDung, DateTime ThoiDiemTao)
{
    internal int MaThayDoi { get; init; }

    internal static ChiTietThongBao Tu(ThongBao item) =>
        new(item.Ma, item.Lich, item.LoaiThongBao, item.NoiDung, item.Tao) { MaThayDoi = item.MaThayDoi };

    internal ThongBao SangThongBao() =>
        new(MaThongBao, MaLichHen, NoiDung, ThoiDiemTao) { MaThayDoi = MaThayDoi, LoaiThongBao = Loai };
}

public sealed record DanhSachThongBao(IReadOnlyList<ChiTietThongBao> ThongBao);
