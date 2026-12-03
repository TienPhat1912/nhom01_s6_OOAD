using AnTam;
using Microsoft.Data.SqlClient;
using System.Data;

internal static class ReceptionChecks
{
    internal static void Run(string name, PhongKham app, PhienDangNhap staff, PhienDangNhap patient, Action<bool, string> require, Action<Action, string> reject)
    {
        // Only the database created by this test run receives historical appointments.
        if (!System.Text.RegularExpressions.Regex.IsMatch(name, "^AnTam_Test_[a-f0-9]{32}$")) throw new InvalidOperationException();
        var config = Environment.GetEnvironmentVariable("ANTAM_SQL") ??
            throw new InvalidOperationException(@"Chạy .\Start-AnTam.ps1 -Test để dùng database kiểm thử trong Docker.");
        var builder = new SqlConnectionStringBuilder(config) { InitialCatalog = name };
        using var connection = new SqlConnection(builder.ConnectionString); connection.Open();
        var profile = app.BenhNhanDuocChon(patient).Single();
        int Fixture(bool expired)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = """
                SET XACT_ABORT ON;
                BEGIN TRAN;
                DECLARE @now datetime2=SYSUTCDATETIME();
                DECLARE @date date=CONVERT(date,DATEADD(hour,7,@now));
                IF @expired=1 SET @date=DATEADD(day,-1,@date);
                DECLARE @dayStart datetime2=DATEADD(hour,-7,CONVERT(datetime2,@date));
                DECLARE @last datetime2=DATEADD(second,86399,@dayStart);
                DECLARE @end datetime2=CASE WHEN @expired=1 OR DATEADD(minute,25,@now)>@last THEN @last ELSE DATEADD(minute,25,@now) END;
                DECLARE @start datetime2=DATEADD(minute,-20,@end);
                INSERT CATHEONGAY VALUES('BS02',NULL,@date,'CHIEU',@start,@end,1,0);
                DECLARE @ca int=SCOPE_IDENTITY();
                INSERT KHUNGGIO VALUES(@ca,@start,@end,1);
                DECLARE @slot int=SCOPE_IDENTITY();
                INSERT LICHHEN VALUES(@patient,@slot,'XACNHAN');
                DECLARE @id int=SCOPE_IDENTITY();
                INSERT SUKIENLICHHEN VALUES(@id,@actor,'DAT',DATEADD(hour,-2,@now),NULL,'XACNHAN',NULL,@slot,NULL);
                INSERT LICHNHAC VALUES(SCOPE_IDENTITY(),DATEADD(hour,-1,@start),'CHO');
                COMMIT;
                SELECT @id;
                """;
            cmd.Parameters.Add("@expired", SqlDbType.Bit).Value = expired;
            cmd.Parameters.Add("@patient", SqlDbType.Int).Value = profile.Ma;
            cmd.Parameters.Add("@actor", SqlDbType.Int).Value = patient.TaiKhoan.Ma;
            return (int)cmd.ExecuteScalar()!;
        }
        int current = Fixture(false), past = Fixture(true);
        app.XuLyNhacDenHan(); app.XuLyNhacDenHan();
        require(app.HopThu(patient).Count(x => x.Lich == current) == 1 && app.HopThu(patient).All(x => x.Lich != past), "Nhắc đến hạn một lần và bỏ nhắc đã quá giờ");
        reject(() => app.XuLyLich(staff, current, "KHONGDEN", null, null, Guid.NewGuid(), profile.Ma), "Từ chối ghi không đến trước giờ kết thúc");
        reject(() => app.XuLyLich(staff, current, "TIEPNHAN", null, null, Guid.NewGuid(), profile.Ma + 1), "Đối chiếu đúng người khám");
        app.XuLyLich(staff, current, "TIEPNHAN", null, null, Guid.NewGuid(), profile.Ma);
        app.XuLyLich(staff, current, "TIEPNHAN", null, null, Guid.NewGuid(), profile.Ma);
        require(app.LichHenCuaToi(patient, id: current).Single().TrangThai == "TIEPNHAN", "Tiếp nhận trong ngày và gửi lại");
        reject(() => app.XuLyLich(staff, past, "TIEPNHAN", null, null, Guid.NewGuid(), profile.Ma), "Từ chối tiếp nhận quá hạn");
        app.XuLyLich(staff, past, "KHONGDEN", null, null, Guid.NewGuid(), profile.Ma);
        require(app.LichHenCuaToi(patient, id: past).Single().TrangThai == "KHONGDEN", "Ghi không đến sau giờ kết thúc");
    }
}
