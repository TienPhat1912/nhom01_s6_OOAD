-- query ManagedAccount
select t.MaTaiKhoan,t.TenDangNhap,t.TenHienThi,t.MaVaiTro,t.DangHoatDong,t.Email,t.SoDienThoai,b.MaBenhNhan,d.MaBacSi
from TAIKHOAN t left join BENHNHAN b on t.MaTaiKhoan=b.MaTaiKhoan left join BACSI d on t.MaTaiKhoan=d.MaTaiKhoan
where t.MaTaiKhoan=@id;
-- query DoctorLink
select MaTaiKhoan from BACSI where MaBacSi=@doctor;
-- query LinkDoctor
update BACSI set MaTaiKhoan=@account where MaBacSi=@doctor and (MaTaiKhoan is null or MaTaiKhoan=@account);
if @@rowcount<>1 throw 51010,N'Hồ sơ đã đổi liên kết',1;
-- query OtherAdmins
select count(*) as Total from TAIKHOAN where MaVaiTro='QTV' and DangHoatDong=1 and MaTaiKhoan<>@id;
-- query SetAccount
update TAIKHOAN set TenDangNhap=@login,TenHienThi=@name,Email=@email,SoDienThoai=@phone,DangHoatDong=@active where MaTaiKhoan=@id;
-- query SetRole
update TAIKHOAN set MaVaiTro=@role where MaTaiKhoan=@id;
update BACSI set MaTaiKhoan=null where MaTaiKhoan=@id and (@doctor is null or MaBacSi<>@doctor);
