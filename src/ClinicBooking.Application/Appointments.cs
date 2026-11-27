using System.Data;
using System.Text.Json;
using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public static class AccessMapping
{
    public static AppointmentScope AppointmentScope(this AccessScope s) => new(s.Role,s.PatientId,s.DoctorId);
}
public sealed class DieuKhienLichHen(ClinicContext context)
{
    public DataTable xemDanhSachLichHen(DateOnly start,DateOnly end,string status) => context.Read((d,s)=>
    {
        var doctor=TaiKhoan.xacDinhPhamViTheoVaiTro(s.Role,s.DoctorId,"");
        return LichHen.timLichTheoPhamViVaTieuChi(d,new(s.Role,s.PatientId,doctor),start,end,status);
    },"BN","NV","BS");
    public AppointmentDetails xemChiTiet(int id) => context.Read((d,s)=>
    {
        kiemTraQuyenXemLich(d,s,id);
        var a=LichHen.layChiTietVaTrangThaiHienTai(d,s.AppointmentScope(),id);
        return xacDinhThaoTacTheoVaiTroVaBR06(d,s,a);
    },"BN","NV","BS");
    private static void kiemTraQuyenXemLich(IClinicData d,AccessScope s,int id) => AppointmentReader.Detail(d,s.AppointmentScope(),id);
    private static AppointmentDetails xacDinhThaoTacTheoVaiTroVaBR06(IClinicData d,AccessScope s,AppointmentDetails a) =>
        a with {CanChange=s.Role!="BS" && AppointmentReader.Model(a).coTheDoiHuy(d.UtcNow,s.Role=="NV")};
    public DataTable traCuuLichHen(DateOnly start,DateOnly end,string term) => context.Read((d,s)=>
        LichHen.timLichTrongPhamViCongViec(d,s.AppointmentScope(),start,end,term),"NV");
    public AppointmentDetails xemLichDaChon(int id) => context.Read((d,s)=>
        xacDinhThaoTacHopLeTheoTrangThai(d,s,LichHen.layChiTietVaTrangThaiHienTai(d,s.AppointmentScope(),id)),"NV");
    private static AppointmentDetails xacDinhThaoTacHopLeTheoTrangThai(IClinicData d,AccessScope s,AppointmentDetails a) =>
        xacDinhThaoTacTheoVaiTroVaBR06(d,s,a);

    public AppointmentDetails moDoiLich(int id) => context.Read((d,s)=>
        kiemTraQuyenTrangThaiVaBR06(d,s,LichHen.layLichDeKiemTraQuyen(d,s.AppointmentScope(),id),false),"BN","NV");
    public AppointmentDetails moHuyLich(int id) => context.Read((d,s)=>
        kiemTraQuyenTrangThaiVaBR06(d,s,LichHen.layLichDeKiemTraQuyen(d,s.AppointmentScope(),id),true),"BN","NV");
    internal static AppointmentDetails kiemTraQuyenTrangThaiVaBR06(IClinicData d,AccessScope s,AppointmentDetails a,bool cancel)
    {
        if (cancel && a.Status=="Đã hủy") return a;
        if (!AppointmentReader.Model(a).coTheDoiHuy(d.UtcNow,s.Role=="NV"))
            throw new InvalidOperationException("Lịch không còn đủ điều kiện đổi/hủy.");
        return a;
    }
    internal static void kiemTraLyDoHoTroNeuLaNhanVien(AccessScope s,string reason)
    {
        if (s.Role=="NV" && string.IsNullOrWhiteSpace(reason)) throw new InvalidOperationException("Nhân viên cần nhập lý do hỗ trợ.");
    }
    internal static void kiemTraLuaChonVaLyDoHoTro(AccessScope s,AppointmentDetails a,int slot,string reason)
    {
        if (slot==a.Slot.maKhungGio) throw new InvalidOperationException("Khung đã chọn là khung hiện tại. Lịch được giữ nguyên.");
        kiemTraLyDoHoTroNeuLaNhanVien(s,reason);
    }
    public ChangeChoice deXuatDoiLich(int id,int slot,string reason,Guid key) => context.Read((d,s)=>
    {
        var a=kiemTraQuyenTrangThaiVaBR06(d,s,LichHen.layLichDeKiemTraQuyen(d,s.AppointmentScope(),id),false);
        kiemTraLuaChonVaLyDoHoTro(s,a,slot,reason);
        var row=d.Query("SlotDetail",("slot",slot)).First() ?? throw new InvalidOperationException("Khung giờ mới không tồn tại.");
        return new ChangeChoice(a,slot,reason.Trim(),key,row.Field<DateTime>("BatDau"),row.Field<DateTime>("KetThuc"));
    },"BN","NV");
    public ChangeChoice deXuatHuyLich(int id,string reason,Guid key) => context.Read((d,s)=>
    {
        var a=kiemTraQuyenTrangThaiVaBR06(d,s,LichHen.layLichDeKiemTraQuyen(d,s.AppointmentScope(),id),true);
        if (a.Status!="Đã hủy") kiemTraLyDoHoTroNeuLaNhanVien(s,reason);
        return new ChangeChoice(a,null,reason.Trim(),key);
    },"BN","NV");

    public int xacNhanDoiLich(ChangeChoice choice) => AppointmentChanges.Commit(context,choice,false);
    public int xacNhanHuyLich(ChangeChoice choice) => AppointmentChanges.Commit(context,choice,true);
}

internal static class AppointmentChanges
{
    internal static int Commit(ClinicContext context,ChangeChoice choice,bool cancel)
    {
        var result=context.Write((d,s)=>
        {
            var a=LichHen.layLichDeKiemTraQuyen(d,s.AppointmentScope(),choice.Original.Id);
            var op=cancel?"HUY":"DOI";
            var payload=JsonSerializer.Serialize(new {a.Id,old=choice.Original.Slot.maKhungGio,choice.NewSlot,choice.Reason,choice.NewStart,choice.NewEnd});
            var prior=RequestJournal.Find(d,s.AccountId,op,choice.Key,payload);
            if (prior.HasValue) return new AppointmentResult(prior.Value,null);
            if (cancel && a.Status=="Đã hủy") return new AppointmentResult(a.Id,null);
            if (a.Slot.maKhungGio!=choice.Original.Slot.maKhungGio || a.Slot.batDau!=choice.Original.Slot.batDau)
                throw new InvalidOperationException("Lịch đã thay đổi. Hãy làm mới.");
            DieuKhienLichHen.kiemTraQuyenTrangThaiVaBR06(d,s,a,cancel);
            AppointmentResult change;
            if (cancel)
            {
                DieuKhienLichHen.kiemTraLyDoHoTroNeuLaNhanVien(s,choice.Reason);
                change=LichHen.huyNeuDuQuyenVaBR06(d,s.AccountId,a,choice.Reason,s.Role=="NV");
            }
            else
            {
                int slot=choice.NewSlot ?? throw new InvalidOperationException("Chưa chọn giờ mới.");
                DieuKhienLichHen.kiemTraLuaChonVaLyDoHoTro(s,a,slot,choice.Reason);
                var next=DieuKhienDieuKienDat.kiemTraDieuKienDat(d,a.Patient,slot,a.Id);
                if (next.batDau!=choice.NewStart || next.ketThuc!=choice.NewEnd) throw new InvalidOperationException("Khung giờ mới đã thay đổi.");
                change=LichHen.doiLichChuyenChoVaGhiLichSuNeuHopLe(d,s.AccountId,a,next,choice.Reason,s.Role=="NV");
            }
            RequestJournal.Save(d,s.AccountId,op,"LichHen",a.Id,choice.Key,payload);
            return change;
        },"BN","NV");
        if (result.Event is int eventId) PostCommitNotice.Try(context,d=>
        {
            if (cancel) ThongBao.taoThongBaoHuyVaBoNhacChuaGui(d,eventId);
            else ThongBao.taoThongBaoDoiVaCapNhatNhac(d,eventId);
        });
        return result.Appointment;
    }
}
