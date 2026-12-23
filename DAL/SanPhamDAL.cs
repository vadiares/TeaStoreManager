using DTO;
using Microsoft.Data.SqlClient;
using static DAL.DbHelper;

namespace DAL
{
    public class SanPhamDAL
    {
        private static SanPhamDTO Map(SqlDataReader r) => new SanPhamDTO
        {
            MaSP = r.Int("MaSP"),
            TenSP = r.Str("TenSP"),
            MaLoai = r.Int("MaLoai"),
            TenLoai = r.Str("TenLoai"),
            XuatXu = r.Str("XuatXu"),
            MoTa = r.Str("MoTa"),
            HinhAnh = r.Str("HinhAnh"),
            TrangThai = r.Bool("TrangThai"),
            TongTon = r.Int("TongTon")
        };

        public List<SanPhamDTO> GetAll(string tuKhoa = "", int? maLoai = null)
            => Query<SanPhamDTO>(
                @"SELECT sp.*, l.TenLoai,
                         ISNULL((SELECT SUM(b.TonKho) FROM BienThe b WHERE b.MaSP = sp.MaSP), 0) AS TongTon
                  FROM SanPham sp
                  JOIN LoaiSanPham l ON l.MaLoai = sp.MaLoai
                  WHERE (@kw = '' OR sp.TenSP LIKE N'%' + @kw + N'%' OR sp.XuatXu LIKE N'%' + @kw + N'%')
                    AND (@loai IS NULL OR sp.MaLoai = @loai)
                  ORDER BY sp.MaSP DESC",
                Map, P("@kw", tuKhoa ?? ""), P("@loai", maLoai));

        public int Insert(SanPhamDTO x)
            => Convert.ToInt32(Scalar(
                @"INSERT INTO SanPham(TenSP, MaLoai, XuatXu, MoTa, HinhAnh, TrangThai)
                  VALUES(@ten, @loai, @th, @mt, @img, @tt);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                P("@ten", x.TenSP), P("@loai", x.MaLoai), P("@th", x.XuatXu),
                P("@mt", x.MoTa), P("@img", x.HinhAnh), P("@tt", x.TrangThai)));

        public int Update(SanPhamDTO x)
            => Execute(
                @"UPDATE SanPham
                  SET TenSP=@ten, MaLoai=@loai, XuatXu=@th, MoTa=@mt, HinhAnh=@img, TrangThai=@tt
                  WHERE MaSP=@id",
                P("@ten", x.TenSP), P("@loai", x.MaLoai), P("@th", x.XuatXu),
                P("@mt", x.MoTa), P("@img", x.HinhAnh), P("@tt", x.TrangThai), P("@id", x.MaSP));

        /// <summary>Xóa sản phẩm (kèm biến thể). Lỗi nếu đã có trong hóa đơn / phiếu nhập.</summary>
        public int Delete(int maSP)
            => Execute("DELETE FROM SanPham WHERE MaSP=@id", P("@id", maSP));
    }

    public class BienTheDAL
    {
        private static BienTheDTO Map(SqlDataReader r) => new BienTheDTO
        {
            MaBT = r.Int("MaBT"),
            MaSP = r.Int("MaSP"),
            TenSP = r.Str("TenSP"),
            HinhAnh = r.Str("HinhAnh"),
            QuyCach = r.Str("QuyCach"),
            Dang = r.Str("Dang"),
            GiaNhap = r.Dec("GiaNhap"),
            GiaBan = r.Dec("GiaBan"),
            TonKho = r.Int("TonKho"),
            TrangThai = r.Bool("TrangThai")
        };

        private const string SelectCoBan =
            @"SELECT b.MaBT, b.MaSP, sp.TenSP, sp.HinhAnh, b.QuyCach, b.Dang, b.GiaNhap, b.GiaBan, b.TonKho, b.TrangThai
              FROM BienThe b JOIN SanPham sp ON sp.MaSP = b.MaSP ";

        public List<BienTheDTO> GetByMaSP(int maSP)
            => Query<BienTheDTO>(SelectCoBan + "WHERE b.MaSP=@id ORDER BY b.QuyCach, b.Dang", Map, P("@id", maSP));

        /// <summary>Tìm biến thể để bán / nhập hàng. Chỉ lấy sản phẩm + biến thể đang kinh doanh.</summary>
        public List<BienTheDTO> TimKiem(string tuKhoa, bool chiConHang)
            => Query<BienTheDTO>(
                SelectCoBan +
                @"WHERE sp.TrangThai = 1 AND b.TrangThai = 1
                    AND (@kw = '' OR sp.TenSP LIKE N'%' + @kw + N'%' OR b.Dang LIKE N'%' + @kw + N'%' OR b.QuyCach LIKE N'%' + @kw + N'%')
                    AND (@con = 0 OR b.TonKho > 0)
                  ORDER BY sp.TenSP, b.QuyCach, b.Dang",
                Map, P("@kw", tuKhoa ?? ""), P("@con", chiConHang ? 1 : 0));

        public List<BienTheDTO> GetTonThap(int nguong)
            => Query<BienTheDTO>(
                SelectCoBan + "WHERE sp.TrangThai = 1 AND b.TrangThai = 1 AND b.TonKho <= @n ORDER BY b.TonKho, sp.TenSP",
                Map, P("@n", nguong));

        public List<BienTheDTO> GetTatCa()
            => Query<BienTheDTO>(SelectCoBan + "ORDER BY sp.TenSP, b.QuyCach, b.Dang", Map);

        public int Insert(BienTheDTO x)
            => Convert.ToInt32(Scalar(
                @"INSERT INTO BienThe(MaSP, QuyCach, Dang, GiaNhap, GiaBan, TonKho, TrangThai)
                  VALUES(@sp, @qc, @dang, @gn, @gb, @ton, @tt);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                P("@sp", x.MaSP), P("@qc", x.QuyCach), P("@dang", x.Dang),
                P("@gn", x.GiaNhap), P("@gb", x.GiaBan), P("@ton", x.TonKho), P("@tt", x.TrangThai)));

        /// <summary>Không sửa tồn kho ở đây - tồn kho thay đổi qua nhập hàng / bán hàng.</summary>
        public int Update(BienTheDTO x)
            => Execute(
                @"UPDATE BienThe SET QuyCach=@qc, Dang=@dang, GiaNhap=@gn, GiaBan=@gb, TrangThai=@tt WHERE MaBT=@id",
                P("@qc", x.QuyCach), P("@dang", x.Dang), P("@gn", x.GiaNhap), P("@gb", x.GiaBan),
                P("@tt", x.TrangThai), P("@id", x.MaBT));

        public int Delete(int maBT)
            => Execute("DELETE FROM BienThe WHERE MaBT=@id", P("@id", maBT));
    }
}
