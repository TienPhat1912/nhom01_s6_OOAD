using System.Data;

namespace ClinicBooking.Domain;

public sealed record BookingRequest(int Patient,int Slot,Guid Key);
public sealed record BookingChoice(BookingRequest Request,string PatientName,string Doctor,DateTime Start,DateTime End);
public sealed record AppointmentResult(int Appointment,int? Event);

public static class AppointmentHistory
{
    public static int Save(IClinicData data,LichHen appointment,int account,string type,KhungGio? previous,KhungGio? current,string? reason)
    {
        var item=SuKienLichHen.tao(appointment,new TaiKhoan {maTaiKhoan=account},type,previous);
        item.thoiDiem=data.UtcNow;
        item.lyDo=reason;
        item.maSuKien=data.Query("SaveEvent",("id",item.maLichHen),("account",item.maTaiKhoan),("type",type),
            ("now",item.thoiDiem),("before",item.trangThaiTruoc),("after",item.trangThaiSau),("old",item.maKhungGioTruoc),
            ("new",item.maKhungGioSau),("reason",reason)).Rows[0].Field<int>("MaSuKien");
        if ((type=="DAT" || item.laThayDoiKhungGio()) && current!=null && current.batDau.AddHours(-1)>item.thoiDiem)
            data.Query("AddReminder",("event",item.maSuKien),("at",current.batDau.AddHours(-1)));
        return item.maSuKien;
    }
}
public static class EventNotices
{
    public static void Deliver(IClinicData data,int eventId)
    {
        var row=data.Query("EventNotification",("event",eventId)).First() ?? throw new InvalidOperationException("Không tìm thấy sự kiện.");
        var type=row.Field<string>("LoaiSuKien") switch {"DAT"=>"XACNHAN","HUY"=>"HUY","DOI"=>"DOI",_=>throw new InvalidOperationException("Sự kiện không phát thông báo.")};
        var label=type switch {"XACNHAN"=>"Đã xác nhận","DOI"=>"Đã đổi",_=>"Đã hủy"};
        var text=$"{label} lịch #{row["MaLichHen"]}, giờ khám {row.Field<DateTime>("BatDau").AddHours(7):dd/MM/yyyy HH:mm}.";
        var notice=ThongBao.tao(new SuKienLichHen {maSuKien=eventId},type,text);
        data.Query("AddNotice",("event",eventId),("type",notice.loaiThongBao),("text",notice.noiDung),("now",data.UtcNow));
    }
}
