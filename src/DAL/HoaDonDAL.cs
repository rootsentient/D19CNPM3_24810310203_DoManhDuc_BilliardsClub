using DTO;
using Microsoft.Data.SqlClient;
namespace DAL;
public class HoaDonDAL
{
    private const string SelectHD = "SELECT h.MaHD,h.MaBan,b.TenBan,h.BatDau,h.KetThuc,h.GiaGio,h.SoPhut,h.TienGio,h.TienDichVu,h.TrangThai FROM dbo.HoaDon h JOIN dbo.BanBida b ON h.MaBan=b.MaBan WHERE h.MaHD=@id";
    private static HoaDonDTO ReadHD(SqlDataReader r) => new(r.GetInt32(0),r.GetInt32(1),r.GetString(2),r.GetDateTime(3),r.IsDBNull(4)?null:r.GetDateTime(4),r.GetDecimal(5),r.GetInt32(6),r.GetDecimal(7),r.GetDecimal(8),r.GetString(9));
    private static HoaDonDTO Get(SqlConnection cn, int id, SqlTransaction? tx = null)
    {
        using var cmd=DBConnection.Cmd(cn,SelectHD,tx,("@id",id)); using var r=cmd.ExecuteReader();
        if(!r.Read()) throw new InvalidOperationException("Không tìm thấy hóa đơn."); return ReadHD(r);
    }
    public HoaDonDTO Get(int id) { using var cn=DBConnection.Open(); return Get(cn,id); }
    private static void LockOpen(SqlConnection cn, SqlTransaction tx, int id)
    {
        using var cmd=DBConnection.Cmd(cn,"SELECT TrangThai FROM dbo.HoaDon WITH (UPDLOCK,HOLDLOCK) WHERE MaHD=@id",tx,("@id",id));
        if((string?)cmd.ExecuteScalar()!="DANG_CHOI") throw new InvalidOperationException("Hóa đơn không còn mở.");
    }
    public List<ChiTietHoaDonDTO> GetDetails(int id)
    {
        using var cn=DBConnection.Open(); using var cmd=DBConnection.Cmd(cn,"SELECT c.MaCT,c.MaDV,m.TenDV,c.SoLuong,c.DonGia FROM dbo.ChiTietHoaDon c JOIN dbo.MenuDichVu m ON c.MaDV=m.MaDV WHERE c.MaHD=@id ORDER BY c.MaCT",null,("@id",id));
        using var r=cmd.ExecuteReader(); var list=new List<ChiTietHoaDonDTO>();
        while(r.Read()) list.Add(new(r.GetInt32(0),r.GetInt32(1),r.GetString(2),r.GetInt32(3),r.GetDecimal(4))); return list;
    }
    public void AddService(int id,int dv,int qty) => DBConnection.Transaction((cn,tx)=>
    {
        LockOpen(cn,tx,id);
        using var stock=DBConnection.Cmd(cn,"UPDATE dbo.MenuDichVu SET TonKho=TonKho-@qty OUTPUT INSERTED.DonGia WHERE MaDV=@dv AND DangBan=1 AND TonKho>=@qty",tx,("@qty",qty),("@dv",dv));
        var price=stock.ExecuteScalar() ?? throw new InvalidOperationException("Không đủ tồn kho hoặc món đã ngừng bán.");
        using var line=DBConnection.Cmd(cn,"""
            UPDATE dbo.ChiTietHoaDon SET SoLuong=SoLuong+@qty WHERE MaHD=@id AND MaDV=@dv AND DonGia=@price;
            IF @@ROWCOUNT=0 INSERT dbo.ChiTietHoaDon(MaHD,MaDV,SoLuong,DonGia) VALUES(@id,@dv,@qty,@price);
            """,tx,("@id",id),("@dv",dv),("@qty",qty),("@price",price));
        line.ExecuteNonQuery(); return true;
    });
    public void RemoveService(int id,int ct,int qty) => DBConnection.Transaction((cn,tx)=>
    {
        LockOpen(cn,tx,id); int dv, old;
        using(var cmd=DBConnection.Cmd(cn,"SELECT MaDV,SoLuong FROM dbo.ChiTietHoaDon WHERE MaHD=@id AND MaCT=@ct",tx,("@id",id),("@ct",ct)))
        using(var r=cmd.ExecuteReader()) { if(!r.Read()) throw new InvalidOperationException("Không tìm thấy dòng dịch vụ."); dv=r.GetInt32(0);old=r.GetInt32(1); }
        if(qty>old) throw new InvalidOperationException("Số lượng hủy vượt quá số đã gọi.");
        using var stock=DBConnection.Cmd(cn,"UPDATE dbo.MenuDichVu SET TonKho=TonKho+@qty WHERE MaDV=@dv",tx,("@qty",qty),("@dv",dv)); stock.ExecuteNonQuery();
        using var line=DBConnection.Cmd(cn,qty==old?"DELETE dbo.ChiTietHoaDon WHERE MaCT=@ct":"UPDATE dbo.ChiTietHoaDon SET SoLuong=SoLuong-@qty WHERE MaCT=@ct",tx,("@ct",ct),("@qty",qty)); line.ExecuteNonQuery(); return true;
    });
    public HoaDonDTO Estimate(int id)
    {
        using var cn=DBConnection.Open();
        using var cmd=DBConnection.Cmd(cn,"""
            SELECT h.MaHD,h.MaBan,b.TenBan,h.BatDau,h.KetThuc,h.GiaGio,
             CASE WHEN h.TrangThai=N'DANG_CHOI' THEN CASE WHEN p.Seconds=0 THEN 1 ELSE CONVERT(INT,CEILING(p.Seconds/60.0)) END ELSE h.SoPhut END,
             CASE WHEN h.TrangThai=N'DANG_CHOI' THEN CAST(ROUND(h.GiaGio*p.Seconds/3600.0,0) AS DECIMAL(18,2)) ELSE h.TienGio END,
             CASE WHEN h.TrangThai=N'DANG_CHOI' THEN COALESCE((SELECT SUM(c.ThanhTien) FROM dbo.ChiTietHoaDon c WHERE c.MaHD=h.MaHD),0) ELSE h.TienDichVu END,h.TrangThai
            FROM dbo.HoaDon h JOIN dbo.BanBida b ON h.MaBan=b.MaBan
            CROSS APPLY (SELECT CASE WHEN DATEDIFF(SECOND,h.BatDau,SYSDATETIME())<0 THEN 0 ELSE DATEDIFF(SECOND,h.BatDau,SYSDATETIME()) END AS Seconds) p
            WHERE h.MaHD=@id
            """,null,("@id",id));
        using var r=cmd.ExecuteReader(); if(!r.Read()) throw new InvalidOperationException("Không tìm thấy hóa đơn."); return ReadHD(r);
    }
    public HoaDonDTO Pay(int id) => DBConnection.Transaction((cn,tx)=>
    {
        LockOpen(cn,tx,id);
        using var cmd=DBConnection.Cmd(cn,"""
            DECLARE @start DATETIME2(0)=(SELECT BatDau FROM dbo.HoaDon WHERE MaHD=@id);
            DECLARE @seconds INT=DATEDIFF(SECOND,@start,SYSDATETIME());
            IF @seconds<0 SET @seconds=0;
            DECLARE @now DATETIME2(0)=DATEADD(SECOND,@seconds,@start);
            DECLARE @minutes INT=CONVERT(INT,CEILING(@seconds/60.0));
            IF @minutes<1 SET @minutes=1;
            UPDATE dbo.HoaDon SET KetThuc=@now,SoPhut=@minutes,
              TienGio=ROUND(GiaGio*@seconds/3600.0,0),
              TienDichVu=COALESCE((SELECT SUM(ThanhTien) FROM dbo.ChiTietHoaDon WHERE MaHD=@id),0),
              TrangThai=N'DA_THANH_TOAN' WHERE MaHD=@id AND TrangThai=N'DANG_CHOI';
            """,tx,("@id",id));
        if(cmd.ExecuteNonQuery()!=1) throw new InvalidOperationException("Không thể thanh toán.");
        return Get(cn,id,tx);
    });
}
