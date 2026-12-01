using System.Data;

namespace ClinicBooking.Domain;

public sealed record BookingRequest(int Patient,int Slot,Guid Key);
public sealed record BookingChoice(BookingRequest Request,string PatientName,string Doctor,DateTime Start,DateTime End);
public sealed record KetQuaDatLich(int Appointment,int? Event);
public sealed record KetQuaCapNhatLich(int Appointment,int? Event,string Status);

public static class BookingAvailability
{
    public static KhungGio? AvailableSlot(DataRow row, DateTime now)
    {
        var slot=new KhungGio {maKhungGio=row.Field<int>("MaKhungGio"),maCaNgay=row.Field<int>("MaCaNgay"),batDau=row.Field<DateTime>("BatDau"),ketThuc=row.Field<DateTime>("KetThuc"),dangMo=row.Field<bool>("DangMo")};
        if (!slot.dangMo || !row.Field<bool>("CaMo") || !slot.chuaBatDau(now) || slot.batDau<row.Field<DateTime>("CaBatDau") || slot.ketThuc>row.Field<DateTime>("CaKetThuc") || slot.ketThuc-slot.batDau!=TimeSpan.FromMinutes(20))
            return null;
        return slot;
    }

    public static (KhungGio Slot, string Doctor) Check(IClinicData data,int patient,int slotId,int? exclude)
    {
        var selected=new KhungGio {maKhungGio=slotId};
        if (!new BacSi(data).kiemTraHoatDongBacSiVaKhoa(selected))
            throw new InvalidOperationException("Khung giờ, bác sĩ hoặc chuyên khoa không khả dụng.");
        var state=new LichLamViec(data).kiemTraCaTheoNgayVaTrangThaiKhungGio(selected);
        if (!state.KhaDung || state.Khung is not {} slot)
            throw new InvalidOperationException("Ca hoặc khung đã đóng, giờ khám không hợp lệ hoặc đã bắt đầu.");
        if (new LichHen(storage:data).kiemTraLichDangChiemKhungGio(new KhungGio {maKhungGio=slotId}, exclude))
            throw new InvalidOperationException("Khung giờ đã bị chiếm. Vui lòng chọn giờ khác.");
        if (new LichHen(storage:data).kiemTraGiaoNhau(new BenhNhan {maBenhNhan=patient}, slot, exclude))
            throw new InvalidOperationException("Bệnh nhân có lịch giao nhau.");
        return (slot,state.TenBacSi!);
    }
}

public static class AppointmentHistory
{
    public static int Save(IClinicData data,LichHen appointment,int account,string type,KhungGio? previous,string? reason)
    {
        var item=SuKienLichHen.tao(appointment,new TaiKhoan {maTaiKhoan=account},type,previous);
        item.thoiDiem=data.UtcNow;
        item.lyDo=reason;
        item.maSuKien=data.Query("SaveEvent",("id",item.maLichHen),("account",item.maTaiKhoan),("type",type),
            ("now",item.thoiDiem),("before",item.trangThaiTruoc?.ToText()),("after",item.trangThaiSau.ToText()),("old",item.maKhungGioTruoc),
            ("new",item.maKhungGioSau),("reason",reason)).Rows[0].Field<int>("MaSuKien");
        return item.maSuKien;
    }
}
public static class EventNotices
{
    private static (SuKienLichHen Change,DateTime Start) Read(IClinicData data,int eventId)
    {
        var row=data.Query("EventNotification",("event",eventId)).First() ?? throw new InvalidOperationException("Không tìm thấy sự kiện.");
        return (new SuKienLichHen {maSuKien=eventId,maLichHen=row.Field<int>("MaLichHen"),
            loaiSuKien=row.Field<string>("LoaiSuKien")!,thoiDiem=row.Field<DateTime>("ThoiDiem"),
            maKhungGioTruoc=row.Field<int?>("MaKhungGioTruoc"),maKhungGioSau=row.Field<int?>("MaKhungGioSau")},row.Field<DateTime>("BatDau"));
    }

    private static ThongBao Create(SuKienLichHen change,DateTime start)
    {
        var type=change.loaiSuKien switch {"DAT"=>"XACNHAN","HUY"=>"HUY","DOI"=>"DOI",_=>throw new InvalidOperationException("Sự kiện không phát thông báo.")};
        var label=type switch {"XACNHAN"=>"Đã xác nhận","DOI"=>"Đã đổi",_=>"Đã hủy"};
        return ThongBao.tao(change,type,$"{label} lịch #{change.maLichHen}, giờ khám {start.AddHours(7):dd/MM/yyyy HH:mm}.");
    }

    internal static void Prepare(IClinicData data,int eventId,string expected,Action<ThongBao>? deliver)
    {
        var (change,start)=Read(data,eventId);
        if (change.loaiSuKien!=expected) throw new InvalidOperationException("Loại sự kiện không khớp với thao tác.");
        if (expected!="DAT") AppointmentWriter.StopReminders(data,change.maLichHen,eventId);
        var due=start.AddHours(-1);
        if ((expected=="DAT" || change.laThayDoiKhungGio()) && due>change.thoiDiem)
            data.Query("AddReminder",("event",eventId),("at",due));
        var notice=Create(change,start);
        if (deliver==null) Save(data,notice); else deliver(notice);
    }

    public static void Save(IClinicData data,ThongBao notice) =>
        data.Query("AddNotice",("event",notice.maSuKien),("type",notice.loaiThongBao),("text",notice.noiDung),("now",data.UtcNow));

    public static void Deliver(IClinicData data,int eventId)
    {
        var (change,start)=Read(data,eventId);
        Save(data,Create(change,start));
    }
}
