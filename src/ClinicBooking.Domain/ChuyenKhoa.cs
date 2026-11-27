using System.Data;

namespace ClinicBooking.Domain;

public sealed class ChuyenKhoa
{
    public string maChuyenKhoa { get; set; } = string.Empty;
    public string tenChuyenKhoa { get; set; } = string.Empty;
    public string? moTa { get; set; }
    public bool dangHoatDong { get; set; }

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

    public static DataTable layChuyenKhoaHoatDong(IClinicData data) => data.Query("Specialties",("term",""));

    public static DataTable timChuyenKhoaHoatDong(IClinicData data,string term) => data.Query("Specialties",("term",term.Trim()));

    public static bool kiemTraTrangThaiHienTai(IClinicData data,string id) =>
        data.Query("Specialty",("id",id)).First()?.Field<bool>("DangHoatDong")==true;

    public static bool kiemTraHoatDong(IClinicData data,string id) => kiemTraTrangThaiHienTai(data,id);

    public static DataRow? layThongTinChuyenKhoa(IClinicData data,string id) => data.Query("Specialty",("id",id)).First();
}
