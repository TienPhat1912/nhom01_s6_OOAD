using System.Data;

namespace ClinicBooking.Domain;

public sealed record KhoangThoiGian(DateOnly? Start,DateOnly? End);
public sealed record NoiDungThongBao(string NoiDung,DateTime ThoiDiemTao,int MaLichHen);

public sealed class ThongBao(IClinicData? storage=null, int? owner=null, Action<ThongBao>? deliver=null) : StoredEntity(storage)
{
    public int maThongBao { get; set; }
    public int maSuKien { get; set; }
    public string loaiThongBao { get; set; } = string.Empty;
    public string noiDung { get; set; } = string.Empty;
    public DateTime thoiDiemTao { get; set; }

    public static ThongBao tao(SuKienLichHen sk,string loai,string noiDung) =>
        new() { maSuKien=sk.maSuKien,loaiThongBao=loai,noiDung=noiDung,thoiDiemTao=DateTime.UtcNow };

    public void taoThongBaoDoiVaCapNhatNhac(SuKienLichHen suKienDoi) => EventNotices.Prepare(Data,suKienDoi.maSuKien,"DOI",deliver);

    public void taoThongBaoHuyVaBoNhacChuaGui(SuKienLichHen suKienHuy) => EventNotices.Prepare(Data,suKienHuy.maSuKien,"HUY",deliver);

    public void taoXacNhanVaLapNhacTheoBR10(SuKienLichHen suKienDat) => EventNotices.Prepare(Data,suKienDat.maSuKien,"DAT",deliver);

    public EntityRows<ThongBao> layThongBaoTheoChuSoHuuVaThoiGian(TaiKhoan chuSoHuu, KhoangThoiGian? khoangThoiGian)
    {
        var start=khoangThoiGian?.Start;
        var end=khoangThoiGian?.End;
        if (start>end) throw new InvalidOperationException("Khoảng ngày không hợp lệ.");
        DateTime? fromUtc=start is { } first && first>DateOnly.MinValue ? first.ToDateTime(TimeOnly.MinValue).AddHours(-7) : null;
        DateTime? untilUtc=end is { } last && last<DateOnly.MaxValue ? last.AddDays(1).ToDateTime(TimeOnly.MinValue).AddHours(-7) : null;
        var rows = Data.Query("NoticeList",("account",chuSoHuu.maTaiKhoan),("from",fromUtc),("until",untilUtc));
        return new(rows,rows.AsEnumerable().Select(r => new ThongBao {
            maThongBao = (int)r["MaThongBao"], maSuKien = (int)r["MaSuKien"], noiDung = (string)r["NoiDung"],
            loaiThongBao = (string)r["LoaiThongBao"], thoiDiemTao = (DateTime)r["ThoiDiemTao"]
        }).ToList());
    }

    public TaiKhoan layThongTinChuSoHuu(ThongBao thongBao) {
        var row=Data.Query("NoticeOwner",("id",thongBao.maThongBao)).First() ?? throw new UnauthorizedAccessException("Không thể xem thông báo này.");
        return new TaiKhoan {maTaiKhoan=(int)row["MaTaiKhoan"]};
    }

    public NoiDungThongBao layNoiDungVaThoiDiemTao(ThongBao thongBao) {
        var row=Data.Query("NoticeDetail",("id",thongBao.maThongBao),("account",owner)).First() ?? throw new UnauthorizedAccessException("Không thể xem thông báo này.");
        return new((string)row["NoiDung"],(DateTime)row["ThoiDiemTao"],(int)row["MaLichHen"]);
    }

}
