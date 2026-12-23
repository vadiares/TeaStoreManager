namespace DTO
{
    public class ChiTietPhieuNhapDTO
    {
        public int MaPN { get; set; }
        public int MaBT { get; set; }
        public string TenSP { get; set; }
        public string QuyCach { get; set; }
        public string Dang { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaNhap { get; set; }

        public decimal ThanhTien => SoLuong * DonGiaNhap;
        public string TenHienThi => $"{TenSP} ({Dang} {QuyCach})";
    }

    public class PhieuNhapDTO
    {
        public int MaPN { get; set; }
        public DateTime NgayNhap { get; set; }
        public int MaNCC { get; set; }
        public string TenNCC { get; set; }
        public int MaTK { get; set; }
        public string TenNV { get; set; }
        public decimal TongTien { get; set; }
        public string GhiChu { get; set; }

        public List<ChiTietPhieuNhapDTO> ChiTiet { get; set; } = new List<ChiTietPhieuNhapDTO>();
    }
}
