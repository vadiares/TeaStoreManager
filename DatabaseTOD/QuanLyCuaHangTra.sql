/* =====================================================================
   CSDL: QuanLyCuaHangTra  (SQL Server 2016 trở lên)
   Chạy toàn bộ file này trong SSMS. Có thể chạy lại nhiều lần (sẽ xóa dữ liệu cũ).
   Tài khoản mẫu:  admin / admin123   |   nv / nv123
   ===================================================================== */
USE master;
GO
IF DB_ID(N'QuanLyCuaHangTra') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyCuaHangTra SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyCuaHangTra;
END
GO
CREATE DATABASE QuanLyCuaHangTra;
GO
USE QuanLyCuaHangTra;
GO

/* ---------------------------- BẢNG ---------------------------- */
CREATE TABLE TaiKhoan (
    MaTK        INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap VARCHAR(50)    NOT NULL UNIQUE,
    MatKhau     VARCHAR(64)    NOT NULL,               -- SHA-256 (hex, chữ hoa)
    HoTen       NVARCHAR(100)  NOT NULL,
    VaiTro      VARCHAR(20)    NOT NULL CHECK (VaiTro IN ('ChuCuaHang','QuanLy','NhanVien')),
    TrangThai   BIT            NOT NULL DEFAULT 1
);

CREATE TABLE LoaiSanPham (
    MaLoai  INT IDENTITY(1,1) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE NhaCungCap (
    MaNCC  INT IDENTITY(1,1) PRIMARY KEY,
    TenNCC NVARCHAR(150) NOT NULL UNIQUE,
    SDT    VARCHAR(20)   NULL,
    DiaChi NVARCHAR(250) NULL
);

CREATE TABLE SanPham (
    MaSP       INT IDENTITY(1,1) PRIMARY KEY,
    TenSP      NVARCHAR(150) NOT NULL,
    MaLoai     INT           NOT NULL REFERENCES LoaiSanPham(MaLoai),
    XuatXu     NVARCHAR(100) NULL,                     -- vùng trồng / nơi sản xuất
    MoTa       NVARCHAR(500) NULL,
    HinhAnh    NVARCHAR(260) NULL,                     -- đường dẫn tương đối, vd: Images\che-xanh.jpg
    TrangThai  BIT           NOT NULL DEFAULT 1        -- 1 = đang kinh doanh
);

/* Mỗi sản phẩm có nhiều biến thể (dạng trà + quy cách đóng gói), mỗi biến thể có giá và tồn kho riêng */
CREATE TABLE BienThe (
    MaBT      INT IDENTITY(1,1) PRIMARY KEY,
    MaSP      INT           NOT NULL REFERENCES SanPham(MaSP) ON DELETE CASCADE,
    QuyCach   NVARCHAR(30)  NOT NULL,                  -- vd: 100g, 250g, Hộp 25 gói
    Dang      NVARCHAR(30)  NOT NULL,                  -- vd: Lá rời, Túi lọc
    GiaNhap   DECIMAL(18,0) NOT NULL DEFAULT 0 CHECK (GiaNhap >= 0),
    GiaBan    DECIMAL(18,0) NOT NULL CHECK (GiaBan >= 0),
    TonKho    INT           NOT NULL DEFAULT 0 CHECK (TonKho >= 0),
    TrangThai BIT           NOT NULL DEFAULT 1,
    CONSTRAINT UQ_BienThe UNIQUE (MaSP, QuyCach, Dang)
);

CREATE TABLE KhachHang (
    MaKH        INT IDENTITY(1,1) PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    SDT         VARCHAR(20)   NOT NULL UNIQUE,
    DiaChi      NVARCHAR(250) NULL,
    DiemTichLuy INT           NOT NULL DEFAULT 0
);

CREATE TABLE HoaDon (
    MaHD          INT IDENTITY(1,1) PRIMARY KEY,
    NgayLap       DATETIME      NOT NULL DEFAULT GETDATE(),
    MaKH          INT           NULL REFERENCES KhachHang(MaKH),   -- NULL = khách lẻ
    MaTK          INT           NOT NULL REFERENCES TaiKhoan(MaTK),
    TongTienHang  DECIMAL(18,0) NOT NULL,
    PhanTramGiam  DECIMAL(5,2)  NOT NULL DEFAULT 0,
    TienGiam      DECIMAL(18,0) NOT NULL DEFAULT 0,
    PhanTramVAT   DECIMAL(5,2)  NOT NULL DEFAULT 0,
    TienVAT       DECIMAL(18,0) NOT NULL DEFAULT 0,
    TongThanhToan DECIMAL(18,0) NOT NULL,
    TienKhachDua  DECIMAL(18,0) NOT NULL DEFAULT 0,
    DiemCong      INT           NOT NULL DEFAULT 0,
    GhiChu        NVARCHAR(250) NULL,
    TrangThai     BIT           NOT NULL DEFAULT 1                 -- 1 = hoàn thành, 0 = đã hủy
);

CREATE TABLE ChiTietHoaDon (
    MaHD      INT           NOT NULL REFERENCES HoaDon(MaHD) ON DELETE CASCADE,
    MaBT      INT           NOT NULL REFERENCES BienThe(MaBT),
    SoLuong   INT           NOT NULL CHECK (SoLuong > 0),
    DonGia    DECIMAL(18,0) NOT NULL,
    GiaVon    DECIMAL(18,0) NOT NULL DEFAULT 0,                    -- giá nhập tại thời điểm bán (để tính lợi nhuận)
    ThanhTien DECIMAL(18,0) NOT NULL,
    PRIMARY KEY (MaHD, MaBT)
);

CREATE TABLE PhieuNhap (
    MaPN     INT IDENTITY(1,1) PRIMARY KEY,
    NgayNhap DATETIME      NOT NULL DEFAULT GETDATE(),
    MaNCC    INT           NOT NULL REFERENCES NhaCungCap(MaNCC),
    MaTK     INT           NOT NULL REFERENCES TaiKhoan(MaTK),
    TongTien DECIMAL(18,0) NOT NULL,
    GhiChu   NVARCHAR(250) NULL
);

CREATE TABLE ChiTietPhieuNhap (
    MaPN       INT           NOT NULL REFERENCES PhieuNhap(MaPN) ON DELETE CASCADE,
    MaBT       INT           NOT NULL REFERENCES BienThe(MaBT),
    SoLuong    INT           NOT NULL CHECK (SoLuong > 0),
    DonGiaNhap DECIMAL(18,0) NOT NULL,
    ThanhTien  DECIMAL(18,0) NOT NULL,
    PRIMARY KEY (MaPN, MaBT)
);
GO

/* ------------------------- DỮ LIỆU MẪU ------------------------- */
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, VaiTro) VALUES
 ('admin', '240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9', N'Chủ cửa hàng', 'ChuCuaHang'),
 ('ql',    '91052AD41968645A8451732F6E95EF5C375BEC9FBEA9F81763B72C83825573C2', N'Trần Minh Quản', 'QuanLy'),
 ('nv',    '70AE1C421727D20EB63385AE5763F2D798DC4C0BD66663BDF0F13E7512F5767F', N'Nguyễn Thu Ngân', 'NhanVien');

INSERT INTO LoaiSanPham (TenLoai) VALUES
 (N'Chè xanh'), (N'Trà thảo mộc'), (N'Trà hoa'), (N'Trà ô long'), (N'Hồng trà'), (N'Dụng cụ pha trà');

INSERT INTO NhaCungCap (TenNCC, SDT, DiaChi) VALUES
 (N'HTX Chè Tân Cương', '0901234567', N'Xã Tân Cương, TP. Thái Nguyên'),
 (N'Vườn thảo mộc Đà Lạt', '0987654321', N'Phường 8, TP. Đà Lạt, Lâm Đồng'),
 (N'Công ty TNHH Trà Hương Việt', '0912000111', N'Quận Tân Phú, TP.HCM');

INSERT INTO SanPham (TenSP, MaLoai, XuatXu, MoTa) VALUES
 (N'Chè xanh Tân Cương đặc biệt', 1, N'Thái Nguyên', N'Cánh chè xoăn, nước xanh vàng, hậu ngọt'),
 (N'Chè xanh Mộc Châu',           1, N'Sơn La',      N'Hương cốm nhẹ, vị chát dịu'),
 (N'Trà atiso sấy khô',           2, N'Đà Lạt',      N'Mát gan, dùng nóng hoặc lạnh'),
 (N'Trà gừng sả thảo mộc',        2, N'Lâm Đồng',    N'Ấm bụng, hương sả thơm'),
 (N'Trà hoa cúc',                 3, N'Hưng Yên',    N'Hoa cúc sấy lạnh, vị ngọt thanh'),
 (N'Trà hoa nhài',                3, N'Thái Nguyên', N'Chè xanh ướp hoa nhài tự nhiên'),
 (N'Ô long Bảo Lộc',              4, N'Lâm Đồng',    N'Hương sữa nhẹ, hậu vị ngọt'),
 (N'Hồng trà Shan tuyết',         5, N'Hà Giang',    N'Cổ thụ Shan tuyết, vị đậm đà'),
 (N'Ấm trà gốm men rạn',          6, N'Bát Tràng',   N'Dung tích 300 ml, kèm lọc inox');

INSERT INTO BienThe (MaSP, QuyCach, Dang, GiaNhap, GiaBan, TonKho) VALUES
 (1, N'100g',        N'Lá rời',  60000, 120000, 30),
 (1, N'250g',        N'Lá rời', 140000, 270000, 20),
 (1, N'500g',        N'Lá rời', 270000, 520000, 10),
 (1, N'Hộp 25 gói',  N'Túi lọc', 35000,  70000, 25),
 (2, N'100g',        N'Lá rời',  50000, 100000, 25),
 (2, N'250g',        N'Lá rời', 115000, 230000, 18),
 (3, N'200g',        N'Lá rời',  45000,  95000, 15),
 (3, N'Hộp 20 gói',  N'Túi lọc', 30000,  65000, 20),
 (4, N'Hộp 20 gói',  N'Túi lọc', 28000,  60000, 30),
 (4, N'200g',        N'Lá rời',  40000,  85000, 14),
 (5, N'100g',        N'Hoa sấy', 45000,  95000, 22),
 (5, N'250g',        N'Hoa sấy',105000, 210000, 12),
 (6, N'100g',        N'Lá rời',  55000, 110000, 20),
 (6, N'Hộp 25 gói',  N'Túi lọc', 38000,  75000, 16),
 (7, N'100g',        N'Lá rời',  90000, 180000, 12),
 (7, N'250g',        N'Lá rời', 210000, 420000,  8),
 (8, N'100g',        N'Lá rời', 110000, 230000,  6),
 (8, N'250g',        N'Lá rời', 260000, 520000,  4),
 (9, N'300ml',       N'Gốm trắng',150000, 320000, 5);

INSERT INTO KhachHang (HoTen, SDT, DiaChi, DiemTichLuy) VALUES
 (N'Trần Minh Anh', '0912345678', N'Quận 1, TP.HCM', 240),
 (N'Lê Hoàng Nam',  '0934567890', N'Quận 3, TP.HCM', 60),
 (N'Phạm Thị Lan',  '0978123456', N'Thủ Đức, TP.HCM', 520);
GO
