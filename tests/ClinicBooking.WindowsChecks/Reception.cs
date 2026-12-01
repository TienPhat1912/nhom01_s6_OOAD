using System.Data;
using Microsoft.Data.SqlClient;

namespace ClinicBooking.WindowsChecks;
internal static partial class Program
{
    private static async Task Reception()
    {
        using var cn=new SqlConnection(Environment.GetEnvironmentVariable("CLINICBOOKING_SQLSERVER"));await cn.OpenAsync();
        using var seed=cn.CreateCommand();
        seed.CommandText="""
            declare @d date=convert(date,dateadd(hour,7,sysutcdatetime())),@i int=0;
            declare @x table(id int);
            while @i<2 begin
              declare @day date=dateadd(day,-@i,@d);
              declare @start datetime2=dateadd(minute,999,cast(@day as datetime2));
              insert CATHEONGAY values('BS-DEMO-B',null,@day,'CHIEU',@start,dateadd(minute,20,@start),1,0);
              declare @ca int=scope_identity();
              insert KHUNGGIO values(@ca,@start,dateadd(minute,20,@start),1);
              declare @slot int=scope_identity();
              insert LICHHEN output inserted.MaLichHen into @x select min(MaBenhNhan),@slot,N'Đã xác nhận' from BENHNHAN;
              set @i+=1;
            end;
            select id from @x order by id
            """;
        var ids=new List<int>();using (var rows=await seed.ExecuteReaderAsync()) while(await rows.ReadAsync()) ids.Add(rows.GetInt32(0));
        var main=await Login("nhanvien");await Click(main,"reception");var visits=await Page("ManHinhTraCuuLichHen");
        for(int i=0;i<2;i++)
        {
            await Page("ManHinhTraCuuLichHen");
            await Select(visits,r=>r.Field<int>("MaLichHen")==ids[i]);await Click(visits,i==0?"arrive":"absent");
            var page=await Page("ManHinhTiepNhan");
            var summary=Field<Label>(page,"summary");
            await Wait(()=>summary.Text.StartsWith($"Lịch #{ids[i]} ·") ? summary : null,"Tải đúng lịch tiếp nhận");
            Field<CheckBox>(page,"matched").Checked=true;
            await Click(page,"apply");if(i==1) await Confirm();var expected=i==0?"Đã tiếp nhận":"Không đến";
            try { await Feedback(page,expected); }
            catch (TimeoutException ex) { throw new InvalidOperationException(summary.Text+" · "+Field<Label>(page,"feedback").Text,ex); }
            page.Close();
        }
        Console.WriteLine("Windows UC19/20 đạt.");
    }
}
