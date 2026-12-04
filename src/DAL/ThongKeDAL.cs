using System.Data;
namespace DAL;
public class ThongKeDAL
{
    private const string Paid="h.TrangThai=1 AND h.GioKetThuc>=@from AND h.GioKetThuc<@to";
    private DataTable Range(string sql,DateTime from,DateTime to)=>DBConnection.Query(sql,("@from",from.Date),("@to",to.Date.AddDays(1)));
    public DataTable DoanhThu(DateTime from,DateTime to)=>Range($"SELECT CONVERT(date,h.GioKetThuc) AS Ngay,COUNT(*) AS HoaDon,SUM(h.TienGioChoi) AS TienGio,SUM(h.TienDichVu) AS TienDV,SUM(h.GiamGia) AS GiamGia,SUM(h.TienGioChoi+h.TienDichVu-h.GiamGia) AS DoanhThu FROM dbo.HoaDon h WHERE {Paid} GROUP BY CONVERT(date,h.GioKetThuc) ORDER BY Ngay",from,to);
    public DataTable HieuSuat(DateTime from,DateTime to)=>Range($"SELECT b.MaBan,b.TenBan,b.LoaiBan,COUNT(h.MaHD) AS HoaDon,CAST(COALESCE(SUM(DATEDIFF_BIG(second,h.GioBatDau,h.GioKetThuc))/3600.0,0) AS decimal(18,2)) AS SoGio,COALESCE(SUM(h.TienGioChoi),0) AS TienGio,COALESCE(SUM(h.TienDichVu),0) AS TienDV,COALESCE(SUM(h.TienGioChoi+h.TienDichVu-h.GiamGia),0) AS DoanhThu FROM dbo.BanBida b LEFT JOIN dbo.HoaDon h ON b.MaBan=h.MaBan AND {Paid} GROUP BY b.MaBan,b.TenBan,b.LoaiBan ORDER BY DoanhThu DESC,b.MaBan",from,to);
    public DataTable KhungGio(DateTime from,DateTime to)=>Range("WITH slots AS (SELECT 1 AS Id,N'Sáng 08–12h' AS KhungGio UNION ALL SELECT 2,N'Chiều 12–18h' UNION ALL SELECT 3,N'Tối 18–24h' UNION ALL SELECT 4,N'Ngoài khung 00–08h'), opened AS (SELECT CASE WHEN DATEPART(hour,GioBatDau)>=18 THEN 3 WHEN DATEPART(hour,GioBatDau)>=12 THEN 2 WHEN DATEPART(hour,GioBatDau)>=8 THEN 1 ELSE 4 END AS Id FROM dbo.HoaDon WHERE GioBatDau>=@from AND GioBatDau<@to) SELECT s.KhungGio,COUNT(o.Id) AS HoaDon FROM slots s LEFT JOIN opened o ON s.Id=o.Id GROUP BY s.Id,s.KhungGio ORDER BY s.Id",from,to);
    public DataTable TopDichVu(DateTime from,DateTime to)=>Range($"SELECT TOP 5 m.MaDV,m.TenDV,SUM(CONVERT(bigint,ct.SoLuong)) AS SoLuong,SUM(ct.SoLuong*ct.DonGia) AS DoanhThu FROM dbo.ChiTietHoaDon ct JOIN dbo.HoaDon h ON ct.MaHD=h.MaHD JOIN dbo.MenuDichVu m ON ct.MaDV=m.MaDV WHERE {Paid} GROUP BY m.MaDV,m.TenDV ORDER BY SoLuong DESC,DoanhThu DESC,m.MaDV",from,to);
    public DataTable TonKho()=>DBConnection.Query("SELECT MaDV,TenDV,LoaiDV,DonGia,TonKho FROM dbo.MenuDichVu WHERE LoaiDV IN(N'Đồ ăn',N'Đồ uống') AND TonKho<=10 ORDER BY TonKho,MaDV");
}
