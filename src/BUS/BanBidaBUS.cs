using DAL;
using DTO;
namespace BUS;
public class BanBidaBUS
{
    private readonly BanBidaDAL dal=new();
    public List<BanBidaDTO> GetAll()=>dal.GetAll();
    public int MoBan(int id)=>id>0?dal.MoBan(id):throw new ArgumentException("Mã bàn không hợp lệ.");
}
