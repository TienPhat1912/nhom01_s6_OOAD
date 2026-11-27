using System.Data;

namespace ClinicBooking.Domain;

public sealed record BookingRequest(int Patient,int Slot,Guid Key);
public sealed record BookingChoice(BookingRequest Request,string PatientName,string Doctor,DateTime Start,DateTime End);
public sealed record AppointmentResult(int Appointment,int? Event);

public sealed partial class BacSi
{
    public static void kiemTraHoatDongBacSiVaKhoa(IClinicData data,int slot)
    {
        var row=data.Query("SlotDetail",("slot",slot)).First();
        if (row==null) throw new InvalidOperationException("Khung giờ không tồn tại.");
        if (!row.Field<bool>("BacSiMo") || !row.Field<bool>("KhoaMo"))
            throw new InvalidOperationException("Bác sĩ hoặc chuyên khoa đã ngừng hoạt động.");
    }
}
public static partial class LichLamViec
{
    public static KhungGio kiemTraCaTheoNgayVaTrangThaiKhungGio(IClinicData data,int id)
    {
        var row=data.Query("SlotDetail",("slot",id)).First() ?? throw new InvalidOperationException("Không tìm thấy khung giờ.");
        var slot=new KhungGio {maKhungGio=id,maCaNgay=row.Field<int>("MaCaNgay"),batDau=row.Field<DateTime>("BatDau"),ketThuc=row.Field<DateTime>("KetThuc"),dangMo=row.Field<bool>("DangMo")};
        if (!slot.dangMo || !row.Field<bool>("CaMo") || !slot.chuaBatDau(data.UtcNow) || slot.batDau<row.Field<DateTime>("CaBatDau") || slot.ketThuc>row.Field<DateTime>("CaKetThuc"))
            throw new InvalidOperationException("Ca hoặc khung đã đóng, ngoài ca hoặc đã bắt đầu.");
        return slot;
    }
}
public sealed partial class LichHen
{
    public static void kiemTraLichDangChiemKhungGio(IClinicData data,int slot,int? exclude)
    {
        if (data.Query("SlotOccupant",("slot",slot),("exclude",exclude??0)).Rows.Count!=0)
            throw new InvalidOperationException("Khung giờ đã bị chiếm. Vui lòng chọn giờ khác.");
    }
    public static void kiemTraGiaoNhau(IClinicData data,int patient,KhungGio slot,int? exclude)
    {
        if (data.Query("PatientOverlap",("patient",patient),("start",slot.batDau),("end",slot.ketThuc),("exclude",exclude??0)).Rows.Count!=0)
            throw new InvalidOperationException("Bệnh nhân có lịch giao nhau.");
    }
    public static int? timKetQuaYeuCauDat(IClinicData data,int account,BookingRequest r) =>
        RequestJournal.Find(data,account,"DAT",r.Key,$"{r.Patient}/{r.Slot}");

    public static AppointmentResult datLichVaChiemChoNeuConHopLe(IClinicData data,int account,BookingRequest r,KhungGio slot)
    {
        if (!slot.chuaBatDau(data.UtcNow)) throw new InvalidOperationException("Khung giờ vừa bắt đầu.");
        var appointment=new LichHen {maBenhNhan=r.Patient,maKhungGio=r.Slot,trangThai="Đã xác nhận"};
        appointment.maLichHen=data.Query("Book",("patient",r.Patient),("slot",r.Slot),("status",appointment.trangThai)).Rows[0].Field<int>("MaLichHen");
        var change=AppointmentHistory.Save(data,appointment,account,"DAT",null,slot,null);
        RequestJournal.Save(data,account,"DAT","LichHen",appointment.maLichHen,r.Key,$"{r.Patient}/{r.Slot}");
        return new(appointment.maLichHen,change);
    }
}
public sealed partial class SuKienLichHen
{
    public static SuKienLichHen tao(LichHen lh,TaiKhoan nguoi,string loai,KhungGio? truoc) =>
        new() {maLichHen=lh.maLichHen,maTaiKhoan=nguoi.maTaiKhoan,loaiSuKien=loai,
            trangThaiTruoc=loai=="DAT"?null:"Đã xác nhận",trangThaiSau=lh.trangThai,maKhungGioTruoc=truoc?.maKhungGio,
            maKhungGioSau=loai=="HUY"?null:lh.maKhungGio,thoiDiem=DateTime.UtcNow};
    public bool laThayDoiKhungGio() => loaiSuKien=="DOI" && maKhungGioTruoc!=maKhungGioSau;
}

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
public sealed partial class ThongBao
{
    public static ThongBao tao(SuKienLichHen sk,string loai,string noiDung) =>
        new() { maSuKien=sk.maSuKien,loaiThongBao=loai,noiDung=noiDung,thoiDiemTao=DateTime.UtcNow };
    public static void taoXacNhanVaLapNhacTheoBR10(IClinicData data,int eventId) => EventNotices.Deliver(data,eventId);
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
