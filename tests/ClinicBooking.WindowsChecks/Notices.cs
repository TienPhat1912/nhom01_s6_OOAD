using System.Data;
namespace ClinicBooking.WindowsChecks;
internal static partial class Program
{
    private static async Task Notices()
    {
        int id=await Book("benhnhan1","BS-DEMO-A",2,9);
        var main=await Login("benhnhan1");await Click(main,"notices");var page=await Page("ManHinhThongBao");
        var from=Field<DateTimePicker>(page,"from");
        from.Value=DateTime.UtcNow.AddHours(7).Date.AddDays(2);
        from.Checked=true;
        await Click(page,"refresh");await Status(page,"Chưa có thông báo");
        from.Checked=false;await Click(page,"refresh");
        await Select(page,r=>r.Field<int>("MaLichHen")==id);await Click(page,"details");await Status(page,"Đã xác nhận lịch");
        await Click(page,"related");await Status(page,"Lịch hiện tại");Console.WriteLine("Windows UC21 đạt.");
    }
}
