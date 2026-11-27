namespace ClinicBooking.WindowsChecks;

internal static partial class Program
{
    private static async Task Accounts()
    {
        var main=await Login("admin");await Click(main,"accounts");var page=await Page("ManHinhTaiKhoan");
        Field<TextBox>(page,"login").Text="ui-"+Guid.NewGuid().ToString("N")[..8];
        Field<TextBox>(page,"name").Text="Nhân viên thử";
        Field<TextBox>(page,"password").Text=Environment.GetEnvironmentVariable("CLINICBOOKING_DEMO_PASSWORD");
        await Click(page,"create");await Confirm();await Feedback(page,"Đã cấp");
        Field<TextBox>(page,"name").Text="Tên chỉnh sửa";await Click(page,"save");await Confirm();await Feedback(page,"Đã lưu");
        Field<ComboBox>(page,"role").SelectedItem="BS";await Click(page,"grant");await Feedback(page,"hồ sơ bác sĩ");
        Field<ComboBox>(page,"role").SelectedItem="QTV";await Click(page,"grant");await Confirm();await Feedback(page,"Đã lưu");
        if (Field<ComboBox>(page,"role").Text!="QTV") throw new InvalidOperationException("Vai trò chưa cập nhật.");
        Console.WriteLine("Windows UC22–24 đạt.");
    }
}
