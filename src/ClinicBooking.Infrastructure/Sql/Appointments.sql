-- query AppointmentList
select l.MaLichHen,l.MaBenhNhan,b.HoTen as BenhNhan,b.NgaySinh,t.SoDienThoai,d.MaBacSi,d.HoTen as BacSi,
k.MaKhungGio,k.BatDau,k.KetThuc,l.TrangThai
from LICHHEN l join BENHNHAN b on b.MaBenhNhan=l.MaBenhNhan join TAIKHOAN t on t.MaTaiKhoan=b.MaTaiKhoan
join KHUNGGIO k on k.MaKhungGio=l.MaKhungGio join CATHEONGAY c on c.MaCaNgay=k.MaCaNgay join BACSI d on d.MaBacSi=c.MaBacSi
where (@role='NV' or (@role='BN' and b.MaBenhNhan=@patient) or (@role='BS' and d.MaBacSi=@doctor)) and (@start is null or c.NgayLamViec>=@start) and (@end is null or c.NgayLamViec<=@end) and (@status='' or l.TrangThai=@status)
and (@term='' or l.MaLichHen=try_convert(int,@term) or charindex(@term,b.HoTen)>0 or t.SoDienThoai=@term)
order by k.BatDau,l.MaLichHen;
-- query AppointmentDetail
select l.MaLichHen,l.MaBenhNhan,b.HoTen as BenhNhan,b.NgaySinh,t.SoDienThoai,d.MaBacSi,d.HoTen as BacSi,
k.MaKhungGio,k.BatDau,k.KetThuc,l.TrangThai
from LICHHEN l join BENHNHAN b on b.MaBenhNhan=l.MaBenhNhan join TAIKHOAN t on t.MaTaiKhoan=b.MaTaiKhoan
join KHUNGGIO k on k.MaKhungGio=l.MaKhungGio join CATHEONGAY c on c.MaCaNgay=k.MaCaNgay join BACSI d on d.MaBacSi=c.MaBacSi
where l.MaLichHen=@id and (@role='NV' or (@role='BN' and b.MaBenhNhan=@patient) or (@role='BS' and d.MaBacSi=@doctor));
-- query UpdateAppointment
update LICHHEN set TrangThai=@status,MaKhungGio=@slot where MaLichHen=@id;
-- query PendingReminders
select n.MaSuKien,n.ThoiDiemNhac,n.TrangThaiNhac from LICHNHAC n join SUKIENLICHHEN s on s.MaSuKien=n.MaSuKien
where s.MaLichHen=@id and (@beforeEvent is null or s.MaSuKien<@beforeEvent) and n.TrangThaiNhac='CHO';
-- query ReminderState
update LICHNHAC set TrangThaiNhac=@status where MaSuKien=@event;
