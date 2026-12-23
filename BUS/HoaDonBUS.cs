using DAL;
using DTO;

namespace BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL _dal = new HoaDonDAL();

        /// <summary>
        /// Tạo hóa đơn. Giao diện chỉ cần điền: MaKH, PhanTramGiam, PhanTramVAT, TienKhachDua, GhiChu, ChiTiet(MaBT, SoLuong, DonGia).
        /// Mọi khoản tiền được tính lại ở đây.
        /// </summary>
        public int TaoHoaDon(HoaDonDTO hd)
        {
            if (PhienDangNhap.HienTai == null) throw new BusinessException("Chưa đăng nhập.");
            if (hd.ChiTiet == null || hd.ChiTiet.Count == 0) throw new BusinessException("Hóa đơn chưa có sản phẩm nào.");
            if (hd.PhanTramGiam < 0 || hd.PhanTramGiam > 100) throw new BusinessException("% giảm giá phải từ 0 đến 100.");
            if (hd.PhanTramVAT < 0 || hd.PhanTramVAT > 100) throw new BusinessException("% VAT phải từ 0 đến 100.");

            foreach (ChiTietHoaDonDTO ct in hd.ChiTiet)
            {
                if (ct.SoLuong <= 0) throw new BusinessException("Số lượng phải lớn hơn 0.");
                if (ct.DonGia < 0) throw new BusinessException("Đơn giá không hợp lệ.");
            }

            // Gộp các dòng trùng biến thể (tránh lỗi khóa chính)
            hd.ChiTiet = hd.ChiTiet
                .GroupBy(c => c.MaBT)
                .Select(g => new ChiTietHoaDonDTO
                {
                    MaBT = g.Key,
                    TenSP = g.First().TenSP,
                    QuyCach = g.First().QuyCach,
                    Dang = g.First().Dang,
                    SoLuong = g.Sum(c => c.SoLuong),
                    DonGia = g.First().DonGia
                }).ToList();

            hd.MaTK = PhienDangNhap.HienTai.MaTK;
            TinhTienHelper.Tinh(hd);

            if (hd.TienKhachDua < hd.TongThanhToan)
                throw new BusinessException($"Tiền khách đưa ({FormatHelper.Tien(hd.TienKhachDua)}) chưa đủ so với tổng thanh toán ({FormatHelper.Tien(hd.TongThanhToan)}).");

            if (!hd.MaKH.HasValue) hd.DiemCong = 0; // khách lẻ không tích điểm
            hd.GhiChu = string.IsNullOrWhiteSpace(hd.GhiChu) ? null : hd.GhiChu.Trim();

            return _dal.Insert(hd);
        }

        public List<HoaDonDTO> GetList(DateTime tuNgay, DateTime denNgay, string tuKhoa = "")
        {
            if (denNgay.Date < tuNgay.Date) throw new BusinessException("Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");
            return _dal.GetList(tuNgay, denNgay, tuKhoa?.Trim() ?? "");
        }

        public List<ChiTietHoaDonDTO> GetChiTiet(int maHD) => _dal.GetChiTiet(maHD);

        public HoaDonDTO GetById(int maHD) => _dal.GetById(maHD);

        public void Huy(int maHD)
        {
            if (!PhienDangNhap.LaQuanTri) throw new BusinessException("Chỉ chủ cửa hàng hoặc quản lý mới được hủy hóa đơn.");
            try { _dal.Huy(maHD); }
            catch (InvalidOperationException ex) { throw new BusinessException(ex.Message); }
        }

        // ---------------- Xuất file ----------------

        public void XuatPdf(HoaDonDTO hd, string duongDan)
        {
            if (hd == null) throw new BusinessException("Không có dữ liệu hóa đơn.");
            Export.HoaDonPdf.Tao(hd, duongDan);
        }

        public void XuatExcel(HoaDonDTO hd, string duongDan)
        {
            if (hd == null) throw new BusinessException("Không có dữ liệu hóa đơn.");
            Export.ExcelExporter.XuatHoaDon(hd, duongDan);
        }

        public void XuatDanhSachExcel(List<HoaDonDTO> ds, string duongDan)
        {
            List<object[]> dong = ds.Select(h => new object[]
            {
                h.MaHD.ToString("D6"), h.NgayLap, h.TenKH, h.TenNV, h.TongTienHang, h.TienGiam, h.TienVAT, h.TongThanhToan, h.TenTrangThai
            }).ToList();

            Export.ExcelExporter.XuatBang(duongDan, "Hóa đơn", "DANH SÁCH HÓA ĐƠN",
                new[] { "Mã HĐ", "Ngày lập", "Khách hàng", "Nhân viên", "Tiền hàng", "Giảm giá", "VAT", "Thanh toán", "Trạng thái" },
                dong);
        }
    }

    public class PhieuNhapBUS
    {
        private readonly PhieuNhapDAL _dal = new PhieuNhapDAL();

        public int TaoPhieu(PhieuNhapDTO pn)
        {
            if (PhienDangNhap.HienTai == null) throw new BusinessException("Chưa đăng nhập.");
            if (!PhienDangNhap.LaQuanTri) throw new BusinessException("Chỉ chủ cửa hàng hoặc quản lý mới được nhập hàng.");
            if (pn.MaNCC <= 0) throw new BusinessException("Vui lòng chọn nhà cung cấp.");
            if (pn.ChiTiet == null || pn.ChiTiet.Count == 0) throw new BusinessException("Phiếu nhập chưa có sản phẩm nào.");

            foreach (ChiTietPhieuNhapDTO ct in pn.ChiTiet)
            {
                if (ct.SoLuong <= 0) throw new BusinessException("Số lượng nhập phải lớn hơn 0.");
                if (ct.DonGiaNhap <= 0) throw new BusinessException("Giá nhập phải lớn hơn 0.");
            }

            pn.ChiTiet = pn.ChiTiet
                .GroupBy(c => c.MaBT)
                .Select(g => new ChiTietPhieuNhapDTO
                {
                    MaBT = g.Key,
                    TenSP = g.First().TenSP,
                    QuyCach = g.First().QuyCach,
                    Dang = g.First().Dang,
                    SoLuong = g.Sum(c => c.SoLuong),
                    DonGiaNhap = g.Last().DonGiaNhap
                }).ToList();

            pn.MaTK = PhienDangNhap.HienTai.MaTK;
            pn.TongTien = pn.ChiTiet.Sum(c => c.ThanhTien);
            pn.GhiChu = string.IsNullOrWhiteSpace(pn.GhiChu) ? null : pn.GhiChu.Trim();
            return _dal.Insert(pn);
        }

        public List<PhieuNhapDTO> GetList(DateTime tuNgay, DateTime denNgay)
        {
            if (denNgay.Date < tuNgay.Date) throw new BusinessException("Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");
            return _dal.GetList(tuNgay, denNgay);
        }

        public List<ChiTietPhieuNhapDTO> GetChiTiet(int maPN) => _dal.GetChiTiet(maPN);
    }

    public class ThongKeBUS
    {
        private readonly ThongKeDAL _dal = new ThongKeDAL();

        public List<DoanhThuDTO> DoanhThu(DateTime tuNgay, DateTime denNgay, bool theoThang)
        {
            if (denNgay.Date < tuNgay.Date) throw new BusinessException("Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");
            return _dal.DoanhThu(tuNgay, denNgay, theoThang);
        }

        public List<TopSanPhamDTO> TopSanPham(DateTime tuNgay, DateTime denNgay, int top = 10)
            => _dal.TopSanPham(tuNgay, denNgay, top);

        public TongQuanDTO TongQuan() => _dal.TongQuan();

        public void XuatDoanhThuExcel(List<DoanhThuDTO> ds, string duongDan, bool theoThang)
        {
            List<object[]> dong = ds.Select(x => new object[]
            {
                x.Nhan, x.SoHoaDon, x.DoanhThu, x.GiaVon, x.LoiNhuan
            }).ToList();

            dong.Add(new object[] { "TỔNG", ds.Sum(x => x.SoHoaDon), ds.Sum(x => x.DoanhThu), ds.Sum(x => x.GiaVon), ds.Sum(x => x.LoiNhuan) });

            Export.ExcelExporter.XuatBang(duongDan, "Doanh thu",
                theoThang ? "BÁO CÁO DOANH THU THEO THÁNG" : "BÁO CÁO DOANH THU THEO NGÀY",
                new[] { theoThang ? "Tháng" : "Ngày", "Số hóa đơn", "Doanh thu (gồm VAT)", "Giá vốn", "Lợi nhuận gộp" },
                dong);
        }

        public void XuatTonKhoExcel(List<BienTheDTO> ds, string duongDan)
        {
            List<object[]> dong = ds.Select(b => new object[]
            {
                b.TenSP, b.Dang, b.QuyCach, b.GiaNhap, b.GiaBan, b.TonKho, b.GiaNhap * b.TonKho
            }).ToList();

            Export.ExcelExporter.XuatBang(duongDan, "Tồn kho", "BÁO CÁO TỒN KHO",
                new[] { "Sản phẩm", "Dạng", "Quy cách", "Giá nhập", "Giá bán", "Tồn kho", "Giá trị tồn (theo giá nhập)" },
                dong);
        }
    }
}
