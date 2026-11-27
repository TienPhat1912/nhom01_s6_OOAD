using System.Data;
using System.Text.Json;

namespace ClinicBooking.Domain;

public sealed record CatalogEntry(string Id,string Name,string Text,bool Active,string Specialty="");
public sealed record CatalogProposal(CatalogEntry Entry,string Snapshot,bool Create);
public static class CatalogRules
{
    public static void Validate(CatalogEntry item)
    {
        if (string.IsNullOrWhiteSpace(item.Id) || item.Id.Length>20 || string.IsNullOrWhiteSpace(item.Name) || item.Name.Length>120)
            throw new InvalidOperationException("Cần mã (tối đa 20 ký tự) và tên (tối đa 120 ký tự).");
    }
    public static DataTable Schedule(IClinicData d,string? doctor,string? specialty) =>
        d.Query("RelatedSchedule",("doctor",doctor),("specialty",specialty),("day",DateOnly.FromDateTime(d.UtcNow.AddHours(7))));
    public static DataTable Appointments(IClinicData d,string? doctor,string? specialty) =>
        d.Query("RelatedAppointments",("doctor",doctor),("specialty",specialty));
    public static string Stamp(CatalogEntry old,params DataTable[] affected) =>
        JsonSerializer.Serialize(new {old, affected=affected.Select(t=>t.AsEnumerable().Select(r=>r.ItemArray))});
    public static void Check(CatalogEntry old,CatalogEntry next,DataTable visits,DateTime now)
    {
        bool transfer=old.Specialty!=next.Specialty;
        if (old.Active && !next.Active || transfer)
        {
            if (visits.AsEnumerable().Any(r=>r.Field<string>("TrangThai")=="Đã tiếp nhận" && (transfer || r.Field<DateTime>("KetThuc")>now)))
                throw new InvalidOperationException("Thay đổi ảnh hưởng lịch đã tiếp nhận.");
            if (visits.AsEnumerable().Any(r=>r.Field<string>("TrangThai")=="Đã xác nhận" && r.Field<DateTime>("KetThuc")>now))
                throw new InvalidOperationException("Cần xử lý lịch đã xác nhận trước.");
            if (transfer && visits.Rows.Count>0) throw new InvalidOperationException("Chuyển chuyên khoa làm thay đổi liên kết lịch sử.");
        }
    }
}
