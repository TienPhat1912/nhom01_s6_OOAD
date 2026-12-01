using System.Data;

namespace ClinicBooking.Domain;

public sealed class BacSi(IClinicData? storage=null) : StoredEntity(storage)
{
    public string maBacSi { get; set; } = string.Empty;
    public string maChuyenKhoa { get; set; } = string.Empty;
    public int? maTaiKhoan { get; set; }
    public string hoTen { get; set; } = string.Empty;
    public string? gioiThieu { get; set; }
    public bool dangHoatDong { get; set; }

    public void capNhatGioiThieu(string? noiDung) => gioiThieu=noiDung;

    public void chuyenChuyenKhoa(ChuyenKhoa ck) => maChuyenKhoa=ck.maChuyenKhoa;

    public void ngungHoatDong() => dangHoatDong=false;

    public KetQuaThaoTac kiemTraHoSoBacSiVaLienKetTaiKhoan(BacSi hoSoBacSi) {
        var row=Data.Query("DoctorLink",("doctor",hoSoBacSi.maBacSi)).First();
        if (row==null) return new("Hồ sơ bác sĩ chưa xác định",LyDo:"Chọn hồ sơ bác sĩ.");
        if (!row.IsNull("MaTaiKhoan")) return new("Hồ sơ đã liên kết",LyDo:"Chọn hồ sơ bác sĩ chưa liên kết tài khoản.");
        return new("Hợp lệ");
    }

    public bool kiemTraHoSoBacSiTuongUng(TaiKhoan taiKhoan, BacSi hoSoBacSi) {
        var r=Data.Query("DoctorLink",("doctor",hoSoBacSi.maBacSi)).First();
        return r!=null && (r.IsNull("MaTaiKhoan") || (int)r["MaTaiKhoan"]==taiKhoan.maTaiKhoan);
    }

    public bool kiemTraHoatDongBacSiVaKhoa(KhungGio khungGio) {
        var row=Data.Query("SlotDetail",("slot",khungGio.maKhungGio)).First();
        return row!=null && (bool)row["BacSiMo"] && (bool)row["KhoaMo"];
    }

    public bool kiemTraMaBacSiDuyNhat(string maBacSi) => Data.Query("Doctor",("id",maBacSi)).Rows.Count==0;

    public BacSi layThongTinHoSoHienTai(BacSi bacSi) {
        var r=Data.Query("Doctor",("id",bacSi.maBacSi)).First() ?? throw new InvalidOperationException("Không tìm thấy bác sĩ.");
        return new() {maBacSi=(string)r["MaBacSi"],hoTen=(string)r["HoTen"],maChuyenKhoa=(string)r["MaChuyenKhoa"],
            gioiThieu=r.Field<string>("GioiThieu"),dangHoatDong=(bool)r["DangHoatDong"],maTaiKhoan=r.Field<int?>("MaTaiKhoan")};
    }

    public KetQuaThaoTac kiemTraThongTinVaChuyenKhoa(ThongTinBacSi thongTinBacSi, ChuyenKhoa chuyenKhoa)
        => KetQuaThaoTac.Validate(() =>
    {
        CatalogRules.Validate(thongTinBacSi.Entry);
        if (!new ChuyenKhoa(Data).kiemTraChuyenKhoaHoatDong(chuyenKhoa)) throw new InvalidOperationException("Cần chuyên khoa đang hoạt động.");
    });

    public QuyTacVaCa xacDinhQuyTacVaCaTheoNgayLienQuan(BacSi bacSi) => CatalogRules.Schedule(Data,bacSi.maBacSi,null);

    public KetQuaThaoTac taoHoSoBacSi(string maBacSi, string hoTen, ChuyenKhoa chuyenKhoa, string? gioiThieu)
    {
        Data.Query("AddDoctor",("id",maBacSi),("name",hoTen),("text",gioiThieu),("specialty",chuyenKhoa.maChuyenKhoa));
        return new("Đã tạo",maBacSi);
    }

    public KetQuaThaoTac capNhatVaNgungSinhCaNeuNgungHoatDong(BacSi bacSi, DuLieuSuaBacSi thayDoi, TaiKhoan nguoiThucHien)
    {
        var e=thayDoi.Proposal.Entry;
        if (e.Id!=bacSi.maBacSi) throw new InvalidOperationException("Mã hồ sơ không khớp.");
        CatalogRules.RequireCurrent(thayDoi.Proposal,CatalogRules.ReviewDoctor(Data,e));
        var model=new BacSi {maBacSi=e.Id,hoTen=e.Name,dangHoatDong=true};
        model.capNhatGioiThieu(e.Text);model.chuyenChuyenKhoa(new ChuyenKhoa {maChuyenKhoa=e.Specialty});
        if (!e.Active) model.ngungHoatDong();
        Data.Query("EditDoctor",("id",model.maBacSi),("name",model.hoTen),("text",model.gioiThieu),("specialty",model.maChuyenKhoa),("active",model.dangHoatDong));
        if (!e.Active) Data.Query("StopRules",("doctor",e.Id),("specialty",null));
        Audit.Save(Data,nguoiThucHien.maTaiKhoan,"CAPNHAT","BacSi",e.Id,System.Text.Json.JsonSerializer.Serialize(thayDoi));
        return new("Đã cập nhật");
    }

    public EntityRows<BacSi> layBacSiHoatDong() => timBacSiTheoChuyenKhoa(null,null);

    public EntityRows<BacSi> timBacSiTheoChuyenKhoa(ChuyenKhoa? chuyenKhoa, string? tuKhoa) => CatalogRules.Doctors(Data.Query("Doctors",("specialty",chuyenKhoa?.maChuyenKhoa ?? ""),("term",tuKhoa?.Trim() ?? "")));

    public bool layTrangThaiHienTai(BacSi bacSi) => Data.Query("Doctor",("id",bacSi.maBacSi)).First()?.Field<bool>("DangHoatDong")==true;

    public ThongTinCongKhaiBacSi layThongTinCongKhai(BacSi bacSi) {
        var b=layThongTinHoSoHienTai(bacSi);
        return new(b.maBacSi,b.hoTen,b.maChuyenKhoa,b.gioiThieu,b.dangHoatDong);
    }

    public bool kiemTraBacSiVaChuyenKhoaHoatDong(BacSi bacSi) {
        var r=Data.Query("Doctor",("id",bacSi.maBacSi)).First();
        return r!=null && (bool)r["DangHoatDong"] && new ChuyenKhoa(Data).kiemTraHoatDong(new() {maChuyenKhoa=(string)r["MaChuyenKhoa"]});
    }

}
