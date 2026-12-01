using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public sealed class DieuKhienTiepNhan(ClinicContext context)
{
    public ChiTietLichHen xemLichTiepNhan(int id) => context.Read((d,s)=>new LichHen(storage:d).layLichVaTrangThaiHienTai(new LichHen {maLichHen=id}, s.PhamViTruyCap()).Require(),"NV");
    public ChiTietLichHen xemLichQuaGio(int id) => context.Read((d,s)=>(new LichHen(storage:d).layTrangThaiVaGioKetThuc(new LichHen {maLichHen=id}, s.PhamViTruyCap())?.ChiTiet).Require(),"NV");

    private static ChiTietLichHen kiemTraQuyenTrangThaiNgayVaGio(IClinicData d,AccessScope s,ChiTietLichHen selected)
    {
        return ReceptionReview.Current(new LichHen(storage:d).layLichVaTrangThaiHienTai(new LichHen {maLichHen=selected.Id}, s.PhamViTruyCap()).Require(),selected);
    }
    private static ChiTietLichHen kiemTraQuyenThoiDiemVaTrangThai(IClinicData d,AccessScope s,ChiTietLichHen selected)
    {
        return ReceptionReview.Current((new LichHen(storage:d).layTrangThaiVaGioKetThuc(new LichHen {maLichHen=selected.Id}, s.PhamViTruyCap())?.ChiTiet).Require(),selected);
    }
    public string xacNhanDenKham(ChiTietLichHen selected,bool matched)
    {
        if (!matched) throw new InvalidOperationException("Thông tin chưa khớp. Hãy đối chiếu hoặc tra cứu lại.");
        return context.Write((d,s)=>
        {
            var a=kiemTraQuyenTrangThaiNgayVaGio(d,s,selected);
            return new LichHen(storage:d).tiepNhanNeuVanDuDieuKien(new LichHen {maLichHen=a.Id}, s.Account(), d.UtcNow).Status;
        },"NV");
    }
    public string ghiNhanKhongDen(ChiTietLichHen selected) => context.Write((d,s)=>
    {
        var a=kiemTraQuyenThoiDiemVaTrangThai(d,s,selected);
        return new LichHen(storage:d).ghiKhongDenNeuVanDuDieuKien(new LichHen {maLichHen=a.Id}, s.Account(), d.UtcNow).Status;
    },"NV");
}
internal static class ReceptionReview
{
    internal static ChiTietLichHen Current(ChiTietLichHen a,ChiTietLichHen original)
    {
        if (a.Patient!=original.Patient || a.Slot.maKhungGio!=original.Slot.maKhungGio || a.PatientName!=original.PatientName ||
            a.Doctor!=original.Doctor || a.Slot.batDau!=original.Slot.batDau || a.Slot.ketThuc!=original.Slot.ketThuc)
            throw new InvalidOperationException("Lịch hoặc bệnh nhân đã thay đổi. Hãy đối chiếu lại.");
        return a;
    }
}
