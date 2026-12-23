namespace GUI.Controls
{
    partial class UcKhachHang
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpGoc = new System.Windows.Forms.TableLayoutPanel();
            this.theDanhSach = new GUI.TheTra();
            this.tlpTim = new System.Windows.Forms.TableLayoutPanel();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.btnTim = new GUI.NutTra();
            this.dgvKhach = new GUI.LuoiTra();
            this.colMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSdt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiaChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.theThongTin = new GUI.TheTra();
            this.pnlCuon = new System.Windows.Forms.Panel();
            this.tlpForm = new System.Windows.Forms.TableLayoutPanel();
            this.lblNhanTxtTen = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblNhanTxtSdt = new System.Windows.Forms.Label();
            this.txtSdt = new System.Windows.Forms.TextBox();
            this.lblNhanTxtDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblNhanLblDiem = new System.Windows.Forms.Label();
            this.lblDiem = new System.Windows.Forms.Label();
            this.btnThem = new GUI.NutTra();
            this.btnSua = new GUI.NutTra();
            this.btnMoi = new GUI.NutTra();
            this.btnXoa = new GUI.NutTra();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhach)).BeginInit();
            this.tlpGoc.SuspendLayout();
            this.theDanhSach.SuspendLayout();
            this.tlpTim.SuspendLayout();
            this.theThongTin.SuspendLayout();
            this.pnlCuon.SuspendLayout();
            this.tlpForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpGoc
            // 
            this.tlpGoc.ColumnCount = 2;
            this.tlpGoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tlpGoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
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
            this.theDanhSach.TieuDe = "Danh sách khách hàng";
            this.theDanhSach.TabIndex = 0;
            this.theDanhSach.Name = "theDanhSach";
            // 
            // tlpTim
            // 
            this.tlpTim.ColumnCount = 2;
            this.tlpTim.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTim.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpTim.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpTim.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tlpTim.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTim.RowCount = 3;
            this.tlpTim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTim.Size = new System.Drawing.Size(400, 300);
            this.tlpTim.TabIndex = 0;
            this.tlpTim.Name = "tlpTim";
            // 
            // txtTim
            // 
            this.txtTim.Size = new System.Drawing.Size(200, 27);
            this.txtTim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTim.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtTim.PlaceholderText = "Tìm theo tên hoặc số điện thoại...";
            this.txtTim.TabIndex = 0;
            this.txtTim.Name = "txtTim";
            this.txtTim.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTim_KeyDown);
            // 
            // btnTim
            // 
            this.btnTim.Mau = System.Drawing.Color.FromArgb(45, 106, 79);
            this.btnTim.Size = new System.Drawing.Size(110, 40);
            this.btnTim.Text = "Tìm";
            this.btnTim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTim.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnTim.TabIndex = 1;
            this.btnTim.Name = "btnTim";
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // dgvKhach
            // 
            this.dgvKhach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKhach.Size = new System.Drawing.Size(400, 300);
            this.dgvKhach.TabIndex = 2;
            this.dgvKhach.Name = "dgvKhach";
            this.dgvKhach.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMa,
            this.colHoTen,
            this.colSdt,
            this.colDiaChi,
            this.colDiem});
            // 
            // colMa
            // 
            this.colMa.DataPropertyName = "MaKH";
            this.colMa.FillWeight = 8F;
            this.colMa.HeaderText = "Mã";
            this.colMa.MinimumWidth = 6;
            this.colMa.Name = "colMa";
            this.colMa.ReadOnly = true;
            this.colMa.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colHoTen
            // 
            this.colHoTen.DataPropertyName = "HoTen";
            this.colHoTen.FillWeight = 30F;
            this.colHoTen.HeaderText = "Họ tên";
            this.colHoTen.MinimumWidth = 6;
            this.colHoTen.Name = "colHoTen";
            this.colHoTen.ReadOnly = true;
            this.colHoTen.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSdt
            // 
            this.colSdt.DataPropertyName = "SDT";
            this.colSdt.FillWeight = 18F;
            this.colSdt.HeaderText = "SĐT";
            this.colSdt.MinimumWidth = 6;
            this.colSdt.Name = "colSdt";
            this.colSdt.ReadOnly = true;
            this.colSdt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDiaChi
            // 
            this.colDiaChi.DataPropertyName = "DiaChi";
            this.colDiaChi.FillWeight = 34F;
            this.colDiaChi.HeaderText = "Địa chỉ";
            this.colDiaChi.MinimumWidth = 6;
            this.colDiaChi.Name = "colDiaChi";
            this.colDiaChi.ReadOnly = true;
            this.colDiaChi.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDiem
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "N0";
            this.colDiem.DefaultCellStyle = dataGridViewCellStyle1;
            this.colDiem.DataPropertyName = "DiemTichLuy";
            this.colDiem.FillWeight = 10F;
            this.colDiem.HeaderText = "Điểm";
            this.colDiem.MinimumWidth = 6;
            this.colDiem.Name = "colDiem";
            this.colDiem.ReadOnly = true;
            this.colDiem.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dgvKhach.SelectionChanged += new System.EventHandler(this.dgvKhach_SelectionChanged);
            // 
            // theThongTin
            // 
            this.theThongTin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theThongTin.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.theThongTin.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.theThongTin.Size = new System.Drawing.Size(400, 300);
            this.theThongTin.TieuDe = "Thông tin khách hàng";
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
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpForm.RowCount = 10;
            this.tlpForm.AutoSize = true;
            this.tlpForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpForm.Location = new System.Drawing.Point(0, 0);
            this.tlpForm.Size = new System.Drawing.Size(380, 300);
            this.tlpForm.TabIndex = 0;
            this.tlpForm.Name = "tlpForm";
            // 
            // lblNhanTxtTen
            // 
            this.lblNhanTxtTen.AutoSize = true;
            this.lblNhanTxtTen.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTxtTen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanTxtTen.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanTxtTen.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanTxtTen.Text = "Họ và tên";
            this.lblNhanTxtTen.TabIndex = 0;
            this.lblNhanTxtTen.Name = "lblNhanTxtTen";
            // 
            // txtTen
            // 
            this.txtTen.Size = new System.Drawing.Size(200, 27);
            this.txtTen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTen.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.txtTen.TabIndex = 1;
            this.txtTen.Name = "txtTen";
            // 
            // lblNhanTxtSdt
            // 
            this.lblNhanTxtSdt.AutoSize = true;
            this.lblNhanTxtSdt.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTxtSdt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanTxtSdt.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanTxtSdt.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanTxtSdt.Text = "Số điện thoại";
            this.lblNhanTxtSdt.TabIndex = 2;
            this.lblNhanTxtSdt.Name = "lblNhanTxtSdt";
            // 
            // txtSdt
            // 
            this.txtSdt.Size = new System.Drawing.Size(200, 27);
            this.txtSdt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSdt.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.txtSdt.TabIndex = 3;
            this.txtSdt.Name = "txtSdt";
            // 
            // lblNhanTxtDiaChi
            // 
            this.lblNhanTxtDiaChi.AutoSize = true;
            this.lblNhanTxtDiaChi.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTxtDiaChi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanTxtDiaChi.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanTxtDiaChi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanTxtDiaChi.Text = "Địa chỉ";
            this.lblNhanTxtDiaChi.TabIndex = 4;
            this.lblNhanTxtDiaChi.Name = "lblNhanTxtDiaChi";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Size = new System.Drawing.Size(200, 27);
            this.txtDiaChi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDiaChi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.txtDiaChi.TabIndex = 5;
            this.txtDiaChi.Name = "txtDiaChi";
            // 
            // lblNhanLblDiem
            // 
            this.lblNhanLblDiem.AutoSize = true;
            this.lblNhanLblDiem.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanLblDiem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanLblDiem.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanLblDiem.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanLblDiem.Text = "Điểm tích lũy";
            this.lblNhanLblDiem.TabIndex = 6;
            this.lblNhanLblDiem.Name = "lblNhanLblDiem";
            // 
            // lblDiem
            // 
            this.lblDiem.AutoSize = false;
            this.lblDiem.BackColor = System.Drawing.Color.FromArgb(240, 247, 241);
            this.lblDiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDiem.ForeColor = System.Drawing.Color.FromArgb(45, 106, 79);
            this.lblDiem.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblDiem.Size = new System.Drawing.Size(200, 40);
            this.lblDiem.Text = "0";
            this.lblDiem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDiem.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.lblDiem.TabIndex = 7;
            this.lblDiem.Name = "lblDiem";
            // 
            // btnThem
            // 
            this.btnThem.Mau = System.Drawing.Color.FromArgb(77, 124, 15);
            this.btnThem.Size = new System.Drawing.Size(110, 40);
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThem.Margin = new System.Windows.Forms.Padding(0, 0, 5, 10);
            this.btnThem.TabIndex = 8;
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
            this.btnSua.TabIndex = 9;
            this.btnSua.Name = "btnSua";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnMoi
            // 
            this.btnMoi.Mau = System.Drawing.Color.FromArgb(107, 114, 128);
            this.btnMoi.Size = new System.Drawing.Size(110, 40);
            this.btnMoi.Text = "Nhập lại";
            this.btnMoi.VienChay = true;
            this.btnMoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMoi.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnMoi.TabIndex = 10;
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
            this.btnXoa.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnXoa.TabIndex = 11;
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.tlpGoc.Controls.Add(this.theDanhSach, 0, 0);
            this.tlpGoc.Controls.Add(this.theThongTin, 1, 0);
            this.theDanhSach.Controls.Add(this.tlpTim);
            this.tlpTim.Controls.Add(this.txtTim, 0, 0);
            this.tlpTim.Controls.Add(this.btnTim, 1, 0);
            this.tlpTim.Controls.Add(this.dgvKhach, 0, 2);
            this.tlpTim.SetColumnSpan(this.dgvKhach, 2);
            this.theThongTin.Controls.Add(this.pnlCuon);
            this.pnlCuon.Controls.Add(this.tlpForm);
            this.tlpForm.Controls.Add(this.lblNhanTxtTen, 0, 0);
            this.tlpForm.SetColumnSpan(this.lblNhanTxtTen, 2);
            this.tlpForm.Controls.Add(this.txtTen, 0, 1);
            this.tlpForm.SetColumnSpan(this.txtTen, 2);
            this.tlpForm.Controls.Add(this.lblNhanTxtSdt, 0, 2);
            this.tlpForm.SetColumnSpan(this.lblNhanTxtSdt, 2);
            this.tlpForm.Controls.Add(this.txtSdt, 0, 3);
            this.tlpForm.SetColumnSpan(this.txtSdt, 2);
            this.tlpForm.Controls.Add(this.lblNhanTxtDiaChi, 0, 4);
            this.tlpForm.SetColumnSpan(this.lblNhanTxtDiaChi, 2);
            this.tlpForm.Controls.Add(this.txtDiaChi, 0, 5);
            this.tlpForm.SetColumnSpan(this.txtDiaChi, 2);
            this.tlpForm.Controls.Add(this.lblNhanLblDiem, 0, 6);
            this.tlpForm.SetColumnSpan(this.lblNhanLblDiem, 2);
            this.tlpForm.Controls.Add(this.lblDiem, 0, 7);
            this.tlpForm.SetColumnSpan(this.lblDiem, 2);
            this.tlpForm.Controls.Add(this.btnThem, 0, 8);
            this.tlpForm.Controls.Add(this.btnSua, 1, 8);
            this.tlpForm.Controls.Add(this.btnMoi, 0, 9);
            this.tlpForm.Controls.Add(this.btnXoa, 1, 9);
            // 
            // UcKhachHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Size = new System.Drawing.Size(1100, 560);
            this.Controls.Add(this.tlpGoc);
            this.Name = "UcKhachHang";
            this.tlpForm.ResumeLayout(false);
            this.tlpForm.PerformLayout();
            this.pnlCuon.ResumeLayout(false);
            this.pnlCuon.PerformLayout();
            this.theThongTin.ResumeLayout(false);
            this.theThongTin.PerformLayout();
            this.tlpTim.ResumeLayout(false);
            this.tlpTim.PerformLayout();
            this.theDanhSach.ResumeLayout(false);
            this.theDanhSach.PerformLayout();
            this.tlpGoc.ResumeLayout(false);
            this.tlpGoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhach)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpGoc;
        private GUI.TheTra theDanhSach;
        private System.Windows.Forms.TableLayoutPanel tlpTim;
        private System.Windows.Forms.TextBox txtTim;
        private GUI.NutTra btnTim;
        private GUI.LuoiTra dgvKhach;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSdt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiaChi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiem;
        private GUI.TheTra theThongTin;
        private System.Windows.Forms.Panel pnlCuon;
        private System.Windows.Forms.TableLayoutPanel tlpForm;
        private System.Windows.Forms.Label lblNhanTxtTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblNhanTxtSdt;
        private System.Windows.Forms.TextBox txtSdt;
        private System.Windows.Forms.Label lblNhanTxtDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblNhanLblDiem;
        private System.Windows.Forms.Label lblDiem;
        private GUI.NutTra btnThem;
        private GUI.NutTra btnSua;
        private GUI.NutTra btnMoi;
        private GUI.NutTra btnXoa;
    }
}
