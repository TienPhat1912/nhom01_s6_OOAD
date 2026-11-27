using System.Data;
using System.Data.Common;
using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public static class DieuKhienDieuKienDat
{
    public static KhungGio kiemTraDieuKienDat(IClinicData data,int benhNhan,int khungGio,int? maLichLoaiTru)
    {
        BacSi.kiemTraHoatDongBacSiVaKhoa(data,khungGio);
        var slot=LichLamViec.kiemTraCaTheoNgayVaTrangThaiKhungGio(data,khungGio);
        LichHen.kiemTraLichDangChiemKhungGio(data,khungGio,maLichLoaiTru);
        LichHen.kiemTraGiaoNhau(data,benhNhan,slot,maLichLoaiTru);
        return slot;
    }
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
        var chosen=d.Query("SlotDetail",("slot",slot)).First() ?? throw new InvalidOperationException("Khung giờ không tồn tại.");
        return new BookingChoice(new(patient,slot,key),person.Field<string>("HoTen")!,chosen.Field<string>("BacSi")!,
            chosen.Field<DateTime>("BatDau"),chosen.Field<DateTime>("KetThuc"));
    },"BN","NV");

    public int xacNhanDatLich(BookingChoice choice)
    {
        var r=choice.Request;
        var result=context.Write((d,s)=>
        {
            kiemTraHoSoVaPhamViTheoVaiTro(d,s,r.Patient);
            var replay=LichHen.timKetQuaYeuCauDat(d,s.AccountId,r);
            if (replay!=null) return new AppointmentResult(replay.Value,null);
            var slot=DieuKhienDieuKienDat.kiemTraDieuKienDat(d,r.Patient,r.Slot,null);
            if (slot.batDau!=choice.Start || slot.ketThuc!=choice.End) throw new InvalidOperationException("Giờ khám đã thay đổi. Vui lòng chọn lại.");
            return LichHen.datLichVaChiemChoNeuConHopLe(d,s.AccountId,r,slot);
        },"BN","NV");
        if (result.Event is int eventId)
            PostCommitNotice.Try(context,d=>ThongBao.taoXacNhanVaLapNhacTheoBR10(d,eventId));
        return result.Appointment;
    }
}

internal static class PostCommitNotice
{
    internal static void Try(ClinicContext context,Action<IClinicData> deliver)
    {
        // The committed event remains available for the notification worker to retry.
        try { context.Write((d,_)=> { deliver(d); return true; },"BN","NV"); }
        catch (Exception ex) when (ex is DbException or InvalidOperationException or UnauthorizedAccessException)
        { System.Diagnostics.Trace.TraceWarning("Thông báo đang chờ xử lý lại."); }
    }
}
