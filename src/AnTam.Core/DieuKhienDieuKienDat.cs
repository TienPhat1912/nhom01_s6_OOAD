namespace AnTam;

internal static class DieuKhienDieuKienDat
{
    internal static void kiemTraDieuKienDat(Store s, BenhNhan patient, int slot, int? skip)
    {
        var info = LichLamViec.kiemTraCaTheoNgayVaTrangThaiKhungGio(s, slot);
        if (info == null) throw new NghiepVuException("Khung giờ không tồn tại.");
        var shift = new KhungGio(info.MaKhungGio, info.MaCaNgay, info.BatDau, info.KetThuc,
            info.CaDangMo, info.KhungDangMo, false, info.MaBacSi);
        var state = BacSi.kiemTraHoatDongBacSiVaKhoa(s, shift.BacSi);
        if (!state.ThanhCong || state.LayGiaTri() is not { BacSiHoatDong: true, ChuyenKhoaHoatDong: true })
            throw new NghiepVuException("Bác sĩ hoặc chuyên khoa không còn nhận lịch ở khung này.");
        if (!shift.CaMo || !shift.kiemTraMoVaChuaBatDau(s.UtcNow()).Dat)
            throw new NghiepVuException("Khung đã đóng hoặc đã đến giờ bắt đầu.");
        if (LichHen.kiemTraLichDangChiemKhungGio(s, slot, skip))
            throw new NghiepVuException("Khung giờ vừa được đặt. Vui lòng chọn giờ khác.");
        if (LichHen.kiemTraGiaoNhau(s, patient, shift, skip))
            throw new NghiepVuException("Người khám đã có lịch giao giờ.");
    }
}
