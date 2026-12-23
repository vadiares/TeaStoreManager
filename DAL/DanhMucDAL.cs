using DTO;
using Microsoft.Data.SqlClient;
using static DAL.DbHelper;

namespace DAL
{
    public class LoaiSanPhamDAL
    {
        private static LoaiSanPhamDTO Map(SqlDataReader r) => new LoaiSanPhamDTO
        {
            MaLoai = r.Int("MaLoai"),
            TenLoai = r.Str("TenLoai")
        };

        public List<LoaiSanPhamDTO> GetAll()
            => Query<LoaiSanPhamDTO>("SELECT * FROM LoaiSanPham ORDER BY TenLoai", Map);

        public int Insert(LoaiSanPhamDTO x)
            => Convert.ToInt32(Scalar("INSERT INTO LoaiSanPham(TenLoai) VALUES(@t); SELECT CAST(SCOPE_IDENTITY() AS INT);", P("@t", x.TenLoai)));

        public int Update(LoaiSanPhamDTO x)
            => Execute("UPDATE LoaiSanPham SET TenLoai=@t WHERE MaLoai=@id", P("@t", x.TenLoai), P("@id", x.MaLoai));

        public int Delete(int maLoai)
            => Execute("DELETE FROM LoaiSanPham WHERE MaLoai=@id", P("@id", maLoai));
    }

    public class NhaCungCapDAL
    {
        private static NhaCungCapDTO Map(SqlDataReader r) => new NhaCungCapDTO
        {
            MaNCC = r.Int("MaNCC"),
            TenNCC = r.Str("TenNCC"),
            SDT = r.Str("SDT"),
            DiaChi = r.Str("DiaChi")
        };

        public List<NhaCungCapDTO> GetAll(string tuKhoa = "")
            => Query<NhaCungCapDTO>(
                @"SELECT * FROM NhaCungCap
                  WHERE @kw = '' OR TenNCC LIKE N'%' + @kw + N'%' OR SDT LIKE '%' + @kw + '%'
                  ORDER BY TenNCC", Map, P("@kw", tuKhoa ?? ""));

        public int Insert(NhaCungCapDTO x)
            => Convert.ToInt32(Scalar(
                "INSERT INTO NhaCungCap(TenNCC, SDT, DiaChi) VALUES(@t, @s, @d); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                P("@t", x.TenNCC), P("@s", x.SDT), P("@d", x.DiaChi)));

        public int Update(NhaCungCapDTO x)
            => Execute("UPDATE NhaCungCap SET TenNCC=@t, SDT=@s, DiaChi=@d WHERE MaNCC=@id",
                P("@t", x.TenNCC), P("@s", x.SDT), P("@d", x.DiaChi), P("@id", x.MaNCC));

        public int Delete(int maNCC)
            => Execute("DELETE FROM NhaCungCap WHERE MaNCC=@id", P("@id", maNCC));
    }

    public class KhachHangDAL
    {
        private static KhachHangDTO Map(SqlDataReader r) => new KhachHangDTO
        {
            MaKH = r.Int("MaKH"),
            HoTen = r.Str("HoTen"),
            SDT = r.Str("SDT"),
            DiaChi = r.Str("DiaChi"),
            DiemTichLuy = r.Int("DiemTichLuy")
        };

        public List<KhachHangDTO> GetAll(string tuKhoa = "")
            => Query<KhachHangDTO>(
                @"SELECT * FROM KhachHang
                  WHERE @kw = '' OR HoTen LIKE N'%' + @kw + N'%' OR SDT LIKE '%' + @kw + '%'
                  ORDER BY HoTen", Map, P("@kw", tuKhoa ?? ""));

        public KhachHangDTO GetBySdt(string sdt)
            => Query<KhachHangDTO>("SELECT * FROM KhachHang WHERE SDT=@s", Map, P("@s", sdt)).FirstOrDefault();

        public int Insert(KhachHangDTO x)
            => Convert.ToInt32(Scalar(
                "INSERT INTO KhachHang(HoTen, SDT, DiaChi, DiemTichLuy) VALUES(@t, @s, @d, 0); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                P("@t", x.HoTen), P("@s", x.SDT), P("@d", x.DiaChi)));

        public int Update(KhachHangDTO x)
            => Execute("UPDATE KhachHang SET HoTen=@t, SDT=@s, DiaChi=@d WHERE MaKH=@id",
                P("@t", x.HoTen), P("@s", x.SDT), P("@d", x.DiaChi), P("@id", x.MaKH));

        public int Delete(int maKH)
            => Execute("DELETE FROM KhachHang WHERE MaKH=@id", P("@id", maKH));
    }
}
