using System.Data;
using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public sealed class DieuKhienLichLamViec(ClinicContext context)
{
    public QuyTacVaCa xemLichLamViec(string doctor,DateOnly start,DateOnly end) => context.Read((data,scope)=>
    {
        var allowed=new TaiKhoan(data).xacDinhPhamViTheoVaiTro(scope.Account(),new NghiepVuXem(doctor));
        if (allowed.Doctor==null) throw new UnauthorizedAccessException("Ngoài phạm vi được phép xem lịch.");
        return new LichLamViec(data).layQuyTacVaCaTheoNgay(new BacSi {maBacSi=allowed.Doctor}, start, end);
    },"QTV","BS");

    public (QuyTacVaCa View, DataTable History) xemLichCanDieuChinh(string doctor,DateOnly start,DateOnly end) =>
        context.Read((data,_) => (new LichLamViec(data).layQuyTacVaCaTheoNgay(new BacSi {maBacSi=doctor}, start, end),
            new LichHen(storage:data).layLichHenLienQuan(new BacSi {maBacSi=doctor}, start, end).Table),"QTV");

    public QuyTacVaCa xemCaVaKhungGioTheoNgay(string doctor,DateOnly day) => context.Read((data,_)=>
        new QuyTacVaCa(new DataTable(),new LichLamViec(data).layCaKhungGioVaTrangThai(new BacSi {maBacSi=doctor}, day).Table,"Chưa thiết lập ca trong ngày."),"QTV");

    public PhuongAnLich deXuatTaoLich(DuLieuLapLich request) => context.Read((data,scope)=>
    {
        if (request.Mode is not (ScheduleMode.Recurring or ScheduleMode.Supplement)) throw new InvalidOperationException("Chọn hình thức tạo lịch.");
        var prior=new LichLamViec(data).timKetQuaYeuCau(scope.Account(), request.RequestId.ToString("D"));
        if (prior!=null)
        {
            prior.KiemTraYeuCau(request);
            return new PhuongAnLich(request,"",$"Đã tạo lịch #{prior.Id}.",prior.Id);
        }
        var plan=new LichLamViec(data).lapPhuongAnTheoQuyUoc(new BacSi {maBacSi=request.Doctor}, request);
        kiemTraKhoangNgayHuuHanVaGioCa(data,request,plan.Additions);
        if (!new BacSi(data).kiemTraBacSiVaChuyenKhoaHoatDong(new BacSi {maBacSi=request.Doctor})) throw new InvalidOperationException("Bác sĩ hoặc chuyên khoa đã ngừng hoạt động.");
        new LichLamViec(data).kiemTraToanBoPhuongAn(plan).KiemTra();
        return plan;
    },"QTV");

    private static void kiemTraKhoangNgayHuuHanVaGioCa(IClinicData data,DuLieuLapLich r,IReadOnlyList<PlannedShift> shifts)
    {
        if (r.Start<DateOnly.FromDateTime(data.UtcNow.AddHours(7)) || shifts.Any(s=>s.Start<=data.UtcNow))
            throw new InvalidOperationException("Khoảng ngày có ca đã bắt đầu.");
        if (shifts.Count==0) throw new InvalidOperationException("Không có ngày khớp thứ đã chọn.");
    }
    public int xacNhanTaoLich(PhuongAnLich preview) => context.Write((data,scope)=>
        new LichLamViec(data).taoToanBoNeuConHopLe(preview, scope.Account(), preview.Request.RequestId.ToString("D")).Id,"QTV");

    public PhuongAnLich deXuatDieuChinh(DuLieuLapLich request) => context.Read((data,_)=>
    {
        var plan=request.Mode switch
        {
            ScheduleMode.ReplaceRule=>new LichLamViec(data).lapPhuongAnDinhKy(new QuyTacLich {maQuyTac=request.RuleId, maBacSi=request.Doctor}, request.Start, new(request)),
            ScheduleMode.Move=>new LichLamViec(data).lapPhuongAnMotNgay(new CaTheoNgay {maCaNgay=request.ShiftId, maBacSi=request.Doctor, ngayLamViec=request.Start}, new(request)),
            ScheduleMode.Extend=>new LichLamViec(data, request.RequestId).lapPhuongAnGiaHan(new QuyTacLich {maQuyTac=request.RuleId, maBacSi=request.Doctor}, request.End),
            ScheduleMode.Reopen=>new LichLamViec(data).lapPhuongAnMoLai(new(request)),
            _=>throw new InvalidOperationException("Chọn thao tác điều chỉnh.")
        };
        LichLamViec.kiemTraPhamViTrangThaiVaChongLan(plan).KiemTra();
        plan.CheckHistory(LichHen.xacDinhLichBiAnhHuong(plan));
        return plan;
    },"QTV");

    public int xacNhanDieuChinh(PhuongAnLich preview) => context.Write((data,scope)=>
        new LichLamViec(data).apDungToanBoNeuConHopLe(preview, scope.Account()).Id,"QTV");

    public PhuongAnLich deNghiDong(DuLieuLapLich request) => context.Read((data,_)=>
    {
        if (request.Mode!=ScheduleMode.Close) throw new InvalidOperationException("Chọn phạm vi đóng.");
        var scope=new PhamViDong(request);
        new LichLamViec(data).kiemTraPhamViThoiDiemVaTrangThai(scope,data.UtcNow).KiemTra();
        var plan=scope.Plan!;
        plan.CheckHistory(LichHen.layLichDangChiemTrongPhamVi(scope));
        return plan;
    },"QTV");

    public int xacNhanDongKhungGio(PhuongAnLich preview) => context.Write((data,scope)=>
        new LichLamViec(data).dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng(new(preview), scope.Account()).Id,"QTV");
}
