using BUS;
using DTO;

namespace GUI.Controls
{
    /// <summary>Quản lý tài khoản nhân viên (chỉ Admin).</summary>
    public partial class UcTaiKhoan : UserControl
    {
        private readonly TaiKhoanBUS _bus = new TaiKhoanBUS();
        private TaiKhoanDTO _chon;

        public UcTaiKhoan()
        {
            InitializeComponent();
            cboVaiTro.SelectedIndex = 0;
            cboVaiTro.Enabled = PhienDangNhap.LaChu;   // quản lý chỉ làm việc với tài khoản nhân viên
            Nap(null);
        }

        private void dgvTaiKhoan_SelectionChanged(object sender, EventArgs e)
        {
            _chon = dgvTaiKhoan.Chon<TaiKhoanDTO>();
            if (_chon == null) return;
            txtUser.Text = _chon.TenDangNhap;
            txtUser.Enabled = false;
            txtPass.Clear();
            txtTen.Text = _chon.HoTen;
            cboVaiTro.SelectedIndex = _chon.VaiTro == VaiTro.ChuCuaHang ? 2 : _chon.VaiTro == VaiTro.QuanLy ? 1 : 0;
            chkHoatDong.Checked = _chon.TrangThai;

            // Quản lý chỉ thao tác được trên tài khoản nhân viên; với chủ / quản lý khác thì chỉ xem
            bool duoc = TaiKhoanBUS.DuocQuanLy(_chon.VaiTro);
            btnSua.Enabled = btnXoa.Enabled = btnDatLaiMk.Enabled = duoc;
        }

        private string VaiTroChon => cboVaiTro.SelectedIndex == 2 ? VaiTro.ChuCuaHang : cboVaiTro.SelectedIndex == 1 ? VaiTro.QuanLy : VaiTro.NhanVien;

        private void Nap(int? chonMa)
        {
            try
            {
                dgvTaiKhoan.GanDuLieu(_bus.GetAll());
                if (chonMa.HasValue)
                {
                    foreach (DataGridViewRow r in dgvTaiKhoan.Rows)
                        if (r.DataBoundItem is TaiKhoanDTO t && t.MaTK == chonMa.Value) { r.Selected = true; break; }
                }
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void btnMoi_Click(object sender, EventArgs e) => LamMoiForm();

        private void LamMoiForm()
        {
            dgvTaiKhoan.ClearSelection();
            _chon = null;
            txtUser.Enabled = true;
            txtUser.Clear();
            txtPass.Clear();
            txtTen.Clear();
            cboVaiTro.SelectedIndex = 0;
            chkHoatDong.Checked = true;
            btnSua.Enabled = btnXoa.Enabled = btnDatLaiMk.Enabled = true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (_chon != null) throw new BusinessException("Đang chọn một tài khoản có sẵn. Bấm \"Nhập lại\" để nhập tài khoản mới.");
                TaiKhoanDTO tk = new TaiKhoanDTO
                {
                    TenDangNhap = txtUser.Text,
                    HoTen = txtTen.Text,
                    VaiTro = VaiTroChon,
                    TrangThai = chkHoatDong.Checked
                };
                _bus.Them(tk, txtPass.Text);
                LamMoiForm();
                Nap(null);
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_chon == null) { UI.CanhBao("Hãy chọn một tài khoản để cập nhật."); return; }
            try
            {
                TaiKhoanDTO tk = new TaiKhoanDTO
                {
                    MaTK = _chon.MaTK,
                    HoTen = txtTen.Text,
                    VaiTro = VaiTroChon,
                    TrangThai = chkHoatDong.Checked
                };
                _bus.Sua(tk);
                Nap(tk.MaTK);
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void btnDatLaiMk_Click(object sender, EventArgs e)
        {
            if (_chon == null) { UI.CanhBao("Hãy chọn một tài khoản."); return; }
            string[] kq = FrmHoi.Hoi($"Đặt lại mật khẩu cho \"{_chon.TenDangNhap}\"", ("Mật khẩu mới:", "", true));
            if (kq == null) return;
            try
            {
                _bus.DatLaiMatKhau(_chon.MaTK, kq[0]);
                UI.ThongBao("Đã đặt lại mật khẩu.");
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_chon == null) { UI.CanhBao("Hãy chọn một tài khoản để xóa."); return; }
            if (!UI.XacNhan($"Xóa tài khoản \"{_chon.TenDangNhap}\"?")) return;
            try
            {
                _bus.Xoa(_chon.MaTK);
                LamMoiForm();
                Nap(null);
            }
            catch (Exception ex) { UI.Loi(ex); }
        }
    }
}
