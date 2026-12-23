using DTO;
using Microsoft.Data.SqlClient;
using static DAL.DbHelper;

namespace DAL
{
    public class PhieuNhapDAL
    {
        private static PhieuNhapDTO Map(SqlDataReader r) => new PhieuNhapDTO
        {
            MaPN = r.Int("MaPN"),
            NgayNhap = r.Date("NgayNhap"),
            MaNCC = r.Int("MaNCC"),
            TenNCC = r.Str("TenNCC"),
            MaTK = r.Int("MaTK"),
            TenNV = r.Str("TenNV"),
            TongTien = r.Dec("TongTien"),
            GhiChu = r.Str("GhiChu")
        };

        private static ChiTietPhieuNhapDTO MapCT(SqlDataReader r) => new ChiTietPhieuNhapDTO
        {
            MaPN = r.Int("MaPN"),
            MaBT = r.Int("MaBT"),
            TenSP = r.Str("TenSP"),
            QuyCach = r.Str("QuyCach"),
            Dang = r.Str("Dang"),
            SoLuong = r.Int("SoLuong"),
            DonGiaNhap = r.Dec("DonGiaNhap")
        };

        public List<PhieuNhapDTO> GetList(DateTime tuNgay, DateTime denNgay)
            => Query<PhieuNhapDTO>(
                @"SELECT p.*, n.TenNCC, t.HoTen AS TenNV
                  FROM PhieuNhap p
                  JOIN NhaCungCap n ON n.MaNCC = p.MaNCC
                  JOIN TaiKhoan t ON t.MaTK = p.MaTK
                  WHERE p.NgayNhap >= @tu AND p.NgayNhap < @den
                  ORDER BY p.NgayNhap DESC",
                Map, P("@tu", tuNgay.Date), P("@den", denNgay.Date.AddDays(1)));

        public List<ChiTietPhieuNhapDTO> GetChiTiet(int maPN)
            => Query<ChiTietPhieuNhapDTO>(
                @"SELECT ct.MaPN, ct.MaBT, ct.SoLuong, ct.DonGiaNhap, sp.TenSP, b.QuyCach, b.Dang
                  FROM ChiTietPhieuNhap ct
                  JOIN BienThe b ON b.MaBT = ct.MaBT
                  JOIN SanPham sp ON sp.MaSP = b.MaSP
                  WHERE ct.MaPN = @id
                  ORDER BY sp.TenSP, b.QuyCach", MapCT, P("@id", maPN));

        /// <summary>Lưu phiếu nhập, cộng tồn kho và cập nhật giá nhập mới - trong 1 transaction.</summary>
        public int Insert(PhieuNhapDTO pn)
        {
            using SqlConnection conn = GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();

            int maPN = Convert.ToInt32(Cmd(conn, tx,
                @"INSERT INTO PhieuNhap(NgayNhap, MaNCC, MaTK, TongTien, GhiChu)
                  VALUES(GETDATE(), @ncc, @tk, @tong, @gc);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                P("@ncc", pn.MaNCC), P("@tk", pn.MaTK), P("@tong", pn.TongTien), P("@gc", pn.GhiChu)).ExecuteScalar());

            foreach (ChiTietPhieuNhapDTO ct in pn.ChiTiet)
            {
                Cmd(conn, tx,
                    @"INSERT INTO ChiTietPhieuNhap(MaPN, MaBT, SoLuong, DonGiaNhap, ThanhTien)
                      VALUES(@pn, @bt, @sl, @gia, @tt)",
                    P("@pn", maPN), P("@bt", ct.MaBT), P("@sl", ct.SoLuong),
                    P("@gia", ct.DonGiaNhap), P("@tt", ct.ThanhTien)).ExecuteNonQuery();

                Cmd(conn, tx,
                    "UPDATE BienThe SET TonKho = TonKho + @sl, GiaNhap = @gia WHERE MaBT = @bt",
                    P("@sl", ct.SoLuong), P("@gia", ct.DonGiaNhap), P("@bt", ct.MaBT)).ExecuteNonQuery();
            }

            tx.Commit();
            return maPN;
        }
    }
}
