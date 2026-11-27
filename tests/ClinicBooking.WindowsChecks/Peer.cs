using System.Data;

namespace ClinicBooking.WindowsChecks;
internal static partial class Program
{
    private static async Task ObserveAppointment()
    {
        var main=await Login("benhnhan1");await Click(main,"appointments");var mine=await Page("ManHinhLichHen");
        for(int i=0;i<120;i++)
        {
            await Click(mine,"refresh");await Page("ManHinhLichHen");
            var data=Field<DataGridView>(mine,"results").DataSource as DataTable;
            var expected=DateTime.UtcNow.AddHours(7).Date.AddDays(2).AddHours(8);
            if(data?.AsEnumerable().Any(r=>r.Field<string>("TrangThai")=="Đã hủy" &&
                r.Field<string>("MaBacSi")=="BS-DEMO-A" && r.Field<DateTime>("BatDau")==expected)==true)
            {Console.WriteLine("Second published process observed committed cancellation.");return;}
            await Task.Delay(500);
        }
        throw new TimeoutException("Không thấy lịch hủy từ phiên kia.");
    }
}
