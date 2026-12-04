using DTO;
namespace DAL;
public class BanBidaDAL
{
    public List<BanBidaDTO> GetAll()
    {
        using var cn = DBConnection.Open();
        using var cmd = DBConnection.Cmd(cn, "SELECT b.MaBan,b.TenBan,b.GiaGio,h.MaHD,h.BatDau,h.GiaGio FROM dbo.BanBida b LEFT JOIN dbo.HoaDon h ON b.MaBan=h.MaBan AND h.TrangThai=N'DANG_CHOI' ORDER BY b.MaBan");
        using var r = cmd.ExecuteReader(); var list = new List<BanBidaDTO>();
        while (r.Read()) list.Add(new(r.GetInt32(0),r.GetString(1),r.GetDecimal(2),r.IsDBNull(3)?null:r.GetInt32(3),r.IsDBNull(4)?null:r.GetDateTime(4),r.IsDBNull(5)?null:r.GetDecimal(5)));
        return list;
    }
    public int MoBan(int maBan) => DBConnection.Transaction((cn, tx) =>
    {
        using var get = DBConnection.Cmd(cn,"SELECT GiaGio FROM dbo.BanBida WITH (UPDLOCK,HOLDLOCK) WHERE MaBan=@id",tx,("@id",maBan));
        var gia = get.ExecuteScalar() ?? throw new InvalidOperationException("Không tìm thấy bàn.");
        using var check = DBConnection.Cmd(cn,"SELECT COUNT(*) FROM dbo.HoaDon WHERE MaBan=@id AND TrangThai=N'DANG_CHOI'",tx,("@id",maBan));
        if ((int)check.ExecuteScalar()! > 0) throw new InvalidOperationException("Bàn đang chơi.");
        using var insert = DBConnection.Cmd(cn,"INSERT dbo.HoaDon(MaBan,GiaGio) OUTPUT INSERTED.MaHD VALUES(@id,@gia)",tx,("@id",maBan),("@gia",gia));
        return (int)insert.ExecuteScalar()!;
    });
}
