using System.Data;

namespace ClinicBooking.Domain;

public sealed class ThongBao
{
    public int maThongBao { get; set; }
    public int maSuKien { get; set; }
    public string loaiThongBao { get; set; } = string.Empty;
    public string noiDung { get; set; } = string.Empty;
    public DateTime thoiDiemTao { get; set; }

    public static ThongBao tao(SuKienLichHen sk,string loai,string noiDung) =>
        new() { maSuKien=sk.maSuKien,loaiThongBao=loai,noiDung=noiDung,thoiDiemTao=DateTime.UtcNow };

    public static void taoThongBaoDoiVaCapNhatNhac(IClinicData d,int id) => EventNotices.Deliver(d,id);

    public static void taoThongBaoHuyVaBoNhacChuaGui(IClinicData d,int id) => EventNotices.Deliver(d,id);

    public static void taoXacNhanVaLapNhacTheoBR10(IClinicData data,int eventId) => EventNotices.Deliver(data,eventId);

    public static DataTable layThongBaoTheoChuSoHuuVaThoiGian(IClinicData d,int account) => d.Query("NoticeList",("account",account));

    public static int? layThongTinChuSoHuu(IClinicData d,int id) => d.Query("NoticeOwner",("id",id)).First()?.Field<int>("MaTaiKhoan");

    public static DataRow layNoiDungVaThoiDiemTao(IClinicData d,int id,int account) =>
        d.Query("NoticeDetail",("id",id),("account",account)).First()??throw new UnauthorizedAccessException("Không thể xem thông báo này.");
}
