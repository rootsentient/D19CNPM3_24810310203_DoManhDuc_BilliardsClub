using DAL;
using DTO;
using System.Data;
namespace BUS;
public static class CauHinhBUS
{
    public static void KetNoi(string value) { DBConnection.ConnectionString=value; using var c=DBConnection.Open(); }
}
public class BanBidaBUS
{
    private readonly BanBidaDAL dal=new();
    public List<BanBidaDTO> DanhSach()=>dal.DanhSach();
    public DateTime GioMayChu()=>dal.GioMayChu();
    public int MoBan(int id)=>dal.MoBan(id);
    public void ChuyenBan(int hd,int ban)=>dal.ChuyenBan(hd,ban);
    public void BaoTri(int id,bool bat)=>dal.BaoTri(id,bat);
}
public class HoaDonBUS
{
    private readonly HoaDonDAL dal=new();
    public DataTable ChiTiet(int id)=>dal.ChiTiet(id);
    public void ThemMon(int hd,int dv,int sl){if(sl<=0) throw new ArgumentException("Số lượng phải lớn hơn 0.");dal.DoiSoLuong(hd,dv,sl);}
    public void GiamMon(int hd,int dv,int sl){if(sl<=0) throw new ArgumentException("Số lượng phải lớn hơn 0.");dal.DoiSoLuong(hd,dv,-sl);}
    public void XoaMon(int hd,int dv)=>dal.XoaMon(hd,dv);
    public PhieuTinhTien XemTien(int hd,decimal giam,bool block){if(giam<0)throw new ArgumentException("Giảm giá không được âm.");return dal.XemTien(hd,giam,block);}
    public void ThanhToan(PhieuTinhTien p)=>dal.ThanhToan(p);
}
public class MenuDichVuBUS
{
    private readonly MenuDichVuDAL dal=new();
    public List<MenuDichVuDTO> DanhSach()=>dal.DanhSach();
    public void Luu(int id,string ten,string loai,decimal gia,int kho){ten=ten.Trim();if(ten.Length==0||ten.Length>100)throw new ArgumentException("Tên dịch vụ cần từ 1 đến 100 ký tự.");if(loai!="Đồ ăn"&&loai!="Đồ uống"&&loai!="Phụ kiện")throw new ArgumentException("Nhóm không hợp lệ.");if(gia<0||gia>1000000000m||kho<0)throw new ArgumentException("Giá hoặc tồn kho không hợp lệ.");dal.Luu(id,ten,loai,gia,kho);}
    public void Xoa(int id)=>dal.Xoa(id);
}
public class ThongKeBUS
{
    private readonly ThongKeDAL dal=new();
    private static void Validate(DateTime from,DateTime to){if(from.Date>to.Date)throw new ArgumentException("Từ ngày không được sau đến ngày.");}
    public DataTable DoanhThu(DateTime a,DateTime b){Validate(a,b);return dal.DoanhThu(a,b);}
    public DataTable HieuSuat(DateTime a,DateTime b){Validate(a,b);return dal.HieuSuat(a,b);}
    public DataTable KhungGio(DateTime a,DateTime b){Validate(a,b);return dal.KhungGio(a,b);}
    public DataTable TopDichVu(DateTime a,DateTime b){Validate(a,b);return dal.TopDichVu(a,b);}
    public DataTable TonKho()=>dal.TonKho();
}
