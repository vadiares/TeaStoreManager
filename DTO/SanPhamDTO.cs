namespace DTO
{
    public class LoaiSanPhamDTO
    {
        public int MaLoai { get; set; }
        public string TenLoai { get; set; }
        public override string ToString() => TenLoai;
    }

    public class SanPhamDTO
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public int MaLoai { get; set; }
        public string TenLoai { get; set; }
        public string XuatXu { get; set; }
        public string MoTa { get; set; }
        /// <summary>Đường dẫn ảnh (tương đối so với thư mục chạy chương trình), vd: Images\abc.jpg</summary>
        public string HinhAnh { get; set; }
        public bool TrangThai { get; set; } = true;
        public int TongTon { get; set; }

        public string TenTrangThai => TrangThai ? "Đang bán" : "Ngừng bán";
    }

    public class BienTheDTO
    {
        public int MaBT { get; set; }
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string HinhAnh { get; set; }
        public string QuyCach { get; set; }
        public string Dang { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public int TonKho { get; set; }
        public bool TrangThai { get; set; } = true;

        public string TenHienThi => $"{TenSP} ({Dang} {QuyCach})";
        public string TenTrangThai => TrangThai ? "Đang bán" : "Ngừng bán";
    }
}
