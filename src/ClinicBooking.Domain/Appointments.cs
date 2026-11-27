using System.Data;

namespace ClinicBooking.Domain;

public sealed record AppointmentScope(string Role,int? Patient,string? Doctor);
public sealed record AppointmentDetails(int Id,int Patient,string PatientName,string Doctor,KhungGio Slot,string Status,bool CanChange=false);
public sealed record ChangeChoice(AppointmentDetails Original,int? NewSlot,string Reason,Guid Key,DateTime? NewStart=null,DateTime? NewEnd=null);
public static class AppointmentReader
{
    public static DataTable List(IClinicData d,AppointmentScope scope,DateOnly start,DateOnly end,string status,string term)
    {
        if (start>end) throw new InvalidOperationException("Khoảng ngày không hợp lệ.");
        return d.Query("AppointmentList",("role",scope.Role),("patient",scope.Patient),("doctor",scope.Doctor),("start",start),("end",end),("status",status),("term",term.Trim()));
    }
    public static AppointmentDetails Detail(IClinicData d,AppointmentScope scope,int id)
    {
        var row=d.Query("AppointmentDetail",("role",scope.Role),("patient",scope.Patient),("doctor",scope.Doctor),("id",id)).First()
            ?? throw new UnauthorizedAccessException("Lịch không tồn tại hoặc nằm ngoài phạm vi.");
        return new(id,row.Field<int>("MaBenhNhan"),row.Field<string>("BenhNhan")!,row.Field<string>("BacSi")!,
            new KhungGio {maKhungGio=row.Field<int>("MaKhungGio"),batDau=row.Field<DateTime>("BatDau"),ketThuc=row.Field<DateTime>("KetThuc")},row.Field<string>("TrangThai")!);
    }
    public static LichHen Model(AppointmentDetails a) => new(a.Slot) {maLichHen=a.Id,maBenhNhan=a.Patient,trangThai=a.Status};
}

public sealed partial class LichHen
{
    public static DataTable timLichTheoPhamViVaTieuChi(IClinicData d,AppointmentScope scope,DateOnly start,DateOnly end,string status) =>
        AppointmentReader.List(d,scope,start,end,status,"");
    public static DataTable timLichTrongPhamViCongViec(IClinicData d,AppointmentScope scope,DateOnly start,DateOnly end,string term) =>
        AppointmentReader.List(d,scope,start,end,"",term);
    public static AppointmentDetails layChiTietVaTrangThaiHienTai(IClinicData d,AppointmentScope scope,int id) => AppointmentReader.Detail(d,scope,id);
    public static AppointmentDetails layLichDeKiemTraQuyen(IClinicData d,AppointmentScope scope,int id) => AppointmentReader.Detail(d,scope,id);

    public bool coTheDoiHuy(DateTime luc,bool nhanVien) => currentSlot!=null && trangThai=="Đã xác nhận" &&
        (nhanVien ? luc<currentSlot.batDau : luc<=currentSlot.batDau.AddHours(-2));
    public void doiKhungGio(KhungGio moi)
    {
        if (trangThai!="Đã xác nhận") throw new InvalidOperationException("Chỉ đổi lịch đã xác nhận.");
        currentSlot=moi; maKhungGio=moi.maKhungGio;
    }
    public void huy()
    {
        if (trangThai!="Đã xác nhận") throw new InvalidOperationException("Chỉ hủy lịch đã xác nhận.");
        trangThai="Đã hủy";
    }
    public static AppointmentResult doiLichChuyenChoVaGhiLichSuNeuHopLe(IClinicData d,int account,AppointmentDetails a,KhungGio slot,string reason,bool staff)
    {
        var model=AppointmentReader.Model(a);
        if (!model.coTheDoiHuy(d.UtcNow,staff) || !slot.chuaBatDau(d.UtcNow)) throw new InvalidOperationException("Thời hạn đổi lịch đã hết.");
        model.doiKhungGio(slot);
        return AppointmentWriter.Save(d,model,account,"DOI",a.Slot,slot,reason);
    }
    public static AppointmentResult huyNeuDuQuyenVaBR06(IClinicData d,int account,AppointmentDetails a,string reason,bool staff)
    {
        if (a.Status=="Đã hủy") return new(a.Id,null);
        var model=AppointmentReader.Model(a);
        if (!model.coTheDoiHuy(d.UtcNow,staff)) throw new InvalidOperationException("Lịch không còn đủ điều kiện hủy.");
        model.huy();
        return AppointmentWriter.Save(d,model,account,"HUY",a.Slot,null,reason);
    }
}

public static class AppointmentWriter
{
    public static AppointmentResult Save(IClinicData d,LichHen model,int account,string type,KhungGio previous,KhungGio? next,string reason)
    {
        d.Query("UpdateAppointment",("status",model.trangThai),("slot",model.maKhungGio),("id",model.maLichHen));
        foreach (DataRow row in d.Query("PendingReminders",("id",model.maLichHen)).Rows)
        {
            var reminder=new LichNhac {maSuKien=row.Field<int>("MaSuKien"),trangThaiNhac=row.Field<string>("TrangThaiNhac")!};
            reminder.ngungNhac();
            d.Query("ReminderState",("event",reminder.maSuKien),("status",reminder.trangThaiNhac));
        }
        return new(model.maLichHen,AppointmentHistory.Save(d,model,account,type,previous,next,string.IsNullOrWhiteSpace(reason)?null:reason));
    }
}

public sealed partial class LichNhac
{
    public void ngungNhac() { if (trangThaiNhac=="CHO") trangThaiNhac="DA_NGUNG"; }
}
public sealed partial class ThongBao
{
    public static void taoThongBaoDoiVaCapNhatNhac(IClinicData d,int id) => EventNotices.Deliver(d,id);
    public static void taoThongBaoHuyVaBoNhacChuaGui(IClinicData d,int id) => EventNotices.Deliver(d,id);
}
