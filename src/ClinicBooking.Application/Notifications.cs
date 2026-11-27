using System.Data;
using System.Data.Common;
using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public sealed class DieuKhienThongBao(ClinicContext context)
{
    private static int xacDinhTaiKhoanBenhNhanDangNhap(AccessScope s) =>
        s.Role=="BN" && s.PatientId.HasValue?s.AccountId:throw new UnauthorizedAccessException("Cần hồ sơ bệnh nhân.");
    public DataTable xemDanhSachThongBao() => context.Read((d,s)=>
        ThongBao.layThongBaoTheoChuSoHuuVaThoiGian(d,xacDinhTaiKhoanBenhNhanDangNhap(s)),"BN");
    private static void kiemTraThongBaoThuocTaiKhoanDangNhap(int? owner,AccessScope s)
    {
        if (owner!=s.AccountId) throw new UnauthorizedAccessException("Không thể xem thông báo này.");
    }
    public DataRow xemThongBao(int id) => context.Read((d,s)=>
    {
        var owner=ThongBao.layThongTinChuSoHuu(d,id);
        kiemTraThongBaoThuocTaiKhoanDangNhap(owner,s);
        return ThongBao.layNoiDungVaThoiDiemTao(d,id,s.AccountId);
    },"BN");
}
public sealed class NotificationWorker(IClinicStore store)
{
    public int Scan() => store.Write(NotificationDelivery.Scan);
    public async Task Run(CancellationToken stop)
    {
        using var timer=new PeriodicTimer(TimeSpan.FromSeconds(15));
        try
        {
            do
            {
                try { while (!stop.IsCancellationRequested && Scan()>=50) {await Task.Yield();} }
                catch (Exception e) when(e is DbException or InvalidOperationException) {System.Diagnostics.Trace.TraceWarning("Quét thông báo: {0}",e.GetType().Name);}
            } while(await timer.WaitForNextTickAsync(stop));
        }
        catch(OperationCanceledException) when(stop.IsCancellationRequested) { }
    }
}
