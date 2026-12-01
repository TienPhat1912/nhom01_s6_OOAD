using System.Data;
using System.Data.Common;
using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public static class DieuKhienDieuKienDat
{
    public static (KhungGio Slot,string Doctor) kiemTraDieuKienDat(IClinicData data,int benhNhan,int khungGio,int? maLichLoaiTru) =>
        BookingAvailability.Check(data,benhNhan,khungGio,maLichLoaiTru);
}

public sealed class DieuKhienDatLich(ClinicContext context)
{
    public DataRow layHoSoBenhNhanDangNhap() => context.Read((d,s)=>ganBenhNhanTuTaiKhoanDangNhap(d,s),"BN");
    private static DataRow ganBenhNhanTuTaiKhoanDangNhap(IClinicData d,AccessScope s) =>
        d.Query("PatientById",("patient",s.PatientId??0)).First() ?? throw new InvalidOperationException("Tài khoản chưa có hồ sơ bệnh nhân.");
    public DataTable xacDinhBenhNhan(string keyword) => context.Read((d,_)=>kiemTraBenhNhanDuocChon(d,keyword),"NV");
    private static DataTable kiemTraBenhNhanDuocChon(IClinicData d,string keyword) => d.Query("FindPatient",("term",keyword.Trim()));
    public DataRow kiemTraBenhNhanDatLich(int patient) => context.Read((d,s)=>kiemTraHoSoVaPhamViTheoVaiTro(d,s,patient),"BN","NV");
    private static DataRow kiemTraHoSoVaPhamViTheoVaiTro(IClinicData d,AccessScope s,int patient)
    {
        if (s.Role=="BN" && s.PatientId!=patient) throw new UnauthorizedAccessException("Chỉ được đặt cho hồ sơ của mình.");
        return d.Query("PatientById",("patient",patient)).First() ?? throw new InvalidOperationException("Chưa xác định đúng bệnh nhân.");
    }

    public BookingChoice xemTomTatDatLich(int patient,int slot,Guid key) => context.Read((d,s)=>
    {
        var person=kiemTraHoSoVaPhamViTheoVaiTro(d,s,patient);
        var (chosen,doctor)=DieuKhienDieuKienDat.kiemTraDieuKienDat(d,patient,slot,null);
        return new BookingChoice(new(patient,slot,key),person.Field<string>("HoTen")!,doctor,chosen.batDau,chosen.ketThuc);
    },"BN","NV");

    public int xacNhanDatLich(BookingChoice choice)
    {
        var r=choice.Request;
        ThongBao? notice=null;
        var result=context.Write((d,s)=>
        {
            kiemTraHoSoVaPhamViTheoVaiTro(d,s,r.Patient);
            var patient=new BenhNhan {maBenhNhan=r.Patient};
            var slot=new KhungGio {maKhungGio=r.Slot,batDau=choice.Start,ketThuc=choice.End};
            var saved=new LichHen(storage:d).datLichVaChiemChoNeuConHopLe(patient,slot,s.Account(),r.Key.ToString("D"));
            if (saved.Event is int id) new ThongBao(d,deliver:n=>notice=n).taoXacNhanVaLapNhacTheoBR10(new SuKienLichHen {maSuKien=id});
            return saved;
        },"BN","NV");
        PostCommitNotice.Try(context,notice);
        return result.Appointment;
    }
}

internal static class PostCommitNotice
{
    internal static void Try(ClinicContext context,ThongBao? notice)
    {
        if (notice==null) return;
        // The committed event remains available for the notification worker to retry.
        try { context.Write((d,_)=> { EventNotices.Save(d,notice); return true; },"BN","NV"); }
        catch (Exception ex) when (ex is DbException or InvalidOperationException or UnauthorizedAccessException)
        { System.Diagnostics.Trace.TraceWarning("Thông báo đang chờ xử lý lại."); }
    }
}
