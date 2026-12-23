using BUS;
using DTO;

namespace GUI.Controls
{
    /// <summary>Tổng quan, doanh thu theo ngày / tháng (có biểu đồ), top sản phẩm bán chạy, hàng sắp hết, xuất Excel.</summary>
    public partial class UcThongKe : UserControl
    {
        private readonly ThongKeBUS _bus = new ThongKeBUS();
        private readonly BienTheBUS _btBus = new BienTheBUS();

        private List<DoanhThuDTO> _dsDt = new List<DoanhThuDTO>();

        public UcThongKe()
        {
            InitializeComponent();
            dtTu.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtDen.Value = DateTime.Today;
            cboKieu.SelectedIndex = 0;
            NapTongQuan();
            NapThongKe();
        }

        private void btnThongKe_Click(object sender, EventArgs e) => NapThongKe();
        private void btnXuatDoanhThu_Click(object sender, EventArgs e) => XuatDoanhThu();
        private void btnXuatTonKho_Click(object sender, EventArgs e) => XuatTonKho();

        private bool TheoThang => cboKieu.SelectedIndex == 1;

        private void NapTongQuan()
        {
            try
            {
                TongQuanDTO t = _bus.TongQuan();
                lblHomNay.Text = $"{UI.TienTe(t.DoanhThuHomNay)}  ({t.SoHoaDonHomNay} HĐ)";
                lblThang.Text = UI.TienTe(t.DoanhThuThang);
                lblSapHet.Text = t.SoBienTheSapHet.ToString("N0");
                lblKhach.Text = t.TongKhachHang.ToString("N0");
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void NapThongKe()
        {
            try
            {
                _dsDt = _bus.DoanhThu(dtTu.Value, dtDen.Value, TheoThang);
                dgvDoanhThu.GanDuLieu(_dsDt);
                bieuDo.DatDuLieu(_dsDt.Select(x => (x.Nhan, x.DoanhThu)));
                lblTong.Text = $"Tổng: {_dsDt.Sum(x => x.SoHoaDon):N0} hóa đơn  |  Doanh thu {UI.TienTe(_dsDt.Sum(x => x.DoanhThu))}  |  Lợi nhuận gộp {UI.TienTe(_dsDt.Sum(x => x.LoiNhuan))}";

                dgvTop.GanDuLieu(_bus.TopSanPham(dtTu.Value, dtDen.Value, 10));
                dgvTon.GanDuLieu(_btBus.GetTonThap(5));
                NapTongQuan();
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void XuatDoanhThu()
        {
            if (_dsDt.Count == 0) { UI.CanhBao("Không có dữ liệu để xuất. Hãy bấm \"Thống kê\" trước."); return; }
            string path = UI.ChonNoiLuuExcel($"DoanhThu_{DateTime.Now:yyyyMMdd}.xlsx");
            if (path == null) return;
            try { _bus.XuatDoanhThuExcel(_dsDt, path, TheoThang); UI.MoFile(path); }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void XuatTonKho()
        {
            string path = UI.ChonNoiLuuExcel($"TonKho_{DateTime.Now:yyyyMMdd}.xlsx");
            if (path == null) return;
            try { _bus.XuatTonKhoExcel(_btBus.GetTatCa(), path); UI.MoFile(path); }
            catch (Exception ex) { UI.Loi(ex); }
        }
    }
}
