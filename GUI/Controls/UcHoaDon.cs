using BUS;
using DTO;

namespace GUI.Controls
{
    /// <summary>Tra cứu hóa đơn, xem chi tiết, xuất PDF / Excel, hủy hóa đơn (Admin).</summary>
    public partial class UcHoaDon : UserControl
    {
        private readonly HoaDonBUS _bus = new HoaDonBUS();
        private List<HoaDonDTO> _ds = new List<HoaDonDTO>();

        public UcHoaDon()
        {
            InitializeComponent();
            dtTu.Value = DateTime.Today.AddDays(-30);
            dtDen.Value = DateTime.Today;
            btnHuy.Enabled = PhienDangNhap.LaQuanTri;
            Nap();
        }

        // ------------------------------------------------------------ sự kiện giao diện
        private void txtTim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Nap(); }
        }

        private void btnTim_Click(object sender, EventArgs e) => Nap();

        private void dgvHoaDon_SelectionChanged(object sender, EventArgs e) => HienChiTiet();

        // Hóa đơn đã hủy: chữ xám, gạch ngang
        private void dgvHoaDon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvHoaDon.Rows[e.RowIndex].DataBoundItem is HoaDonDTO h && !h.TrangThai)
            {
                e.CellStyle.ForeColor = Color.Gray;
                e.CellStyle.Font = new Font(UI.FontChuan, FontStyle.Strikeout);
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            try
            {
                HoaDonDTO hd = ChonDayDu();
                if (hd == null) return;
                using FrmXemHoaDon f = new FrmXemHoaDon(hd);
                f.ShowDialog(FindForm());
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void btnXuatPdf_Click(object sender, EventArgs e) => XuatPdf();
        private void btnXuatExcel_Click(object sender, EventArgs e) => XuatExcel();
        private void btnXuatDs_Click(object sender, EventArgs e) => XuatDanhSach();
        private void btnHuy_Click(object sender, EventArgs e) => Huy();

        private void Nap()
        {
            try
            {
                _ds = _bus.GetList(dtTu.Value, dtDen.Value, txtTim.Text);
                dgvHoaDon.GanDuLieu(_ds);
                var hopLe = _ds.Where(h => h.TrangThai).ToList();
                lblTong.Text = $"{_ds.Count} hóa đơn - Doanh thu (không tính HĐ hủy): {UI.TienTe(hopLe.Sum(h => h.TongThanhToan))}";
                HienChiTiet();
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void HienChiTiet()
        {
            HoaDonDTO hd = dgvHoaDon.Chon<HoaDonDTO>();
            try
            {
                dgvChiTiet.GanDuLieu(hd == null ? new List<ChiTietHoaDonDTO>() : _bus.GetChiTiet(hd.MaHD));
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private HoaDonDTO ChonDayDu()
        {
            HoaDonDTO hd = dgvHoaDon.Chon<HoaDonDTO>();
            if (hd == null) { UI.CanhBao("Hãy chọn một hóa đơn trong danh sách."); return null; }
            return _bus.GetById(hd.MaHD);
        }

        private void XuatPdf()
        {
            try { HoaDonDTO hd = ChonDayDu(); if (hd != null) UI.XuatHoaDonPdf(hd, _bus); }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void XuatExcel()
        {
            try { HoaDonDTO hd = ChonDayDu(); if (hd != null) UI.XuatHoaDonExcel(hd, _bus); }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void XuatDanhSach()
        {
            if (_ds.Count == 0) { UI.CanhBao("Không có hóa đơn nào để xuất."); return; }
            string path = UI.ChonNoiLuuExcel($"DanhSachHoaDon_{DateTime.Now:yyyyMMdd}.xlsx");
            if (path == null) return;
            try
            {
                _bus.XuatDanhSachExcel(_ds, path);
                UI.MoFile(path);
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void Huy()
        {
            HoaDonDTO hd = dgvHoaDon.Chon<HoaDonDTO>();
            if (hd == null) { UI.CanhBao("Hãy chọn một hóa đơn để hủy."); return; }
            if (!hd.TrangThai) { UI.CanhBao("Hóa đơn này đã được hủy trước đó."); return; }
            if (!UI.XacNhan($"Hủy hóa đơn #{hd.MaHD:D6}? Tồn kho sẽ được hoàn lại và điểm tích lũy bị trừ lại.")) return;
            try
            {
                _bus.Huy(hd.MaHD);
                Nap();
            }
            catch (Exception ex) { UI.Loi(ex); }
        }
    }
}
