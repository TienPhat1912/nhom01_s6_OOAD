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
        var fixture=doctors.xemBacSiCanSua("BS-DEMO-A");
        Assert.Throws<InvalidOperationException>(()=>doctors.deXuatCapNhatBacSi(fixture with {Active=false}));
        specialties.xacNhanCapNhatChuyenKhoa(specialties.deXuatCapNhatChuyenKhoa(e with {Active=false}));
        Assert.Throws<InvalidOperationException>(()=>doctors.deXuatThemBacSi(doctor with {Id="TEST-NEW"}));
        Assert.False(specialties.xemChuyenKhoaCanSua(e.Id).Active);
    }
}
