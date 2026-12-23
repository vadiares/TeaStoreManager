/* Nâng cấp CSDL đã có: Admin -> ChuCuaHang, thêm vai trò QuanLy.
   Chạy MỘT LẦN trên database QuanLyCuaHangTra hiện tại (không mất dữ liệu). */
USE QuanLyCuaHangTra;
GO

-- 1) Bỏ ràng buộc CHECK cũ của cột VaiTro (tên do SQL Server tự đặt nên phải tìm)
DECLARE @ck NVARCHAR(200);
SELECT @ck = cc.name
FROM sys.check_constraints cc
JOIN sys.columns c ON c.object_id = cc.parent_object_id AND c.column_id = cc.parent_column_id
WHERE cc.parent_object_id = OBJECT_ID('dbo.TaiKhoan') AND c.name = 'VaiTro';
IF @ck IS NOT NULL EXEC('ALTER TABLE dbo.TaiKhoan DROP CONSTRAINT ' + QUOTENAME(@ck));
GO

-- 2) Đổi Admin thành chủ cửa hàng
UPDATE dbo.TaiKhoan SET VaiTro = 'ChuCuaHang' WHERE VaiTro = 'Admin';
GO

-- 3) Ràng buộc mới với 3 vai trò
ALTER TABLE dbo.TaiKhoan ADD CONSTRAINT CK_TaiKhoan_VaiTro
    CHECK (VaiTro IN ('ChuCuaHang', 'QuanLy', 'NhanVien'));
GO

-- 4) Thêm tài khoản quản lý mẫu: ql / ql123
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE TenDangNhap = 'ql')
    INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhau, HoTen, VaiTro)
    VALUES ('ql', '91052AD41968645A8451732F6E95EF5C375BEC9FBEA9F81763B72C83825573C2', N'Trần Minh Quản', 'QuanLy');
GO
