namespace DTO;
public record BanBidaDTO(int MaBan, string TenBan, decimal GiaGio, int? MaHD, DateTime? BatDau, decimal? GiaGioHoaDon)
{
    public bool DangChoi => MaHD.HasValue;
}
