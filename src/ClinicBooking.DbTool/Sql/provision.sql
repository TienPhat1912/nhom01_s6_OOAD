-- Password is supplied as a parameter and quoted by SQL Server.
if suser_id(N'ClinicBookingApp') is null
begin
    declare @ddl nvarchar(max)=N'create login [ClinicBookingApp] with password='+quotename(@password,'''')+N', check_policy=on';
    exec (@ddl);
end;
if user_id(N'ClinicBookingApp') is null create user ClinicBookingApp for login ClinicBookingApp;
if database_principal_id(N'ClinicRuntime') is null create role ClinicRuntime;
if is_rolemember('ClinicRuntime','ClinicBookingApp')=0 alter role ClinicRuntime add member ClinicBookingApp;
grant select on schema::dbo to ClinicRuntime;
-- No server administration, DDL or deletion of history.
grant insert,update on dbo.TAIKHOAN to ClinicRuntime;
grant insert,update on dbo.BENHNHAN to ClinicRuntime;
grant insert,update on dbo.CHUYENKHOA to ClinicRuntime;
grant insert,update on dbo.BACSI to ClinicRuntime;
grant insert,update on dbo.QUYTACLICH to ClinicRuntime;
grant insert on dbo.MAULAPTUAN to ClinicRuntime;
grant insert,update,delete on dbo.CATHEONGAY to ClinicRuntime;
grant insert,update,delete on dbo.KHUNGGIO to ClinicRuntime;
grant insert,update on dbo.LICHHEN to ClinicRuntime;
grant insert on dbo.SUKIENLICHHEN to ClinicRuntime;
grant insert,update on dbo.LICHNHAC to ClinicRuntime;
grant insert on dbo.THONGBAO to ClinicRuntime;
grant insert on dbo.NHATKYTHAOTAC to ClinicRuntime;
