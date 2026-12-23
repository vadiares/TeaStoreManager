namespace GUI
{
    partial class FrmDangNhap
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
            this.khungTrai = new GUI.KhungDangNhap();
            this.pnlPhai = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.lblNhanUser = new System.Windows.Forms.Label();
            this.oUser = new GUI.OVien();
            this.lblNhanPass = new System.Windows.Forms.Label();
            this.oPass = new GUI.OVien();
            this.chkHien = new System.Windows.Forms.CheckBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnDangNhap = new GUI.NutTra();
            this.pnlPhai.SuspendLayout();
            this.SuspendLayout();
            // 
            // khungTrai
            // 
            this.khungTrai.Dock = System.Windows.Forms.DockStyle.Left;
            this.khungTrai.Location = new System.Drawing.Point(0, 0);
            this.khungTrai.Name = "khungTrai";
            this.khungTrai.Size = new System.Drawing.Size(300, 470);
            this.khungTrai.TabIndex = 1;
            this.khungTrai.TabStop = false;
            // 
            // pnlPhai
            // 
            this.pnlPhai.BackColor = System.Drawing.Color.White;
            this.pnlPhai.Controls.Add(this.lblTieuDe);
            this.pnlPhai.Controls.Add(this.lblMoTa);
            this.pnlPhai.Controls.Add(this.lblNhanUser);
            this.pnlPhai.Controls.Add(this.oUser);
            this.pnlPhai.Controls.Add(this.lblNhanPass);
            this.pnlPhai.Controls.Add(this.oPass);
            this.pnlPhai.Controls.Add(this.chkHien);
            this.pnlPhai.Controls.Add(this.lblLoi);
            this.pnlPhai.Controls.Add(this.btnDangNhap);
            this.pnlPhai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPhai.Location = new System.Drawing.Point(300, 0);
            this.pnlPhai.Name = "pnlPhai";
            this.pnlPhai.Size = new System.Drawing.Size(480, 470);
            this.pnlPhai.TabIndex = 0;
            this.pnlPhai.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlPhai_Paint);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.lblTieuDe.Location = new System.Drawing.Point(56, 58);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(368, 52);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Đăng nhập";
            // 
            // lblMoTa
            // 
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblMoTa.Location = new System.Drawing.Point(56, 110);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(368, 24);
            this.lblMoTa.TabIndex = 1;
            this.lblMoTa.Text = "Nhập tài khoản của bạn để tiếp tục";
            // 
            // lblNhanUser
            // 
            this.lblNhanUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblNhanUser.ForeColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.lblNhanUser.Location = new System.Drawing.Point(56, 158);
            this.lblNhanUser.Name = "lblNhanUser";
            this.lblNhanUser.Size = new System.Drawing.Size(368, 22);
            this.lblNhanUser.TabIndex = 2;
            this.lblNhanUser.Text = "Tên đăng nhập";
            // 
            // oUser
            // 
            this.oUser.BackColor = System.Drawing.Color.White;
            this.oUser.Location = new System.Drawing.Point(56, 184);
            this.oUser.Name = "oUser";
            this.oUser.Size = new System.Drawing.Size(368, 42);
            this.oUser.TabIndex = 0;
            // 
            // lblNhanPass
            // 
            this.lblNhanPass.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblNhanPass.ForeColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.lblNhanPass.Location = new System.Drawing.Point(56, 244);
            this.lblNhanPass.Name = "lblNhanPass";
            this.lblNhanPass.Size = new System.Drawing.Size(368, 22);
            this.lblNhanPass.TabIndex = 4;
            this.lblNhanPass.Text = "Mật khẩu";
            // 
            // oPass
            // 
            this.oPass.BackColor = System.Drawing.Color.White;
            this.oPass.Location = new System.Drawing.Point(56, 270);
            this.oPass.MatKhau = true;
            this.oPass.Name = "oPass";
            this.oPass.Size = new System.Drawing.Size(368, 42);
            this.oPass.TabIndex = 1;
            // 
            // chkHien
            // 
            this.chkHien.AutoSize = true;
            this.chkHien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkHien.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.chkHien.Location = new System.Drawing.Point(56, 320);
            this.chkHien.Name = "chkHien";
            this.chkHien.Size = new System.Drawing.Size(124, 23);
            this.chkHien.TabIndex = 2;
            this.chkHien.Text = "Hiện mật khẩu";
            this.chkHien.UseVisualStyleBackColor = true;
            this.chkHien.CheckedChanged += new System.EventHandler(this.chkHien_CheckedChanged);
            // 
            // lblLoi
            // 
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblLoi.Location = new System.Drawing.Point(56, 350);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(368, 22);
            this.lblLoi.TabIndex = 7;
            // 
            // btnDangNhap
            // 
            this.btnDangNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangNhap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDangNhap.Location = new System.Drawing.Point(56, 378);
            this.btnDangNhap.Mau = System.Drawing.Color.FromArgb(45, 106, 79);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new System.Drawing.Size(368, 46);
            this.btnDangNhap.TabIndex = 3;
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            // 
            // FrmDangNhap
            // 
            this.AcceptButton = this.btnDangNhap;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(780, 470);
            this.Controls.Add(this.pnlPhai);
            this.Controls.Add(this.khungTrai);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập - Quản lý cửa hàng trà";
            this.Shown += new System.EventHandler(this.FrmDangNhap_Shown);
            this.pnlPhai.ResumeLayout(false);
            this.pnlPhai.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private GUI.KhungDangNhap khungTrai;
        private System.Windows.Forms.Panel pnlPhai;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.Label lblNhanUser;
        private GUI.OVien oUser;
        private System.Windows.Forms.Label lblNhanPass;
        private GUI.OVien oPass;
        private System.Windows.Forms.CheckBox chkHien;
        private System.Windows.Forms.Label lblLoi;
        private GUI.NutTra btnDangNhap;
    }
}
