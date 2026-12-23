namespace GUI.Controls
{
    partial class UcDanhMuc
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
            this.tabDanhMuc = new System.Windows.Forms.TabControl();
            this.tabLoai = new System.Windows.Forms.TabPage();
            this.tlpLoai = new System.Windows.Forms.TableLayoutPanel();
            this.theLoaiDs = new GUI.TheTra();
            this.dgvLoai = new GUI.LuoiTra();
            this.colLoaiMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoaiTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.theLoaiTt = new GUI.TheTra();
            this.tlpFormLoai = new System.Windows.Forms.TableLayoutPanel();
            this.lblNhanTxtLoai = new System.Windows.Forms.Label();
            this.txtLoai = new System.Windows.Forms.TextBox();
            this.btnLoaiThem = new GUI.NutTra();
            this.btnLoaiSua = new GUI.NutTra();
            this.btnLoaiXoa = new GUI.NutTra();
            this.tabNcc = new System.Windows.Forms.TabPage();
            this.tlpNcc = new System.Windows.Forms.TableLayoutPanel();
            this.theNccDs = new GUI.TheTra();
            this.dgvNcc = new GUI.LuoiTra();
            this.colNccMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNccTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNccSdt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNccDiaChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.theNccTt = new GUI.TheTra();
            this.tlpFormNcc = new System.Windows.Forms.TableLayoutPanel();
            this.lblNhanTxtTenNcc = new System.Windows.Forms.Label();
            this.txtTenNcc = new System.Windows.Forms.TextBox();
            this.lblNhanTxtSdtNcc = new System.Windows.Forms.Label();
            this.txtSdtNcc = new System.Windows.Forms.TextBox();
            this.lblNhanTxtDiaChiNcc = new System.Windows.Forms.Label();
            this.txtDiaChiNcc = new System.Windows.Forms.TextBox();
            this.btnNccThem = new GUI.NutTra();
            this.btnNccSua = new GUI.NutTra();
            this.btnNccXoa = new GUI.NutTra();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNcc)).BeginInit();
            this.tabDanhMuc.SuspendLayout();
            this.tabLoai.SuspendLayout();
            this.tlpLoai.SuspendLayout();
            this.theLoaiDs.SuspendLayout();
            this.theLoaiTt.SuspendLayout();
            this.tlpFormLoai.SuspendLayout();
            this.tabNcc.SuspendLayout();
            this.tlpNcc.SuspendLayout();
            this.theNccDs.SuspendLayout();
            this.theNccTt.SuspendLayout();
            this.tlpFormNcc.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabDanhMuc
            // 
            this.tabDanhMuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDanhMuc.Size = new System.Drawing.Size(1100, 560);
            this.tabDanhMuc.TabIndex = 0;
            this.tabDanhMuc.Name = "tabDanhMuc";
            // 
            // tabLoai
            // 
            this.tabLoai.BackColor = System.Drawing.Color.FromArgb(240, 247, 241);
            this.tabLoai.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tabLoai.Size = new System.Drawing.Size(1092, 528);
            this.tabLoai.Text = "Loại sản phẩm";
            this.tabLoai.TabIndex = 0;
            this.tabLoai.Name = "tabLoai";
            // 
            // tlpLoai
            // 
            this.tlpLoai.ColumnCount = 2;
            this.tlpLoai.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpLoai.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpLoai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLoai.RowCount = 1;
            this.tlpLoai.Size = new System.Drawing.Size(400, 300);
            this.tlpLoai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLoai.TabIndex = 0;
            this.tlpLoai.Name = "tlpLoai";
            // 
            // theLoaiDs
            // 
            this.theLoaiDs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theLoaiDs.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.theLoaiDs.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.theLoaiDs.Size = new System.Drawing.Size(400, 300);
            this.theLoaiDs.TieuDe = "Danh sách loại sản phẩm";
            this.theLoaiDs.TabIndex = 0;
            this.theLoaiDs.Name = "theLoaiDs";
            // 
            // dgvLoai
            // 
            this.dgvLoai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLoai.Size = new System.Drawing.Size(400, 300);
            this.dgvLoai.TabIndex = 0;
            this.dgvLoai.Name = "dgvLoai";
            this.dgvLoai.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLoaiMa,
            this.colLoaiTen});
            // 
            // colLoaiMa
            // 
            this.colLoaiMa.DataPropertyName = "MaLoai";
            this.colLoaiMa.FillWeight = 15F;
            this.colLoaiMa.HeaderText = "Mã";
            this.colLoaiMa.MinimumWidth = 6;
            this.colLoaiMa.Name = "colLoaiMa";
            this.colLoaiMa.ReadOnly = true;
            this.colLoaiMa.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colLoaiTen
            // 
            this.colLoaiTen.DataPropertyName = "TenLoai";
            this.colLoaiTen.FillWeight = 85F;
            this.colLoaiTen.HeaderText = "Tên loại";
            this.colLoaiTen.MinimumWidth = 6;
            this.colLoaiTen.Name = "colLoaiTen";
            this.colLoaiTen.ReadOnly = true;
            this.colLoaiTen.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dgvLoai.SelectionChanged += new System.EventHandler(this.dgvLoai_SelectionChanged);
            // 
            // theLoaiTt
            // 
            this.theLoaiTt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theLoaiTt.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.theLoaiTt.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.theLoaiTt.Size = new System.Drawing.Size(400, 300);
            this.theLoaiTt.TieuDe = "Thông tin loại";
            this.theLoaiTt.TabIndex = 1;
            this.theLoaiTt.Name = "theLoaiTt";
            // 
            // tlpFormLoai
            // 
            this.tlpFormLoai.ColumnCount = 2;
            this.tlpFormLoai.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpFormLoai.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpFormLoai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFormLoai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFormLoai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpFormLoai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpFormLoai.RowCount = 4;
            this.tlpFormLoai.AutoSize = true;
            this.tlpFormLoai.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpFormLoai.Location = new System.Drawing.Point(0, 0);
            this.tlpFormLoai.Size = new System.Drawing.Size(380, 300);
            this.tlpFormLoai.TabIndex = 0;
            this.tlpFormLoai.Name = "tlpFormLoai";
            // 
            // lblNhanTxtLoai
            // 
            this.lblNhanTxtLoai.AutoSize = true;
            this.lblNhanTxtLoai.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTxtLoai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanTxtLoai.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanTxtLoai.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanTxtLoai.Text = "Tên loại";
            this.lblNhanTxtLoai.TabIndex = 0;
            this.lblNhanTxtLoai.Name = "lblNhanTxtLoai";
            // 
            // txtLoai
            // 
            this.txtLoai.Size = new System.Drawing.Size(200, 27);
            this.txtLoai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLoai.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.txtLoai.TabIndex = 1;
            this.txtLoai.Name = "txtLoai";
            // 
            // btnLoaiThem
            // 
            this.btnLoaiThem.Mau = System.Drawing.Color.FromArgb(77, 124, 15);
            this.btnLoaiThem.Size = new System.Drawing.Size(110, 40);
            this.btnLoaiThem.Text = "Thêm";
            this.btnLoaiThem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLoaiThem.Margin = new System.Windows.Forms.Padding(0, 0, 5, 10);
            this.btnLoaiThem.TabIndex = 2;
            this.btnLoaiThem.Name = "btnLoaiThem";
            this.btnLoaiThem.Click += new System.EventHandler(this.btnLoaiThem_Click);
            // 
            // btnLoaiSua
            // 
            this.btnLoaiSua.Mau = System.Drawing.Color.FromArgb(45, 106, 79);
            this.btnLoaiSua.Size = new System.Drawing.Size(110, 40);
            this.btnLoaiSua.Text = "Sửa";
            this.btnLoaiSua.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLoaiSua.Margin = new System.Windows.Forms.Padding(5, 0, 0, 10);
            this.btnLoaiSua.TabIndex = 3;
            this.btnLoaiSua.Name = "btnLoaiSua";
            this.btnLoaiSua.Click += new System.EventHandler(this.btnLoaiSua_Click);
            // 
            // btnLoaiXoa
            // 
            this.btnLoaiXoa.Mau = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnLoaiXoa.Size = new System.Drawing.Size(110, 40);
            this.btnLoaiXoa.Text = "Xóa";
            this.btnLoaiXoa.VienChay = true;
            this.btnLoaiXoa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLoaiXoa.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnLoaiXoa.TabIndex = 4;
            this.btnLoaiXoa.Name = "btnLoaiXoa";
            this.btnLoaiXoa.Click += new System.EventHandler(this.btnLoaiXoa_Click);
            // 
            // tabNcc
            // 
            this.tabNcc.BackColor = System.Drawing.Color.FromArgb(240, 247, 241);
            this.tabNcc.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tabNcc.Size = new System.Drawing.Size(1092, 528);
            this.tabNcc.Text = "Nhà cung cấp";
            this.tabNcc.TabIndex = 1;
            this.tabNcc.Name = "tabNcc";
            // 
            // tlpNcc
            // 
            this.tlpNcc.ColumnCount = 2;
            this.tlpNcc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tlpNcc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlpNcc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNcc.RowCount = 1;
            this.tlpNcc.Size = new System.Drawing.Size(400, 300);
            this.tlpNcc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNcc.TabIndex = 0;
            this.tlpNcc.Name = "tlpNcc";
            // 
            // theNccDs
            // 
            this.theNccDs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theNccDs.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.theNccDs.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.theNccDs.Size = new System.Drawing.Size(400, 300);
            this.theNccDs.TieuDe = "Danh sách nhà cung cấp";
            this.theNccDs.TabIndex = 0;
            this.theNccDs.Name = "theNccDs";
            // 
            // dgvNcc
            // 
            this.dgvNcc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNcc.Size = new System.Drawing.Size(400, 300);
            this.dgvNcc.TabIndex = 0;
            this.dgvNcc.Name = "dgvNcc";
            this.dgvNcc.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNccMa,
            this.colNccTen,
            this.colNccSdt,
            this.colNccDiaChi});
            // 
            // colNccMa
            // 
            this.colNccMa.DataPropertyName = "MaNCC";
            this.colNccMa.FillWeight = 8F;
            this.colNccMa.HeaderText = "Mã";
            this.colNccMa.MinimumWidth = 6;
            this.colNccMa.Name = "colNccMa";
            this.colNccMa.ReadOnly = true;
            this.colNccMa.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colNccTen
            // 
            this.colNccTen.DataPropertyName = "TenNCC";
            this.colNccTen.FillWeight = 38F;
            this.colNccTen.HeaderText = "Tên nhà cung cấp";
            this.colNccTen.MinimumWidth = 6;
            this.colNccTen.Name = "colNccTen";
            this.colNccTen.ReadOnly = true;
            this.colNccTen.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colNccSdt
            // 
            this.colNccSdt.DataPropertyName = "SDT";
            this.colNccSdt.FillWeight = 18F;
            this.colNccSdt.HeaderText = "SĐT";
            this.colNccSdt.MinimumWidth = 6;
            this.colNccSdt.Name = "colNccSdt";
            this.colNccSdt.ReadOnly = true;
            this.colNccSdt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colNccDiaChi
            // 
            this.colNccDiaChi.DataPropertyName = "DiaChi";
            this.colNccDiaChi.FillWeight = 36F;
            this.colNccDiaChi.HeaderText = "Địa chỉ";
            this.colNccDiaChi.MinimumWidth = 6;
            this.colNccDiaChi.Name = "colNccDiaChi";
            this.colNccDiaChi.ReadOnly = true;
            this.colNccDiaChi.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dgvNcc.SelectionChanged += new System.EventHandler(this.dgvNcc_SelectionChanged);
            // 
            // theNccTt
            // 
            this.theNccTt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theNccTt.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.theNccTt.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.theNccTt.Size = new System.Drawing.Size(400, 300);
            this.theNccTt.TieuDe = "Thông tin nhà cung cấp";
            this.theNccTt.TabIndex = 1;
            this.theNccTt.Name = "theNccTt";
            // 
            // tlpFormNcc
            // 
            this.tlpFormNcc.ColumnCount = 2;
            this.tlpFormNcc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpFormNcc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpFormNcc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFormNcc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFormNcc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFormNcc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFormNcc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFormNcc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFormNcc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpFormNcc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpFormNcc.RowCount = 8;
            this.tlpFormNcc.AutoSize = true;
            this.tlpFormNcc.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpFormNcc.Location = new System.Drawing.Point(0, 0);
            this.tlpFormNcc.Size = new System.Drawing.Size(380, 300);
            this.tlpFormNcc.TabIndex = 0;
            this.tlpFormNcc.Name = "tlpFormNcc";
            // 
            // lblNhanTxtTenNcc
            // 
            this.lblNhanTxtTenNcc.AutoSize = true;
            this.lblNhanTxtTenNcc.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTxtTenNcc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanTxtTenNcc.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanTxtTenNcc.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanTxtTenNcc.Text = "Tên nhà cung cấp";
            this.lblNhanTxtTenNcc.TabIndex = 0;
            this.lblNhanTxtTenNcc.Name = "lblNhanTxtTenNcc";
            // 
            // txtTenNcc
            // 
            this.txtTenNcc.Size = new System.Drawing.Size(200, 27);
            this.txtTenNcc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTenNcc.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.txtTenNcc.TabIndex = 1;
            this.txtTenNcc.Name = "txtTenNcc";
            // 
            // lblNhanTxtSdtNcc
            // 
            this.lblNhanTxtSdtNcc.AutoSize = true;
            this.lblNhanTxtSdtNcc.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTxtSdtNcc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanTxtSdtNcc.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanTxtSdtNcc.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanTxtSdtNcc.Text = "Số điện thoại";
            this.lblNhanTxtSdtNcc.TabIndex = 2;
            this.lblNhanTxtSdtNcc.Name = "lblNhanTxtSdtNcc";
            // 
            // txtSdtNcc
            // 
            this.txtSdtNcc.Size = new System.Drawing.Size(200, 27);
            this.txtSdtNcc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSdtNcc.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.txtSdtNcc.TabIndex = 3;
            this.txtSdtNcc.Name = "txtSdtNcc";
            // 
            // lblNhanTxtDiaChiNcc
            // 
            this.lblNhanTxtDiaChiNcc.AutoSize = true;
            this.lblNhanTxtDiaChiNcc.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTxtDiaChiNcc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanTxtDiaChiNcc.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanTxtDiaChiNcc.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanTxtDiaChiNcc.Text = "Địa chỉ";
            this.lblNhanTxtDiaChiNcc.TabIndex = 4;
            this.lblNhanTxtDiaChiNcc.Name = "lblNhanTxtDiaChiNcc";
            // 
            // txtDiaChiNcc
            // 
            this.txtDiaChiNcc.Size = new System.Drawing.Size(200, 27);
            this.txtDiaChiNcc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDiaChiNcc.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.txtDiaChiNcc.TabIndex = 5;
            this.txtDiaChiNcc.Name = "txtDiaChiNcc";
            // 
            // btnNccThem
            // 
            this.btnNccThem.Mau = System.Drawing.Color.FromArgb(77, 124, 15);
            this.btnNccThem.Size = new System.Drawing.Size(110, 40);
            this.btnNccThem.Text = "Thêm";
            this.btnNccThem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNccThem.Margin = new System.Windows.Forms.Padding(0, 0, 5, 10);
            this.btnNccThem.TabIndex = 6;
            this.btnNccThem.Name = "btnNccThem";
            this.btnNccThem.Click += new System.EventHandler(this.btnNccThem_Click);
            // 
            // btnNccSua
            // 
            this.btnNccSua.Mau = System.Drawing.Color.FromArgb(45, 106, 79);
            this.btnNccSua.Size = new System.Drawing.Size(110, 40);
            this.btnNccSua.Text = "Sửa";
            this.btnNccSua.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNccSua.Margin = new System.Windows.Forms.Padding(5, 0, 0, 10);
            this.btnNccSua.TabIndex = 7;
            this.btnNccSua.Name = "btnNccSua";
            this.btnNccSua.Click += new System.EventHandler(this.btnNccSua_Click);
            // 
            // btnNccXoa
            // 
            this.btnNccXoa.Mau = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnNccXoa.Size = new System.Drawing.Size(110, 40);
            this.btnNccXoa.Text = "Xóa";
            this.btnNccXoa.VienChay = true;
            this.btnNccXoa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNccXoa.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnNccXoa.TabIndex = 8;
            this.btnNccXoa.Name = "btnNccXoa";
            this.btnNccXoa.Click += new System.EventHandler(this.btnNccXoa_Click);
            this.tabDanhMuc.Controls.Add(this.tabLoai);
            this.tabDanhMuc.Controls.Add(this.tabNcc);
            this.tabLoai.Controls.Add(this.tlpLoai);
            this.tlpLoai.Controls.Add(this.theLoaiDs, 0, 0);
            this.tlpLoai.Controls.Add(this.theLoaiTt, 1, 0);
            this.theLoaiDs.Controls.Add(this.dgvLoai);
            this.theLoaiTt.Controls.Add(this.tlpFormLoai);
            this.tlpFormLoai.Controls.Add(this.lblNhanTxtLoai, 0, 0);
            this.tlpFormLoai.SetColumnSpan(this.lblNhanTxtLoai, 2);
            this.tlpFormLoai.Controls.Add(this.txtLoai, 0, 1);
            this.tlpFormLoai.SetColumnSpan(this.txtLoai, 2);
            this.tlpFormLoai.Controls.Add(this.btnLoaiThem, 0, 2);
            this.tlpFormLoai.Controls.Add(this.btnLoaiSua, 1, 2);
            this.tlpFormLoai.Controls.Add(this.btnLoaiXoa, 0, 3);
            this.tlpFormLoai.SetColumnSpan(this.btnLoaiXoa, 2);
            this.tabNcc.Controls.Add(this.tlpNcc);
            this.tlpNcc.Controls.Add(this.theNccDs, 0, 0);
            this.tlpNcc.Controls.Add(this.theNccTt, 1, 0);
            this.theNccDs.Controls.Add(this.dgvNcc);
            this.theNccTt.Controls.Add(this.tlpFormNcc);
            this.tlpFormNcc.Controls.Add(this.lblNhanTxtTenNcc, 0, 0);
            this.tlpFormNcc.SetColumnSpan(this.lblNhanTxtTenNcc, 2);
            this.tlpFormNcc.Controls.Add(this.txtTenNcc, 0, 1);
            this.tlpFormNcc.SetColumnSpan(this.txtTenNcc, 2);
            this.tlpFormNcc.Controls.Add(this.lblNhanTxtSdtNcc, 0, 2);
            this.tlpFormNcc.SetColumnSpan(this.lblNhanTxtSdtNcc, 2);
            this.tlpFormNcc.Controls.Add(this.txtSdtNcc, 0, 3);
            this.tlpFormNcc.SetColumnSpan(this.txtSdtNcc, 2);
            this.tlpFormNcc.Controls.Add(this.lblNhanTxtDiaChiNcc, 0, 4);
            this.tlpFormNcc.SetColumnSpan(this.lblNhanTxtDiaChiNcc, 2);
            this.tlpFormNcc.Controls.Add(this.txtDiaChiNcc, 0, 5);
            this.tlpFormNcc.SetColumnSpan(this.txtDiaChiNcc, 2);
            this.tlpFormNcc.Controls.Add(this.btnNccThem, 0, 6);
            this.tlpFormNcc.Controls.Add(this.btnNccSua, 1, 6);
            this.tlpFormNcc.Controls.Add(this.btnNccXoa, 0, 7);
            this.tlpFormNcc.SetColumnSpan(this.btnNccXoa, 2);
            // 
            // UcDanhMuc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Size = new System.Drawing.Size(1100, 560);
            this.Controls.Add(this.tabDanhMuc);
            this.Name = "UcDanhMuc";
            this.tlpFormNcc.ResumeLayout(false);
            this.tlpFormNcc.PerformLayout();
            this.theNccTt.ResumeLayout(false);
            this.theNccTt.PerformLayout();
            this.theNccDs.ResumeLayout(false);
            this.theNccDs.PerformLayout();
            this.tlpNcc.ResumeLayout(false);
            this.tlpNcc.PerformLayout();
            this.tabNcc.ResumeLayout(false);
            this.tlpFormLoai.ResumeLayout(false);
            this.tlpFormLoai.PerformLayout();
            this.theLoaiTt.ResumeLayout(false);
            this.theLoaiTt.PerformLayout();
            this.theLoaiDs.ResumeLayout(false);
            this.theLoaiDs.PerformLayout();
            this.tlpLoai.ResumeLayout(false);
            this.tlpLoai.PerformLayout();
            this.tabLoai.ResumeLayout(false);
            this.tabDanhMuc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNcc)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabDanhMuc;
        private System.Windows.Forms.TabPage tabLoai;
        private System.Windows.Forms.TableLayoutPanel tlpLoai;
        private GUI.TheTra theLoaiDs;
        private GUI.LuoiTra dgvLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoaiMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoaiTen;
        private GUI.TheTra theLoaiTt;
        private System.Windows.Forms.TableLayoutPanel tlpFormLoai;
        private System.Windows.Forms.Label lblNhanTxtLoai;
        private System.Windows.Forms.TextBox txtLoai;
        private GUI.NutTra btnLoaiThem;
        private GUI.NutTra btnLoaiSua;
        private GUI.NutTra btnLoaiXoa;
        private System.Windows.Forms.TabPage tabNcc;
        private System.Windows.Forms.TableLayoutPanel tlpNcc;
        private GUI.TheTra theNccDs;
        private GUI.LuoiTra dgvNcc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNccMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNccTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNccSdt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNccDiaChi;
        private GUI.TheTra theNccTt;
        private System.Windows.Forms.TableLayoutPanel tlpFormNcc;
        private System.Windows.Forms.Label lblNhanTxtTenNcc;
        private System.Windows.Forms.TextBox txtTenNcc;
        private System.Windows.Forms.Label lblNhanTxtSdtNcc;
        private System.Windows.Forms.TextBox txtSdtNcc;
        private System.Windows.Forms.Label lblNhanTxtDiaChiNcc;
        private System.Windows.Forms.TextBox txtDiaChiNcc;
        private GUI.NutTra btnNccThem;
        private GUI.NutTra btnNccSua;
        private GUI.NutTra btnNccXoa;
    }
}
