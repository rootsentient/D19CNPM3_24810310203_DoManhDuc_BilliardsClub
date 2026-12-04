namespace DTO;
public record BanBidaDTO(int MaBan, string TenBan, string LoaiBan, decimal GiaTheoGio, string TrangThai, int? MaHD, DateTime? GioBatDau);
public record MenuDichVuDTO(int MaDV, string TenDV, string LoaiDV, decimal DonGia, int TonKho)
{
    public string HienThi => $"{TenDV} – {DonGia:N0} đ";
}
public record HoaDonDTO(int MaHD, int MaBan, DateTime GioBatDau, DateTime? GioKetThuc, decimal TienGioChoi, decimal TienDichVu, decimal GiamGia, bool TrangThai);
public record ChiTietHoaDonDTO(int MaHD, int MaDV, int SoLuong, decimal DonGia);
public record PhieuTinhTien(int MaHD, int MaBan, string TenBan, DateTime BatDau, DateTime KetThuc, decimal PhutThuc, decimal PhutTinhTien, decimal GiaGio, decimal TienGio, decimal TienDichVu, decimal GiamGia, bool Block15, string ChiTietKey)
{
    public decimal TongTien => TienGio + TienDichVu - GiamGia;
}
