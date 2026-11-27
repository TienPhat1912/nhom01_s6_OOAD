namespace ClinicBooking.Domain;

public sealed class VaiTro
{
    public string maVaiTro { get; set; } = string.Empty;
    public string tenVaiTro { get; set; } = string.Empty;

    public bool khopMa(string ma) => maVaiTro == ma;
}
