namespace GUI.Controls
{
    partial class UcTaiKhoan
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
            this.tlpGoc = new System.Windows.Forms.TableLayoutPanel();
            this.theDanhSach = new GUI.TheTra();
            this.dgvTaiKhoan = new GUI.LuoiTra();
            this.colMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVaiTro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.theThongTin = new GUI.TheTra();
            this.pnlCuon = new System.Windows.Forms.Panel();
            this.tlpForm = new System.Windows.Forms.TableLayoutPanel();
            this.lblNhanTxtUser = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblNhanTxtPass = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.lblNhanTxtTen = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblNhanCboVaiTro = new System.Windows.Forms.Label();
            this.cboVaiTro = new System.Windows.Forms.ComboBox();
            this.lblNhanChkHoatDong = new System.Windows.Forms.Label();
            this.chkHoatDong = new System.Windows.Forms.CheckBox();
            this.btnThem = new GUI.NutTra();
            this.btnSua = new GUI.NutTra();
            this.btnDatLaiMk = new GUI.NutTra();
            this.btnMoi = new GUI.NutTra();
            this.btnXoa = new GUI.NutTra();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiKhoan)).BeginInit();
            this.tlpGoc.SuspendLayout();
            this.theDanhSach.SuspendLayout();
            this.theThongTin.SuspendLayout();
            this.pnlCuon.SuspendLayout();
            this.tlpForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpGoc
            // 
            this.tlpGoc.ColumnCount = 2;
            this.tlpGoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpGoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpGoc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpGoc.RowCount = 1;
            this.tlpGoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpGoc.Size = new System.Drawing.Size(1100, 560);
            this.tlpGoc.TabIndex = 0;
            this.tlpGoc.Name = "tlpGoc";
            // 
            // theDanhSach
            // 
            this.theDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theDanhSach.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.theDanhSach.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.theDanhSach.Size = new System.Drawing.Size(400, 300);
            this.theDanhSach.TieuDe = "Danh sách tài khoản";
            this.theDanhSach.TabIndex = 0;
            this.theDanhSach.Name = "theDanhSach";
            // 
            // dgvTaiKhoan
            // 
            this.dgvTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTaiKhoan.Size = new System.Drawing.Size(400, 300);
            this.dgvTaiKhoan.TabIndex = 0;
            this.dgvTaiKhoan.Name = "dgvTaiKhoan";
            this.dgvTaiKhoan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMa,
            this.colUser,
            this.colHoTen,
            this.colVaiTro,
            this.colTrangThai});
            // 
            // colMa
            // 
            this.colMa.DataPropertyName = "MaTK";
            this.colMa.FillWeight = 8F;
            this.colMa.HeaderText = "Mã";
            this.colMa.MinimumWidth = 6;
            this.colMa.Name = "colMa";
            this.colMa.ReadOnly = true;
            this.colMa.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colUser
            // 
            this.colUser.DataPropertyName = "TenDangNhap";
            this.colUser.FillWeight = 26F;
            this.colUser.HeaderText = "Tên đăng nhập";
            this.colUser.MinimumWidth = 6;
            this.colUser.Name = "colUser";
            this.colUser.ReadOnly = true;
            this.colUser.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colHoTen
            // 
            this.colHoTen.DataPropertyName = "HoTen";
            this.colHoTen.FillWeight = 32F;
            this.colHoTen.HeaderText = "Họ tên";
            this.colHoTen.MinimumWidth = 6;
            this.colHoTen.Name = "colHoTen";
            this.colHoTen.ReadOnly = true;
            this.colHoTen.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colVaiTro
            // 
            this.colVaiTro.DataPropertyName = "TenVaiTro";
            this.colVaiTro.FillWeight = 17F;
            this.colVaiTro.HeaderText = "Vai trò";
            this.colVaiTro.MinimumWidth = 6;
            this.colVaiTro.Name = "colVaiTro";
            this.colVaiTro.ReadOnly = true;
            this.colVaiTro.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTrangThai
            // 
            this.colTrangThai.DataPropertyName = "TenTrangThai";
            this.colTrangThai.FillWeight = 17F;
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.MinimumWidth = 6;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            this.colTrangThai.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dgvTaiKhoan.SelectionChanged += new System.EventHandler(this.dgvTaiKhoan_SelectionChanged);
            // 
            // theThongTin
            // 
            this.theThongTin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theThongTin.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.theThongTin.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.theThongTin.Size = new System.Drawing.Size(400, 300);
            this.theThongTin.TieuDe = "Thông tin tài khoản";
            this.theThongTin.TabIndex = 1;
            this.theThongTin.Name = "theThongTin";
            // 
            // pnlCuon
            // 
            this.pnlCuon.AutoScroll = true;
            this.pnlCuon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCuon.Size = new System.Drawing.Size(300, 300);
            this.pnlCuon.TabIndex = 0;
            this.pnlCuon.Name = "pnlCuon";
            // 
            // tlpForm
            // 
            this.tlpForm.ColumnCount = 2;
            this.tlpForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpForm.RowCount = 11;
            this.tlpForm.AutoSize = true;
            this.tlpForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpForm.Location = new System.Drawing.Point(0, 0);
            this.tlpForm.Size = new System.Drawing.Size(380, 300);
            this.tlpForm.TabIndex = 0;
            this.tlpForm.Name = "tlpForm";
            // 
            // lblNhanTxtUser
            // 
            this.lblNhanTxtUser.AutoSize = true;
            this.lblNhanTxtUser.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTxtUser.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanTxtUser.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanTxtUser.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanTxtUser.Text = "Tên đăng nhập";
            this.lblNhanTxtUser.TabIndex = 0;
            this.lblNhanTxtUser.Name = "lblNhanTxtUser";
            // 
            // txtUser
            // 
            this.txtUser.Size = new System.Drawing.Size(200, 27);
            this.txtUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUser.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.txtUser.TabIndex = 1;
            this.txtUser.Name = "txtUser";
            // 
            // lblNhanTxtPass
            // 
            this.lblNhanTxtPass.AutoSize = true;
            this.lblNhanTxtPass.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTxtPass.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanTxtPass.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanTxtPass.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanTxtPass.Text = "Mật khẩu (chỉ nhập khi thêm mới)";
            this.lblNhanTxtPass.TabIndex = 2;
            this.lblNhanTxtPass.Name = "lblNhanTxtPass";
            // 
            // txtPass
            // 
            this.txtPass.Size = new System.Drawing.Size(200, 27);
            this.txtPass.UseSystemPasswordChar = true;
            this.txtPass.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPass.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.txtPass.TabIndex = 3;
            this.txtPass.Name = "txtPass";
            // 
            // lblNhanTxtTen
            // 
            this.lblNhanTxtTen.AutoSize = true;
            this.lblNhanTxtTen.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTxtTen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanTxtTen.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanTxtTen.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanTxtTen.Text = "Họ và tên";
            this.lblNhanTxtTen.TabIndex = 4;
            this.lblNhanTxtTen.Name = "lblNhanTxtTen";
            // 
            // txtTen
            // 
            this.txtTen.Size = new System.Drawing.Size(200, 27);
            this.txtTen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTen.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.txtTen.TabIndex = 5;
            this.txtTen.Name = "txtTen";
            // 
            // lblNhanCboVaiTro
            // 
            this.lblNhanCboVaiTro.AutoSize = true;
            this.lblNhanCboVaiTro.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanCboVaiTro.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanCboVaiTro.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanCboVaiTro.Margin = new System.Windows.Forms.Padding(0, 0, 5, 4);
            this.lblNhanCboVaiTro.Text = "Vai trò";
            this.lblNhanCboVaiTro.TabIndex = 6;
            this.lblNhanCboVaiTro.Name = "lblNhanCboVaiTro";
            // 
            // cboVaiTro
            // 
            this.cboVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVaiTro.FormattingEnabled = true;
            this.cboVaiTro.Size = new System.Drawing.Size(200, 28);
            this.cboVaiTro.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboVaiTro.Margin = new System.Windows.Forms.Padding(0, 0, 5, 12);
            this.cboVaiTro.TabIndex = 7;
            this.cboVaiTro.Name = "cboVaiTro";
            this.cboVaiTro.Items.AddRange(new object[] {"Nhân viên", "Quản lý", "Chủ cửa hàng"});
            // 
            // lblNhanChkHoatDong
            // 
            this.lblNhanChkHoatDong.AutoSize = true;
            this.lblNhanChkHoatDong.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanChkHoatDong.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanChkHoatDong.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanChkHoatDong.Margin = new System.Windows.Forms.Padding(5, 0, 0, 4);
            this.lblNhanChkHoatDong.Text = "Trạng thái";
            this.lblNhanChkHoatDong.TabIndex = 8;
            this.lblNhanChkHoatDong.Name = "lblNhanChkHoatDong";
            // 
            // chkHoatDong
            // 
            this.chkHoatDong.AutoSize = false;
            this.chkHoatDong.Checked = true;
            this.chkHoatDong.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHoatDong.Size = new System.Drawing.Size(150, 29);
            this.chkHoatDong.Text = "Đang hoạt động";
            this.chkHoatDong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.chkHoatDong.UseVisualStyleBackColor = true;
            this.chkHoatDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.chkHoatDong.Margin = new System.Windows.Forms.Padding(5, 0, 0, 12);
            this.chkHoatDong.TabIndex = 9;
            this.chkHoatDong.Name = "chkHoatDong";
            // 
            // btnThem
            // 
            this.btnThem.Mau = System.Drawing.Color.FromArgb(77, 124, 15);
            this.btnThem.Size = new System.Drawing.Size(110, 40);
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThem.Margin = new System.Windows.Forms.Padding(0, 0, 5, 10);
            this.btnThem.TabIndex = 10;
            this.btnThem.Name = "btnThem";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Mau = System.Drawing.Color.FromArgb(45, 106, 79);
            this.btnSua.Size = new System.Drawing.Size(110, 40);
            this.btnSua.Text = "Cập nhật";
            this.btnSua.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSua.Margin = new System.Windows.Forms.Padding(5, 0, 0, 10);
            this.btnSua.TabIndex = 11;
            this.btnSua.Name = "btnSua";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnDatLaiMk
            // 
            this.btnDatLaiMk.Mau = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnDatLaiMk.Size = new System.Drawing.Size(110, 40);
            this.btnDatLaiMk.Text = "Đặt lại mật khẩu";
            this.btnDatLaiMk.VienChay = true;
            this.btnDatLaiMk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDatLaiMk.Margin = new System.Windows.Forms.Padding(0, 0, 5, 10);
            this.btnDatLaiMk.TabIndex = 12;
            this.btnDatLaiMk.Name = "btnDatLaiMk";
            this.btnDatLaiMk.Click += new System.EventHandler(this.btnDatLaiMk_Click);
            // 
            // btnMoi
            // 
            this.btnMoi.Mau = System.Drawing.Color.FromArgb(107, 114, 128);
            this.btnMoi.Size = new System.Drawing.Size(110, 40);
            this.btnMoi.Text = "Nhập lại";
            this.btnMoi.VienChay = true;
            this.btnMoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMoi.Margin = new System.Windows.Forms.Padding(5, 0, 0, 10);
            this.btnMoi.TabIndex = 13;
            this.btnMoi.Name = "btnMoi";
            this.btnMoi.Click += new System.EventHandler(this.btnMoi_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Mau = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnXoa.Size = new System.Drawing.Size(110, 40);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.VienChay = true;
            this.btnXoa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXoa.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnXoa.TabIndex = 14;
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.tlpGoc.Controls.Add(this.theDanhSach, 0, 0);
            this.tlpGoc.Controls.Add(this.theThongTin, 1, 0);
            this.theDanhSach.Controls.Add(this.dgvTaiKhoan);
            this.theThongTin.Controls.Add(this.pnlCuon);
            this.pnlCuon.Controls.Add(this.tlpForm);
            this.tlpForm.Controls.Add(this.lblNhanTxtUser, 0, 0);
            this.tlpForm.SetColumnSpan(this.lblNhanTxtUser, 2);
            this.tlpForm.Controls.Add(this.txtUser, 0, 1);
            this.tlpForm.SetColumnSpan(this.txtUser, 2);
            this.tlpForm.Controls.Add(this.lblNhanTxtPass, 0, 2);
            this.tlpForm.SetColumnSpan(this.lblNhanTxtPass, 2);
            this.tlpForm.Controls.Add(this.txtPass, 0, 3);
            this.tlpForm.SetColumnSpan(this.txtPass, 2);
            this.tlpForm.Controls.Add(this.lblNhanTxtTen, 0, 4);
            this.tlpForm.SetColumnSpan(this.lblNhanTxtTen, 2);
            this.tlpForm.Controls.Add(this.txtTen, 0, 5);
            this.tlpForm.SetColumnSpan(this.txtTen, 2);
            this.tlpForm.Controls.Add(this.lblNhanCboVaiTro, 0, 6);
            this.tlpForm.Controls.Add(this.cboVaiTro, 0, 7);
            this.tlpForm.Controls.Add(this.lblNhanChkHoatDong, 1, 6);
            this.tlpForm.Controls.Add(this.chkHoatDong, 1, 7);
            this.tlpForm.Controls.Add(this.btnThem, 0, 8);
            this.tlpForm.Controls.Add(this.btnSua, 1, 8);
            this.tlpForm.Controls.Add(this.btnDatLaiMk, 0, 9);
            this.tlpForm.Controls.Add(this.btnMoi, 1, 9);
            this.tlpForm.Controls.Add(this.btnXoa, 0, 10);
            this.tlpForm.SetColumnSpan(this.btnXoa, 2);
            // 
            // UcTaiKhoan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Size = new System.Drawing.Size(1100, 560);
            this.Controls.Add(this.tlpGoc);
            this.Name = "UcTaiKhoan";
            this.tlpForm.ResumeLayout(false);
            this.tlpForm.PerformLayout();
            this.pnlCuon.ResumeLayout(false);
            this.pnlCuon.PerformLayout();
            this.theThongTin.ResumeLayout(false);
            this.theThongTin.PerformLayout();
            this.theDanhSach.ResumeLayout(false);
            this.theDanhSach.PerformLayout();
            this.tlpGoc.ResumeLayout(false);
            this.tlpGoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiKhoan)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpGoc;
        private GUI.TheTra theDanhSach;
        private GUI.LuoiTra dgvTaiKhoan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVaiTro;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private GUI.TheTra theThongTin;
        private System.Windows.Forms.Panel pnlCuon;
        private System.Windows.Forms.TableLayoutPanel tlpForm;
        private System.Windows.Forms.Label lblNhanTxtUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblNhanTxtPass;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Label lblNhanTxtTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblNhanCboVaiTro;
        private System.Windows.Forms.ComboBox cboVaiTro;
        private System.Windows.Forms.Label lblNhanChkHoatDong;
        private System.Windows.Forms.CheckBox chkHoatDong;
        private GUI.NutTra btnThem;
        private GUI.NutTra btnSua;
        private GUI.NutTra btnDatLaiMk;
        private GUI.NutTra btnMoi;
        private GUI.NutTra btnXoa;
    }
}
