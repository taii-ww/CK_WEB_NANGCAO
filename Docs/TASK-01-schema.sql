-- SQL Server; chạy bằng SSMS/sqlcmd. Không thay đổi schema đã tồn tại.
IF DB_ID(N'dbQUANLYPHONG') IS NULL
    CREATE DATABASE dbQUANLYPHONG;
GO
USE dbQUANLYPHONG;
GO
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
GO
-- Chỉ áp dụng cho CSDL mới, tránh nhầm script tạo mới với migration.
IF EXISTS (SELECT 1 FROM sys.tables WHERE schema_id = SCHEMA_ID(N'dbo') AND name IN
 (N'tbNGUOIDUNG',N'tbTOANHA',N'tbLOAIPHONG',N'tbPHONG',N'tbTHIETBI',N'tbPHONG_THIETBI',N'tbLICHDAT',N'tbLICHSUDUYET',N'tbTHONGBAO',N'tbCAIDAT'))
    THROW 50001, N'Schema đã tồn tại một phần hoặc toàn bộ; cần kiểm tra/migration thủ công.', 1;
BEGIN TRANSACTION;
CREATE TABLE dbo.tbNGUOIDUNG (
 MaND int IDENTITY PRIMARY KEY, TenND nvarchar(150) NOT NULL, Email nvarchar(256) NOT NULL,
 MatKhauHash varchar(100) NOT NULL, VaiTro varchar(20) NOT NULL, TrangThai varchar(20) NOT NULL CONSTRAINT DF_ND_TrangThai DEFAULT 'HoatDong',
 DienThoai varchar(20) NULL, MaDinhDanh nvarchar(50) NULL, NgayTao datetime2(0) NOT NULL CONSTRAINT DF_ND_NgayTao DEFAULT SYSDATETIME(),
 CONSTRAINT UQ_ND_Email UNIQUE (Email), CONSTRAINT CK_ND_VaiTro CHECK (VaiTro IN ('Admin','GV','SV','Manager')),
 CONSTRAINT CK_ND_TrangThai CHECK (TrangThai IN ('HoatDong','Khoa'))
);
CREATE UNIQUE INDEX UX_ND_MaDinhDanh ON dbo.tbNGUOIDUNG(MaDinhDanh) WHERE MaDinhDanh IS NOT NULL;
CREATE TABLE dbo.tbTOANHA (
 MaToa int IDENTITY PRIMARY KEY, KyHieu nvarchar(30) NOT NULL UNIQUE, TenToa nvarchar(150) NOT NULL,
 DiaChi nvarchar(300) NULL, SoTang int NULL, TrangThai varchar(20) NOT NULL DEFAULT 'HoatDong',
 CONSTRAINT CK_Toa_SoTang CHECK (SoTang IS NULL OR SoTang > 0), CONSTRAINT CK_Toa_TrangThai CHECK (TrangThai IN ('HoatDong','TamNgung'))
);
CREATE TABLE dbo.tbLOAIPHONG (
 MaLoai int IDENTITY PRIMARY KEY, KyHieu nvarchar(30) NOT NULL UNIQUE, TenLoai nvarchar(100) NOT NULL,
 MoTa nvarchar(500) NULL, TrangThai varchar(20) NOT NULL DEFAULT 'HoatDong',
 CONSTRAINT CK_Loai_TrangThai CHECK (TrangThai IN ('HoatDong','TamNgung'))
);
CREATE TABLE dbo.tbPHONG (
 MaPhong int IDENTITY PRIMARY KEY, KyHieu nvarchar(30) NOT NULL UNIQUE, TenPhong nvarchar(150) NOT NULL,
 MaToa int NOT NULL REFERENCES dbo.tbTOANHA(MaToa), MaLoai int NOT NULL REFERENCES dbo.tbLOAIPHONG(MaLoai),
 Tang int NULL, SucChua int NOT NULL, MoTa nvarchar(1000) NULL, HinhAnhUrl nvarchar(500) NULL,
 TrangThai varchar(20) NOT NULL DEFAULT 'HoatDong',
 CONSTRAINT CK_Phong_SucChua CHECK (SucChua > 0), CONSTRAINT CK_Phong_Tang CHECK (Tang IS NULL OR Tang >= 0),
 CONSTRAINT CK_Phong_TrangThai CHECK (TrangThai IN ('HoatDong','BaoTri'))
);
CREATE INDEX IX_Phong_Toa_Loai ON dbo.tbPHONG(MaToa, MaLoai, TrangThai, SucChua);
CREATE INDEX IX_Phong_Loai ON dbo.tbPHONG(MaLoai);
CREATE TABLE dbo.tbTHIETBI (
 MaTB int IDENTITY PRIMARY KEY, KyHieu nvarchar(30) NOT NULL UNIQUE, TenTB nvarchar(150) NOT NULL,
 MoTa nvarchar(500) NULL, TrangThai varchar(20) NOT NULL DEFAULT 'HoatDong',
 CONSTRAINT CK_ThietBi_TrangThai CHECK (TrangThai IN ('HoatDong','TamNgung'))
);
CREATE TABLE dbo.tbPHONG_THIETBI (
 MaPhong int NOT NULL REFERENCES dbo.tbPHONG(MaPhong), MaTB int NOT NULL REFERENCES dbo.tbTHIETBI(MaTB),
 SoLuong int NOT NULL, CONSTRAINT PK_PHONG_THIETBI PRIMARY KEY (MaPhong, MaTB),
 CONSTRAINT CK_PhongTB_SoLuong CHECK (SoLuong > 0)
);
CREATE INDEX IX_PhongTB_ThietBi ON dbo.tbPHONG_THIETBI(MaTB, MaPhong);
CREATE TABLE dbo.tbLICHDAT (
 MaLich int IDENTITY PRIMARY KEY, MaPhong int NOT NULL REFERENCES dbo.tbPHONG(MaPhong), MaND int NOT NULL REFERENCES dbo.tbNGUOIDUNG(MaND),
 ThoiGianBatDau datetime2(0) NOT NULL, ThoiGianKetThuc datetime2(0) NOT NULL, SoNguoi int NOT NULL,
 MucDich nvarchar(500) NOT NULL, GhiChu nvarchar(1000) NULL, TrangThai varchar(20) NOT NULL DEFAULT 'ChoDuyet',
 LyDoTuChoi nvarchar(1000) NULL, NgayTao datetime2(0) NOT NULL DEFAULT SYSDATETIME(),
 CONSTRAINT CK_Lich_ThoiGian CHECK (ThoiGianBatDau < ThoiGianKetThuc),
 CONSTRAINT CK_Lich_SoNguoi CHECK (SoNguoi > 0), CONSTRAINT CK_Lich_TrangThai CHECK (TrangThai IN ('ChoDuyet','DaDuyet','TuChoi','Huy'))
);
CREATE INDEX IX_Lich_Phong_ThoiGian ON dbo.tbLICHDAT(MaPhong, ThoiGianBatDau, ThoiGianKetThuc) INCLUDE (TrangThai);
CREATE INDEX IX_Lich_Nguoi_Ngay ON dbo.tbLICHDAT(MaND, ThoiGianBatDau);
CREATE INDEX IX_Lich_TrangThai ON dbo.tbLICHDAT(TrangThai, NgayTao);
CREATE TABLE dbo.tbLICHSUDUYET (
 MaLog int IDENTITY PRIMARY KEY, MaLich int NOT NULL REFERENCES dbo.tbLICHDAT(MaLich),
 MaAdmin int NOT NULL REFERENCES dbo.tbNGUOIDUNG(MaND), ThoiGianDuyet datetime2(0) NOT NULL DEFAULT SYSDATETIME(),
 HanhDong varchar(20) NOT NULL, GhiChu nvarchar(1000) NULL, CONSTRAINT CK_Log_HanhDong CHECK (HanhDong IN ('Duyet','TuChoi'))
);
CREATE INDEX IX_Log_Lich ON dbo.tbLICHSUDUYET(MaLich, ThoiGianDuyet);
CREATE INDEX IX_Log_Admin ON dbo.tbLICHSUDUYET(MaAdmin);
CREATE TABLE dbo.tbTHONGBAO (
 MaTB int IDENTITY PRIMARY KEY, MaND int NOT NULL REFERENCES dbo.tbNGUOIDUNG(MaND), MaLich int NULL REFERENCES dbo.tbLICHDAT(MaLich),
 NoiDung nvarchar(1000) NOT NULL, DaDoc bit NOT NULL DEFAULT 0, NgayTao datetime2(0) NOT NULL DEFAULT SYSDATETIME()
);
CREATE INDEX IX_ThongBao_Nguoi ON dbo.tbTHONGBAO(MaND, DaDoc, NgayTao);
CREATE INDEX IX_ThongBao_Lich ON dbo.tbTHONGBAO(MaLich);
CREATE TABLE dbo.tbCAIDAT (
 MaCaiDat tinyint NOT NULL PRIMARY KEY CONSTRAINT CK_CaiDat_Singleton CHECK (MaCaiDat = 1),
 SoNgayDatTruocToiDa int NOT NULL, SoGioHuyTruoc int NOT NULL, GioMoCua time(0) NOT NULL, GioDongCua time(0) NOT NULL,
 GuiThongBaoDuyet bit NOT NULL,
 CONSTRAINT CK_CaiDat_Ngay CHECK (SoNgayDatTruocToiDa > 0), CONSTRAINT CK_CaiDat_Huy CHECK (SoGioHuyTruoc >= 0),
 CONSTRAINT CK_CaiDat_Gio CHECK (GioMoCua < GioDongCua)
);
COMMIT TRANSACTION;
GO
