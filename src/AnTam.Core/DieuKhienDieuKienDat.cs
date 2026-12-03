namespace AnTam;

internal static class DieuKhienDieuKienDat
{
    internal static void kiemTraDieuKienDat(Store s, int patient, int slot, int? skip)
    {
        var shift = LichLamViec.kiemTraCaTheoNgayVaTrangThaiKhungGio(s, slot);
        if (shift == null) throw new NghiepVuException("Khung giờ không tồn tại.");
        var state = BacSi.kiemTraHoatDongBacSiVaKhoa(s, shift.BacSi);
        if (!state.BacSi || !state.ChuyenKhoa)
            throw new NghiepVuException("Bác sĩ hoặc chuyên khoa không còn nhận lịch ở khung này.");
        if (!shift.CaMo || !shift.kiemTraMoVaChuaBatDau(s.UtcNow()))
            throw new NghiepVuException("Khung đã đóng hoặc đã đến giờ bắt đầu.");
        if (LichHen.kiemTraLichDangChiemKhungGio(s, slot, skip))
            throw new NghiepVuException("Khung giờ vừa được đặt. Vui lòng chọn giờ khác.");
        if (LichHen.kiemTraGiaoNhau(s, patient, slot, skip))
            throw new NghiepVuException("Người khám đã có lịch giao giờ.");
    }
}
