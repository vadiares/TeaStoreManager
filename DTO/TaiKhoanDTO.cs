namespace DTO
{
    public static class VaiTro
    {
        public const string ChuCuaHang = "ChuCuaHang";
        public const string QuanLy = "QuanLy";
        public const string NhanVien = "NhanVien";
    }

    public class TaiKhoanDTO
    {
        public int MaTK { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }
        public string VaiTro { get; set; }
        public bool TrangThai { get; set; } = true;

        public string TenVaiTro => VaiTro == DTO.VaiTro.ChuCuaHang ? "Chủ cửa hàng" : VaiTro == DTO.VaiTro.QuanLy ? "Quản lý" : "Nhân viên";
        public string TenTrangThai => TrangThai ? "Hoạt động" : "Đã khóa";
    }
}
