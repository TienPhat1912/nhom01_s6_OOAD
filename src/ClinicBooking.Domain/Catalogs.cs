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
public sealed partial class BacSi
{
    public void capNhatGioiThieu(string noiDung) => gioiThieu=noiDung;
    public void chuyenChuyenKhoa(ChuyenKhoa ck) => maChuyenKhoa=ck.maChuyenKhoa;
    public void ngungHoatDong() => dangHoatDong=false;
    public static bool kiemTraMaBacSiDuyNhat(IClinicData d,string id) => layTrangThaiHienTai(d,id)==null;
    public static CatalogEntry layThongTinHoSoHienTai(IClinicData d,string id)
    {
        var r=layTrangThaiHienTai(d,id) ?? throw new InvalidOperationException("Không tìm thấy bác sĩ.");
        return new(id,(string)r["HoTen"],r.Field<string>("GioiThieu")??"",r.Field<bool>("DangHoatDong"),(string)r["MaChuyenKhoa"]);
    }
    public static void kiemTraThongTinVaChuyenKhoa(IClinicData d,CatalogEntry item)
    {
        CatalogRules.Validate(item);
        if (!ChuyenKhoa.kiemTraChuyenKhoaHoatDong(d,item.Specialty)) throw new InvalidOperationException("Cần chuyên khoa đang hoạt động.");
    }
    public static DataTable xacDinhQuyTacVaCaTheoNgayLienQuan(IClinicData d,string id) => CatalogRules.Schedule(d,id,null);
    public static void taoHoSoBacSi(IClinicData d,CatalogEntry item) =>
        d.Query("AddDoctor",("id",item.Id),("name",item.Name),("text",item.Text),("specialty",item.Specialty));
    public static void capNhatVaNgungSinhCaNeuNgungHoatDong(IClinicData d,CatalogEntry e)
    {
        var model=new BacSi {maBacSi=e.Id,hoTen=e.Name,dangHoatDong=true};
        model.capNhatGioiThieu(e.Text);model.chuyenChuyenKhoa(new ChuyenKhoa {maChuyenKhoa=e.Specialty});
        if (!e.Active) model.ngungHoatDong();
        d.Query("EditDoctor",("id",model.maBacSi),("name",model.hoTen),("text",model.gioiThieu),("specialty",model.maChuyenKhoa),("active",model.dangHoatDong));
        if (!e.Active) d.Query("StopRules",("doctor",e.Id),("specialty",null));
    }
}
public sealed partial class ChuyenKhoa
{
    public void capNhatThongTin(string ten,string moTa) {tenChuyenKhoa=ten;this.moTa=moTa;}
    public void ngungHoatDong() => dangHoatDong=false;
    public static bool kiemTraChuyenKhoaHoatDong(IClinicData d,string id) => kiemTraTrangThaiHienTai(d,id);
    public static bool kiemTraMaChuyenKhoaDuyNhat(IClinicData d,string id) => layThongTinChuyenKhoa(d,id)==null;
    public static void taoChuyenKhoa(IClinicData d,CatalogEntry e) => d.Query("AddSpecialty",("id",e.Id),("name",e.Name),("text",e.Text));
    public static CatalogEntry layThongTinHienTai(IClinicData d,string id)
    {
        var r=layThongTinChuyenKhoa(d,id) ?? throw new InvalidOperationException("Không tìm thấy chuyên khoa.");
        return new(id,(string)r["TenChuyenKhoa"],r.Field<string>("MoTa")??"",r.Field<bool>("DangHoatDong"));
    }
    public static DataTable xacDinhQuyTacVaCaTheoNgayTheoKhoa(IClinicData d,string id) => CatalogRules.Schedule(d,null,id);
    public static DataTable xacDinhBacSiLienQuan(IClinicData d,string id) => d.Query("RelatedDoctors",("id",id));
    public static void capNhatVaNgungSinhCaNeuNgungHoatDong(IClinicData d,CatalogEntry e)
    {
        var model=new ChuyenKhoa {maChuyenKhoa=e.Id,dangHoatDong=true};
        model.capNhatThongTin(e.Name,e.Text); if (!e.Active) model.ngungHoatDong();
        d.Query("EditSpecialty",("id",e.Id),("name",model.tenChuyenKhoa),("text",model.moTa),("active",model.dangHoatDong));
        if (!e.Active) d.Query("StopRules",("doctor",null),("specialty",e.Id));
    }
}
public sealed partial class LichHen
{
    public static DataTable xacDinhLichBiAnhHuongBoiBacSi(IClinicData d,string id) => CatalogRules.Appointments(d,id,null);
    public static DataTable xacDinhLichBiAnhHuongBoiChuyenKhoa(IClinicData d,string id) => CatalogRules.Appointments(d,null,id);
}
