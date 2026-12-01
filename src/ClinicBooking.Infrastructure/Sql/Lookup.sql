-- query Specialties
select MaChuyenKhoa,TenChuyenKhoa,MoTa from CHUYENKHOA
where DangHoatDong=1 and (@term='' or charindex(@term,TenChuyenKhoa)>0 or charindex(@term,MaChuyenKhoa)>0)
order by TenChuyenKhoa;
-- query Specialty
select MaChuyenKhoa,TenChuyenKhoa,MoTa,DangHoatDong from CHUYENKHOA where MaChuyenKhoa=@id;
-- query Doctors
select d.MaBacSi,d.HoTen,d.MaChuyenKhoa,c.TenChuyenKhoa,d.GioiThieu,d.DangHoatDong
from BACSI d join CHUYENKHOA c on c.MaChuyenKhoa=d.MaChuyenKhoa
where d.DangHoatDong=1 and c.DangHoatDong=1 and (@specialty='' or d.MaChuyenKhoa=@specialty)
and (@term='' or charindex(@term,d.HoTen)>0 or charindex(@term,d.MaBacSi)>0) order by d.HoTen;
-- query Doctor
select d.MaBacSi,d.HoTen,d.MaChuyenKhoa,d.GioiThieu,d.DangHoatDong,d.MaTaiKhoan from BACSI d where d.MaBacSi=@id;
-- query DailySlots
select k.MaKhungGio,c.MaCaNgay,c.NgayLamViec,c.MaCa,c.MaQuyTacNguon,c.DaChinhRieng,k.BatDau,k.KetThuc,k.DangMo,c.DangMo as CaMo,
       d.DangHoatDong as BacSiMo,ck.DangHoatDong as KhoaMo,c.BatDau as CaBatDau,c.KetThuc as CaKetThuc
from CATHEONGAY c join KHUNGGIO k on k.MaCaNgay=c.MaCaNgay join BACSI d on d.MaBacSi=c.MaBacSi
join CHUYENKHOA ck on ck.MaChuyenKhoa=d.MaChuyenKhoa
where c.MaBacSi=@doctor and c.NgayLamViec=@day order by k.BatDau;
-- query OccupiedSlots
select l.MaLichHen,l.MaBenhNhan,l.MaKhungGio,l.TrangThai,k.BatDau,k.KetThuc from LICHHEN l join KHUNGGIO k on k.MaKhungGio=l.MaKhungGio join CATHEONGAY c on c.MaCaNgay=k.MaCaNgay
where c.MaBacSi=@doctor and c.NgayLamViec=@day and l.TrangThai in (N'Đã xác nhận',N'Đã tiếp nhận');
