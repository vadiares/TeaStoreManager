using ClosedXML.Excel;
using DTO;

namespace BUS.Export
{
    /// <summary>Xuất Excel bằng ClosedXML.</summary>
    public static class ExcelExporter
    {
        private const string DinhDangTien = "#,##0";
        private const string DinhDangNgay = "dd/MM/yyyy HH:mm";

        /// <summary>
        /// Xuất một bảng bất kỳ: tiêu đề lớn, hàng tiêu đề cột, các dòng dữ liệu.
        /// Kiểu giá trị: string / int / decimal / DateTime (tự định dạng).
        /// </summary>
        public static void XuatBang(string duongDan, string tenSheet, string tieuDe, string[] cacCot, IEnumerable<object[]> cacDong)
        {
            using XLWorkbook wb = new XLWorkbook();
            IXLWorksheet ws = wb.Worksheets.Add(tenSheet);

            ws.Cell(1, 1).Value = tieuDe;
            IXLRange tieuDeRange = ws.Range(1, 1, 1, cacCot.Length);
            tieuDeRange.Merge();
            tieuDeRange.Style.Font.Bold = true;
            tieuDeRange.Style.Font.FontSize = 14;
            tieuDeRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            ws.Cell(2, 1).Value = "Ngày xuất: " + FormatHelper.NgayGio(DateTime.Now);
            ws.Range(2, 1, 2, cacCot.Length).Merge();

            int hang = 4;
            for (int c = 0; c < cacCot.Length; c++)
            {
                IXLCell cell = ws.Cell(hang, c + 1);
                cell.Value = cacCot[c];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F2937");
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            foreach (object[] dong in cacDong)
            {
                hang++;
                for (int c = 0; c < dong.Length; c++)
                    GanGiaTri(ws.Cell(hang, c + 1), dong[c]);
            }

            if (hang >= 5)
            {
                IXLRange vung = ws.Range(4, 1, hang, cacCot.Length);
                vung.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                vung.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            ws.Columns().AdjustToContents();
            ws.SheetView.FreezeRows(4);
            wb.SaveAs(duongDan);
        }

        public static void XuatHoaDon(HoaDonDTO hd, string duongDan)
        {
            using XLWorkbook wb = new XLWorkbook();
            IXLWorksheet ws = wb.Worksheets.Add("Hóa đơn");

            ws.Cell(1, 1).Value = ThongTinCuaHang.Ten;
            ws.Range(1, 1, 1, 5).Merge().Style.Font.Bold = true;
            ws.Cell(2, 1).Value = ThongTinCuaHang.DiaChi + " - ĐT: " + ThongTinCuaHang.DienThoai;
            ws.Range(2, 1, 2, 5).Merge();

            ws.Cell(4, 1).Value = "HÓA ĐƠN BÁN HÀNG - Số " + hd.MaHD.ToString("D6") + (hd.TrangThai ? "" : " (ĐÃ HỦY)");
            IXLRange tieuDe = ws.Range(4, 1, 4, 5);
            tieuDe.Merge();
            tieuDe.Style.Font.Bold = true;
            tieuDe.Style.Font.FontSize = 14;
            tieuDe.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            ws.Cell(5, 1).Value = "Ngày lập:";
            ws.Cell(5, 2).Value = FormatHelper.NgayGio(hd.NgayLap);
            ws.Cell(6, 1).Value = "Khách hàng:";
            ws.Cell(6, 2).Value = hd.TenKH ?? "Khách lẻ";
            ws.Cell(7, 1).Value = "Thu ngân:";
            ws.Cell(7, 2).Value = hd.TenNV ?? "";

            int hang = 9;
            string[] cot = { "STT", "Sản phẩm", "Số lượng", "Đơn giá", "Thành tiền" };
            for (int c = 0; c < cot.Length; c++)
            {
                IXLCell cell = ws.Cell(hang, c + 1);
                cell.Value = cot[c];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F2937");
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            int stt = 1;
            foreach (ChiTietHoaDonDTO ct in hd.ChiTiet)
            {
                hang++;
                ws.Cell(hang, 1).Value = stt++;
                ws.Cell(hang, 2).Value = ct.TenHienThi;
                ws.Cell(hang, 3).Value = ct.SoLuong;
                GanGiaTri(ws.Cell(hang, 4), ct.DonGia);
                GanGiaTri(ws.Cell(hang, 5), ct.ThanhTien);
            }

            ws.Range(9, 1, hang, 5).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            ws.Range(9, 1, hang, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

            hang += 2;
            void DongTong(string nhan, decimal giaTri, bool dam = false)
            {
                ws.Cell(hang, 4).Value = nhan;
                GanGiaTri(ws.Cell(hang, 5), giaTri);
                if (dam)
                {
                    ws.Cell(hang, 4).Style.Font.Bold = true;
                    ws.Cell(hang, 5).Style.Font.Bold = true;
                }
                hang++;
            }

            DongTong("Tiền hàng:", hd.TongTienHang);
            DongTong($"Giảm giá ({hd.PhanTramGiam:0.##}%):", -hd.TienGiam);
            DongTong($"VAT ({hd.PhanTramVAT:0.##}%):", hd.TienVAT);
            DongTong("TỔNG THANH TOÁN:", hd.TongThanhToan, true);
            DongTong("Khách đưa:", hd.TienKhachDua);
            DongTong("Tiền thừa:", hd.TienThua);

            if (!string.IsNullOrWhiteSpace(hd.GhiChu))
            {
                hang++;
                ws.Cell(hang, 1).Value = "Ghi chú: " + hd.GhiChu;
            }

            ws.Columns().AdjustToContents();
            ws.Column(1).Width = 14;
            wb.SaveAs(duongDan);
        }

        private static void GanGiaTri(IXLCell cell, object v)
        {
            switch (v)
            {
                case null:
                    break;
                case int i:
                    cell.Value = i;
                    cell.Style.NumberFormat.Format = DinhDangTien;
                    break;
                case decimal d:
                    cell.Value = d;
                    cell.Style.NumberFormat.Format = DinhDangTien;
                    break;
                case DateTime dt:
                    cell.Value = dt;
                    cell.Style.NumberFormat.Format = DinhDangNgay;
                    break;
                default:
                    cell.Value = v.ToString();
                    break;
            }
        }
    }
}
