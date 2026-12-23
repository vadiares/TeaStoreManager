namespace DTO
{
    public class DoanhThuDTO
    {
        public DateTime Ngay { get; set; }
        /// <summary>Nhãn hiển thị: dd/MM/yyyy hoặc MM/yyyy</summary>
        public string Nhan { get; set; }
        public int SoHoaDon { get; set; }
        public decimal DoanhThu { get; set; }      // tổng thu (đã gồm VAT)
        public decimal GiaVon { get; set; }
        public decimal LoiNhuan { get; set; }      // (doanh thu - VAT) - giá vốn
    }

    public class TopSanPhamDTO
    {
        public string TenSP { get; set; }
        public int SoLuongBan { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class TongQuanDTO
    {
        public decimal DoanhThuHomNay { get; set; }
        public int SoHoaDonHomNay { get; set; }
        public decimal DoanhThuThang { get; set; }
        public int SoBienTheSapHet { get; set; }
        public int TongKhachHang { get; set; }
    }
}
