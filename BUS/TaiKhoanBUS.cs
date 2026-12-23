using DAL;
using DTO;

namespace BUS
{
    public class TaiKhoanBUS
    {
        private readonly TaiKhoanDAL _dal = new TaiKhoanDAL();

        public TaiKhoanDTO DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrEmpty(matKhau))
                throw new BusinessException("Vui lòng nhập tên đăng nhập và mật khẩu.");

            TaiKhoanDTO tk = _dal.DangNhap(tenDangNhap.Trim(), MatKhauHelper.Hash(matKhau));
            if (tk == null)
                throw new BusinessException("Sai tên đăng nhập / mật khẩu, hoặc tài khoản đã bị khóa.");

            PhienDangNhap.HienTai = tk;
            return tk;
        }

        public List<TaiKhoanDTO> GetAll() => _dal.GetAll();

        private static void KiemTra(TaiKhoanDTO tk)
        {
            if (string.IsNullOrWhiteSpace(tk.HoTen)) throw new BusinessException("Họ tên không được để trống.");
            if (tk.VaiTro != VaiTro.ChuCuaHang && tk.VaiTro != VaiTro.QuanLy && tk.VaiTro != VaiTro.NhanVien)
                throw new BusinessException("Vai trò không hợp lệ.");
        }

        private static void KiemTraMatKhau(string mk)
        {
            if (string.IsNullOrEmpty(mk) || mk.Length < 6)
                throw new BusinessException("Mật khẩu phải có ít nhất 6 ký tự.");
        }

        /// <summary>
        /// Luật quản lý tài khoản: chủ cửa hàng quản lý mọi cấp; quản lý chỉ thêm / sửa / xóa /
        /// đặt lại mật khẩu cho tài khoản NHÂN VIÊN (không đụng tới chủ hay quản lý khác); nhân viên không có quyền.
        /// </summary>
        public static bool DuocQuanLy(string vaiTroDich)
            => PhienDangNhap.LaChu || (PhienDangNhap.LaQuanLy && vaiTroDich == VaiTro.NhanVien);

        private static void YeuCauQuanLy(string vaiTroDich, string hanhDong)
        {
            if (!PhienDangNhap.LaQuanTri)
                throw new BusinessException("Bạn không có quyền quản lý tài khoản.");
            if (!DuocQuanLy(vaiTroDich))
                throw new BusinessException($"Quản lý chỉ được {hanhDong} tài khoản nhân viên.");
        }

        public void Them(TaiKhoanDTO tk, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tk.TenDangNhap) || tk.TenDangNhap.Trim().Length < 3)
                throw new BusinessException("Tên đăng nhập phải có ít nhất 3 ký tự.");
            if (tk.TenDangNhap.Any(char.IsWhiteSpace))
                throw new BusinessException("Tên đăng nhập không được chứa khoảng trắng.");
            KiemTra(tk);
            YeuCauQuanLy(tk.VaiTro, "thêm");
            KiemTraMatKhau(matKhau);

            tk.TenDangNhap = tk.TenDangNhap.Trim();
            tk.HoTen = tk.HoTen.Trim();
            tk.MatKhau = MatKhauHelper.Hash(matKhau);
            _dal.Insert(tk);
        }

        public void Sua(TaiKhoanDTO tk)
        {
            KiemTra(tk);
            TaiKhoanDTO cu = _dal.GetById(tk.MaTK);
            if (cu == null) throw new BusinessException("Tài khoản không tồn tại.");
            YeuCauQuanLy(cu.VaiTro, "sửa");   // đang là cấp nào thì phải có quyền với cấp đó
            YeuCauQuanLy(tk.VaiTro, "sửa");   // và cả cấp mới được đổi sang

            // Không cho khóa / hạ quyền chủ cửa hàng cuối cùng
            bool seMatChu = cu.VaiTro == VaiTro.ChuCuaHang && cu.TrangThai &&
                            (tk.VaiTro != VaiTro.ChuCuaHang || !tk.TrangThai);
            if (seMatChu && _dal.DemChuDangHoatDong() <= 1)
                throw new BusinessException("Phải còn ít nhất một tài khoản chủ cửa hàng đang hoạt động.");

            tk.HoTen = tk.HoTen.Trim();
            _dal.Update(tk);
        }

        public void DatLaiMatKhau(int maTK, string matKhauMoi)
        {
            TaiKhoanDTO dich = _dal.GetById(maTK);
            if (dich == null) throw new BusinessException("Tài khoản không tồn tại.");
            YeuCauQuanLy(dich.VaiTro, "đặt lại mật khẩu cho");
            KiemTraMatKhau(matKhauMoi);
            _dal.DoiMatKhau(maTK, MatKhauHelper.Hash(matKhauMoi));
        }

        /// <summary>Tự đổi mật khẩu của chính mình: chủ và quản lý được; nhân viên thì không.</summary>
        public void DoiMatKhau(int maTK, string matKhauCu, string matKhauMoi)
        {
            if (!PhienDangNhap.LaQuanTri)
                throw new BusinessException("Nhân viên không có quyền đổi mật khẩu. Hãy nhờ chủ cửa hàng hoặc quản lý đặt lại giúp bạn.");
            if (PhienDangNhap.HienTai.MaTK != maTK)
                throw new BusinessException("Chỉ được đổi mật khẩu của chính mình. Muốn đổi của người khác hãy dùng \"Đặt lại mật khẩu\".");
            TaiKhoanDTO tk = _dal.GetById(maTK);
            if (tk == null) throw new BusinessException("Tài khoản không tồn tại.");
            if (tk.MatKhau != MatKhauHelper.Hash(matKhauCu))
                throw new BusinessException("Mật khẩu hiện tại không đúng.");
            KiemTraMatKhau(matKhauMoi);
            _dal.DoiMatKhau(maTK, MatKhauHelper.Hash(matKhauMoi));
        }

        public void Xoa(int maTK)
        {
            if (PhienDangNhap.HienTai != null && PhienDangNhap.HienTai.MaTK == maTK)
                throw new BusinessException("Không thể xóa tài khoản đang đăng nhập.");

            TaiKhoanDTO cu = _dal.GetById(maTK);
            if (cu == null) throw new BusinessException("Tài khoản không tồn tại.");
            YeuCauQuanLy(cu.VaiTro, "xóa");

            if (cu.VaiTro == VaiTro.ChuCuaHang && cu.TrangThai && _dal.DemChuDangHoatDong() <= 1)
                throw new BusinessException("Phải còn ít nhất một tài khoản chủ cửa hàng đang hoạt động.");

            try
            {
                _dal.Delete(maTK);
            }
            catch (InvalidOperationException)
            {
                throw new BusinessException("Tài khoản này đã lập hóa đơn / phiếu nhập nên không thể xóa. Hãy khóa tài khoản thay vì xóa.");
            }
        }
    }
}
