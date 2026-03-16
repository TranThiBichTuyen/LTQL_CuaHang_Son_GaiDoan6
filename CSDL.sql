Drop Database QLBH_Son;
USE QLBH_Son;
GO

-- 1️⃣ XÓA DỮ LIỆU

DELETE FROM NhatKy_SanPham;
DELETE FROM NhatKy_HoaDon;
DELETE FROM ChiTietPhieuNhap;
DELETE FROM PhieuNhap;
DELETE FROM HoaDon_ChiTiet;
DELETE FROM HoaDon;
DELETE FROM TonKho;
DELETE FROM SanPham;
DELETE FROM HangSanXuat;
DELETE FROM LoaiSanPham;
DELETE FROM TaiKhoan;
DELETE FROM NhanVien;
DELETE FROM KhachHang;
DELETE FROM ThongKe;
GO
--------------------------------------------------
-- 2️⃣ RESET IDENTITY (THEO MẪU)
--------------------------------------------------

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'HangSanXuat' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('HangSanXuat', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'LoaiSanPham' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('LoaiSanPham', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'SanPham' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('SanPham', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'NhanVien' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('NhanVien', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'KhachHang' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('KhachHang', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'HoaDon' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('HoaDon', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'HoaDon_ChiTiet' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('HoaDon_ChiTiet', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'PhieuNhap' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('PhieuNhap', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'ChiTietPhieuNhap' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('ChiTietPhieuNhap', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'TaiKhoan' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('TaiKhoan', RESEED, 0);

	IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'ThongKe' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('ThongKe', RESEED, 0);
GO
SET IDENTITY_INSERT HangSanXuat ON
INSERT INTO HangSanXuat(ID, TenHangSanXuat, SoDienThoai, DiaChi)
VALUES
(1,N'3CE', '0936272757',N'Hà Nội'),
(2,N'MAC', '0976231896',N'Canada'),
(3,N'Dior', '0587325789',N'Paris'),
(4,N'Black Rouge', '0547823790', N'TP. HCM'),
(5,N'Romand', '0342146789', N'Hàn Quốc'),
(6,N'Colorkey', '0547868490', N'TP.HCM');
SET IDENTITY_INSERT HangSanXuat OFF
GO
SET IDENTITY_INSERT LoaiSanPham ON
INSERT INTO LoaiSanPham(ID, TenLoai)
VALUES
(1,N'Son lì'),
(2,N'Son kem'),
(3,N'Son tint'),
(4,N'Son dưỡng'),
(5,N'Son bóng');
SET IDENTITY_INSERT LoaiSanPham OFF
GO
INSERT INTO NhanVien
(HoVaTen, DienThoai, DiaChi, TenDangNhap, MatKhau, QuyenHan, NgaySinh, HinhThucLamViec, GioiTinh)
VALUES
(N'Nguyễn Thị Lan', '0909123456', N'Long Xuyên', 'admin',
'$2a$11$XGOVk9m4HqzXBlwVvhKN/ur8FS/keV9QyuCwikTL67sL0gqNUupMa',
1, '1995-05-01', N'Full-time', N'Nữ'),

(N'Trần Mỹ Duyên', '0912345678', N'Châu Thành', 'nhanvien',
'$2a$11$c1syEtekaZ6OJrX77mGoJ.6mu4YuUjUHvKrliW8oOU3M3u7I6zyuy',
0, '1998-08-10', N'Part-time', N'Nữ');
GO

INSERT INTO KhachHang (HoVaTen, DienThoai, DiaChi)
VALUES
(N'Lê Thị Ngọc', '0933222111', N'Vĩnh Long'),
(N'Lê Nguyễn Hoàng Nam', '09336389111', N'Long Xuyên'),
(N'Trần Thị Bích Tuyền', '0732578912', N'Kiên Giang'),
(N'Phạm Thuỳ Trang', '0944555666', N'Châu Đốc');
GO

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro, NhanVienID)
VALUES
('admin',
'$2a$11$XGOVk9m4HqzXBlwVvhKN/ur8FS/keV9QyuCwikTL67sL0gqNUupMa',
'Admin', 1),

('nhanvien',
'$2a$11$c1syEtekaZ6OJrX77mGoJ.6mu4YuUjUHvKrliW8oOU3M3u7I6zyuy',
'NhanVien', 2);
GO

INSERT INTO SanPham
(HangSanXuatID, LoaiSanPhamID, TenSanPham, DonGia, SoLuong, HinhAnh, MoTa)
VALUES
(2, 1, N'MAC Ruby Woo', 550000, 50, 'mac.jpg', N'Son đỏ huyền thoại'),
(4, 2, N'Black Rouge A12', 180000, 100, 'br.jpg', N'Son kem bán chạy'),
(3, 4, N'Son dưỡng Dior 065', 900000, 80, 'dior065.jpg', N'Son dưỡng có màu đỏ nâu'),
(1, 1, N'3CE dạng thỏi', 650000, 32, 'sonthoi_3ce_4g.jpg', N'Son thỏi mẫu mới, top son 4G'),
(4, 3, N'BlackRouge Air Fit Velvet Tint', 750000, 32, 'blackRouge_Air Fit Velvet Tint.jpg', N'Dòng son tint bền màu lâu trôi'),
(4, 3, N'BlackRouge Air Fit Velvet Tint A31', 750000, 32, 'Air Fit Velvet Tint_a31.jpg', N'Son có ánh hồng, màu a31'),
(6, 1, N'Colorkey', 620000, 15, 'colorkey.jpg', N'Son bền màu lâu trôi, đỏ mận'),
(5, 5, N'Romand 06', 120000, 80, 'Roman_06.jpg', N'Son tint cam đào');
GO
INSERT INTO PhieuNhap (NgayNhap, NhanVienID, GhiChu)
VALUES
(GETDATE(), 1, N'Nhập hàng đợt 1');
GO

INSERT INTO ChiTietPhieuNhap
(PhieuNhapID, SanPhamID, SoLuongNhap, DonGiaNhap)
VALUES
(1, 1, 200, 400000),
(1, 2, 300, 120000),
(1, 3, 150, 300000),
(1, 4, 100, 400000),
(1, 5, 70, 500000),
(1, 6, 70, 500000),
(1, 7, 50, 200000),
(1, 8, 100, 100000);
GO
-- CẬP NHẬT KHO SAU NHẬP

UPDATE SanPham SET SoLuong = SoLuong + 200 WHERE ID = 1;
UPDATE SanPham SET SoLuong = SoLuong + 300 WHERE ID = 2;
UPDATE SanPham SET SoLuong = SoLuong + 150 WHERE ID = 3;
UPDATE SanPham SET SoLuong = SoLuong + 100 WHERE ID = 4;
UPDATE SanPham SET SoLuong = SoLuong + 70 WHERE ID = 5;
UPDATE SanPham SET SoLuong = SoLuong + 50 WHERE ID = 6;
UPDATE SanPham SET SoLuong = SoLuong + 100 WHERE ID = 7;


GO

SET IDENTITY_INSERT HoaDon ON;
INSERT INTO HoaDon(ID, NhanVienID, KhachHangID, NgayLap, GhiChuHoaDon) VALUES
(1, 2, 1, GETDATE(), N'Mua son MAC và 3CE'),
(2, 1, 3, GETDATE(), N'Mua son Romand');
SET IDENTITY_INSERT HoaDon OFF;
GO

SET IDENTITY_INSERT HoaDon_ChiTiet ON;
INSERT INTO HoaDon_ChiTiet(ID, HoaDonID, SanPhamID, SoLuongBan, DonGiaBan) VALUES
(1, 1, 1, 2, 550000),   -- 2 MAC
(2, 1, 4, 1, 650000),   -- 1 3CE
(3, 2, 8, 3, 120000);   -- 3 Romand
SET IDENTITY_INSERT HoaDon_ChiTiet OFF;
GO

-- CẬP NHẬT TỒN KHO SAU BÁN
--where là san pham Id
UPDATE SanPham SET SoLuong = SoLuong - 2 WHERE ID = 1;
UPDATE SanPham SET SoLuong = SoLuong - 1 WHERE ID = 4;
UPDATE SanPham SET SoLuong = SoLuong - 3 WHERE ID = 8;
GO

INSERT INTO ThongKe
(
    ThoiGian,
    TongSoHoaDon,
    TongSoSanPhamBan,
    TongDoanhThu,
    TongSoPhieuNhap,
    TongSoSanPhamNhap,
    TongTienNhap,
    TongSanPhamTon
)
VALUES
(
    GETDATE(),
    4,
    11,
    6860000,
    1,
    1040,
    291000000,
     (SELECT SUM(SoLuong) FROM SanPham)
)
Select *from SanPham;