namespace ClinicBooking.Domain;

public sealed class MauLapTuan
{
    public int maQuyTac { get; set; }
    public int thuTrongTuan { get; set; }
    public string maCa { get; set; } = string.Empty;

    public bool khop(int thu,string ca) => thuTrongTuan==thu && maCa==ca;
}
