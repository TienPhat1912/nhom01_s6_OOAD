using System.Data;
using ClinicBooking.Application;
using ClinicBooking.Domain;
using Xunit;

namespace ClinicBooking.Tests;

internal sealed class TestClock(DateTime now) : TimeProvider
{
    public DateTime Now {get;set;}=now;
    public override DateTimeOffset GetUtcNow()=>new(DateTime.SpecifyKind(Now,DateTimeKind.Utc));
}

public class ReceptionTests
{
    [SqlFact]
    public async Task CheckInBeforeEndAndNoShowAtEndWriteOneEventEach()
    {
        var book=new DieuKhienDatLich(TestContext.Login("benhnhan1"));
        var schedule=new DieuKhienLichLamViec(TestContext.Login("admin"));
        var day=DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)).AddDays(61);
        var r=new ScheduleRequest("BS-DEMO-A",ScheduleMode.Supplement,day,day,"SANG",0,0,0,null,"",Guid.NewGuid());
        schedule.xacNhanTaoLich(schedule.deXuatTaoLich(r));
        var slots=schedule.xemCaVaKhungGioTheoNgay(r.Doctor,day).Slots;
        int patient=book.layHoSoBenhNhanDangNhap().Field<int>("MaBenhNhan");
        int Book(int index)=>book.xacNhanDatLich(book.xemTomTatDatLich(patient,slots.Rows[index].Field<int>("MaKhungGio"),Guid.NewGuid()));
        int a=Book(0), b=Book(1);
        var clock=new TestClock(slots.Rows[0].Field<DateTime>("KetThuc").AddTicks(-1));
        var first=new DieuKhienTiepNhan(TestContext.Login("nhanvien",clock));
        var second=new DieuKhienTiepNhan(TestContext.Login("nhanvien",clock));
        var selected=first.xemLichTiepNhan(a);
        var early=new DieuKhienTiepNhan(TestContext.Login("nhanvien",new TestClock(selected.Slot.batDau.AddDays(-1))));
        Assert.Throws<InvalidOperationException>(()=>early.xacNhanDenKham(selected,true));
        Assert.Throws<InvalidOperationException>(()=>first.xacNhanDenKham(selected,false));
        Assert.Throws<UnauthorizedAccessException>(()=>new DieuKhienTiepNhan(TestContext.Login("bacsi1")).xemLichQuaGio(a));
        var outcomes=await Task.WhenAll(Task.Run(()=>first.xacNhanDenKham(selected,true)),Task.Run(()=>second.xacNhanDenKham(selected,true)));
        Assert.All(outcomes,x=>Assert.Equal("Đã tiếp nhận",x));
        var late=second.xemLichQuaGio(b);
        Assert.Throws<InvalidOperationException>(()=>second.ghiNhanKhongDen(late));
        clock.Now=late.Slot.ketThuc;
        Assert.Throws<InvalidOperationException>(()=>second.xacNhanDenKham(late,true));
        Assert.Throws<InvalidOperationException>(()=>second.ghiNhanKhongDen(selected));
        Assert.Equal("Không đến",second.ghiNhanKhongDen(late));
        Assert.Equal("Không đến",first.ghiNhanKhongDen(late));
        Assert.Throws<InvalidOperationException>(()=>first.xacNhanDenKham(late,true));
        Assert.Equal("Đã tiếp nhận",new DieuKhienLichHen(TestContext.Login("bacsi1")).xemChiTiet(a).Status);
        using var db=TestDatabase.Open();using var q=db.CreateCommand();
        q.CommandText="select count(*) from SUKIENLICHHEN where MaLichHen in (@a,@b) and LoaiSuKien in ('TIEPNHAN','KHONGDEN')";
        q.Parameters.AddWithValue("@a",a);q.Parameters.AddWithValue("@b",b);
        Assert.Equal(2,q.ExecuteScalar());
        q.CommandText="select count(*) from LICHNHAC n join SUKIENLICHHEN s on s.MaSuKien=n.MaSuKien where s.MaLichHen in (@a,@b) and n.TrangThaiNhac='CHO'";
        Assert.Equal(0,q.ExecuteScalar());
    }
}
