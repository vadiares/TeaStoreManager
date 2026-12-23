using System.Globalization;

namespace GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Định dạng số / ngày theo kiểu Việt Nam (1.250.000 đ, dd/MM/yyyy)
            CultureInfo vn = new CultureInfo("vi-VN");
            CultureInfo.DefaultThreadCurrentCulture = vn;
            CultureInfo.DefaultThreadCurrentUICulture = vn;
            Thread.CurrentThread.CurrentCulture = vn;
            Thread.CurrentThread.CurrentUICulture = vn;

            // ReportViewer cần bảng mã Windows (code page) để dựng báo cáo
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            ApplicationConfiguration.Initialize();

            while (true)
            {
                using FrmDangNhap dangNhap = new FrmDangNhap();
                if (dangNhap.ShowDialog() != DialogResult.OK) break;

                using FrmMain chinh = new FrmMain();
                chinh.ShowDialog();
                if (!chinh.DangXuat) break;
            }
        }
    }
}
