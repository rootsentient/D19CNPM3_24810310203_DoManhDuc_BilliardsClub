using DAL;
using DTO;
namespace BUS;
public class MenuDichVuBUS
{
    private readonly MenuDichVuDAL dal=new();
    public List<MenuDichVuDTO> GetAll(bool active=false)=>dal.GetAll(active);
    public void Save(MenuDichVuDTO x)
    {
        var name=x.TenDV.Trim();
        if(name.Length==0||name.Length>100||x.DonGia<=0||x.DonGia>100000000||x.TonKho<0||x.NguongCanhBao<0) throw new ArgumentException("Vui lòng nhập tên, giá và tồn kho hợp lệ.");
        dal.Save(x with { TenDV=name });
    }
    public void AdjustStock(int id,int delta) { if(id<=0||delta==0) throw new ArgumentException("Chọn món và nhập số lượng điều chỉnh khác 0.");dal.AdjustStock(id,delta); }
}
