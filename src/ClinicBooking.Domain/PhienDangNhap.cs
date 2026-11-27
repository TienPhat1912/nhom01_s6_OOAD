namespace ClinicBooking.Domain;

public static class PhienDangNhap
{
    public static SessionTicket thietLapPhien(ISessionIssuer sessions, TaiKhoan account) =>
        sessions.Issue(account);
}
