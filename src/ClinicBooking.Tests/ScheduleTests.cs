using System.Data;
using ClinicBooking.Application;
using ClinicBooking.Domain;
using Xunit;

namespace ClinicBooking.Tests;

public class ScheduleTests
{
    [SqlFact]
    public void PreviewReplayAdjustmentAndAtomicConflict()
    {
        var controller=new DieuKhienLichLamViec(TestContext.Login("admin"));
        var day=DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)).AddDays(20);
        int mask=1<<(((int)day.DayOfWeek+6)%7);
        var request=new DuLieuLapLich("BS-DEMO-B",ScheduleMode.Recurring,day,day.AddDays(7),"SANG",mask,0,0,null,"",Guid.NewGuid());
        var proposal=controller.deXuatTaoLich(request);
        Assert.Throws<InvalidOperationException>(()=>controller.xacNhanDongKhungGio(proposal));
        Assert.Throws<InvalidOperationException>(()=>controller.xacNhanDieuChinh(proposal));
        Assert.Empty(controller.xemLichLamViec(request.Doctor,day,day.AddDays(7)).Slots.AsEnumerable());
        var rule=controller.xacNhanTaoLich(proposal);
        Assert.Equal(rule,controller.xacNhanTaoLich(proposal));
        Assert.Throws<InvalidOperationException>(()=>controller.deXuatTaoLich(request with {Shift="CHIEU"}));
        var rows=controller.xemLichLamViec(request.Doctor,day,day.AddDays(7)).Slots;
        Assert.Equal(24,rows.Rows.Count);
        var close=request with {Mode=ScheduleMode.Close,ShiftId=rows.Rows[0].Field<int>("MaCaNgay"),
            SlotId=rows.Rows[0].Field<int>("MaKhungGio"),Reason="Họp",RequestId=Guid.NewGuid()};
        var original=TestContext.Login("admin").Read((data,scope)=>new LichLamViec(data)
            .timKetQuaYeuCau(scope.Account(),request.RequestId.ToString("D")));
        Assert.Equal(rule,original!.MaQuyTac);
        Assert.All(original.CacCa,c=>Assert.Equal(12,c.Khung.Count));
        Assert.NotEmpty(original.CacCa);
        var stale=controller.deNghiDong(close);
        controller.xacNhanDongKhungGio(controller.deNghiDong(close with {RequestId=Guid.NewGuid()}));
        Assert.Throws<InvalidOperationException>(()=>controller.xacNhanDongKhungGio(stale));
        controller.xacNhanDieuChinh(controller.deXuatDieuChinh(close with {Mode=ScheduleMode.Reopen,RequestId=Guid.NewGuid()}));
        var replacement=request with {Mode=ScheduleMode.ReplaceRule,RuleId=rule,Shift="CHIEU",RequestId=Guid.NewGuid()};
        var successor=controller.xacNhanDieuChinh(controller.deXuatDieuChinh(replacement));
        rows=controller.xemLichLamViec(request.Doctor,day,day.AddDays(7)).Slots;
        Assert.Equal(36,rows.Rows.Count);
        Assert.Equal(rule,rows.Rows[0].Field<int?>("MaQuyTacNguon"));
        Assert.True(rows.Rows[0].Field<bool>("DaChinhRieng"));
        var extend=replacement with {Mode=ScheduleMode.Extend,RuleId=successor,End=day.AddDays(14),RequestId=Guid.NewGuid()};
        controller.xacNhanDieuChinh(controller.deXuatDieuChinh(extend));
        var move=extend with {Mode=ScheduleMode.Move,Start=day.AddDays(14),Shift="SANG",RequestId=Guid.NewGuid(),
            ShiftId=controller.xemLichLamViec(request.Doctor,extend.End,extend.End).Slots.Rows[0].Field<int>("MaCaNgay")};
        controller.xacNhanDieuChinh(controller.deXuatDieuChinh(move));
        Assert.Equal("SANG",controller.xemLichLamViec(request.Doctor,move.Start,move.Start).Slots.Rows[0]["MaCa"]);
        var doctor=new DieuKhienLichLamViec(TestContext.Login("bacsi2"));
        Assert.Equal(12,doctor.xemLichLamViec("",move.Start,move.Start).Slots.Rows.Count);
        Assert.Throws<UnauthorizedAccessException>(()=>doctor.xemLichLamViec("BS-DEMO-A",day,day));
        Assert.Throws<UnauthorizedAccessException>(()=>doctor.xacNhanTaoLich(proposal));
    }

    [SqlFact]
    public void NewAppointmentAfterPreviewPreventsClosingEntireShift()
    {
        var controller=new DieuKhienLichLamViec(TestContext.Login("admin"));
        var day=DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)).AddDays(40);
        var create=new DuLieuLapLich("BS-DEMO-A",ScheduleMode.Supplement,day,day,"SANG",0,0,0,null,"",Guid.NewGuid());
        var shift=controller.xacNhanTaoLich(controller.deXuatTaoLich(create));
        var row=controller.xemCaVaKhungGioTheoNgay(create.Doctor,day).Slots.Rows[0];
        var close=create with {Mode=ScheduleMode.Close,ShiftId=shift,RequestId=Guid.NewGuid(),Reason="Bảo trì"};
        var preview=controller.deNghiDong(close);
        using var db=TestDatabase.Open();
        using var command=db.CreateCommand();
        command.CommandText="insert LICHHEN(MaBenhNhan,MaKhungGio,TrangThai) select min(MaBenhNhan),@slot,N'Đã xác nhận' from BENHNHAN";
        command.Parameters.Add("@slot",SqlDbType.Int).Value=row["MaKhungGio"];
        command.ExecuteNonQuery();
        Assert.Throws<InvalidOperationException>(()=>controller.xacNhanDongKhungGio(preview));
        Assert.All(controller.xemCaVaKhungGioTheoNgay(create.Doctor,day).Slots.AsEnumerable(),r=>Assert.True(r.Field<bool>("DangMo") && r.Field<bool>("CaMo")));
    }
}
