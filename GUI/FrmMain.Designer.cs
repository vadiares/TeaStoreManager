namespace GUI
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.pnlTrang = new System.Windows.Forms.Panel();
            this.bannerTrang = new GUI.BannerTrang();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.flowMenu = new GUI.KhungMenu();
            this.nhomBanHang = new System.Windows.Forms.Label();
            this.mnuBanHang = new GUI.NutMenu();
            this.mnuHoaDon = new GUI.NutMenu();
            this.mnuKhachHang = new GUI.NutMenu();
            this.nhomKhoHang = new System.Windows.Forms.Label();
            this.mnuSanPham = new GUI.NutMenu();
            this.mnuNhapHang = new GUI.NutMenu();
            this.mnuDanhMuc = new GUI.NutMenu();
            this.nhomQuanTri = new System.Windows.Forms.Label();
            this.mnuThongKe = new GUI.NutMenu();
            this.mnuTaiKhoan = new GUI.NutMenu();
            this.pnlChan = new System.Windows.Forms.Panel();
            this.lblTenNguoi = new System.Windows.Forms.Label();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.lnkDoiMatKhau = new System.Windows.Forms.Label();
            this.lnkDangXuat = new System.Windows.Forms.Label();
            this.pnlVach = new System.Windows.Forms.Panel();
            this.logo = new GUI.LogoTra();
            this.pnlNoiDung.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.flowMenu.SuspendLayout();
            this.pnlChan.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlNoiDung
            // 
            this.pnlNoiDung.BackColor = System.Drawing.Color.FromArgb(240, 247, 241);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.pnlNoiDung.Size = new System.Drawing.Size(1128, 800);
            this.pnlNoiDung.TabIndex = 0;
            this.pnlNoiDung.Name = "pnlNoiDung";
            // 
            // pnlTrang
            // 
            this.pnlTrang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrang.Size = new System.Drawing.Size(1088, 656);
            this.pnlTrang.TabIndex = 0;
            this.pnlTrang.Name = "pnlTrang";
            // 
            // bannerTrang
            // 
            this.bannerTrang.Canh = GUI.Canh.BanHang;
            this.bannerTrang.Dock = System.Windows.Forms.DockStyle.Top;
            this.bannerTrang.PhuDe = "Chọn trà, lên đơn, thu tiền";
            this.bannerTrang.Size = new System.Drawing.Size(1088, 124);
            this.bannerTrang.TieuDe = "Bán hàng";
            this.bannerTrang.TabIndex = 1;
            this.bannerTrang.Name = "bannerTrang";
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Size = new System.Drawing.Size(232, 800);
            this.pnlMenu.TabIndex = 1;
            this.pnlMenu.Name = "pnlMenu";
            // 
            // flowMenu
            // 
            this.flowMenu.BackColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.flowMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowMenu.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.flowMenu.Size = new System.Drawing.Size(232, 612);
            this.flowMenu.WrapContents = false;
            this.flowMenu.TabIndex = 0;
            this.flowMenu.Name = "flowMenu";
            this.flowMenu.Resize += new System.EventHandler(this.flowMenu_Resize);
            // 
            // nhomBanHang
            // 
            this.nhomBanHang.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.nhomBanHang.ForeColor = System.Drawing.Color.FromArgb(116, 168, 140);
            this.nhomBanHang.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.nhomBanHang.Padding = new System.Windows.Forms.Padding(28, 12, 0, 0);
            this.nhomBanHang.Size = new System.Drawing.Size(232, 34);
            this.nhomBanHang.Text = "BÁN HÀNG";
            this.nhomBanHang.TabIndex = 0;
            this.nhomBanHang.Name = "nhomBanHang";
            // 
            // mnuBanHang
            // 
            this.mnuBanHang.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.mnuBanHang.Size = new System.Drawing.Size(232, 44);
            this.mnuBanHang.Text = "Bán hàng";
            this.mnuBanHang.DangChon = true;
            this.mnuBanHang.TabIndex = 1;
            this.mnuBanHang.Name = "mnuBanHang";
            this.mnuBanHang.Click += new System.EventHandler(this.mnu_Click);
            // 
            // mnuHoaDon
            // 
            this.mnuHoaDon.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.mnuHoaDon.Size = new System.Drawing.Size(232, 44);
            this.mnuHoaDon.Text = "Hóa đơn";
            this.mnuHoaDon.TabIndex = 2;
            this.mnuHoaDon.Name = "mnuHoaDon";
            this.mnuHoaDon.Click += new System.EventHandler(this.mnu_Click);
            // 
            // mnuKhachHang
            // 
            this.mnuKhachHang.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.mnuKhachHang.Size = new System.Drawing.Size(232, 44);
            this.mnuKhachHang.Text = "Khách hàng";
            this.mnuKhachHang.TabIndex = 3;
            this.mnuKhachHang.Name = "mnuKhachHang";
            this.mnuKhachHang.Click += new System.EventHandler(this.mnu_Click);
            // 
            // nhomKhoHang
            // 
            this.nhomKhoHang.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.nhomKhoHang.ForeColor = System.Drawing.Color.FromArgb(116, 168, 140);
            this.nhomKhoHang.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.nhomKhoHang.Padding = new System.Windows.Forms.Padding(28, 12, 0, 0);
            this.nhomKhoHang.Size = new System.Drawing.Size(232, 34);
            this.nhomKhoHang.Text = "KHO HÀNG";
            this.nhomKhoHang.TabIndex = 4;
            this.nhomKhoHang.Name = "nhomKhoHang";
            // 
            // mnuSanPham
            // 
            this.mnuSanPham.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.mnuSanPham.Size = new System.Drawing.Size(232, 44);
            this.mnuSanPham.Text = "Sản phẩm";
            this.mnuSanPham.TabIndex = 5;
            this.mnuSanPham.Name = "mnuSanPham";
            this.mnuSanPham.Click += new System.EventHandler(this.mnu_Click);
            // 
            // mnuNhapHang
            // 
            this.mnuNhapHang.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.mnuNhapHang.Size = new System.Drawing.Size(232, 44);
            this.mnuNhapHang.Text = "Nhập hàng";
            this.mnuNhapHang.TabIndex = 6;
            this.mnuNhapHang.Name = "mnuNhapHang";
            this.mnuNhapHang.Click += new System.EventHandler(this.mnu_Click);
            // 
            // mnuDanhMuc
            // 
            this.mnuDanhMuc.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.mnuDanhMuc.Size = new System.Drawing.Size(232, 44);
            this.mnuDanhMuc.Text = "Danh mục";
            this.mnuDanhMuc.TabIndex = 7;
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Click += new System.EventHandler(this.mnu_Click);
            // 
            // nhomQuanTri
            // 
            this.nhomQuanTri.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.nhomQuanTri.ForeColor = System.Drawing.Color.FromArgb(116, 168, 140);
            this.nhomQuanTri.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.nhomQuanTri.Padding = new System.Windows.Forms.Padding(28, 12, 0, 0);
            this.nhomQuanTri.Size = new System.Drawing.Size(232, 34);
            this.nhomQuanTri.Text = "QUẢN TRỊ";
            this.nhomQuanTri.TabIndex = 8;
            this.nhomQuanTri.Name = "nhomQuanTri";
            // 
            // mnuThongKe
            // 
            this.mnuThongKe.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.mnuThongKe.Size = new System.Drawing.Size(232, 44);
            this.mnuThongKe.Text = "Thống kê";
            this.mnuThongKe.TabIndex = 9;
            this.mnuThongKe.Name = "mnuThongKe";
            this.mnuThongKe.Click += new System.EventHandler(this.mnu_Click);
            // 
            // mnuTaiKhoan
            // 
            this.mnuTaiKhoan.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.mnuTaiKhoan.Size = new System.Drawing.Size(232, 44);
            this.mnuTaiKhoan.Text = "Tài khoản";
            this.mnuTaiKhoan.TabIndex = 10;
            this.mnuTaiKhoan.Name = "mnuTaiKhoan";
            this.mnuTaiKhoan.Click += new System.EventHandler(this.mnu_Click);
            // 
            // pnlChan
            // 
            this.pnlChan.BackColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.pnlChan.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChan.Size = new System.Drawing.Size(232, 104);
            this.pnlChan.TabIndex = 1;
            this.pnlChan.Name = "pnlChan";
            // 
            // lblTenNguoi
            // 
            this.lblTenNguoi.AutoEllipsis = true;
            this.lblTenNguoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTenNguoi.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblTenNguoi.Location = new System.Drawing.Point(28, 16);
            this.lblTenNguoi.Size = new System.Drawing.Size(192, 24);
            this.lblTenNguoi.Text = "Họ tên";
            this.lblTenNguoi.TabIndex = 0;
            this.lblTenNguoi.Name = "lblTenNguoi";
            // 
            // lblVaiTro
            // 
            this.lblVaiTro.ForeColor = System.Drawing.Color.FromArgb(149, 200, 170);
            this.lblVaiTro.Location = new System.Drawing.Point(28, 40);
            this.lblVaiTro.Size = new System.Drawing.Size(192, 22);
            this.lblVaiTro.Text = "Vai trò";
            this.lblVaiTro.TabIndex = 1;
            this.lblVaiTro.Name = "lblVaiTro";
            // 
            // lnkDoiMatKhau
            // 
            this.lnkDoiMatKhau.AutoSize = true;
            this.lnkDoiMatKhau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkDoiMatKhau.ForeColor = System.Drawing.Color.FromArgb(149, 200, 170);
            this.lnkDoiMatKhau.Location = new System.Drawing.Point(28, 70);
            this.lnkDoiMatKhau.Size = new System.Drawing.Size(94, 19);
            this.lnkDoiMatKhau.Text = "Đổi mật khẩu";
            this.lnkDoiMatKhau.TabIndex = 2;
            this.lnkDoiMatKhau.Name = "lnkDoiMatKhau";
            this.lnkDoiMatKhau.Click += new System.EventHandler(this.lnkDoiMatKhau_Click);
            this.lnkDoiMatKhau.MouseEnter += new System.EventHandler(this.lnk_MouseEnter);
            this.lnkDoiMatKhau.MouseLeave += new System.EventHandler(this.lnk_MouseLeave);
            // 
            // lnkDangXuat
            // 
            this.lnkDangXuat.AutoSize = true;
            this.lnkDangXuat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkDangXuat.ForeColor = System.Drawing.Color.FromArgb(149, 200, 170);
            this.lnkDangXuat.Location = new System.Drawing.Point(150, 70);
            this.lnkDangXuat.Size = new System.Drawing.Size(68, 19);
            this.lnkDangXuat.Text = "Đăng xuất";
            this.lnkDangXuat.TabIndex = 3;
            this.lnkDangXuat.Name = "lnkDangXuat";
            this.lnkDangXuat.Click += new System.EventHandler(this.lnkDangXuat_Click);
            this.lnkDangXuat.MouseEnter += new System.EventHandler(this.lnk_MouseEnter);
            this.lnkDangXuat.MouseLeave += new System.EventHandler(this.lnk_MouseLeave);
            // 
            // pnlVach
            // 
            this.pnlVach.BackColor = System.Drawing.Color.FromArgb(38, 88, 66);
            this.pnlVach.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlVach.Size = new System.Drawing.Size(232, 1);
            this.pnlVach.TabIndex = 4;
            this.pnlVach.Name = "pnlVach";
            // 
            // logo
            // 
            this.logo.Dock = System.Windows.Forms.DockStyle.Top;
            this.logo.Size = new System.Drawing.Size(232, 84);
            this.logo.TabStop = false;
            this.logo.TabIndex = 2;
            this.logo.Name = "logo";
            this.pnlNoiDung.Controls.Add(this.pnlTrang);
            this.pnlNoiDung.Controls.Add(this.bannerTrang);
            this.pnlMenu.Controls.Add(this.flowMenu);
            this.pnlMenu.Controls.Add(this.pnlChan);
            this.pnlMenu.Controls.Add(this.logo);
            this.flowMenu.Controls.Add(this.nhomBanHang);
            this.flowMenu.Controls.Add(this.mnuBanHang);
            this.flowMenu.Controls.Add(this.mnuHoaDon);
            this.flowMenu.Controls.Add(this.mnuKhachHang);
            this.flowMenu.Controls.Add(this.nhomKhoHang);
            this.flowMenu.Controls.Add(this.mnuSanPham);
            this.flowMenu.Controls.Add(this.mnuNhapHang);
            this.flowMenu.Controls.Add(this.mnuDanhMuc);
            this.flowMenu.Controls.Add(this.nhomQuanTri);
            this.flowMenu.Controls.Add(this.mnuThongKe);
            this.flowMenu.Controls.Add(this.mnuTaiKhoan);
            this.pnlChan.Controls.Add(this.lblTenNguoi);
            this.pnlChan.Controls.Add(this.lblVaiTro);
            this.pnlChan.Controls.Add(this.lnkDoiMatKhau);
            this.pnlChan.Controls.Add(this.lnkDangXuat);
            this.pnlChan.Controls.Add(this.pnlVach);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1360, 800);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.MinimumSize = new System.Drawing.Size(1180, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý cửa hàng trà";
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlMenu);
            this.Name = "FrmMain";
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.Shown += new System.EventHandler(this.FrmMain_Shown);
            this.pnlChan.ResumeLayout(false);
            this.pnlChan.PerformLayout();
            this.flowMenu.ResumeLayout(false);
            this.pnlMenu.ResumeLayout(false);
            this.pnlMenu.PerformLayout();
            this.pnlNoiDung.ResumeLayout(false);
            this.pnlNoiDung.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlNoiDung;
        private System.Windows.Forms.Panel pnlTrang;
        private GUI.BannerTrang bannerTrang;
        private System.Windows.Forms.Panel pnlMenu;
        private GUI.KhungMenu flowMenu;
        private System.Windows.Forms.Label nhomBanHang;
        private GUI.NutMenu mnuBanHang;
        private GUI.NutMenu mnuHoaDon;
        private GUI.NutMenu mnuKhachHang;
        private System.Windows.Forms.Label nhomKhoHang;
        private GUI.NutMenu mnuSanPham;
        private GUI.NutMenu mnuNhapHang;
        private GUI.NutMenu mnuDanhMuc;
        private System.Windows.Forms.Label nhomQuanTri;
        private GUI.NutMenu mnuThongKe;
        private GUI.NutMenu mnuTaiKhoan;
        private System.Windows.Forms.Panel pnlChan;
        private System.Windows.Forms.Label lblTenNguoi;
        private System.Windows.Forms.Label lblVaiTro;
        private System.Windows.Forms.Label lnkDoiMatKhau;
        private System.Windows.Forms.Label lnkDangXuat;
        private System.Windows.Forms.Panel pnlVach;
        private GUI.LogoTra logo;
    }
}
