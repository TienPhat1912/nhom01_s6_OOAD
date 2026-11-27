namespace ClinicBooking.Domain;

public sealed partial class LichHen
{
    public static AppointmentDetails layLichVaTrangThaiHienTai(IClinicData d,AppointmentScope scope,int id) => AppointmentReader.Detail(d,scope,id);
    public static AppointmentDetails layTrangThaiVaGioKetThuc(IClinicData d,AppointmentScope scope,int id) => AppointmentReader.Detail(d,scope,id);

    public void tiepNhan(DateTime luc)
    {
        if (currentSlot==null || trangThai!="Đã xác nhận" || luc.AddHours(7).Date!=currentSlot.batDau.AddHours(7).Date || luc>=currentSlot.ketThuc)
            throw new InvalidOperationException("Chỉ tiếp nhận lịch đã xác nhận trong ngày khám, trước khi kết thúc khung.");
        trangThai="Đã tiếp nhận";
    }
    public void ghiNhanKhongDen(DateTime luc)
    {
        if (currentSlot==null || luc<currentSlot.ketThuc || trangThai!="Đã xác nhận")
            throw new InvalidOperationException("Chỉ ghi Không đến cho lịch đã xác nhận từ giờ kết thúc.");
        trangThai="Không đến";
    }
    public static string tiepNhanNeuVanDuDieuKien(IClinicData d,int actor,AppointmentDetails a)
    {
        var model=AppointmentReader.Model(a);model.tiepNhan(d.UtcNow);
        AppointmentWriter.Save(d,model,actor,"TIEPNHAN",a.Slot,a.Slot,"");
        return model.trangThai;
    }
    public static string ghiKhongDenNeuVanDuDieuKien(IClinicData d,int actor,AppointmentDetails a)
    {
        var model=AppointmentReader.Model(a);model.ghiNhanKhongDen(d.UtcNow);
        AppointmentWriter.Save(d,model,actor,"KHONGDEN",a.Slot,a.Slot,"");
        return model.trangThai;
    }
}
