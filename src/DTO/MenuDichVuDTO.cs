namespace DTO;
public record MenuDichVuDTO(int MaDV, string TenDV, decimal DonGia, int TonKho, int NguongCanhBao, bool DangBan)
{
    public override string ToString() => $"{TenDV} — {DonGia:N0} đ (còn {TonKho})";
}
