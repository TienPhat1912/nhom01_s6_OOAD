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
