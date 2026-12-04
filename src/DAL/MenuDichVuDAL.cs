using DTO;
using System.Data;
namespace DAL;
public class MenuDichVuDAL
{
    public List<MenuDichVuDTO> DanhSach() => DBConnection.Query("SELECT * FROM dbo.MenuDichVu ORDER BY MaDV").AsEnumerable().Select(r=>new MenuDichVuDTO(r.Field<int>("MaDV"),r.Field<string>("TenDV")!,r.Field<string>("LoaiDV")!,r.Field<decimal>("DonGia"),r.Field<int>("TonKho"))).ToList();
    public void Luu(int id,string ten,string loai,decimal gia,int kho) => DBConnection.Atomic((c,t)=>{
        if(id==0) DBConnection.Exec(c,t,"INSERT dbo.MenuDichVu(TenDV,LoaiDV,DonGia,TonKho) VALUES(@n,@l,@g,@k)",("@n",ten),("@l",loai),("@g",gia),("@k",kho));
        else {
            var old=DBConnection.Scalar(c,t,"SELECT LoaiDV FROM dbo.MenuDichVu WHERE MaDV=@d",("@d",id));
            if(old==DBNull.Value) throw new InvalidOperationException("Dịch vụ không tồn tại.");
            if((string)old!=loai && Convert.ToInt32(DBConnection.Scalar(c,t,"SELECT COUNT(*) FROM dbo.ChiTietHoaDon WHERE MaDV=@d",("@d",id)))>0) throw new InvalidOperationException("Không đổi nhóm dịch vụ đã phát sinh hóa đơn.");
            int reserved=Convert.ToInt32(DBConnection.Scalar(c,t,"SELECT COALESCE(SUM(ct.SoLuong),0) FROM dbo.ChiTietHoaDon ct JOIN dbo.HoaDon h ON ct.MaHD=h.MaHD WHERE ct.MaDV=@d AND h.TrangThai=0",("@d",id)));
            if(loai!="Phụ kiện" && kho<reserved) throw new InvalidOperationException("Tồn kho không được thấp hơn số lượng đang gọi.");
            DBConnection.Exec(c,t,"UPDATE dbo.MenuDichVu SET TenDV=@n,LoaiDV=@l,DonGia=@g,TonKho=@k WHERE MaDV=@d",("@n",ten),("@l",loai),("@g",gia),("@k",kho),("@d",id));
        } return true;
    });
    public void Xoa(int id) => DBConnection.Atomic((c,t)=>{
        if(Convert.ToInt32(DBConnection.Scalar(c,t,"SELECT COUNT(*) FROM dbo.ChiTietHoaDon WHERE MaDV=@d",("@d",id)))>0) throw new InvalidOperationException("Không xóa dịch vụ đã có lịch sử hóa đơn.");
        DBConnection.Exec(c,t,"DELETE FROM dbo.MenuDichVu WHERE MaDV=@d",("@d",id)); return true;
    });
}
