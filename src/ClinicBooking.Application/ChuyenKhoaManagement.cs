using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public sealed partial class DieuKhienChuyenKhoa
{
    private static void kiemTraThongTinBatBuocVaHopLe(CatalogEntry e) => CatalogRules.Validate(e);
    private static void kiemTraThongTinChuyenKhoa(CatalogEntry e) => CatalogRules.Validate(e);
    public CatalogEntry xemChuyenKhoaCanSua(string id) => context.Read((d,_)=>new ChuyenKhoa(d).layThongTinHienTai(new ChuyenKhoa {maChuyenKhoa=id}).Entry(),"QTV");
    public CatalogProposal deXuatThemChuyenKhoa(CatalogEntry e) => context.Read((d,_)=>CatalogReview.AddChuyenKhoa(d,e),"QTV");
    public CatalogProposal deXuatCapNhatChuyenKhoa(CatalogEntry e,CatalogEntry? original=null) => context.Read((d,_)=>{
        kiemTraThongTinChuyenKhoa(e);
        return CatalogRules.ReviewSpecialty(d,e,original);
    },"QTV");
    public void xacNhanThemChuyenKhoa(CatalogProposal preview) => context.Write((d,s)=>
    {
        CatalogReview.AddChuyenKhoa(d,preview.Entry);
        new ChuyenKhoa(d).taoChuyenKhoa(preview.Entry.Id, preview.Entry.Name, preview.Entry.Text).KiemTra();
        Audit.Save(d,s.AccountId,"THEM","ChuyenKhoa",preview.Entry.Id,preview.Entry.Name);
        return true;
    },"QTV");
    public void xacNhanCapNhatChuyenKhoa(CatalogProposal preview) => context.Write((d,s)=>
    {
        new ChuyenKhoa(d).capNhatVaNgungSinhCaNeuNgungHoatDong(new ChuyenKhoa {maChuyenKhoa=preview.Entry.Id}, new(preview), s.Account()).KiemTra();
        return true;
    },"QTV");

    internal static class CatalogReview
    {
        internal static CatalogProposal AddChuyenKhoa(IClinicData d,CatalogEntry e)
        {
            kiemTraThongTinBatBuocVaHopLe(e);
            if (!new ChuyenKhoa(d).kiemTraMaChuyenKhoaDuyNhat(e.Id)) throw new InvalidOperationException("Mã chuyên khoa đã tồn tại.");
            
            return new(e with {Active=true},"",true);
        }
    }
}
