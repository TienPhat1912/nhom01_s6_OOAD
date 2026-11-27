namespace ClinicBooking.WindowsChecks;

internal static partial class Program
{
    private static async Task Feedback(Form f,string part) => await Wait(()=>Field<Label>(f,"feedback").Text.Contains(part)?"OK":null,part);
    private static async Task Profile()
    {
        var entry=await Page("ManHinhDangNhap"); await Click(entry,"registration");
        var register=await Page("ManHinhDangKy"); string name="ui-"+Guid.NewGuid().ToString("N");
        Field<TextBox>(register,"login").Text=name;Field<TextBox>(register,"password").Text="Demo-password1";
        Field<TextBox>(register,"name").Text="Bệnh nhân thử";await Click(register,"register");await Feedback(register,"thành công");
        Field<TextBox>(register,"password").Text="Demo-password1";await Click(register,"register");await Feedback(register,"đã tồn tại");
        register.Close();
        Field<TextBox>(entry,"username").Text=name;Field<TextBox>(entry,"password").Text="Demo-password1";await Click(entry,"submit");
        var main=await Page("MainForm");await Click(main,"profile");var profile=await Page("ManHinhHoSoCaNhan");
        Field<TextBox>(profile,"name").Text="Hồ sơ sửa";await Click(profile,"save");await Feedback(profile,"Đã lưu");profile.Close();
        await Click(main,"passwordChange");var change=await Page("ManHinhDoiMatKhau");
        Field<TextBox>(change,"current").Text="wrong";Field<TextBox>(change,"new").Text="Demo-password2";await Click(change,"save");await Feedback(change,"không đúng");
        Field<TextBox>(change,"current").Text="Demo-password1";await Click(change,"save");await Feedback(change,"Đã đổi");
        await Logout(change,main);entry=await Page("ManHinhDangNhap");
        Field<TextBox>(entry,"username").Text=name;Field<TextBox>(entry,"password").Text="Demo-password2";await Click(entry,"submit");
        await Page("MainForm");Console.WriteLine("Windows UC01,03,04: đăng ký, trùng, cập nhật, đổi mật khẩu và đăng nhập lại đạt.");
    }
}
