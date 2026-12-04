using DTO;
using System.Data;
namespace DAL;
public class BanBidaDAL
{
    public List<BanBidaDTO> DanhSach() => DBConnection.Query("SELECT b.*,h.MaHD,h.GioBatDau FROM dbo.BanBida b LEFT JOIN dbo.HoaDon h ON b.MaBan=h.MaBan AND h.TrangThai=0 ORDER BY b.MaBan").AsEnumerable().Select(r=>new BanBidaDTO(r.Field<int>("MaBan"),r.Field<string>("TenBan")!,r.Field<string>("LoaiBan")!,r.Field<decimal>("GiaTheoGio"),r.Field<string>("TrangThai")!,r.Field<int?>("MaHD"),r.Field<DateTime?>("GioBatDau"))).ToList();
    public DateTime GioMayChu() { using var c=DBConnection.Open(); return (DateTime)DBConnection.Scalar(c,null,"SELECT GETDATE()"); }
    public int MoBan(int maBan) => DBConnection.Atomic((c,t)=>{
        if(DBConnection.Exec(c,t,"UPDATE dbo.BanBida SET TrangThai=N'Đang chơi' WHERE MaBan=@b AND TrangThai=N'Trống'",("@b",maBan))!=1) throw new InvalidOperationException("Bàn không còn trống.");
        return Convert.ToInt32(DBConnection.Scalar(c,t,"INSERT dbo.HoaDon(MaBan,GioBatDau) OUTPUT INSERTED.MaHD VALUES(@b,GETDATE())",("@b",maBan)));
    });
    public void ChuyenBan(int maHD,int banMoi) => DBConnection.Atomic((c,t)=>{
        var old=DBConnection.Scalar(c,t,"SELECT MaBan FROM dbo.HoaDon WHERE MaHD=@h AND TrangThai=0",("@h",maHD));
        if(old==DBNull.Value) throw new InvalidOperationException("Hóa đơn không còn mở.");
        if((int)old==banMoi) throw new InvalidOperationException("Hãy chọn bàn khác.");
        if(DBConnection.Exec(c,t,"UPDATE dbo.BanBida SET TrangThai=N'Đang chơi' WHERE MaBan=@b AND TrangThai=N'Trống'",("@b",banMoi))!=1) throw new InvalidOperationException("Bàn đích không còn trống.");
        DBConnection.Exec(c,t,"UPDATE dbo.HoaDon SET MaBan=@b WHERE MaHD=@h",("@b",banMoi),("@h",maHD));
        if(DBConnection.Exec(c,t,"UPDATE dbo.BanBida SET TrangThai=N'Trống' WHERE MaBan=@b AND TrangThai=N'Đang chơi'",("@b",old))!=1) throw new InvalidOperationException("Trạng thái bàn cũ không hợp lệ.");
        return true;
    });
    public void BaoTri(int maBan,bool bat) => DBConnection.Atomic((c,t)=>{
        if(DBConnection.Exec(c,t,"UPDATE dbo.BanBida SET TrangThai=@m WHERE MaBan=@b AND TrangThai=@c AND NOT EXISTS(SELECT 1 FROM dbo.HoaDon WHERE MaBan=@b AND TrangThai=0)",("@m",bat?"Bảo trì":"Trống"),("@c",bat?"Trống":"Bảo trì"),("@b",maBan))!=1) throw new InvalidOperationException("Không thể thay đổi trạng thái bàn này."); return true;
    });
}
