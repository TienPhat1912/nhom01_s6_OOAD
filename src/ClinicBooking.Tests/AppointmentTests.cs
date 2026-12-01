using System.Data;
using ClinicBooking.Application;
using ClinicBooking.Domain;
using Xunit;

namespace ClinicBooking.Tests;

public class AppointmentTests
{
    [Fact]
    public void ExactTwoHoursAndReceptionCutoffs()
    {
        var now=DateTime.UtcNow;
        var a=new LichHen(new KhungGio {batDau=now.AddHours(2)}) {trangThai=TrangThaiLichHen.DaXacNhan};
        Assert.True(a.coTheDoiHuy(now,false));
        Assert.False(a.coTheDoiHuy(now.AddTicks(1),false));
        Assert.True(a.coTheDoiHuy(now.AddHours(2).AddTicks(-1),true));
        Assert.False(a.coTheDoiHuy(now.AddHours(2),true));
        a.huy(); Assert.False(a.coTheDoiHuy(now,true));
    }

    [SqlFact]
    public void RescheduleThenCancelReleasesSlotsAndPermitsClosing()
    {
        var mine=TestContext.Login("benhnhan1");
        var appointments=new DieuKhienLichHen(mine);
        var staff=new DieuKhienLichHen(TestContext.Login("nhanvien"));
        var schedule=new DieuKhienLichLamViec(TestContext.Login("admin"));
        var day=DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)).AddDays(55);
        var request=new DuLieuLapLich("BS-DEMO-A",ScheduleMode.Supplement,day,day,"SANG",0,0,0,null,"",Guid.NewGuid());
        int shift=schedule.xacNhanTaoLich(schedule.deXuatTaoLich(request));
        var slots=schedule.xemCaVaKhungGioTheoNgay(request.Doctor,day).Slots;
        int old=slots.Rows[0].Field<int>("MaKhungGio"),next=slots.Rows[1].Field<int>("MaKhungGio");
        var booking=new DieuKhienDatLich(mine);
        var patient=booking.layHoSoBenhNhanDangNhap().Field<int>("MaBenhNhan");
        int id=booking.xacNhanDatLich(booking.xemTomTatDatLich(patient,old,Guid.NewGuid()));
        var other=TestContext.Login("benhnhan2");
        Assert.Null(other.Read((d,s)=>new LichHen(storage:d).layChiTietVaTrangThaiHienTai(new() {maLichHen=id},s.PhamViTruyCap())));
        Assert.Null(mine.Read((d,s)=>new LichHen(storage:d).layChiTietVaTrangThaiHienTai(new() {maLichHen=-1},s.PhamViTruyCap())));
        var detail=mine.Read((d,s)=>new LichHen(storage:d).layChiTietVaTrangThaiHienTai(new() {maLichHen=id},s.PhamViTruyCap()));
        Assert.Equal(id,detail!.Id);
        Assert.Equal("Đã xác nhận",detail.Status);
        var close=request with {Mode=ScheduleMode.Close,ShiftId=shift,SlotId=old,Reason="Họp",RequestId=Guid.NewGuid()};
        Assert.Throws<InvalidOperationException>(()=>schedule.deNghiDong(close));
        Assert.Throws<UnauthorizedAccessException>(()=>new DieuKhienLichHen(TestContext.Login("benhnhan2")).moHuyLich(id));
        Assert.Throws<InvalidOperationException>(()=>staff.deXuatDoiLich(id,next,"",Guid.NewGuid()));
        Assert.Throws<InvalidOperationException>(()=>appointments.deXuatDoiLich(id,old,"",Guid.NewGuid()));
        Assert.Throws<InvalidOperationException>(()=>staff.deXuatHuyLich(id,"",Guid.NewGuid()));
        var proposal=staff.deXuatDoiLich(id,next,"Bệnh nhân yêu cầu",Guid.NewGuid());
        var closeNext=close with {SlotId=next,RequestId=Guid.NewGuid()};
        schedule.xacNhanDongKhungGio(schedule.deNghiDong(closeNext));
        Assert.Throws<InvalidOperationException>(()=>staff.xacNhanDoiLich(proposal));
        Assert.Equal(old,appointments.xemChiTiet(id).Slot.maKhungGio);
        schedule.xacNhanDieuChinh(schedule.deXuatDieuChinh(closeNext with {Mode=ScheduleMode.Reopen,RequestId=Guid.NewGuid()}));
        Assert.Equal(id,staff.xacNhanDoiLich(proposal));
        Assert.Equal(id,staff.xacNhanDoiLich(proposal));
        Assert.Equal(next,staff.xemLichDaChon(id).Slot.maKhungGio);
        Assert.Single(staff.traCuuLichHen(day,day,id.ToString()).AsEnumerable());
        schedule.xacNhanDongKhungGio(schedule.deNghiDong(close));
        var cancel=appointments.deXuatHuyLich(id,"",Guid.NewGuid());
        appointments.xacNhanHuyLich(cancel); appointments.xacNhanHuyLich(cancel);
        Assert.Equal("Đã hủy",appointments.moHuyLich(id).Status);
        Assert.Equal(next,appointments.xemChiTiet(id).Slot.maKhungGio);
        using var db=TestDatabase.Open();
        using var command=db.CreateCommand();
        command.CommandText="select count(*) from SUKIENLICHHEN s join THONGBAO b on b.MaSuKien=s.MaSuKien where s.MaLichHen=@id";
        command.Parameters.Add("@id",SqlDbType.Int).Value=id;
        Assert.Equal(3,command.ExecuteScalar());
        command.CommandText="select count(*) from LICHNHAC n join SUKIENLICHHEN s on s.MaSuKien=n.MaSuKien where s.MaLichHen=@id and n.TrangThaiNhac='CHO'";
        Assert.Equal(0,command.ExecuteScalar());
    }
}
