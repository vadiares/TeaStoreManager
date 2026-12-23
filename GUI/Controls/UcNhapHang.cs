using System.ComponentModel;
using BUS;
using DTO;

namespace GUI.Controls
{
    /// <summary>Lập phiếu nhập hàng (cộng tồn kho, cập nhật giá nhập) và xem lịch sử nhập.</summary>
    public partial class UcNhapHang : UserControl
    {
        private readonly BienTheBUS _btBus = new BienTheBUS();
        private readonly NhaCungCapBUS _nccBus = new NhaCungCapBUS();
        private readonly PhieuNhapBUS _pnBus = new PhieuNhapBUS();
        private readonly BindingList<ChiTietPhieuNhapDTO> _phieu = new BindingList<ChiTietPhieuNhapDTO>();

        public UcNhapHang()
        {
            InitializeComponent();
            dtTu.Value = DateTime.Today.AddDays(-30);
            dtDen.Value = DateTime.Today;
            dgvPhieu.DataSource = _phieu;
            dgvPhieu.ClearSelection();
            NapNcc();
            NapSanPham();
            NapLichSu();
        }

        // ------------------------------------------------------------ sự kiện giao diện
        private void txtTim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; NapSanPham(); }
        }

        private void btnTim_Click(object sender, EventArgs e) => NapSanPham();

        private void dgvSp_SelectionChanged(object sender, EventArgs e)
        {
            BienTheDTO bt = dgvSp.Chon<BienTheDTO>();
            if (bt != null) nudGia.Value = Math.Max(1, Math.Min(nudGia.Maximum, bt.GiaNhap));
        }

        private void dgvSp_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) ThemDong();
        }

        private void btnThemPhieu_Click(object sender, EventArgs e) => ThemDong();
        private void btnXoaDong_Click(object sender, EventArgs e) => XoaDong();

        private void btnXoaPhieu_Click(object sender, EventArgs e)
        {
            _phieu.Clear();
            CapNhatTong();
        }

        private void btnLuu_Click(object sender, EventArgs e) => Luu();
        private void btnXem_Click(object sender, EventArgs e) => NapLichSu();

        private void dgvLs_SelectionChanged(object sender, EventArgs e)
        {
            PhieuNhapDTO p = dgvLs.Chon<PhieuNhapDTO>();
            try { dgvLsCt.GanDuLieu(p == null ? new List<ChiTietPhieuNhapDTO>() : _pnBus.GetChiTiet(p.MaPN)); }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void NapNcc()
        {
            try
            {
                cboNcc.DataSource = _nccBus.GetAll();
                cboNcc.DisplayMember = "TenNCC";
                cboNcc.ValueMember = "MaNCC";
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void NapSanPham()
        {
            try { dgvSp.GanDuLieu(_btBus.TimKiem(txtTim.Text.Trim(), false)); }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void NapLichSu()
        {
            try { dgvLs.GanDuLieu(_pnBus.GetList(dtTu.Value, dtDen.Value)); }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void ThemDong()
        {
            BienTheDTO bt = dgvSp.Chon<BienTheDTO>();
            if (bt == null) { UI.CanhBao("Hãy chọn một sản phẩm trong danh sách bên trái."); return; }

            ChiTietPhieuNhapDTO dong = _phieu.FirstOrDefault(x => x.MaBT == bt.MaBT);
            if (dong == null)
            {
                _phieu.Add(new ChiTietPhieuNhapDTO
                {
                    MaBT = bt.MaBT,
                    TenSP = bt.TenSP,
                    QuyCach = bt.QuyCach,
                    Dang = bt.Dang,
                    SoLuong = (int)nudSl.Value,
                    DonGiaNhap = nudGia.Value
                });
            }
            else
            {
                dong.SoLuong += (int)nudSl.Value;
                dong.DonGiaNhap = nudGia.Value;
            }
            _phieu.ResetBindings();
            dgvPhieu.ClearSelection();
            CapNhatTong();
        }

        private void XoaDong()
        {
            if (dgvPhieu.SelectedRows.Count == 0) { UI.CanhBao("Hãy chọn một dòng trong phiếu."); return; }
            _phieu.RemoveAt(dgvPhieu.SelectedRows[0].Index);
            CapNhatTong();
        }

        private void CapNhatTong() => lblTong.Text = UI.TienTe(_phieu.Sum(x => x.ThanhTien));

        private void Luu()
        {
            try
            {
                PhieuNhapDTO pn = new PhieuNhapDTO
                {
                    MaNCC = cboNcc.SelectedValue is int ma ? ma : 0,
                    GhiChu = txtGhiChu.Text,
                    ChiTiet = _phieu.ToList()
                };
                int maPN = _pnBus.TaoPhieu(pn);
                UI.ThongBao($"Đã lưu phiếu nhập #{maPN:D6}. Tồn kho và giá nhập đã được cập nhật.");
                _phieu.Clear();
                txtGhiChu.Clear();
                CapNhatTong();
                NapSanPham();
                NapLichSu();
            }
            catch (Exception ex) { UI.Loi(ex); }
        }
    }
}
