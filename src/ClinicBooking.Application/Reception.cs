using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public sealed class DieuKhienTiepNhan(ClinicContext context)
{
    public AppointmentDetails xemLichTiepNhan(int id) => context.Read((d,s)=>LichHen.layLichVaTrangThaiHienTai(d,s.AppointmentScope(),id),"NV");
    public AppointmentDetails xemLichQuaGio(int id) => context.Read((d,s)=>LichHen.layTrangThaiVaGioKetThuc(d,s.AppointmentScope(),id),"NV");

    private static AppointmentDetails kiemTraQuyenTrangThaiNgayVaGio(IClinicData d,AccessScope s,AppointmentDetails selected)
    {
        var a=ReceptionReview.Current(d,s,selected);
        if (a.Status!="Đã tiếp nhận") AppointmentReader.Model(a).tiepNhan(d.UtcNow);
        return a;
    }
    private static AppointmentDetails kiemTraQuyenThoiDiemVaTrangThai(IClinicData d,AccessScope s,AppointmentDetails selected)
    {
        var a=ReceptionReview.Current(d,s,selected);
        if (d.UtcNow<a.Slot.ketThuc) throw new InvalidOperationException("Chưa đến giờ kết thúc.");
        if (a.Status!="Không đến") AppointmentReader.Model(a).ghiNhanKhongDen(d.UtcNow);
        return a;
    }
    public string xacNhanDenKham(AppointmentDetails selected,bool matched)
    {
        if (!matched) throw new InvalidOperationException("Thông tin chưa khớp. Hãy đối chiếu hoặc tra cứu lại.");
        return context.Write((d,s)=>
        {
            var a=kiemTraQuyenTrangThaiNgayVaGio(d,s,selected);
            return a.Status=="Đã tiếp nhận"?a.Status:LichHen.tiepNhanNeuVanDuDieuKien(d,s.AccountId,a);
        },"NV");
    }
    public string ghiNhanKhongDen(AppointmentDetails selected) => context.Write((d,s)=>
    {
        var a=kiemTraQuyenThoiDiemVaTrangThai(d,s,selected);
        return a.Status=="Không đến"?a.Status:LichHen.ghiKhongDenNeuVanDuDieuKien(d,s.AccountId,a);
    },"NV");
}
internal static class ReceptionReview
{
    internal static AppointmentDetails Current(IClinicData d,AccessScope s,AppointmentDetails original)
    {
        var a=AppointmentReader.Detail(d,s.AppointmentScope(),original.Id);
        if (a.Patient!=original.Patient || a.Slot.maKhungGio!=original.Slot.maKhungGio || a.PatientName!=original.PatientName)
            throw new InvalidOperationException("Lịch hoặc bệnh nhân đã thay đổi. Hãy đối chiếu lại.");
        return a;
    }
}
