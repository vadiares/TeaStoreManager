using BUS;
using DTO;

namespace GUI.Controls
{
    /// <summary>Quản lý khách hàng: logic. Giao diện nằm ở UcKhachHang.Designer.cs.</summary>
    public partial class UcKhachHang : UserControl
    {
        private readonly KhachHangBUS _bus = new KhachHangBUS();
        private KhachHangDTO _chon;

        public UcKhachHang()
        {
            InitializeComponent();
            btnXoa.Enabled = PhienDangNhap.LaQuanTri;
            Nap(null);
        }

        private void dgvKhach_SelectionChanged(object sender, EventArgs e)
        {
            _chon = dgvKhach.Chon<KhachHangDTO>();
            if (_chon == null) return;
            txtTen.Text = _chon.HoTen;
            txtSdt.Text = _chon.SDT;
            txtDiaChi.Text = _chon.DiaChi;
            lblDiem.Text = _chon.DiemTichLuy.ToString("N0") + $"  (giảm thành viên {TinhTienHelper.GiamGiaThanhVien(_chon.DiemTichLuy):0.#}%)";
        }

        private void txtTim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Nap(null); }
        }

        private void btnTim_Click(object sender, EventArgs e) => Nap(null);

        private void Nap(int? chonMa)
        {
            try
            {
                dgvKhach.GanDuLieu(_bus.GetAll(txtTim.Text.Trim()));
                if (chonMa.HasValue)
                {
                    foreach (DataGridViewRow r in dgvKhach.Rows)
                        if (r.DataBoundItem is KhachHangDTO k && k.MaKH == chonMa.Value) { r.Selected = true; break; }
                }
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private KhachHangDTO Doc(int ma) => new KhachHangDTO { MaKH = ma, HoTen = txtTen.Text, SDT = txtSdt.Text, DiaChi = txtDiaChi.Text };

        private void btnThem_Click(object sender, EventArgs e)
        {
            try { int ma = _bus.Them(Doc(0)); Nap(ma); }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_chon == null) { UI.CanhBao("Hãy chọn một khách hàng để cập nhật."); return; }
            try { _bus.Sua(Doc(_chon.MaKH)); Nap(_chon.MaKH); }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void btnMoi_Click(object sender, EventArgs e)
        {
            dgvKhach.ClearSelection();
            _chon = null;
            txtTen.Clear();
            txtSdt.Clear();
            txtDiaChi.Clear();
            lblDiem.Text = "0";
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_chon == null) { UI.CanhBao("Hãy chọn một khách hàng để xóa."); return; }
            if (!UI.XacNhan($"Xóa khách hàng \"{_chon.HoTen}\"?")) return;
            try { _bus.Xoa(_chon.MaKH); _chon = null; Nap(null); }
            catch (Exception ex) { UI.Loi(ex); }
        }
    }
}
