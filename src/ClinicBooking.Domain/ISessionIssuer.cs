namespace ClinicBooking.Domain;

public interface ISessionIssuer
{
    SessionTicket Issue(TaiKhoan account);
}
