namespace ClinicBooking.Domain;

public sealed class QuyTacLich
{
    public int maQuyTac { get; set; }
    public string maBacSi { get; set; } = string.Empty;
    public DateOnly tuNgay { get; set; }
    public DateOnly denNgay { get; set; }
    public bool dangApDung { get; set; }

    public bool khopNgay(DateOnly ngay) => ngay>=tuNgay && ngay<=denNgay;

    public void themMauLap(MauLapTuan mau)
    {
        if (mau.thuTrongTuan is <1 or >7 || mau.maCa is not ("SANG" or "CHIEU"))
            throw new ArgumentException("Mẫu thứ hoặc ca không hợp lệ.");
        mau.maQuyTac=maQuyTac;
    }

    public void giaHan(DateOnly denNgayMoi)
    {
        if (!dangApDung || denNgayMoi<=denNgay) throw new InvalidOperationException("Ngày gia hạn phải muộn hơn ngày kết thúc hiện tại.");
        denNgay=denNgayMoi;
    }

    public void ngungApDung() => dangApDung=false;
}
