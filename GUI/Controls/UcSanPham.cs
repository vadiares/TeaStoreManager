using BUS;
using DTO;

namespace GUI.Controls
{
    /// <summary>Quản lý sản phẩm trà (tên, loại, xuất xứ, ảnh) và các biến thể (dạng trà / quy cách / giá / tồn kho).</summary>
    public partial class UcSanPham : UserControl
    {
        private readonly SanPhamBUS _spBus = new SanPhamBUS();
        private readonly BienTheBUS _btBus = new BienTheBUS();
        private readonly LoaiSanPhamBUS _loaiBus = new LoaiSanPhamBUS();

        private SanPhamDTO _sp;
        private BienTheDTO _bt;
        private string _hinhAnh;   // đường dẫn đã lưu trong CSDL
        private string _anhMoi;    // file ảnh vừa chọn, chưa lưu
        private bool _dangNap;
        private readonly List<Control> _chiAdmin = new List<Control>();

        public UcSanPham()
        {
            InitializeComponent();
            Disposed += (s, e) => picAnh.Image?.Dispose();

            _chiAdmin.AddRange(new Control[]
            {
                btnThemBt, btnSuaBt, btnXoaBt, cboQuyCach, cboDang, nudGiaNhap, nudGiaBan, nudTon, chkBt,
                btnThem, btnSua, btnXoa, btnChonAnh, btnBoAnh, txtTen, cboLoai, txtXuatXu, txtMoTa, chkBan
            });

            NapLoai();
            NapSanPham(null);
            if (!PhienDangNhap.LaQuanTri)
            {
                foreach (Control c in _chiAdmin) c.Enabled = false;
            }
        }

        // ------------------------------------------------------------ sự kiện giao diện
        private void txtTim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; NapSanPham(null); }
        }

        private void btnTim_Click(object sender, EventArgs e) => NapSanPham(null);

        private void btnMoiSp_Click(object sender, EventArgs e)
        {
            dgvSp.ClearSelection();
            _sp = null;
            HienSanPham(null);
            NapBienThe();
        }

        private void btnMoiBt_Click(object sender, EventArgs e)
        {
            dgvBt.ClearSelection();
            XoaFormBienThe();
        }

        private void btnBoAnh_Click(object sender, EventArgs e)
        {
            _anhMoi = null;
            _hinhAnh = null;
            DatAnh(null);
        }

        // ------------------------------------------------------------ nạp dữ liệu
        private void NapLoai()
        {
            List<LoaiSanPhamDTO> ds = _loaiBus.GetAll();

            List<LoaiSanPhamDTO> locDs = new List<LoaiSanPhamDTO> { new LoaiSanPhamDTO { MaLoai = 0, TenLoai = "(Tất cả loại)" } };
            locDs.AddRange(ds);
            cboLoaiLoc.DataSource = locDs;
            cboLoaiLoc.SelectedIndexChanged += (s, e) => { if (!_dangNap) NapSanPham(null); };

            cboLoai.DataSource = ds.ToList();
        }

        private void NapSanPham(int? chonMaSP)
        {
            try
            {
                _dangNap = true;
                int? loai = (cboLoaiLoc.SelectedItem as LoaiSanPhamDTO)?.MaLoai;
                if (loai == 0) loai = null;
                dgvSp.GanDuLieu(_spBus.GetAll(txtTim.Text.Trim(), loai));
            }
            catch (Exception ex) { UI.Loi(ex); }
            finally { _dangNap = false; }

            if (chonMaSP.HasValue)
            {
                foreach (DataGridViewRow r in dgvSp.Rows)
                {
                    if (r.DataBoundItem is SanPhamDTO sp && sp.MaSP == chonMaSP.Value)
                    {
                        r.Selected = true;
                        dgvSp.CurrentCell = r.Cells[1];
                        break;
                    }
                }
            }
            dgvSp_SelectionChanged(null, EventArgs.Empty);
        }

        private void NapBienThe()
        {
            try
            {
                dgvBt.GanDuLieu(_sp == null ? new List<BienTheDTO>() : _btBus.GetByMaSP(_sp.MaSP));
                _bt = null;
                XoaFormBienThe();
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        // ------------------------------------------------------------ sự kiện chọn dòng
        private void dgvSp_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            SanPhamDTO moi = dgvSp.Chon<SanPhamDTO>();
            if (moi == null && _sp == null) return;
            _sp = moi;
            HienSanPham(_sp);
            NapBienThe();
        }

        private void dgvBt_SelectionChanged(object sender, EventArgs e)
        {
            _bt = dgvBt.Chon<BienTheDTO>();
            if (_bt == null) return;
            cboQuyCach.Text = _bt.QuyCach;
            cboDang.Text = _bt.Dang;
            nudGiaNhap.Value = Math.Min(nudGiaNhap.Maximum, _bt.GiaNhap);
            nudGiaBan.Value = Math.Min(nudGiaBan.Maximum, _bt.GiaBan);
            nudTon.Value = Math.Min(nudTon.Maximum, _bt.TonKho);
            nudTon.Enabled = false;   // chỉ nhập tồn đầu khi thêm mới
            chkBt.Checked = _bt.TrangThai;
        }

        private void HienSanPham(SanPhamDTO sp)
        {
            _anhMoi = null;
            if (sp == null)
            {
                txtTen.Clear();
                txtXuatXu.Clear();
                txtMoTa.Clear();
                chkBan.Checked = true;
                if (cboLoai.Items.Count > 0) cboLoai.SelectedIndex = 0;
                _hinhAnh = null;
                DatAnh(null);
                return;
            }

            txtTen.Text = sp.TenSP;
            txtXuatXu.Text = sp.XuatXu;
            txtMoTa.Text = sp.MoTa;
            chkBan.Checked = sp.TrangThai;
            foreach (object item in cboLoai.Items)
            {
                if (item is LoaiSanPhamDTO l && l.MaLoai == sp.MaLoai) { cboLoai.SelectedItem = item; break; }
            }
            _hinhAnh = sp.HinhAnh;
            DatAnh(sp.HinhAnh);
        }

        private void DatAnh(string duongDan)
        {
            Image cu = picAnh.Image;
            picAnh.Image = UI.NapAnh(duongDan);
            cu?.Dispose();
        }

        private void XoaFormBienThe()
        {
            cboQuyCach.Text = "";
            cboDang.Text = "";
            nudGiaNhap.Value = 0;
            nudGiaBan.Value = 0;
            nudTon.Value = 0;
            nudTon.Enabled = PhienDangNhap.LaQuanTri;
            chkBt.Checked = true;
        }

        // ------------------------------------------------------------ sản phẩm
        private SanPhamDTO DocForm(int maSP) => new SanPhamDTO
        {
            MaSP = maSP,
            TenSP = txtTen.Text,
            MaLoai = (cboLoai.SelectedItem as LoaiSanPhamDTO)?.MaLoai ?? 0,
            XuatXu = txtXuatXu.Text,
            MoTa = txtMoTa.Text,
            TrangThai = chkBan.Checked
        };

        private string LuuAnhNeuCan()
        {
            if (_anhMoi != null)
            {
                _hinhAnh = UI.LuuAnhVaoThuMuc(_anhMoi);
                _anhMoi = null;
            }
            return _hinhAnh;
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Title = "Chọn ảnh sản phẩm",
                Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;
            _anhMoi = ofd.FileName;
            DatAnh(_anhMoi);
        }

        private void btnThemSp_Click(object sender, EventArgs e)
        {
            try
            {
                SanPhamDTO x = DocForm(0);
                x.HinhAnh = LuuAnhNeuCan();
                int ma = _spBus.Them(x);
                NapSanPham(ma);
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void btnSuaSp_Click(object sender, EventArgs e)
        {
            if (_sp == null) { UI.CanhBao("Hãy chọn một sản phẩm trong danh sách để cập nhật."); return; }
            try
            {
                SanPhamDTO x = DocForm(_sp.MaSP);
                x.HinhAnh = LuuAnhNeuCan();
                _spBus.Sua(x);
                NapSanPham(x.MaSP);
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void btnXoaSp_Click(object sender, EventArgs e)
        {
            if (_sp == null) { UI.CanhBao("Hãy chọn một sản phẩm để xóa."); return; }
            if (!UI.XacNhan($"Xóa sản phẩm \"{_sp.TenSP}\" cùng tất cả biến thể?")) return;
            try
            {
                _spBus.Xoa(_sp.MaSP);
                _sp = null;
                NapSanPham(null);
                HienSanPham(null);
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        // ------------------------------------------------------------ biến thể
        private BienTheDTO DocFormBienThe(int maBT) => new BienTheDTO
        {
            MaBT = maBT,
            MaSP = _sp?.MaSP ?? 0,
            QuyCach = cboQuyCach.Text,
            Dang = cboDang.Text,
            GiaNhap = nudGiaNhap.Value,
            GiaBan = nudGiaBan.Value,
            TonKho = (int)nudTon.Value,
            TrangThai = chkBt.Checked
        };

        private void btnThemBt_Click(object sender, EventArgs e)
        {
            if (_sp == null) { UI.CanhBao("Hãy chọn một sản phẩm trước khi thêm biến thể."); return; }
            try
            {
                _btBus.Them(DocFormBienThe(0));
                NapSanPham(_sp.MaSP);
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void btnSuaBt_Click(object sender, EventArgs e)
        {
            if (_sp == null || _bt == null) { UI.CanhBao("Hãy chọn một biến thể trong bảng để sửa."); return; }
            try
            {
                _btBus.Sua(DocFormBienThe(_bt.MaBT));
                NapSanPham(_sp.MaSP);
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void btnXoaBt_Click(object sender, EventArgs e)
        {
            if (_sp == null || _bt == null) { UI.CanhBao("Hãy chọn một biến thể trong bảng để xóa."); return; }
            if (!UI.XacNhan($"Xóa biến thể {_bt.Dang} {_bt.QuyCach}?")) return;
            try
            {
                _btBus.Xoa(_bt.MaBT);
                NapSanPham(_sp.MaSP);
            }
            catch (Exception ex) { UI.Loi(ex); }
        }
    }
}
