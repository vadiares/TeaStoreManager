namespace GUI.Controls
{
    partial class UcSanPham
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
            this.tlpGoc = new System.Windows.Forms.TableLayoutPanel();
            this.tlpTrai = new System.Windows.Forms.TableLayoutPanel();
            this.theSanPham = new GUI.TheTra();
            this.tlpDs = new System.Windows.Forms.TableLayoutPanel();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.cboLoaiLoc = new System.Windows.Forms.ComboBox();
            this.btnTim = new GUI.NutTra();
            this.dgvSp = new GUI.LuoiTra();
            this.colSpMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSpTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSpLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSpXuatXu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSpTon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSpTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.theBienThe = new GUI.TheTra();
            this.dgvBt = new GUI.LuoiTra();
            this.colBtQuyCach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBtDang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBtGiaNhap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBtGiaBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBtTon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBtTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tlpBienThe = new System.Windows.Forms.TableLayoutPanel();
            this.lblNhanCboDang = new System.Windows.Forms.Label();
            this.cboDang = new System.Windows.Forms.ComboBox();
            this.lblNhanCboQuyCach = new System.Windows.Forms.Label();
            this.cboQuyCach = new System.Windows.Forms.ComboBox();
            this.lblNhanNudGiaNhap = new System.Windows.Forms.Label();
            this.nudGiaNhap = new System.Windows.Forms.NumericUpDown();
            this.lblNhanNudGiaBan = new System.Windows.Forms.Label();
            this.nudGiaBan = new System.Windows.Forms.NumericUpDown();
            this.lblNhanNudTon = new System.Windows.Forms.Label();
            this.nudTon = new System.Windows.Forms.NumericUpDown();
            this.btnThemBt = new GUI.NutTra();
            this.btnSuaBt = new GUI.NutTra();
            this.btnXoaBt = new GUI.NutTra();
            this.btnMoiBt = new GUI.NutTra();
            this.chkBt = new System.Windows.Forms.CheckBox();
            this.theThongTin = new GUI.TheTra();
            this.pnlCuon = new System.Windows.Forms.Panel();
            this.tlpForm = new System.Windows.Forms.TableLayoutPanel();
            this.lblNhanTxtTen = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblNhanCboLoai = new System.Windows.Forms.Label();
            this.cboLoai = new System.Windows.Forms.ComboBox();
            this.lblNhanTxtXuatXu = new System.Windows.Forms.Label();
            this.txtXuatXu = new System.Windows.Forms.TextBox();
            this.lblNhanTxtMoTa = new System.Windows.Forms.Label();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.tlpAnh = new System.Windows.Forms.TableLayoutPanel();
            this.picAnh = new System.Windows.Forms.PictureBox();
            this.tlpAnhPhai = new System.Windows.Forms.TableLayoutPanel();
            this.lblNhanTrangThai = new System.Windows.Forms.Label();
            this.chkBan = new System.Windows.Forms.CheckBox();
            this.btnChonAnh = new GUI.NutTra();
            this.btnBoAnh = new GUI.NutTra();
            this.btnThem = new GUI.NutTra();
            this.btnSua = new GUI.NutTra();
            this.btnMoi = new GUI.NutTra();
            this.btnXoa = new GUI.NutTra();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBt)).BeginInit();
            this.tlpGoc.SuspendLayout();
            this.tlpTrai.SuspendLayout();
            this.theSanPham.SuspendLayout();
            this.tlpDs.SuspendLayout();
            this.theBienThe.SuspendLayout();
            this.tlpBienThe.SuspendLayout();
            this.theThongTin.SuspendLayout();
            this.pnlCuon.SuspendLayout();
            this.tlpForm.SuspendLayout();
            this.tlpAnh.SuspendLayout();
            this.tlpAnhPhai.SuspendLayout();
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
            // tlpTrai
            // 
            this.tlpTrai.ColumnCount = 1;
            this.tlpTrai.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTrai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.tlpTrai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.tlpTrai.RowCount = 2;
            this.tlpTrai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTrai.Size = new System.Drawing.Size(600, 560);
            this.tlpTrai.TabIndex = 0;
            this.tlpTrai.Name = "tlpTrai";
            // 
            // theSanPham
            // 
            this.theSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theSanPham.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            this.theSanPham.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.theSanPham.Size = new System.Drawing.Size(400, 300);
            this.theSanPham.TieuDe = "Danh sách sản phẩm";
            this.theSanPham.TabIndex = 0;
            this.theSanPham.Name = "theSanPham";
            // 
            // tlpDs
            // 
            this.tlpDs.ColumnCount = 3;
            this.tlpDs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.tlpDs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpDs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpDs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tlpDs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDs.RowCount = 3;
            this.tlpDs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDs.Size = new System.Drawing.Size(400, 300);
            this.tlpDs.TabIndex = 0;
            this.tlpDs.Name = "tlpDs";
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
            // cboLoaiLoc
            // 
            this.cboLoaiLoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiLoc.FormattingEnabled = true;
            this.cboLoaiLoc.Size = new System.Drawing.Size(200, 28);
            this.cboLoaiLoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboLoaiLoc.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.cboLoaiLoc.TabIndex = 1;
            this.cboLoaiLoc.Name = "cboLoaiLoc";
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
            // dgvSp
            // 
            this.dgvSp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSp.Size = new System.Drawing.Size(400, 300);
            this.dgvSp.TabIndex = 3;
            this.dgvSp.Name = "dgvSp";
            this.dgvSp.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSpMa,
            this.colSpTen,
            this.colSpLoai,
            this.colSpXuatXu,
            this.colSpTon,
            this.colSpTrangThai});
            // 
            // colSpMa
            // 
            this.colSpMa.DataPropertyName = "MaSP";
            this.colSpMa.FillWeight = 8F;
            this.colSpMa.HeaderText = "Mã";
            this.colSpMa.MinimumWidth = 6;
            this.colSpMa.Name = "colSpMa";
            this.colSpMa.ReadOnly = true;
            this.colSpMa.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSpTen
            // 
            this.colSpTen.DataPropertyName = "TenSP";
            this.colSpTen.FillWeight = 38F;
            this.colSpTen.HeaderText = "Tên sản phẩm";
            this.colSpTen.MinimumWidth = 6;
            this.colSpTen.Name = "colSpTen";
            this.colSpTen.ReadOnly = true;
            this.colSpTen.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSpLoai
            // 
            this.colSpLoai.DataPropertyName = "TenLoai";
            this.colSpLoai.FillWeight = 17F;
            this.colSpLoai.HeaderText = "Loại";
            this.colSpLoai.MinimumWidth = 6;
            this.colSpLoai.Name = "colSpLoai";
            this.colSpLoai.ReadOnly = true;
            this.colSpLoai.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSpXuatXu
            // 
            this.colSpXuatXu.DataPropertyName = "XuatXu";
            this.colSpXuatXu.FillWeight = 17F;
            this.colSpXuatXu.HeaderText = "Xuất xứ";
            this.colSpXuatXu.MinimumWidth = 6;
            this.colSpXuatXu.Name = "colSpXuatXu";
            this.colSpXuatXu.ReadOnly = true;
            this.colSpXuatXu.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSpTon
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "N0";
            this.colSpTon.DefaultCellStyle = dataGridViewCellStyle1;
            this.colSpTon.DataPropertyName = "TongTon";
            this.colSpTon.FillWeight = 9F;
            this.colSpTon.HeaderText = "Tồn";
            this.colSpTon.MinimumWidth = 6;
            this.colSpTon.Name = "colSpTon";
            this.colSpTon.ReadOnly = true;
            this.colSpTon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSpTrangThai
            // 
            this.colSpTrangThai.DataPropertyName = "TenTrangThai";
            this.colSpTrangThai.FillWeight = 14F;
            this.colSpTrangThai.HeaderText = "Trạng thái";
            this.colSpTrangThai.MinimumWidth = 6;
            this.colSpTrangThai.Name = "colSpTrangThai";
            this.colSpTrangThai.ReadOnly = true;
            this.colSpTrangThai.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dgvSp.SelectionChanged += new System.EventHandler(this.dgvSp_SelectionChanged);
            // 
            // theBienThe
            // 
            this.theBienThe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theBienThe.Margin = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.theBienThe.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.theBienThe.Size = new System.Drawing.Size(400, 300);
            this.theBienThe.TieuDe = "Biến thể: dạng trà / quy cách";
            this.theBienThe.TabIndex = 1;
            this.theBienThe.Name = "theBienThe";
            // 
            // dgvBt
            // 
            this.dgvBt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBt.Size = new System.Drawing.Size(400, 300);
            this.dgvBt.TabIndex = 0;
            this.dgvBt.Name = "dgvBt";
            this.dgvBt.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBtQuyCach,
            this.colBtDang,
            this.colBtGiaNhap,
            this.colBtGiaBan,
            this.colBtTon,
            this.colBtTrangThai});
            // 
            // colBtQuyCach
            // 
            this.colBtQuyCach.DataPropertyName = "QuyCach";
            this.colBtQuyCach.FillWeight = 12F;
            this.colBtQuyCach.HeaderText = "Quy cách";
            this.colBtQuyCach.MinimumWidth = 6;
            this.colBtQuyCach.Name = "colBtQuyCach";
            this.colBtQuyCach.ReadOnly = true;
            this.colBtQuyCach.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colBtDang
            // 
            this.colBtDang.DataPropertyName = "Dang";
            this.colBtDang.FillWeight = 20F;
            this.colBtDang.HeaderText = "Dạng";
            this.colBtDang.MinimumWidth = 6;
            this.colBtDang.Name = "colBtDang";
            this.colBtDang.ReadOnly = true;
            this.colBtDang.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colBtGiaNhap
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N0";
            this.colBtGiaNhap.DefaultCellStyle = dataGridViewCellStyle2;
            this.colBtGiaNhap.DataPropertyName = "GiaNhap";
            this.colBtGiaNhap.FillWeight = 20F;
            this.colBtGiaNhap.HeaderText = "Giá nhập";
            this.colBtGiaNhap.MinimumWidth = 6;
            this.colBtGiaNhap.Name = "colBtGiaNhap";
            this.colBtGiaNhap.ReadOnly = true;
            this.colBtGiaNhap.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colBtGiaBan
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N0";
            this.colBtGiaBan.DefaultCellStyle = dataGridViewCellStyle3;
            this.colBtGiaBan.DataPropertyName = "GiaBan";
            this.colBtGiaBan.FillWeight = 20F;
            this.colBtGiaBan.HeaderText = "Giá bán";
            this.colBtGiaBan.MinimumWidth = 6;
            this.colBtGiaBan.Name = "colBtGiaBan";
            this.colBtGiaBan.ReadOnly = true;
            this.colBtGiaBan.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colBtTon
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N0";
            this.colBtTon.DefaultCellStyle = dataGridViewCellStyle4;
            this.colBtTon.DataPropertyName = "TonKho";
            this.colBtTon.FillWeight = 12F;
            this.colBtTon.HeaderText = "Tồn";
            this.colBtTon.MinimumWidth = 6;
            this.colBtTon.Name = "colBtTon";
            this.colBtTon.ReadOnly = true;
            this.colBtTon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colBtTrangThai
            // 
            this.colBtTrangThai.DataPropertyName = "TenTrangThai";
            this.colBtTrangThai.FillWeight = 16F;
            this.colBtTrangThai.HeaderText = "Trạng thái";
            this.colBtTrangThai.MinimumWidth = 6;
            this.colBtTrangThai.Name = "colBtTrangThai";
            this.colBtTrangThai.ReadOnly = true;
            this.colBtTrangThai.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dgvBt.SelectionChanged += new System.EventHandler(this.dgvBt_SelectionChanged);
            // 
            // tlpBienThe
            // 
            this.tlpBienThe.ColumnCount = 5;
            this.tlpBienThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpBienThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpBienThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpBienThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpBienThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpBienThe.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpBienThe.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpBienThe.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpBienThe.RowCount = 3;
            this.tlpBienThe.AutoSize = true;
            this.tlpBienThe.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlpBienThe.Size = new System.Drawing.Size(500, 150);
            this.tlpBienThe.TabIndex = 1;
            this.tlpBienThe.Name = "tlpBienThe";
            // 
            // lblNhanCboDang
            // 
            this.lblNhanCboDang.AutoSize = true;
            this.lblNhanCboDang.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanCboDang.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanCboDang.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanCboDang.Margin = new System.Windows.Forms.Padding(0, 0, 10, 4);
            this.lblNhanCboDang.Text = "Dạng trà";
            this.lblNhanCboDang.TabIndex = 0;
            this.lblNhanCboDang.Name = "lblNhanCboDang";
            // 
            // cboDang
            // 
            this.cboDang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cboDang.FormattingEnabled = true;
            this.cboDang.Size = new System.Drawing.Size(200, 28);
            this.cboDang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboDang.Margin = new System.Windows.Forms.Padding(0, 0, 10, 12);
            this.cboDang.TabIndex = 1;
            this.cboDang.Name = "cboDang";
            this.cboDang.Items.AddRange(new object[] {"Lá rời", "Túi lọc", "Bột hòa tan", "Búp sấy", "Hoa sấy"});
            // 
            // lblNhanCboQuyCach
            // 
            this.lblNhanCboQuyCach.AutoSize = true;
            this.lblNhanCboQuyCach.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanCboQuyCach.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanCboQuyCach.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanCboQuyCach.Margin = new System.Windows.Forms.Padding(0, 0, 10, 4);
            this.lblNhanCboQuyCach.Text = "Quy cách";
            this.lblNhanCboQuyCach.TabIndex = 2;
            this.lblNhanCboQuyCach.Name = "lblNhanCboQuyCach";
            // 
            // cboQuyCach
            // 
            this.cboQuyCach.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cboQuyCach.FormattingEnabled = true;
            this.cboQuyCach.Size = new System.Drawing.Size(200, 28);
            this.cboQuyCach.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboQuyCach.Margin = new System.Windows.Forms.Padding(0, 0, 10, 12);
            this.cboQuyCach.TabIndex = 3;
            this.cboQuyCach.Name = "cboQuyCach";
            this.cboQuyCach.Items.AddRange(new object[] {"50g", "100g", "200g", "250g", "500g", "1kg", "Hộp 20 gói", "Hộp 25 gói"});
            // 
            // lblNhanNudGiaNhap
            // 
            this.lblNhanNudGiaNhap.AutoSize = true;
            this.lblNhanNudGiaNhap.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanNudGiaNhap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanNudGiaNhap.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanNudGiaNhap.Margin = new System.Windows.Forms.Padding(0, 0, 10, 4);
            this.lblNhanNudGiaNhap.Text = "Giá nhập";
            this.lblNhanNudGiaNhap.TabIndex = 4;
            this.lblNhanNudGiaNhap.Name = "lblNhanNudGiaNhap";
            // 
            // nudGiaNhap
            // 
            this.nudGiaNhap.Maximum = new decimal(new int[] {100000000, 0, 0, 0});
            this.nudGiaNhap.ThousandsSeparator = true;
            this.nudGiaNhap.Size = new System.Drawing.Size(110, 27);
            this.nudGiaNhap.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudGiaNhap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudGiaNhap.Margin = new System.Windows.Forms.Padding(0, 0, 10, 12);
            this.nudGiaNhap.TabIndex = 5;
            this.nudGiaNhap.Name = "nudGiaNhap";
            // 
            // lblNhanNudGiaBan
            // 
            this.lblNhanNudGiaBan.AutoSize = true;
            this.lblNhanNudGiaBan.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanNudGiaBan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanNudGiaBan.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanNudGiaBan.Margin = new System.Windows.Forms.Padding(0, 0, 10, 4);
            this.lblNhanNudGiaBan.Text = "Giá bán";
            this.lblNhanNudGiaBan.TabIndex = 6;
            this.lblNhanNudGiaBan.Name = "lblNhanNudGiaBan";
            // 
            // nudGiaBan
            // 
            this.nudGiaBan.Maximum = new decimal(new int[] {100000000, 0, 0, 0});
            this.nudGiaBan.ThousandsSeparator = true;
            this.nudGiaBan.Size = new System.Drawing.Size(110, 27);
            this.nudGiaBan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudGiaBan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudGiaBan.Margin = new System.Windows.Forms.Padding(0, 0, 10, 12);
            this.nudGiaBan.TabIndex = 7;
            this.nudGiaBan.Name = "nudGiaBan";
            // 
            // lblNhanNudTon
            // 
            this.lblNhanNudTon.AutoSize = true;
            this.lblNhanNudTon.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanNudTon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanNudTon.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanNudTon.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanNudTon.Text = "Tồn đầu";
            this.lblNhanNudTon.TabIndex = 8;
            this.lblNhanNudTon.Name = "lblNhanNudTon";
            // 
            // nudTon
            // 
            this.nudTon.Maximum = new decimal(new int[] {1000000, 0, 0, 0});
            this.nudTon.ThousandsSeparator = true;
            this.nudTon.Size = new System.Drawing.Size(110, 27);
            this.nudTon.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudTon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudTon.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.nudTon.TabIndex = 9;
            this.nudTon.Name = "nudTon";
            // 
            // btnThemBt
            // 
            this.btnThemBt.Mau = System.Drawing.Color.FromArgb(77, 124, 15);
            this.btnThemBt.Size = new System.Drawing.Size(110, 40);
            this.btnThemBt.Text = "Thêm";
            this.btnThemBt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThemBt.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            this.btnThemBt.TabIndex = 10;
            this.btnThemBt.Name = "btnThemBt";
            this.btnThemBt.Click += new System.EventHandler(this.btnThemBt_Click);
            // 
            // btnSuaBt
            // 
            this.btnSuaBt.Mau = System.Drawing.Color.FromArgb(45, 106, 79);
            this.btnSuaBt.Size = new System.Drawing.Size(110, 40);
            this.btnSuaBt.Text = "Cập nhật";
            this.btnSuaBt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSuaBt.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            this.btnSuaBt.TabIndex = 11;
            this.btnSuaBt.Name = "btnSuaBt";
            this.btnSuaBt.Click += new System.EventHandler(this.btnSuaBt_Click);
            // 
            // btnXoaBt
            // 
            this.btnXoaBt.Mau = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnXoaBt.Size = new System.Drawing.Size(110, 40);
            this.btnXoaBt.Text = "Xóa";
            this.btnXoaBt.VienChay = true;
            this.btnXoaBt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXoaBt.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            this.btnXoaBt.TabIndex = 12;
            this.btnXoaBt.Name = "btnXoaBt";
            this.btnXoaBt.Click += new System.EventHandler(this.btnXoaBt_Click);
            // 
            // btnMoiBt
            // 
            this.btnMoiBt.Mau = System.Drawing.Color.FromArgb(107, 114, 128);
            this.btnMoiBt.Size = new System.Drawing.Size(110, 40);
            this.btnMoiBt.Text = "Nhập lại";
            this.btnMoiBt.VienChay = true;
            this.btnMoiBt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMoiBt.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            this.btnMoiBt.TabIndex = 13;
            this.btnMoiBt.Name = "btnMoiBt";
            this.btnMoiBt.Click += new System.EventHandler(this.btnMoiBt_Click);
            // 
            // chkBt
            // 
            this.chkBt.Checked = true;
            this.chkBt.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkBt.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.chkBt.Size = new System.Drawing.Size(100, 40);
            this.chkBt.Text = "Đang bán";
            this.chkBt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.chkBt.UseVisualStyleBackColor = true;
            this.chkBt.TabIndex = 14;
            this.chkBt.Name = "chkBt";
            // 
            // theThongTin
            // 
            this.theThongTin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theThongTin.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.theThongTin.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.theThongTin.Size = new System.Drawing.Size(400, 300);
            this.theThongTin.TieuDe = "Thông tin sản phẩm";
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
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpForm.RowCount = 9;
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
            this.lblNhanTxtTen.Text = "Tên sản phẩm";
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
            // lblNhanCboLoai
            // 
            this.lblNhanCboLoai.AutoSize = true;
            this.lblNhanCboLoai.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanCboLoai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanCboLoai.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanCboLoai.Margin = new System.Windows.Forms.Padding(0, 0, 5, 4);
            this.lblNhanCboLoai.Text = "Loại trà";
            this.lblNhanCboLoai.TabIndex = 2;
            this.lblNhanCboLoai.Name = "lblNhanCboLoai";
            // 
            // cboLoai
            // 
            this.cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoai.FormattingEnabled = true;
            this.cboLoai.Size = new System.Drawing.Size(200, 28);
            this.cboLoai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboLoai.Margin = new System.Windows.Forms.Padding(0, 0, 5, 12);
            this.cboLoai.TabIndex = 3;
            this.cboLoai.Name = "cboLoai";
            // 
            // lblNhanTxtXuatXu
            // 
            this.lblNhanTxtXuatXu.AutoSize = true;
            this.lblNhanTxtXuatXu.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTxtXuatXu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanTxtXuatXu.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanTxtXuatXu.Margin = new System.Windows.Forms.Padding(5, 0, 0, 4);
            this.lblNhanTxtXuatXu.Text = "Xuất xứ";
            this.lblNhanTxtXuatXu.TabIndex = 4;
            this.lblNhanTxtXuatXu.Name = "lblNhanTxtXuatXu";
            // 
            // txtXuatXu
            // 
            this.txtXuatXu.Size = new System.Drawing.Size(200, 27);
            this.txtXuatXu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtXuatXu.Margin = new System.Windows.Forms.Padding(5, 0, 0, 12);
            this.txtXuatXu.TabIndex = 5;
            this.txtXuatXu.Name = "txtXuatXu";
            // 
            // lblNhanTxtMoTa
            // 
            this.lblNhanTxtMoTa.AutoSize = true;
            this.lblNhanTxtMoTa.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTxtMoTa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanTxtMoTa.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanTxtMoTa.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanTxtMoTa.Text = "Mô tả";
            this.lblNhanTxtMoTa.TabIndex = 6;
            this.lblNhanTxtMoTa.Name = "lblNhanTxtMoTa";
            // 
            // txtMoTa
            // 
            this.txtMoTa.Size = new System.Drawing.Size(200, 72);
            this.txtMoTa.Multiline = true;
            this.txtMoTa.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMoTa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMoTa.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.txtMoTa.TabIndex = 7;
            this.txtMoTa.Name = "txtMoTa";
            // 
            // tlpAnh
            // 
            this.tlpAnh.ColumnCount = 2;
            this.tlpAnh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 138F));
            this.tlpAnh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAnh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpAnh.RowCount = 1;
            this.tlpAnh.AutoSize = true;
            this.tlpAnh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tlpAnh.Size = new System.Drawing.Size(380, 150);
            this.tlpAnh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpAnh.TabIndex = 8;
            this.tlpAnh.Name = "tlpAnh";
            // 
            // picAnh
            // 
            this.picAnh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.picAnh.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.picAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnh.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.picAnh.Size = new System.Drawing.Size(124, 124);
            this.picAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAnh.TabStop = false;
            this.picAnh.TabIndex = 0;
            this.picAnh.Name = "picAnh";
            // 
            // tlpAnhPhai
            // 
            this.tlpAnhPhai.ColumnCount = 1;
            this.tlpAnhPhai.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAnhPhai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpAnhPhai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpAnhPhai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpAnhPhai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpAnhPhai.RowCount = 4;
            this.tlpAnhPhai.AutoSize = true;
            this.tlpAnhPhai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpAnhPhai.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.tlpAnhPhai.Size = new System.Drawing.Size(200, 150);
            this.tlpAnhPhai.TabIndex = 1;
            this.tlpAnhPhai.Name = "tlpAnhPhai";
            // 
            // lblNhanTrangThai
            // 
            this.lblNhanTrangThai.AutoSize = true;
            this.lblNhanTrangThai.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTrangThai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanTrangThai.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanTrangThai.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanTrangThai.Text = "Trạng thái";
            this.lblNhanTrangThai.TabIndex = 0;
            this.lblNhanTrangThai.Name = "lblNhanTrangThai";
            // 
            // chkBan
            // 
            this.chkBan.AutoSize = false;
            this.chkBan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.chkBan.Checked = true;
            this.chkBan.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBan.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.chkBan.Size = new System.Drawing.Size(200, 29);
            this.chkBan.Text = "Đang kinh doanh";
            this.chkBan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.chkBan.UseVisualStyleBackColor = true;
            this.chkBan.TabIndex = 1;
            this.chkBan.Name = "chkBan";
            // 
            // btnChonAnh
            // 
            this.btnChonAnh.Mau = System.Drawing.Color.FromArgb(45, 106, 79);
            this.btnChonAnh.Size = new System.Drawing.Size(110, 40);
            this.btnChonAnh.Text = "Chọn ảnh...";
            this.btnChonAnh.VienChay = true;
            this.btnChonAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnChonAnh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnChonAnh.TabIndex = 2;
            this.btnChonAnh.Name = "btnChonAnh";
            this.btnChonAnh.Click += new System.EventHandler(this.btnChonAnh_Click);
            // 
            // btnBoAnh
            // 
            this.btnBoAnh.Mau = System.Drawing.Color.FromArgb(107, 114, 128);
            this.btnBoAnh.Size = new System.Drawing.Size(110, 40);
            this.btnBoAnh.Text = "Bỏ ảnh";
            this.btnBoAnh.VienChay = true;
            this.btnBoAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBoAnh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnBoAnh.TabIndex = 3;
            this.btnBoAnh.Name = "btnBoAnh";
            this.btnBoAnh.Click += new System.EventHandler(this.btnBoAnh_Click);
            // 
            // btnThem
            // 
            this.btnThem.Mau = System.Drawing.Color.FromArgb(77, 124, 15);
            this.btnThem.Size = new System.Drawing.Size(110, 40);
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThem.Margin = new System.Windows.Forms.Padding(0, 0, 5, 10);
            this.btnThem.TabIndex = 9;
            this.btnThem.Name = "btnThem";
            this.btnThem.Click += new System.EventHandler(this.btnThemSp_Click);
            // 
            // btnSua
            // 
            this.btnSua.Mau = System.Drawing.Color.FromArgb(45, 106, 79);
            this.btnSua.Size = new System.Drawing.Size(110, 40);
            this.btnSua.Text = "Cập nhật";
            this.btnSua.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSua.Margin = new System.Windows.Forms.Padding(5, 0, 0, 10);
            this.btnSua.TabIndex = 10;
            this.btnSua.Name = "btnSua";
            this.btnSua.Click += new System.EventHandler(this.btnSuaSp_Click);
            // 
            // btnMoi
            // 
            this.btnMoi.Mau = System.Drawing.Color.FromArgb(107, 114, 128);
            this.btnMoi.Size = new System.Drawing.Size(110, 40);
            this.btnMoi.Text = "Nhập lại";
            this.btnMoi.VienChay = true;
            this.btnMoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMoi.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnMoi.TabIndex = 11;
            this.btnMoi.Name = "btnMoi";
            this.btnMoi.Click += new System.EventHandler(this.btnMoiSp_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Mau = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnXoa.Size = new System.Drawing.Size(110, 40);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.VienChay = true;
            this.btnXoa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXoa.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnXoa.TabIndex = 12;
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoaSp_Click);
            this.tlpGoc.Controls.Add(this.tlpTrai, 0, 0);
            this.tlpGoc.Controls.Add(this.theThongTin, 1, 0);
            this.tlpTrai.Controls.Add(this.theSanPham, 0, 0);
            this.tlpTrai.Controls.Add(this.theBienThe, 0, 1);
            this.theSanPham.Controls.Add(this.tlpDs);
            this.tlpDs.Controls.Add(this.txtTim, 0, 0);
            this.tlpDs.Controls.Add(this.cboLoaiLoc, 1, 0);
            this.tlpDs.Controls.Add(this.btnTim, 2, 0);
            this.tlpDs.Controls.Add(this.dgvSp, 0, 2);
            this.tlpDs.SetColumnSpan(this.dgvSp, 3);
            this.theBienThe.Controls.Add(this.dgvBt);
            this.theBienThe.Controls.Add(this.tlpBienThe);
            this.tlpBienThe.Controls.Add(this.lblNhanCboDang, 0, 0);
            this.tlpBienThe.Controls.Add(this.cboDang, 0, 1);
            this.tlpBienThe.Controls.Add(this.lblNhanCboQuyCach, 1, 0);
            this.tlpBienThe.Controls.Add(this.cboQuyCach, 1, 1);
            this.tlpBienThe.Controls.Add(this.lblNhanNudGiaNhap, 2, 0);
            this.tlpBienThe.Controls.Add(this.nudGiaNhap, 2, 1);
            this.tlpBienThe.Controls.Add(this.lblNhanNudGiaBan, 3, 0);
            this.tlpBienThe.Controls.Add(this.nudGiaBan, 3, 1);
            this.tlpBienThe.Controls.Add(this.lblNhanNudTon, 4, 0);
            this.tlpBienThe.Controls.Add(this.nudTon, 4, 1);
            this.tlpBienThe.Controls.Add(this.btnThemBt, 0, 2);
            this.tlpBienThe.Controls.Add(this.btnSuaBt, 1, 2);
            this.tlpBienThe.Controls.Add(this.btnXoaBt, 2, 2);
            this.tlpBienThe.Controls.Add(this.btnMoiBt, 3, 2);
            this.tlpBienThe.Controls.Add(this.chkBt, 4, 2);
            this.theThongTin.Controls.Add(this.pnlCuon);
            this.pnlCuon.Controls.Add(this.tlpForm);
            this.tlpForm.Controls.Add(this.lblNhanTxtTen, 0, 0);
            this.tlpForm.SetColumnSpan(this.lblNhanTxtTen, 2);
            this.tlpForm.Controls.Add(this.txtTen, 0, 1);
            this.tlpForm.SetColumnSpan(this.txtTen, 2);
            this.tlpForm.Controls.Add(this.lblNhanCboLoai, 0, 2);
            this.tlpForm.Controls.Add(this.cboLoai, 0, 3);
            this.tlpForm.Controls.Add(this.lblNhanTxtXuatXu, 1, 2);
            this.tlpForm.Controls.Add(this.txtXuatXu, 1, 3);
            this.tlpForm.Controls.Add(this.lblNhanTxtMoTa, 0, 4);
            this.tlpForm.SetColumnSpan(this.lblNhanTxtMoTa, 2);
            this.tlpForm.Controls.Add(this.txtMoTa, 0, 5);
            this.tlpForm.SetColumnSpan(this.txtMoTa, 2);
            this.tlpForm.Controls.Add(this.tlpAnh, 0, 6);
            this.tlpForm.SetColumnSpan(this.tlpAnh, 2);
            this.tlpForm.Controls.Add(this.btnThem, 0, 7);
            this.tlpForm.Controls.Add(this.btnSua, 1, 7);
            this.tlpForm.Controls.Add(this.btnMoi, 0, 8);
            this.tlpForm.Controls.Add(this.btnXoa, 1, 8);
            this.tlpAnh.Controls.Add(this.picAnh, 0, 0);
            this.tlpAnh.Controls.Add(this.tlpAnhPhai, 1, 0);
            this.tlpAnhPhai.Controls.Add(this.lblNhanTrangThai, 0, 0);
            this.tlpAnhPhai.Controls.Add(this.chkBan, 0, 1);
            this.tlpAnhPhai.Controls.Add(this.btnChonAnh, 0, 2);
            this.tlpAnhPhai.Controls.Add(this.btnBoAnh, 0, 3);
            // 
            // UcSanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Size = new System.Drawing.Size(1100, 560);
            this.Controls.Add(this.tlpGoc);
            this.Name = "UcSanPham";
            this.tlpAnhPhai.ResumeLayout(false);
            this.tlpAnhPhai.PerformLayout();
            this.tlpAnh.ResumeLayout(false);
            this.tlpAnh.PerformLayout();
            this.tlpForm.ResumeLayout(false);
            this.tlpForm.PerformLayout();
            this.pnlCuon.ResumeLayout(false);
            this.pnlCuon.PerformLayout();
            this.theThongTin.ResumeLayout(false);
            this.theThongTin.PerformLayout();
            this.tlpBienThe.ResumeLayout(false);
            this.tlpBienThe.PerformLayout();
            this.theBienThe.ResumeLayout(false);
            this.theBienThe.PerformLayout();
            this.tlpDs.ResumeLayout(false);
            this.tlpDs.PerformLayout();
            this.theSanPham.ResumeLayout(false);
            this.theSanPham.PerformLayout();
            this.tlpTrai.ResumeLayout(false);
            this.tlpTrai.PerformLayout();
            this.tlpGoc.ResumeLayout(false);
            this.tlpGoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBt)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpGoc;
        private System.Windows.Forms.TableLayoutPanel tlpTrai;
        private GUI.TheTra theSanPham;
        private System.Windows.Forms.TableLayoutPanel tlpDs;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.ComboBox cboLoaiLoc;
        private GUI.NutTra btnTim;
        private GUI.LuoiTra dgvSp;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSpMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSpTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSpLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSpXuatXu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSpTon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSpTrangThai;
        private GUI.TheTra theBienThe;
        private GUI.LuoiTra dgvBt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBtQuyCach;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBtDang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBtGiaNhap;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBtGiaBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBtTon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBtTrangThai;
        private System.Windows.Forms.TableLayoutPanel tlpBienThe;
        private System.Windows.Forms.Label lblNhanCboDang;
        private System.Windows.Forms.ComboBox cboDang;
        private System.Windows.Forms.Label lblNhanCboQuyCach;
        private System.Windows.Forms.ComboBox cboQuyCach;
        private System.Windows.Forms.Label lblNhanNudGiaNhap;
        private System.Windows.Forms.NumericUpDown nudGiaNhap;
        private System.Windows.Forms.Label lblNhanNudGiaBan;
        private System.Windows.Forms.NumericUpDown nudGiaBan;
        private System.Windows.Forms.Label lblNhanNudTon;
        private System.Windows.Forms.NumericUpDown nudTon;
        private GUI.NutTra btnThemBt;
        private GUI.NutTra btnSuaBt;
        private GUI.NutTra btnXoaBt;
        private GUI.NutTra btnMoiBt;
        private System.Windows.Forms.CheckBox chkBt;
        private GUI.TheTra theThongTin;
        private System.Windows.Forms.Panel pnlCuon;
        private System.Windows.Forms.TableLayoutPanel tlpForm;
        private System.Windows.Forms.Label lblNhanTxtTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblNhanCboLoai;
        private System.Windows.Forms.ComboBox cboLoai;
        private System.Windows.Forms.Label lblNhanTxtXuatXu;
        private System.Windows.Forms.TextBox txtXuatXu;
        private System.Windows.Forms.Label lblNhanTxtMoTa;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.TableLayoutPanel tlpAnh;
        private System.Windows.Forms.PictureBox picAnh;
        private System.Windows.Forms.TableLayoutPanel tlpAnhPhai;
        private System.Windows.Forms.Label lblNhanTrangThai;
        private System.Windows.Forms.CheckBox chkBan;
        private GUI.NutTra btnChonAnh;
        private GUI.NutTra btnBoAnh;
        private GUI.NutTra btnThem;
        private GUI.NutTra btnSua;
        private GUI.NutTra btnMoi;
        private GUI.NutTra btnXoa;
    }
}
