-- Tạo database
CREATE DATABASE quanlybanhang1;
GO

USE quanlybanhang1;
GO

-- 1. Tạo bảng Thành Phố
CREATE TABLE ThanhPho (
    ThanhPho NVARCHAR(50) PRIMARY KEY,
    TenThanhPho NVARCHAR(100) NOT NULL
);
GO

-- 2. Tạo bảng Khách Hàng
CREATE TABLE KhachHang (
    MaKH NVARCHAR(50) PRIMARY KEY,
    TenCty NVARCHAR(100),
    DiaChi NVARCHAR(200),
    ThanhPho NVARCHAR(50),
    DienThoai NVARCHAR(20),
    FOREIGN KEY (ThanhPho) REFERENCES ThanhPho(ThanhPho)
);
GO

-- 3. Tạo bảng Nhân Viên
CREATE TABLE NhanVien (
    MaNV NVARCHAR(50) PRIMARY KEY,
    Ho NVARCHAR(50),
    Ten NVARCHAR(50),
    Nu BIT, -- 1 là Nữ, 0 là Nam
    NgayNV DATE,
    DiaChi NVARCHAR(200),
    DienThoai NVARCHAR(20),
    Hinh NVARCHAR(MAX)
);
GO

-- 4. Tạo bảng Sản Phẩm
CREATE TABLE SanPham (
    MaSP NVARCHAR(50) PRIMARY KEY,
    TenSP NVARCHAR(100),
    DonViTinh NVARCHAR(50),
    DonGia FLOAT,
    Hinh NVARCHAR(MAX)
);
GO

-- 5. Tạo bảng Hóa Đơn
CREATE TABLE HoaDon (
    MaHD NVARCHAR(50) PRIMARY KEY,
    MaKH NVARCHAR(50),
    MaNV NVARCHAR(50),
    NgayLapHD DATE,
    NgayNhanHang DATE,
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO

-- 6. Tạo bảng Chi Tiết Hóa Đơn
CREATE TABLE ChiTietHoaDon (
    MaHD NVARCHAR(50),
    MaSP NVARCHAR(50),
    SoLuong INT,
    PRIMARY KEY (MaHD, MaSP),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);
GO

-- 7. Tạo bảng Thành Viên (Dành cho chức năng đăng nhập)
CREATE TABLE thanhvien (
    Username NVARCHAR(50) PRIMARY KEY,
    Matkhau NVARCHAR(50) NOT NULL
);
GO

-- Insert một tài khoản mẫu để test code C#
INSERT INTO thanhvien (Username, Matkhau) VALUES ('admin', '123456');
GO