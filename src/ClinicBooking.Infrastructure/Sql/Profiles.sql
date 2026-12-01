-- query AddAccount
insert TAIKHOAN(MaVaiTro,TenDangNhap,MatKhauBam,TenHienThi,Email,SoDienThoai,DangHoatDong)
output inserted.MaTaiKhoan values(@role,@login,@hash,@name,@email,@phone,1);
-- query AddPatient
insert BENHNHAN(MaTaiKhoan,HoTen,NgaySinh) output inserted.MaBenhNhan values(@account,@name,@birth);
-- query Profile
select t.MaTaiKhoan,t.TenDangNhap,t.TenHienThi,t.Email,t.SoDienThoai,t.MaVaiTro,t.DangHoatDong,b.HoTen,b.NgaySinh
from TAIKHOAN t left join BENHNHAN b on b.MaTaiKhoan=t.MaTaiKhoan where t.MaTaiKhoan=@account;
-- query UpdateProfile
update TAIKHOAN set TenHienThi=@name,Email=@email,SoDienThoai=@phone where MaTaiKhoan=@account;
update BENHNHAN set HoTen=@name,NgaySinh=@birth where MaTaiKhoan=@account;
-- query CurrentPassword
select MatKhauBam from TAIKHOAN where MaTaiKhoan=@account;
-- query UpdatePassword
update TAIKHOAN set MatKhauBam=@hash where MaTaiKhoan=@account;
