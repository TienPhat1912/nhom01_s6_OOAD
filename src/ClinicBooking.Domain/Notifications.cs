using System.Data;

namespace ClinicBooking.Domain;

public sealed partial class LichNhac
{
    public bool denHan(DateTime luc) => trangThaiNhac=="CHO" && luc>=thoiDiemNhac;
    public void danhDauDaTaoThongBao() => trangThaiNhac="DA_TAO";
}
public sealed partial class ThongBao
{
    public static DataTable layThongBaoTheoChuSoHuuVaThoiGian(IClinicData d,int account) => d.Query("NoticeList",("account",account));
    public static int? layThongTinChuSoHuu(IClinicData d,int id) => d.Query("NoticeOwner",("id",id)).First()?.Field<int>("MaTaiKhoan");
    public static DataRow layNoiDungVaThoiDiemTao(IClinicData d,int id,int account) =>
        d.Query("NoticeDetail",("id",id),("account",account)).First()??throw new UnauthorizedAccessException("Không thể xem thông báo này.");
}
public static class NotificationDelivery
{
    public static int Scan(IClinicData d)
    {
        var missing=d.Query("MissingNotices");
        foreach(DataRow row in missing.Rows) EventNotices.Deliver(d,row.Field<int>("MaSuKien"));
        var due=d.Query("DueReminders",("now",d.UtcNow));
        foreach(DataRow row in due.Rows)
        {
            var n=new LichNhac {maSuKien=row.Field<int>("MaSuKien"),thoiDiemNhac=row.Field<DateTime>("ThoiDiemNhac"),trangThaiNhac=row.Field<string>("TrangThaiNhac")!};
            var now=d.UtcNow;
            if (!n.denHan(now)) continue;
            var start=row.Field<DateTime>("BatDau");
            if (now<start && row.Field<string>("TrangThai")=="Đã xác nhận" && n.maSuKien==row.Field<int>("Latest") &&
                row.Field<int?>("MaKhungGioSau")==row.Field<int>("MaKhungGio"))
            {
                var notice=ThongBao.tao(new SuKienLichHen {maSuKien=n.maSuKien},"NHAC",$"Nhắc lịch #{row["MaLichHen"]} lúc {start.AddHours(7):dd/MM/yyyy HH:mm}.");
                d.Query("AddNotice",("event",n.maSuKien),("type",notice.loaiThongBao),("text",notice.noiDung),("now",now));
                n.danhDauDaTaoThongBao();
            }
            else n.ngungNhac();
            d.Query("ReminderState",("event",n.maSuKien),("status",n.trangThaiNhac));
        }
        return due.Rows.Count+missing.Rows.Count;
    }
}
