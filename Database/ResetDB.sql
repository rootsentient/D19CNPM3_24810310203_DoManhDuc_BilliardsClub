USE BilliardsDB;
GO

BEGIN TRANSACTION;

-- Xóa chi tiết hóa đơn
DELETE FROM dbo.ChiTietHoaDon;

-- Xóa toàn bộ hóa đơn
DELETE FROM dbo.HoaDon;

-- Đặt lại mã hóa đơn từ 1
DBCC CHECKIDENT ('dbo.HoaDon', RESEED, 0);

-- Đưa các bàn đang chơi về trạng thái trống
UPDATE dbo.BanBida
SET TrangThai = N'Trống'
WHERE TrangThai = N'Đang chơi';

COMMIT TRANSACTION;
GO