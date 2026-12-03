namespace AnTam;

public sealed record NgayVaCa(DateOnly Ngay, string Ca);

public sealed record DuLieuLichTheoKhoang(IReadOnlyList<QuyTacLich> QuyTac, IReadOnlyList<CaTheoNgay> Ca, string? LyDoTrong = null);

public abstract record YeuCauLapLich
{
    public sealed record DinhKy(DateOnly TuNgay, DateOnly DenNgay, IReadOnlyList<MauLap> MauLap) : YeuCauLapLich;
    public sealed record BoSung(DateOnly Ngay, IReadOnlyList<string> Ca) : YeuCauLapLich;

    internal static YeuCauLapLich Tu(QuyTacLich quyTac) => quyTac.DinhKy ?
        new DinhKy(quyTac.TuNgay, quyTac.DenNgay, quyTac.MauLap) : new BoSung(quyTac.TuNgay, quyTac.Ca);
}

public sealed record ThayDoiDuKien<T>(string Loai, T? Truoc, T? Sau) where T : class;

public sealed record PhuongAnLich(string MaBacSi, string LoaiThaoTac, DuLieuLichTheoKhoang DuLieuDaXem,
    IReadOnlyList<ThayDoiDuKien<QuyTacLich>> ThayDoiQuyTac,
    IReadOnlyList<ThayDoiDuKien<CaTheoNgay>> ThayDoiCa, IReadOnlyList<int> MaCaGiuNguyen,
    IReadOnlyList<int> MaKhungBiTacDong, string? LyDo)
{
    internal XemTruocLich? XemTruoc { get; init; }
    internal string? NoiDungYeuCau { get; init; }
    internal PhamViCa? PhamVi { get; init; }
}

public sealed record LichDaApDung(string MaBacSi, IReadOnlyList<int> QuyTacDaXuLy, IReadOnlyList<int> CaDaXuLy,
    IReadOnlyList<int> KhungDaXuLy, bool CoThayDoi);

public sealed record LanApDungLich(Guid MaYeuCau, DauVetCapNhat DauVet, LichDaApDung KetQua);
