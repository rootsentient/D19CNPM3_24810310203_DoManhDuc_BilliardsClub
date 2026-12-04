using DAL;
using System.Data;
namespace BUS;
public class ThongKeBUS
{
    private readonly ThongKeDAL dal=new();
    public (DataTable Revenue,DataTable Tables,DataTable Services,DataTable Stock) Get(DateTime from,DateTime to)
    {
        from=from.Date;to=to.Date;
        if(from>to) throw new ArgumentException("Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.");
        if((to-from).TotalDays>366) throw new ArgumentException("Chọn khoảng thời gian tối đa 367 ngày.");
        var end=to.AddDays(1); return(dal.Revenue(from,end),dal.Tables(from,end),dal.Services(from,end),dal.Stock());
    }
}
