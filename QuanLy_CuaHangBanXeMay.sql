-- =============================
-- TẠO DATABASE
-- =============================
CREATE DATABASE QL_CuaHangBanXeMay;
GO
USE QL_CuaHangBanXeMay;
GO
-- =============================
-- TẠO CÁC BẢNG
-- =============================

CREATE TABLE TaiKhoan (
    MaTK INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap VARCHAR(50) UNIQUE NOT NULL,
    MatKhau VARCHAR(255) NOT NULL,
    VaiTro NVARCHAR(20) DEFAULT N'KhachHang' CHECK (VaiTro IN (N'Admin', N'KhachHang')),
    NgayTao DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE KhachHang (
    MaKH INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    GioiTinh NVARCHAR(10),
    NgaySinh DATE,
    DienThoai VARCHAR(15),
    Email VARCHAR(100),
    DiaChi NVARCHAR(255),
    MaTK INT,
    FOREIGN KEY (MaTK) REFERENCES TaiKhoan(MaTK)
);
GO

CREATE TABLE HangXe (
    MaHang INT IDENTITY(1,1) PRIMARY KEY,
    TenHang NVARCHAR(100) NOT NULL,
    QuocGia NVARCHAR(100)
);
GO

-- BẢNG LoaiXe
CREATE TABLE LoaiXe (
    MaLoaiXe INT IDENTITY(1,1) PRIMARY KEY,
    TenLoaiXe NVARCHAR(50) NOT NULL UNIQUE
);
GO

-- BẢNG XeMay 
CREATE TABLE XeMay (
    MaXe INT IDENTITY(1,1) PRIMARY KEY,
    TenXe NVARCHAR(100) NOT NULL,
    Gia DECIMAL(18,2) NOT NULL,
    SoLuongTon INT DEFAULT 0,
    MauSac NVARCHAR(50),
    DungTich INT,
    HinhAnh VARCHAR(255),
    MoTa NVARCHAR(500),
    MaHang INT,
    MaLoaiXe INT,
    FOREIGN KEY (MaHang) REFERENCES HangXe(MaHang),
    FOREIGN KEY (MaLoaiXe) REFERENCES LoaiXe(MaLoaiXe) 
);
GO

CREATE TABLE GioHang (
    MaGH INT IDENTITY(1,1) PRIMARY KEY,
    MaKH INT,
    NgayTao DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);
GO

CREATE TABLE ChiTietGioHang (
    MaGH INT,
    MaXe INT,
    SoLuong INT DEFAULT 1,
    PRIMARY KEY (MaGH, MaXe),
    FOREIGN KEY (MaGH) REFERENCES GioHang(MaGH),
    FOREIGN KEY (MaXe) REFERENCES XeMay(MaXe)
);
GO

CREATE TABLE DonHang (
    MaDH INT IDENTITY(1,1) PRIMARY KEY,
    MaKH INT,
    NgayDat DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18,2),
    TrangThai NVARCHAR(50) DEFAULT N'Chờ xử lý',
    DiaChiGiaoHang NVARCHAR(255),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);
GO

CREATE TABLE ChiTietDonHang (
    MaDH INT,
    MaXe INT,
    SoLuong INT,
    DonGia DECIMAL(18,2),
    PRIMARY KEY (MaDH, MaXe),
    FOREIGN KEY (MaDH) REFERENCES DonHang(MaDH),
    FOREIGN KEY (MaXe) REFERENCES XeMay(MaXe)
);
GO

CREATE TABLE NhanVien (
    MaNV INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100),
    ChucVu NVARCHAR(50),
    SDT VARCHAR(15),
    Email VARCHAR(100),
    MaTK INT,
    FOREIGN KEY (MaTK) REFERENCES TaiKhoan(MaTK)
);
GO

CREATE TABLE BaoHanh (
    MaBH INT IDENTITY(1,1) PRIMARY KEY,
    MaXe INT,
    MaKH INT,
    NgayMua DATE,
    ThoiHan INT,
    GhiChu NVARCHAR(255),
    FOREIGN KEY (MaXe) REFERENCES XeMay(MaXe),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);
GO

-- =============================
-- Thêm tài khoản người dùng 
-- =============================
SET IDENTITY_INSERT TaiKhoan ON; -- Cho phép chèn ID_tự_tăng bằng tay
INSERT INTO TaiKhoan (MaTK, TenDangNhap, MatKhau, VaiTro)
VALUES
(1, 'admin01', '123456', N'Admin'),
(2, 'admin02', '123456', N'Admin'),
(3, 'khach01', 'abc123', N'KhachHang'),
(4, 'khach02', 'abc123', N'KhachHang'),
(5, 'khach03', 'abc123', N'KhachHang');
SET IDENTITY_INSERT TaiKhoan OFF;
GO

-- =============================
-- Thêm khách hàng 
-- =============================
SET IDENTITY_INSERT KhachHang ON;
INSERT INTO KhachHang (MaKH, HoTen, GioiTinh, NgaySinh, DienThoai, Email, DiaChi, MaTK)
VALUES
(1, N'Nguyễn Văn A', N'Nam', '1995-03-15', '0909123456', 'vana@gmail.com', N'Hà Nội', 3), -- Link tới MaTK 3
(2, N'Trần Thị B', N'Nữ', '1998-06-21', '0909765432', 'thib@gmail.com', N'Hồ Chí Minh', 4), -- Link tới MaTK 4
(3, N'Lê Hữu C', N'Nam', '2000-11-02', '0912123123', 'huuc@gmail.com', N'Đà Nẵng', 5); -- Link tới MaTK 5
SET IDENTITY_INSERT KhachHang OFF;
GO

-- =============================
-- Thêm hãng xe
-- =============================
SET IDENTITY_INSERT HangXe ON;
INSERT INTO HangXe (MaHang, TenHang, QuocGia)
VALUES
(1, N'Honda', N'Nhật Bản'),
(2, N'Yamaha', N'Nhật Bản'),
(3, N'Suzuki', N'Nhật Bản'),
(4, N'Piaggio', N'Ý'),
(5, N'Kawasaki', N'Nhật Bản');
SET IDENTITY_INSERT HangXe OFF;
GO

-- =============================
-- Thêm loại xe
-- =============================
SET IDENTITY_INSERT LoaiXe ON;
INSERT INTO LoaiXe (MaLoaiXe, TenLoaiXe)
VALUES
(1, N'Tay ga'),
(2, N'Tay côn'),
(3, N'Số'),
(4, N'Cổ điển');
SET IDENTITY_INSERT LoaiXe OFF;
GO

-- =============================
-- Thêm xe máy
-- =============================
SET IDENTITY_INSERT XeMay ON;
INSERT INTO XeMay (MaXe, TenXe, Gia, SoLuongTon, MauSac, DungTich, HinhAnh, MoTa, MaHang, MaLoaiXe)
VALUES
(1, N'Air Blade 160', 52000000, 12, N'Xám đỏ đen', 160, 'airblade.png', N'Thiết kế thể thao, tiết kiệm xăng', 1, 1),
(2, N'SH Mode 125', 68000000, 8, N'Trắng', 125, 'shmode.png', N'Sang trọng, dành cho nữ', 1, 1),
(3, N'Exciter 155', 48000000, 10, N'Đen vàng', 155, 'exciter.png', N'Mẫu xe thể thao trẻ trung', 2, 2),
(4, N'Sirius Fi', 21000000, 20, N'Xanh đen', 115, 'sirius.png', N'Giá rẻ, tiết kiệm nhiên liệu', 2, 3),
(5, N'Raider R150', 49000000, 7, N'Đen đỏ', 150, 'raider.png', N'Động cơ mạnh mẽ, kiểu dáng thể thao', 3, 2),
(6, N'Vespa Primavera', 78000000, 5, N'Xanh biển', 125, 'vespa.png', N'Cổ điển, sang trọng', 4, 1),
(7, N'W175', 69000000, 6, N'Đen', 175, 'w175.png', N'Phong cách retro, mạnh mẽ', 5, 4);
SET IDENTITY_INSERT XeMay OFF;
GO
    
-- =============================
-- Thêm đơn hàng 
-- =============================
SET IDENTITY_INSERT DonHang ON;
INSERT INTO DonHang (MaDH, MaKH, NgayDat, TongTien, TrangThai, DiaChiGiaoHang)
VALUES
(1, 1, GETDATE(), 52000000, N'Hoàn thành', N'Hà Nội'), -- Link tới MaKH 1
(2, 2, GETDATE(), 68000000, N'Chờ giao', N'Hồ Chí Minh'), -- Link tới MaKH 2
(3, 3, GETDATE(), 49000000, N'Đang xử lý', N'Đà Nẵng'); -- Link tới MaKH 3
SET IDENTITY_INSERT DonHang OFF;
GO

-- =============================
-- Chi tiết đơn hàng
-- =============================
INSERT INTO ChiTietDonHang (MaDH, MaXe, SoLuong, DonGia)
VALUES
(1, 1, 1, 52000000), -- Đơn 1, mua xe 1
(2, 2, 1, 68000000), -- Đơn 2, mua xe 2
(3, 5, 1, 49000000); -- Đơn 3, mua xe 5
GO