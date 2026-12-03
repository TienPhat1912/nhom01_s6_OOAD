-- S6_Nhom01 | Hệ thống quản lý đặt lịch khám An Tâm
-- SQL Server 2022. Chạy toàn bộ tệp trong SSMS hoặc sqlcmd bằng tài khoản quản trị.
-- Tài khoản và dữ liệu chạy thử được tạo bởi Start-AnTam.ps1 -PrepareOnly.
-- Nguồn lược đồ: src/AnTam.Core/Schema.sql, commit 4cf7e6d.

USE [master];
GO
IF DB_ID(N'AnTam_Demo') IS NULL
    EXEC(N'CREATE DATABASE [AnTam_Demo]');
GO
USE [AnTam_Demo];
GO
IF DB_NAME() <> N'AnTam_Demo'
    THROW 51000, N'Không thể chọn đúng cơ sở dữ liệu AnTam_Demo.', 1;

SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @lockResult int;
    EXEC @lockResult = sys.sp_getapplock
        @Resource = N'AnTam.Ghi', @LockMode = 'Exclusive',
        @LockOwner = 'Transaction', @LockTimeout = 12000;
    IF @lockResult < 0
        THROW 51001, N'Chưa thể lấy khóa khởi tạo cơ sở dữ liệu.', 1;

    IF EXISTS (
        SELECT 1 FROM sys.extended_properties
        WHERE class = 0 AND name = N'AnTam.SchemaVersion'
          AND TRY_CONVERT(int, value) = 1
    )
    BEGIN
        COMMIT TRANSACTION;
        PRINT N'Lược đồ An Tâm phiên bản 1 đã có.';
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
        THROW 51002, N'Cơ sở dữ liệu có bảng nhưng chưa được nhận diện là lược đồ An Tâm phiên bản 1.', 1;

CREATE TABLE VAITRO (
    MaVaiTro nvarchar(20) PRIMARY KEY,
    TenVaiTro nvarchar(60) NOT NULL
);
INSERT INTO VAITRO VALUES (N'BN', N'Bệnh nhân'), (N'BS', N'Bác sĩ'), (N'NV', N'Nhân viên'), (N'QTV', N'Quản trị viên');

CREATE TABLE TAIKHOAN (
    MaTaiKhoan int IDENTITY PRIMARY KEY,
    MaVaiTro nvarchar(20) NOT NULL REFERENCES VAITRO(MaVaiTro),
    TenDangNhap nvarchar(100) NOT NULL UNIQUE CHECK (LEN(TenDangNhap)>0),
    MatKhauBam nvarchar(255) NOT NULL,
    TenHienThi nvarchar(120) NOT NULL,
    Email nvarchar(254) NULL,
    SoDienThoai nvarchar(20) NULL,
    DangHoatDong bit NOT NULL
);
CREATE TABLE BENHNHAN (
    MaBenhNhan int IDENTITY PRIMARY KEY,
    MaTaiKhoan int NOT NULL UNIQUE REFERENCES TAIKHOAN(MaTaiKhoan),
    HoTen nvarchar(120) NOT NULL,
    NgaySinh date NULL
);
CREATE TABLE CHUYENKHOA (
    MaChuyenKhoa nvarchar(20) PRIMARY KEY,
    TenChuyenKhoa nvarchar(120) NOT NULL,
    MoTa nvarchar(max) NULL,
    DangHoatDong bit NOT NULL
);
CREATE TABLE BACSI (
    MaBacSi nvarchar(20) PRIMARY KEY,
    MaChuyenKhoa nvarchar(20) NOT NULL REFERENCES CHUYENKHOA(MaChuyenKhoa),
    MaTaiKhoan int NULL REFERENCES TAIKHOAN(MaTaiKhoan),
    HoTen nvarchar(120) NOT NULL,
    GioiThieu nvarchar(max) NULL,
    DangHoatDong bit NOT NULL
);
CREATE UNIQUE INDEX UX_BacSi_TaiKhoan ON BACSI(MaTaiKhoan) WHERE MaTaiKhoan IS NOT NULL;
CREATE TABLE QUYTACLICH (
    MaQuyTac int IDENTITY PRIMARY KEY,
    MaBacSi nvarchar(20) NOT NULL REFERENCES BACSI(MaBacSi),
    TuNgay date NOT NULL,
    DenNgay date NOT NULL,
    DangApDung bit NOT NULL,
    CHECK (DenNgay >= TuNgay),
    UNIQUE (MaQuyTac, MaBacSi)
);
CREATE TABLE MAULAPTUAN (
    MaQuyTac int NOT NULL REFERENCES QUYTACLICH(MaQuyTac),
    ThuTrongTuan int NOT NULL CHECK (ThuTrongTuan BETWEEN 1 AND 7),
    MaCa nvarchar(8) NOT NULL CHECK (MaCa IN (N'SANG',N'CHIEU')),
    PRIMARY KEY (MaQuyTac, ThuTrongTuan, MaCa)
);
CREATE TABLE CATHEONGAY (
    MaCaNgay int IDENTITY PRIMARY KEY,
    MaBacSi nvarchar(20) NOT NULL REFERENCES BACSI(MaBacSi),
    MaQuyTacNguon int NULL,
    NgayLamViec date NOT NULL,
    MaCa nvarchar(8) NOT NULL CHECK (MaCa IN (N'SANG',N'CHIEU')),
    BatDau datetime2(7) NOT NULL,
    KetThuc datetime2(7) NOT NULL,
    DangMo bit NOT NULL,
    DaChinhRieng bit NOT NULL,
    FOREIGN KEY (MaQuyTacNguon, MaBacSi) REFERENCES QUYTACLICH(MaQuyTac, MaBacSi),
    UNIQUE (MaBacSi, NgayLamViec, MaCa),
    CHECK (BatDau < KetThuc AND CONVERT(date,DATEADD(hour,7,BatDau))=NgayLamViec
        AND CONVERT(date,DATEADD(hour,7,KetThuc))=NgayLamViec)
);
CREATE TABLE KHUNGGIO (
    MaKhungGio int IDENTITY PRIMARY KEY,
    MaCaNgay int NOT NULL REFERENCES CATHEONGAY(MaCaNgay),
    BatDau datetime2(7) NOT NULL,
    KetThuc datetime2(7) NOT NULL,
    DangMo bit NOT NULL,
    CHECK (KetThuc=DATEADD(minute,20,BatDau)),
    UNIQUE (MaCaNgay, BatDau)
);
CREATE TABLE LICHHEN (
    MaLichHen int IDENTITY PRIMARY KEY,
    MaBenhNhan int NOT NULL REFERENCES BENHNHAN(MaBenhNhan),
    MaKhungGio int NOT NULL REFERENCES KHUNGGIO(MaKhungGio),
    TrangThai nvarchar(20) NOT NULL CHECK (TrangThai IN (N'XACNHAN',N'TIEPNHAN',N'HUY',N'KHONGDEN'))
);
CREATE UNIQUE INDEX UX_LichHen_ChiếmKhung ON LICHHEN(MaKhungGio) WHERE TrangThai IN (N'XACNHAN',N'TIEPNHAN');
CREATE INDEX IX_LichHen_BenhNhan ON LICHHEN(MaBenhNhan,TrangThai) INCLUDE (MaKhungGio);
CREATE TABLE SUKIENLICHHEN (
    MaSuKien int IDENTITY PRIMARY KEY,
    MaLichHen int NOT NULL REFERENCES LICHHEN(MaLichHen),
    MaTaiKhoan int NOT NULL REFERENCES TAIKHOAN(MaTaiKhoan),
    LoaiSuKien nvarchar(20) NOT NULL CHECK (LoaiSuKien IN (N'DAT',N'DOI',N'HUY',N'TIEPNHAN',N'KHONGDEN')),
    ThoiDiem datetime2(7) NOT NULL,
    TrangThaiTruoc nvarchar(20) NULL CHECK (TrangThaiTruoc IN (N'XACNHAN',N'TIEPNHAN',N'HUY',N'KHONGDEN')),
    TrangThaiSau nvarchar(20) NOT NULL CHECK (TrangThaiSau IN (N'XACNHAN',N'TIEPNHAN',N'HUY',N'KHONGDEN')),
    MaKhungGioTruoc int NULL REFERENCES KHUNGGIO(MaKhungGio),
    MaKhungGioSau int NULL REFERENCES KHUNGGIO(MaKhungGio),
    LyDo nvarchar(max) NULL
);
CREATE INDEX IX_SuKien_LichHen ON SUKIENLICHHEN(MaLichHen,MaSuKien);
CREATE TABLE LICHNHAC (
    MaSuKien int PRIMARY KEY REFERENCES SUKIENLICHHEN(MaSuKien),
    ThoiDiemNhac datetime2(7) NOT NULL,
    TrangThaiNhac nvarchar(20) NOT NULL CHECK (TrangThaiNhac IN (N'CHO',N'DA_TAO',N'DA_NGUNG'))
);
CREATE INDEX IX_LichNhac_DenHan ON LICHNHAC(TrangThaiNhac,ThoiDiemNhac);
CREATE TABLE THONGBAO (
    MaThongBao int IDENTITY PRIMARY KEY,
    MaSuKien int NOT NULL REFERENCES SUKIENLICHHEN(MaSuKien),
    LoaiThongBao nvarchar(20) NOT NULL CHECK (LoaiThongBao IN (N'XACNHAN',N'DOI',N'HUY',N'NHAC')),
    NoiDung nvarchar(max) NOT NULL,
    ThoiDiemTao datetime2(7) NOT NULL,
    UNIQUE (MaSuKien, LoaiThongBao)
);
CREATE TABLE NHATKYTHAOTAC (
    MaNhatKy int IDENTITY PRIMARY KEY,
    MaTaiKhoan int NOT NULL REFERENCES TAIKHOAN(MaTaiKhoan),
    ThaoTac nvarchar(30) NOT NULL,
    ThoiDiem datetime2(7) NOT NULL,
    LoaiDoiTuong nvarchar(30) NOT NULL,
    MaDoiTuong nvarchar(40) NOT NULL,
    ChiTiet nvarchar(max) NULL,
    MaYeuCau nvarchar(64) NULL,
    MaSuKien int NULL REFERENCES SUKIENLICHHEN(MaSuKien)
);
CREATE UNIQUE INDEX UX_NhatKy_YeuCau ON NHATKYTHAOTAC(MaTaiKhoan,ThaoTac,MaYeuCau) WHERE MaYeuCau IS NOT NULL;
CREATE UNIQUE INDEX UX_NhatKy_SuKien ON NHATKYTHAOTAC(MaSuKien) WHERE MaSuKien IS NOT NULL;
EXEC sys.sp_addextendedproperty @name=N'AnTam.SchemaVersion', @value=1;

    COMMIT TRANSACTION;
    PRINT N'Đã tạo lược đồ An Tâm phiên bản 1.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
