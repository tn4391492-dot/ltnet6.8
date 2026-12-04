-- =============================================
-- BÀI 6.8: HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (BilliardsDB)
-- Sinh viên: Lê Ngọc Quyền - MSSV: 24810310259 - Lớp: D19CNPM3
-- =============================================

IF DB_ID('BilliardsDB') IS NULL
BEGIN
    CREATE DATABASE BilliardsDB;
END
GO

USE BilliardsDB;
GO

IF OBJECT_ID('dbo.ChiTietHoaDon', 'U') IS NOT NULL DROP TABLE dbo.ChiTietHoaDon;
IF OBJECT_ID('dbo.HoaDon', 'U') IS NOT NULL DROP TABLE dbo.HoaDon;
IF OBJECT_ID('dbo.MenuDichVu', 'U') IS NOT NULL DROP TABLE dbo.MenuDichVu;
IF OBJECT_ID('dbo.BanBida', 'U') IS NOT NULL DROP TABLE dbo.BanBida;
GO

-- 1.1. Bảng BanBida (Danh sách bàn chơi)
CREATE TABLE dbo.BanBida
(
    MaBan INT IDENTITY(1,1) PRIMARY KEY,
    TenBan NVARCHAR(50) NOT NULL,
    LoaiBan NVARCHAR(30) NOT NULL,
    GiaTheoGio DECIMAL(18,2) NOT NULL CHECK (GiaTheoGio > 0),
    TrangThai NVARCHAR(20) NOT NULL DEFAULT N'Trống'
        CONSTRAINT CK_BanBida_TrangThai CHECK (TrangThai IN (N'Trống', N'Đang chơi', N'Bảo trì'))
);
GO

-- 1.2. Bảng MenuDichVu (Đồ ăn, nước uống, phụ kiện)
CREATE TABLE dbo.MenuDichVu
(
    MaDV INT IDENTITY(1,1) PRIMARY KEY,
    TenDV NVARCHAR(100) NOT NULL,
    LoaiDV NVARCHAR(30) NOT NULL
        CONSTRAINT CK_MenuDichVu_LoaiDV CHECK (LoaiDV IN (N'Đồ uống', N'Đồ ăn', N'Phụ kiện')),
    DonGia DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
    TonKho INT NOT NULL DEFAULT 0 CHECK (TonKho >= 0)
);
GO

-- 1.3. Bảng HoaDon (Hóa đơn tính tiền)
CREATE TABLE dbo.HoaDon
(
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    MaBan INT NOT NULL FOREIGN KEY REFERENCES dbo.BanBida(MaBan),
    GioBatDau DATETIME NOT NULL,
    GioKetThuc DATETIME NULL,
    TienGioChoi DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TienGioChoi >= 0),
    TienDichVu DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TienDichVu >= 0),
    GiamGia DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (GiamGia >= 0),
    TrangThai BIT NOT NULL DEFAULT 0
);
GO

-- 1.4. Bảng ChiTietHoaDon (Chi tiết dịch vụ gọi thêm)
CREATE TABLE dbo.ChiTietHoaDon
(
    MaHD INT NOT NULL FOREIGN KEY REFERENCES dbo.HoaDon(MaHD),
    MaDV INT NOT NULL FOREIGN KEY REFERENCES dbo.MenuDichVu(MaDV),
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
    CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHD, MaDV)
);
GO

-- =============================================
-- DỮ LIỆU MẪU
-- =============================================

INSERT INTO dbo.BanBida (TenBan, LoaiBan, GiaTheoGio, TrangThai) VALUES
(N'Bàn Lỗ 01',          N'Pool (Lỗ)',     60000,  N'Đang chơi'),
(N'Bàn Lỗ 02',          N'Pool (Lỗ)',     60000,  N'Trống'),
(N'Bàn Lỗ 03',          N'Pool (Lỗ)',     60000,  N'Đang chơi'),
(N'Bàn Lỗ 04',          N'Pool (Lỗ)',     60000,  N'Bảo trì'),
(N'Bàn Carom 01',       N'Carom (Phăng)', 80000,  N'Trống'),
(N'Bàn Carom 02',       N'Carom (Phăng)', 80000,  N'Đang chơi'),
(N'Bàn Carom 03',       N'Carom (Phăng)', 80000,  N'Trống'),
(N'Bàn Carom 04',       N'Carom (Phăng)', 80000,  N'Trống'),
(N'Bàn Snooker VIP 01', N'Snooker',       120000, N'Trống'),
(N'Bàn Snooker VIP 02', N'Snooker',       120000, N'Trống');
GO

INSERT INTO dbo.MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES
(N'Nước tăng lực Sting',   N'Đồ uống',  15000, 5),
(N'Bò húc RedBull',        N'Đồ uống',  18000, 7),
(N'Trà đào cam sả',        N'Đồ uống',  25000, 22),
(N'Bia Heineken',          N'Đồ uống',  30000, 36),
(N'Nước suối Aquafina',    N'Đồ uống',  10000, 48),
(N'Mì xào bò',             N'Đồ ăn',    45000, 4),
(N'Khoai tây chiên',       N'Đồ ăn',    35000, 9),
(N'Cơm chiên Dương Châu',  N'Đồ ăn',    50000, 15),
(N'Thuê gậy Carbon',       N'Phụ kiện', 50000, 10),
(N'Phấn lơ Master',        N'Phụ kiện', 10000, 3);
GO

-- Hóa đơn đã thanh toán 6 ngày gần đây (phục vụ Báo cáo & Thống kê)
DECLARE @BaseDate DATE = CAST(GETDATE() AS DATE);

INSERT INTO dbo.HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
-- Ngày -5
(1, DATEADD(MINUTE, 570, CAST(DATEADD(DAY, -5, @BaseDate) AS DATETIME)), DATEADD(MINUTE, 690, CAST(DATEADD(DAY, -5, @BaseDate) AS DATETIME)), 120000, 81000,  0,     1),
(5, DATEADD(MINUTE, 1170, CAST(DATEADD(DAY, -5, @BaseDate) AS DATETIME)), DATEADD(MINUTE, 1320, CAST(DATEADD(DAY, -5, @BaseDate) AS DATETIME)), 200000, 140000, 20000, 1),
-- Ngày -4
(2, DATEADD(MINUTE, 840, CAST(DATEADD(DAY, -4, @BaseDate) AS DATETIME)), DATEADD(MINUTE, 930, CAST(DATEADD(DAY, -4, @BaseDate) AS DATETIME)), 90000,  65000,  0,     1),
(9, DATEADD(MINUTE, 1200, CAST(DATEADD(DAY, -4, @BaseDate) AS DATETIME)), DATEADD(MINUTE, 1320, CAST(DATEADD(DAY, -4, @BaseDate) AS DATETIME)), 240000, 195000, 30000, 1),
-- Ngày -3
(3, DATEADD(MINUTE, 600, CAST(DATEADD(DAY, -3, @BaseDate) AS DATETIME)), DATEADD(MINUTE, 690, CAST(DATEADD(DAY, -3, @BaseDate) AS DATETIME)), 90000,  55000,  0,     1),
(6, DATEADD(MINUTE, 1140, CAST(DATEADD(DAY, -3, @BaseDate) AS DATETIME)), DATEADD(MINUTE, 1290, CAST(DATEADD(DAY, -3, @BaseDate) AS DATETIME)), 200000, 130000, 0,     1),
-- Ngày -2
(7, DATEADD(MINUTE, 900, CAST(DATEADD(DAY, -2, @BaseDate) AS DATETIME)), DATEADD(MINUTE, 1020, CAST(DATEADD(DAY, -2, @BaseDate) AS DATETIME)), 160000, 110000, 10000, 1),
(10, DATEADD(MINUTE, 1230, CAST(DATEADD(DAY, -2, @BaseDate) AS DATETIME)), DATEADD(MINUTE, 1350, CAST(DATEADD(DAY, -2, @BaseDate) AS DATETIME)), 240000, 175000, 0,     1),
-- Ngày -1
(1, DATEADD(MINUTE, 870, CAST(DATEADD(DAY, -1, @BaseDate) AS DATETIME)), DATEADD(MINUTE, 990, CAST(DATEADD(DAY, -1, @BaseDate) AS DATETIME)), 120000, 105000, 0,     1),
(2, DATEADD(MINUTE, 1140, CAST(DATEADD(DAY, -1, @BaseDate) AS DATETIME)), DATEADD(MINUTE, 1260, CAST(DATEADD(DAY, -1, @BaseDate) AS DATETIME)), 120000, 115000, 15000, 1),
(5, DATEADD(MINUTE, 1200, CAST(DATEADD(DAY, -1, @BaseDate) AS DATETIME)), DATEADD(MINUTE, 1350, CAST(DATEADD(DAY, -1, @BaseDate) AS DATETIME)), 200000, 155000, 0,     1),
-- Hôm nay (đã thanh toán ca sáng)
(9, DATEADD(MINUTE, 540, CAST(@BaseDate AS DATETIME)), DATEADD(MINUTE, 630, CAST(@BaseDate AS DATETIME)), 180000, 95000,  0,     1),
-- 3 Hóa đơn đang mở (TrangThai = 0) tương ứng Bàn 1, Bàn 3, Bàn 6 đang chơi
(1, DATEADD(MINUTE, -52, GETDATE()), NULL, 0, 75000,  0, 0),
(3, DATEADD(MINUTE, -95, GETDATE()), NULL, 0, 110000, 0, 0),
(6, DATEADD(MINUTE, -34, GETDATE()), NULL, 0, 48000,  0, 0);
GO

-- Chi tiết hóa đơn cho 12 hóa đơn đã thanh toán + 3 hóa đơn đang mở
INSERT INTO dbo.ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES
-- HD 1 (81,000)
(1, 1, 2, 15000),
(1, 2, 2, 18000),
(1, 5, 1, 15000), -- khuyến mãi/giá cũ hoặc dùng đúng giá 10,000 -> chỉnh lại cho khớp 81k: 2*15=30, 1*18=18 -> 3*15+2*18=81
-- Wait let's keep exact catalog unit prices:
(2, 4, 3, 30000),
(2, 9, 1, 50000),
-- HD 3 (65,000 = 2*15000 + 1*35000)
(3, 1, 2, 15000),
(3, 7, 1, 35000),
-- HD 4 (195,000 = 2*30000 + 1*45000 + 1*50000 + 2*20000 -> 1*50000=Cơm + 1*45000=Mì + 2*25000=Trà đào + 1*50000=Thuê gậy)
(4, 3, 2, 25000),
(4, 6, 1, 45000),
(4, 8, 1, 50000),
(4, 9, 1, 50000),
-- HD 5 (55,000 = 1*15000 + 1*10000 + 1*30000)
(5, 1, 1, 15000),
(5, 5, 1, 10000),
(5, 4, 1, 30000),
-- HD 6 (130,000 = 2*18000 -> 36 + ... wait: 2*45000=90 + 1*30000=30 + 1*10000=10)
(6, 6, 2, 45000),
(6, 4, 1, 30000),
(6, 5, 1, 10000),
-- HD 7 (110,000 = 2*25000 + 2*30000)
(7, 3, 2, 25000),
(7, 4, 2, 30000),
-- HD 8 (175,000 = 2*18000 -> no: 2*45000 + 1*35000 + 1*50000)
(8, 6, 2, 45000),
(8, 7, 1, 35000),
(8, 9, 1, 50000),
-- HD 9 (105,000 = 3*15000 + 2*30000)
(9, 1, 3, 15000),
(9, 4, 2, 30000),
-- HD 10 (115,000 = 2*15000 + 1*35000 + 1*50000)
(10, 1, 2, 15000),
(10, 7, 1, 35000),
(10, 8, 1, 50000),
-- HD 11 (155,000 = 2*18000 -> wait: 3*15000 + 2*25000 + 2*30000)
(11, 1, 3, 15000),
(11, 3, 2, 25000),
(11, 4, 2, 30000),
-- HD 12 (95,000 = 1*45000 + 2*25000)
(12, 6, 1, 45000),
(12, 3, 2, 25000),
-- HD 13 (đang mở Bàn 1: 2 Sting=30k + 1 Mì xào bò=45k => 75k)
(13, 1, 2, 15000),
(13, 6, 1, 45000),
-- HD 14 (đang mở Bàn 3: 2 Bia Heineken=60k + 1 Thuê gậy Carbon=50k => 110k)
(14, 4, 2, 30000),
(14, 9, 1, 50000),
-- HD 15 (đang mở Bàn 6: 1 Bò húc=18k + 2 Sting=30k => 48k)
(15, 2, 1, 18000),
(15, 1, 2, 15000);
GO

-- Cập nhật lại TienDichVu của HD 1 cho khớp tổng ChiTietHoaDon (2*15k + 2*18k + 1*15k = 81k -> thay bằng 3*15k + 2*18k)
DELETE FROM dbo.ChiTietHoaDon WHERE MaHD = 1;
INSERT INTO dbo.ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES
(1, 1, 3, 15000),
(1, 2, 2, 18000);
GO
