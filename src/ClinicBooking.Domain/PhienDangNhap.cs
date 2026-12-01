namespace ClinicBooking.Domain;

public sealed class PhienDangNhap(ISessionIssuer sessions)
{
    public TaiKhoan taiKhoan {get;private init;} = null!;
    public VaiTro vaiTro {get;private init;} = null!;
    public SessionTicket Ticket { get; private init; } = null!;
    public PhienDangNhap thietLapPhien(TaiKhoan taiKhoan) => new(sessions) {taiKhoan=taiKhoan, vaiTro=new VaiTro {maVaiTro=taiKhoan.maVaiTro}, Ticket=sessions.Issue(taiKhoan)};
}
