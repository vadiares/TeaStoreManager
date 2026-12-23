namespace GUI
{
    partial class FrmXemHoaDon
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlViewer = new System.Windows.Forms.Panel();
            this.pnlChan = new System.Windows.Forms.Panel();
            this.btnXuatPdf = new GUI.NutTra();
            this.btnXuatExcel = new GUI.NutTra();
            this.btnDong = new GUI.NutTra();
            this.pnlChan.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlViewer
            // 
            this.pnlViewer.BackColor = System.Drawing.Color.White;
            this.pnlViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlViewer.Name = "pnlViewer";
            this.pnlViewer.Size = new System.Drawing.Size(780, 560);
            this.pnlViewer.TabIndex = 0;
            // 
            // pnlChan
            // 
            this.pnlChan.BackColor = System.Drawing.Color.FromArgb(244, 248, 245);
            this.pnlChan.Controls.Add(this.btnDong);
            this.pnlChan.Controls.Add(this.btnXuatExcel);
            this.pnlChan.Controls.Add(this.btnXuatPdf);
            this.pnlChan.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChan.Name = "pnlChan";
            this.pnlChan.Size = new System.Drawing.Size(780, 60);
            this.pnlChan.TabIndex = 1;
            // 
            // btnXuatPdf
            // 
            this.btnXuatPdf.Mau = System.Drawing.Color.FromArgb(45, 106, 79);
            this.btnXuatPdf.Location = new System.Drawing.Point(16, 10);
            this.btnXuatPdf.Name = "btnXuatPdf";
            this.btnXuatPdf.Size = new System.Drawing.Size(130, 40);
            this.btnXuatPdf.TabIndex = 0;
            this.btnXuatPdf.Text = "Xuất PDF";
            this.btnXuatPdf.Click += new System.EventHandler(this.btnXuatPdf_Click);
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.Mau = System.Drawing.Color.FromArgb(82, 138, 106);
            this.btnXuatExcel.Location = new System.Drawing.Point(158, 10);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(130, 40);
            this.btnXuatExcel.TabIndex = 1;
            this.btnXuatExcel.Text = "Xuất Excel";
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            // 
            // btnDong
            // 
            this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnDong.Mau = System.Drawing.Color.FromArgb(120, 120, 120);
            this.btnDong.VienChay = true;
            this.btnDong.Location = new System.Drawing.Point(634, 10);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(130, 40);
            this.btnDong.TabIndex = 2;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // FrmXemHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(780, 620);
            this.Controls.Add(this.pnlViewer);
            this.Controls.Add(this.pnlChan);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(640, 480);
            this.Name = "FrmXemHoaDon";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Xem hóa đơn";
            this.Shown += new System.EventHandler(this.FrmXemHoaDon_Shown);
            this.pnlChan.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlViewer;
        private System.Windows.Forms.Panel pnlChan;
        private GUI.NutTra btnXuatPdf;
        private GUI.NutTra btnXuatExcel;
        private GUI.NutTra btnDong;
    }
}
