namespace ClinicBooking.WindowsChecks;

internal static partial class Program
{
    private static async Task Catalog()
    {
        var main=await Login("admin"); string key=Guid.NewGuid().ToString("N")[..8];
        await Click(main,"catalogSpecialties"); var ck=await Page("ManHinhChuyenKhoa");
        Field<TextBox>(ck,"id").Text=key; Field<TextBox>(ck,"name").Text="Khoa thử giao diện";
        await Click(ck,"add"); await Confirm(); await Feedback(ck,"Đã lưu");await Click(ck,"load");await Feedback(ck,"Đã tải");
        Field<TextBox>(ck,"text").Text="Cập nhật khoa";await Click(ck,"save");await Confirm();await Feedback(ck,"Đã lưu");ck.Close();
        await Click(main,"catalogDoctors");var bs=await Page("ManHinhBacSi");
        Field<TextBox>(bs,"id").Text=key; Field<TextBox>(bs,"name").Text="Bác sĩ thử";Field<TextBox>(bs,"specialty").Text=key;
        await Click(bs,"add");await Confirm();await Feedback(bs,"Đã lưu");await Click(bs,"load");await Feedback(bs,"Đã tải");
        Field<CheckBox>(bs,"active").Checked=false;await Click(bs,"save");await Confirm();await Feedback(bs,"Đã lưu");
        Console.WriteLine("Windows UC25–28: tạo và sửa bác sĩ, chuyên khoa đạt.");
    }
}
