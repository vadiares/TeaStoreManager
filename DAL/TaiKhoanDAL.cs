using DTO;
using Microsoft.Data.SqlClient;
using static DAL.DbHelper;

namespace DAL
{
    public class TaiKhoanDAL
    {
        private static TaiKhoanDTO Map(SqlDataReader r) => new TaiKhoanDTO
        {
            MaTK = r.Int("MaTK"),
            TenDangNhap = r.Str("TenDangNhap"),
            MatKhau = r.Str("MatKhau"),
            HoTen = r.Str("HoTen"),
            VaiTro = r.Str("VaiTro"),
            TrangThai = r.Bool("TrangThai")
        };

        public TaiKhoanDTO DangNhap(string tenDangNhap, string matKhauHash)
        {
            return Query<TaiKhoanDTO>(
                "SELECT * FROM TaiKhoan WHERE TenDangNhap=@u AND MatKhau=@m AND TrangThai=1",
                Map, P("@u", tenDangNhap), P("@m", matKhauHash)).FirstOrDefault();
        }

        public List<TaiKhoanDTO> GetAll()
            => Query<TaiKhoanDTO>("SELECT * FROM TaiKhoan ORDER BY MaTK", Map);

        public TaiKhoanDTO GetById(int maTK)
            => Query<TaiKhoanDTO>("SELECT * FROM TaiKhoan WHERE MaTK=@id", Map, P("@id", maTK)).FirstOrDefault();

        public int Insert(TaiKhoanDTO tk)
        {
            object id = Scalar(
                @"INSERT INTO TaiKhoan(TenDangNhap, MatKhau, HoTen, VaiTro, TrangThai)
                  VALUES(@u, @m, @ten, @vt, @tt);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                P("@u", tk.TenDangNhap), P("@m", tk.MatKhau), P("@ten", tk.HoTen),
                P("@vt", tk.VaiTro), P("@tt", tk.TrangThai));
            return Convert.ToInt32(id);
        }

        public int Update(TaiKhoanDTO tk)
            => Execute("UPDATE TaiKhoan SET HoTen=@ten, VaiTro=@vt, TrangThai=@tt WHERE MaTK=@id",
                P("@ten", tk.HoTen), P("@vt", tk.VaiTro), P("@tt", tk.TrangThai), P("@id", tk.MaTK));

        public int DoiMatKhau(int maTK, string matKhauHash)
            => Execute("UPDATE TaiKhoan SET MatKhau=@m WHERE MaTK=@id", P("@m", matKhauHash), P("@id", maTK));

        public int Delete(int maTK)
            => Execute("DELETE FROM TaiKhoan WHERE MaTK=@id", P("@id", maTK));

        public int DemChuDangHoatDong()
            => Convert.ToInt32(Scalar("SELECT COUNT(*) FROM TaiKhoan WHERE VaiTro='ChuCuaHang' AND TrangThai=1"));
    }
}
