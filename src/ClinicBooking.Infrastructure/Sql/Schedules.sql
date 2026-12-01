-- query ScheduleRules
select q.MaQuyTac,q.TuNgay,q.DenNgay,q.DangApDung,m.ThuTrongTuan,m.MaCa
from QUYTACLICH q join MAULAPTUAN m on m.MaQuyTac=q.MaQuyTac
where q.MaBacSi=@doctor order by q.MaQuyTac,m.ThuTrongTuan,m.MaCa;
-- query ScheduleRows
select c.MaCaNgay,c.MaQuyTacNguon,c.NgayLamViec,c.MaCa,c.BatDau as CaBatDau,c.KetThuc as CaKetThuc,
       c.DangMo as CaMo,c.DaChinhRieng,k.MaKhungGio,k.BatDau,k.KetThuc,k.DangMo
from CATHEONGAY c join KHUNGGIO k on k.MaCaNgay=c.MaCaNgay
where c.MaBacSi=@doctor and c.NgayLamViec between @start and @end order by c.BatDau,k.BatDau;
-- query ScheduleHistory
select k.MaKhungGio,l.MaLichHen,l.TrangThai,l.MaBenhNhan,l.MaKhungGio as KhungHienTai,l.TrangThai as TrangThaiHienTai,
       k.BatDau as BatDauHienTai,k.KetThuc as KetThucHienTai from CATHEONGAY c join KHUNGGIO k on k.MaCaNgay=c.MaCaNgay
join LICHHEN l on l.MaKhungGio=k.MaKhungGio
where c.MaBacSi=@doctor and c.NgayLamViec between @start and @end
union
select k.MaKhungGio,s.MaLichHen,N'Lịch sử',l.MaBenhNhan,l.MaKhungGio,l.TrangThai,activeSlot.BatDau,activeSlot.KetThuc from CATHEONGAY c join KHUNGGIO k on k.MaCaNgay=c.MaCaNgay
join SUKIENLICHHEN s on k.MaKhungGio in (s.MaKhungGioTruoc,s.MaKhungGioSau)
join LICHHEN l on l.MaLichHen=s.MaLichHen join KHUNGGIO activeSlot on activeSlot.MaKhungGio=l.MaKhungGio
where c.MaBacSi=@doctor and c.NgayLamViec between @start and @end order by MaKhungGio,MaLichHen;
-- query Replay
select MaDoiTuong,ChiTiet,MaYeuCau from NHATKYTHAOTAC where MaTaiKhoan=@account and ThaoTac=@op and MaYeuCau=@request;
-- query LogWrite
insert NHATKYTHAOTAC(MaTaiKhoan,ThaoTac,ThoiDiem,LoaiDoiTuong,MaDoiTuong,ChiTiet,MaYeuCau)
values(@account,@op,@now,@kind,@result,@payload,@request);
-- query AddRule
insert QUYTACLICH(MaBacSi,TuNgay,DenNgay,DangApDung) output inserted.MaQuyTac values(@doctor,@start,@end,1);
-- query AddPattern
insert MAULAPTUAN values(@rule,@weekday,@shift);
-- query EndRule
update QUYTACLICH set DenNgay=@end,DangApDung=@active where MaQuyTac=@rule;
-- query AddShift
insert CATHEONGAY(MaBacSi,MaQuyTacNguon,NgayLamViec,MaCa,BatDau,KetThuc,DangMo,DaChinhRieng)
output inserted.MaCaNgay values(@doctor,@rule,@day,@shift,@from,@until,1,0);
-- query AddSlot
insert KHUNGGIO(MaCaNgay,BatDau,KetThuc,DangMo) values(@shiftId,@from,@until,@open);
-- query RemoveShift
delete from KHUNGGIO where MaCaNgay=@shiftId;
delete from CATHEONGAY where MaCaNgay=@shiftId;
-- query MoveShift
update CATHEONGAY set MaCa=@shift,BatDau=@from,KetThuc=@until,DaChinhRieng=1 where MaCaNgay=@shiftId;
update KHUNGGIO set BatDau=dateadd(minute,@minutes,BatDau),KetThuc=dateadd(minute,@minutes,KetThuc) where MaCaNgay=@shiftId;
-- query RelinkShift
update CATHEONGAY set MaQuyTacNguon=@rule where MaCaNgay=@shiftId;
-- query ShiftState
update CATHEONGAY set DangMo=@open,DaChinhRieng=@edited where MaCaNgay=@shiftId;
-- query SlotState
update KHUNGGIO set DangMo=@open where MaKhungGio=@slot;
