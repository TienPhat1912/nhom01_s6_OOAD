using System.Data;
using System.Diagnostics;
using ClinicBooking.Application;
using ClinicBooking.Domain;
using ClinicBooking.Infrastructure;
using Microsoft.Data.SqlClient;

namespace ClinicBooking.WindowsChecks;

internal static class Performance
{
    internal static async Task<int> Run()
    {
        var store=new ClinicStore(Database.FromEnvironment(),TimeProvider.System);
        var registry=new SessionRegistry(TimeProvider.System,TimeSpan.FromHours(1));
        var login=new DieuKhienDangNhap(store,registry);
        var password=Environment.GetEnvironmentVariable("CLINICBOOKING_DEMO_PASSWORD")!;
        ClinicContext SignIn(string name)=>new(store,registry,login.dangNhap(name,password));
        int[] patients=Enumerable.Range(0,20).Select(i=>new DieuKhienDangKy(store).dangKy($"load{i}",password,new($"BN tải {i}",null,null,null))).ToArray();
        using var db=new SqlConnection(Environment.GetEnvironmentVariable("CLINICBOOKING_SQLSERVER"));
        await db.OpenAsync();using var seed=db.CreateCommand();
        seed.CommandText="""
            set xact_abort on;
            begin transaction;
            insert BACSI values('BS-LOAD','NOI',null,N'Bác sĩ kiểm thử tải',null,1);
            declare @today date=convert(date,dateadd(hour,7,sysutcdatetime()));
            ;with days as (select top(210) row_number() over(order by object_id) as n from sys.all_objects)
            insert CATHEONGAY select 'BS-LOAD',null,d,shift,st,dateadd(hour,4,st),1,0 from days
            cross apply(values(dateadd(day,-n,@today))) a(d)
            cross join(values('SANG',0),('CHIEU',6)) s(shift,h)
            cross apply(values(dateadd(hour,h,cast(d as datetime2)))) b(st);
            insert KHUNGGIO select c.MaCaNgay,dateadd(minute,20*i,c.BatDau),dateadd(minute,20*i+20,c.BatDau),1
            from CATHEONGAY c cross join (values(0),(1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11)) nums(i)
            where c.MaBacSi='BS-LOAD' and c.NgayLamViec<@today;
            ;with slots as (select top(5000) k.MaKhungGio,row_number() over(order by k.MaKhungGio) n
            from KHUNGGIO k join CATHEONGAY c on c.MaCaNgay=k.MaCaNgay where c.NgayLamViec<@today and c.MaBacSi='BS-LOAD' order by k.MaKhungGio)
            insert LICHHEN select b.MaBenhNhan,slots.MaKhungGio,N'Đã tiếp nhận' from slots
            join TAIKHOAN t on t.TenDangNhap=concat('load',(n-1)%20) join BENHNHAN b on b.MaTaiKhoan=t.MaTaiKhoan;
            insert SUKIENLICHHEN select l.MaLichHen,t.MaTaiKhoan,x.typ,dateadd(hour,x.h,k.BatDau),x.prev,x.nxt,x.oldslot,k.MaKhungGio,null
            from LICHHEN l join KHUNGGIO k on k.MaKhungGio=l.MaKhungGio join BENHNHAN b on b.MaBenhNhan=l.MaBenhNhan
            cross apply(values('DAT',-24,cast(null as nvarchar(24)),N'Đã xác nhận',cast(null as int),b.MaTaiKhoan),
            ('TIEPNHAN',0,N'Đã xác nhận',N'Đã tiếp nhận',k.MaKhungGio,(select MaTaiKhoan from TAIKHOAN where TenDangNhap='nhanvien'))) x(typ,h,prev,nxt,oldslot,actor)
            join TAIKHOAN t on t.MaTaiKhoan=x.actor where k.BatDau<dateadd(day,-1,sysutcdatetime()) and l.TrangThai=N'Đã tiếp nhận' and not exists(select 1 from SUKIENLICHHEN s where s.MaLichHen=l.MaLichHen);
            commit;
            select count(*) from LICHHEN;
            """;
        Console.WriteLine($"Database {db.Database}: {await seed.ExecuteScalarAsync()} appointments before load");
        var day=DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)).AddDays(100);
        var r=new ScheduleRequest("BS-LOAD",ScheduleMode.Recurring,day,day.AddDays(55),"SANG",127,0,0,null,"",Guid.NewGuid(),true);
        var calendar=new DieuKhienLichLamViec(SignIn("admin"));
        var timer=Stopwatch.StartNew();calendar.xacNhanTaoLich(calendar.deXuatTaoLich(r));timer.Stop();
        var slots=calendar.xemLichLamViec(r.Doctor,day,r.End).Slots;
        Console.WriteLine($"8 weeks / {slots.Rows.Count} slots: {timer.ElapsedMilliseconds} ms");
        bool passed=slots.Rows.Count==1344 && timer.ElapsedMilliseconds<=10000;
        var sessions=new ClinicContext[20];var appts=new int[20];
        async Task Measure(string op,int limit,Action<int> work)
        {
            using var gate=new Barrier(20);
            var tasks=Enumerable.Range(0,20).Select(i=>Task.Factory.StartNew(()=>
            {
                gate.SignalAndWait();var sw=Stopwatch.StartNew();work(i);return sw.Elapsed.TotalMilliseconds;
            },CancellationToken.None,TaskCreationOptions.LongRunning,TaskScheduler.Default)).ToArray();
            var times=(await Task.WhenAll(tasks)).Order().ToArray();
            var count=times.Count(t=>t<=limit);
            Console.WriteLine($"{op}: {count}/20 within {limit} ms, p95 {times[18]:F1} ms, max {times[19]:F1} ms");
            passed &= count>=19;
        }
        await Measure("login",3000,i=>sessions[i]=SignIn($"load{i}"));
        await Measure("doctor lookup",3000,i=>new DieuKhienTraCuuBacSi(sessions[i]).timBacSi("NOI",""));
        await Measure("appointments",3000,i=>
        {
            if(new DieuKhienLichHen(sessions[i]).xemDanhSachLichHen(day.AddDays(-400),r.End,"").Rows.Count<250)
                throw new InvalidOperationException("Lịch sử kiểm thử chưa đủ.");
        });
        int Slot(int i)=>slots.Rows[i].Field<int>("MaKhungGio");
        await Measure("book",5000,i=>
        {
            var c=new DieuKhienDatLich(sessions[i]);appts[i]=c.xacNhanDatLich(c.xemTomTatDatLich(patients[i],Slot(i),Guid.NewGuid()));
        });
        await Measure("move",5000,i=>
        {
            var c=new DieuKhienLichHen(sessions[i]);c.xacNhanDoiLich(c.deXuatDoiLich(appts[i],Slot(i+24),"",Guid.NewGuid()));
        });
        await Measure("cancel",5000,i=>
        {
            var c=new DieuKhienLichHen(sessions[i]);c.xacNhanHuyLich(c.deXuatHuyLich(appts[i],"",Guid.NewGuid()));
        });
        foreach(var (id,i) in appts.Select((id,i)=>(id,i)))
            if (new DieuKhienLichHen(sessions[i]).xemChiTiet(id).Status!="Đã hủy") throw new InvalidOperationException("Trạng thái sau tải sai.");
        return passed?0:1;
    }
}
