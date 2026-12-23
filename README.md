# Quản lý cửa hàng trà - chè xanh, trà thảo mộc, trà hoa, ô long, hồng trà (WinForms + SQL Server, mô hình 3 lớp)

## Yêu cầu
- Visual Studio 2022 (workload ".NET desktop development") hoặc .NET 8 SDK
- SQL Server (Express / LocalDB / Developer đều được) + SSMS
- Windows (WinForms). PDF dùng font Arial có sẵn trên Windows.

## Cách chạy
1. Mở SSMS, chạy file `Database/QuanLyCuaHangTra.sql` (tạo CSDL `QuanLyCuaHangTra` + dữ liệu mẫu).
2. Mở `QuanLyCuaHangTra.sln` bằng Visual Studio, đặt **GUI** làm Startup Project, Restore NuGet (cần internet lần đầu).
3. Sửa chuỗi kết nối (nếu cần) trong `GUI/appsettings.json`.
   - SQL Server Express: `Server=.\SQLEXPRESS;Database=QuanLyCuaHangTra;Trusted_Connection=True;TrustServerCertificate=True;`
   - LocalDB: `Server=(localdb)\MSSQLLocalDB;Database=QuanLyCuaHangTra;Trusted_Connection=True;`
   - Đăng nhập SQL: `Server=.;Database=QuanLyCuaHangTra;User Id=sa;Password=...;TrustServerCertificate=True;`
4. F5 để chạy.

Tài khoản mẫu: **admin / admin123** (chủ cửa hàng), **ql / ql123** (quản lý), **nv / nv123** (nhân viên thu ngân).

Đã có DB cũ (vai trò Admin)? Chạy `Database/NangCap_VaiTro.sql` một lần để nâng cấp, không mất dữ liệu.

## Cấu trúc 3 lớp
| Lớp | Thư mục | Vai trò |
|---|---|---|
| DTO | `DTO/` | Các lớp dữ liệu truyền giữa các tầng |
| DAL | `DAL/` | Truy cập SQL Server (ADO.NET, tham số hóa, transaction) |
| BUS | `BUS/` | Nghiệp vụ, kiểm tra dữ liệu, tính tiền, xuất PDF/Excel |
| GUI | `GUI/` | Giao diện WinForms - chỉ gọi BUS, không gọi DAL |

Luồng phụ thuộc: GUI → BUS → DAL → DTO (GUI và BUS cũng dùng DTO).

## Chức năng
- **Đăng nhập / phân quyền**: 3 vai trò. **Chủ cửa hàng** và **Quản lý** dùng được mọi chức năng; riêng quản lý tài khoản thì chủ quản lý mọi cấp, còn quản lý chỉ thêm / sửa / xóa / đặt lại mật khẩu cho **nhân viên** (không đổi được vai trò, không đụng tới chủ hay quản lý khác). **Nhân viên** chỉ bán hàng, xem hóa đơn, xem sản phẩm, quản lý khách hàng và **không đổi được mật khẩu** (chủ / quản lý đổi được mật khẩu của chính mình). Các luật này được kiểm tra ở lớp BUS, không chỉ ẩn nút.
- **Sản phẩm**: thông tin chung + **ảnh** (lưu đường dẫn tương đối `Images\xxx.jpg`, file ảnh được chép vào thư mục `Images` cạnh file .exe) + **biến thể dạng trà + quy cách** (vd: Lá rời 100g, Lá rời 250g, Túi lọc hộp 25 gói), mỗi biến thể có giá nhập, giá bán, tồn kho riêng; mỗi sản phẩm có **xuất xứ** (Thái Nguyên, Đà Lạt, Hà Giang...).
- **Bán hàng**: tìm sản phẩm, giỏ hàng, kiểm tra tồn kho, giảm giá %, VAT %, tiền khách đưa / tiền thừa, khách thành viên (tích 1 điểm / 10.000 đ, tự gợi ý giảm giá 1% / 3% / 5% khi đạt 50 / 200 / 500 điểm), lưu hóa đơn trong 1 transaction (trừ kho + cộng điểm).
- **Xuất hóa đơn**: PDF (QuestPDF, khổ A5) và Excel (ClosedXML); xuất danh sách hóa đơn ra Excel.
- **Hóa đơn**: tra cứu theo ngày / mã / khách, xem chi tiết, hủy hóa đơn (Chủ / Quản lý; hoàn kho, trừ lại điểm).
- **Nhập hàng** (Chủ / Quản lý): phiếu nhập theo nhà cung cấp, cộng tồn kho, cập nhật giá nhập; xem lịch sử.
- **Danh mục** (Chủ / Quản lý): loại sản phẩm, nhà cung cấp.
- **Khách hàng**, **Tài khoản** (Chủ / Quản lý: thêm/sửa/khóa/đặt lại mật khẩu, mật khẩu băm SHA-256).
- **Thống kê** (Chủ / Quản lý): doanh thu hôm nay / tháng, doanh thu + lợi nhuận gộp theo ngày hoặc tháng (kèm biểu đồ), top sản phẩm bán chạy, hàng sắp hết, xuất Excel doanh thu và tồn kho.

## Tính tiền hóa đơn
```
Tiền hàng       = Σ (số lượng × đơn giá)
Tiền giảm       = Tiền hàng × %giảm
Tiền VAT        = (Tiền hàng − Tiền giảm) × %VAT
Thanh toán      = Tiền hàng − Tiền giảm + Tiền VAT
Lợi nhuận gộp   = (Thanh toán − VAT) − Σ (số lượng × giá vốn lúc bán)
```
(Công thức nằm ở `BUS/Common.cs`, lớp `TinhTienHelper`.)

## Chỉnh thông tin cửa hàng trên hóa đơn
Sửa lớp `ThongTinCuaHang` trong `BUS/Common.cs` (tên, địa chỉ, SĐT).

## Lưu ý
- QuestPDF dùng giấy phép Community (miễn phí cho dự án học tập / doanh nghiệp nhỏ).
- Chưa có dữ liệu ảnh mẫu; vào màn hình **Sản phẩm** → chọn sản phẩm → "Chọn ảnh..." → "Cập nhật".

## Giao diện chủ đề trà
- Bảng màu xanh trà (xanh lá đậm, xanh non, nâu đất, kem) khai báo ở đầu `GUI/UI.cs`.
- Toàn bộ hình minh họa (lá trà, cành "một tôm hai lá", tách trà bốc khói, ấm, hộp, thùng hàng, hóa đơn, ruộng chè nhiều lớp) **vẽ bằng code GDI+** trong `GUI/TraArt.cs`, không cần file ảnh và co giãn theo màn hình.
- Mỗi trang có banner riêng: Bán hàng (tách trà + hộp), Hóa đơn (tờ hóa đơn + tách trà), Khách hàng (người đội nón lá nhắm mắt thưởng trà, cạnh ấm trà), Sản phẩm (các hộp trà), Nhập hàng (thùng hàng), Danh mục (ấm trà), Thống kê (ruộng chè), Tài khoản (ấm + tách).
- Đổi hình cho trang nào thì sửa `case` tương ứng trong `TraArt.VeCanhBanner`.

## Giao diện (đợt nâng cấp nút / ô nhập)
- Nút bo góc `NutTra` (nền đặc cho thao tác chính, nền trắng viền màu cho thao tác phụ), lưới nút đều nhau, nút lẻ cuối tự kéo dài hết hàng.
- Bố cục dạng "thẻ" trắng trên nền xanh nhạt; form dùng nhãn nhỏ phía trên ô nhập, các ô cùng hàng chia đều.
- Bảng dữ liệu: tiêu đề sáng, đường kẻ ngang mảnh, bỏ viền đen.
- Đã áp dụng cho: Khách hàng, Sản phẩm, Thống kê, Tài khoản. Các trang còn lại (Bán hàng, Hóa đơn, Nhập hàng, Danh mục) vẫn bố cục cũ.

## Giao diện kéo thả (Designer)
Đã chuyển sang kiểu Designer (mở file ở chế độ Design trong Visual Studio): `FrmDangNhap`, `FrmMain`, `UcKhachHang`, `UcSanPham`, `UcThongKe`, `UcTaiKhoan`.
Mỗi form/trang gồm: `X.cs` (logic) + `X.Designer.cs` (giao diện, do Designer quản lý). Control tự vẽ dùng được trong Toolbox sau khi build: `NutTra`, `TheTra`, `LuoiTra`, `OVien`, `KhungDangNhap`, `KhungMenu`, `LogoTra`, `BieuDoCot`.
Tất cả 8 trang chức năng đều đã chuyển sang Designer (Bán hàng, Hóa đơn, Khách hàng, Sản phẩm, Nhập hàng, Danh mục, Thống kê, Tài khoản).


## Xem trước hóa đơn dạng report (RDLC)

Sau khi thanh toán (hoặc bấm **Xem / In** ở trang Hóa đơn), hệ thống mở cửa sổ `FrmXemHoaDon` hiển thị hóa đơn bằng
**ReportViewer + RDLC** (`GUI/Reports/HoaDon.rdlc`) - có thể phóng to, chuyển trang, in, xuất; từ đó bấm
**Xuất PDF / Xuất Excel** như cũ.

- Gói dùng: `ReportViewerCore.WinForms` 15.1.33 (bản cộng đồng chạy trên .NET 8; Microsoft chỉ hỗ trợ ReportViewer cho .NET Framework). Visual Studio tự khôi phục NuGet khi build.
- Muốn chỉnh mẫu hóa đơn bằng giao diện kéo thả: cài extension **Microsoft RDLC Report Designer** (Extensions > Manage Extensions), rồi mở `Reports/HoaDon.rdlc`.
- Dữ liệu cấp cho report: dataset `HoaDon` (1 dòng từ `HoaDonDTO`), `ChiTiet` (các dòng hàng) và 3 tham số `TenCuaHang`, `DiaChi`, `DienThoai`.
