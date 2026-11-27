using System.Data;

namespace ClinicBooking.Domain;

public static partial class LichLamViec
{
    public static ScheduleEngine lapPhuongAnDinhKy(IClinicData data,ScheduleRequest r) => ScheduleEngine.Adjust(data,r);
    public static ScheduleEngine lapPhuongAnMotNgay(IClinicData data,ScheduleRequest r) => ScheduleEngine.Adjust(data,r);
    public static ScheduleEngine lapPhuongAnGiaHan(IClinicData data,ScheduleRequest r) => ScheduleEngine.Adjust(data,r);
    public static ScheduleEngine lapPhuongAnMoLai(IClinicData data,ScheduleRequest r) => ScheduleEngine.Adjust(data,r);
    public static void kiemTraPhamViTrangThaiVaChongLan(IClinicData data,ScheduleRequest r) =>
        BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(data,r.Doctor);
    public static int apDungToanBoNeuConHopLe(IClinicData data,int account,SchedulePreview preview) =>
        ScheduleEngine.Commit(data,account,preview);
    public static ScheduleEngine kiemTraPhamViThoiDiemVaTrangThai(IClinicData data,ScheduleRequest r) => ScheduleEngine.Adjust(data,r);
    public static int dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng(IClinicData data,int account,SchedulePreview preview) =>
        ScheduleEngine.Commit(data,account,preview);
}
public sealed partial class LichHen
{
    public static void xacDinhLichBiAnhHuong(ScheduleEngine plan) => plan.CheckHistory(plan.History());
    public static void layLichDangChiemTrongPhamVi(ScheduleEngine plan) => plan.CheckHistory(plan.History());
}
