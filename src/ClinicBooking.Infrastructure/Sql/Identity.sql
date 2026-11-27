-- query AccountByLogin
select MaTaiKhoan,MaVaiTro,TenDangNhap,TenHienThi,MatKhauBam,DangHoatDong
from dbo.TAIKHOAN where TenDangNhap=@login;

-- query CurrentScope
select t.MaVaiTro,b.MaBenhNhan,d.MaBacSi from dbo.TAIKHOAN t
left join dbo.BENHNHAN b on b.MaTaiKhoan=t.MaTaiKhoan
left join dbo.BACSI d on d.MaTaiKhoan=t.MaTaiKhoan
where t.MaTaiKhoan=@account and t.DangHoatDong=1;
