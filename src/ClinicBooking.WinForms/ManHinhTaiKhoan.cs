using ClinicBooking.Application;
using ClinicBooking.Domain;

namespace ClinicBooking.WinForms;

internal sealed class ManHinhTaiKhoan : EntryForm
{
    internal ManHinhTaiKhoan(ClinicContext context) : base("Tài khoản và phân quyền")
    {
        var c=new DieuKhienTaiKhoan(context);
        var id=Add("Mã tài khoản","id",new NumericUpDown {Maximum=int.MaxValue});
        var login=Input("Tên đăng nhập","login");var name=Input("Tên hiển thị","name");var email=Input("Email","email");var phone=Input("Điện thoại","phone");
        var role=Add("Vai trò","role",new ComboBox {DropDownStyle=ComboBoxStyle.DropDownList});
        role.Items.AddRange(["NV","BS","QTV","BN"]);role.SelectedIndex=0;
        var doctor=Input("Mã bác sĩ nếu gán vai trò BS","doctor");var active=Add("Đang hoạt động","active",new CheckBox {Checked=true});
        var password=Input("Mật khẩu khi cấp mới","password",true);
        ThongTinQuanLyTaiKhoan? original=null;
        async Task LoadAccount()
        {
            int key=(int)id.Value;original=await Task.Run(()=>c.xemTaiKhoan(key));
            login.Text=original.Login;name.Text=original.Name;role.SelectedItem=original.Role;doctor.Text=original.Doctor;
            email.Text=original.Email;phone.Text=original.Phone;active.Checked=original.Active;Feedback.Text="Đã tải tài khoản.";
        }
        Command("Tải tài khoản","load",LoadAccount);
        Command("Cấp mới","create",async ()=>
        {
            var e=new AccountIssue(login.Text.Trim(),name.Text.Trim(),role.Text,doctor.Text.Trim(),email.Text.Trim(),phone.Text.Trim());
            var secret=password.Text;
            await Task.Run(()=>c.deXuatCapTaiKhoan(e,secret));if (!Confirm($"Cấp tài khoản {e.Login} · {e.Name} · {e.Role}")) return;
            id.Value=await Task.Run(()=>c.xacNhanCapTaiKhoan(e,secret));password.Clear();await LoadAccount();Feedback.Text=$"Đã cấp tài khoản #{id.Value}.";
        });
        async Task Update(bool roles)
        {
            if (original==null || id.Value!=original.Id) throw new InvalidOperationException("Tải tài khoản trước khi sửa.");
            var before=original;
            if (roles && await Task.Run(()=>c.xemVaiTroTaiKhoan(before.Id))!=before) throw new InvalidOperationException("Tài khoản đã đổi, cần tải lại.");
            var change=new DuLieuSuaTaiKhoan(before,before with {Login=login.Text.Trim(),Name=name.Text.Trim(),Role=role.Text,Doctor=doctor.Text.Trim(),
                Email=email.Text.Trim(),Phone=phone.Text.Trim(),Active=active.Checked});
            await Task.Run(()=>{if (roles)c.deXuatPhanQuyen(change);else c.deXuatCapNhatTaiKhoan(change);});
            if (!Confirm(roles?$"Đổi vai trò #{before.Id} từ {before.Role} sang {change.Updated.Role}":$"Cập nhật #{before.Id} · {change.Updated.Name} · {(change.Updated.Active?"Hoạt động":"Ngừng hoạt động")}")) return;
            await Task.Run(()=>{if (roles)c.xacNhanPhanQuyen(change);else c.xacNhanCapNhatTaiKhoan(change);});
            await LoadAccount();Feedback.Text="Đã lưu thay đổi.";
        }
        Command("Cập nhật","save",()=>Update(false));Command("Phân quyền","grant",()=>Update(true));
    }
}
