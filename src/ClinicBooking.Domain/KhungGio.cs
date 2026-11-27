namespace ClinicBooking.Domain;

public sealed class KhungGio
{
    public int maKhungGio { get; set; }
    public int maCaNgay { get; set; }
    public DateTime batDau { get; set; }
    public DateTime ketThuc { get; set; }
    public bool dangMo { get; set; }

    public bool chuaBatDau(DateTime luc) => batDau>luc;

    public void dong() => dangMo=false;

    public void moLai() => dangMo=true;
}
