-- Chạy toàn bộ trong SSMS. Không xóa dữ liệu đã tồn tại.
IF DB_ID(N'BilliardsDB') IS NULL EXEC(N'CREATE DATABASE BilliardsDB');
GO
USE BilliardsDB;
GO
IF OBJECT_ID(N'dbo.BanBida',N'U') IS NULL
CREATE TABLE dbo.BanBida(
 MaBan int IDENTITY(1,1) PRIMARY KEY, TenBan nvarchar(50) NOT NULL UNIQUE,
 LoaiBan nvarchar(30) NOT NULL, GiaTheoGio decimal(18,2) NOT NULL CHECK(GiaTheoGio>0),
 TrangThai nvarchar(20) NOT NULL DEFAULT N'Trống' CHECK(TrangThai IN(N'Trống',N'Đang chơi',N'Bảo trì'))
);
IF OBJECT_ID(N'dbo.MenuDichVu',N'U') IS NULL
CREATE TABLE dbo.MenuDichVu(
 MaDV int IDENTITY(1,1) PRIMARY KEY, TenDV nvarchar(100) NOT NULL UNIQUE,
 LoaiDV nvarchar(30) NOT NULL CHECK(LoaiDV IN(N'Đồ ăn',N'Đồ uống',N'Phụ kiện')),
 DonGia decimal(18,2) NOT NULL CHECK(DonGia>=0), TonKho int NOT NULL DEFAULT 0 CHECK(TonKho>=0)
);
IF OBJECT_ID(N'dbo.HoaDon',N'U') IS NULL
CREATE TABLE dbo.HoaDon(
 MaHD int IDENTITY(1,1) PRIMARY KEY, MaBan int NOT NULL REFERENCES dbo.BanBida(MaBan),
 GioBatDau datetime NOT NULL, GioKetThuc datetime NULL,
 TienGioChoi decimal(18,2) NOT NULL DEFAULT 0 CHECK(TienGioChoi>=0),
 TienDichVu decimal(18,2) NOT NULL DEFAULT 0 CHECK(TienDichVu>=0),
 GiamGia decimal(18,2) NOT NULL DEFAULT 0 CHECK(GiamGia>=0), TrangThai bit NOT NULL DEFAULT 0,
 CONSTRAINT CK_HoaDon_ThoiGian CHECK((TrangThai=0 AND GioKetThuc IS NULL) OR (TrangThai=1 AND GioKetThuc IS NOT NULL AND GioKetThuc>=GioBatDau)),
 CONSTRAINT CK_HoaDon_GiamGia CHECK(GiamGia<=TienGioChoi+TienDichVu)
);
IF OBJECT_ID(N'dbo.ChiTietHoaDon',N'U') IS NULL
CREATE TABLE dbo.ChiTietHoaDon(
 MaHD int NOT NULL REFERENCES dbo.HoaDon(MaHD), MaDV int NOT NULL REFERENCES dbo.MenuDichVu(MaDV),
 SoLuong int NOT NULL CHECK(SoLuong>0), DonGia decimal(18,2) NOT NULL CHECK(DonGia>=0),
 PRIMARY KEY(MaHD,MaDV)
);
GO
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.HoaDon') AND name=N'UX_HoaDon_BanDangMo')
 CREATE UNIQUE INDEX UX_HoaDon_BanDangMo ON dbo.HoaDon(MaBan) WHERE TrangThai=0;
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.HoaDon') AND name=N'IX_HoaDon_GioKetThuc')
 CREATE INDEX IX_HoaDon_GioKetThuc ON dbo.HoaDon(TrangThai,GioKetThuc);
GO
SET XACT_ABORT ON;
BEGIN TRY
 BEGIN TRAN;
 IF NOT EXISTS(SELECT 1 FROM dbo.BanBida) AND NOT EXISTS(SELECT 1 FROM dbo.MenuDichVu)
 BEGIN
  INSERT dbo.BanBida(TenBan,LoaiBan,GiaTheoGio,TrangThai) VALUES
  (N'Bàn Lỗ 01',N'Pool (Lỗ)',60000,N'Trống'),(N'Bàn Lỗ 02',N'Pool (Lỗ)',60000,N'Trống'),
  (N'Bàn Lỗ 03',N'Pool (Lỗ)',60000,N'Trống'),(N'Bàn Carom 01',N'Carom (Phăng)',80000,N'Trống'),
  (N'Bàn Carom 02',N'Carom (Phăng)',80000,N'Trống'),(N'Bàn VIP 01',N'Snooker',120000,N'Trống'),
  (N'Bàn VIP 02',N'Snooker',120000,N'Bảo trì'),(N'Bàn Lỗ 04',N'Pool (Lỗ)',60000,N'Trống');
  INSERT dbo.MenuDichVu(TenDV,LoaiDV,DonGia,TonKho) VALUES
  (N'Nước tăng lực Sting',N'Đồ uống',15000,80),(N'Coca-Cola',N'Đồ uống',12000,9),
  (N'Nước suối',N'Đồ uống',8000,60),(N'Mì xào bò',N'Đồ ăn',35000,8),
  (N'Khoai tây chiên',N'Đồ ăn',30000,30),(N'Thuê gậy Carbon',N'Phụ kiện',50000,0),
  (N'Phấn bida',N'Phụ kiện',10000,0);
  -- Dữ liệu lịch sử giả lập 7 ngày; kho mẫu là tồn hiện tại sau lịch sử.
  DECLARE @i int=1,@ban int,@dv int,@hd int,@start datetime,@finish datetime,@rate decimal(18,2),@price decimal(18,2),@qty int;
  WHILE @i<=14
  BEGIN
   SELECT @ban=MaBan,@rate=GiaTheoGio FROM dbo.BanBida WHERE TenBan=CASE @i%3 WHEN 0 THEN N'Bàn Lỗ 01' WHEN 1 THEN N'Bàn Carom 01' ELSE N'Bàn VIP 01' END;
   SELECT @dv=MaDV,@price=DonGia FROM dbo.MenuDichVu WHERE TenDV=CASE @i%4 WHEN 0 THEN N'Mì xào bò' WHEN 1 THEN N'Nước tăng lực Sting' WHEN 2 THEN N'Coca-Cola' ELSE N'Thuê gậy Carbon' END;
   SET @start=DATEADD(hour,CASE @i%3 WHEN 0 THEN 9 WHEN 1 THEN 14 ELSE 19 END,CONVERT(datetime,CONVERT(date,DATEADD(day,-((@i+1)/2),GETDATE()))));
   SET @finish=DATEADD(minute,90,@start); SET @qty=1+@i%4;
   INSERT dbo.HoaDon(MaBan,GioBatDau,GioKetThuc,TienGioChoi,TienDichVu,GiamGia,TrangThai) VALUES(@ban,@start,@finish,@rate*1.5,@price*@qty,CASE WHEN @i%4=0 THEN 10000 ELSE 0 END,1);
   SET @hd=CONVERT(int,SCOPE_IDENTITY());
   INSERT dbo.ChiTietHoaDon VALUES(@hd,@dv,@qty,@price);
   SET @i+=1;
  END;
  SELECT @ban=MaBan FROM dbo.BanBida WHERE TenBan=N'Bàn Lỗ 02';
  INSERT dbo.HoaDon(MaBan,GioBatDau) VALUES(@ban,DATEADD(minute,-32,GETDATE()));
  SET @hd=CONVERT(int,SCOPE_IDENTITY());
  SELECT @dv=MaDV,@price=DonGia FROM dbo.MenuDichVu WHERE TenDV=N'Nước tăng lực Sting';
  INSERT dbo.ChiTietHoaDon VALUES(@hd,@dv,2,@price);
  UPDATE dbo.BanBida SET TrangThai=N'Đang chơi' WHERE MaBan=@ban;
 END;
 COMMIT;
END TRY
BEGIN CATCH
 IF @@TRANCOUNT>0 ROLLBACK;
 THROW;
END CATCH;
GO
