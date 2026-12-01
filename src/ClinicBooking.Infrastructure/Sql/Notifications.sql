-- query MissingNotices
select top (50) s.MaSuKien from SUKIENLICHHEN s
where s.LoaiSuKien in ('DAT','DOI','HUY') and not exists
(select 1 from THONGBAO t where t.MaSuKien=s.MaSuKien and t.LoaiThongBao=case when s.LoaiSuKien='DAT' then 'XACNHAN' else s.LoaiSuKien end)
order by s.MaSuKien;
-- query DueReminders
select top (50) n.MaSuKien,n.ThoiDiemNhac,n.TrangThaiNhac,l.MaLichHen,l.TrangThai,l.MaKhungGio,s.MaKhungGioSau,k.BatDau,
(select max(c.MaSuKien) from SUKIENLICHHEN c where c.MaLichHen=l.MaLichHen and c.LoaiSuKien in ('DAT','DOI')) as Latest
from LICHNHAC n join SUKIENLICHHEN s on n.MaSuKien=s.MaSuKien join LICHHEN l on l.MaLichHen=s.MaLichHen
join KHUNGGIO k on k.MaKhungGio=l.MaKhungGio
where n.TrangThaiNhac='CHO' and n.ThoiDiemNhac<=@now order by n.ThoiDiemNhac,n.MaSuKien;
-- query NoticeList
select n.MaThongBao,n.LoaiThongBao,n.ThoiDiemTao,s.MaLichHen,n.MaSuKien,n.NoiDung from THONGBAO n
join SUKIENLICHHEN s on s.MaSuKien=n.MaSuKien join LICHHEN l on l.MaLichHen=s.MaLichHen
join BENHNHAN b on b.MaBenhNhan=l.MaBenhNhan
where b.MaTaiKhoan=@account and (@from is null or n.ThoiDiemTao>=@from) and (@until is null or n.ThoiDiemTao<@until)
order by n.ThoiDiemTao desc,n.MaThongBao desc;
-- query NoticeOwner
select b.MaTaiKhoan from THONGBAO n join SUKIENLICHHEN s on s.MaSuKien=n.MaSuKien join LICHHEN l on l.MaLichHen=s.MaLichHen
join BENHNHAN b on b.MaBenhNhan=l.MaBenhNhan where n.MaThongBao=@id;
-- query NoticeDetail
select n.NoiDung,n.ThoiDiemTao,s.MaLichHen from THONGBAO n join SUKIENLICHHEN s on s.MaSuKien=n.MaSuKien
join LICHHEN l on l.MaLichHen=s.MaLichHen join BENHNHAN b on b.MaBenhNhan=l.MaBenhNhan where n.MaThongBao=@id and b.MaTaiKhoan=@account;
