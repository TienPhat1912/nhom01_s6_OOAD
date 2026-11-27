using System.Data;
using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public sealed class DieuKhienLichLamViec(ClinicContext context)
{
    public ScheduleView xemLichLamViec(string doctor,DateOnly start,DateOnly end) => context.Read((data,scope)=>
    {
        var allowed=TaiKhoan.xacDinhPhamViTheoVaiTro(scope.Role,scope.DoctorId,doctor);
        return LichLamViec.layQuyTacVaCaTheoNgay(data,allowed,start,end);
    },"QTV","BS");

    public (ScheduleView View, DataTable History) xemLichCanDieuChinh(string doctor,DateOnly start,DateOnly end) =>
        context.Read((data,_) => (LichLamViec.layQuyTacVaCaTheoNgay(data,doctor,start,end),
            LichHen.layLichHenLienQuan(data,doctor,start,end)),"QTV");

    public ScheduleView xemCaVaKhungGioTheoNgay(string doctor,DateOnly day) => context.Read((data,_)=>
        LichLamViec.layCaKhungGioVaTrangThai(data,doctor,day,day),"QTV");

    public SchedulePreview deXuatTaoLich(ScheduleRequest request) => context.Read((data,scope)=>
    {
        if (request.Mode is not (ScheduleMode.Recurring or ScheduleMode.Supplement)) throw new InvalidOperationException("Chọn hình thức tạo lịch.");
        var prior=LichLamViec.timKetQuaYeuCau(data,scope.AccountId,request);
        if (prior!=null) return new SchedulePreview(request,"",$"Đã tạo lịch #{prior}.",prior);
        var shifts=LichLamViec.lapPhuongAnTheoQuyUoc(request);
        kiemTraKhoangNgayHuuHanVaGioCa(data,request,shifts);
        BacSi.kiemTraBacSiVaChuyenKhoaHoatDong(data,request.Doctor);
        return LichLamViec.kiemTraToanBoPhuongAn(data,request,shifts);
    },"QTV");

    private static void kiemTraKhoangNgayHuuHanVaGioCa(IClinicData data,ScheduleRequest r,List<PlannedShift> shifts)
    {
        if (r.Start<DateOnly.FromDateTime(data.UtcNow.AddHours(7)) || shifts.Any(s=>s.Start<=data.UtcNow))
            throw new InvalidOperationException("Khoảng ngày có ca đã bắt đầu.");
        if (shifts.Count==0) throw new InvalidOperationException("Không có ngày khớp thứ đã chọn.");
    }
    public int xacNhanTaoLich(SchedulePreview preview) => context.Write((data,scope)=>
        LichLamViec.taoToanBoNeuConHopLe(data,scope.AccountId,preview),"QTV");

    public SchedulePreview deXuatDieuChinh(ScheduleRequest request) => context.Read((data,_)=>
    {
        var plan=request.Mode switch
        {
            ScheduleMode.ReplaceRule=>LichLamViec.lapPhuongAnDinhKy(data,request),
            ScheduleMode.Move=>LichLamViec.lapPhuongAnMotNgay(data,request),
            ScheduleMode.Extend=>LichLamViec.lapPhuongAnGiaHan(data,request),
            ScheduleMode.Reopen=>LichLamViec.lapPhuongAnMoLai(data,request),
            _=>throw new InvalidOperationException("Chọn thao tác điều chỉnh.")
        };
        LichLamViec.kiemTraPhamViTrangThaiVaChongLan(data,request);
        LichHen.xacDinhLichBiAnhHuong(plan);
        return plan.Preview();
    },"QTV");

    public int xacNhanDieuChinh(SchedulePreview preview) => context.Write((data,scope)=>
        LichLamViec.apDungToanBoNeuConHopLe(data,scope.AccountId,preview),"QTV");

    public SchedulePreview deNghiDong(ScheduleRequest request) => context.Read((data,_)=>
    {
        if (request.Mode!=ScheduleMode.Close) throw new InvalidOperationException("Chọn phạm vi đóng.");
        var plan=LichLamViec.kiemTraPhamViThoiDiemVaTrangThai(data,request);
        LichHen.layLichDangChiemTrongPhamVi(plan);
        return plan.Preview();
    },"QTV");

    public int xacNhanDongKhungGio(SchedulePreview preview) => context.Write((data,scope)=>
        LichLamViec.dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng(data,scope.AccountId,preview),"QTV");
}
