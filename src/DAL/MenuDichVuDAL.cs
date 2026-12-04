using DTO;
namespace DAL;
public class MenuDichVuDAL
{
    public List<MenuDichVuDTO> GetAll(bool onlyActive = false)
    {
        using var cn = DBConnection.Open();
        using var cmd = DBConnection.Cmd(cn,"SELECT MaDV,TenDV,DonGia,TonKho,NguongCanhBao,DangBan FROM dbo.MenuDichVu WHERE (@active=0 OR DangBan=1) ORDER BY TenDV",null,("@active",onlyActive));
        using var r = cmd.ExecuteReader(); var list = new List<MenuDichVuDTO>();
        while(r.Read()) list.Add(new(r.GetInt32(0),r.GetString(1),r.GetDecimal(2),r.GetInt32(3),r.GetInt32(4),r.GetBoolean(5)));
        return list;
    }
    public void Save(MenuDichVuDTO x)
    {
        using var cn = DBConnection.Open();
        // Cập nhật thông tin menu, tồn kho của món cũ chỉ thay đổi bằng chức năng điều chỉnh kho.
        var sql = x.MaDV == 0 ? "INSERT dbo.MenuDichVu(TenDV,DonGia,TonKho,NguongCanhBao,DangBan) VALUES(@ten,@gia,@kho,@nguong,@ban)" : "UPDATE dbo.MenuDichVu SET TenDV=@ten,DonGia=@gia,NguongCanhBao=@nguong,DangBan=@ban WHERE MaDV=@id";
        using var cmd = DBConnection.Cmd(cn,sql,null,("@id",x.MaDV),("@ten",x.TenDV),("@gia",x.DonGia),("@kho",x.TonKho),("@nguong",x.NguongCanhBao),("@ban",x.DangBan));
        if(cmd.ExecuteNonQuery()!=1) throw new InvalidOperationException("Không tìm thấy dịch vụ.");
    }
    public void AdjustStock(int id, int delta)
    {
        using var cn=DBConnection.Open();
        using var cmd=DBConnection.Cmd(cn,"UPDATE dbo.MenuDichVu SET TonKho=TonKho+@delta WHERE MaDV=@id AND CAST(TonKho AS BIGINT)+@delta BETWEEN 0 AND 2147483647",null,("@id",id),("@delta",delta));
        if(cmd.ExecuteNonQuery()!=1) throw new InvalidOperationException("Điều chỉnh kho không hợp lệ hoặc dịch vụ không tồn tại.");
    }
}
