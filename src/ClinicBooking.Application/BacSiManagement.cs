using ClinicBooking.Domain;

namespace ClinicBooking.Application;

public sealed partial class DieuKhienBacSi(ClinicContext context)
{
    private static void kiemTraThongTinBatBuocVaHopLe(CatalogEntry e) => CatalogRules.Validate(e);
    
    public CatalogEntry xemBacSiCanSua(string id) => context.Read((d,_)=>BacSi.layThongTinHoSoHienTai(d,id),"QTV");
    public CatalogProposal deXuatThemBacSi(CatalogEntry e) => context.Read((d,_)=>CatalogReview.AddBacSi(d,e),"QTV");
    public CatalogProposal deXuatCapNhatBacSi(CatalogEntry e) => context.Read((d,_)=>CatalogReview.EditBacSi(d,e),"QTV");
    public void xacNhanThemBacSi(CatalogProposal preview) => context.Write((d,s)=>
    {
        CatalogReview.AddBacSi(d,preview.Entry);
        BacSi.taoHoSoBacSi(d,preview.Entry);
        Audit.Save(d,s.AccountId,"THEM","BacSi",preview.Entry.Id,preview.Entry.Name);
        return true;
    },"QTV");
    public void xacNhanCapNhatBacSi(CatalogProposal preview) => context.Write((d,s)=>
    {
        var current=CatalogReview.EditBacSi(d,preview.Entry);
        if (current.Snapshot!=preview.Snapshot) throw new InvalidOperationException("Dữ liệu vừa thay đổi. Vui lòng tải lại.");
        BacSi.capNhatVaNgungSinhCaNeuNgungHoatDong(d,preview.Entry);
        Audit.Save(d,s.AccountId,"CAPNHAT","BacSi",preview.Entry.Id,System.Text.Json.JsonSerializer.Serialize(preview));
        return true;
    },"QTV");

    internal static class CatalogReview
    {
        internal static CatalogProposal AddBacSi(IClinicData d,CatalogEntry e)
        {
            kiemTraThongTinBatBuocVaHopLe(e);
            if (!BacSi.kiemTraMaBacSiDuyNhat(d,e.Id)) throw new InvalidOperationException("Mã bác sĩ đã tồn tại.");
            if (!ChuyenKhoa.kiemTraChuyenKhoaHoatDong(d,e.Specialty)) throw new InvalidOperationException("Chuyên khoa không hoạt động.");
            return new(e with {Active=true},"",true);
        }
        internal static CatalogProposal EditBacSi(IClinicData d,CatalogEntry e)
        {
            var old=BacSi.layThongTinHoSoHienTai(d,e.Id);
            BacSi.kiemTraThongTinVaChuyenKhoa(d,e);
            var schedules=BacSi.xacDinhQuyTacVaCaTheoNgayLienQuan(d,e.Id);
            
            var visits=LichHen.xacDinhLichBiAnhHuongBoiBacSi(d,e.Id);
            CatalogRules.Check(old,e,visits,d.UtcNow);
            return new(e,CatalogRules.Stamp(old,schedules,visits),false);
        }
    }
}
