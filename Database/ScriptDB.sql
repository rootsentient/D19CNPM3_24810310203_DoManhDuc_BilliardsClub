-- Chạy toàn bộ script bằng SQL Server Management Studio (SSMS).
-- Không xóa dữ liệu nếu chạy lại.
IF DB_ID(N'BilliardsDB') IS NULL
    CREATE DATABASE BilliardsDB;
GO
USE BilliardsDB;
GO
IF OBJECT_ID(N'dbo.BanBida', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BanBida (
        MaBan INT IDENTITY PRIMARY KEY,
        TenBan NVARCHAR(50) NOT NULL UNIQUE,
        GiaGio DECIMAL(18,2) NOT NULL CHECK (GiaGio > 0)
    );
END;
GO
IF OBJECT_ID(N'dbo.MenuDichVu', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MenuDichVu (
        MaDV INT IDENTITY PRIMARY KEY,
        TenDV NVARCHAR(100) NOT NULL UNIQUE,
        DonGia DECIMAL(18,2) NOT NULL CHECK (DonGia > 0),
        TonKho INT NOT NULL CHECK (TonKho >= 0),
        NguongCanhBao INT NOT NULL DEFAULT 5 CHECK (NguongCanhBao >= 0),
        DangBan BIT NOT NULL DEFAULT 1
    );
END;
GO
IF OBJECT_ID(N'dbo.HoaDon', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HoaDon (
        MaHD INT IDENTITY PRIMARY KEY,
        MaBan INT NOT NULL REFERENCES dbo.BanBida(MaBan),
        BatDau DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
        KetThuc DATETIME2(0) NULL,
        GiaGio DECIMAL(18,2) NOT NULL CHECK (GiaGio > 0),
        SoPhut INT NOT NULL DEFAULT 0 CHECK (SoPhut >= 0),
        TienGio DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TienGio >= 0),
        TienDichVu DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TienDichVu >= 0),
        TongTien AS (TienGio + TienDichVu) PERSISTED,
        TrangThai NVARCHAR(20) NOT NULL DEFAULT N'DANG_CHOI',
        CONSTRAINT CK_HD_TrangThai CHECK (
          (TrangThai = N'DANG_CHOI' AND KetThuc IS NULL AND SoPhut = 0 AND TienGio = 0 AND TienDichVu = 0)
          OR (TrangThai = N'DA_THANH_TOAN' AND KetThuc IS NOT NULL AND KetThuc >= BatDau AND SoPhut >= 1)
        )
    );
    CREATE UNIQUE INDEX UX_HoaDon_BanDangChoi ON dbo.HoaDon(MaBan) WHERE TrangThai = N'DANG_CHOI';
    CREATE INDEX IX_HoaDon_KetThuc ON dbo.HoaDon(KetThuc, TrangThai);
END;
GO
IF OBJECT_ID(N'dbo.ChiTietHoaDon', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChiTietHoaDon (
        MaCT INT IDENTITY PRIMARY KEY,
        MaHD INT NOT NULL REFERENCES dbo.HoaDon(MaHD),
        MaDV INT NOT NULL REFERENCES dbo.MenuDichVu(MaDV),
        SoLuong INT NOT NULL CHECK (SoLuong > 0),
        DonGia DECIMAL(18,2) NOT NULL CHECK (DonGia > 0),
        ThanhTien AS (SoLuong * DonGia) PERSISTED,
        CONSTRAINT UQ_CTHD UNIQUE (MaHD, MaDV, DonGia)
    );
END;
GO
IF NOT EXISTS (SELECT 1 FROM dbo.BanBida)
    INSERT dbo.BanBida(TenBan, GiaGio) VALUES
      (N'Bàn 01', 60000),(N'Bàn 02', 60000),(N'Bàn 03', 60000),
      (N'Bàn 04', 60000),(N'Bàn 05 VIP', 90000),(N'Bàn 06 VIP', 90000),
      (N'Bàn 07', 60000),(N'Bàn 08', 60000);
IF NOT EXISTS (SELECT 1 FROM dbo.MenuDichVu)
    INSERT dbo.MenuDichVu(TenDV, DonGia, TonKho, NguongCanhBao) VALUES
      (N'Nước suối', 10000, 60, 10),(N'Coca Cola', 15000, 40, 10),
      (N'Trà đào', 25000, 25, 5),(N'Cà phê sữa', 25000, 20, 5),
      (N'Mì xào', 35000, 15, 5),(N'Khoai tây chiên', 30000, 3, 5);
-- Dữ liệu mẫu chỉ gồm bàn và menu; hóa đơn thực tế tạo trong ứng dụng.
GO
