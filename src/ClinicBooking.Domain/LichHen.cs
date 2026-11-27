using System.Data;

namespace ClinicBooking.Domain;

public sealed class LichHen(KhungGio? currentSlot=null)
{
    public int maLichHen { get; set; }
    public int maBenhNhan { get; set; }
    public int maKhungGio { get; set; } = currentSlot?.maKhungGio ?? 0;
    public string trangThai { get; set; } = string.Empty;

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

    public static DataTable timLichTheoPhamViVaTieuChi(IClinicData d,AppointmentScope scope,DateOnly start,DateOnly end,string status) =>
        AppointmentReader.List(d,scope,start,end,status,"");

    public static DataTable timLichTrongPhamViCongViec(IClinicData d,AppointmentScope scope,DateOnly start,DateOnly end,string term) =>
        AppointmentReader.List(d,scope,start,end,"",term);

    public static AppointmentDetails layChiTietVaTrangThaiHienTai(IClinicData d,AppointmentScope scope,int id) => AppointmentReader.Detail(d,scope,id);

    public static AppointmentDetails layLichDeKiemTraQuyen(IClinicData d,AppointmentScope scope,int id) => AppointmentReader.Detail(d,scope,id);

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

    public static DataTable xacDinhLichBiAnhHuongBoiBacSi(IClinicData d,string id) => CatalogRules.Appointments(d,id,null);

    public static DataTable xacDinhLichBiAnhHuongBoiChuyenKhoa(IClinicData d,string id) => CatalogRules.Appointments(d,null,id);

    public static HashSet<int> layLichHenConHieuLuc(IClinicData data,string doctor,DateOnly day) =>
        data.Query("OccupiedSlots",("doctor",doctor),("day",day)).AsEnumerable().Select(r=>r.Field<int>("MaKhungGio")).ToHashSet();

    public static AppointmentDetails layLichVaTrangThaiHienTai(IClinicData d,AppointmentScope scope,int id) => AppointmentReader.Detail(d,scope,id);

    public static AppointmentDetails layTrangThaiVaGioKetThuc(IClinicData d,AppointmentScope scope,int id) => AppointmentReader.Detail(d,scope,id);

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

    public static void xacDinhLichBiAnhHuong(ScheduleEngine plan) => plan.CheckHistory(plan.History());

    public static void layLichDangChiemTrongPhamVi(ScheduleEngine plan) => plan.CheckHistory(plan.History());

    public static DataTable layLichHenLienQuan(IClinicData data,string doctor,DateOnly start,DateOnly end) =>
        data.Query("ScheduleHistory",("doctor",doctor),("start",start),("end",end));
}
