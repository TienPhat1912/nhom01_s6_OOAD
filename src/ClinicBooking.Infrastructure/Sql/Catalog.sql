-- query AddSpecialty
insert CHUYENKHOA values(@id,@name,@text,1);
-- query EditSpecialty
update CHUYENKHOA set TenChuyenKhoa=@name,MoTa=@text,DangHoatDong=@active where MaChuyenKhoa=@id;
-- query AddDoctor
insert BACSI(MaBacSi,MaChuyenKhoa,HoTen,GioiThieu,DangHoatDong) values(@id,@specialty,@name,@text,1);
-- query EditDoctor
update BACSI set MaChuyenKhoa=@specialty,HoTen=@name,GioiThieu=@text,DangHoatDong=@active where MaBacSi=@id;
-- query RelatedDoctors
select MaBacSi,HoTen,MaChuyenKhoa,GioiThieu,DangHoatDong from BACSI where MaChuyenKhoa=@id order by MaBacSi;
-- query RelatedSchedule
select q.MaQuyTac as Id,'Q' as Type,q.DangApDung as Active from QUYTACLICH q join BACSI d on d.MaBacSi=q.MaBacSi
where (@doctor=d.MaBacSi or @specialty=d.MaChuyenKhoa) and q.DenNgay>=@day
union all select c.MaCaNgay,'C',c.DangMo from CATHEONGAY c join BACSI d on d.MaBacSi=c.MaBacSi
where (@doctor=d.MaBacSi or @specialty=d.MaChuyenKhoa) and c.NgayLamViec>=@day order by Type,Id;
-- query RelatedAppointments
select l.MaLichHen,l.TrangThai,k.KetThuc,l.MaBenhNhan,l.MaKhungGio as KhungHienTai,l.TrangThai as TrangThaiHienTai,
       k.BatDau as BatDauHienTai,k.KetThuc as KetThucHienTai from LICHHEN l join KHUNGGIO k on k.MaKhungGio=l.MaKhungGio
join CATHEONGAY c on c.MaCaNgay=k.MaCaNgay join BACSI d on d.MaBacSi=c.MaBacSi
where @doctor=d.MaBacSi or @specialty=d.MaChuyenKhoa
union
select s.MaLichHen,N'Lịch sử',k.KetThuc,l.MaBenhNhan,l.MaKhungGio,l.TrangThai,activeSlot.BatDau,activeSlot.KetThuc
from SUKIENLICHHEN s join KHUNGGIO k on k.MaKhungGio in (s.MaKhungGioTruoc,s.MaKhungGioSau)
join CATHEONGAY c on c.MaCaNgay=k.MaCaNgay join BACSI d on d.MaBacSi=c.MaBacSi
join LICHHEN l on l.MaLichHen=s.MaLichHen join KHUNGGIO activeSlot on activeSlot.MaKhungGio=l.MaKhungGio
where @doctor=d.MaBacSi or @specialty=d.MaChuyenKhoa
order by MaLichHen,TrangThai,KetThuc;
-- query StopRules
update q set DangApDung=0 from QUYTACLICH q join BACSI d on q.MaBacSi=d.MaBacSi
where @doctor=d.MaBacSi or @specialty=d.MaChuyenKhoa;
