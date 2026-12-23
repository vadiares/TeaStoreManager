using System.Text.RegularExpressions;
using DAL;
using DTO;

namespace BUS
{
    internal static class KiemTraHelper
    {
        /// <summary>SĐT Việt Nam: 10 số, bắt đầu bằng 0.</summary>
        public static bool SdtHopLe(string sdt) => !string.IsNullOrWhiteSpace(sdt) && Regex.IsMatch(sdt.Trim(), @"^0\d{9}$");
    }

    public class LoaiSanPhamBUS
    {
        private readonly LoaiSanPhamDAL _dal = new LoaiSanPhamDAL();

        public List<LoaiSanPhamDTO> GetAll() => _dal.GetAll();

        public void Them(LoaiSanPhamDTO x)
        {
            if (string.IsNullOrWhiteSpace(x.TenLoai)) throw new BusinessException("Tên loại không được để trống.");
            x.TenLoai = x.TenLoai.Trim();
            _dal.Insert(x);
        }

        public void Sua(LoaiSanPhamDTO x)
        {
            if (string.IsNullOrWhiteSpace(x.TenLoai)) throw new BusinessException("Tên loại không được để trống.");
            x.TenLoai = x.TenLoai.Trim();
            _dal.Update(x);
        }

        public void Xoa(int maLoai)
        {
            try { _dal.Delete(maLoai); }
            catch (InvalidOperationException)
            {
                throw new BusinessException("Loại này đang có sản phẩm nên không thể xóa.");
            }
        }
    }

    public class NhaCungCapBUS
    {
        private readonly NhaCungCapDAL _dal = new NhaCungCapDAL();

        public List<NhaCungCapDTO> GetAll(string tuKhoa = "") => _dal.GetAll(tuKhoa);

        private static void KiemTra(NhaCungCapDTO x)
        {
            if (string.IsNullOrWhiteSpace(x.TenNCC)) throw new BusinessException("Tên nhà cung cấp không được để trống.");
            if (!string.IsNullOrWhiteSpace(x.SDT) && !KiemTraHelper.SdtHopLe(x.SDT))
                throw new BusinessException("Số điện thoại không hợp lệ (10 số, bắt đầu bằng 0).");
            x.TenNCC = x.TenNCC.Trim();
            x.SDT = string.IsNullOrWhiteSpace(x.SDT) ? null : x.SDT.Trim();
            x.DiaChi = string.IsNullOrWhiteSpace(x.DiaChi) ? null : x.DiaChi.Trim();
        }

        public void Them(NhaCungCapDTO x) { KiemTra(x); _dal.Insert(x); }
        public void Sua(NhaCungCapDTO x) { KiemTra(x); _dal.Update(x); }

        public void Xoa(int maNCC)
        {
            try { _dal.Delete(maNCC); }
            catch (InvalidOperationException)
            {
                throw new BusinessException("Nhà cung cấp này đã có phiếu nhập nên không thể xóa.");
            }
        }
    }

    public class KhachHangBUS
    {
        private readonly KhachHangDAL _dal = new KhachHangDAL();

        public List<KhachHangDTO> GetAll(string tuKhoa = "") => _dal.GetAll(tuKhoa);

        public KhachHangDTO GetBySdt(string sdt) => string.IsNullOrWhiteSpace(sdt) ? null : _dal.GetBySdt(sdt.Trim());

        private static void KiemTra(KhachHangDTO x)
        {
            if (string.IsNullOrWhiteSpace(x.HoTen)) throw new BusinessException("Họ tên khách hàng không được để trống.");
            if (!KiemTraHelper.SdtHopLe(x.SDT))
                throw new BusinessException("Số điện thoại không hợp lệ (10 số, bắt đầu bằng 0).");
            x.HoTen = x.HoTen.Trim();
            x.SDT = x.SDT.Trim();
            x.DiaChi = string.IsNullOrWhiteSpace(x.DiaChi) ? null : x.DiaChi.Trim();
        }

        public int Them(KhachHangDTO x) { KiemTra(x); return _dal.Insert(x); }
        public void Sua(KhachHangDTO x) { KiemTra(x); _dal.Update(x); }

        public void Xoa(int maKH)
        {
            try { _dal.Delete(maKH); }
            catch (InvalidOperationException)
            {
                throw new BusinessException("Khách hàng này đã có hóa đơn nên không thể xóa.");
            }
        }
    }
}
