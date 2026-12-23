using System.ComponentModel;
using BUS;
using DTO;

namespace GUI.Controls
{
    /// <summary>Màn hình bán hàng: chọn sản phẩm -> giỏ hàng -> tính tiền -> lưu hóa đơn -> xuất PDF/Excel.</summary>
    public partial class UcBanHang : UserControl
    {
        private readonly BienTheBUS _btBus = new BienTheBUS();
        private readonly KhachHangBUS _khBus = new KhachHangBUS();
        private readonly HoaDonBUS _hdBus = new HoaDonBUS();

        private List<BienTheDTO> _dsSp = new List<BienTheDTO>();
        private readonly BindingList<ChiTietHoaDonDTO> _gio = new BindingList<ChiTietHoaDonDTO>();
        private KhachHangDTO _kh;

        public UcBanHang()
        {
            InitializeComponent();
            Disposed += (s, e) => picAnh.Image?.Dispose();
            dgvGio.DataSource = _gio;
            dgvGio.ClearSelection();
            NapSanPham();
            CapNhatTien();
        }

        // ------------------------------------------------------------ sự kiện giao diện
        private void txtTim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; NapSanPham(); }
        }

        private void txtSdt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; TimKhach(); }
        }

        private void btnTim_Click(object sender, EventArgs e) => NapSanPham();
        private void btnTimKhach_Click(object sender, EventArgs e) => TimKhach();
        private void btnKhachLe_Click(object sender, EventArgs e) => DatKhach(null);
        private void btnThemGio_Click(object sender, EventArgs e) => ThemVaoGio();
        private void btnTang_Click(object sender, EventArgs e) => DoiSoLuong(1);
        private void btnGiam_Click(object sender, EventArgs e) => DoiSoLuong(-1);
        private void btnXoaDong_Click(object sender, EventArgs e) => XoaDong();

        private void btnXoaGio_Click(object sender, EventArgs e)
        {
            if (_gio.Count > 0 && UI.XacNhan("Xóa toàn bộ giỏ hàng?")) { _gio.Clear(); CapNhatTien(); }
        }

        private void dgvSp_SelectionChanged(object sender, EventArgs e)
        {
            BienTheDTO bt = dgvSp.Chon<BienTheDTO>();
            Image cu = picAnh.Image;
            picAnh.Image = bt == null ? null : UI.NapAnh(bt.HinhAnh);
            cu?.Dispose();
        }

        private void dgvSp_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) ThemVaoGio();
        }

        private void nudGiam_ValueChanged(object sender, EventArgs e) => CapNhatTien();
        private void nudVat_ValueChanged(object sender, EventArgs e) => CapNhatTien();
        private void txtKhachDua_TextChanged(object sender, EventArgs e) => CapNhatTien();

        // ------------------------------------------------------------ dữ liệu
        private void NapSanPham()
        {
            try
            {
                _dsSp = _btBus.TimKiem(txtTim.Text.Trim(), chkConHang.Checked);
                dgvSp.GanDuLieu(_dsSp);
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void TimKhach()
        {
            string sdt = txtSdt.Text.Trim();
            if (sdt.Length == 0) { UI.CanhBao("Nhập số điện thoại khách hàng."); return; }
            try
            {
                KhachHangDTO kh = _khBus.GetBySdt(sdt);
                if (kh == null)
                {
                    if (!UI.XacNhan("Không tìm thấy khách hàng có số này. Thêm khách hàng mới?")) return;
                    string[] kq = FrmHoi.Hoi("Khách hàng mới", ("Họ tên:", "", false), ("Địa chỉ:", "", false));
                    if (kq == null) return;
                    _khBus.Them(new KhachHangDTO { HoTen = kq[0], SDT = sdt, DiaChi = kq[1] });
                    kh = _khBus.GetBySdt(sdt);
                }
                DatKhach(kh);
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void DatKhach(KhachHangDTO kh)
        {
            _kh = kh;
            if (kh == null)
            {
                txtSdt.Clear();
                lblKh.Text = "Khách lẻ (không tích điểm)";
                nudGiam.Value = 0;
            }
            else
            {
                decimal goiY = TinhTienHelper.GiamGiaThanhVien(kh.DiemTichLuy);
                lblKh.Text = $"{kh.HoTen} - {kh.DiemTichLuy:N0} điểm" + (goiY > 0 ? $" (giảm thành viên {goiY:0.#}%)" : "");
                nudGiam.Value = goiY;
            }
            CapNhatTien();
        }

        // ------------------------------------------------------------ giỏ hàng
        private void ThemVaoGio()
        {
            BienTheDTO bt = dgvSp.Chon<BienTheDTO>();
            if (bt == null) { UI.CanhBao("Hãy chọn một sản phẩm trong danh sách bên trái."); return; }

            int sl = (int)nudSl.Value;
            ChiTietHoaDonDTO dong = _gio.FirstOrDefault(x => x.MaBT == bt.MaBT);
            int daCo = dong?.SoLuong ?? 0;
            if (daCo + sl > bt.TonKho)
            {
                UI.CanhBao($"Chỉ còn {bt.TonKho} sản phẩm trong kho (trong giỏ đã có {daCo}).");
                return;
            }

            if (dong == null)
            {
                _gio.Add(new ChiTietHoaDonDTO
                {
                    MaBT = bt.MaBT,
                    TenSP = bt.TenSP,
                    QuyCach = bt.QuyCach,
                    Dang = bt.Dang,
                    SoLuong = sl,
                    DonGia = bt.GiaBan
                });
            }
            else
            {
                dong.SoLuong += sl;
            }

            _gio.ResetBindings();
            dgvGio.ClearSelection();
            nudSl.Value = 1;
            CapNhatTien();
        }

        private void DoiSoLuong(int delta)
        {
            if (dgvGio.SelectedRows.Count == 0) { UI.CanhBao("Hãy chọn một dòng trong giỏ hàng."); return; }
            int chiSo = dgvGio.SelectedRows[0].Index;
            ChiTietHoaDonDTO dong = _gio[chiSo];

            if (delta > 0)
            {
                int ton = _dsSp.FirstOrDefault(b => b.MaBT == dong.MaBT)?.TonKho ?? int.MaxValue;
                if (dong.SoLuong + delta > ton) { UI.CanhBao($"Chỉ còn {ton} sản phẩm trong kho."); return; }
            }

            dong.SoLuong += delta;
            if (dong.SoLuong <= 0) _gio.RemoveAt(chiSo);

            _gio.ResetBindings();
            if (chiSo < dgvGio.Rows.Count) dgvGio.Rows[chiSo].Selected = true;
            CapNhatTien();
        }

        private void XoaDong()
        {
            if (dgvGio.SelectedRows.Count == 0) { UI.CanhBao("Hãy chọn một dòng trong giỏ hàng."); return; }
            _gio.RemoveAt(dgvGio.SelectedRows[0].Index);
            CapNhatTien();
        }

        // ------------------------------------------------------------ tính tiền
        private HoaDonDTO TinhTam()
        {
            HoaDonDTO hd = new HoaDonDTO
            {
                ChiTiet = _gio.ToList(),
                PhanTramGiam = nudGiam.Value,
                PhanTramVAT = nudVat.Value
            };
            TinhTienHelper.Tinh(hd);
            return hd;
        }

        private void CapNhatTien()
        {
            HoaDonDTO hd = TinhTam();
            lblTongHang.Text = UI.TienTe(hd.TongTienHang);
            lblTienGiam.Text = "- " + UI.TienTe(hd.TienGiam);
            lblTienVat.Text = UI.TienTe(hd.TienVAT);
            lblTongTt.Text = UI.TienTe(hd.TongThanhToan);

            decimal khachDua = hd.TongThanhToan;
            if (txtKhachDua.Text.Trim().Length > 0 && UI.DocTien(txtKhachDua.Text, out decimal v)) khachDua = v;
            decimal thua = khachDua - hd.TongThanhToan;
            lblTienThua.Text = UI.TienTe(thua);
            lblTienThua.ForeColor = thua < 0 ? UI.MauDo : Color.Black;
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (_gio.Count == 0) { UI.CanhBao("Giỏ hàng đang trống."); return; }

            try
            {
                HoaDonDTO tam = TinhTam();

                decimal khachDua = tam.TongThanhToan;   // để trống = khách đưa đúng số tiền
                if (txtKhachDua.Text.Trim().Length > 0 && !UI.DocTien(txtKhachDua.Text, out khachDua))
                    throw new BusinessException("Số tiền khách đưa không hợp lệ.");

                HoaDonDTO hd = new HoaDonDTO
                {
                    MaKH = _kh?.MaKH,
                    PhanTramGiam = nudGiam.Value,
                    PhanTramVAT = nudVat.Value,
                    TienKhachDua = khachDua,
                    GhiChu = txtGhiChu.Text,
                    ChiTiet = _gio.ToList()
                };

                int maHD = _hdBus.TaoHoaDon(hd);
                HoaDonDTO daLuu = _hdBus.GetById(maHD);

                LamMoi();   // hóa đơn đã lưu: làm mới giỏ trước khi mở bản xem trước

                // Bản xem trước dạng report (RDLC): kiểm tra, in hoặc xuất PDF / Excel
                using FrmXemHoaDon f = new FrmXemHoaDon(daLuu);
                f.ShowDialog(FindForm());
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void LamMoi()
        {
            _gio.Clear();
            DatKhach(null);
            txtKhachDua.Clear();
            txtGhiChu.Clear();
            nudVat.Value = 0;
            NapSanPham();
            CapNhatTien();
        }
    }
}
