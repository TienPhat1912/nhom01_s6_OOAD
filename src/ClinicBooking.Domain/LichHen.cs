using System.Data;

namespace ClinicBooking.Domain;

public sealed class LichHen(KhungGio? currentSlot=null, IClinicData? storage=null) : StoredEntity(storage)
{
    public int maLichHen { get; set; }
    public int maBenhNhan { get; set; }
    public int maKhungGio { get; set; } = currentSlot?.maKhungGio ?? 0;
    public TrangThaiLichHen trangThai { get; set; }

    public bool coTheDoiHuy(DateTime luc,bool nhanVien) => currentSlot!=null && trangThai==TrangThaiLichHen.DaXacNhan &&
        (nhanVien ? luc<currentSlot.batDau : luc<=currentSlot.batDau.AddHours(-2));

    public void doiKhungGio(KhungGio moi)
    {
        if (trangThai!=TrangThaiLichHen.DaXacNhan) throw new InvalidOperationException("Chỉ đổi lịch đã xác nhận.");
        currentSlot=moi; maKhungGio=moi.maKhungGio;
    }

    public void huy()
    {
        if (trangThai!=TrangThaiLichHen.DaXacNhan) throw new InvalidOperationException("Chỉ hủy lịch đã xác nhận.");
        trangThai=TrangThaiLichHen.DaHuy;
    }

    public void tiepNhan(DateTime luc)
    {
        if (currentSlot==null || trangThai!=TrangThaiLichHen.DaXacNhan || luc.AddHours(7).Date!=currentSlot.batDau.AddHours(7).Date || luc>=currentSlot.ketThuc)
            throw new InvalidOperationException("Chỉ tiếp nhận lịch đã xác nhận trong ngày khám, trước khi kết thúc khung.");
        trangThai=TrangThaiLichHen.DaTiepNhan;
    }

    public void ghiNhanKhongDen(DateTime luc)
    {
        if (currentSlot==null || luc<currentSlot.ketThuc || trangThai!=TrangThaiLichHen.DaXacNhan)
            throw new InvalidOperationException("Chỉ ghi Không đến cho lịch đã xác nhận từ giờ kết thúc.");
        trangThai=TrangThaiLichHen.KhongDen;
    }

    public EntityRows<LichHen> timLichTheoPhamViVaTieuChi(PhamViTruyCap phamVi,TieuChiXemLich tieuChi) =>
        AppointmentReader.Visits(AppointmentReader.List(Data,phamVi,tieuChi.Start,tieuChi.End,tieuChi.Status,""));

    public EntityRows<LichHen> timLichTrongPhamViCongViec(PhamViTruyCap phamVi,string tuKhoa,KhoangNgay? khoangNgay) =>
        AppointmentReader.Visits(AppointmentReader.List(Data,phamVi,khoangNgay?.Start,khoangNgay?.End,"",tuKhoa));

    public ChiTietLichHen? layChiTietVaTrangThaiHienTai(LichHen lichHen, PhamViTruyCap phamVi) => AppointmentReader.Detail(Data,phamVi,lichHen.maLichHen);

    public ChiTietLichHen? layLichDeKiemTraQuyen(LichHen lichHen, PhamViTruyCap phamVi) => AppointmentReader.Detail(Data,phamVi,lichHen.maLichHen);

    public KetQuaCapNhatLich doiLichChuyenChoVaGhiLichSuNeuHopLe(LichHen lichHen,KhungGio khungMoi,TaiKhoan nguoiThucHien,string? lyDo)
    {
        var scope=AppointmentReader.WriteScope(Data,nguoiThucHien);
        var a=layLichDeKiemTraQuyen(lichHen,scope).Require();
        if (khungMoi.maKhungGio==a.Slot.maKhungGio) return new(a.Id,null,a.Status);
        AppointmentReader.RequireReason(scope,lyDo);
        int slotId=khungMoi.maKhungGio;
        var (slot,_)=BookingAvailability.Check(Data,a.Patient,slotId,a.Id);
        if (slot.batDau!=khungMoi.batDau || slot.ketThuc!=khungMoi.ketThuc) throw new InvalidOperationException("Khung giờ mới đã thay đổi.");
        var model=AppointmentReader.Model(a);
        if (!model.coTheDoiHuy(Data.UtcNow,scope.Role=="NV") || !slot.chuaBatDau(Data.UtcNow)) throw new InvalidOperationException("Thời hạn đổi lịch đã hết.");
        model.doiKhungGio(slot);
        return AppointmentWriter.Save(Data,model,nguoiThucHien.maTaiKhoan,"DOI",a.Slot,lyDo??"");
    }

    public KetQuaCapNhatLich huyNeuDuQuyenVaBR06(LichHen lichHen,TaiKhoan nguoiThucHien,string? lyDo)
    {
        var scope=AppointmentReader.WriteScope(Data,nguoiThucHien);
        var a=layLichDeKiemTraQuyen(lichHen,scope).Require();
        if (a.Status=="Đã hủy") return new(a.Id,null,a.Status);
        AppointmentReader.RequireReason(scope,lyDo);
        var model=AppointmentReader.Model(a);
        if (!model.coTheDoiHuy(Data.UtcNow,scope.Role=="NV")) throw new InvalidOperationException("Lịch không còn đủ điều kiện hủy.");
        model.huy();
        return AppointmentWriter.Save(Data,model,nguoiThucHien.maTaiKhoan,"HUY",a.Slot,lyDo??"");
    }

    public bool kiemTraLichDangChiemKhungGio(KhungGio khungGio,int? maLichLoaiTru)
        =>
        Data.Query("SlotOccupant",("slot",khungGio.maKhungGio),("exclude",maLichLoaiTru??0)).Rows.Count!=0;

    public bool kiemTraGiaoNhau(BenhNhan benhNhan,KhungGio khungGio,int? maLichLoaiTru)
        =>
        Data.Query("PatientOverlap",("patient",benhNhan.maBenhNhan),("start",khungGio.batDau),("end",khungGio.ketThuc),("exclude",maLichLoaiTru??0)).Rows.Count!=0;

    public int? timKetQuaYeuCauDat(TaiKhoan nguoiThucHien,string maYeuCau) =>
        RequestJournal.Find(Data,nguoiThucHien.maTaiKhoan,"DAT",Guid.Parse(maYeuCau));

    public KetQuaDatLich datLichVaChiemChoNeuConHopLe(BenhNhan benhNhan,KhungGio khungGio,TaiKhoan nguoiThucHien,string maYeuCau)
    {
        int patient=benhNhan.maBenhNhan, slotId=khungGio.maKhungGio, account=nguoiThucHien.maTaiKhoan;
        var scope=AppointmentReader.WriteScope(Data,nguoiThucHien);
        if (scope.Role=="BN" && scope.Patient!=patient) throw new UnauthorizedAccessException("Chỉ được đặt cho hồ sơ của mình.");
        var key=Guid.Parse(maYeuCau);
        var payload=$"{patient}/{slotId}";
        if (timKetQuaYeuCauDat(nguoiThucHien,maYeuCau) is int saved)
        {
            RequestJournal.Find(Data,account,"DAT",key,payload);
            return new(saved,null);
        }
        var (slot,_)=BookingAvailability.Check(Data,patient,slotId,null);
        if (slot.batDau!=khungGio.batDau || slot.ketThuc!=khungGio.ketThuc || !slot.chuaBatDau(Data.UtcNow))
            throw new InvalidOperationException("Giờ khám đã thay đổi. Vui lòng chọn lại.");
        var appointment=new LichHen(slot) {maBenhNhan=patient,trangThai=TrangThaiLichHen.DaXacNhan};
        appointment.maLichHen=Data.Query("Book",("patient",patient),("slot",slotId),("status",appointment.trangThai.ToText())).Rows[0].Field<int>("MaLichHen");
        var change=AppointmentHistory.Save(Data,appointment,account,"DAT",null,null);
        RequestJournal.Save(Data,account,"DAT","LichHen",appointment.maLichHen,key,payload);
        return new(appointment.maLichHen,change);
    }

    public EntityRows<LichHen> xacDinhLichBiAnhHuongBoiBacSi(BacSi bacSi) =>
        AppointmentReader.Visits(CatalogRules.Appointments(Data,bacSi.maBacSi,null));

    public EntityRows<LichHen> xacDinhLichBiAnhHuongBoiChuyenKhoa(ChuyenKhoa chuyenKhoa) =>
        AppointmentReader.Visits(CatalogRules.Appointments(Data,null,chuyenKhoa.maChuyenKhoa));

    public IReadOnlyList<LichHen> layLichHenConHieuLuc(BacSi bacSi,DateOnly ngay) =>
        AppointmentReader.Visits(Data.Query("OccupiedSlots",("doctor",bacSi.maBacSi),("day",ngay)));

    public ChiTietLichHen? layLichVaTrangThaiHienTai(LichHen lichHen, PhamViTruyCap phamVi) => AppointmentReader.Detail(Data,phamVi,lichHen.maLichHen);

    public TrangThaiVaGioKetThuc? layTrangThaiVaGioKetThuc(LichHen lichHen, PhamViTruyCap phamVi) => AppointmentReader.Detail(Data,phamVi,lichHen.maLichHen) is {} detail ? new(detail) : null;

    public KetQuaCapNhatLich tiepNhanNeuVanDuDieuKien(LichHen lichHen,TaiKhoan nguoiThucHien,DateTime thoiDiem)
    {
        var scope=AppointmentReader.WriteScope(Data,nguoiThucHien,true);
        var a=layLichDeKiemTraQuyen(lichHen,scope).Require();
        if (a.Status=="Đã tiếp nhận") return new(a.Id,null,a.Status);
        var model=AppointmentReader.Model(a);model.tiepNhan(thoiDiem);
        var result=AppointmentWriter.Save(Data,model,nguoiThucHien.maTaiKhoan,"TIEPNHAN",a.Slot,"");
        AppointmentWriter.StopReminders(Data,a.Id);
        return result;
    }

    public KetQuaCapNhatLich ghiKhongDenNeuVanDuDieuKien(LichHen lichHen,TaiKhoan nguoiThucHien,DateTime thoiDiem)
    {
        var scope=AppointmentReader.WriteScope(Data,nguoiThucHien,true);
        var a=layLichDeKiemTraQuyen(lichHen,scope).Require();
        if (a.Status=="Không đến") return new(a.Id,null,a.Status);
        var model=AppointmentReader.Model(a);model.ghiNhanKhongDen(thoiDiem);
        var result=AppointmentWriter.Save(Data,model,nguoiThucHien.maTaiKhoan,"KHONGDEN",a.Slot,"");
        AppointmentWriter.StopReminders(Data,a.Id);
        return result;
    }

    public static EntityRows<LichHen> xacDinhLichBiAnhHuong(PhuongAnLich phuongAn) =>
        AppointmentReader.Visits(phuongAn.Affected);

    public static EntityRows<LichHen> layLichDangChiemTrongPhamVi(PhamViDong phamViDong) =>
        AppointmentReader.Visits(phamViDong.Plan?.Affected ?? throw new InvalidOperationException("Cần kiểm tra phạm vi đóng."));

    public EntityRows<LichHen> layLichHenLienQuan(BacSi bacSi,DateOnly tuNgay,DateOnly denNgay) =>
        AppointmentReader.Visits(Data.Query("ScheduleHistory",("doctor",bacSi.maBacSi),("start",tuNgay),("end",denNgay)));

}
