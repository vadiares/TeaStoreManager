using DTO;
using Microsoft.Data.SqlClient;
using static DAL.DbHelper;

namespace DAL
{
    public class ThongKeDAL
    {
        private static DoanhThuDTO MapDT(SqlDataReader r) => new DoanhThuDTO
        {
            Ngay = r.Date("Ngay"),
            SoHoaDon = r.Int("SoHD"),
            DoanhThu = r.Dec("DoanhThu"),
            GiaVon = r.Dec("GiaVon"),
            LoiNhuan = r.Dec("LoiNhuan")
        };

        /// <summary>Doanh thu theo ngày hoặc theo tháng (chỉ tính hóa đơn chưa hủy).</summary>
        public List<DoanhThuDTO> DoanhThu(DateTime tuNgay, DateTime denNgay, bool theoThang)
        {
            // Biểu thức nhóm là hằng số trong code (không lấy từ người dùng) nên an toàn.
            string nhom = theoThang
                ? "DATEFROMPARTS(YEAR(h.NgayLap), MONTH(h.NgayLap), 1)"
                : "CAST(h.NgayLap AS DATE)";

            string sql = $@"
                SELECT {nhom} AS Ngay,
                       COUNT(*) AS SoHD,
                       SUM(h.TongThanhToan) AS DoanhThu,
                       SUM(ISNULL(v.Von, 0)) AS GiaVon,
                       SUM(h.TongThanhToan - h.TienVAT - ISNULL(v.Von, 0)) AS LoiNhuan
                FROM HoaDon h
                OUTER APPLY (SELECT SUM(ct.SoLuong * ct.GiaVon) AS Von
                             FROM ChiTietHoaDon ct WHERE ct.MaHD = h.MaHD) v
                WHERE h.TrangThai = 1 AND h.NgayLap >= @tu AND h.NgayLap < @den
                GROUP BY {nhom}
                ORDER BY {nhom}";

            List<DoanhThuDTO> ds = Query<DoanhThuDTO>(sql, MapDT,
                P("@tu", tuNgay.Date), P("@den", denNgay.Date.AddDays(1)));

            foreach (DoanhThuDTO x in ds)
                x.Nhan = theoThang ? x.Ngay.ToString("MM/yyyy") : x.Ngay.ToString("dd/MM/yyyy");
            return ds;
        }

        public List<TopSanPhamDTO> TopSanPham(DateTime tuNgay, DateTime denNgay, int top)
            => Query<TopSanPhamDTO>(
                @"SELECT TOP (@top) sp.TenSP, SUM(ct.SoLuong) AS SoLuongBan, SUM(ct.ThanhTien) AS DoanhThu
                  FROM ChiTietHoaDon ct
                  JOIN HoaDon h ON h.MaHD = ct.MaHD
                  JOIN BienThe b ON b.MaBT = ct.MaBT
                  JOIN SanPham sp ON sp.MaSP = b.MaSP
                  WHERE h.TrangThai = 1 AND h.NgayLap >= @tu AND h.NgayLap < @den
                  GROUP BY sp.MaSP, sp.TenSP
                  ORDER BY SUM(ct.SoLuong) DESC, SUM(ct.ThanhTien) DESC",
                r => new TopSanPhamDTO
                {
                    TenSP = r.Str("TenSP"),
                    SoLuongBan = r.Int("SoLuongBan"),
                    DoanhThu = r.Dec("DoanhThu")
                },
                P("@top", top), P("@tu", tuNgay.Date), P("@den", denNgay.Date.AddDays(1)));

        public TongQuanDTO TongQuan()
        {
            DateTime homNay = DateTime.Today;
            DateTime dauThang = new DateTime(homNay.Year, homNay.Month, 1);

            return new TongQuanDTO
            {
                DoanhThuHomNay = Convert.ToDecimal(Scalar(
                    "SELECT ISNULL(SUM(TongThanhToan), 0) FROM HoaDon WHERE TrangThai = 1 AND NgayLap >= @a AND NgayLap < @b",
                    P("@a", homNay), P("@b", homNay.AddDays(1)))),
                SoHoaDonHomNay = Convert.ToInt32(Scalar(
                    "SELECT COUNT(*) FROM HoaDon WHERE TrangThai = 1 AND NgayLap >= @a AND NgayLap < @b",
                    P("@a", homNay), P("@b", homNay.AddDays(1)))),
                DoanhThuThang = Convert.ToDecimal(Scalar(
                    "SELECT ISNULL(SUM(TongThanhToan), 0) FROM HoaDon WHERE TrangThai = 1 AND NgayLap >= @a AND NgayLap < @b",
                    P("@a", dauThang), P("@b", dauThang.AddMonths(1)))),
                SoBienTheSapHet = Convert.ToInt32(Scalar(
                    @"SELECT COUNT(*) FROM BienThe b JOIN SanPham sp ON sp.MaSP = b.MaSP
                      WHERE sp.TrangThai = 1 AND b.TrangThai = 1 AND b.TonKho <= 5")),
                TongKhachHang = Convert.ToInt32(Scalar("SELECT COUNT(*) FROM KhachHang"))
            };
        }
    }
}
