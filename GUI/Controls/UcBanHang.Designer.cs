namespace GUI.Controls
{
    partial class UcBanHang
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpGoc = new System.Windows.Forms.TableLayoutPanel();
            this.theSp = new GUI.TheTra();
            this.dgvSp = new GUI.LuoiTra();
            this.colSpTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSpQuyCach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSpDang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSpGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSpTon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tlpThem = new System.Windows.Forms.TableLayoutPanel();
            this.picAnh = new System.Windows.Forms.PictureBox();
            this.tlpThemPhai = new System.Windows.Forms.TableLayoutPanel();
            this.lblNhanSl = new System.Windows.Forms.Label();
            this.nudSl = new System.Windows.Forms.NumericUpDown();
            this.btnThemGio = new GUI.NutTra();
            this.lblGoiY = new System.Windows.Forms.Label();
            this.tlpTim = new System.Windows.Forms.TableLayoutPanel();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.chkConHang = new System.Windows.Forms.CheckBox();
            this.btnTim = new GUI.NutTra();
            this.theGio = new GUI.TheTra();
            this.pnlGio = new System.Windows.Forms.Panel();
            this.dgvGio = new GUI.LuoiTra();
            this.colGioSp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioSl = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tlpDuoi = new System.Windows.Forms.TableLayoutPanel();
            this.tlpNutGio = new System.Windows.Forms.TableLayoutPanel();
            this.btnTang = new GUI.NutTra();
            this.btnGiam = new GUI.NutTra();
            this.btnXoaDong = new GUI.NutTra();
            this.btnXoaGio = new GUI.NutTra();
            this.lblNhanTongHang = new System.Windows.Forms.Label();
            this.lblTongHang = new System.Windows.Forms.Label();
            this.lblNhanTienGiam = new System.Windows.Forms.Label();
            this.nudGiam = new System.Windows.Forms.NumericUpDown();
            this.lblTienGiam = new System.Windows.Forms.Label();
            this.lblNhanTienVat = new System.Windows.Forms.Label();
            this.nudVat = new System.Windows.Forms.NumericUpDown();
            this.lblTienVat = new System.Windows.Forms.Label();
            this.lblNhanThanhToan = new System.Windows.Forms.Label();
            this.lblTongTt = new System.Windows.Forms.Label();
            this.lblNhanKhachDua = new System.Windows.Forms.Label();
            this.txtKhachDua = new System.Windows.Forms.TextBox();
            this.lblNhanTienThua = new System.Windows.Forms.Label();
            this.lblTienThua = new System.Windows.Forms.Label();
            this.lblNhanGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.btnThanhToan = new GUI.NutTra();
            this.tlpKhach = new System.Windows.Forms.TableLayoutPanel();
            this.lblNhanSdt = new System.Windows.Forms.Label();
            this.txtSdt = new System.Windows.Forms.TextBox();
            this.btnTimKhach = new GUI.NutTra();
            this.btnKhachLe = new GUI.NutTra();
            this.lblKh = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGio)).BeginInit();
            this.tlpGoc.SuspendLayout();
            this.theSp.SuspendLayout();
            this.tlpThem.SuspendLayout();
            this.tlpThemPhai.SuspendLayout();
            this.tlpTim.SuspendLayout();
            this.theGio.SuspendLayout();
            this.pnlGio.SuspendLayout();
            this.tlpDuoi.SuspendLayout();
            this.tlpNutGio.SuspendLayout();
            this.tlpKhach.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpGoc
            // 
            this.tlpGoc.ColumnCount = 2;
            this.tlpGoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 57F));
            this.tlpGoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 43F));
            this.tlpGoc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpGoc.RowCount = 1;
            this.tlpGoc.Size = new System.Drawing.Size(1100, 560);
            this.tlpGoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpGoc.TabIndex = 0;
            this.tlpGoc.Name = "tlpGoc";
            // 
            // theSp
            // 
            this.theSp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theSp.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.theSp.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.theSp.Size = new System.Drawing.Size(400, 300);
            this.theSp.TieuDe = "Chọn sản phẩm";
            this.theSp.TabIndex = 0;
            this.theSp.Name = "theSp";
            // 
            // dgvSp
            // 
            this.dgvSp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSp.Size = new System.Drawing.Size(400, 300);
            this.dgvSp.TabIndex = 0;
            this.dgvSp.Name = "dgvSp";
            this.dgvSp.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSpTen,
            this.colSpQuyCach,
            this.colSpDang,
            this.colSpGia,
            this.colSpTon});
            // 
            // colSpTen
            // 
            this.colSpTen.DataPropertyName = "TenSP";
            this.colSpTen.FillWeight = 42F;
            this.colSpTen.HeaderText = "Sản phẩm";
            this.colSpTen.MinimumWidth = 6;
            this.colSpTen.Name = "colSpTen";
            this.colSpTen.ReadOnly = true;
            this.colSpTen.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSpQuyCach
            // 
            this.colSpQuyCach.DataPropertyName = "QuyCach";
            this.colSpQuyCach.FillWeight = 10F;
            this.colSpQuyCach.HeaderText = "Quy cách";
            this.colSpQuyCach.MinimumWidth = 6;
            this.colSpQuyCach.Name = "colSpQuyCach";
            this.colSpQuyCach.ReadOnly = true;
            this.colSpQuyCach.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSpDang
            // 
            this.colSpDang.DataPropertyName = "Dang";
            this.colSpDang.FillWeight = 18F;
            this.colSpDang.HeaderText = "Dạng";
            this.colSpDang.MinimumWidth = 6;
            this.colSpDang.Name = "colSpDang";
            this.colSpDang.ReadOnly = true;
            this.colSpDang.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSpGia
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "N0";
            this.colSpGia.DefaultCellStyle = dataGridViewCellStyle1;
            this.colSpGia.DataPropertyName = "GiaBan";
            this.colSpGia.FillWeight = 20F;
            this.colSpGia.HeaderText = "Giá bán";
            this.colSpGia.MinimumWidth = 6;
            this.colSpGia.Name = "colSpGia";
            this.colSpGia.ReadOnly = true;
            this.colSpGia.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSpTon
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N0";
            this.colSpTon.DefaultCellStyle = dataGridViewCellStyle2;
            this.colSpTon.DataPropertyName = "TonKho";
            this.colSpTon.FillWeight = 10F;
            this.colSpTon.HeaderText = "Tồn";
            this.colSpTon.MinimumWidth = 6;
            this.colSpTon.Name = "colSpTon";
            this.colSpTon.ReadOnly = true;
            this.colSpTon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dgvSp.SelectionChanged += new System.EventHandler(this.dgvSp_SelectionChanged);
            this.dgvSp.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSp_CellDoubleClick);
            // 
            // tlpThem
            // 
            this.tlpThem.ColumnCount = 2;
            this.tlpThem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            this.tlpThem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpThem.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpThem.RowCount = 1;
            this.tlpThem.Size = new System.Drawing.Size(500, 130);
            this.tlpThem.AutoSize = true;
            this.tlpThem.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlpThem.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.tlpThem.TabIndex = 1;
            this.tlpThem.Name = "tlpThem";
            // 
            // picAnh
            // 
            this.picAnh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.picAnh.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.picAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnh.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.picAnh.Size = new System.Drawing.Size(110, 110);
            this.picAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAnh.TabStop = false;
            this.picAnh.TabIndex = 0;
            this.picAnh.Name = "picAnh";
            // 
            // tlpThemPhai
            // 
            this.tlpThemPhai.ColumnCount = 2;
            this.tlpThemPhai.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpThemPhai.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpThemPhai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpThemPhai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpThemPhai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpThemPhai.RowCount = 3;
            this.tlpThemPhai.Size = new System.Drawing.Size(300, 110);
            this.tlpThemPhai.AutoSize = true;
            this.tlpThemPhai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpThemPhai.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.tlpThemPhai.TabIndex = 1;
            this.tlpThemPhai.Name = "tlpThemPhai";
            // 
            // lblNhanSl
            // 
            this.lblNhanSl.AutoSize = true;
            this.lblNhanSl.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanSl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanSl.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanSl.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanSl.Text = "Số lượng";
            this.lblNhanSl.TabIndex = 0;
            this.lblNhanSl.Name = "lblNhanSl";
            // 
            // nudSl
            // 
            this.nudSl.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.nudSl.Maximum = new decimal(new int[] {1000, 0, 0, 0});
            this.nudSl.ThousandsSeparator = true;
            this.nudSl.Size = new System.Drawing.Size(90, 27);
            this.nudSl.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudSl.Value = new decimal(new int[] {1, 0, 0, 0});
            this.nudSl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudSl.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.nudSl.TabIndex = 1;
            this.nudSl.Name = "nudSl";
            // 
            // btnThemGio
            // 
            this.btnThemGio.Mau = System.Drawing.Color.FromArgb(77, 124, 15);
            this.btnThemGio.Size = new System.Drawing.Size(160, 36);
            this.btnThemGio.Text = "Thêm vào giỏ  >>";
            this.btnThemGio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThemGio.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnThemGio.TabIndex = 2;
            this.btnThemGio.Name = "btnThemGio";
            this.btnThemGio.Click += new System.EventHandler(this.btnThemGio_Click);
            // 
            // lblGoiY
            // 
            this.lblGoiY.AutoSize = true;
            this.lblGoiY.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblGoiY.Text = "Nhấp đúp vào dòng để thêm nhanh 1 sản phẩm";
            this.lblGoiY.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblGoiY.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGoiY.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.lblGoiY.TabIndex = 3;
            this.lblGoiY.Name = "lblGoiY";
            // 
            // tlpTim
            // 
            this.tlpTim.ColumnCount = 3;
            this.tlpTim.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTim.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tlpTim.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpTim.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpTim.RowCount = 1;
            this.tlpTim.Size = new System.Drawing.Size(500, 50);
            this.tlpTim.AutoSize = true;
            this.tlpTim.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpTim.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.tlpTim.TabIndex = 2;
            this.tlpTim.Name = "tlpTim";
            // 
            // txtTim
            // 
            this.txtTim.Size = new System.Drawing.Size(200, 27);
            this.txtTim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTim.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtTim.PlaceholderText = "Tìm theo tên sản phẩm...";
            this.txtTim.TabIndex = 0;
            this.txtTim.Name = "txtTim";
            this.txtTim.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTim_KeyDown);
            // 
            // chkConHang
            // 
            this.chkConHang.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkConHang.AutoSize = true;
            this.chkConHang.Checked = true;
            this.chkConHang.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkConHang.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.chkConHang.Size = new System.Drawing.Size(150, 27);
            this.chkConHang.Text = "Chỉ hàng còn tồn";
            this.chkConHang.UseVisualStyleBackColor = true;
            this.chkConHang.TabIndex = 1;
            this.chkConHang.Name = "chkConHang";
            // 
            // btnTim
            // 
            this.btnTim.Mau = System.Drawing.Color.FromArgb(45, 106, 79);
            this.btnTim.Size = new System.Drawing.Size(110, 40);
            this.btnTim.Text = "Tìm";
            this.btnTim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTim.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnTim.TabIndex = 2;
            this.btnTim.Name = "btnTim";
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // theGio
            // 
            this.theGio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theGio.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.theGio.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.theGio.Size = new System.Drawing.Size(400, 300);
            this.theGio.TieuDe = "Giỏ hàng";
            this.theGio.TabIndex = 1;
            this.theGio.Name = "theGio";
            // 
            // pnlGio
            // 
            this.pnlGio.AutoScroll = true;
            this.pnlGio.AutoScrollMinSize = new System.Drawing.Size(0, 600);
            this.pnlGio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGio.Size = new System.Drawing.Size(400, 500);
            this.pnlGio.TabIndex = 0;
            this.pnlGio.Name = "pnlGio";
            // 
            // dgvGio
            // 
            this.dgvGio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGio.Size = new System.Drawing.Size(400, 300);
            this.dgvGio.TabIndex = 0;
            this.dgvGio.Name = "dgvGio";
            this.dgvGio.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colGioSp,
            this.colGioSl,
            this.colGioGia,
            this.colGioTien});
            // 
            // colGioSp
            // 
            this.colGioSp.DataPropertyName = "TenHienThi";
            this.colGioSp.FillWeight = 46F;
            this.colGioSp.HeaderText = "Sản phẩm";
            this.colGioSp.MinimumWidth = 6;
            this.colGioSp.Name = "colGioSp";
            this.colGioSp.ReadOnly = true;
            this.colGioSp.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colGioSl
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N0";
            this.colGioSl.DefaultCellStyle = dataGridViewCellStyle3;
            this.colGioSl.DataPropertyName = "SoLuong";
            this.colGioSl.FillWeight = 10F;
            this.colGioSl.HeaderText = "SL";
            this.colGioSl.MinimumWidth = 6;
            this.colGioSl.Name = "colGioSl";
            this.colGioSl.ReadOnly = true;
            this.colGioSl.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colGioGia
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N0";
            this.colGioGia.DefaultCellStyle = dataGridViewCellStyle4;
            this.colGioGia.DataPropertyName = "DonGia";
            this.colGioGia.FillWeight = 20F;
            this.colGioGia.HeaderText = "Đơn giá";
            this.colGioGia.MinimumWidth = 6;
            this.colGioGia.Name = "colGioGia";
            this.colGioGia.ReadOnly = true;
            this.colGioGia.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colGioTien
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N0";
            this.colGioTien.DefaultCellStyle = dataGridViewCellStyle5;
            this.colGioTien.DataPropertyName = "ThanhTien";
            this.colGioTien.FillWeight = 24F;
            this.colGioTien.HeaderText = "Thành tiền";
            this.colGioTien.MinimumWidth = 6;
            this.colGioTien.Name = "colGioTien";
            this.colGioTien.ReadOnly = true;
            this.colGioTien.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // tlpDuoi
            // 
            this.tlpDuoi.ColumnCount = 3;
            this.tlpDuoi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            this.tlpDuoi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tlpDuoi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDuoi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpDuoi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpDuoi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpDuoi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpDuoi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpDuoi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpDuoi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpDuoi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpDuoi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tlpDuoi.RowCount = 9;
            this.tlpDuoi.Size = new System.Drawing.Size(400, 330);
            this.tlpDuoi.AutoSize = true;
            this.tlpDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlpDuoi.TabIndex = 1;
            this.tlpDuoi.Name = "tlpDuoi";
            // 
            // tlpNutGio
            // 
            this.tlpNutGio.ColumnCount = 4;
            this.tlpNutGio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpNutGio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpNutGio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpNutGio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpNutGio.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpNutGio.RowCount = 1;
            this.tlpNutGio.Size = new System.Drawing.Size(400, 40);
            this.tlpNutGio.AutoSize = true;
            this.tlpNutGio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpNutGio.Margin = new System.Windows.Forms.Padding(0, 6, 0, 8);
            this.tlpNutGio.TabIndex = 0;
            this.tlpNutGio.Name = "tlpNutGio";
            // 
            // btnTang
            // 
            this.btnTang.Mau = System.Drawing.Color.FromArgb(77, 124, 15);
            this.btnTang.Size = new System.Drawing.Size(110, 40);
            this.btnTang.Text = "+ 1";
            this.btnTang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTang.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnTang.TabIndex = 0;
            this.btnTang.Name = "btnTang";
            this.btnTang.Click += new System.EventHandler(this.btnTang_Click);
            // 
            // btnGiam
            // 
            this.btnGiam.Mau = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnGiam.Size = new System.Drawing.Size(110, 40);
            this.btnGiam.Text = "- 1";
            this.btnGiam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGiam.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnGiam.TabIndex = 1;
            this.btnGiam.Name = "btnGiam";
            this.btnGiam.Click += new System.EventHandler(this.btnGiam_Click);
            // 
            // btnXoaDong
            // 
            this.btnXoaDong.Mau = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnXoaDong.Size = new System.Drawing.Size(110, 40);
            this.btnXoaDong.Text = "Xóa dòng";
            this.btnXoaDong.VienChay = true;
            this.btnXoaDong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXoaDong.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnXoaDong.TabIndex = 2;
            this.btnXoaDong.Name = "btnXoaDong";
            this.btnXoaDong.Click += new System.EventHandler(this.btnXoaDong_Click);
            // 
            // btnXoaGio
            // 
            this.btnXoaGio.Mau = System.Drawing.Color.FromArgb(107, 114, 128);
            this.btnXoaGio.Size = new System.Drawing.Size(110, 40);
            this.btnXoaGio.Text = "Xóa giỏ";
            this.btnXoaGio.VienChay = true;
            this.btnXoaGio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXoaGio.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnXoaGio.TabIndex = 3;
            this.btnXoaGio.Name = "btnXoaGio";
            this.btnXoaGio.Click += new System.EventHandler(this.btnXoaGio_Click);
            // 
            // lblNhanTongHang
            // 
            this.lblNhanTongHang.AutoSize = true;
            this.lblNhanTongHang.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTongHang.Text = "Tiền hàng";
            this.lblNhanTongHang.TabIndex = 1;
            this.lblNhanTongHang.Name = "lblNhanTongHang";
            // 
            // lblTongHang
            // 
            this.lblTongHang.AutoSize = true;
            this.lblTongHang.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblTongHang.Text = "0 đ";
            this.lblTongHang.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTongHang.TabIndex = 2;
            this.lblTongHang.Name = "lblTongHang";
            // 
            // lblNhanTienGiam
            // 
            this.lblNhanTienGiam.AutoSize = true;
            this.lblNhanTienGiam.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTienGiam.Text = "Giảm giá (%)";
            this.lblNhanTienGiam.TabIndex = 3;
            this.lblNhanTienGiam.Name = "lblNhanTienGiam";
            // 
            // nudGiam
            // 
            this.nudGiam.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.nudGiam.Maximum = new decimal(new int[] {100, 0, 0, 0});
            this.nudGiam.ThousandsSeparator = true;
            this.nudGiam.Size = new System.Drawing.Size(80, 27);
            this.nudGiam.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudGiam.DecimalPlaces = 1;
            this.nudGiam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudGiam.Margin = new System.Windows.Forms.Padding(0, 3, 10, 3);
            this.nudGiam.TabIndex = 4;
            this.nudGiam.Name = "nudGiam";
            // 
            // lblTienGiam
            // 
            this.lblTienGiam.AutoSize = true;
            this.lblTienGiam.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblTienGiam.Text = "- 0 đ";
            this.lblTienGiam.TabIndex = 5;
            this.lblTienGiam.Name = "lblTienGiam";
            // 
            // lblNhanTienVat
            // 
            this.lblNhanTienVat.AutoSize = true;
            this.lblNhanTienVat.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTienVat.Text = "VAT (%)";
            this.lblNhanTienVat.TabIndex = 6;
            this.lblNhanTienVat.Name = "lblNhanTienVat";
            // 
            // nudVat
            // 
            this.nudVat.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.nudVat.Maximum = new decimal(new int[] {100, 0, 0, 0});
            this.nudVat.ThousandsSeparator = true;
            this.nudVat.Size = new System.Drawing.Size(80, 27);
            this.nudVat.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudVat.DecimalPlaces = 1;
            this.nudVat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudVat.Margin = new System.Windows.Forms.Padding(0, 3, 10, 3);
            this.nudVat.TabIndex = 7;
            this.nudVat.Name = "nudVat";
            // 
            // lblTienVat
            // 
            this.lblTienVat.AutoSize = true;
            this.lblTienVat.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblTienVat.Text = "0 đ";
            this.lblTienVat.TabIndex = 8;
            this.lblTienVat.Name = "lblTienVat";
            // 
            // lblNhanThanhToan
            // 
            this.lblNhanThanhToan.AutoSize = true;
            this.lblNhanThanhToan.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanThanhToan.Text = "THANH TOÁN";
            this.lblNhanThanhToan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblNhanThanhToan.ForeColor = System.Drawing.Color.FromArgb(45, 106, 79);
            this.lblNhanThanhToan.TabIndex = 9;
            this.lblNhanThanhToan.Name = "lblNhanThanhToan";
            // 
            // lblTongTt
            // 
            this.lblTongTt.AutoSize = true;
            this.lblTongTt.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblTongTt.Text = "0 đ";
            this.lblTongTt.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTongTt.ForeColor = System.Drawing.Color.FromArgb(45, 106, 79);
            this.lblTongTt.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblTongTt.TabIndex = 10;
            this.lblTongTt.Name = "lblTongTt";
            // 
            // lblNhanKhachDua
            // 
            this.lblNhanKhachDua.AutoSize = true;
            this.lblNhanKhachDua.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanKhachDua.Text = "Khách đưa";
            this.lblNhanKhachDua.TabIndex = 11;
            this.lblNhanKhachDua.Name = "lblNhanKhachDua";
            // 
            // txtKhachDua
            // 
            this.txtKhachDua.Size = new System.Drawing.Size(200, 27);
            this.txtKhachDua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKhachDua.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtKhachDua.TabIndex = 12;
            this.txtKhachDua.Name = "txtKhachDua";
            this.txtKhachDua.TextChanged += new System.EventHandler(this.txtKhachDua_TextChanged);
            // 
            // lblNhanTienThua
            // 
            this.lblNhanTienThua.AutoSize = true;
            this.lblNhanTienThua.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTienThua.Text = "Tiền thừa";
            this.lblNhanTienThua.TabIndex = 13;
            this.lblNhanTienThua.Name = "lblNhanTienThua";
            // 
            // lblTienThua
            // 
            this.lblTienThua.AutoSize = true;
            this.lblTienThua.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblTienThua.Text = "0 đ";
            this.lblTienThua.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTienThua.TabIndex = 14;
            this.lblTienThua.Name = "lblTienThua";
            // 
            // lblNhanGhiChu
            // 
            this.lblNhanGhiChu.AutoSize = true;
            this.lblNhanGhiChu.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanGhiChu.Text = "Ghi chú";
            this.lblNhanGhiChu.TabIndex = 15;
            this.lblNhanGhiChu.Name = "lblNhanGhiChu";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Size = new System.Drawing.Size(200, 27);
            this.txtGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGhiChu.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtGhiChu.TabIndex = 16;
            this.txtGhiChu.Name = "txtGhiChu";
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.Mau = System.Drawing.Color.FromArgb(45, 106, 79);
            this.btnThanhToan.Size = new System.Drawing.Size(110, 40);
            this.btnThanhToan.Text = "THANH TOÁN & LƯU HÓA ĐƠN";
            this.btnThanhToan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThanhToan.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnThanhToan.TabIndex = 17;
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            // 
            // tlpKhach
            // 
            this.tlpKhach.ColumnCount = 3;
            this.tlpKhach.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKhach.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.tlpKhach.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpKhach.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpKhach.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpKhach.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpKhach.RowCount = 3;
            this.tlpKhach.Size = new System.Drawing.Size(400, 90);
            this.tlpKhach.AutoSize = true;
            this.tlpKhach.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpKhach.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tlpKhach.TabIndex = 2;
            this.tlpKhach.Name = "tlpKhach";
            // 
            // lblNhanSdt
            // 
            this.lblNhanSdt.AutoSize = true;
            this.lblNhanSdt.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanSdt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanSdt.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanSdt.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanSdt.Text = "SĐT khách";
            this.lblNhanSdt.TabIndex = 0;
            this.lblNhanSdt.Name = "lblNhanSdt";
            // 
            // txtSdt
            // 
            this.txtSdt.Size = new System.Drawing.Size(200, 27);
            this.txtSdt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSdt.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.txtSdt.TabIndex = 1;
            this.txtSdt.Name = "txtSdt";
            this.txtSdt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSdt_KeyDown);
            // 
            // btnTimKhach
            // 
            this.btnTimKhach.Mau = System.Drawing.Color.FromArgb(45, 106, 79);
            this.btnTimKhach.Size = new System.Drawing.Size(110, 40);
            this.btnTimKhach.Text = "Tìm";
            this.btnTimKhach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTimKhach.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnTimKhach.TabIndex = 2;
            this.btnTimKhach.Name = "btnTimKhach";
            this.btnTimKhach.Click += new System.EventHandler(this.btnTimKhach_Click);
            // 
            // btnKhachLe
            // 
            this.btnKhachLe.Mau = System.Drawing.Color.FromArgb(107, 114, 128);
            this.btnKhachLe.Size = new System.Drawing.Size(110, 40);
            this.btnKhachLe.Text = "Khách lẻ";
            this.btnKhachLe.VienChay = true;
            this.btnKhachLe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnKhachLe.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnKhachLe.TabIndex = 3;
            this.btnKhachLe.Name = "btnKhachLe";
            this.btnKhachLe.Click += new System.EventHandler(this.btnKhachLe_Click);
            // 
            // lblKh
            // 
            this.lblKh.AutoSize = true;
            this.lblKh.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblKh.Text = "Khách lẻ (không tích điểm)";
            this.lblKh.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.lblKh.ForeColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.lblKh.TabIndex = 4;
            this.lblKh.Name = "lblKh";
            this.tlpGoc.Controls.Add(this.theSp, 0, 0);
            this.tlpGoc.Controls.Add(this.theGio, 1, 0);
            this.theSp.Controls.Add(this.dgvSp);
            this.theSp.Controls.Add(this.tlpThem);
            this.theSp.Controls.Add(this.tlpTim);
            this.tlpThem.Controls.Add(this.picAnh, 0, 0);
            this.tlpThem.Controls.Add(this.tlpThemPhai, 1, 0);
            this.tlpThemPhai.Controls.Add(this.lblNhanSl, 0, 0);
            this.tlpThemPhai.Controls.Add(this.nudSl, 0, 1);
            this.tlpThemPhai.Controls.Add(this.btnThemGio, 1, 1);
            this.tlpThemPhai.Controls.Add(this.lblGoiY, 0, 2);
            this.tlpThemPhai.SetColumnSpan(this.lblGoiY, 2);
            this.tlpTim.Controls.Add(this.txtTim, 0, 0);
            this.tlpTim.Controls.Add(this.chkConHang, 1, 0);
            this.tlpTim.Controls.Add(this.btnTim, 2, 0);
            this.theGio.Controls.Add(this.pnlGio);
            this.pnlGio.Controls.Add(this.dgvGio);
            this.pnlGio.Controls.Add(this.tlpDuoi);
            this.pnlGio.Controls.Add(this.tlpKhach);
            this.tlpDuoi.Controls.Add(this.tlpNutGio, 0, 0);
            this.tlpDuoi.SetColumnSpan(this.tlpNutGio, 3);
            this.tlpDuoi.Controls.Add(this.lblNhanTongHang, 0, 1);
            this.tlpDuoi.Controls.Add(this.lblTongHang, 1, 1);
            this.tlpDuoi.SetColumnSpan(this.lblTongHang, 2);
            this.tlpDuoi.Controls.Add(this.lblNhanTienGiam, 0, 2);
            this.tlpDuoi.Controls.Add(this.nudGiam, 1, 2);
            this.tlpDuoi.Controls.Add(this.lblTienGiam, 2, 2);
            this.tlpDuoi.Controls.Add(this.lblNhanTienVat, 0, 3);
            this.tlpDuoi.Controls.Add(this.nudVat, 1, 3);
            this.tlpDuoi.Controls.Add(this.lblTienVat, 2, 3);
            this.tlpDuoi.Controls.Add(this.lblNhanThanhToan, 0, 4);
            this.tlpDuoi.Controls.Add(this.lblTongTt, 1, 4);
            this.tlpDuoi.SetColumnSpan(this.lblTongTt, 2);
            this.tlpDuoi.Controls.Add(this.lblNhanKhachDua, 0, 5);
            this.tlpDuoi.Controls.Add(this.txtKhachDua, 1, 5);
            this.tlpDuoi.SetColumnSpan(this.txtKhachDua, 2);
            this.tlpDuoi.Controls.Add(this.lblNhanTienThua, 0, 6);
            this.tlpDuoi.Controls.Add(this.lblTienThua, 1, 6);
            this.tlpDuoi.SetColumnSpan(this.lblTienThua, 2);
            this.tlpDuoi.Controls.Add(this.lblNhanGhiChu, 0, 7);
            this.tlpDuoi.Controls.Add(this.txtGhiChu, 1, 7);
            this.tlpDuoi.SetColumnSpan(this.txtGhiChu, 2);
            this.tlpDuoi.Controls.Add(this.btnThanhToan, 0, 8);
            this.tlpDuoi.SetColumnSpan(this.btnThanhToan, 3);
            this.tlpNutGio.Controls.Add(this.btnTang, 0, 0);
            this.tlpNutGio.Controls.Add(this.btnGiam, 1, 0);
            this.tlpNutGio.Controls.Add(this.btnXoaDong, 2, 0);
            this.tlpNutGio.Controls.Add(this.btnXoaGio, 3, 0);
            this.tlpKhach.Controls.Add(this.lblNhanSdt, 0, 0);
            this.tlpKhach.SetColumnSpan(this.lblNhanSdt, 3);
            this.tlpKhach.Controls.Add(this.txtSdt, 0, 1);
            this.tlpKhach.Controls.Add(this.btnTimKhach, 1, 1);
            this.tlpKhach.Controls.Add(this.btnKhachLe, 2, 1);
            this.tlpKhach.Controls.Add(this.lblKh, 0, 2);
            this.tlpKhach.SetColumnSpan(this.lblKh, 3);
            // 
            // UcBanHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Size = new System.Drawing.Size(1100, 560);
            this.Controls.Add(this.tlpGoc);
            this.Name = "UcBanHang";
            this.tlpKhach.ResumeLayout(false);
            this.tlpKhach.PerformLayout();
            this.tlpNutGio.ResumeLayout(false);
            this.tlpNutGio.PerformLayout();
            this.tlpDuoi.ResumeLayout(false);
            this.tlpDuoi.PerformLayout();
            this.pnlGio.ResumeLayout(false);
            this.pnlGio.PerformLayout();
            this.theGio.ResumeLayout(false);
            this.theGio.PerformLayout();
            this.tlpTim.ResumeLayout(false);
            this.tlpTim.PerformLayout();
            this.tlpThemPhai.ResumeLayout(false);
            this.tlpThemPhai.PerformLayout();
            this.tlpThem.ResumeLayout(false);
            this.tlpThem.PerformLayout();
            this.theSp.ResumeLayout(false);
            this.theSp.PerformLayout();
            this.tlpGoc.ResumeLayout(false);
            this.tlpGoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGio)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpGoc;
        private GUI.TheTra theSp;
        private GUI.LuoiTra dgvSp;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSpTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSpQuyCach;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSpDang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSpGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSpTon;
        private System.Windows.Forms.TableLayoutPanel tlpThem;
        private System.Windows.Forms.PictureBox picAnh;
        private System.Windows.Forms.TableLayoutPanel tlpThemPhai;
        private System.Windows.Forms.Label lblNhanSl;
        private System.Windows.Forms.NumericUpDown nudSl;
        private GUI.NutTra btnThemGio;
        private System.Windows.Forms.Label lblGoiY;
        private System.Windows.Forms.TableLayoutPanel tlpTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.CheckBox chkConHang;
        private GUI.NutTra btnTim;
        private GUI.TheTra theGio;
        private System.Windows.Forms.Panel pnlGio;
        private GUI.LuoiTra dgvGio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioSp;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioSl;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioTien;
        private System.Windows.Forms.TableLayoutPanel tlpDuoi;
        private System.Windows.Forms.TableLayoutPanel tlpNutGio;
        private GUI.NutTra btnTang;
        private GUI.NutTra btnGiam;
        private GUI.NutTra btnXoaDong;
        private GUI.NutTra btnXoaGio;
        private System.Windows.Forms.Label lblNhanTongHang;
        private System.Windows.Forms.Label lblTongHang;
        private System.Windows.Forms.Label lblNhanTienGiam;
        private System.Windows.Forms.NumericUpDown nudGiam;
        private System.Windows.Forms.Label lblTienGiam;
        private System.Windows.Forms.Label lblNhanTienVat;
        private System.Windows.Forms.NumericUpDown nudVat;
        private System.Windows.Forms.Label lblTienVat;
        private System.Windows.Forms.Label lblNhanThanhToan;
        private System.Windows.Forms.Label lblTongTt;
        private System.Windows.Forms.Label lblNhanKhachDua;
        private System.Windows.Forms.TextBox txtKhachDua;
        private System.Windows.Forms.Label lblNhanTienThua;
        private System.Windows.Forms.Label lblTienThua;
        private System.Windows.Forms.Label lblNhanGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private GUI.NutTra btnThanhToan;
        private System.Windows.Forms.TableLayoutPanel tlpKhach;
        private System.Windows.Forms.Label lblNhanSdt;
        private System.Windows.Forms.TextBox txtSdt;
        private GUI.NutTra btnTimKhach;
        private GUI.NutTra btnKhachLe;
        private System.Windows.Forms.Label lblKh;
    }
}
