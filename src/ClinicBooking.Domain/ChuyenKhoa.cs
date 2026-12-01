using System.Data;

namespace ClinicBooking.Domain;

public sealed class ChuyenKhoa(IClinicData? storage=null) : StoredEntity(storage)
{
    public string maChuyenKhoa { get; set; } = string.Empty;
    public string tenChuyenKhoa { get; set; } = string.Empty;
    public string? moTa { get; set; }
    public bool dangHoatDong { get; set; }

    public void capNhatThongTin(string ten,string? moTa) {tenChuyenKhoa=ten;this.moTa=moTa;}

    public void ngungHoatDong() => dangHoatDong=false;

    public bool kiemTraChuyenKhoaHoatDong(ChuyenKhoa chuyenKhoa) => kiemTraTrangThaiHienTai(chuyenKhoa);

    public bool kiemTraMaChuyenKhoaDuyNhat(string maChuyenKhoa) => Data.Query("Specialty",("id",maChuyenKhoa)).Rows.Count==0;

    public KetQuaThaoTac taoChuyenKhoa(string maChuyenKhoa, string tenChuyenKhoa, string? moTa)
    {
        Data.Query("AddSpecialty",("id",maChuyenKhoa),("name",tenChuyenKhoa),("text",moTa));
        return new("Đã tạo",maChuyenKhoa);
    }

    public ChuyenKhoa layThongTinHienTai(ChuyenKhoa chuyenKhoa) => layThongTinChuyenKhoa(chuyenKhoa);

    public QuyTacVaCa xacDinhQuyTacVaCaTheoNgayTheoKhoa(ChuyenKhoa chuyenKhoa) => CatalogRules.Schedule(Data,null,chuyenKhoa.maChuyenKhoa);

    public EntityRows<BacSi> xacDinhBacSiLienQuan(ChuyenKhoa chuyenKhoa) => CatalogRules.Doctors(Data.Query("RelatedDoctors",("id",chuyenKhoa.maChuyenKhoa)));

    public KetQuaThaoTac capNhatVaNgungSinhCaNeuNgungHoatDong(ChuyenKhoa chuyenKhoa, DuLieuSuaChuyenKhoa thayDoi, TaiKhoan nguoiThucHien)
    {
        var e=thayDoi.Proposal.Entry;
        if (e.Id!=chuyenKhoa.maChuyenKhoa) throw new InvalidOperationException("Mã hồ sơ không khớp.");
        CatalogRules.RequireCurrent(thayDoi.Proposal,CatalogRules.ReviewSpecialty(Data,e));
        var model=new ChuyenKhoa {maChuyenKhoa=e.Id,dangHoatDong=true};
        model.capNhatThongTin(e.Name,e.Text); if (!e.Active) model.ngungHoatDong();
        Data.Query("EditSpecialty",("id",e.Id),("name",model.tenChuyenKhoa),("text",model.moTa),("active",model.dangHoatDong));
        if (!e.Active) Data.Query("StopRules",("doctor",null),("specialty",e.Id));
        Audit.Save(Data,nguoiThucHien.maTaiKhoan,"CAPNHAT","ChuyenKhoa",e.Id,System.Text.Json.JsonSerializer.Serialize(thayDoi));
        return new("Đã cập nhật");
    }

    public EntityRows<ChuyenKhoa> layChuyenKhoaHoatDong() => timChuyenKhoaHoatDong(string.Empty);

    public EntityRows<ChuyenKhoa> timChuyenKhoaHoatDong(string tuKhoa)
    {
        var rows = Data.Query("Specialties",("term",tuKhoa.Trim()));
        return new(rows,rows.AsEnumerable().Select(r => new ChuyenKhoa {
            maChuyenKhoa = (string)r["MaChuyenKhoa"], tenChuyenKhoa = (string)r["TenChuyenKhoa"],
            moTa = r.Field<string>("MoTa"), dangHoatDong = true
        }).ToList());
    }

    public bool kiemTraTrangThaiHienTai(ChuyenKhoa chuyenKhoa) => Data.Query("Specialty",("id",chuyenKhoa.maChuyenKhoa)).First()?.Field<bool>("DangHoatDong")==true;

    public bool kiemTraHoatDong(ChuyenKhoa chuyenKhoa) => kiemTraTrangThaiHienTai(chuyenKhoa);

    public ChuyenKhoa layThongTinChuyenKhoa(ChuyenKhoa chuyenKhoa) {
        var r=Data.Query("Specialty",("id",chuyenKhoa.maChuyenKhoa)).First() ?? throw new InvalidOperationException("Không tìm thấy chuyên khoa.");
        return new() {maChuyenKhoa=(string)r["MaChuyenKhoa"],tenChuyenKhoa=(string)r["TenChuyenKhoa"],moTa=r.Field<string>("MoTa"),dangHoatDong=(bool)r["DangHoatDong"]};
    }

}
