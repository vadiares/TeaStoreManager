using BUS;
using DTO;

namespace GUI.Controls
{
    /// <summary>Quản lý loại sản phẩm và nhà cung cấp (2 tab). Giao diện nằm ở UcDanhMuc.Designer.cs.</summary>
    public partial class UcDanhMuc : UserControl
    {
        private readonly LoaiSanPhamBUS _loaiBus = new LoaiSanPhamBUS();
        private readonly NhaCungCapBUS _nccBus = new NhaCungCapBUS();
        private LoaiSanPhamDTO _loai;
        private NhaCungCapDTO _ncc;

        public UcDanhMuc()
        {
            InitializeComponent();
            NapLoai();
            NapNcc();
        }

        // ------------------------------------------------------------ loại sản phẩm
        private void dgvLoai_SelectionChanged(object sender, EventArgs e)
        {
            _loai = dgvLoai.Chon<LoaiSanPhamDTO>();
            if (_loai != null) txtLoai.Text = _loai.TenLoai;
        }

        private void btnLoaiThem_Click(object sender, EventArgs e)
            => ThaoTac(() => _loaiBus.Them(new LoaiSanPhamDTO { TenLoai = txtLoai.Text }), NapLoai);

        private void btnLoaiSua_Click(object sender, EventArgs e)
        {
            if (_loai == null) { UI.CanhBao("Hãy chọn một loại để sửa."); return; }
            ThaoTac(() => _loaiBus.Sua(new LoaiSanPhamDTO { MaLoai = _loai.MaLoai, TenLoai = txtLoai.Text }), NapLoai);
        }

        private void btnLoaiXoa_Click(object sender, EventArgs e)
        {
            if (_loai == null) { UI.CanhBao("Hãy chọn một loại để xóa."); return; }
            if (UI.XacNhan($"Xóa loại \"{_loai.TenLoai}\"?")) ThaoTac(() => _loaiBus.Xoa(_loai.MaLoai), NapLoai);
        }

        // ------------------------------------------------------------ nhà cung cấp
        private void dgvNcc_SelectionChanged(object sender, EventArgs e)
        {
            _ncc = dgvNcc.Chon<NhaCungCapDTO>();
            if (_ncc == null) return;
            txtTenNcc.Text = _ncc.TenNCC;
            txtSdtNcc.Text = _ncc.SDT;
            txtDiaChiNcc.Text = _ncc.DiaChi;
        }

        private NhaCungCapDTO DocNcc(int ma) => new NhaCungCapDTO { MaNCC = ma, TenNCC = txtTenNcc.Text, SDT = txtSdtNcc.Text, DiaChi = txtDiaChiNcc.Text };

        private void btnNccThem_Click(object sender, EventArgs e)
            => ThaoTac(() => _nccBus.Them(DocNcc(0)), NapNcc);

        private void btnNccSua_Click(object sender, EventArgs e)
        {
            if (_ncc == null) { UI.CanhBao("Hãy chọn một nhà cung cấp để sửa."); return; }
            ThaoTac(() => _nccBus.Sua(DocNcc(_ncc.MaNCC)), NapNcc);
        }

        private void btnNccXoa_Click(object sender, EventArgs e)
        {
            if (_ncc == null) { UI.CanhBao("Hãy chọn một nhà cung cấp để xóa."); return; }
            if (UI.XacNhan($"Xóa nhà cung cấp \"{_ncc.TenNCC}\"?")) ThaoTac(() => _nccBus.Xoa(_ncc.MaNCC), NapNcc);
        }

        // ------------------------------------------------------------ nạp dữ liệu
        private void NapLoai()
        {
            try { dgvLoai.GanDuLieu(_loaiBus.GetAll()); _loai = null; txtLoai.Clear(); }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void NapNcc()
        {
            try
            {
                dgvNcc.GanDuLieu(_nccBus.GetAll());
                _ncc = null;
                txtTenNcc.Clear(); txtSdtNcc.Clear(); txtDiaChiNcc.Clear();
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private static void ThaoTac(Action lam, Action napLai)
        {
            try { lam(); napLai(); }
            catch (Exception ex) { UI.Loi(ex); }
        }
    }
}
