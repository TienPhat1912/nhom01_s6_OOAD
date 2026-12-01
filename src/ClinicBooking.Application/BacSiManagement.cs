using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public sealed partial class DieuKhienBacSi(ClinicContext context)
{
    private static void kiemTraThongTinBatBuocVaHopLe(CatalogEntry e) => CatalogRules.Validate(e);
    
    public CatalogEntry xemBacSiCanSua(string id) => context.Read((d,_)=>new BacSi(d).layThongTinHoSoHienTai(new BacSi {maBacSi=id}).Entry(),"QTV");
    public CatalogProposal deXuatThemBacSi(CatalogEntry e) => context.Read((d,_)=>CatalogReview.AddBacSi(d,e),"QTV");
    public CatalogProposal deXuatCapNhatBacSi(CatalogEntry e,CatalogEntry? original=null) => context.Read((d,_)=>CatalogRules.ReviewDoctor(d,e,original),"QTV");
    public void xacNhanThemBacSi(CatalogProposal preview) => context.Write((d,s)=>
    {
        CatalogReview.AddBacSi(d,preview.Entry);
        new BacSi(d).taoHoSoBacSi(preview.Entry.Id, preview.Entry.Name, new ChuyenKhoa {maChuyenKhoa=preview.Entry.Specialty}, preview.Entry.Text).KiemTra();
        Audit.Save(d,s.AccountId,"THEM","BacSi",preview.Entry.Id,preview.Entry.Name);
        return true;
    },"QTV");
    public void xacNhanCapNhatBacSi(CatalogProposal preview) => context.Write((d,s)=>
    {
        new BacSi(d).capNhatVaNgungSinhCaNeuNgungHoatDong(new BacSi {maBacSi=preview.Entry.Id}, new(preview), s.Account()).KiemTra();
        return true;
    },"QTV");

    internal static class CatalogReview
    {
        internal static CatalogProposal AddBacSi(IClinicData d,CatalogEntry e)
        {
            kiemTraThongTinBatBuocVaHopLe(e);
            if (!new BacSi(d).kiemTraMaBacSiDuyNhat(e.Id)) throw new InvalidOperationException("Mã bác sĩ đã tồn tại.");
            if (!new ChuyenKhoa(d).kiemTraChuyenKhoaHoatDong(new ChuyenKhoa {maChuyenKhoa=e.Specialty})) throw new InvalidOperationException("Chuyên khoa không hoạt động.");
            return new(e with {Active=true},"",true);
        }
    }
}
