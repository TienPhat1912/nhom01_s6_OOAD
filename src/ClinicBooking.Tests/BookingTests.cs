using System.Data;
using ClinicBooking.Application;
using ClinicBooking.Domain;
using Xunit;

namespace ClinicBooking.Tests;

public class BookingTests
{
    [SqlFact]
    public async Task ConcurrentBookingAndReplay()
    {
        var first=new DieuKhienDatLich(TestContext.Login("benhnhan1"));
        var second=new DieuKhienDatLich(TestContext.Login("benhnhan2"));
        var staff=new DieuKhienDatLich(TestContext.Login("nhanvien"));
        int p1=first.layHoSoBenhNhanDangNhap().Field<int>("MaBenhNhan");
        int p2=second.layHoSoBenhNhanDangNhap().Field<int>("MaBenhNhan");
        Assert.Throws<UnauthorizedAccessException>(()=>first.kiemTraBenhNhanDatLich(p2));
        Assert.Single(staff.xacDinhBenhNhan(p2.ToString()).AsEnumerable());
        Assert.Empty(staff.xacDinhBenhNhan("missing").AsEnumerable());
        var day=DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)).AddDays(50);
        var schedule=new DieuKhienLichLamViec(TestContext.Login("admin"));
        int CreateSlot(string doctor)
        {
            var r=new DuLieuLapLich(doctor,ScheduleMode.Supplement,day,day,"SANG",0,0,0,null,"",Guid.NewGuid());
            schedule.xacNhanTaoLich(schedule.deXuatTaoLich(r));
            return schedule.xemCaVaKhungGioTheoNgay(doctor,day).Slots.Rows[0].Field<int>("MaKhungGio");
        }
        var a=CreateSlot("BS-DEMO-A");
        var b=CreateSlot("BS-DEMO-B");
        var c1=first.xemTomTatDatLich(p1,a,Guid.NewGuid());
        var c2=second.xemTomTatDatLich(p2,a,Guid.NewGuid());
        var overlap1=first.xemTomTatDatLich(p1,b,Guid.NewGuid());
        var overlap2=second.xemTomTatDatLich(p2,b,Guid.NewGuid());
        int TryBook(DieuKhienDatLich control,BookingChoice choice)
        {
            try {return control.xacNhanDatLich(choice);} catch(InvalidOperationException) {return 0;}
        }
        var ids=await Task.WhenAll(Task.Run(()=>TryBook(first,c1)),Task.Run(()=>TryBook(second,c2)));
        Assert.Single(ids,i=>i>0);
        var (won,choice)=ids[0]>0?(first,c1):(second,c2);
        int saved=won.xacNhanDatLich(choice);
        Assert.Equal(ids.Max(),saved);
        var overlap=ids[0]>0 ? overlap1 : overlap2;
        Assert.Throws<InvalidOperationException>(()=>won.xacNhanDatLich(overlap with {Request=overlap.Request with {Key=choice.Request.Key}}));
        Assert.Throws<InvalidOperationException>(()=>won.xacNhanDatLich(overlap));
        Assert.Throws<InvalidOperationException>(()=>staff.xemTomTatDatLich(choice.Request.Patient,b,Guid.NewGuid()));
        var other=ids[0]>0?p2:p1;
        Assert.True(staff.xacNhanDatLich(staff.xemTomTatDatLich(other,b,Guid.NewGuid()))>0);
        using var db=TestDatabase.Open();
        using var sql=db.CreateCommand();
        sql.CommandText="select count(*) from SUKIENLICHHEN s join LICHNHAC n on n.MaSuKien=s.MaSuKien join THONGBAO t on t.MaSuKien=s.MaSuKien where s.MaLichHen=@id";
        sql.Parameters.Add("@id",SqlDbType.Int).Value=saved;
        Assert.Equal(1,sql.ExecuteScalar());
    }
}
