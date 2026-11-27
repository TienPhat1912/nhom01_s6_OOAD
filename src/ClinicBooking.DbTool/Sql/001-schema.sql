create table dbo.VAITRO (
    MaVaiTro nvarchar(20) not null primary key,
    TenVaiTro nvarchar(60) not null,
    check (MaVaiTro in ('BN','BS','NV','QTV'))
);

create table dbo.TAIKHOAN (
    MaTaiKhoan int identity not null primary key,
    MaVaiTro nvarchar(20) not null references VAITRO(maVaiTro),
    TenDangNhap nvarchar(100) not null,
    MatKhauBam nvarchar(255) not null,
    TenHienThi nvarchar(120) not null,
    Email nvarchar(254) null,
    SoDienThoai nvarchar(20) null,
    DangHoatDong bit not null,
    unique (TenDangNhap),
    check (len(TenDangNhap)>0 and datalength(TenDangNhap)=datalength(trim(TenDangNhap)) and TenDangNhap collate Latin1_General_100_BIN2=lower(TenDangNhap))
);

create table dbo.BENHNHAN (
    MaBenhNhan int identity not null primary key,
    MaTaiKhoan int not null references TAIKHOAN(maTaiKhoan),
    HoTen nvarchar(120) not null,
    NgaySinh date null,
    unique (MaTaiKhoan)
);

create table dbo.CHUYENKHOA (
    MaChuyenKhoa nvarchar(20) not null primary key,
    TenChuyenKhoa nvarchar(120) not null,
    MoTa nvarchar(max) null,
    DangHoatDong bit not null
);

create table dbo.BACSI (
    MaBacSi nvarchar(20) not null primary key,
    MaChuyenKhoa nvarchar(20) not null references CHUYENKHOA(maChuyenKhoa),
    MaTaiKhoan int null references TAIKHOAN(maTaiKhoan),
    HoTen nvarchar(120) not null,
    GioiThieu nvarchar(max) null,
    DangHoatDong bit not null
);

create table dbo.QUYTACLICH (
    MaQuyTac int identity not null primary key,
    MaBacSi nvarchar(20) not null references BACSI(maBacSi),
    TuNgay date not null,
    DenNgay date not null,
    DangApDung bit not null,
    check (DenNgay>=TuNgay),
    unique (MaQuyTac, MaBacSi)
);

create table dbo.MAULAPTUAN (
    MaQuyTac int not null references QUYTACLICH(maQuyTac),
    ThuTrongTuan int not null,
    MaCa nvarchar(8) not null,
    primary key (MaQuyTac, ThuTrongTuan, MaCa),
    check (ThuTrongTuan between 1 and 7 and MaCa in ('SANG','CHIEU'))
);

create table dbo.CATHEONGAY (
    MaCaNgay int identity not null primary key,
    MaBacSi nvarchar(20) not null references BACSI(maBacSi),
    MaQuyTacNguon int null,
    NgayLamViec date not null,
    MaCa nvarchar(8) not null,
    BatDau datetime2(7) not null,
    KetThuc datetime2(7) not null,
    DangMo bit not null,
    DaChinhRieng bit not null,
    foreign key (MaQuyTacNguon,MaBacSi) references QUYTACLICH(MaQuyTac,MaBacSi),
    unique (MaBacSi,NgayLamViec,MaCa),
    check (MaCa in ('SANG','CHIEU') and KetThuc>BatDau and convert(date,dateadd(hour,7,BatDau))=NgayLamViec and convert(date,dateadd(hour,7,KetThuc))=NgayLamViec)
);

create table dbo.KHUNGGIO (
    MaKhungGio int identity not null primary key,
    MaCaNgay int not null references CATHEONGAY(maCaNgay),
    BatDau datetime2(7) not null,
    KetThuc datetime2(7) not null,
    DangMo bit not null,
    unique (MaCaNgay,BatDau),
    check (KetThuc=dateadd(minute,20,BatDau))
);

create table dbo.LICHHEN (
    MaLichHen int identity not null primary key,
    MaBenhNhan int not null references BENHNHAN(maBenhNhan),
    MaKhungGio int not null references KHUNGGIO(maKhungGio),
    TrangThai nvarchar(20) not null,
    check (TrangThai in (N'Đã xác nhận', N'Đã tiếp nhận', N'Đã hủy', N'Không đến'))
);

create table dbo.SUKIENLICHHEN (
    MaSuKien int identity not null primary key,
    MaLichHen int not null references LICHHEN(maLichHen),
    MaTaiKhoan int not null references TAIKHOAN(maTaiKhoan),
    LoaiSuKien nvarchar(20) not null,
    ThoiDiem datetime2(7) not null,
    TrangThaiTruoc nvarchar(20) null,
    TrangThaiSau nvarchar(20) not null,
    MaKhungGioTruoc int null references KHUNGGIO(maKhungGio),
    MaKhungGioSau int null references KHUNGGIO(maKhungGio),
    LyDo nvarchar(max) null,
    check (LoaiSuKien in ('DAT','DOI','HUY','TIEPNHAN','KHONGDEN'))
);

create table dbo.LICHNHAC (
    MaSuKien int not null primary key references SUKIENLICHHEN(maSuKien),
    ThoiDiemNhac datetime2(7) not null,
    TrangThaiNhac nvarchar(20) not null,
    check (TrangThaiNhac in ('CHO','DA_TAO','DA_NGUNG'))
);

create table dbo.THONGBAO (
    MaThongBao int identity not null primary key,
    MaSuKien int not null references SUKIENLICHHEN(maSuKien),
    LoaiThongBao nvarchar(20) not null,
    NoiDung nvarchar(max) not null,
    ThoiDiemTao datetime2(7) not null,
    unique (MaSuKien,LoaiThongBao),
    check (LoaiThongBao in ('XACNHAN','DOI','HUY','NHAC'))
);

create table dbo.NHATKYTHAOTAC (
    MaNhatKy int identity not null primary key,
    MaTaiKhoan int not null references TAIKHOAN(maTaiKhoan),
    ThaoTac nvarchar(30) not null,
    ThoiDiem datetime2(7) not null,
    LoaiDoiTuong nvarchar(30) not null,
    MaDoiTuong nvarchar(40) not null,
    ChiTiet nvarchar(max) null,
    MaYeuCau nvarchar(64) null
);
create unique index UX_BacSi_TaiKhoan on dbo.BACSI(MaTaiKhoan) where MaTaiKhoan is not null;
create unique index UX_LichHen_ChiếmChỗ on dbo.LICHHEN(MaKhungGio) where TrangThai in (N'Đã xác nhận',N'Đã tiếp nhận');
create unique index UX_NhatKy_YeuCau on dbo.NHATKYTHAOTAC(MaTaiKhoan,ThaoTac,MaYeuCau) where MaYeuCau is not null;
