using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using DTO;

namespace BUS
{
    /// <summary>Lỗi nghiệp vụ / dữ liệu không hợp lệ - nội dung là tiếng Việt, hiển thị thẳng cho người dùng.</summary>
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message) { }
    }

    /// <summary>Người dùng đang đăng nhập.</summary>
    public static class PhienDangNhap
    {
        public static TaiKhoanDTO HienTai { get; set; }
        public static bool LaChu => HienTai != null && HienTai.VaiTro == VaiTro.ChuCuaHang;
        public static bool LaQuanLy => HienTai != null && HienTai.VaiTro == VaiTro.QuanLy;

        /// <summary>Chủ cửa hàng hoặc quản lý: dùng được mọi chức năng (riêng quản lý tài khoản có giới hạn, xem TaiKhoanBUS).</summary>
        public static bool LaQuanTri => LaChu || LaQuanLy;
    }

    /// <summary>Thông tin in trên hóa đơn - sửa tại đây cho đúng với cửa hàng.</summary>
    public static class ThongTinCuaHang
    {
        public const string Ten = "TRÀ AN NHIÊN";
        public const string DiaChi = "123 Đường ABC, Quận 1, TP. Hồ Chí Minh";
        public const string DienThoai = "0900 000 000";
    }

    public static class FormatHelper
    {
        private static readonly CultureInfo Vn = new CultureInfo("vi-VN");

        public static string Tien(decimal soTien) => soTien.ToString("N0", Vn) + " đ";
        public static string Ngay(DateTime d) => d.ToString("dd/MM/yyyy", Vn);
        public static string NgayGio(DateTime d) => d.ToString("dd/MM/yyyy HH:mm", Vn);
    }

    public static class MatKhauHelper
    {
        /// <summary>Băm SHA-256, trả về chuỗi hex chữ hoa (khớp với dữ liệu mẫu trong script SQL).</summary>
        public static string Hash(string matKhau)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(matKhau ?? ""));
            return Convert.ToHexString(bytes);
        }
    }

    /// <summary>Các công thức tính tiền của hóa đơn.</summary>
    public static class TinhTienHelper
    {
        private static decimal LamTron(decimal x) => Math.Round(x, 0, MidpointRounding.AwayFromZero);

        /// <summary>Tính lại toàn bộ tiền của hóa đơn từ chi tiết + % giảm + % VAT.</summary>
        public static void Tinh(HoaDonDTO hd)
        {
            hd.TongTienHang = hd.ChiTiet.Sum(x => x.SoLuong * x.DonGia);
            hd.TienGiam = LamTron(hd.TongTienHang * hd.PhanTramGiam / 100m);
            decimal sauGiam = hd.TongTienHang - hd.TienGiam;
            hd.TienVAT = LamTron(sauGiam * hd.PhanTramVAT / 100m);
            hd.TongThanhToan = sauGiam + hd.TienVAT;
            hd.DiemCong = (int)(hd.TongThanhToan / DiemChoMoiDong);
        }

        /// <summary>Cứ mỗi 10.000 đ thanh toán được 1 điểm.</summary>
        public const decimal DiemChoMoiDong = 10000m;

        /// <summary>% giảm giá gợi ý theo điểm tích lũy của khách thành viên.</summary>
        public static decimal GiamGiaThanhVien(int diem)
        {
            if (diem >= 500) return 5m;
            if (diem >= 200) return 3m;
            if (diem >= 50) return 1m;
            return 0m;
        }
    }
}
