namespace ClinicBooking.Domain;

public sealed class CaTheoNgay
{
    public int maCaNgay { get; set; }
    public string maBacSi { get; set; } = string.Empty;
    public int? maQuyTacNguon { get; set; }
    public DateOnly ngayLamViec { get; set; }
    public string maCa { get; set; } = string.Empty;
    public DateTime batDau { get; set; }
    public DateTime ketThuc { get; set; }
    public bool dangMo { get; set; }
    public bool daChinhRieng { get; set; }

    public void themKhungGio(KhungGio khung)
    {
        if (khung.batDau<batDau || khung.ketThuc>ketThuc || khung.ketThuc-khung.batDau!=TimeSpan.FromMinutes(20))
            throw new InvalidOperationException("Khung giờ phải dài 20 phút và nằm trọn trong ca.");
        khung.maCaNgay=maCaNgay;
    }

    public void dong() => dangMo=false;

    public void moLai() => dangMo=true;

    public void danhDauChinhRieng() => daChinhRieng=true;
}
