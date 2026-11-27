using ClinicBooking.Application;
using ClinicBooking.Domain;

namespace ClinicBooking.WinForms.QuanTri;

internal abstract class CatalogForm : EntryForm
{
    protected CatalogForm(string label,bool doctor,Func<string,CatalogEntry> read,Func<CatalogEntry,CatalogProposal> add,
        Func<CatalogEntry,CatalogProposal> edit,Action<CatalogProposal> insert,Action<CatalogProposal> update) : base("Quản lý "+label)
    {
        var id=Input("Mã "+label,"id");var name=Input(doctor?"Họ tên bác sĩ":"Tên chuyên khoa","name");
        var specialty=doctor?Input("Mã chuyên khoa","specialty"):null;
        var text=Input(doctor?"Giới thiệu":"Mô tả","text");text.Multiline=true;text.Height=65;
        var active=Add("Đang hoạt động","active",new CheckBox {Checked=true});
        CatalogEntry? original=null;
        Command("Tải theo mã","load",async ()=>
        {
            var key=id.Text.Trim();
            original=await Task.Run(()=>read(key)); name.Text=original.Name;text.Text=original.Text;active.Checked=original.Active;
            if (specialty!=null) specialty.Text=original.Specialty;
            Feedback.Text="Đã tải thông tin.";
        });
        async Task Save(bool create)
        {
            var item=new CatalogEntry(id.Text.Trim(),name.Text.Trim(),text.Text.Trim(),active.Checked,specialty?.Text.Trim()??"");
            if (!create && (original==null || original.Id!=item.Id)) throw new InvalidOperationException("Tải dữ liệu theo mã trước khi sửa.");
            if (!create && await Task.Run(()=>read(item.Id))!=original) throw new InvalidOperationException("Dữ liệu đã đổi. Vui lòng tải lại.");
            var preview=await Task.Run(()=>create?add(item):edit(item));
            if (!Confirm($"{label} · {item.Id} · {item.Name}\n{item.Specialty}\n{item.Text}\n{(preview.Entry.Active?"Hoạt động":"Ngừng hoạt động")}")) return;
            await Task.Run(()=>{ if (create) insert(preview); else update(preview); });
            original=await Task.Run(()=>read(item.Id)); active.Checked=original.Active;
            Feedback.Text="Đã lưu "+label+".";
        }
        Command("Thêm mới","add",()=>Save(true));Command("Cập nhật","save",()=>Save(false));
    }
}
internal sealed class ManHinhBacSi(DieuKhienBacSi c) : CatalogForm("bác sĩ",true,c.xemBacSiCanSua,c.deXuatThemBacSi,c.deXuatCapNhatBacSi,c.xacNhanThemBacSi,c.xacNhanCapNhatBacSi);
internal sealed class ManHinhChuyenKhoa(DieuKhienChuyenKhoa c) : CatalogForm("chuyên khoa",false,c.xemChuyenKhoaCanSua,c.deXuatThemChuyenKhoa,c.deXuatCapNhatChuyenKhoa,c.xacNhanThemChuyenKhoa,c.xacNhanCapNhatChuyenKhoa);
