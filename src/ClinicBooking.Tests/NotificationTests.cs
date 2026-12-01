using System.Data;
using ClinicBooking.Application;
using ClinicBooking.Domain;
using ClinicBooking.Infrastructure;
using Xunit;

namespace ClinicBooking.Tests;

internal sealed class FaultStore(IClinicStore inner) : IClinicStore
{
    public string? FailAfter {get;set;}
    public T Read<T>(Func<IClinicData,T> work)=>inner.Read(work);
    public T Write<T>(Func<IClinicData,T> work)=>inner.Write(d=>work(new FaultData(d,FailAfter)));
    private sealed class FaultData(IClinicData inner,string? command) : IClinicData
    {
        public DataTable Query(string key,params (string Name,object? Value)[] p)
        {
            var result=inner.Query(key,p);
            if(key==command) throw new InvalidOperationException("Lỗi ghi mô phỏng.");
            return result;
        }
        public DateTime UtcNow=>inner.UtcNow;
        public bool VerifyPassword(string password,string hash)=>inner.VerifyPassword(password,hash);
        public string HashPassword(string password)=>inner.HashPassword(password);
    }
}

[Collection("Administrative changes")]
public class NotificationTests
{
    [SqlFact]
    public async Task CommittedEventSurvivesFailedDeliveryAndTwoWorkersRecoverOnlyDueReminders()
    {
        var day=DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)).AddDays(65);
        var schedule=new DieuKhienLichLamViec(TestContext.Login("admin"));
        var r=new DuLieuLapLich("BS-DEMO-A",ScheduleMode.Supplement,day,day,"SANG",0,0,0,null,"",Guid.NewGuid());
        schedule.xacNhanTaoLich(schedule.deXuatTaoLich(r));
        var slots=schedule.xemCaVaKhungGioTheoNgay(r.Doctor,day).Slots;
        var start=slots.Rows[0].Field<DateTime>("BatDau");
        var midnight=day.ToDateTime(TimeOnly.MinValue).AddHours(-7);
        var clock=new TestClock(midnight.AddSeconds(-1));
        var store=new FaultStore(new ClinicStore(new Database(Environment.GetEnvironmentVariable("CLINICBOOKING_TEST_SQL")!),clock));
        var registry=new SessionRegistry(clock,TimeSpan.FromDays(1));
        var ticket=new DieuKhienDangNhap(store,registry).dangNhap("benhnhan1",Environment.GetEnvironmentVariable("CLINICBOOKING_DEMO_PASSWORD")!);
        var ctx=new ClinicContext(store,registry,ticket);var book=new DieuKhienDatLich(ctx);var inbox=new DieuKhienThongBao(ctx);
        int patient=book.layHoSoBenhNhanDangNhap().Field<int>("MaBenhNhan");
        BookingChoice Choice(int i)=>book.xemTomTatDatLich(patient,slots.Rows[i].Field<int>("MaKhungGio"),Guid.NewGuid());
        var beforeMidnight=book.xacNhanDatLich(Choice(3));
        clock.Now=midnight;
        var choice=Choice(0);
        store.FailAfter="LogWrite";
        Assert.Throws<InvalidOperationException>(()=>book.xacNhanDatLich(choice));
        using var cn=TestDatabase.Open();using var query=cn.CreateCommand();
        query.CommandText="select count(*) from LICHHEN where MaKhungGio=@slot";query.Parameters.AddWithValue("@slot",choice.Request.Slot);
        Assert.Equal(0,query.ExecuteScalar());
        store.FailAfter="AddNotice";int id=book.xacNhanDatLich(choice);
        Assert.DoesNotContain(inbox.xemDanhSachThongBao().AsEnumerable(),x=>x.Field<int>("MaLichHen")==id);
        store.FailAfter=null;var worker=new NotificationWorker(store);worker.Scan();
        int Notice(string type)=>inbox.xemDanhSachThongBao().AsEnumerable().Single(x=>x.Field<int>("MaLichHen")==id && x.Field<string>("LoaiThongBao")==type).Field<int>("MaThongBao");
        var original=inbox.xemThongBao(Notice("XACNHAN")).NoiDung;
        var noticeDay=DateOnly.FromDateTime(clock.Now.AddHours(7));
        Assert.Contains(inbox.xemDanhSachThongBao(noticeDay,noticeDay).AsEnumerable(),row=>row.Field<int>("MaLichHen")==id);
        Assert.DoesNotContain(inbox.xemDanhSachThongBao(null,noticeDay.AddDays(-1)).AsEnumerable(),row=>row.Field<int>("MaLichHen")==id);
        Assert.DoesNotContain(inbox.xemDanhSachThongBao(noticeDay.AddDays(1)).AsEnumerable(),row=>row.Field<int>("MaLichHen")==id);
        Assert.Throws<InvalidOperationException>(()=>inbox.xemDanhSachThongBao(noticeDay,noticeDay.AddDays(-1)));
        Assert.DoesNotContain(inbox.xemDanhSachThongBao(noticeDay,noticeDay).AsEnumerable(),row=>row.Field<int>("MaLichHen")==beforeMidnight);
        Assert.Contains(inbox.xemDanhSachThongBao(null,noticeDay.AddDays(-1)).AsEnumerable(),row=>row.Field<int>("MaLichHen")==beforeMidnight);
        Assert.Throws<UnauthorizedAccessException>(()=>new DieuKhienThongBao(TestContext.Login("benhnhan2")).xemThongBao(Notice("XACNHAN")));
        clock.Now=start.AddHours(-1);
        await Task.WhenAll(Task.Run(worker.Scan),Task.Run(new NotificationWorker(store).Scan));
        Assert.Contains("Nhắc lịch",inbox.xemThongBao(Notice("NHAC")).NoiDung);
        int late=book.xacNhanDatLich(Choice(1));
        clock.Now=slots.Rows[2].Field<DateTime>("BatDau").AddHours(-1);
        int boundary=book.xacNhanDatLich(Choice(2));
        clock.Now=slots.Rows[1].Field<DateTime>("BatDau");
        worker.Scan();
        query.CommandText="select count(*) from LICHNHAC n join SUKIENLICHHEN s on s.MaSuKien=n.MaSuKien where s.MaLichHen=@id";
        query.Parameters.AddWithValue("@id",boundary);Assert.Equal(0,query.ExecuteScalar());
        query.CommandText="select TrangThaiNhac from LICHNHAC n join SUKIENLICHHEN s on s.MaSuKien=n.MaSuKien where s.MaLichHen=@id";
        query.Parameters["@id"].Value=late;Assert.Equal("DA_NGUNG",query.ExecuteScalar());
        Assert.Equal(original,inbox.xemThongBao(Notice("XACNHAN")).NoiDung);
    }
}
