namespace DTO;
public record ChiTietHoaDonDTO(int MaCT, int MaDV, string TenDV, int SoLuong, decimal DonGia)
{
    public decimal ThanhTien => SoLuong * DonGia;
}
