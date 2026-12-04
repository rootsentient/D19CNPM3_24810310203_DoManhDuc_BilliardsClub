using System.Data;
namespace DAL;
public class ThongKeDAL
{
    private DataTable Query(string sql, DateTime from, DateTime to)
    {
        using var cn=DBConnection.Open(); using var cmd=DBConnection.Cmd(cn,sql,null,("@from",from),("@to",to));
        using var r=cmd.ExecuteReader(); var table=new DataTable(); table.Load(r); return table;
    }
    public DataTable Revenue(DateTime from,DateTime to)=>Query("""
        SELECT CAST(KetThuc AS DATE) AS [Ngày],COUNT(*) AS [Hóa đơn],SUM(TienGio) AS [Tiền giờ],SUM(TienDichVu) AS [Tiền dịch vụ],SUM(TongTien) AS [Tổng doanh thu]
        FROM dbo.HoaDon WHERE TrangThai=N'DA_THANH_TOAN' AND KetThuc>=@from AND KetThuc<@to GROUP BY CAST(KetThuc AS DATE) ORDER BY [Ngày]
        """,from,to);
    public DataTable Tables(DateTime from,DateTime to)=>Query("""
        SELECT b.TenBan AS [Bàn],COUNT(h.MaHD) AS [Lượt thanh toán],COALESCE(SUM(h.TienGio),0) AS [Doanh thu giờ],
          CAST(COALESCE(SUM(CASE WHEN h.MaHD IS NULL THEN 0 ELSE DATEDIFF(SECOND,CASE WHEN h.BatDau<@from THEN @from ELSE h.BatDau END,h.KetThuc) END),0)/60.0 AS DECIMAL(18,2)) AS [Phút sử dụng],
          CAST(COALESCE(SUM(CASE WHEN h.MaHD IS NULL THEN 0 ELSE DATEDIFF(SECOND,CASE WHEN h.BatDau<@from THEN @from ELSE h.BatDau END,h.KetThuc) END),0)*100.0/NULLIF(DATEDIFF(SECOND,@from,@to),0) AS DECIMAL(18,2)) AS [Hiệu suất %]
        FROM dbo.BanBida b LEFT JOIN dbo.HoaDon h ON b.MaBan=h.MaBan AND h.TrangThai=N'DA_THANH_TOAN' AND h.KetThuc>=@from AND h.KetThuc<@to GROUP BY b.MaBan,b.TenBan ORDER BY b.MaBan
        """,from,to);
    public DataTable Services(DateTime from,DateTime to)=>Query("""
        SELECT m.TenDV AS [Dịch vụ],SUM(c.SoLuong) AS [Số lượng bán],SUM(c.ThanhTien) AS [Doanh thu]
        FROM dbo.ChiTietHoaDon c JOIN dbo.MenuDichVu m ON c.MaDV=m.MaDV JOIN dbo.HoaDon h ON c.MaHD=h.MaHD
        WHERE h.TrangThai=N'DA_THANH_TOAN' AND h.KetThuc>=@from AND h.KetThuc<@to GROUP BY m.MaDV,m.TenDV ORDER BY [Số lượng bán] DESC
        """,from,to);
    public DataTable Stock()=>Query("SELECT TenDV AS [Dịch vụ],TonKho AS [Tồn kho],NguongCanhBao AS [Ngưỡng cảnh báo],CASE WHEN TonKho=0 THEN N'Hết hàng' ELSE N'Sắp hết' END AS [Trạng thái] FROM dbo.MenuDichVu WHERE DangBan=1 AND TonKho<=NguongCanhBao ORDER BY TonKho",DateTime.Today,DateTime.Today.AddDays(1));
}
