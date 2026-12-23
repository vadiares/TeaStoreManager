using System.ComponentModel;
using System.Drawing.Drawing2D;
using BUS;

namespace GUI
{
    /// <summary>Mỗi trang có một cảnh minh họa riêng.</summary>
    public enum Canh { BanHang, HoaDon, KhachHang, SanPham, NhapHang, DanhMuc, ThongKe, TaiKhoan }

    /// <summary>
    /// Minh họa chủ đề trà vẽ bằng GDI+ (lá trà, tách, ấm, hộp, thùng, ruộng chè) - không cần file ảnh.
    /// Mọi hàm vẽ nhận vùng chữ nhật và tự co giãn theo vùng đó.
    /// </summary>
    internal static class TraArt
    {
        // ---------- bảng màu ----------
        public static readonly Color XanhDam = Color.FromArgb(27, 67, 50);
        public static readonly Color XanhTra = Color.FromArgb(45, 106, 79);
        public static readonly Color XanhLa = Color.FromArgb(82, 183, 136);
        public static readonly Color XanhNon = Color.FromArgb(149, 213, 178);
        public static readonly Color XanhNhat = Color.FromArgb(216, 243, 220);
        public static readonly Color NuocTra = Color.FromArgb(190, 196, 90);
        public static readonly Color Nau = Color.FromArgb(139, 94, 60);
        public static readonly Color NauNhat = Color.FromArgb(205, 165, 118);
        public static readonly Color Kem = Color.FromArgb(252, 248, 236);
        public static readonly Color Vang = Color.FromArgb(226, 184, 82);

        // ---------- tiện ích ----------
        private static void Chuan(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        }

        private static Color Alpha(Color c, int a) => Color.FromArgb(a, c);

        private static Color Tron(Color a, Color b, float t)
            => Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));

        public static GraphicsPath BoGoc(RectangleF r, float bk)
        {
            float d = Math.Max(1f, bk * 2);
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        // ---------- lá trà ----------
        /// <summary>Một chiếc lá: gốc tại (x, y), hướng theo góc (độ, 0 = sang phải, âm = lên trên), dài "dai".</summary>
        public static void VeLa(Graphics g, float x, float y, float dai, float gocDo, Color mau, Color gan)
        {
            Chuan(g);
            GraphicsState st = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform(gocDo);

            float r = dai * 0.30f;
            using GraphicsPath p = new GraphicsPath();
            p.AddBezier(0, 0, dai * 0.25f, -r * 1.35f, dai * 0.70f, -r * 1.15f, dai, 0);
            p.AddBezier(dai, 0, dai * 0.70f, r * 1.15f, dai * 0.25f, r * 1.35f, 0, 0);
            p.CloseFigure();

            using (Brush b = new SolidBrush(mau)) g.FillPath(b, p);

            using Pen pen = new Pen(gan, Math.Max(1f, dai * 0.025f));
            g.DrawLine(pen, 0, 0, dai * 0.92f, 0);
            for (float t = 0.28f; t < 0.80f; t += 0.18f)
            {
                float dx = dai * 0.12f, dy = r * 0.62f * (1.1f - t);
                g.DrawLine(pen, dai * t, 0, dai * t + dx, -dy);
                g.DrawLine(pen, dai * t, 0, dai * t + dx, dy);
            }
            g.Restore(st);
        }

        /// <summary>Lá rải ngẫu nhiên, mờ - làm họa tiết nền. "seed" cố định để không bị nhấp nháy.</summary>
        public static void VeLaRai(Graphics g, RectangleF v, int seed, int soLa, Color mau)
        {
            Random rd = new Random(seed);
            for (int i = 0; i < soLa; i++)
            {
                float x = v.X + (float)rd.NextDouble() * v.Width;
                float y = v.Y + (float)rd.NextDouble() * v.Height;
                float dai = Math.Max(10f, Math.Min(v.Height, 130f) * (0.18f + 0.22f * (float)rd.NextDouble()));
                VeLa(g, x, y, dai, rd.Next(0, 360), Alpha(mau, 45 + rd.Next(40)), Alpha(Color.White, 60));
            }
        }

        /// <summary>Cành trà "một tôm hai lá": một búp non và hai lá.</summary>
        public static void VeCanhTra(Graphics g, RectangleF v)
        {
            Chuan(g);
            float cx = v.X + v.Width / 2f, day = v.Bottom;
            float h = Math.Min(v.Height, v.Width * 2.2f);

            using (Pen cuong = new Pen(XanhTra, Math.Max(2f, h * 0.035f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawBezier(cuong, cx, day, cx - h * 0.06f, day - h * 0.35f, cx + h * 0.06f, day - h * 0.55f, cx, day - h * 0.78f);

            VeLa(g, cx, day - h * 0.42f, h * 0.46f, -155, XanhLa, XanhTra);
            VeLa(g, cx, day - h * 0.56f, h * 0.46f, -28, XanhNon, XanhTra);
            VeLa(g, cx, day - h * 0.76f, h * 0.30f, -92, XanhNhat, XanhTra);   // búp non
        }

        // ---------- tách trà ----------
        public static void VeTachTra(Graphics g, RectangleF v, bool khoi)
        {
            Chuan(g);
            float w = v.Width, h = v.Height;
            float bx = v.X + w * 0.10f, bw = w * 0.62f;
            float topY = v.Y + h * 0.42f, bh = h * 0.38f;
            float rimH = bh * 0.30f;

            // bóng + đĩa lót
            using (Brush b = new SolidBrush(Alpha(Color.Black, 35))) g.FillEllipse(b, v.X + w * 0.02f, v.Y + h * 0.80f, w * 0.86f, h * 0.15f);
            using (Brush b = new SolidBrush(Kem)) g.FillEllipse(b, v.X, v.Y + h * 0.75f, w * 0.84f, h * 0.15f);
            using (Pen p = new Pen(NauNhat, 1.5f)) g.DrawEllipse(p, v.X, v.Y + h * 0.75f, w * 0.84f, h * 0.15f);

            // quai tách
            float dayQuai = Math.Max(3f, h * 0.07f);
            using (Pen p = new Pen(NauNhat, dayQuai + 2f)) g.DrawArc(p, bx + bw - w * 0.09f, topY + bh * 0.05f, w * 0.26f, bh * 0.62f, -90, 180);
            using (Pen p = new Pen(Color.White, dayQuai)) g.DrawArc(p, bx + bw - w * 0.09f, topY + bh * 0.05f, w * 0.26f, bh * 0.62f, -90, 180);

            // thân tách (nửa elip dưới) + lá trang trí
            using (Brush b = new SolidBrush(Color.White)) g.FillPie(b, bx, topY - bh, bw, bh * 2, 0, 180);
            using (Pen p = new Pen(NauNhat, 1.5f)) g.DrawPie(p, bx, topY - bh, bw, bh * 2, 0, 180);
            VeLa(g, bx + bw * 0.28f, topY + bh * 0.55f, bw * 0.44f, -22, XanhLa, XanhTra);

            // miệng tách + mặt nước trà
            using (Brush b = new SolidBrush(Kem)) g.FillEllipse(b, bx, topY - rimH / 2, bw, rimH);
            using (Pen p = new Pen(NauNhat, 1.5f)) g.DrawEllipse(p, bx, topY - rimH / 2, bw, rimH);
            using (Brush b = new SolidBrush(NuocTra)) g.FillEllipse(b, bx + bw * 0.06f, topY - rimH * 0.38f, bw * 0.88f, rimH * 0.76f);

            if (khoi)
            {
                using Pen hoi = new Pen(Alpha(Color.White, 175), Math.Max(2f, h * 0.035f)) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                float y0 = topY - rimH * 0.6f, s = w * 0.05f;
                for (int k = 0; k < 3; k++)
                {
                    float x = bx + bw * (0.25f + 0.25f * k);
                    g.DrawBezier(hoi, x, y0, x - s, y0 - h * 0.10f, x + s, y0 - h * 0.18f, x, y0 - h * 0.27f);
                }
            }
        }

        // ---------- ấm trà ----------
        public static void VeAmTra(Graphics g, RectangleF v)
        {
            Chuan(g);
            float w = v.Width, h = v.Height;
            float day = Math.Max(4f, h * 0.075f);

            // vòi + quai (vẽ trước để thân che chân)
            using (Pen p = new Pen(Nau, day) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawBezier(p, v.X + w * 0.28f, v.Y + h * 0.62f, v.X + w * 0.12f, v.Y + h * 0.64f, v.X + w * 0.12f, v.Y + h * 0.42f, v.X + w * 0.03f, v.Y + h * 0.36f);
                g.DrawArc(p, v.X + w * 0.62f, v.Y + h * 0.40f, w * 0.28f, h * 0.40f, -80, 160);
            }

            // thân, nắp, núm
            using (Brush b = new SolidBrush(Nau)) g.FillEllipse(b, v.X + w * 0.22f, v.Y + h * 0.30f, w * 0.56f, h * 0.62f);
            using (Brush b = new SolidBrush(Alpha(NauNhat, 120))) g.FillEllipse(b, v.X + w * 0.30f, v.Y + h * 0.38f, w * 0.22f, h * 0.22f);
            using (Brush b = new SolidBrush(Tron(Nau, Color.Black, 0.2f))) g.FillEllipse(b, v.X + w * 0.34f, v.Y + h * 0.24f, w * 0.32f, h * 0.12f);
            using (Brush b = new SolidBrush(NauNhat)) g.FillEllipse(b, v.X + w * 0.45f, v.Y + h * 0.14f, w * 0.10f, w * 0.10f);

            // lá trang trí trên thân ấm
            VeLa(g, v.X + w * 0.38f, v.Y + h * 0.72f, w * 0.22f, -35, XanhNon, Nau);

            // đế ấm
            using (Brush b = new SolidBrush(Tron(Nau, Color.Black, 0.3f))) g.FillEllipse(b, v.X + w * 0.32f, v.Y + h * 0.88f, w * 0.36f, h * 0.08f);
        }

        // ---------- hộp trà ----------
        public static void VeHop(Graphics g, RectangleF v, Color thanh)
        {
            Chuan(g);
            float w = v.Width, h = v.Height;
            float bk = Math.Max(2f, w * 0.06f);

            RectangleF than = new RectangleF(v.X + w * 0.07f, v.Y + h * 0.16f, w * 0.86f, h * 0.84f);
            using (GraphicsPath p = BoGoc(than, bk))
            using (Brush b = new SolidBrush(thanh)) g.FillPath(b, p);

            RectangleF nap = new RectangleF(v.X, v.Y, w, h * 0.22f);
            using (GraphicsPath p = BoGoc(nap, bk))
            using (Brush b = new SolidBrush(Tron(thanh, Color.Black, 0.25f))) g.FillPath(b, p);

            RectangleF nhan = new RectangleF(v.X + w * 0.20f, v.Y + h * 0.40f, w * 0.60f, h * 0.42f);
            using (GraphicsPath p = BoGoc(nhan, bk * 1.4f))
            using (Brush b = new SolidBrush(Kem)) g.FillPath(b, p);
            VeLa(g, nhan.X + nhan.Width * 0.16f, nhan.Y + nhan.Height * 0.68f, nhan.Width * 0.66f, -28, XanhLa, XanhTra);
        }

        // ---------- thùng hàng ----------
        public static void VeThung(Graphics g, RectangleF v)
        {
            Chuan(g);
            float w = v.Width, h = v.Height;

            // lá chè thò ra khỏi thùng (vẽ trước)
            float cx = v.X + w * 0.5f, miengY = v.Y + h * 0.34f;
            VeLa(g, cx - w * 0.12f, miengY + 4, h * 0.34f, -118, XanhLa, XanhTra);
            VeLa(g, cx + w * 0.10f, miengY + 4, h * 0.36f, -62, XanhNon, XanhTra);
            VeLa(g, cx, miengY + 4, h * 0.38f, -90, XanhTra, XanhNon);

            RectangleF than = new RectangleF(v.X, v.Y + h * 0.32f, w, h * 0.68f);
            using (GraphicsPath p = BoGoc(than, 4))
            using (Brush b = new SolidBrush(Nau)) g.FillPath(b, p);

            Color toi = Tron(Nau, Color.Black, 0.28f);
            using (Pen p = new Pen(toi, 2f))
            {
                g.DrawLine(p, than.X + 3, than.Y + than.Height * 0.40f, than.Right - 3, than.Y + than.Height * 0.40f);
                g.DrawLine(p, than.X + 3, than.Y + than.Height * 0.72f, than.Right - 3, than.Y + than.Height * 0.72f);
            }
            using (Brush b = new SolidBrush(toi))
            {
                g.FillRectangle(b, than.X, than.Y, w * 0.09f, than.Height);
                g.FillRectangle(b, than.Right - w * 0.09f, than.Y, w * 0.09f, than.Height);
            }
            // tay cầm + nhãn
            RectangleF tay = new RectangleF(v.X + w * 0.36f, than.Y + than.Height * 0.10f, w * 0.28f, than.Height * 0.13f);
            using (GraphicsPath p = BoGoc(tay, tay.Height / 2))
            using (Brush b = new SolidBrush(toi)) g.FillPath(b, p);
            RectangleF nhan = new RectangleF(v.X + w * 0.30f, than.Y + than.Height * 0.46f, w * 0.40f, than.Height * 0.40f);
            using (GraphicsPath p = BoGoc(nhan, 3))
            using (Brush b = new SolidBrush(Kem)) g.FillPath(b, p);
            VeLa(g, nhan.X + nhan.Width * 0.18f, nhan.Y + nhan.Height * 0.70f, nhan.Width * 0.62f, -25, XanhLa, XanhTra);
        }

        // ---------- chén trà nhỏ (kiểu chén mắt trâu, không quai) ----------
        public static void VeChen(Graphics g, RectangleF v)
        {
            Chuan(g);
            float w = v.Width, h = v.Height;
            float topY = v.Y + h * 0.30f, bh = h * 0.62f, rimH = h * 0.22f;
            using (Brush b = new SolidBrush(Color.White)) g.FillPie(b, v.X, topY - bh, w, bh * 2, 0, 180);
            using (Pen p = new Pen(NauNhat, 1.2f)) g.DrawPie(p, v.X, topY - bh, w, bh * 2, 0, 180);
            VeLa(g, v.X + w * 0.28f, topY + bh * 0.48f, w * 0.42f, -20, XanhLa, XanhTra);
            using (Brush b = new SolidBrush(Kem)) g.FillEllipse(b, v.X, topY - rimH / 2, w, rimH);
            using (Pen p = new Pen(NauNhat, 1.2f)) g.DrawEllipse(p, v.X, topY - rimH / 2, w, rimH);
            using (Brush b = new SolidBrush(NuocTra)) g.FillEllipse(b, v.X + w * 0.07f, topY - rimH * 0.36f, w * 0.86f, rimH * 0.72f);
        }

        // ---------- người đội nón lá nhắm mắt thưởng trà ----------
        public static void VeNguoiUongTra(Graphics g, RectangleF v)
        {
            Chuan(g);
            float w = v.Width, h = v.Height, cx = v.X + w / 2f, y = v.Y;
            Color da = Color.FromArgb(242, 197, 160);
            Color toc = Color.FromArgb(58, 40, 36);
            Color ao = Vang;
            Color aoToi = Tron(Vang, Color.Black, 0.18f);

            // thân + vai (áo bà ba vàng nghệ), cổ áo xanh
            using (Brush b = new SolidBrush(ao)) g.FillEllipse(b, cx - w * 0.40f, y + h * 0.68f, w * 0.80f, h * 0.70f);
            using (Brush b = new SolidBrush(Tron(da, Color.Black, 0.07f))) g.FillRectangle(b, cx - w * 0.055f, y + h * 0.56f, w * 0.11f, h * 0.16f);
            using (Brush b = new SolidBrush(XanhLa)) g.FillPie(b, cx - w * 0.13f, y + h * 0.62f, w * 0.26f, h * 0.18f, 0, 180);

            // tóc hai bên mặt (vẽ trước, mặt che phần giữa)
            using (Brush b = new SolidBrush(toc))
            {
                g.FillEllipse(b, cx - w * 0.175f, y + h * 0.27f, w * 0.10f, h * 0.31f);
                g.FillEllipse(b, cx + w * 0.075f, y + h * 0.27f, w * 0.10f, h * 0.31f);
            }

            // khuôn mặt
            RectangleF mat = new RectangleF(cx - w * 0.15f, y + h * 0.22f, w * 0.30f, h * 0.38f);
            using (Brush b = new SolidBrush(da)) g.FillEllipse(b, mat);
            using (Brush b = new SolidBrush(Alpha(Color.FromArgb(238, 110, 110), 95)))
            {
                g.FillEllipse(b, mat.X + mat.Width * 0.06f, mat.Y + mat.Height * 0.60f, mat.Width * 0.24f, mat.Height * 0.12f);
                g.FillEllipse(b, mat.Right - mat.Width * 0.30f, mat.Y + mat.Height * 0.60f, mat.Width * 0.24f, mat.Height * 0.12f);
            }

            // mắt nhắm cười (vòng cung hướng lên) + miệng cười
            float eyeY = mat.Y + mat.Height * 0.47f, ew = mat.Width * 0.24f;
            using (Pen p = new Pen(toc, Math.Max(1.5f, h * 0.022f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawArc(p, mat.X + mat.Width * 0.14f, eyeY, ew, ew * 0.7f, 200, 140);
                g.DrawArc(p, mat.Right - mat.Width * 0.14f - ew, eyeY, ew, ew * 0.7f, 200, 140);
                g.DrawArc(p, cx - mat.Width * 0.11f, mat.Y + mat.Height * 0.70f, mat.Width * 0.22f, mat.Height * 0.13f, 20, 140);
            }

            // nón lá + dây nón
            float vanh = y + h * 0.31f;
            using (Brush b = new SolidBrush(NauNhat))
            {
                g.FillPolygon(b, new[] { new PointF(cx, y), new PointF(cx + w * 0.42f, vanh), new PointF(cx - w * 0.42f, vanh) });
                g.FillEllipse(b, cx - w * 0.42f, vanh - h * 0.045f, w * 0.84f, h * 0.09f);
            }
            using (Pen p = new Pen(Tron(NauNhat, Color.Black, 0.22f), 1f))
                for (int i = -3; i <= 3; i++) g.DrawLine(p, cx, y, cx + i * w * 0.12f, vanh);
            using (Pen p = new Pen(Color.FromArgb(205, 70, 70), Math.Max(1.2f, h * 0.015f)))
            {
                g.DrawLine(p, cx - w * 0.14f, vanh + h * 0.02f, cx - w * 0.10f, mat.Bottom - h * 0.04f);
                g.DrawLine(p, cx + w * 0.14f, vanh + h * 0.02f, cx + w * 0.10f, mat.Bottom - h * 0.04f);
            }

            // hai tay áo đưa lên ôm chén
            using (Pen p = new Pen(aoToi, w * 0.13f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawBezier(p, cx - w * 0.34f, y + h * 0.95f, cx - w * 0.38f, y + h * 0.82f, cx - w * 0.22f, y + h * 0.86f, cx - w * 0.15f, y + h * 0.80f);
                g.DrawBezier(p, cx + w * 0.34f, y + h * 0.95f, cx + w * 0.38f, y + h * 0.82f, cx + w * 0.22f, y + h * 0.86f, cx + w * 0.15f, y + h * 0.80f);
            }

            // chén trà + hai bàn tay ôm chén
            float cw = w * 0.30f, ch = h * 0.27f;
            VeChen(g, new RectangleF(cx - cw / 2, y + h * 0.66f, cw, ch));
            using (Brush b = new SolidBrush(da))
            {
                g.FillEllipse(b, cx - cw / 2 - w * 0.035f, y + h * 0.76f, w * 0.09f, h * 0.10f);
                g.FillEllipse(b, cx + cw / 2 - w * 0.055f, y + h * 0.76f, w * 0.09f, h * 0.10f);
            }

            // hơi nước cuộn ngắn trên miệng chén
            using (Pen hoi = new Pen(Alpha(Color.White, 170), Math.Max(1.6f, h * 0.03f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawBezier(hoi, cx - w * 0.11f, y + h * 0.70f, cx - w * 0.18f, y + h * 0.65f, cx - w * 0.10f, y + h * 0.60f, cx - w * 0.16f, y + h * 0.54f);
                g.DrawBezier(hoi, cx + w * 0.11f, y + h * 0.70f, cx + w * 0.18f, y + h * 0.65f, cx + w * 0.10f, y + h * 0.60f, cx + w * 0.16f, y + h * 0.54f);
            }
        }

        // ---------- hóa đơn ----------
        public static void VeHoaDon(Graphics g, RectangleF v)
        {
            Chuan(g);
            float w = v.Width, h = v.Height;
            List<PointF> d = new List<PointF> { new PointF(v.X, v.Y), new PointF(v.Right, v.Y) };
            int rang = 7;
            for (int i = 0; i <= rang; i++)
            {
                float x = v.Right - w * i / rang;
                float y = v.Bottom - (i % 2 == 0 ? 0f : h * 0.05f);
                d.Add(new PointF(x, y));
            }
            PointF[] diem = d.ToArray();
            using (Brush b = new SolidBrush(Kem)) g.FillPolygon(b, diem);
            using (Pen p = new Pen(NauNhat, 1.5f)) g.DrawPolygon(p, diem);

            using (Brush b = new SolidBrush(Alpha(XanhTra, 140)))
            {
                float[] dai = { 0.70f, 0.55f, 0.65f, 0.45f };
                for (int i = 0; i < dai.Length; i++)
                    g.FillRectangle(b, v.X + w * 0.14f, v.Y + h * (0.14f + 0.12f * i), w * dai[i], h * 0.04f);
            }

            // dấu lá xanh
            float dk = w * 0.42f;
            RectangleF dau = new RectangleF(v.X + w * 0.40f, v.Y + h * 0.64f, dk, dk);
            using (Pen p = new Pen(XanhTra, 2f)) g.DrawEllipse(p, dau);
            VeLa(g, dau.X + dk * 0.22f, dau.Y + dk * 0.66f, dk * 0.58f, -35, XanhLa, XanhTra);
        }

        // ---------- ruộng chè ----------
        /// <summary>Đồi chè nhiều lớp, mỗi lớp có các luống chè chạy theo sườn đồi.</summary>
        public static void VeRuongChe(Graphics g, RectangleF v, bool veTroi, int doDuc = 255)
        {
            if (v.Width < 8 || v.Height < 8) return;
            Chuan(g);
            GraphicsState st = g.Save();
            g.SetClip(v, CombineMode.Intersect);

            if (veTroi)
            {
                using (LinearGradientBrush troi = new LinearGradientBrush(v, Color.FromArgb(236, 248, 240), Color.FromArgb(188, 227, 204), LinearGradientMode.Vertical))
                    g.FillRectangle(troi, v);
                float r = v.Height * 0.15f;
                using (Brush b = new SolidBrush(Color.FromArgb(255, 240, 190)))
                    g.FillEllipse(b, v.Right - v.Width * 0.22f, v.Y + v.Height * 0.10f, r * 2, r * 2);
            }

            const int lop = 5;
            for (int i = 0; i < lop; i++)
            {
                float t = i / (float)(lop - 1);
                float yBase = v.Y + v.Height * (0.36f + 0.15f * i);
                float bienDo = v.Height * (0.075f - 0.009f * i);
                float tanSo = 1.2f + 0.35f * i;
                float pha = i * 1.7f;
                Color mau = Tron(XanhNon, XanhDam, t * 0.9f + 0.05f);

                List<PointF> dinh = new List<PointF>();
                for (float x = v.X; x <= v.Right + 6; x += 6)
                {
                    float u = (x - v.X) / v.Width;
                    dinh.Add(new PointF(x, yBase + bienDo * (float)Math.Sin(u * Math.PI * 2 * tanSo + pha)));
                }

                using (GraphicsPath p = new GraphicsPath())
                {
                    p.AddLines(dinh.ToArray());
                    p.AddLine(dinh[dinh.Count - 1].X, v.Bottom + 2, v.X, v.Bottom + 2);
                    p.CloseFigure();
                    using Brush b = new SolidBrush(Alpha(mau, doDuc));
                    g.FillPath(b, p);
                }

                if (i == 0) continue;
                using Brush sang = new SolidBrush(Alpha(Tron(mau, Color.White, 0.22f), doDuc));
                using Brush toi = new SolidBrush(Alpha(Tron(mau, Color.Black, 0.20f), doDuc));
                float cach = v.Height * 0.05f * (1f + 0.22f * i);
                float buoc = 9f + 2f * i;
                for (int k = 1; k <= 3; k++)
                {
                    float dy = cach * k;
                    for (float x = v.X; x <= v.Right; x += buoc)
                    {
                        float u = (x - v.X) / v.Width;
                        float y = yBase + bienDo * (float)Math.Sin(u * Math.PI * 2 * tanSo + pha) + dy;
                        if (y > v.Bottom) continue;
                        float rx = buoc * 0.62f, ry = rx * 0.55f;
                        g.FillEllipse(toi, x - rx / 2, y - ry / 2 + 1, rx, ry);
                        g.FillEllipse(sang, x - rx / 2, y - ry / 2 - 1, rx, ry);
                    }
                }
            }
            g.Restore(st);
        }

        // ---------- cảnh cho banner từng trang ----------
        public static void VeCanhBanner(Graphics g, RectangleF v, Canh canh)
        {
            Chuan(g);
            float h = v.Height;
            VeLaRai(g, v, (int)canh + 11, 8, XanhNon);

            float x = v.Right - h * 0.18f;
            RectangleF Cho(float rong, float cao, float xuong = 0f)
            {
                RectangleF r = new RectangleF(x - rong, v.Y + (h - cao) / 2f + xuong, rong, cao);
                x -= rong + h * 0.14f;
                return r;
            }

            switch (canh)
            {
                case Canh.BanHang:
                    VeHop(g, Cho(h * 0.52f, h * 0.70f, h * 0.05f), XanhLa);
                    VeTachTra(g, Cho(h * 1.25f, h * 0.92f), true);
                    VeCanhTra(g, Cho(h * 0.44f, h * 0.92f));
                    break;

                case Canh.HoaDon:
                    VeHoaDon(g, Cho(h * 0.62f, h * 0.84f));
                    VeTachTra(g, Cho(h * 1.15f, h * 0.86f), true);
                    VeCanhTra(g, Cho(h * 0.42f, h * 0.86f));
                    break;

                case Canh.KhachHang:
                    VeNguoiUongTra(g, Cho(h * 1.05f, h * 1.0f, h * 0.03f));
                    VeAmTra(g, Cho(h * 0.75f, h * 0.58f, h * 0.18f));
                    VeCanhTra(g, Cho(h * 0.44f, h * 0.90f));
                    break;

                case Canh.SanPham:
                    VeHop(g, Cho(h * 0.50f, h * 0.84f), Vang);
                    VeHop(g, Cho(h * 0.50f, h * 0.68f), XanhNon);
                    VeHop(g, Cho(h * 0.50f, h * 0.90f), XanhLa);
                    VeCanhTra(g, Cho(h * 0.44f, h * 0.90f));
                    break;

                case Canh.NhapHang:
                    VeHop(g, Cho(h * 0.48f, h * 0.66f, h * 0.05f), Vang);
                    VeThung(g, Cho(h * 1.15f, h * 0.92f));
                    VeCanhTra(g, Cho(h * 0.44f, h * 0.90f));
                    break;

                case Canh.DanhMuc:
                    VeTachTra(g, Cho(h * 0.90f, h * 0.70f, h * 0.08f), false);
                    VeAmTra(g, Cho(h * 1.25f, h * 0.92f));
                    VeCanhTra(g, Cho(h * 0.44f, h * 0.90f));
                    break;

                case Canh.ThongKe:
                {
                    float rong = Math.Min(v.Width - h * 0.9f, h * 3.4f);
                    RectangleF cua = new RectangleF(v.Right - h * 0.18f - rong, v.Y + h * 0.06f, rong, h * 0.88f);
                    GraphicsState st = g.Save();
                    using (GraphicsPath p = BoGoc(cua, h * 0.12f))
                    {
                        g.SetClip(p, CombineMode.Intersect);
                        VeRuongChe(g, cua, true);
                    }
                    g.Restore(st);
                    using (Pen vien = new Pen(Alpha(Color.White, 120), 2f))
                    using (GraphicsPath p = BoGoc(cua, h * 0.12f)) g.DrawPath(vien, p);
                    x = cua.X - h * 0.14f;
                    VeCanhTra(g, Cho(h * 0.44f, h * 0.90f));
                    break;
                }

                case Canh.TaiKhoan:
                    VeTachTra(g, Cho(h * 1.15f, h * 0.86f), true);
                    VeAmTra(g, Cho(h * 1.10f, h * 0.84f));
                    VeCanhTra(g, Cho(h * 0.44f, h * 0.90f));
                    break;
            }
        }

        // ---------- cảnh màn hình đăng nhập ----------
        public static void VeCanhDangNhap(Graphics g, RectangleF v)
        {
            Chuan(g);
            using (LinearGradientBrush nen = new LinearGradientBrush(v, XanhDam, XanhTra, LinearGradientMode.Vertical))
                g.FillRectangle(nen, v);

            // vầng sáng + lá bay
            using (Brush b = new SolidBrush(Alpha(XanhNon, 38)))
                g.FillEllipse(b, v.X + v.Width * 0.45f, v.Y - v.Height * 0.08f, v.Width * 0.75f, v.Width * 0.75f);
            VeLaRai(g, new RectangleF(v.X, v.Y, v.Width, v.Height * 0.55f), 5, 9, XanhNon);

            // ruộng chè ở nửa dưới
            VeRuongChe(g, new RectangleF(v.X, v.Y + v.Height * 0.40f, v.Width, v.Height * 0.60f), false);

            // tách trà + cành trà ở phía trước
            float rong = v.Width * 0.46f;
            RectangleF tach = new RectangleF(v.X + (v.Width - rong) / 2f + v.Width * 0.06f, v.Bottom - rong * 0.82f - v.Height * 0.05f, rong, rong * 0.82f);
            VeTachTra(g, tach, true);
            VeCanhTra(g, new RectangleF(v.X + v.Width * 0.06f, v.Bottom - v.Height * 0.26f, v.Width * 0.18f, v.Height * 0.25f));
        }
    }

    /// <summary>Dải banner đầu mỗi trang: nền xanh trà, tiêu đề bên trái, minh họa bên phải.</summary>
    public class BannerTrang : Control
    {
        private static readonly Font FontTieuDe = new Font("Segoe UI", 18F, FontStyle.Bold);
        private static readonly Font FontPhu = new Font("Segoe UI", 10F);
        private string _tieuDe = "", _phuDe = "";
        private Canh _canh = Canh.BanHang;

        /// <summary>Tiêu đề lớn của trang.</summary>
        [Category("Tùy chỉnh"), DefaultValue("")]
        public string TieuDe { get => _tieuDe; set { _tieuDe = value ?? ""; Invalidate(); } }

        /// <summary>Dòng mô tả nhỏ dưới tiêu đề.</summary>
        [Category("Tùy chỉnh"), DefaultValue("")]
        public string PhuDe { get => _phuDe; set { _phuDe = value ?? ""; Invalidate(); } }

        /// <summary>Hình minh họa ở bên phải banner (ruộng chè, tách trà, hộp trà...).</summary>
        [Category("Tùy chỉnh"), DefaultValue(Canh.BanHang)]
        public Canh Canh { get => _canh; set { _canh = value; Invalidate(); } }

        public BannerTrang() : this("", "", Canh.BanHang) { }

        public BannerTrang(string tieuDe, string phuDe, Canh canh)
        {
            _tieuDe = tieuDe;
            _phuDe = phuDe;
            _canh = canh;
            Dock = DockStyle.Top;
            Height = UI.S(124);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF khung = new RectangleF(0, 0, Width - 1, Height - UI.S(12));
            if (khung.Width < 10 || khung.Height < 10) return;

            using (GraphicsPath nen = TraArt.BoGoc(khung, UI.S(14)))
            {
                using (LinearGradientBrush bg = new LinearGradientBrush(khung, TraArt.XanhDam, TraArt.XanhTra, LinearGradientMode.Horizontal))
                    g.FillPath(bg, nen);

                GraphicsState st = g.Save();
                g.SetClip(nen, CombineMode.Intersect);
                TraArt.VeRuongChe(g, new RectangleF(0, khung.Height * 0.30f, khung.Width, khung.Height * 0.70f), false, 70);
                RectangleF canh = new RectangleF(khung.Width * 0.38f, khung.Y, khung.Width * 0.62f, khung.Height);
                TraArt.VeCanhBanner(g, canh, _canh);
                g.Restore(st);
            }

            TextRenderer.DrawText(g, _tieuDe, FontTieuDe, new Point(UI.S(26), UI.S(26)), Color.White, TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, _phuDe, FontPhu, new Point(UI.S(28), UI.S(64)), TraArt.XanhNhat, TextFormatFlags.NoPadding);
        }
    }

    /// <summary>Nửa trái màn hình đăng nhập: ruộng chè, tách trà và tên cửa hàng.</summary>
    public class KhungDangNhap : Control
    {
        private static readonly Font FontTen = new Font("Segoe UI", 22F, FontStyle.Bold);
        private static readonly Font FontPhu = new Font("Segoe UI", 10F);

        public KhungDangNhap()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            if (Width < 10 || Height < 10) return;
            TraArt.VeCanhDangNhap(g, new RectangleF(0, 0, Width, Height));

            Rectangle vungTen = new Rectangle(UI.S(32), UI.S(50), Width - UI.S(64), UI.S(90));
            TextRenderer.DrawText(g, ThongTinCuaHang.Ten, FontTen, vungTen, Color.White,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
            using (Brush b = new SolidBrush(UI.MauLa)) g.FillRectangle(b, UI.S(34), UI.S(146), UI.S(44), UI.S(4));
            TextRenderer.DrawText(g, "Chè xanh · Trà thảo mộc · Trà hoa", FontPhu, new Rectangle(UI.S(34), UI.S(160), Width - UI.S(68), UI.S(44)),
                TraArt.XanhNhat, TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
        }
    }

    /// <summary>Logo nhỏ ở đầu menu: biểu tượng cành trà + tên cửa hàng.</summary>
    public class LogoTra : Control
    {
        private static readonly Font FontPhu = new Font("Segoe UI", 9F);
        private string _ten = "", _phuDe = "Quản lý cửa hàng";

        /// <summary>Tên cửa hàng; để trống thì lấy từ cấu hình cửa hàng.</summary>
        [Category("Tùy chỉnh"), DefaultValue("")]
        public string TenCuaHang { get => _ten; set { _ten = value ?? ""; Invalidate(); } }

        /// <summary>Dòng chữ nhỏ dưới tên cửa hàng.</summary>
        [Category("Tùy chỉnh"), DefaultValue("Quản lý cửa hàng")]
        public string PhuDe { get => _phuDe; set { _phuDe = value ?? ""; Invalidate(); } }

        public LogoTra()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(UI.MauChinh);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle tron = new Rectangle(UI.S(24), UI.S(20), UI.S(44), UI.S(44));
            using (Brush b = new SolidBrush(UI.MauMenuChon)) g.FillEllipse(b, tron);
            TraArt.VeCanhTra(g, new RectangleF(tron.X + tron.Width * 0.22f, tron.Y + tron.Height * 0.12f, tron.Width * 0.56f, tron.Height * 0.78f));

            Rectangle vungTen = new Rectangle(UI.S(78), UI.S(20), Width - UI.S(86), UI.S(24));
            string ten = _ten.Length > 0 ? _ten : ThongTinCuaHang.Ten;
            // Tự thu nhỏ chữ cho vừa khung thay vì bị cắt thành "..."
            float co = 13F;
            Font fTen = new Font("Segoe UI", co, FontStyle.Bold);
            while (co > 9F && TextRenderer.MeasureText(g, ten, fTen, new Size(int.MaxValue, vungTen.Height), TextFormatFlags.NoPadding).Width > vungTen.Width)
            {
                fTen.Dispose();
                co -= 0.5F;
                fTen = new Font("Segoe UI", co, FontStyle.Bold);
            }
            TextRenderer.DrawText(g, ten, fTen, vungTen, Color.White,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            fTen.Dispose();
            TextRenderer.DrawText(g, _phuDe, FontPhu, new Point(UI.S(78), UI.S(46)),
                Color.FromArgb(149, 200, 170), TextFormatFlags.NoPadding);
        }
    }

    /// <summary>Khung chứa menu, tô thêm vài chiếc lá mờ ở phần trống phía dưới.</summary>
    public class KhungMenu : FlowLayoutPanel
    {
        public KhungMenu()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Height < 200) return;
            TraArt.VeLaRai(e.Graphics, new RectangleF(0, Height * 0.62f, Width, Height * 0.38f), 21, 7, TraArt.XanhTra);
        }
    }
}
