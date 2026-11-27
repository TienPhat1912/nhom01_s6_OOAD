using System.Data;
using ClinicBooking.Application;

namespace ClinicBooking.WinForms;

internal sealed class ManHinhDangKy : PersonalEntry
{
    public static void chonDangKy(IWin32Window owner,DieuKhienDangKy controller)
    {
        using var form=new ManHinhDangKy(controller);form.ShowDialog(owner);
    }
    private ManHinhDangKy(DieuKhienDangKy controller) : base("Đăng ký tài khoản bệnh nhân")
    {
        var login=Input("Tên đăng nhập","login");
        var password=Input("Mật khẩu (8–256 ký tự)","password",true);
        Command("Đăng ký","register",async ()=>
        {
            var info=Values(); var user=login.Text; var secret=password.Text;
            int patient=await Task.Run(()=>controller.dangKy(user,secret,info));
            password.Clear(); Feedback.Text=$"Đăng ký thành công. Mã bệnh nhân {patient}. Có thể đăng nhập.";
        });
    }
}
internal sealed class ManHinhHoSoCaNhan : PersonalEntry
{
    internal ManHinhHoSoCaNhan(ClinicContext context) : base("Hồ sơ cá nhân")
    {
        var controller=new DieuKhienHoSo(context); int account=0;
        async Task LoadData()
        {
            var row=await Task.Run(controller.xemHoSoCaNhan); account=row.Field<int>("MaTaiKhoan");
            FullName.Text=row.Field<string>("TenHienThi"); Email.Text=row.Field<string>("Email"); Phone.Text=row.Field<string>("SoDienThoai");
            Birth.Enabled=row.Field<string>("MaVaiTro")=="BN";
            if (row.Field<DateTime?>("NgaySinh") is DateTime date) Birth.Value=date;
            Birth.Checked=!row.IsNull("NgaySinh");
        }
        Shown+=async (_,_)=>await Execute(LoadData);
        Command("Bỏ thay đổi","reset",LoadData);
        Command("Lưu hồ sơ","save",async ()=>
        {
            var info=Values();await Task.Run(()=>controller.capNhatHoSo(account,info));await LoadData();Feedback.Text="Đã lưu hồ sơ.";
        });
    }
}
internal sealed class ManHinhDoiMatKhau : EntryForm
{
    internal ManHinhDoiMatKhau(ClinicContext context) : base("Đổi mật khẩu")
    {
        var controller=new DieuKhienMatKhau(context);
        var current=Input("Mật khẩu hiện tại","current",true);var next=Input("Mật khẩu mới (8–256 ký tự)","new",true);
        Command("Đổi mật khẩu","save",async ()=>
        {
            var old=current.Text;var password=next.Text;await Task.Run(()=>controller.doiMatKhau(old,password));
            current.Clear(); next.Clear();Feedback.Text="Đã đổi mật khẩu.";
        });
    }
}
