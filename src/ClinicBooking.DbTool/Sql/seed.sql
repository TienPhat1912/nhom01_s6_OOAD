declare @roles table (ma nvarchar(20), ten nvarchar(60));
insert @roles values ('BN',N'Bệnh nhân'),('NV',N'Nhân viên'),('QTV',N'Quản trị viên'),('BS',N'Bác sĩ');
insert VAITRO select * from @roles r where not exists(select 1 from VAITRO v where v.MaVaiTro=r.ma);

declare @accounts table (login nvarchar(100), role nvarchar(20), name nvarchar(120), hash nvarchar(255));
insert @accounts values ('admin','QTV',N'Quản trị demo',@hash0),('nhanvien','NV',N'Nhân viên demo',@hash1),
 ('benhnhan1','BN',N'Nguyễn An',@hash2),('benhnhan2','BN',N'Trần Bình',@hash3),
 ('bacsi1','BS',N'Lê Minh',@hash4),('bacsi2','BS',N'Võ Lan',@hash5);
insert TAIKHOAN(MaVaiTro,TenDangNhap,MatKhauBam,TenHienThi,DangHoatDong)
select role,login,hash,name,1 from @accounts a where not exists(select 1 from TAIKHOAN t where t.TenDangNhap=a.login);
insert BENHNHAN(MaTaiKhoan,HoTen,NgaySinh)
select MaTaiKhoan,TenHienThi,'19900101' from TAIKHOAN t
where TenDangNhap in ('benhnhan1','benhnhan2') and MaVaiTro='BN'
and not exists(select 1 from BENHNHAN b where b.MaTaiKhoan=t.MaTaiKhoan);
if not exists(select 1 from CHUYENKHOA where MaChuyenKhoa='NOI')
 insert CHUYENKHOA values ('NOI',N'Nội tổng quát',N'Khám nội tổng quát',1);
insert BACSI(MaBacSi,MaChuyenKhoa,MaTaiKhoan,HoTen,GioiThieu,DangHoatDong)
select v.ma,'NOI',t.MaTaiKhoan,t.TenHienThi,N'Khám theo lịch hẹn',1
from (values ('BS-DEMO-A','bacsi1'),('BS-DEMO-B','bacsi2')) v(ma,login)
join TAIKHOAN t on t.TenDangNhap=v.login and t.MaVaiTro='BS'
where not exists(select 1 from BACSI b where b.MaBacSi=v.ma);

declare @newShifts table(MaCaNgay int);
declare @day date=dateadd(day,2,convert(date,dateadd(hour,7,sysutcdatetime())));
declare @base datetime2=convert(datetime2,@day);
insert CATHEONGAY(MaBacSi,NgayLamViec,MaCa,BatDau,KetThuc,DangMo,DaChinhRieng)
output inserted.MaCaNgay into @newShifts
select b.MaBacSi,@day,'SANG',@base,dateadd(hour,4,@base),1,0 from BACSI b
where b.MaBacSi in ('BS-DEMO-A','BS-DEMO-B') and not exists
(select 1 from CATHEONGAY c where c.MaBacSi=b.MaBacSi and c.NgayLamViec=@day and c.MaCa='SANG');
insert KHUNGGIO(MaCaNgay,BatDau,KetThuc,DangMo)
select c.MaCaNgay,dateadd(minute,20*n.i,@base),dateadd(minute,20*(n.i+1),@base),1
from @newShifts c cross join (values(0),(1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11)) n(i);
-- Các ca mẫu riêng cho kiểm tra đóng ca, chỉnh riêng và lịch sử tiếp nhận.
declare @fixtures table (MaCaNgay int, NgayLamViec date);
insert CATHEONGAY(MaBacSi,NgayLamViec,MaCa,BatDau,KetThuc,DangMo,DaChinhRieng)
output inserted.MaCaNgay,inserted.NgayLamViec into @fixtures
select 'BS-DEMO-A',f.ngay,'CHIEU',dateadd(hour,6,convert(datetime2,f.ngay)),
       dateadd(hour,10,convert(datetime2,f.ngay)),f.mo,1
from (values (dateadd(day,-3,@day),1),(dateadd(day,1,@day),0),(dateadd(day,2,@day),1)) f(ngay,mo)
where not exists(select 1 from CATHEONGAY c where c.MaBacSi='BS-DEMO-A' and c.NgayLamViec=f.ngay and c.MaCa='CHIEU');
insert KHUNGGIO(MaCaNgay,BatDau,KetThuc,DangMo)
select f.MaCaNgay,dateadd(minute,360+n.i*20,convert(datetime2,f.NgayLamViec)),
       dateadd(minute,380+n.i*20,convert(datetime2,f.NgayLamViec)),1
from @fixtures f cross join (values(0),(1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11)) n(i);

declare @patient int=(select b.MaBenhNhan from BENHNHAN b join TAIKHOAN t on t.MaTaiKhoan=b.MaTaiKhoan where t.TenDangNhap='benhnhan1');
declare @actor int=(select MaTaiKhoan from BENHNHAN where MaBenhNhan=@patient);
declare @staff int=(select MaTaiKhoan from TAIKHOAN where TenDangNhap='nhanvien');
declare @bookings table(id int,slot int);
insert LICHHEN(MaBenhNhan,MaKhungGio,TrangThai)
output inserted.MaLichHen,inserted.MaKhungGio into @bookings
select @patient,k.MaKhungGio,N'Đã xác nhận' from @fixtures f join KHUNGGIO k on k.MaCaNgay=f.MaCaNgay
where datepart(hour,k.BatDau)=6 and datepart(minute,k.BatDau)=0 and f.NgayLamViec<>dateadd(day,1,@day);
insert SUKIENLICHHEN(MaLichHen,MaTaiKhoan,LoaiSuKien,ThoiDiem,TrangThaiSau,MaKhungGioSau)
select b.id,@actor,'DAT',dateadd(day,-3,k.BatDau),N'Đã xác nhận',b.slot from @bookings b join KHUNGGIO k on k.MaKhungGio=b.slot;
insert THONGBAO(MaSuKien,LoaiThongBao,NoiDung,ThoiDiemTao)
select s.MaSuKien,'XACNHAN',concat(N'Xác nhận lịch #',b.id),s.ThoiDiem
from @bookings b join SUKIENLICHHEN s on s.MaLichHen=b.id;
insert LICHNHAC(MaSuKien,ThoiDiemNhac,TrangThaiNhac)
select s.MaSuKien,dateadd(hour,-1,k.BatDau),'CHO' from @bookings b join KHUNGGIO k on k.MaKhungGio=b.slot
join SUKIENLICHHEN s on s.MaLichHen=b.id where k.BatDau>dateadd(hour,1,sysutcdatetime());
insert SUKIENLICHHEN(MaLichHen,MaTaiKhoan,LoaiSuKien,ThoiDiem,TrangThaiTruoc,TrangThaiSau,MaKhungGioTruoc,MaKhungGioSau)
select b.id,@staff,'TIEPNHAN',k.BatDau,N'Đã xác nhận',N'Đã tiếp nhận',b.slot,b.slot
from @bookings b join KHUNGGIO k on k.MaKhungGio=b.slot where k.KetThuc<sysutcdatetime();
update l set TrangThai=N'Đã tiếp nhận' from LICHHEN l join @bookings b on b.id=l.MaLichHen
join KHUNGGIO k on k.MaKhungGio=b.slot where k.KetThuc<sysutcdatetime();
declare @cancelled table(id int,slot int);
insert LICHHEN(MaBenhNhan,MaKhungGio,TrangThai)
output inserted.MaLichHen,inserted.MaKhungGio into @cancelled
select @patient,k.MaKhungGio,N'Đã hủy' from @fixtures f join KHUNGGIO k on k.MaCaNgay=f.MaCaNgay
where f.NgayLamViec=dateadd(day,1,@day) and datepart(hour,k.BatDau)=6 and datepart(minute,k.BatDau)=0;
insert SUKIENLICHHEN(MaLichHen,MaTaiKhoan,LoaiSuKien,ThoiDiem,TrangThaiTruoc,TrangThaiSau,MaKhungGioTruoc,MaKhungGioSau)
select id,@actor,'DAT',dateadd(minute,-5,sysutcdatetime()),null,N'Đã xác nhận',null,slot from @cancelled
union all select id,@actor,'HUY',sysutcdatetime(),N'Đã xác nhận',N'Đã hủy',slot,null from @cancelled;
insert THONGBAO(MaSuKien,LoaiThongBao,NoiDung,ThoiDiemTao)
select s.MaSuKien,iif(s.LoaiSuKien='DAT','XACNHAN','HUY'),concat(s.TrangThaiSau,N' lịch #',c.id),s.ThoiDiem
from @cancelled c join SUKIENLICHHEN s on s.MaLichHen=c.id;
select concat(N'Ngày đặt mẫu ',convert(char(10),@day,23),N' 07:00–11:00. Ngày D tạo lịch bác sĩ B ',convert(char(10),dateadd(day,1,@day),23));
