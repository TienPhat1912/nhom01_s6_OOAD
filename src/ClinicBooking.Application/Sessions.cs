using System.Collections.Concurrent;
using System.Data;
using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public interface IClinicStore
{
    T Read<T>(Func<IClinicData,T> action);
    T Write<T>(Func<IClinicData,T> action);
}

public sealed record SessionTicket(Guid Token, string DisplayName, string Role);
public sealed record AccessScope(int AccountId,string Role,int? PatientId,string? DoctorId);

public sealed class SessionRegistry(TimeProvider clock, TimeSpan lifetime)
{
    private readonly ConcurrentDictionary<Guid,(int Account,string Role,DateTimeOffset Expires)> sessions = new();

    internal SessionTicket Issue(TaiKhoan account)
    {
        var ticket = new SessionTicket(Guid.NewGuid(),account.tenHienThi,account.maVaiTro);
        sessions[ticket.Token] = (account.maTaiKhoan,account.maVaiTro,clock.GetUtcNow()+lifetime);
        return ticket;
    }

    public void SignOut(SessionTicket ticket) => sessions.TryRemove(ticket.Token,out _);

    public AccessScope Require(IClinicData data,SessionTicket ticket,params string[] roles)
    {
        if (!sessions.TryGetValue(ticket.Token,out var session) || session.Expires <= clock.GetUtcNow())
        {
            SignOut(ticket);
            throw new UnauthorizedAccessException("Phiên đã kết thúc. Vui lòng đăng nhập lại.");
        }
        var row = data.Query("CurrentScope",("account",session.Account)).First();
        if (row == null || row.Field<string>("MaVaiTro") != session.Role)
        {
            SignOut(ticket);
            throw new UnauthorizedAccessException("Quyền tài khoản đã thay đổi. Vui lòng đăng nhập lại.");
        }
        var role = new VaiTro { maVaiTro=session.Role };
        if (roles.Length != 0 && !roles.Any(role.khopMa))
            throw new UnauthorizedAccessException("Bạn không có quyền thực hiện thao tác này.");
        return new(session.Account,session.Role,row.Field<int?>("MaBenhNhan"),row.Field<string>("MaBacSi"));
    }
}

public static class PhienDangNhap
{
    internal static SessionTicket thietLapPhien(SessionRegistry sessions,TaiKhoan account) => sessions.Issue(account);
}

public sealed class DieuKhienDangNhap(IClinicStore store,SessionRegistry sessions)
{
    public SessionTicket dangNhap(string username,string password) => store.Read(data =>
    {
        var account = TaiKhoan.xacThucVaKiemTraTrangThai(data,username,password);
        return PhienDangNhap.thietLapPhien(sessions,account);
    });
}

public sealed class ClinicContext(IClinicStore store, SessionRegistry sessions, SessionTicket ticket)
{
    public T Read<T>(Func<IClinicData,AccessScope,T> action, params string[] roles) =>
        store.Read(data => action(data,sessions.Require(data,ticket,roles)));

    public T Write<T>(Func<IClinicData,AccessScope,T> action, params string[] roles) =>
        store.Write(data => action(data,sessions.Require(data,ticket,roles)));
}
