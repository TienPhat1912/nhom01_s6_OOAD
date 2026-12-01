using System.Data;
using ClinicBooking.Application;
using ClinicBooking.Domain;
using ClinicBooking.Infrastructure;
using Xunit;

namespace ClinicBooking.Tests;

[Collection("Administrative changes")]
public class GuardMatrixTests
{
    [SqlFact]
    public void TransactionFaultRollsBackRegistrationScheduleAndBooking()
    {
        var database=new Database(Environment.GetEnvironmentVariable("CLINICBOOKING_TEST_SQL")!);
        var store=new FaultStore(new ClinicStore(database,TimeProvider.System));
        var sessions=new SessionRegistry(TimeProvider.System,TimeSpan.FromHours(1));
        var password=Environment.GetEnvironmentVariable("CLINICBOOKING_DEMO_PASSWORD")!;
        ClinicContext Login(string name)=>new(store,sessions,new DieuKhienDangNhap(store,sessions).dangNhap(name,password));
        using var db=TestDatabase.Open();using var q=db.CreateCommand();
        string Snapshot()
        {
            q.CommandText="select concat((select count(*) from TAIKHOAN),'/',(select count(*) from BENHNHAN),'/',(select count(*) from QUYTACLICH),'/',(select count(*) from CATHEONGAY),'/',(select count(*) from KHUNGGIO),'/',(select count(*) from LICHHEN),'/',(select count(*) from SUKIENLICHHEN),'/',(select count(*) from LICHNHAC),'/',(select count(*) from THONGBAO),'/',(select count(*) from NHATKYTHAOTAC))";
            return (string)q.ExecuteScalar()!;
        }
        var before=Snapshot();store.FailAfter="AddPatient";
        Assert.Throws<InvalidOperationException>(()=>new DieuKhienDangKy(store).dangKy("fault-matrix",password,new("BN",null,null,null)));
        Assert.Equal(before,Snapshot());
        var schedule=new DieuKhienLichLamViec(Login("admin"));
        var day=DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)).AddDays(91);
        var request=new DuLieuLapLich("BS-DEMO-A",ScheduleMode.Recurring,day,day,"SANG",127,0,0,null,"",Guid.NewGuid());
        var preview=schedule.deXuatTaoLich(request);store.FailAfter="AddSlot";
        Assert.Throws<InvalidOperationException>(()=>schedule.xacNhanTaoLich(preview));Assert.Equal(before,Snapshot());
        store.FailAfter=null;int rule=schedule.xacNhanTaoLich(preview);
        Assert.Equal(rule,schedule.xacNhanTaoLich(preview));
        var book=new DieuKhienDatLich(Login("benhnhan1"));
        int patient=book.layHoSoBenhNhanDangNhap().Field<int>("MaBenhNhan");
        var slots=schedule.xemCaVaKhungGioTheoNgay(request.Doctor,day).Slots;
        var choice=book.xemTomTatDatLich(patient,slots.Rows[0].Field<int>("MaKhungGio"),Guid.NewGuid());
        before=Snapshot();store.FailAfter="LogWrite";
        Assert.Throws<InvalidOperationException>(()=>book.xacNhanDatLich(choice));Assert.Equal(before,Snapshot());
        store.FailAfter="AddReminder";
        Assert.Throws<InvalidOperationException>(()=>book.xacNhanDatLich(choice));Assert.Equal(before,Snapshot());
        store.FailAfter=null;Assert.Equal(book.xacNhanDatLich(choice),book.xacNhanDatLich(choice));
    }

    [SqlFact]
    public void SchedulePreviewRejectsInvalidPeriodClosedPastOccupiedAndChangedRows()
    {
        var admin=new DieuKhienLichLamViec(TestContext.Login("admin"));
        var day=DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)).AddDays(96);
        var r=new DuLieuLapLich("BS-DEMO-B",ScheduleMode.Recurring,day,day.AddDays(7),"SANG",127,0,0,null,"",Guid.NewGuid());
        void Invalid(DuLieuLapLich rejected)=>Assert.Throws<InvalidOperationException>(()=>admin.deXuatTaoLich(rejected));
        Invalid(r with {End=day.AddDays(-1)});Invalid(r with {Weekdays=0});
        Invalid(r with {Start=day.AddDays(-150)});Invalid(r with {Doctor="absent"});
        var planned=admin.deXuatTaoLich(r);
        var extra=r with {Mode=ScheduleMode.Supplement,Start=day.AddDays(7),RequestId=Guid.NewGuid()};
        int shift=admin.xacNhanTaoLich(admin.deXuatTaoLich(extra));
        Assert.Throws<InvalidOperationException>(()=>admin.xacNhanTaoLich(planned));
        Assert.Empty(admin.xemCaVaKhungGioTheoNgay(r.Doctor,day).Slots.AsEnumerable());
        var close=extra with {ShiftId=shift,Mode=ScheduleMode.Close,Reason="Họp",RequestId=Guid.NewGuid()};
        admin.xacNhanDongKhungGio(admin.deNghiDong(close));
        Invalid(extra with {RequestId=Guid.NewGuid()});
        Assert.Throws<InvalidOperationException>(()=>admin.deNghiDong(close));
        var open=close with {Mode=ScheduleMode.Reopen,RequestId=Guid.NewGuid()};
        var preview=admin.deXuatDieuChinh(open);
        Assert.All(admin.xemCaVaKhungGioTheoNgay(r.Doctor,extra.Start).Slots.AsEnumerable(),row=>Assert.False(row.Field<bool>("DangMo")));
        admin.xacNhanDieuChinh(preview);
        Assert.Throws<InvalidOperationException>(()=>admin.deXuatDieuChinh(open with {RequestId=Guid.NewGuid()}));
    }

    [SqlFact]
    public void CatalogAndIdentityProposalsGuardRequiredFieldsRolesAndStaleUpdates()
    {
        var ctx=TestContext.Login("admin");
        var doctors=new DieuKhienBacSi(ctx);var departments=new DieuKhienChuyenKhoa(ctx);
        var e=new CatalogEntry("MATRIX-CK","Khoa thử","",true);
        Assert.Throws<InvalidOperationException>(()=>departments.deXuatThemChuyenKhoa(e with {Name=""}));
        departments.xacNhanThemChuyenKhoa(departments.deXuatThemChuyenKhoa(e));
        Assert.Throws<InvalidOperationException>(()=>departments.deXuatCapNhatChuyenKhoa(e with {Name=""}));
        var old=departments.deXuatCapNhatChuyenKhoa(e with {Name="Phiên một"});
        departments.xacNhanCapNhatChuyenKhoa(departments.deXuatCapNhatChuyenKhoa(e with {Name="Phiên hai"}));
        Assert.Throws<InvalidOperationException>(()=>departments.xacNhanCapNhatChuyenKhoa(old));
        var bs=new CatalogEntry("MATRIX-BS","Bác sĩ","",true,e.Id);
        Assert.Throws<InvalidOperationException>(()=>doctors.deXuatThemBacSi(bs with {Name=""}));
        doctors.xacNhanThemBacSi(doctors.deXuatThemBacSi(bs));
        Assert.Throws<InvalidOperationException>(()=>doctors.deXuatThemBacSi(bs));
        Assert.Throws<InvalidOperationException>(()=>doctors.deXuatCapNhatBacSi(bs with {Specialty="missing"}));
        Assert.Throws<UnauthorizedAccessException>(()=>new DieuKhienBacSi(TestContext.Login("nhanvien")).deXuatThemBacSi(bs));
        var accounts=new DieuKhienTaiKhoan(ctx);
        var issue=new AccountIssue("matrix-bs","Bác sĩ","BS",bs.Id,null,null);
        var password=Environment.GetEnvironmentVariable("CLINICBOOKING_DEMO_PASSWORD")!;
        Assert.Throws<InvalidOperationException>(()=>accounts.deXuatCapTaiKhoan(issue with {Role="BN"},password));
        var id=accounts.xacNhanCapTaiKhoan(issue,password);
        Assert.Throws<InvalidOperationException>(()=>accounts.deXuatCapTaiKhoan(issue with {Login="matrix-linked"},password));
        var a=accounts.xemTaiKhoan(id);
        Assert.Throws<InvalidOperationException>(()=>accounts.deXuatCapNhatTaiKhoan(new(a,a with {Login="admin"})));
        Assert.Throws<InvalidOperationException>(()=>accounts.deXuatCapNhatTaiKhoan(new(a,a with {Role="NV"})));
        var change=new DuLieuSuaTaiKhoan(a,a with {Name="Cập nhật"});
        accounts.xacNhanCapNhatTaiKhoan(change);
        Assert.Throws<InvalidOperationException>(()=>accounts.xacNhanCapNhatTaiKhoan(change));
        var profile=new DieuKhienHoSo(TestContext.Login("benhnhan1"));
        int account=(int)profile.xemHoSoCaNhan().MaTaiKhoan;
        Assert.Throws<InvalidOperationException>(()=>profile.capNhatHoSo(account,new("","bad",null,null)));
        Assert.Throws<InvalidOperationException>(()=>new DieuKhienMatKhau(ctx).doiMatKhau(password,"short"));
    }
}
