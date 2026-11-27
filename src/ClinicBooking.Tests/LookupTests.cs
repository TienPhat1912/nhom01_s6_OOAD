using System.Data;
using ClinicBooking.Application;
using ClinicBooking.Infrastructure;
using Xunit;

namespace ClinicBooking.Tests;

internal static class TestContext
{
    internal static ClinicContext Login(string username,TimeProvider? clock=null)
    {
        clock??=TimeProvider.System;
        var store=new ClinicStore(new Database(Environment.GetEnvironmentVariable("CLINICBOOKING_TEST_SQL")!),clock);
        var sessions=new SessionRegistry(clock,TimeSpan.FromHours(1));
        var ticket=new DieuKhienDangNhap(store,sessions).dangNhap(username,Environment.GetEnvironmentVariable("CLINICBOOKING_DEMO_PASSWORD")!);
        return new ClinicContext(store,sessions,ticket);
    }
}

public class LookupTests
{
    [SqlFact]
    public void StaleCatalogSelectionAndMissingIntroduction()
    {
        var context=TestContext.Login("nhanvien");
        var doctors=new DieuKhienTraCuuBacSi(context);
        var specialties=new DieuKhienChuyenKhoa(context);
        using var connection=TestDatabase.Open();
        using var command=connection.CreateCommand();
        command.CommandText="insert CHUYENKHOA values('TEST-LOOKUP',N'Khoa thử',null,1); insert BACSI values('TEST-LOOKUP','TEST-LOOKUP',null,N'Bác sĩ thử',null,1)";
        command.ExecuteNonQuery();
        Assert.Equal("Bác sĩ thử · Khoa thử",doctors.xemThongTinBacSi("TEST-LOOKUP"));
        Assert.Single(doctors.timBacSi("TEST-LOOKUP","").AsEnumerable());
        Assert.Single(specialties.traCuu("TEST-LOOKUP").AsEnumerable());
        command.CommandText="update CHUYENKHOA set DangHoatDong=0 where MaChuyenKhoa='TEST-LOOKUP'";
        command.ExecuteNonQuery();
        Assert.Throws<InvalidOperationException>(()=>specialties.chonChuyenKhoa("TEST-LOOKUP"));
        Assert.Throws<InvalidOperationException>(()=>doctors.chonBacSi("TEST-LOOKUP"));
        command.CommandText="update BACSI set DangHoatDong=0 where MaBacSi='TEST-LOOKUP'";
        command.ExecuteNonQuery();
        Assert.Throws<InvalidOperationException>(()=>doctors.xemThongTinBacSi("TEST-LOOKUP"));
    }

    [SqlFact]
    public void LookupIsReadOnlyAndChecksActiveStatusAtSelection()
    {
        var context=TestContext.Login("benhnhan2");
        var departments=new DieuKhienChuyenKhoa(context);
        Assert.NotEmpty(departments.moTraCuu().AsEnumerable());
        Assert.Empty(departments.traCuu("xxxx").AsEnumerable());
        Assert.Equal("NOI",departments.chonChuyenKhoa("NOI"));
        var doctors=new DieuKhienTraCuuBacSi(context);
        Assert.True(doctors.moTraCuu().Doctors.Rows.Count>=2);
        Assert.Single(doctors.timBacSi("NOI","BS-DEMO-A").AsEnumerable());
        Assert.Throws<InvalidOperationException>(()=>doctors.chonBacSi("missing"));
        Assert.Contains("Nội tổng quát",doctors.xemThongTinBacSi(doctors.chonBacSi("BS-DEMO-A")));
        var day=DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)).AddDays(2);
        var slots=new DieuKhienKhungGio(context);
        Assert.Equal(12,slots.xemKhungGio("BS-DEMO-A",day).Rows.Count);
        Assert.Empty(slots.xemKhungGio("BS-DEMO-A",day.AddYears(-1)).AsEnumerable());
        Assert.Throws<UnauthorizedAccessException>(()=>new DieuKhienKhungGio(TestContext.Login("bacsi1")).xemKhungGio("BS-DEMO-A",day));
    }
}
