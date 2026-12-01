using System.Data;
using System.Text.Json;
using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public static class AccessMapping
{
    public static TaiKhoan Account(this AccessScope s) => new() {maTaiKhoan=s.AccountId,maVaiTro=s.Role};
    public static PhamViTruyCap PhamViTruyCap(this AccessScope s) => new(s.Role,s.PatientId,s.DoctorId);
}
public sealed class DieuKhienLichHen(ClinicContext context)
{
    public DataTable xemDanhSachLichHen(DateOnly start,DateOnly end,string status) => context.Read((d,s)=>
    {
        var scope=new TaiKhoan(d).xacDinhPhamViTheoVaiTro(s.Account(), new NghiepVuXem());
        return new LichHen(storage:d).timLichTheoPhamViVaTieuChi(scope, new(start,end,status)).Table;
    },"BN","NV","BS");
    public ChiTietLichHen xemChiTiet(int id) => context.Read((d,s)=>
    {
        kiemTraQuyenXemLich(d,s,id);
        var a=new LichHen(storage:d).layChiTietVaTrangThaiHienTai(new LichHen {maLichHen=id}, s.PhamViTruyCap()).Require();
        return xacDinhThaoTacTheoVaiTroVaBR06(d,s,a);
    },"BN","NV","BS");
    private static void kiemTraQuyenXemLich(IClinicData d,AccessScope s,int id) => AppointmentReader.Detail(d,s.PhamViTruyCap(),id).Require();
    private static ChiTietLichHen xacDinhThaoTacTheoVaiTroVaBR06(IClinicData d,AccessScope s,ChiTietLichHen a) =>
        a with {CanChange=s.Role!="BS" && AppointmentReader.Model(a).coTheDoiHuy(d.UtcNow,s.Role=="NV")};
    public DataTable traCuuLichHen(DateOnly start,DateOnly end,string term) => context.Read((d,s)=>
        new LichHen(storage:d).timLichTrongPhamViCongViec(s.PhamViTruyCap(), term, new(start,end)).Table,"NV");
    public ChiTietLichHen xemLichDaChon(int id) => context.Read((d,s)=>
        xacDinhThaoTacHopLeTheoTrangThai(d,s,new LichHen(storage:d).layChiTietVaTrangThaiHienTai(new LichHen {maLichHen=id}, s.PhamViTruyCap()).Require()),"NV");
    private static ChiTietLichHen xacDinhThaoTacHopLeTheoTrangThai(IClinicData d,AccessScope s,ChiTietLichHen a) =>
        xacDinhThaoTacTheoVaiTroVaBR06(d,s,a);

    public ChiTietLichHen moDoiLich(int id) => context.Read((d,s)=>
        kiemTraQuyenTrangThaiVaBR06(d,s,new LichHen(storage:d).layLichDeKiemTraQuyen(new LichHen {maLichHen=id}, s.PhamViTruyCap()).Require(),false),"BN","NV");
    public ChiTietLichHen moHuyLich(int id) => context.Read((d,s)=>
        kiemTraQuyenTrangThaiVaBR06(d,s,new LichHen(storage:d).layLichDeKiemTraQuyen(new LichHen {maLichHen=id}, s.PhamViTruyCap()).Require(),true),"BN","NV");
    internal static ChiTietLichHen kiemTraQuyenTrangThaiVaBR06(IClinicData d,AccessScope s,ChiTietLichHen a,bool cancel)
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
    internal static void kiemTraLuaChonVaLyDoHoTro(AccessScope s,ChiTietLichHen a,int slot,string reason)
    {
        if (slot==a.Slot.maKhungGio) throw new InvalidOperationException("Khung đã chọn là khung hiện tại. Lịch được giữ nguyên.");
        kiemTraLyDoHoTroNeuLaNhanVien(s,reason);
    }
    public ChangeChoice deXuatDoiLich(int id,int slot,string reason,Guid key) => context.Read((d,s)=>
    {
        var a=kiemTraQuyenTrangThaiVaBR06(d,s,new LichHen(storage:d).layLichDeKiemTraQuyen(new LichHen {maLichHen=id}, s.PhamViTruyCap()).Require(),false);
        kiemTraLuaChonVaLyDoHoTro(s,a,slot,reason);
        var (next,_)=DieuKhienDieuKienDat.kiemTraDieuKienDat(d,a.Patient,slot,a.Id);
        return new ChangeChoice(a,slot,reason.Trim(),key,next.batDau,next.ketThuc);
    },"BN","NV");
    public ChangeChoice deXuatHuyLich(int id,string reason,Guid key) => context.Read((d,s)=>
    {
        var a=kiemTraQuyenTrangThaiVaBR06(d,s,new LichHen(storage:d).layLichDeKiemTraQuyen(new LichHen {maLichHen=id}, s.PhamViTruyCap()).Require(),true);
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
        ThongBao? notice=null;
        var result=context.Write((d,s)=>
        {
            var a=new LichHen(storage:d).layLichDeKiemTraQuyen(new LichHen {maLichHen=choice.Original.Id}, s.PhamViTruyCap()).Require();
            var op=cancel?"HUY":"DOI";
            var payload=JsonSerializer.Serialize(new {a.Id,old=choice.Original.Slot.maKhungGio,choice.NewSlot,choice.Reason,choice.NewStart,choice.NewEnd});
            var prior=RequestJournal.Find(d,s.AccountId,op,choice.Key,payload);
            if (prior.HasValue) return new KetQuaCapNhatLich(prior.Value,null,a.Status);
            if (cancel && a.Status=="Đã hủy") return new LichHen(storage:d).huyNeuDuQuyenVaBR06(new LichHen {maLichHen=a.Id}, s.Account(), choice.Reason);
            if (a.Slot.maKhungGio!=choice.Original.Slot.maKhungGio || a.Slot.batDau!=choice.Original.Slot.batDau || a.Slot.ketThuc!=choice.Original.Slot.ketThuc)
                throw new InvalidOperationException("Lịch đã thay đổi. Hãy làm mới.");
            DieuKhienLichHen.kiemTraQuyenTrangThaiVaBR06(d,s,a,cancel);
            KetQuaCapNhatLich change;
            if (cancel)
            {
                DieuKhienLichHen.kiemTraLyDoHoTroNeuLaNhanVien(s,choice.Reason);
                change=new LichHen(storage:d).huyNeuDuQuyenVaBR06(new LichHen {maLichHen=a.Id}, s.Account(), choice.Reason);
            }
            else
            {
                int slot=choice.NewSlot ?? throw new InvalidOperationException("Chưa chọn giờ mới.");
                DieuKhienLichHen.kiemTraLuaChonVaLyDoHoTro(s,a,slot,choice.Reason);
                change=new LichHen(storage:d).doiLichChuyenChoVaGhiLichSuNeuHopLe(new LichHen {maLichHen=a.Id}, new KhungGio {maKhungGio=slot,batDau=choice.NewStart!.Value,ketThuc=choice.NewEnd!.Value}, s.Account(), choice.Reason);
            }
            RequestJournal.Save(d,s.AccountId,op,"LichHen",a.Id,choice.Key,payload);
            if (change.Event is not int id) return change;
            var notices=new ThongBao(d,deliver:n=>notice=n);
            var item=new SuKienLichHen {maSuKien=id};
            if (cancel) notices.taoThongBaoHuyVaBoNhacChuaGui(item);
            else notices.taoThongBaoDoiVaCapNhatNhac(item);
            return change;
        },"BN","NV");
        PostCommitNotice.Try(context,notice);
        return result.Appointment;
    }
}
