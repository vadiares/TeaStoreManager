using DTO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BUS.Export
{
    /// <summary>Xuất hóa đơn ra PDF (khổ A5) bằng QuestPDF.</summary>
    public static class HoaDonPdf
    {
        // Arial có sẵn trên Windows và hiển thị đầy đủ dấu tiếng Việt.
        private const string TenFont = "Arial";

        public static void Tao(HoaDonDTO hd, string duongDan)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A5);
                    page.Margin(24);
                    page.DefaultTextStyle(x => x.FontFamily(TenFont).FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().AlignCenter().Text(ThongTinCuaHang.Ten).Bold().FontSize(16);
                        col.Item().AlignCenter().Text(ThongTinCuaHang.DiaChi).FontSize(9);
                        col.Item().AlignCenter().Text("ĐT: " + ThongTinCuaHang.DienThoai).FontSize(9);
                        col.Item().PaddingTop(8).AlignCenter().Text("HÓA ĐƠN BÁN HÀNG").Bold().FontSize(14);
                        col.Item().AlignCenter().Text("Số: " + hd.MaHD.ToString("D6")).FontSize(10);
                        if (!hd.TrangThai)
                            col.Item().AlignCenter().Text("(HÓA ĐƠN ĐÃ HỦY)").Bold().FontColor(Colors.Red.Medium);
                    });

                    page.Content().PaddingVertical(8).Column(col =>
                    {
                        col.Spacing(3);
                        col.Item().Text(t => { t.Span("Ngày lập: ").SemiBold(); t.Span(FormatHelper.NgayGio(hd.NgayLap)); });
                        col.Item().Text(t => { t.Span("Khách hàng: ").SemiBold(); t.Span(hd.TenKH ?? "Khách lẻ"); });
                        col.Item().Text(t => { t.Span("Thu ngân: ").SemiBold(); t.Span(hd.TenNV ?? ""); });

                        col.Item().PaddingTop(6).Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(24);
                                c.RelativeColumn(4);
                                c.ConstantColumn(28);
                                c.RelativeColumn(2);
                                c.RelativeColumn(2);
                            });

                            table.Header(h =>
                            {
                                h.Cell().Element(CellHeader).Text("STT").Bold();
                                h.Cell().Element(CellHeader).Text("Sản phẩm").Bold();
                                h.Cell().Element(CellHeader).AlignRight().Text("SL").Bold();
                                h.Cell().Element(CellHeader).AlignRight().Text("Đơn giá").Bold();
                                h.Cell().Element(CellHeader).AlignRight().Text("Thành tiền").Bold();
                            });

                            int stt = 1;
                            foreach (ChiTietHoaDonDTO ct in hd.ChiTiet)
                            {
                                table.Cell().Element(CellBody).Text(stt++.ToString());
                                table.Cell().Element(CellBody).Text(ct.TenHienThi);
                                table.Cell().Element(CellBody).AlignRight().Text(ct.SoLuong.ToString());
                                table.Cell().Element(CellBody).AlignRight().Text(FormatHelper.Tien(ct.DonGia));
                                table.Cell().Element(CellBody).AlignRight().Text(FormatHelper.Tien(ct.ThanhTien));
                            }
                        });

                        col.Item().PaddingTop(8).AlignRight().Width(230).Column(tong =>
                        {
                            tong.Spacing(2);
                            tong.Item().Element(c => DongTong(c, "Tiền hàng:", FormatHelper.Tien(hd.TongTienHang)));
                            tong.Item().Element(c => DongTong(c, $"Giảm giá ({hd.PhanTramGiam:0.##}%):", "- " + FormatHelper.Tien(hd.TienGiam)));
                            tong.Item().Element(c => DongTong(c, $"VAT ({hd.PhanTramVAT:0.##}%):", FormatHelper.Tien(hd.TienVAT)));
                            tong.Item().BorderTop(1).PaddingTop(3).Element(c => DongTong(c, "TỔNG THANH TOÁN:", FormatHelper.Tien(hd.TongThanhToan), true));
                            tong.Item().Element(c => DongTong(c, "Khách đưa:", FormatHelper.Tien(hd.TienKhachDua)));
                            tong.Item().Element(c => DongTong(c, "Tiền thừa:", FormatHelper.Tien(hd.TienThua)));
                        });

                        if (!string.IsNullOrWhiteSpace(hd.GhiChu))
                            col.Item().PaddingTop(6).Text("Ghi chú: " + hd.GhiChu).Italic();
                    });

                    page.Footer().AlignCenter().Text("Cảm ơn quý khách - Hẹn gặp lại!").Italic().FontSize(9);
                });
            }).GeneratePdf(duongDan);
        }

        private static IContainer CellHeader(IContainer c)
            => c.BorderBottom(1).BorderColor(Colors.Black).PaddingVertical(3);

        private static IContainer CellBody(IContainer c)
            => c.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingVertical(3);

        private static void DongTong(IContainer c, string nhan, string giaTri, bool dam = false)
        {
            c.Row(r =>
            {
                r.RelativeItem().Text(t => { var s = t.Span(nhan); if (dam) s.Bold(); });
                r.AutoItem().Text(t => { var s = t.Span(giaTri); if (dam) s.Bold(); });
            });
        }
    }
}
