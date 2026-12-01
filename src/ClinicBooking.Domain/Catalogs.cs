using System.Data;
using System.Text.Json;

namespace ClinicBooking.Domain;

public sealed record CatalogEntry(string Id,string Name,string Text,bool Active,string Specialty="");
public sealed record CatalogProposal(CatalogEntry Entry,string Snapshot,bool Create);
public sealed record ThongTinCongKhaiBacSi(string MaBacSi,string HoTen,string MaChuyenKhoa,string? GioiThieu,bool DangHoatDong);
public sealed record ThongTinBacSi(CatalogEntry Entry);
public sealed record DuLieuSuaBacSi(CatalogProposal Proposal);
public sealed record DuLieuSuaChuyenKhoa(CatalogProposal Proposal);

public static class CatalogRules
{
    public static CatalogProposal ReviewDoctor(IClinicData d,CatalogEntry item,CatalogEntry? original=null)
    {
        var old=new BacSi(d).layThongTinHoSoHienTai(new BacSi {maBacSi=item.Id}).Entry();
        CheckOriginal(old,original);
        new BacSi(d).kiemTraThongTinVaChuyenKhoa(new(item), new ChuyenKhoa {maChuyenKhoa=item.Specialty}).KiemTra();
        var schedules=new BacSi(d).xacDinhQuyTacVaCaTheoNgayLienQuan(new BacSi {maBacSi=item.Id});
        var visits=new LichHen(storage:d).xacDinhLichBiAnhHuongBoiBacSi(new BacSi {maBacSi=item.Id}).Table;
        Check(old,item,visits,d.UtcNow);
        return new(item,Stamp(old,schedules.Rules,schedules.Slots,visits),false);
    }

    public static CatalogProposal ReviewSpecialty(IClinicData d,CatalogEntry item,CatalogEntry? original=null)
    {
        var old=new ChuyenKhoa(d).layThongTinHienTai(new ChuyenKhoa {maChuyenKhoa=item.Id}).Entry();
        CheckOriginal(old,original);
        Validate(item);
        var schedules=new ChuyenKhoa(d).xacDinhQuyTacVaCaTheoNgayTheoKhoa(new ChuyenKhoa {maChuyenKhoa=item.Id});
        var doctors=new ChuyenKhoa(d).xacDinhBacSiLienQuan(new ChuyenKhoa {maChuyenKhoa=item.Id}).Table;
        var visits=new LichHen(storage:d).xacDinhLichBiAnhHuongBoiChuyenKhoa(new ChuyenKhoa {maChuyenKhoa=item.Id}).Table;
        Check(old,item,visits,d.UtcNow);
        return new(item,Stamp(old,schedules.Rules,schedules.Slots,doctors,visits),false);
    }

    public static CatalogEntry Entry(this BacSi b) => new(b.maBacSi,b.hoTen,b.gioiThieu ?? "",b.dangHoatDong,b.maChuyenKhoa);
    public static CatalogEntry Entry(this ChuyenKhoa c) => new(c.maChuyenKhoa,c.tenChuyenKhoa,c.moTa ?? "",c.dangHoatDong);

    private static void CheckOriginal(CatalogEntry current,CatalogEntry? original)
    {
        if (original!=null && current!=original) throw new InvalidOperationException("Dữ liệu vừa thay đổi. Vui lòng tải lại.");
    }

    internal static void RequireCurrent(CatalogProposal preview,CatalogProposal current)
    {
        if (preview!=current) throw new InvalidOperationException("Dữ liệu vừa thay đổi. Vui lòng tải lại.");
    }

    internal static EntityRows<BacSi> Doctors(DataTable rows) => new(rows, rows.AsEnumerable()
        .Select(r => new BacSi {
            maBacSi = (string)r["MaBacSi"], hoTen = (string)r["HoTen"], maChuyenKhoa = (string)r["MaChuyenKhoa"],
            gioiThieu = r.Field<string>("GioiThieu"), dangHoatDong = (bool)r["DangHoatDong"]
        }).ToList());

    public static void Validate(CatalogEntry item)
    {
        if (string.IsNullOrWhiteSpace(item.Id) || item.Id.Length>20 || string.IsNullOrWhiteSpace(item.Name) || item.Name.Length>120)
            throw new InvalidOperationException("Cần mã (tối đa 20 ký tự) và tên (tối đa 120 ký tự).");
    }
    public static QuyTacVaCa Schedule(IClinicData d,string? doctor,string? specialty)
    {
        var rows=d.Query("RelatedSchedule",("doctor",doctor),("specialty",specialty),("day",DateOnly.FromDateTime(d.UtcNow.AddHours(7))));
        var rules=rows.Clone();
        var shifts=rows.Clone();
        foreach (DataRow r in rows.Rows) ((string)r["Type"]=="Q" ? rules : shifts).ImportRow(r);
        return new(rules,shifts,"");
    }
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
