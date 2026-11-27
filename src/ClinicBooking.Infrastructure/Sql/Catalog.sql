-- query AddSpecialty
insert CHUYENKHOA values(@id,@name,@text,1);
-- query EditSpecialty
update CHUYENKHOA set TenChuyenKhoa=@name,MoTa=@text,DangHoatDong=@active where MaChuyenKhoa=@id;
-- query AddDoctor
insert BACSI(MaBacSi,MaChuyenKhoa,HoTen,GioiThieu,DangHoatDong) values(@id,@specialty,@name,@text,1);
-- query EditDoctor
update BACSI set MaChuyenKhoa=@specialty,HoTen=@name,GioiThieu=@text,DangHoatDong=@active where MaBacSi=@id;
-- query RelatedDoctors
select MaBacSi from BACSI where MaChuyenKhoa=@id order by MaBacSi;
-- query RelatedSchedule
select q.MaQuyTac as Id,'Q' as Type,q.DangApDung as Active from QUYTACLICH q join BACSI d on d.MaBacSi=q.MaBacSi
where (@doctor=d.MaBacSi or @specialty=d.MaChuyenKhoa) and q.DenNgay>=@day
union all select c.MaCaNgay,'C',c.DangMo from CATHEONGAY c join BACSI d on d.MaBacSi=c.MaBacSi
where (@doctor=d.MaBacSi or @specialty=d.MaChuyenKhoa) and c.NgayLamViec>=@day order by Type,Id;
-- query RelatedAppointments
select l.MaLichHen,l.TrangThai,k.KetThuc from LICHHEN l join KHUNGGIO k on k.MaKhungGio=l.MaKhungGio
join CATHEONGAY c on c.MaCaNgay=k.MaCaNgay join BACSI d on d.MaBacSi=c.MaBacSi
where @doctor=d.MaBacSi or @specialty=d.MaChuyenKhoa order by l.MaLichHen;
-- query StopRules
update q set DangApDung=0 from QUYTACLICH q join BACSI d on q.MaBacSi=d.MaBacSi
where @doctor=d.MaBacSi or @specialty=d.MaChuyenKhoa;
