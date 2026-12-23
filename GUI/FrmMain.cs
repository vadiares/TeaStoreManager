using BUS;
using DTO;
using GUI.Controls;

namespace GUI
{
    /// <summary>
    /// Khung chính: logic (menu theo quyền, mở trang, đổi mật khẩu, đăng xuất).
    /// Phần giao diện nằm ở FrmMain.Designer.cs - mở ở chế độ Design để chỉnh.
    /// </summary>
    public partial class FrmMain : Form
    {
        // Mỗi mục menu (đặt sẵn trong Designer) ứng với một trang
        private sealed class MucTrang
        {
            public string PhuDe;
            public Canh Canh;
            public Func<UserControl> Tao;
        }

        private readonly Dictionary<NutMenu, MucTrang> _trang = new Dictionary<NutMenu, MucTrang>();

        public bool DangXuat { get; private set; }

        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            TaiKhoanDTO tk = PhienDangNhap.HienTai;
            lblTenNguoi.Text = tk.HoTen;
            lblVaiTro.Text = tk.TenVaiTro;

            _trang[mnuBanHang] = new MucTrang { PhuDe = "Chọn trà, lên đơn, thu tiền", Canh = Canh.BanHang, Tao = () => new UcBanHang() };
            _trang[mnuHoaDon] = new MucTrang { PhuDe = "Tra cứu, xuất PDF / Excel, hủy hóa đơn", Canh = Canh.HoaDon, Tao = () => new UcHoaDon() };
            _trang[mnuKhachHang] = new MucTrang { PhuDe = "Khách quen và điểm tích lũy", Canh = Canh.KhachHang, Tao = () => new UcKhachHang() };
            _trang[mnuSanPham] = new MucTrang { PhuDe = "Các loại trà, dạng trà và quy cách đóng gói", Canh = Canh.SanPham, Tao = () => new UcSanPham() };
            _trang[mnuNhapHang] = new MucTrang { PhuDe = "Nhập trà từ vườn, cập nhật tồn kho", Canh = Canh.NhapHang, Tao = () => new UcNhapHang() };
            _trang[mnuDanhMuc] = new MucTrang { PhuDe = "Loại trà và nhà cung cấp", Canh = Canh.DanhMuc, Tao = () => new UcDanhMuc() };
            _trang[mnuThongKe] = new MucTrang { PhuDe = "Doanh thu, trà bán chạy, hàng sắp hết", Canh = Canh.ThongKe, Tao = () => new UcThongKe() };
            _trang[mnuTaiKhoan] = new MucTrang { PhuDe = "Quản lý nhân viên và phân quyền", Canh = Canh.TaiKhoan, Tao = () => new UcTaiKhoan() };

            // Phân quyền: nhân viên không thấy các mục quản trị, cũng không đổi được mật khẩu
            bool admin = PhienDangNhap.LaQuanTri;
            mnuNhapHang.Visible = admin;
            mnuDanhMuc.Visible = admin;
            nhomQuanTri.Visible = admin;
            mnuThongKe.Visible = admin;
            mnuTaiKhoan.Visible = admin;
            if (!admin)
            {
                lnkDoiMatKhau.Visible = false;
                lnkDangXuat.Left = lnkDoiMatKhau.Left;
            }
            flowMenu_Resize(null, EventArgs.Empty);
        }

        private void FrmMain_Shown(object sender, EventArgs e) => mnu_Click(mnuBanHang, EventArgs.Empty);

        // Mục menu luôn rộng bằng khung menu
        private void flowMenu_Resize(object sender, EventArgs e)
        {
            foreach (Control c in flowMenu.Controls) c.Width = flowMenu.ClientSize.Width;
        }

        // ------------------------------------------------------------ mở trang
        private void mnu_Click(object sender, EventArgs e)
        {
            NutMenu n = (NutMenu)sender;
            if (!_trang.TryGetValue(n, out MucTrang m)) return;
            foreach (NutMenu x in _trang.Keys) x.DangChon = false;
            n.DangChon = true;
            HienThi(n.Text, m);
        }

        private void HienThi(string ten, MucTrang m)
        {
            try
            {
                SuspendLayout();
                foreach (Control c in pnlTrang.Controls.Cast<Control>().ToList())
                {
                    pnlTrang.Controls.Remove(c);
                    c.Dispose();
                }
                bannerTrang.TieuDe = ten;
                bannerTrang.PhuDe = m.PhuDe;
                bannerTrang.Canh = m.Canh;

                UserControl uc = m.Tao();
                uc.Dock = DockStyle.Fill;
                pnlTrang.Controls.Add(uc);
            }
            catch (Exception ex)
            {
                UI.Loi(ex);
            }
            finally
            {
                ResumeLayout();
            }
        }

        // ------------------------------------------------------------ liên kết chân menu
        private void lnk_MouseEnter(object sender, EventArgs e) => ((Label)sender).ForeColor = Color.White;
        private void lnk_MouseLeave(object sender, EventArgs e) => ((Label)sender).ForeColor = Color.FromArgb(149, 200, 170);

        private void lnkDoiMatKhau_Click(object sender, EventArgs e)
        {
            string[] kq = FrmHoi.Hoi("Đổi mật khẩu",
                ("Mật khẩu hiện tại:", "", true),
                ("Mật khẩu mới:", "", true),
                ("Nhập lại mật khẩu mới:", "", true));
            if (kq == null) return;

            try
            {
                if (kq[1] != kq[2]) throw new BusinessException("Mật khẩu mới nhập lại không khớp.");
                new TaiKhoanBUS().DoiMatKhau(PhienDangNhap.HienTai.MaTK, kq[0], kq[1]);
                UI.ThongBao("Đổi mật khẩu thành công.");
            }
            catch (Exception ex) { UI.Loi(ex); }
        }

        private void lnkDangXuat_Click(object sender, EventArgs e)
        {
            if (!UI.XacNhan("Bạn có chắc muốn đăng xuất?")) return;
            PhienDangNhap.HienTai = null;
            DangXuat = true;
            Close();
        }
    }
}
