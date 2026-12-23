using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using BUS;
using DTO;

namespace GUI
{
    /// <summary>Các hàm dựng giao diện dùng chung để các form gọn hơn.</summary>
    internal static class UI
    {
        public static readonly Font FontChuan = new Font("Segoe UI", 10F);
        public static readonly Font FontDam = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font FontTieuDe = new Font("Segoe UI", 13F, FontStyle.Bold);

        /// <summary>Hệ số phóng theo DPI màn hình (100% = 1.0) để kích thước cố định không bị nhỏ trên màn hình 125% / 150%.</summary>
        private static readonly float HeSo = LayHeSoDpi();
        public static int S(int px) => (int)Math.Round(px * HeSo);

        private static float LayHeSoDpi()
        {
            try
            {
                using Graphics g = Graphics.FromHwnd(IntPtr.Zero);
                return g.DpiX / 96f;
            }
            catch
            {
                return 1f;
            }
        }

        public static readonly Color MauMenuChon = Color.FromArgb(38, 88, 66);
        public static readonly Color MauChinh = Color.FromArgb(27, 67, 50);
        public static readonly Color MauNhan = Color.FromArgb(45, 106, 79);
        public static readonly Color MauLa = Color.FromArgb(116, 198, 157);
        public static readonly Color MauXanh = Color.FromArgb(77, 124, 15);
        public static readonly Color MauDo = Color.FromArgb(220, 38, 38);
        public static readonly Color MauCam = Color.FromArgb(217, 119, 6);
        public static readonly Color MauXam = Color.FromArgb(107, 114, 128);
        public static readonly Color MauNen = Color.FromArgb(240, 247, 241);

        // ---------- Thông báo ----------
        public static void ThongBao(string noiDung)
            => MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void CanhBao(string noiDung)
            => MessageBox.Show(noiDung, "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Loi(Exception ex)
        {
            string noiDung = ex is BusinessException || ex is InvalidOperationException
                ? ex.Message
                : "Đã xảy ra lỗi: " + ex.Message;
            MessageBox.Show(noiDung, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool XacNhan(string noiDung)
            => MessageBox.Show(noiDung, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        // ---------- Điều khiển ----------
        public static Button Nut(string text, Color mau, EventHandler click, int rong = 110)
        {
            Button b = new Button
            {
                Text = text,
                Width = S(rong),
                Height = S(34),
                BackColor = mau,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = FontChuan,
                UseVisualStyleBackColor = false,
                Margin = new Padding(0, 0, 8, 0)
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(mau, 0.05f);
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(mau, 0.15f);
            if (click != null) b.Click += click;
            return b;
        }

        public static Label Chu(string text, bool dam = false)
            => new Label
            {
                Text = text,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Font = dam ? FontDam : FontChuan,
                Margin = new Padding(0, 6, 8, 6)
            };

        /// <summary>Hàng trống 0px (tiêu đề trang đã nằm trong banner minh họa).</summary>
        public static Control KhoangTrong() => new Panel { Width = 0, Height = 0, Margin = Padding.Empty };

        public static Label TieuDe(string text)
            => new Label { Text = text, AutoSize = true, Font = FontTieuDe, ForeColor = MauChinh, Margin = new Padding(0, 0, 0, 10) };

        public static TextBox O(int rong = 200)
            => new TextBox { Width = S(rong), Font = FontChuan, Anchor = AnchorStyles.Left | AnchorStyles.Right };

        public static ComboBox Combo(int rong = 200)
            => new ComboBox { Width = S(rong), Font = FontChuan, DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Left | AnchorStyles.Right };

        public static NumericUpDown So(decimal min, decimal max, decimal macDinh = 0, int soLeSauDauPhay = 0, int rong = 120)
            => new NumericUpDown
            {
                Minimum = min,
                Maximum = max,
                Value = macDinh,
                DecimalPlaces = soLeSauDauPhay,
                ThousandsSeparator = true,
                Width = S(rong),
                Font = FontChuan,
                Anchor = AnchorStyles.Left
            };

        // ====================================================================
        //  Bộ thành phần giao diện mới: nút bo góc, thẻ, form nhãn-trên-ô-nhập
        // ====================================================================
        public static readonly Font FontNho = new Font("Segoe UI", 9F);
        public static readonly Color MauVien = Color.FromArgb(214, 229, 218);

        /// <summary>Nút bo góc. vien = true: nút nền trắng viền màu (dùng cho thao tác phụ).</summary>
        public static NutTra NutT(string text, Color mau, EventHandler click, bool vien = false)
            => new NutTra(text, mau, click, vien);

        /// <summary>Thẻ trắng có viền mỏng, có tiêu đề (tùy chọn) và vùng nội dung.</summary>
        public static TheTra The(string tieuDe, Control noiDung, int le = 16)
        {
            TheTra t = new TheTra { TieuDe = tieuDe, Dock = DockStyle.Fill, Padding = new Padding(S(le)) };
            noiDung.Dock = DockStyle.Fill;
            t.Controls.Add(noiDung);
            return t;
        }

        /// <summary>Một trường nhập: nhãn nhỏ ở trên, ô nhập ở dưới (kéo giãn hết chiều ngang).</summary>
        public static Control Truong(string nhan, Control c)
        {
            TableLayoutPanel t = new TableLayoutPanel
            {
                AutoSize = true,
                ColumnCount = 1,
                RowCount = 2,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = new Padding(0, 0, 0, S(12))
            };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label l = new Label
            {
                Text = nhan,
                AutoSize = true,
                Font = FontNho,
                ForeColor = Color.FromArgb(75, 85, 99),
                Margin = new Padding(0, 0, 0, S(4))
            };
            c.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            c.Margin = Padding.Empty;
            t.Controls.Add(l, 0, 0);
            t.Controls.Add(c, 0, 1);
            return t;
        }

        /// <summary>Nhiều trường trên cùng một hàng, chia đều chiều ngang.</summary>
        public static Control Hang(params Control[] truong)
        {
            TableLayoutPanel t = new TableLayoutPanel
            {
                AutoSize = true,
                ColumnCount = truong.Length,
                RowCount = 1,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = Padding.Empty
            };
            for (int i = 0; i < truong.Length; i++)
            {
                t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / truong.Length));
                truong[i].Anchor = AnchorStyles.Left | AnchorStyles.Right;
                truong[i].Margin = new Padding(0, 0, i == truong.Length - 1 ? 0 : S(10), S(12));
                t.Controls.Add(truong[i], i, 0);
            }
            return t;
        }

        /// <summary>Xếp các hàng của form theo chiều dọc, mỗi hàng chiếm hết chiều ngang.</summary>
        public static TableLayoutPanel Form(params Control[] hang)
        {
            TableLayoutPanel t = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1
            };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            foreach (Control c in hang)
            {
                t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                c.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                t.Controls.Add(c);
            }
            return t;
        }

        /// <summary>Nút xếp lưới soCot cột, hàng cao cố định; nút lẻ cuối cùng được kéo dài hết hàng.</summary>
        public static TableLayoutPanel LuoiNut(int soCot, params Control[] nut)
        {
            int soHang = (nut.Length + soCot - 1) / soCot;
            int caoHang = S(40);
            int khe = S(10);
            TableLayoutPanel t = new TableLayoutPanel
            {
                AutoSize = false,
                ColumnCount = soCot,
                RowCount = soHang,
                Height = soHang * (caoHang + khe) - khe,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = new Padding(0, S(4), 0, 0)
            };
            for (int c = 0; c < soCot; c++) t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / soCot));
            for (int r = 0; r < soHang; r++) t.RowStyles.Add(new RowStyle(SizeType.Absolute, caoHang + (r < soHang - 1 ? khe : 0)));

            for (int i = 0; i < nut.Length; i++)
            {
                int cot = i % soCot, hang = i / soCot;
                bool cuoiLe = i == nut.Length - 1 && cot < soCot - 1;
                int span = cuoiLe ? soCot - cot : 1;
                bool cuoiHang = cot + span == soCot;
                Control c = nut[i];
                if (c is CheckBox cb) { cb.AutoSize = false; cb.TextAlign = ContentAlignment.MiddleLeft; }
                c.Dock = DockStyle.Fill;
                c.Margin = new Padding(0, 0, cuoiHang ? 0 : khe, hang < soHang - 1 ? khe : 0);
                t.Controls.Add(c, cot, hang);
                if (span > 1) t.SetColumnSpan(c, span);
            }
            return t;
        }

        public static FlowLayoutPanel HangNut(params Control[] nut)
        {
            FlowLayoutPanel f = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                Margin = new Padding(0),
                Padding = new Padding(0, 4, 0, 4)
            };
            f.Controls.AddRange(nut);
            return f;
        }

        /// <summary>Bảng 2 cột (nhãn | ô nhập) dùng cho form nhập liệu.</summary>
        public static TableLayoutPanel BangNhap()
        {
            TableLayoutPanel t = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                Padding = new Padding(4)
            };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            return t;
        }

        public static void ThemDong(TableLayoutPanel t, string nhan, Control c)
        {
            int hang = t.RowCount++;
            t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            t.Controls.Add(Chu(nhan), 0, hang);
            c.Margin = new Padding(0, 3, 0, 3);
            t.Controls.Add(c, 1, hang);
        }

        public static DataGridView Luoi()
        {
            LuoiTra g = new LuoiTra { Dock = DockStyle.Fill };
            g.ColumnHeadersHeight = S(38);
            g.RowTemplate.Height = S(34);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(S(8), 0, S(8), 0);
            g.DefaultCellStyle.Padding = new Padding(S(8), 0, S(8), 0);
            return g;
        }

        /// <summary>Thêm cột vào lưới: tiêu đề, tên thuộc tính, định dạng, độ rộng tương đối, canh phải.</summary>
        public static void Cot(this DataGridView g, string tieuDe, string thuocTinh, string dinhDang = null, float doRong = 100, bool canhPhai = false)
        {
            DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn
            {
                HeaderText = tieuDe,
                DataPropertyName = thuocTinh,
                Name = thuocTinh,
                FillWeight = doRong,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            if (dinhDang != null) c.DefaultCellStyle.Format = dinhDang;
            if (canhPhai)
            {
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            g.Columns.Add(c);
        }

        /// <summary>Dòng đang được chọn (null nếu chưa chọn dòng nào).</summary>
        public static T Chon<T>(this DataGridView g) where T : class
            => g.SelectedRows.Count > 0 ? g.SelectedRows[0].DataBoundItem as T : null;

        public static void GanDuLieu<T>(this DataGridView g, IList<T> ds)
        {
            g.DataSource = null;
            g.DataSource = new BindingList<T>(ds.ToList());
            g.ClearSelection();
        }

        public static string TienTe(decimal x) => FormatHelper.Tien(x);

        /// <summary>Đọc số tiền người dùng gõ (chấp nhận dấu . , ngăn cách hàng nghìn).</summary>
        public static bool DocTien(string s, out decimal giaTri)
        {
            giaTri = 0;
            if (string.IsNullOrWhiteSpace(s)) return false;
            string sach = new string(s.Where(char.IsDigit).ToArray());
            return decimal.TryParse(sach, out giaTri);
        }

        // ---------- Ảnh sản phẩm ----------
        public static string ThuMucAnh => Path.Combine(AppContext.BaseDirectory, "Images");

        public static string DuongDanDayDu(string tuongDoi)
            => string.IsNullOrWhiteSpace(tuongDoi) ? null : Path.Combine(AppContext.BaseDirectory, tuongDoi);

        /// <summary>Nạp ảnh không khóa file. Trả về null nếu không có ảnh / lỗi.</summary>
        public static Image NapAnh(string tuongDoi)
        {
            try
            {
                string full = DuongDanDayDu(tuongDoi);
                if (full == null || !File.Exists(full)) return null;
                using FileStream fs = new FileStream(full, FileMode.Open, FileAccess.Read, FileShare.Read);
                using Image tam = Image.FromStream(fs);
                return new Bitmap(tam);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Chép ảnh người dùng chọn vào thư mục Images cạnh file .exe, trả về đường dẫn tương đối.</summary>
        public static string LuuAnhVaoThuMuc(string nguon)
        {
            Directory.CreateDirectory(ThuMucAnh);
            string ten = Guid.NewGuid().ToString("N").Substring(0, 12) + Path.GetExtension(nguon).ToLowerInvariant();
            File.Copy(nguon, Path.Combine(ThuMucAnh, ten), true);
            return Path.Combine("Images", ten);
        }

        // ---------- Xuất file ----------
        public static void MoFile(string duongDan)
        {
            try
            {
                Process.Start(new ProcessStartInfo(duongDan) { UseShellExecute = true });
            }
            catch
            {
                // không mở được thì thôi, file vẫn đã được lưu
            }
        }

        public static void XuatHoaDonPdf(HoaDonDTO hd, HoaDonBUS bus)
        {
            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "PDF (*.pdf)|*.pdf",
                FileName = $"HoaDon_{hd.MaHD:D6}.pdf"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            try
            {
                bus.XuatPdf(hd, sfd.FileName);
                MoFile(sfd.FileName);
            }
            catch (Exception ex) { Loi(ex); }
        }

        public static void XuatHoaDonExcel(HoaDonDTO hd, HoaDonBUS bus)
        {
            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"HoaDon_{hd.MaHD:D6}.xlsx"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            try
            {
                bus.XuatExcel(hd, sfd.FileName);
                MoFile(sfd.FileName);
            }
            catch (Exception ex) { Loi(ex); }
        }

        /// <summary>Hộp chọn đường dẫn lưu file Excel, trả về null nếu bấm Hủy.</summary>
        public static string ChonNoiLuuExcel(string tenGoiY)
        {
            using SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = tenGoiY };
            return sfd.ShowDialog() == DialogResult.OK ? sfd.FileName : null;
        }
    }

    /// <summary>Hộp thoại nhập nhanh vài trường văn bản (thêm khách, đổi mật khẩu...).</summary>
    internal class FrmHoi : Form
    {
        private readonly List<TextBox> _o = new List<TextBox>();
        public string[] KetQua { get; private set; }

        public FrmHoi(string tieuDe, params (string nhan, string giaTri, bool matKhau)[] truong)
        {
            Text = tieuDe;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = UI.FontChuan;
            ClientSize = new Size(420, 60 + truong.Length * 40 + 60);

            TableLayoutPanel t = UI.BangNhap();
            t.Dock = DockStyle.Top;
            foreach (var f in truong)
            {
                TextBox tb = UI.O(260);
                tb.Text = f.giaTri ?? "";
                tb.UseSystemPasswordChar = f.matKhau;
                _o.Add(tb);
                UI.ThemDong(t, f.nhan, tb);
            }

            Button ok = UI.Nut("Đồng ý", UI.MauNhan, null, 100);
            ok.DialogResult = DialogResult.OK;
            Button huy = UI.Nut("Hủy", UI.MauXam, null, 100);
            huy.DialogResult = DialogResult.Cancel;

            FlowLayoutPanel nut = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
            nut.Controls.Add(huy);
            nut.Controls.Add(ok);

            Controls.Add(t);
            Controls.Add(nut);
            AcceptButton = ok;
            CancelButton = huy;

            FormClosing += (s, e) =>
            {
                if (DialogResult == DialogResult.OK) KetQua = _o.Select(x => x.Text).ToArray();
            };
        }

        public static string[] Hoi(string tieuDe, params (string nhan, string giaTri, bool matKhau)[] truong)
        {
            using FrmHoi f = new FrmHoi(tieuDe, truong);
            return f.ShowDialog() == DialogResult.OK ? f.KetQua : null;
        }
    }

    /// <summary>Biểu đồ cột đơn giản vẽ bằng GDI+ (không cần thư viện ngoài).</summary>
    public class BieuDoCot : Control
    {
        private List<(string nhan, decimal giaTri)> _du = new List<(string, decimal)>();

        public BieuDoCot()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 8.5F);
        }

        public void DatDuLieu(IEnumerable<(string nhan, decimal giaTri)> du)
        {
            _du = du.ToList();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_du.Count == 0)
            {
                TextRenderer.DrawText(g, "Chưa có dữ liệu", Font, ClientRectangle, Color.Gray,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            const int le = 12, duoi = 34, tren = 22;
            Rectangle vung = new Rectangle(le, tren, Width - 2 * le, Height - tren - duoi);
            decimal max = _du.Max(x => x.giaTri);
            if (max <= 0) max = 1;

            float rongCot = (float)vung.Width / _du.Count;
            float rongVe = Math.Min(rongCot * 0.6f, 60f);

            using Brush cot = new SolidBrush(UI.MauNhan);
            for (int i = 0; i < _du.Count; i++)
            {
                float cao = (float)(_du[i].giaTri / max) * vung.Height;
                float x = vung.Left + i * rongCot + (rongCot - rongVe) / 2;
                float y = vung.Bottom - cao;
                g.FillRectangle(cot, x, y, rongVe, cao);

                string giaTri = _du[i].giaTri >= 1_000_000m
                    ? (_du[i].giaTri / 1_000_000m).ToString("0.#") + " tr"
                    : (_du[i].giaTri / 1000m).ToString("0.#") + " k";
                SizeF sg = g.MeasureString(giaTri, Font);
                g.DrawString(giaTri, Font, Brushes.Black, x + (rongVe - sg.Width) / 2, y - 16);

                SizeF sn = g.MeasureString(_du[i].nhan, Font);
                if (sn.Width <= rongCot + 4)
                    g.DrawString(_du[i].nhan, Font, Brushes.DimGray, vung.Left + i * rongCot + (rongCot - sn.Width) / 2, vung.Bottom + 6);
            }

            using Pen but = new Pen(Color.LightGray);
            g.DrawLine(but, vung.Left, vung.Bottom, vung.Right, vung.Bottom);
        }
    }
}

namespace GUI
{
    /// <summary>Ô nhập có viền mỏng, đổi màu khi đang focus (dùng cho màn hình đăng nhập).</summary>
    public class OVien : Panel
    {
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TextBox Box { get; }
        private bool _focus;

        /// <summary>Hiện ô nhập dạng dấu chấm (mật khẩu).</summary>
        [Category("Tùy chỉnh"), DefaultValue(false)]
        public bool MatKhau
        {
            get => Box.UseSystemPasswordChar;
            set => Box.UseSystemPasswordChar = value;
        }

        public OVien() : this(false) { }

        public OVien(bool matKhau)
        {
            BackColor = Color.White;
            Box = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11F),
                UseSystemPasswordChar = matKhau
            };
            Controls.Add(Box);
            Box.GotFocus += (s, e) => { _focus = true; Invalidate(); };
            Box.LostFocus += (s, e) => { _focus = false; Invalidate(); };
            Click += (s, e) => Box.Focus();
            Canh();
        }

        private void Canh()
        {
            int le = UI.S(12);
            Box.Left = le;
            Box.Width = Math.Max(10, Width - 2 * le);
            Box.Top = (Height - Box.Height) / 2;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Box != null) Canh();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using Pen but = new Pen(_focus ? UI.MauNhan : Color.FromArgb(209, 213, 219), _focus ? 2f : 1f);
            float d = but.Width / 2f;
            e.Graphics.DrawRectangle(but, d, d, Width - but.Width, Height - but.Width);
        }
    }

    /// <summary>Nút bo góc tự vẽ: nền đặc (chính) hoặc nền trắng viền màu (phụ), có hover / nhấn / vô hiệu.</summary>
    public class NutTra : Control, IButtonControl
    {
        private bool _hover, _down;
        private Color _mau;
        private bool _vien;

        /// <summary>Màu chủ đạo của nút.</summary>
        [Category("Tùy chỉnh")]
        public Color Mau { get => _mau; set { _mau = value; Invalidate(); } }

        /// <summary>true: nền trắng, chỉ viền và chữ có màu (nút phụ).</summary>
        [Category("Tùy chỉnh"), DefaultValue(false)]
        public bool VienChay { get => _vien; set { _vien = value; Invalidate(); } }

        [Category("Behavior"), DefaultValue(DialogResult.None)]
        public DialogResult DialogResult { get; set; }

        public void NotifyDefault(bool value) { }
        public void PerformClick() { if (Enabled) OnClick(EventArgs.Empty); }

        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        public NutTra() : this("", Color.FromArgb(45, 106, 79), null, false) { }

        public NutTra(string text, Color mau, EventHandler click, bool vien = false)
        {
            Text = text;
            Mau = mau;
            VienChay = vien;
            Size = new Size(UI.S(110), UI.S(40));
            Cursor = Cursors.Hand;
            Font = UI.FontDam;
            Margin = Padding.Empty;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            if (click != null) Click += click;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space) OnClick(EventArgs.Empty);
            base.OnKeyUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? Color.White);

            Color nen, chu, vien;
            if (!Enabled)
            {
                nen = VienChay ? Color.White : Color.FromArgb(229, 231, 235);
                chu = Color.FromArgb(156, 163, 175);
                vien = Color.FromArgb(229, 231, 235);
            }
            else if (VienChay)
            {
                nen = _down ? Color.FromArgb(220, 238, 226) : _hover ? Color.FromArgb(236, 246, 239) : Color.White;
                chu = Mau;
                vien = Mau;
            }
            else
            {
                nen = _down ? ControlPaint.Dark(Mau, 0.15f) : _hover ? ControlPaint.Dark(Mau, 0.06f) : Mau;
                chu = Color.White;
                vien = nen;
            }

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            int d = UI.S(8) * 2;
            using GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            using (Brush b = new SolidBrush(nen)) g.FillPath(b, p);
            using (Pen pen = new Pen(vien, VienChay ? 1.5f : 1f)) g.DrawPath(pen, p);

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, chu,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Thẻ trắng có viền mỏng. Thuộc tính TieuDe vẽ tiêu đề ở trên; các control con (Dock = Fill...) nằm dưới tiêu đề.</summary>
    public class TheTra : Panel
    {
        private string _tieuDe = "";

        public TheTra()
        {
            BackColor = Color.White;
            Padding = new Padding(16);
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        /// <summary>Tiêu đề hiển thị ở đầu thẻ (để trống nếu không cần).</summary>
        [Category("Tùy chỉnh"), DefaultValue("")]
        public string TieuDe
        {
            get => _tieuDe;
            set { _tieuDe = value ?? ""; PerformLayout(); Invalidate(); }
        }

        private int CaoTieuDe => _tieuDe.Length == 0 ? 0 : (int)Math.Round(36 * DeviceDpi / 96f);

        // Vùng dành cho control con: trừ Padding và phần tiêu đề
        public override Rectangle DisplayRectangle
        {
            get
            {
                Rectangle r = base.DisplayRectangle;
                int h = CaoTieuDe;
                return new Rectangle(r.X, r.Y + h, r.Width, Math.Max(0, r.Height - h));
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen but = new Pen(UI.MauVien))
                e.Graphics.DrawRectangle(but, 0, 0, Width - 1, Height - 1);
            if (_tieuDe.Length > 0)
            {
                Rectangle vung = new Rectangle(Padding.Left, Padding.Top, Math.Max(0, Width - Padding.Horizontal), CaoTieuDe);
                TextRenderer.DrawText(e.Graphics, _tieuDe, UI.FontTieuDe, vung, UI.MauChinh,
                    TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
        }
    }

    /// <summary>Lưới dữ liệu đã định kiểu sẵn (tiêu đề sáng, đường kẻ ngang mảnh); cột thêm trong Designer.</summary>
    public class LuoiTra : DataGridView
    {
        public LuoiTra()
        {
            ReadOnly = true;
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToResizeRows = false;
            MultiSelect = false;
            RowHeadersVisible = false;
            SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AutoGenerateColumns = false;
            BackgroundColor = Color.White;
            BorderStyle = BorderStyle.None;
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            GridColor = Color.FromArgb(226, 236, 228);
            EnableHeadersVisualStyles = false;
            Font = new Font("Segoe UI", 10F);

            Color nenDau = Color.FromArgb(232, 241, 234);
            ColumnHeadersDefaultCellStyle.BackColor = nenDau;
            ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(27, 67, 50);
            ColumnHeadersDefaultCellStyle.SelectionBackColor = nenDau;   // tránh tiêu đề cột đầu bị xanh dương
            ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(27, 67, 50);
            ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            ColumnHeadersHeight = 38;
            RowTemplate.Height = 34;
            DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 251, 248);
            DefaultCellStyle.SelectionBackColor = Color.FromArgb(209, 236, 219);
            DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        // Cột canh phải thì tiêu đề cũng canh phải
        protected override void OnColumnAdded(DataGridViewColumnEventArgs e)
        {
            base.OnColumnAdded(e);
            CanhTieuDe();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            CanhTieuDe();
        }

        private void CanhTieuDe()
        {
            foreach (DataGridViewColumn c in Columns)
                if (c.DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleRight)
                    c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }

    /// <summary>Mục menu bên trái: tự vẽ để căn lề chữ và thanh nhấn màu cho mục đang chọn.</summary>
    public class NutMenu : Control
    {
        private bool _chon, _hover;

        /// <summary>true: mục đang được chọn (nền đậm + thanh nhấn màu lá).</summary>
        [DefaultValue(false)]
        public bool DangChon
        {
            get => _chon;
            set { _chon = value; Invalidate(); }
        }

        public NutMenu() : this("") { }

        public NutMenu(string text)
        {
            Text = text;
            Height = UI.S(44);
            Margin = Padding.Empty;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }
        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(_chon || _hover ? UI.MauMenuChon : UI.MauChinh);
            if (_chon)
            {
                using Brush b = new SolidBrush(UI.MauLa);
                e.Graphics.FillRectangle(b, 0, 0, UI.S(4), Height);
            }
            Rectangle vung = new Rectangle(UI.S(28), 0, Width - UI.S(28), Height);
            TextRenderer.DrawText(e.Graphics, Text, _chon ? UI.FontDam : UI.FontChuan, vung,
                _chon ? Color.White : Color.FromArgb(203, 226, 211),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
