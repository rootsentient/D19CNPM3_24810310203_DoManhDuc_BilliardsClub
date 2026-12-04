using DTO;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;
namespace DAL;
public class HoaDonDAL
{
    private const string DetailSql="SELECT ct.MaDV,m.TenDV,m.LoaiDV,ct.SoLuong,ct.DonGia,ct.SoLuong*ct.DonGia AS ThanhTien FROM dbo.ChiTietHoaDon ct JOIN dbo.MenuDichVu m ON ct.MaDV=m.MaDV WHERE ct.MaHD=@h ORDER BY ct.MaDV";
    public DataTable ChiTiet(int id)=>DBConnection.Query(DetailSql,("@h",id));
    private static void KiemTraMo(SqlConnection c,SqlTransaction t,int id)
    {
        if(Convert.ToInt32(DBConnection.Scalar(c,t,"SELECT COUNT(*) FROM dbo.HoaDon WHERE MaHD=@h AND TrangThai=0",("@h",id)))!=1) throw new InvalidOperationException("Hóa đơn đã đóng hoặc không tồn tại.");
    }
    // delta: số lượng thêm (+) hoặc giảm (-). Đơn giá đã gọi không bị thay đổi.
    public void DoiSoLuong(int id,int dv,int delta) => DBConnection.Atomic((c,t)=>{
        KiemTraMo(c,t,id);
        var menu=DBConnection.Query(c,t,"SELECT LoaiDV,DonGia,TonKho FROM dbo.MenuDichVu WHERE MaDV=@d",("@d",dv));
        if(menu.Rows.Count!=1) throw new InvalidOperationException("Dịch vụ không tồn tại.");
        var m=menu.Rows[0];
        var prev=DBConnection.Scalar(c,t,"SELECT SoLuong FROM dbo.ChiTietHoaDon WHERE MaHD=@h AND MaDV=@d",("@h",id),("@d",dv));
        int old=prev==DBNull.Value?0:(int)prev; int next=checked(old+delta);
        if(next<0 || next>100000) throw new InvalidOperationException("Số lượng không hợp lệ.");
        if(delta>0 && (string)m["LoaiDV"]!="Phụ kiện") {
            int reserved=Convert.ToInt32(DBConnection.Scalar(c,t,"SELECT COALESCE(SUM(ct.SoLuong),0) FROM dbo.ChiTietHoaDon ct JOIN dbo.HoaDon h ON ct.MaHD=h.MaHD WHERE ct.MaDV=@d AND h.TrangThai=0 AND h.MaHD<>@h",("@d",dv),("@h",id)));
            if(next>(int)m["TonKho"]-reserved) throw new InvalidOperationException($"Không đủ tồn kho khả dụng (còn {Math.Max(0,(int)m["TonKho"]-reserved-old)} có thể gọi thêm).");
        }
        if(next==0) DBConnection.Exec(c,t,"DELETE dbo.ChiTietHoaDon WHERE MaHD=@h AND MaDV=@d",("@h",id),("@d",dv));
        else if(old==0) DBConnection.Exec(c,t,"INSERT dbo.ChiTietHoaDon(MaHD,MaDV,SoLuong,DonGia) VALUES(@h,@d,@s,@g)",("@h",id),("@d",dv),("@s",next),("@g",m["DonGia"]));
        else DBConnection.Exec(c,t,"UPDATE dbo.ChiTietHoaDon SET SoLuong=@s WHERE MaHD=@h AND MaDV=@d",("@s",next),("@h",id),("@d",dv));
        return true;
    });
    public void XoaMon(int id,int dv) => DBConnection.Atomic((c,t)=>{ KiemTraMo(c,t,id); DBConnection.Exec(c,t,"DELETE dbo.ChiTietHoaDon WHERE MaHD=@h AND MaDV=@d",("@h",id),("@d",dv)); return true; });
    private static PhieuTinhTien Tinh(SqlConnection c,SqlTransaction t,int id,decimal giam,bool block,DateTime? end=null)
    {
        var rows=DBConnection.Query(c,t,"SELECT h.MaBan,h.GioBatDau,b.TenBan,b.GiaTheoGio,GETDATE() AS NowAt FROM dbo.HoaDon h JOIN dbo.BanBida b ON h.MaBan=b.MaBan WHERE h.MaHD=@h AND h.TrangThai=0 AND b.TrangThai=N'Đang chơi'",("@h",id));
        if(rows.Rows.Count!=1) throw new InvalidOperationException("Hóa đơn không còn mở.");
        var r=rows.Rows[0]; var start=(DateTime)r["GioBatDau"]; var finish=end??(DateTime)r["NowAt"];
        if(finish<start || finish>(DateTime)r["NowAt"]) throw new InvalidOperationException("Thời điểm thanh toán không hợp lệ.");
        decimal minutes=(decimal)(finish-start).TotalMinutes;
        decimal billed=block?Math.Max(15m,Math.Ceiling(minutes/15m)*15m):minutes;
        decimal rate=(decimal)r["GiaTheoGio"];
        decimal time=decimal.Round(billed*rate/60m,2,MidpointRounding.AwayFromZero);
        var details=DBConnection.Query(c,t,DetailSql,("@h",id));
        decimal services=details.AsEnumerable().Sum(x=>Convert.ToDecimal(x["ThanhTien"]));
        if(giam<0 || giam>time+services) throw new InvalidOperationException("Giảm giá phải từ 0 đến tổng tiền trước giảm.");
        string key=string.Join(";",details.AsEnumerable().Select(x=>FormattableString.Invariant($"{x["MaDV"]}:{x["SoLuong"]}:{x["DonGia"]}:{x["LoaiDV"]}")));
        return new(id,(int)r["MaBan"],(string)r["TenBan"],start,finish,minutes,billed,rate,time,services,giam,block,key);
    }
    public PhieuTinhTien XemTien(int id,decimal giam,bool block)=>DBConnection.Atomic((c,t)=>Tinh(c,t,id,giam,block));
    public void ThanhToan(PhieuTinhTien quote) => DBConnection.Atomic((c,t)=>{
        // Chốt đúng số tiền đã xác nhận. Nếu món, bàn hoặc giá đổi, buộc tính lại.
        var current=Tinh(c,t,quote.MaHD,quote.GiamGia,quote.Block15,quote.KetThuc);
        if(current!=quote) throw new InvalidOperationException("Hóa đơn đã thay đổi, hãy tính tiền lại.");
        var id=quote.MaHD;
        if(DBConnection.Exec(c,t,"UPDATE dbo.HoaDon SET GioKetThuc=@end,TienGioChoi=@tg,TienDichVu=@dv,GiamGia=@gg,TrangThai=1 WHERE MaHD=@h AND TrangThai=0",("@end",quote.KetThuc),("@tg",quote.TienGio),("@dv",quote.TienDichVu),("@gg",quote.GiamGia),("@h",id))!=1) throw new InvalidOperationException("Hóa đơn đã được thanh toán.");
        var rows=DBConnection.Query(c,t,DetailSql,("@h",id));
        foreach(DataRow r in rows.Rows) {
            if((string)r["LoaiDV"]=="Phụ kiện") continue;
            if(DBConnection.Exec(c,t,"UPDATE dbo.MenuDichVu SET TonKho=TonKho-@s WHERE MaDV=@d AND TonKho>=@s",("@s",r["SoLuong"]),("@d",r["MaDV"]))!=1) throw new InvalidOperationException($"Không đủ tồn kho: {r["TenDV"]}.");
        }
        if(DBConnection.Exec(c,t,"UPDATE dbo.BanBida SET TrangThai=N'Trống' WHERE MaBan=@b AND TrangThai=N'Đang chơi'",("@b",quote.MaBan))!=1) throw new InvalidOperationException("Trạng thái bàn đã thay đổi.");
        return true;
    });
}
