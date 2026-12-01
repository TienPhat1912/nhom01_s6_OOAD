-- query PatientById
select b.MaBenhNhan,b.HoTen,b.NgaySinh,t.SoDienThoai from BENHNHAN b join TAIKHOAN t on t.MaTaiKhoan=b.MaTaiKhoan where b.MaBenhNhan=@patient;
-- query FindPatient
select b.MaBenhNhan,b.HoTen,b.NgaySinh,t.SoDienThoai from BENHNHAN b join TAIKHOAN t on t.MaTaiKhoan=b.MaTaiKhoan
where @term<>'' and (b.MaBenhNhan=try_convert(int,@term) or t.SoDienThoai=@term or charindex(@term,b.HoTen)>0) order by b.HoTen,b.MaBenhNhan;
-- query SlotDetail
select k.MaKhungGio,k.MaCaNgay,k.BatDau,k.KetThuc,k.DangMo,c.DangMo as CaMo,c.NgayLamViec,c.MaCa,c.BatDau as CaBatDau,c.KetThuc as CaKetThuc,
 d.MaBacSi,d.HoTen as BacSi,d.DangHoatDong as BacSiMo,ck.TenChuyenKhoa,ck.DangHoatDong as KhoaMo
from KHUNGGIO k join CATHEONGAY c on c.MaCaNgay=k.MaCaNgay join BACSI d on d.MaBacSi=c.MaBacSi
join CHUYENKHOA ck on ck.MaChuyenKhoa=d.MaChuyenKhoa where k.MaKhungGio=@slot;
-- query SlotOccupant
select MaLichHen from LICHHEN where MaKhungGio=@slot and MaLichHen<>@exclude and TrangThai in (N'Đã xác nhận',N'Đã tiếp nhận');
-- query PatientOverlap
select l.MaLichHen from LICHHEN l join KHUNGGIO k on k.MaKhungGio=l.MaKhungGio
where l.MaBenhNhan=@patient and l.MaLichHen<>@exclude and l.TrangThai in (N'Đã xác nhận',N'Đã tiếp nhận')
and k.BatDau<@end and @start<k.KetThuc;
-- query Book
insert LICHHEN(MaBenhNhan,MaKhungGio,TrangThai) output inserted.MaLichHen values(@patient,@slot,@status);
-- query SaveEvent
insert SUKIENLICHHEN(MaLichHen,MaTaiKhoan,LoaiSuKien,ThoiDiem,TrangThaiTruoc,TrangThaiSau,MaKhungGioTruoc,MaKhungGioSau,LyDo)
output inserted.MaSuKien values(@id,@account,@type,@now,@before,@after,@old,@new,@reason);
-- query AddReminder
if not exists (select 1 from LICHNHAC where MaSuKien=@event)
insert LICHNHAC values(@event,@at,'CHO');
-- query EventNotification
select s.MaSuKien,s.MaLichHen,s.LoaiSuKien,s.ThoiDiem,s.MaKhungGioTruoc,s.MaKhungGioSau,isnull(k.BatDau,old.BatDau) as BatDau
from SUKIENLICHHEN s left join KHUNGGIO k on k.MaKhungGio=s.MaKhungGioSau left join KHUNGGIO old on old.MaKhungGio=s.MaKhungGioTruoc
where s.MaSuKien=@event;
-- query AddNotice
if not exists (select 1 from THONGBAO where MaSuKien=@event and LoaiThongBao=@type)
insert THONGBAO(MaSuKien,LoaiThongBao,NoiDung,ThoiDiemTao) values(@event,@type,@text,@now);
