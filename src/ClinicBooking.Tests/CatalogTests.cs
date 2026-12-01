using ClinicBooking.Application;
using ClinicBooking.Domain;
using Xunit;

namespace ClinicBooking.Tests;

public class CatalogTests
{
    [SqlFact]
    public void CatalogChangesRecheckReferencesAndPreserveHistory()
    {
        var context=TestContext.Login("admin");var specialties=new DieuKhienChuyenKhoa(context);var doctors=new DieuKhienBacSi(context);
        var e=new CatalogEntry("TEST-CK","Chuyên khoa kiểm thử","",true);
        specialties.xacNhanThemChuyenKhoa(specialties.deXuatThemChuyenKhoa(e));
        Assert.Throws<InvalidOperationException>(()=>specialties.deXuatThemChuyenKhoa(e));
        var doctor=new CatalogEntry("TEST-BS","BS kiểm thử","",true,e.Id);
        doctors.xacNhanThemBacSi(doctors.deXuatThemBacSi(doctor));
        var proposal=doctors.deXuatCapNhatBacSi(doctor with {Name="Tên mới"});
        doctors.xacNhanCapNhatBacSi(doctors.deXuatCapNhatBacSi(doctor with {Text="Cập nhật đồng thời"}));
        Assert.Throws<InvalidOperationException>(()=>doctors.xacNhanCapNhatBacSi(proposal));
        Assert.Throws<InvalidOperationException>(()=>doctors.deXuatCapNhatBacSi(doctor with {Name="Ghi đè"},doctor));
        var fixture=doctors.xemBacSiCanSua("BS-DEMO-A");
        Assert.Throws<InvalidOperationException>(()=>doctors.deXuatCapNhatBacSi(fixture with {Active=false}));
        specialties.xacNhanCapNhatChuyenKhoa(specialties.deXuatCapNhatChuyenKhoa(e with {Active=false}));
        Assert.Throws<InvalidOperationException>(()=>doctors.deXuatThemBacSi(doctor with {Id="TEST-NEW"}));
        Assert.False(specialties.xemChuyenKhoaCanSua(e.Id).Active);
    }

    [SqlFact]
    public void DoctorTransferPreservesTheFormerSlotOfAMovedAppointment()
    {
        var admin=TestContext.Login("admin");
        var doctors=new DieuKhienBacSi(admin);
        var specialties=new DieuKhienChuyenKhoa(admin);
        var target=new CatalogEntry("TEST-HIST-CK","Khoa đích","",true);
        specialties.xacNhanThemChuyenKhoa(specialties.deXuatThemChuyenKhoa(target));
        var oldDoctor=new CatalogEntry("TEST-HIST-BS","Bác sĩ ban đầu","",true,"NOI");
        doctors.xacNhanThemBacSi(doctors.deXuatThemBacSi(oldDoctor));
        var day=DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)).AddDays(88);
        var schedules=new DieuKhienLichLamViec(admin);
        int FirstSlot(string doctor)
        {
            var request=new DuLieuLapLich(doctor,ScheduleMode.Supplement,day,day,"SANG",0,0,0,null,"",Guid.NewGuid());
            schedules.xacNhanTaoLich(schedules.deXuatTaoLich(request));
            return (int)schedules.xemCaVaKhungGioTheoNgay(doctor,day).Slots.Rows[0]["MaKhungGio"];
        }
        var oldSlot=FirstSlot(oldDoctor.Id);
        var newSlot=FirstSlot("BS-DEMO-B");
        var patient=TestContext.Login("benhnhan1");
        var booking=new DieuKhienDatLich(patient);
        var visits=new DieuKhienLichHen(patient);
        int patientId=(int)booking.layHoSoBenhNhanDangNhap()["MaBenhNhan"];
        var id=booking.xacNhanDatLich(booking.xemTomTatDatLich(patientId,oldSlot,Guid.NewGuid()));
        visits.xacNhanDoiLich(visits.deXuatDoiLich(id,newSlot,"",Guid.NewGuid()));
        Assert.Throws<InvalidOperationException>(()=>doctors.deXuatCapNhatBacSi(oldDoctor with {Specialty=target.Id}));
        Assert.Equal(oldDoctor.Specialty,doctors.xemBacSiCanSua(oldDoctor.Id).Specialty);
        var detail = visits.xemChiTiet(id);
        Assert.Equal(newSlot,detail.Slot.maKhungGio);
        var linked = admin.Read((data,_) => new LichHen(storage:data)
            .layLichHenLienQuan(new BacSi {maBacSi="BS-DEMO-B"},day,day));
        var visit = Assert.Single(linked,x=>x.maLichHen==id);
        Assert.Equal(patientId,visit.maBenhNhan);
        Assert.Equal(newSlot,visit.maKhungGio);
        Assert.True(visit.coTheDoiHuy(detail.Slot.batDau.AddHours(-2),false));
        Assert.False(visit.coTheDoiHuy(detail.Slot.batDau.AddHours(-2).AddTicks(1),false));
    }
}
