using System.Data;

namespace ClinicBooking.Domain;

public sealed class BacSi
{
    public string maBacSi { get; set; } = string.Empty;
    public string maChuyenKhoa { get; set; } = string.Empty;
    public int? maTaiKhoan { get; set; }
    public string hoTen { get; set; } = string.Empty;
    public string? gioiThieu { get; set; }
    public bool dangHoatDong { get; set; }

    public void capNhatGioiThieu(string noiDung) => gioiThieu=noiDung;

    public void chuyenChuyenKhoa(ChuyenKhoa ck) => maChuyenKhoa=ck.maChuyenKhoa;

    public void ngungHoatDong() => dangHoatDong=false;

    public static void kiemTraHoSoBacSiVaLienKetTaiKhoan(IClinicData d,string? doctor)
    {
        var r=d.Query("DoctorLink",("doctor",doctor)).First();
        if (r==null || !r.IsNull("MaTaiKhoan")) throw new InvalidOperationException("Chọn hồ sơ bác sĩ chưa liên kết tài khoản.");
    }

    public static void kiemTraHoSoBacSiTuongUng(IClinicData d,int account,string? doctor)
    {
        var r=d.Query("DoctorLink",("doctor",doctor)).First();
        if (r==null || r.Field<int?>("MaTaiKhoan") is int linked && linked!=account)
            throw new InvalidOperationException("Cần hồ sơ bác sĩ tương ứng.");
    }

    public static void kiemTraHoatDongBacSiVaKhoa(IClinicData data,int slot)
    {
        var row=data.Query("SlotDetail",("slot",slot)).First();
        if (row==null) throw new InvalidOperationException("Khung giờ không tồn tại.");
        if (!row.Field<bool>("BacSiMo") || !row.Field<bool>("KhoaMo"))
            throw new InvalidOperationException("Bác sĩ hoặc chuyên khoa đã ngừng hoạt động.");
    }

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

    public static DataTable layBacSiHoatDong(IClinicData data) => data.Query("Doctors",("specialty",""),("term",""));

    public static DataTable timBacSiTheoChuyenKhoa(IClinicData data,string specialty,string term) =>
        data.Query("Doctors",("specialty",specialty),("term",term.Trim()));

    public static DataRow? layTrangThaiHienTai(IClinicData data,string id) => data.Query("Doctor",("id",id)).First();

    public static DataRow? layThongTinCongKhai(IClinicData data,string id) => data.Query("Doctor",("id",id)).First();

    public static void kiemTraBacSiVaChuyenKhoaHoatDong(IClinicData data,string doctor)
    {
        var row=layTrangThaiHienTai(data,doctor);
        if (row==null || !row.Field<bool>("DangHoatDong") || !ChuyenKhoa.kiemTraHoatDong(data,row.Field<string>("MaChuyenKhoa")!))
            throw new InvalidOperationException("Bác sĩ hoặc chuyên khoa đã ngừng hoạt động.");
    }
}
