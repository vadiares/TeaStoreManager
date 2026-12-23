namespace DTO
{
    public class ChiTietHoaDonDTO
    {
        public int MaHD { get; set; }
        public int MaBT { get; set; }
        public string TenSP { get; set; }
        public string QuyCach { get; set; }
        public string Dang { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal GiaVon { get; set; }

        public decimal ThanhTien => SoLuong * DonGia;
        public string TenHienThi => $"{TenSP} ({Dang} {QuyCach})";
    }

    public class HoaDonDTO
    {
        public int MaHD { get; set; }
        public DateTime NgayLap { get; set; }
        public int? MaKH { get; set; }
        public string TenKH { get; set; }
        public int MaTK { get; set; }
        public string TenNV { get; set; }

        public decimal TongTienHang { get; set; }
        public decimal PhanTramGiam { get; set; }
        public decimal TienGiam { get; set; }
        public decimal PhanTramVAT { get; set; }
        public decimal TienVAT { get; set; }
        public decimal TongThanhToan { get; set; }
        public decimal TienKhachDua { get; set; }
        public int DiemCong { get; set; }
        public string GhiChu { get; set; }
        public bool TrangThai { get; set; } = true;

        public List<ChiTietHoaDonDTO> ChiTiet { get; set; } = new List<ChiTietHoaDonDTO>();

        public decimal TienThua => TienKhachDua - TongThanhToan;
        public string TenTrangThai => TrangThai ? "Hoàn thành" : "Đã hủy";
    }
}
