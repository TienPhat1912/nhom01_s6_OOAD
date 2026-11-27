using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public sealed partial class DieuKhienChuyenKhoa
{
    private static void kiemTraThongTinBatBuocVaHopLe(CatalogEntry e) => CatalogRules.Validate(e);
    private static void kiemTraThongTinChuyenKhoa(CatalogEntry e) => CatalogRules.Validate(e);
    public CatalogEntry xemChuyenKhoaCanSua(string id) => context.Read((d,_)=>ChuyenKhoa.layThongTinHienTai(d,id),"QTV");
    public CatalogProposal deXuatThemChuyenKhoa(CatalogEntry e) => context.Read((d,_)=>CatalogReview.AddChuyenKhoa(d,e),"QTV");
    public CatalogProposal deXuatCapNhatChuyenKhoa(CatalogEntry e) => context.Read((d,_)=>CatalogReview.EditChuyenKhoa(d,e),"QTV");
    public void xacNhanThemChuyenKhoa(CatalogProposal preview) => context.Write((d,s)=>
    {
        CatalogReview.AddChuyenKhoa(d,preview.Entry);
        ChuyenKhoa.taoChuyenKhoa(d,preview.Entry);
        Audit.Save(d,s.AccountId,"THEM","ChuyenKhoa",preview.Entry.Id,preview.Entry.Name);
        return true;
    },"QTV");
    public void xacNhanCapNhatChuyenKhoa(CatalogProposal preview) => context.Write((d,s)=>
    {
        var current=CatalogReview.EditChuyenKhoa(d,preview.Entry);
        if (current.Snapshot!=preview.Snapshot) throw new InvalidOperationException("Dữ liệu vừa thay đổi. Vui lòng tải lại.");
        ChuyenKhoa.capNhatVaNgungSinhCaNeuNgungHoatDong(d,preview.Entry);
        Audit.Save(d,s.AccountId,"CAPNHAT","ChuyenKhoa",preview.Entry.Id,System.Text.Json.JsonSerializer.Serialize(preview));
        return true;
    },"QTV");

    internal static class CatalogReview
    {
        internal static CatalogProposal AddChuyenKhoa(IClinicData d,CatalogEntry e)
        {
            kiemTraThongTinBatBuocVaHopLe(e);
            if (!ChuyenKhoa.kiemTraMaChuyenKhoaDuyNhat(d,e.Id)) throw new InvalidOperationException("Mã chuyên khoa đã tồn tại.");
            
            return new(e with {Active=true},"",true);
        }
        internal static CatalogProposal EditChuyenKhoa(IClinicData d,CatalogEntry e)
        {
            var old=ChuyenKhoa.layThongTinHienTai(d,e.Id);
            kiemTraThongTinChuyenKhoa(e);
            var schedules=ChuyenKhoa.xacDinhQuyTacVaCaTheoNgayTheoKhoa(d,e.Id);
            var doctors=ChuyenKhoa.xacDinhBacSiLienQuan(d,e.Id);
            var visits=LichHen.xacDinhLichBiAnhHuongBoiChuyenKhoa(d,e.Id);
            CatalogRules.Check(old,e,visits,d.UtcNow);
            return new(e,CatalogRules.Stamp(old,schedules,doctors,visits),false);
        }
    }
}
