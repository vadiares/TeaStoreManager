using DTO;
using Microsoft.Data.SqlClient;
using static DAL.DbHelper;

namespace DAL
{
    public class HoaDonDAL
    {
        private static HoaDonDTO Map(SqlDataReader r) => new HoaDonDTO
        {
            MaHD = r.Int("MaHD"),
            NgayLap = r.Date("NgayLap"),
            MaKH = r.IntN("MaKH"),
            TenKH = r.Str("TenKH"),
            MaTK = r.Int("MaTK"),
            TenNV = r.Str("TenNV"),
            TongTienHang = r.Dec("TongTienHang"),
            PhanTramGiam = r.Dec("PhanTramGiam"),
            TienGiam = r.Dec("TienGiam"),
            PhanTramVAT = r.Dec("PhanTramVAT"),
            TienVAT = r.Dec("TienVAT"),
            TongThanhToan = r.Dec("TongThanhToan"),
            TienKhachDua = r.Dec("TienKhachDua"),
            DiemCong = r.Int("DiemCong"),
            GhiChu = r.Str("GhiChu"),
            TrangThai = r.Bool("TrangThai")
        };

        private static ChiTietHoaDonDTO MapCT(SqlDataReader r) => new ChiTietHoaDonDTO
        {
            MaHD = r.Int("MaHD"),
            MaBT = r.Int("MaBT"),
            TenSP = r.Str("TenSP"),
            QuyCach = r.Str("QuyCach"),
            Dang = r.Str("Dang"),
            SoLuong = r.Int("SoLuong"),
            DonGia = r.Dec("DonGia"),
            GiaVon = r.Dec("GiaVon")
        };

        private const string SelectHeader =
            @"SELECT h.*, ISNULL(k.HoTen, N'Khách lẻ') AS TenKH, t.HoTen AS TenNV
              FROM HoaDon h
              LEFT JOIN KhachHang k ON k.MaKH = h.MaKH
              JOIN TaiKhoan t ON t.MaTK = h.MaTK ";

        public List<HoaDonDTO> GetList(DateTime tuNgay, DateTime denNgay, string tuKhoa = "")
            => Query<HoaDonDTO>(
                SelectHeader +
                @"WHERE h.NgayLap >= @tu AND h.NgayLap < @den
                    AND (@kw = '' OR CAST(h.MaHD AS VARCHAR(20)) = @kw
                         OR k.HoTen LIKE N'%' + @kw + N'%' OR k.SDT LIKE '%' + @kw + '%')
                  ORDER BY h.NgayLap DESC",
                Map, P("@tu", tuNgay.Date), P("@den", denNgay.Date.AddDays(1)), P("@kw", tuKhoa ?? ""));

        public List<ChiTietHoaDonDTO> GetChiTiet(int maHD)
            => Query<ChiTietHoaDonDTO>(
                @"SELECT ct.MaHD, ct.MaBT, ct.SoLuong, ct.DonGia, ct.GiaVon, sp.TenSP, b.QuyCach, b.Dang
                  FROM ChiTietHoaDon ct
                  JOIN BienThe b ON b.MaBT = ct.MaBT
                  JOIN SanPham sp ON sp.MaSP = b.MaSP
                  WHERE ct.MaHD = @id
                  ORDER BY sp.TenSP, b.QuyCach", MapCT, P("@id", maHD));

        public HoaDonDTO GetById(int maHD)
        {
            HoaDonDTO hd = Query<HoaDonDTO>(SelectHeader + "WHERE h.MaHD = @id", Map, P("@id", maHD)).FirstOrDefault();
            if (hd != null) hd.ChiTiet = GetChiTiet(maHD);
            return hd;
        }

        /// <summary>
        /// Lưu hóa đơn + chi tiết, trừ tồn kho, cộng điểm tích lũy - tất cả trong 1 transaction.
        /// </summary>
        public int Insert(HoaDonDTO hd)
        {
            using SqlConnection conn = GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();

            int maHD = Convert.ToInt32(Cmd(conn, tx,
                @"INSERT INTO HoaDon(NgayLap, MaKH, MaTK, TongTienHang, PhanTramGiam, TienGiam,
                                     PhanTramVAT, TienVAT, TongThanhToan, TienKhachDua, DiemCong, GhiChu, TrangThai)
                  VALUES(GETDATE(), @kh, @tk, @tong, @pg, @tg, @pv, @tv, @ttt, @kd, @diem, @gc, 1);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                P("@kh", hd.MaKH), P("@tk", hd.MaTK), P("@tong", hd.TongTienHang),
                P("@pg", hd.PhanTramGiam), P("@tg", hd.TienGiam),
                P("@pv", hd.PhanTramVAT), P("@tv", hd.TienVAT),
                P("@ttt", hd.TongThanhToan), P("@kd", hd.TienKhachDua),
                P("@diem", hd.DiemCong), P("@gc", hd.GhiChu)).ExecuteScalar());

            foreach (ChiTietHoaDonDTO ct in hd.ChiTiet)
            {
                // Trừ kho, chỉ thành công nếu còn đủ hàng
                int daTru = Cmd(conn, tx,
                    "UPDATE BienThe SET TonKho = TonKho - @sl WHERE MaBT = @bt AND TonKho >= @sl AND TrangThai = 1",
                    P("@sl", ct.SoLuong), P("@bt", ct.MaBT)).ExecuteNonQuery();

                if (daTru == 0)
                {
                    string ten = Cmd(conn, tx,
                        @"SELECT sp.TenSP + N' (' + b.Dang + N' ' + b.QuyCach + N')'
                          FROM BienThe b JOIN SanPham sp ON sp.MaSP = b.MaSP WHERE b.MaBT = @bt",
                        P("@bt", ct.MaBT)).ExecuteScalar() as string;
                    throw new InvalidOperationException($"Không đủ tồn kho (hoặc đã ngừng bán): {ten}.");
                }

                decimal giaVon = Convert.ToDecimal(Cmd(conn, tx,
                    "SELECT GiaNhap FROM BienThe WHERE MaBT = @bt", P("@bt", ct.MaBT)).ExecuteScalar());

                Cmd(conn, tx,
                    @"INSERT INTO ChiTietHoaDon(MaHD, MaBT, SoLuong, DonGia, GiaVon, ThanhTien)
                      VALUES(@hd, @bt, @sl, @dg, @gv, @tt)",
                    P("@hd", maHD), P("@bt", ct.MaBT), P("@sl", ct.SoLuong),
                    P("@dg", ct.DonGia), P("@gv", giaVon), P("@tt", ct.ThanhTien)).ExecuteNonQuery();
            }

            if (hd.MaKH.HasValue && hd.DiemCong > 0)
            {
                Cmd(conn, tx, "UPDATE KhachHang SET DiemTichLuy = DiemTichLuy + @d WHERE MaKH = @kh",
                    P("@d", hd.DiemCong), P("@kh", hd.MaKH.Value)).ExecuteNonQuery();
            }

            tx.Commit();
            return maHD;
        }

        /// <summary>Hủy hóa đơn: hoàn lại tồn kho và trừ lại điểm tích lũy.</summary>
        public void Huy(int maHD)
        {
            using SqlConnection conn = GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();

            int daHuy = Cmd(conn, tx, "UPDATE HoaDon SET TrangThai = 0 WHERE MaHD = @id AND TrangThai = 1",
                P("@id", maHD)).ExecuteNonQuery();
            if (daHuy == 0) throw new InvalidOperationException("Hóa đơn không tồn tại hoặc đã được hủy trước đó.");

            Cmd(conn, tx,
                @"UPDATE b SET b.TonKho = b.TonKho + ct.SoLuong
                  FROM BienThe b JOIN ChiTietHoaDon ct ON ct.MaBT = b.MaBT
                  WHERE ct.MaHD = @id", P("@id", maHD)).ExecuteNonQuery();

            Cmd(conn, tx,
                @"UPDATE k SET k.DiemTichLuy = CASE WHEN k.DiemTichLuy >= h.DiemCong THEN k.DiemTichLuy - h.DiemCong ELSE 0 END
                  FROM KhachHang k JOIN HoaDon h ON h.MaKH = k.MaKH
                  WHERE h.MaHD = @id", P("@id", maHD)).ExecuteNonQuery();

            tx.Commit();
        }
    }
}
