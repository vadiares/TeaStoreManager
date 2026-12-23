namespace GUI.Controls
{
    partial class UcHoaDon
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpGoc = new System.Windows.Forms.TableLayoutPanel();
            this.theLoc = new GUI.TheTra();
            this.tlpLoc = new System.Windows.Forms.TableLayoutPanel();
            this.lblNhanTu = new System.Windows.Forms.Label();
            this.lblNhanDen = new System.Windows.Forms.Label();
            this.lblNhanTim = new System.Windows.Forms.Label();
            this.dtTu = new System.Windows.Forms.DateTimePicker();
            this.dtDen = new System.Windows.Forms.DateTimePicker();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.btnTim = new GUI.NutTra();
            this.theDs = new GUI.TheTra();
            this.dgvHoaDon = new GUI.LuoiTra();
            this.colMaHd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTienHang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhToan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tlpDuoi = new System.Windows.Forms.TableLayoutPanel();
            this.btnXem = new GUI.NutTra();
            this.btnXuatPdf = new GUI.NutTra();
            this.btnXuatExcel = new GUI.NutTra();
            this.btnXuatDs = new GUI.NutTra();
            this.btnHuy = new GUI.NutTra();
            this.lblTong = new System.Windows.Forms.Label();
            this.theCt = new GUI.TheTra();
            this.dgvChiTiet = new GUI.LuoiTra();
            this.colCtSp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtSl = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.tlpGoc.SuspendLayout();
            this.theLoc.SuspendLayout();
            this.tlpLoc.SuspendLayout();
            this.theDs.SuspendLayout();
            this.tlpDuoi.SuspendLayout();
            this.theCt.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpGoc
            // 
            this.tlpGoc.ColumnCount = 1;
            this.tlpGoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpGoc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpGoc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpGoc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpGoc.RowCount = 3;
            this.tlpGoc.Size = new System.Drawing.Size(1100, 560);
            this.tlpGoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpGoc.TabIndex = 0;
            this.tlpGoc.Name = "tlpGoc";
            // 
            // theLoc
            // 
            this.theLoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theLoc.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.theLoc.Padding = new System.Windows.Forms.Padding(14, 14, 14, 14);
            this.theLoc.Size = new System.Drawing.Size(400, 300);
            this.theLoc.TabIndex = 0;
            this.theLoc.Name = "theLoc";
            // 
            // tlpLoc
            // 
            this.tlpLoc.ColumnCount = 4;
            this.tlpLoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpLoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpLoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpLoc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpLoc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpLoc.RowCount = 2;
            this.tlpLoc.Size = new System.Drawing.Size(1000, 60);
            this.tlpLoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLoc.TabIndex = 0;
            this.tlpLoc.Name = "tlpLoc";
            // 
            // lblNhanTu
            // 
            this.lblNhanTu.AutoSize = true;
            this.lblNhanTu.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanTu.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanTu.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanTu.Text = "Từ ngày";
            this.lblNhanTu.TabIndex = 0;
            this.lblNhanTu.Name = "lblNhanTu";
            // 
            // lblNhanDen
            // 
            this.lblNhanDen.AutoSize = true;
            this.lblNhanDen.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanDen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanDen.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanDen.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanDen.Text = "Đến ngày";
            this.lblNhanDen.TabIndex = 1;
            this.lblNhanDen.Name = "lblNhanDen";
            // 
            // lblNhanTim
            // 
            this.lblNhanTim.AutoSize = true;
            this.lblNhanTim.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNhanTim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNhanTim.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanTim.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanTim.Text = "Mã HĐ / tên / SĐT khách";
            this.lblNhanTim.TabIndex = 2;
            this.lblNhanTim.Name = "lblNhanTim";
            // 
            // dtTu
            // 
            this.dtTu.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtTu.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.dtTu.Size = new System.Drawing.Size(140, 27);
            this.dtTu.TabIndex = 3;
            this.dtTu.Name = "dtTu";
            // 
            // dtDen
            // 
            this.dtDen.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtDen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtDen.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.dtDen.Size = new System.Drawing.Size(140, 27);
            this.dtDen.TabIndex = 4;
            this.dtDen.Name = "dtDen";
            // 
            // txtTim
            // 
            this.txtTim.Size = new System.Drawing.Size(200, 27);
            this.txtTim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTim.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtTim.PlaceholderText = "Mã hóa đơn, tên hoặc SĐT khách...";
            this.txtTim.TabIndex = 5;
            this.txtTim.Name = "txtTim";
            this.txtTim.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTim_KeyDown);
            // 
            // btnTim
            // 
            this.btnTim.Mau = System.Drawing.Color.FromArgb(45, 106, 79);
            this.btnTim.Size = new System.Drawing.Size(96, 36);
            this.btnTim.Text = "Tìm";
            this.btnTim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTim.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnTim.TabIndex = 6;
            this.btnTim.Name = "btnTim";
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // theDs
            // 
            this.theDs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theDs.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.theDs.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.theDs.Size = new System.Drawing.Size(400, 300);
            this.theDs.TieuDe = "Danh sách hóa đơn";
            this.theDs.TabIndex = 1;
            this.theDs.Name = "theDs";
            // 
            // dgvHoaDon
            // 
            this.dgvHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHoaDon.Size = new System.Drawing.Size(400, 300);
            this.dgvHoaDon.TabIndex = 0;
            this.dgvHoaDon.Name = "dgvHoaDon";
            this.dgvHoaDon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaHd,
            this.colNgay,
            this.colKhach,
            this.colNv,
            this.colTienHang,
            this.colGiam,
            this.colVat,
            this.colThanhToan,
            this.colTrangThai});
            // 
            // colMaHd
            // 
            dataGridViewCellStyle1.Format = "000000";
            this.colMaHd.DefaultCellStyle = dataGridViewCellStyle1;
            this.colMaHd.DataPropertyName = "MaHD";
            this.colMaHd.FillWeight = 9F;
            this.colMaHd.HeaderText = "Mã HĐ";
            this.colMaHd.MinimumWidth = 6;
            this.colMaHd.Name = "colMaHd";
            this.colMaHd.ReadOnly = true;
            this.colMaHd.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colNgay
            // 
            dataGridViewCellStyle2.Format = "dd/MM/yyyy HH:mm";
            this.colNgay.DefaultCellStyle = dataGridViewCellStyle2;
            this.colNgay.DataPropertyName = "NgayLap";
            this.colNgay.FillWeight = 17F;
            this.colNgay.HeaderText = "Ngày lập";
            this.colNgay.MinimumWidth = 6;
            this.colNgay.Name = "colNgay";
            this.colNgay.ReadOnly = true;
            this.colNgay.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colKhach
            // 
            this.colKhach.DataPropertyName = "TenKH";
            this.colKhach.FillWeight = 20F;
            this.colKhach.HeaderText = "Khách hàng";
            this.colKhach.MinimumWidth = 6;
            this.colKhach.Name = "colKhach";
            this.colKhach.ReadOnly = true;
            this.colKhach.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colNv
            // 
            this.colNv.DataPropertyName = "TenNV";
            this.colNv.FillWeight = 17F;
            this.colNv.HeaderText = "Nhân viên";
            this.colNv.MinimumWidth = 6;
            this.colNv.Name = "colNv";
            this.colNv.ReadOnly = true;
            this.colNv.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTienHang
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N0";
            this.colTienHang.DefaultCellStyle = dataGridViewCellStyle3;
            this.colTienHang.DataPropertyName = "TongTienHang";
            this.colTienHang.FillWeight = 14F;
            this.colTienHang.HeaderText = "Tiền hàng";
            this.colTienHang.MinimumWidth = 6;
            this.colTienHang.Name = "colTienHang";
            this.colTienHang.ReadOnly = true;
            this.colTienHang.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colGiam
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N0";
            this.colGiam.DefaultCellStyle = dataGridViewCellStyle4;
            this.colGiam.DataPropertyName = "TienGiam";
            this.colGiam.FillWeight = 10F;
            this.colGiam.HeaderText = "Giảm";
            this.colGiam.MinimumWidth = 6;
            this.colGiam.Name = "colGiam";
            this.colGiam.ReadOnly = true;
            this.colGiam.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colVat
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N0";
            this.colVat.DefaultCellStyle = dataGridViewCellStyle5;
            this.colVat.DataPropertyName = "TienVAT";
            this.colVat.FillWeight = 10F;
            this.colVat.HeaderText = "VAT";
            this.colVat.MinimumWidth = 6;
            this.colVat.Name = "colVat";
            this.colVat.ReadOnly = true;
            this.colVat.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colThanhToan
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N0";
            this.colThanhToan.DefaultCellStyle = dataGridViewCellStyle6;
            this.colThanhToan.DataPropertyName = "TongThanhToan";
            this.colThanhToan.FillWeight = 15F;
            this.colThanhToan.HeaderText = "Thanh toán";
            this.colThanhToan.MinimumWidth = 6;
            this.colThanhToan.Name = "colThanhToan";
            this.colThanhToan.ReadOnly = true;
            this.colThanhToan.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTrangThai
            // 
            this.colTrangThai.DataPropertyName = "TenTrangThai";
            this.colTrangThai.FillWeight = 13F;
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.MinimumWidth = 6;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            this.colTrangThai.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dgvHoaDon.SelectionChanged += new System.EventHandler(this.dgvHoaDon_SelectionChanged);
            this.dgvHoaDon.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvHoaDon_CellFormatting);
            // 
            // tlpDuoi
            // 
            this.tlpDuoi.ColumnCount = 6;
            this.tlpDuoi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tlpDuoi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tlpDuoi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tlpDuoi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tlpDuoi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tlpDuoi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDuoi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpDuoi.RowCount = 1;
            this.tlpDuoi.Size = new System.Drawing.Size(1000, 48);
            this.tlpDuoi.AutoSize = true;
            this.tlpDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlpDuoi.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tlpDuoi.TabIndex = 1;
            this.tlpDuoi.Name = "tlpDuoi";
            // 
            // btnXem
            // 
            this.btnXem.Mau = System.Drawing.Color.FromArgb(45, 106, 79);
            this.btnXem.Size = new System.Drawing.Size(110, 40);
            this.btnXem.Text = "Xem / In";
            this.btnXem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXem.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnXem.TabIndex = 0;
            this.btnXem.Name = "btnXem";
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // btnXuatPdf
            // 
            this.btnXuatPdf.Mau = System.Drawing.Color.FromArgb(45, 106, 79);
            this.btnXuatPdf.Size = new System.Drawing.Size(110, 40);
            this.btnXuatPdf.Text = "Xuất PDF";
            this.btnXuatPdf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXuatPdf.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnXuatPdf.TabIndex = 1;
            this.btnXuatPdf.Name = "btnXuatPdf";
            this.btnXuatPdf.Click += new System.EventHandler(this.btnXuatPdf_Click);
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.Mau = System.Drawing.Color.FromArgb(77, 124, 15);
            this.btnXuatExcel.Size = new System.Drawing.Size(110, 40);
            this.btnXuatExcel.Text = "Xuất Excel";
            this.btnXuatExcel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXuatExcel.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnXuatExcel.TabIndex = 2;
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            // 
            // btnXuatDs
            // 
            this.btnXuatDs.Mau = System.Drawing.Color.FromArgb(77, 124, 15);
            this.btnXuatDs.Size = new System.Drawing.Size(110, 40);
            this.btnXuatDs.Text = "Xuất danh sách";
            this.btnXuatDs.VienChay = true;
            this.btnXuatDs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXuatDs.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnXuatDs.TabIndex = 3;
            this.btnXuatDs.Name = "btnXuatDs";
            this.btnXuatDs.Click += new System.EventHandler(this.btnXuatDs_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Mau = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnHuy.Size = new System.Drawing.Size(110, 40);
            this.btnHuy.Text = "Hủy hóa đơn";
            this.btnHuy.VienChay = true;
            this.btnHuy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnHuy.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnHuy.TabIndex = 4;
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // lblTong
            // 
            this.lblTong.AutoSize = true;
            this.lblTong.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblTong.Text = "0 hóa đơn - Doanh thu (không tính HĐ hủy): 0 đ";
            this.lblTong.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTong.ForeColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.lblTong.TabIndex = 5;
            this.lblTong.Name = "lblTong";
            // 
            // theCt
            // 
            this.theCt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theCt.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.theCt.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.theCt.Size = new System.Drawing.Size(400, 300);
            this.theCt.TieuDe = "Chi tiết hóa đơn đang chọn";
            this.theCt.TabIndex = 2;
            this.theCt.Name = "theCt";
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.Size = new System.Drawing.Size(400, 300);
            this.dgvChiTiet.TabIndex = 0;
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCtSp,
            this.colCtSl,
            this.colCtGia,
            this.colCtTien});
            // 
            // colCtSp
            // 
            this.colCtSp.DataPropertyName = "TenHienThi";
            this.colCtSp.FillWeight = 50F;
            this.colCtSp.HeaderText = "Sản phẩm";
            this.colCtSp.MinimumWidth = 6;
            this.colCtSp.Name = "colCtSp";
            this.colCtSp.ReadOnly = true;
            this.colCtSp.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colCtSl
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "N0";
            this.colCtSl.DefaultCellStyle = dataGridViewCellStyle7;
            this.colCtSl.DataPropertyName = "SoLuong";
            this.colCtSl.FillWeight = 10F;
            this.colCtSl.HeaderText = "SL";
            this.colCtSl.MinimumWidth = 6;
            this.colCtSl.Name = "colCtSl";
            this.colCtSl.ReadOnly = true;
            this.colCtSl.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colCtGia
            // 
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle8.Format = "N0";
            this.colCtGia.DefaultCellStyle = dataGridViewCellStyle8;
            this.colCtGia.DataPropertyName = "DonGia";
            this.colCtGia.FillWeight = 20F;
            this.colCtGia.HeaderText = "Đơn giá";
            this.colCtGia.MinimumWidth = 6;
            this.colCtGia.Name = "colCtGia";
            this.colCtGia.ReadOnly = true;
            this.colCtGia.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colCtTien
            // 
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle9.Format = "N0";
            this.colCtTien.DefaultCellStyle = dataGridViewCellStyle9;
            this.colCtTien.DataPropertyName = "ThanhTien";
            this.colCtTien.FillWeight = 20F;
            this.colCtTien.HeaderText = "Thành tiền";
            this.colCtTien.MinimumWidth = 6;
            this.colCtTien.Name = "colCtTien";
            this.colCtTien.ReadOnly = true;
            this.colCtTien.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.tlpGoc.Controls.Add(this.theLoc, 0, 0);
            this.tlpGoc.Controls.Add(this.theDs, 0, 1);
            this.tlpGoc.Controls.Add(this.theCt, 0, 2);
            this.theLoc.Controls.Add(this.tlpLoc);
            this.tlpLoc.Controls.Add(this.lblNhanTu, 0, 0);
            this.tlpLoc.Controls.Add(this.lblNhanDen, 1, 0);
            this.tlpLoc.Controls.Add(this.lblNhanTim, 2, 0);
            this.tlpLoc.Controls.Add(this.dtTu, 0, 1);
            this.tlpLoc.Controls.Add(this.dtDen, 1, 1);
            this.tlpLoc.Controls.Add(this.txtTim, 2, 1);
            this.tlpLoc.Controls.Add(this.btnTim, 3, 1);
            this.theDs.Controls.Add(this.dgvHoaDon);
            this.theDs.Controls.Add(this.tlpDuoi);
            this.tlpDuoi.Controls.Add(this.btnXem, 0, 0);
            this.tlpDuoi.Controls.Add(this.btnXuatPdf, 1, 0);
            this.tlpDuoi.Controls.Add(this.btnXuatExcel, 2, 0);
            this.tlpDuoi.Controls.Add(this.btnXuatDs, 3, 0);
            this.tlpDuoi.Controls.Add(this.btnHuy, 4, 0);
            this.tlpDuoi.Controls.Add(this.lblTong, 5, 0);
            this.theCt.Controls.Add(this.dgvChiTiet);
            // 
            // UcHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Size = new System.Drawing.Size(1100, 560);
            this.Controls.Add(this.tlpGoc);
            this.Name = "UcHoaDon";
            this.theCt.ResumeLayout(false);
            this.theCt.PerformLayout();
            this.tlpDuoi.ResumeLayout(false);
            this.tlpDuoi.PerformLayout();
            this.theDs.ResumeLayout(false);
            this.theDs.PerformLayout();
            this.tlpLoc.ResumeLayout(false);
            this.tlpLoc.PerformLayout();
            this.theLoc.ResumeLayout(false);
            this.theLoc.PerformLayout();
            this.tlpGoc.ResumeLayout(false);
            this.tlpGoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpGoc;
        private GUI.TheTra theLoc;
        private System.Windows.Forms.TableLayoutPanel tlpLoc;
        private System.Windows.Forms.Label lblNhanTu;
        private System.Windows.Forms.Label lblNhanDen;
        private System.Windows.Forms.Label lblNhanTim;
        private System.Windows.Forms.DateTimePicker dtTu;
        private System.Windows.Forms.DateTimePicker dtDen;
        private System.Windows.Forms.TextBox txtTim;
        private GUI.NutTra btnTim;
        private GUI.TheTra theDs;
        private GUI.LuoiTra dgvHoaDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaHd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhach;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTienHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhToan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.TableLayoutPanel tlpDuoi;
        private GUI.NutTra btnXem;
        private GUI.NutTra btnXuatPdf;
        private GUI.NutTra btnXuatExcel;
        private GUI.NutTra btnXuatDs;
        private GUI.NutTra btnHuy;
        private System.Windows.Forms.Label lblTong;
        private GUI.TheTra theCt;
        private GUI.LuoiTra dgvChiTiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtSp;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtSl;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtTien;
    }
}
