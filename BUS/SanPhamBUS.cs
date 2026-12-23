using DAL;
using DTO;

namespace BUS
{
    public class SanPhamBUS
    {
        private readonly SanPhamDAL _dal = new SanPhamDAL();

        public List<SanPhamDTO> GetAll(string tuKhoa = "", int? maLoai = null) => _dal.GetAll(tuKhoa, maLoai);

        private static void KiemTra(SanPhamDTO x)
        {
            if (string.IsNullOrWhiteSpace(x.TenSP)) throw new BusinessException("Tên sản phẩm không được để trống.");
            if (x.MaLoai <= 0) throw new BusinessException("Vui lòng chọn loại sản phẩm.");
            x.TenSP = x.TenSP.Trim();
            x.XuatXu = string.IsNullOrWhiteSpace(x.XuatXu) ? null : x.XuatXu.Trim();
            x.MoTa = string.IsNullOrWhiteSpace(x.MoTa) ? null : x.MoTa.Trim();
            x.HinhAnh = string.IsNullOrWhiteSpace(x.HinhAnh) ? null : x.HinhAnh.Trim();
        }

        public int Them(SanPhamDTO x) { KiemTra(x); return _dal.Insert(x); }
        public void Sua(SanPhamDTO x) { KiemTra(x); _dal.Update(x); }

        public void Xoa(int maSP)
        {
            try { _dal.Delete(maSP); }
            catch (InvalidOperationException)
            {
                throw new BusinessException("Sản phẩm này đã có trong hóa đơn / phiếu nhập nên không thể xóa. Hãy chuyển sang trạng thái \"Ngừng bán\".");
            }
        }
    }

    public class BienTheBUS
    {
        private readonly BienTheDAL _dal = new BienTheDAL();

        public List<BienTheDTO> GetByMaSP(int maSP) => _dal.GetByMaSP(maSP);
        public List<BienTheDTO> TimKiem(string tuKhoa, bool chiConHang) => _dal.TimKiem(tuKhoa, chiConHang);
        public List<BienTheDTO> GetTonThap(int nguong) => _dal.GetTonThap(nguong);
        public List<BienTheDTO> GetTatCa() => _dal.GetTatCa();

        private static void KiemTra(BienTheDTO x)
        {
            if (x.MaSP <= 0) throw new BusinessException("Chưa chọn sản phẩm.");
            if (string.IsNullOrWhiteSpace(x.QuyCach)) throw new BusinessException("Quy cách không được để trống (vd: 100g, Hộp 25 gói).");
            if (string.IsNullOrWhiteSpace(x.Dang)) throw new BusinessException("Dạng trà không được để trống (vd: Lá rời, Túi lọc).");
            if (x.GiaBan <= 0) throw new BusinessException("Giá bán phải lớn hơn 0.");
            if (x.GiaNhap < 0) throw new BusinessException("Giá nhập không hợp lệ.");
            if (x.GiaBan < x.GiaNhap) throw new BusinessException("Giá bán đang thấp hơn giá nhập, vui lòng kiểm tra lại.");
            if (x.TonKho < 0) throw new BusinessException("Tồn kho không được âm.");
            x.QuyCach = x.QuyCach.Trim();
            x.Dang = x.Dang.Trim();
        }

        public int Them(BienTheDTO x) { KiemTra(x); return _dal.Insert(x); }
        public void Sua(BienTheDTO x) { KiemTra(x); _dal.Update(x); }

        public void Xoa(int maBT)
        {
            try { _dal.Delete(maBT); }
            catch (InvalidOperationException)
            {
                throw new BusinessException("Biến thể này đã có trong hóa đơn / phiếu nhập nên không thể xóa. Hãy chuyển sang \"Ngừng bán\".");
            }
        }
    }
}
