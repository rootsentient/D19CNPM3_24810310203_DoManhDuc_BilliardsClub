namespace DTO;
public record HoaDonDTO(int MaHD, int MaBan, string TenBan, DateTime BatDau, DateTime? KetThuc, decimal GiaGio, int SoPhut, decimal TienGio, decimal TienDichVu, string TrangThai)
{
    public decimal TongTien => TienGio + TienDichVu;
}
