namespace ClinicBooking.Domain;

public sealed class LichNhac
{
    public int maSuKien { get; set; }
    public DateTime thoiDiemNhac { get; set; }
    public string trangThaiNhac { get; set; } = string.Empty;

    public bool denHan(DateTime luc) => trangThaiNhac=="CHO" && luc>=thoiDiemNhac;

    public void ngungNhac() { if (trangThaiNhac=="CHO") trangThaiNhac="DA_NGUNG"; }

    public void danhDauDaTaoThongBao() => trangThaiNhac="DA_TAO";
}
