using DAL;
using DTO;
namespace BUS;
public class HoaDonBUS
{
    private readonly HoaDonDAL dal=new();
    public List<ChiTietHoaDonDTO> GetDetails(int id)=>dal.GetDetails(id);
    public HoaDonDTO Estimate(int id)=>dal.Estimate(id);
    public HoaDonDTO Pay(int id)=>id>0?dal.Pay(id):throw new ArgumentException("Hóa đơn không hợp lệ.");
    public void AddService(int id,int dv,int qty) { Validate(id,dv,qty);dal.AddService(id,dv,qty); }
    public void RemoveService(int id,int ct,int qty) { Validate(id,ct,qty);dal.RemoveService(id,ct,qty); }
    private static void Validate(int id,int item,int qty) { if(id<=0||item<=0||qty<=0||qty>100000) throw new ArgumentException("Mã hoặc số lượng không hợp lệ."); }
}
