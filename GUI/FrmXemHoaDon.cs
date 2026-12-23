using System.Reflection;
using BUS;
using DTO;
using Microsoft.Reporting.WinForms;

namespace GUI
{
    /// <summary>
    /// Xem trước hóa đơn dưới dạng report RDLC (Reports/HoaDon.rdlc): phóng to, chuyển trang,
    /// in, xuất... rồi mới xuất PDF / Excel. Giao diện nút nằm ở FrmXemHoaDon.Designer.cs.
    /// </summary>
    public partial class FrmXemHoaDon : Form
    {
        private readonly HoaDonDTO _hd;
        private readonly HoaDonBUS _bus = new HoaDonBUS();
        private ReportViewer _viewer;

        public FrmXemHoaDon(HoaDonDTO hd)
        {
            _hd = hd;
            InitializeComponent();
            Text = $"Hóa đơn #{hd.MaHD:D6}";
        }

        private void FrmXemHoaDon_Shown(object sender, EventArgs e)
        {
            try
            {
                _viewer = new ReportViewer { Dock = DockStyle.Fill, ProcessingMode = ProcessingMode.Local };
                pnlViewer.Controls.Add(_viewer);

                Assembly asm = typeof(FrmXemHoaDon).Assembly;
                string ten = asm.GetManifestResourceNames().First(n => n.EndsWith("HoaDon.rdlc", StringComparison.OrdinalIgnoreCase));
                using (Stream s = asm.GetManifestResourceStream(ten))
                    _viewer.LocalReport.LoadReportDefinition(s);

                _viewer.LocalReport.DataSources.Clear();
                _viewer.LocalReport.DataSources.Add(new ReportDataSource("HoaDon", new List<HoaDonDTO> { _hd }));
                _viewer.LocalReport.DataSources.Add(new ReportDataSource("ChiTiet", _hd.ChiTiet));
                _viewer.LocalReport.SetParameters(new[]
                {
                    new ReportParameter("TenCuaHang", ThongTinCuaHang.Ten),
                    new ReportParameter("DiaChi", ThongTinCuaHang.DiaChi),
                    new ReportParameter("DienThoai", ThongTinCuaHang.DienThoai)
                });
                _viewer.SetDisplayMode(DisplayMode.PrintLayout);
                _viewer.ZoomMode = ZoomMode.Percent;
                _viewer.ZoomPercent = 100;
                _viewer.RefreshReport();
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void btnXuatPdf_Click(object sender, EventArgs e) => UI.XuatHoaDonPdf(_hd, _bus);
        private void btnXuatExcel_Click(object sender, EventArgs e) => UI.XuatHoaDonExcel(_hd, _bus);
        private void btnDong_Click(object sender, EventArgs e) => Close();
    }
}
