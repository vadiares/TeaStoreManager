using BUS;

namespace GUI
{
    /// <summary>
    /// Màn hình đăng nhập: logic xử lý. Phần giao diện nằm ở FrmDangNhap.Designer.cs
    /// (mở file này ở chế độ Design trong Visual Studio để kéo thả / chỉnh sửa).
    /// </summary>
    public partial class FrmDangNhap : Form
    {
        private readonly TaiKhoanBUS _bus = new TaiKhoanBUS();

        public FrmDangNhap()
        {
            InitializeComponent();
        }

        private void FrmDangNhap_Shown(object sender, EventArgs e) => oUser.Box.Focus();

        private void chkHien_CheckedChanged(object sender, EventArgs e) => oPass.MatKhau = !chkHien.Checked;

        // Vẽ lá trà rải ở góc dưới bên phải của nửa phải
        private void pnlPhai_Paint(object sender, PaintEventArgs e) => TraArt.VeLaRai(e.Graphics,
            new RectangleF(pnlPhai.Width * 0.55f, pnlPhai.Height * 0.78f, pnlPhai.Width * 0.45f, pnlPhai.Height * 0.22f),
            11, 5, TraArt.XanhNon);

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            lblLoi.Text = "";
            try
            {
                _bus.DangNhap(oUser.Box.Text, oPass.Box.Text);
                DialogResult = DialogResult.OK;
            }
            catch (BusinessException ex)
            {
                lblLoi.Text = ex.Message;
                if (string.IsNullOrWhiteSpace(oUser.Box.Text)) oUser.Box.Focus();
                else { oPass.Box.SelectAll(); oPass.Box.Focus(); }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không kết nối được CSDL. Hãy kiểm tra SQL Server đã chạy, đã chạy script Database\\QuanLyCuaHangTra.sql " +
                    "và chuỗi kết nối trong appsettings.json.\n\nChi tiết: " + ex.Message,
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
