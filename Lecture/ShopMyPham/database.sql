-- Tạo database
CREATE DATABASE ShopMyPham;
GO
USE ShopMyPham;
GO

-- Bảng DANHMUC
CREATE TABLE DANHMUC (
    MaDM INT PRIMARY KEY IDENTITY(1,1),
    Ten NVARCHAR(100) NOT NULL
);

CREATE TABLE HoTroKhachHang (
    Id INT PRIMARY KEY IDENTITY,
    TieuDe NVARCHAR(255) NOT NULL,
    NoiDung NVARCHAR(MAX),
    NgayCapNhat DATETIME NOT NULL
);
CREATE TABLE BaoHanh (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    DienThoai NVARCHAR(20) NOT NULL,
    SanPham NVARCHAR(100) NOT NULL,
    Serial NVARCHAR(500),
    GhiChu NVARCHAR(500),
    NgayGui DATETIME NOT NULL
);
ALTER TABLE BaoHanh
ADD MaXacNhan NVARCHAR(100) NULL;
UPDATE BaoHanh SET MaXacNhan = '' WHERE MaXacNhan IS NULL;
-- Bảng MATHANG
CREATE TABLE MATHANG (
    MaMH INT PRIMARY KEY IDENTITY(1,1),
    Ten NVARCHAR(100) NOT NULL,
    GiaGoc INT NOT NULL,
    GiaBan INT NOT NULL,
    SoLuong SMALLINT NOT NULL,
    MoTa NVARCHAR(1000),
    Hinh NVARCHAR(255),
    MaDM INT NOT NULL FOREIGN KEY REFERENCES DANHMUC(MaDM),
    LuotXem INT,
    LuotMua INT
);
ALTER TABLE MatHang ADD IsHot BIT DEFAULT 0;

-- Bảng KHACHHANG
CREATE TABLE KHACHHANG (
    MaKH INT PRIMARY KEY IDENTITY(1,1),
    Ten NVARCHAR(100) NOT NULL,
    DienThoai VARCHAR(20) NOT NULL,
    Email VARCHAR(50),
    MatKhau VARCHAR(50)
);

-- Bảng DIACHI
CREATE TABLE DIACHI (
    MaDC INT PRIMARY KEY IDENTITY(1,1),
    MaKH INT NOT NULL FOREIGN KEY REFERENCES KHACHHANG(MaKH),
    Duong NVARCHAR(100) NOT NULL,
    Phuong NVARCHAR(50),
    QuanHuyen NVARCHAR(50),
    TinhThanh NVARCHAR(50)
);

-- Bảng HOADON
CREATE TABLE HOADON (
    MaHD INT PRIMARY KEY IDENTITY(1,1),
    MaKH INT NOT NULL FOREIGN KEY REFERENCES KHACHHANG(MaKH),
    Ngay DATETIME NOT NULL,
    TongTien INT,
    TrangThai INT
);

-- Bảng CTHOADON (Chi tiết hóa đơn)
CREATE TABLE CTHOADON (
    MaCTHD INT PRIMARY KEY IDENTITY(1,1),
    MaHD INT NOT NULL FOREIGN KEY REFERENCES HOADON(MaHD),
    MaMH INT NOT NULL FOREIGN KEY REFERENCES MATHANG(MaMH),
    DonGia INT NOT NULL,
    SoLuong INT NOT NULL,
    ThanhTien INT NOT NULL
);

-- Bảng CHUCVU
CREATE TABLE CHUCVU (
    MaCV INT PRIMARY KEY IDENTITY(1,1),
    Ten NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(255)
);

-- Bảng NHANVIEN
CREATE TABLE NHANVIEN (
    MaNV INT PRIMARY KEY IDENTITY(1,1),
    Ten NVARCHAR(100) NOT NULL,
    DienThoai VARCHAR(20) NOT NULL,
    Email VARCHAR(50),
    MatKhau VARCHAR(50),
    MaCV INT FOREIGN KEY REFERENCES CHUCVU(MaCV)
);
SELECT Id, DienThoai, SanPham, Serial, GhiChu, NgayGui, MaXacNhan
FROM BaoHanh
WHERE Serial IS NULL
   OR GhiChu IS NULL
   OR MaXacNhan IS NULL;
select*from HoTroKhachHang
-- INSERT dữ liệu DANHMUC
INSERT INTO DANHMUC (Ten) VALUES
(N'Mỹ phẩm da mặt'),
(N'Trang điểm'),
(N'Dưỡng tóc'),
(N'Nước hoa'),
(N'Sữa tắm'),
(N'Dưỡng thể'),
(N'Chăm sóc môi'),
(N'Dụng cụ làm đẹp');
--
INSERT INTO BaoHanh (DienThoai, SanPham, Serial, GhiChu, NgayGui, MaXacNhan)
VALUES 
(N'0909123456', N'Serum Dưỡng Da AHA', N'SN12345678', N'Sản phẩm bị lỗi bơm', GETDATE(), N'CAPTCHA123'),
(N'0911222333', N'Sữa Rửa Mặt Tạo Bọt', N'SN88889999', N'Không tạo bọt như mô tả', GETDATE(), N'CAPTCHA456'),
(N'0987654321', N'Kem Dưỡng Ẩm', N'SN23456789', N'Sản phẩm bị mùi lạ', GETDATE(), N'CAPTCHA789'),
(N'0933445566', N'Mặt Nạ Ngủ', N'SN98765432', N'Bao bì rách', GETDATE(), N'CAPTCHA321'),
(N'0900555777', N'Toner Làm Sạch', N'SN11223344', N'Da kích ứng', GETDATE(), N'CAPTCHA654'),
(N'0911999888', N'Serum Vitamin C', N'SN55667788', N'Sản phẩm hết hạn', GETDATE(), N'CAPTCHA987'),
(N'0944332211', N'Sữa Rửa Mặt Dịu Nhẹ', N'SN66778899', N'Không phù hợp da', GETDATE(), N'CAPTCHA246'),
(N'0922334455', N'Kem Chống Nắng', N'SN33445566', N'Chất kem bị vón cục', GETDATE(), N'CAPTCHA135'),
(N'0977332211', N'Serum Vitamin C', N'SN77889900', N'Sản phẩm đổi màu bất thường', GETDATE(), N'CAPTCHA555'),
(N'0955667788', N'Sữa Dưỡng Thể Trắng Da', N'SN66778899', N'Mùi hương khác so với mô tả', GETDATE(), N'CAPTCHA666'),
(N'0933445566', N'Nước Hoa Hồng Cân Bằng', N'SN55667788', N'Bị rò rỉ trong quá trình giao hàng', GETDATE(), N'CAPTCHA777'),
(N'0966778899', N'Mặt Nạ Dưỡng Da', N'SN99887766', N'Hộp bị méo, tem rách', GETDATE(), N'CAPTCHA888'),
(N'0909111222', N'Tẩy Trang Micellar', N'SN33445566', N'Dị ứng sau khi dùng 1 lần', GETDATE(), N'CAPTCHA999'),
(N'0911222333', N'Sữa Rửa Mặt Tạo Bọt', N'SN88889999', N'Không tạo bọt như mô tả', GETDATE(), N'CAPTCHA111');


SELECT * FROM BaoHanh;


INSERT INTO HoTroKhachHang (TieuDe, NoiDung, NgayCapNhat)
VALUES
(N'Đặt hàng', N'Bạn có thể đặt hàng trực tiếp qua website hoặc ứng dụng.', GETDATE()),
(N'Vận chuyển', N'Chúng tôi hỗ trợ giao hàng toàn quốc trong 2H tại một số khu vực.', GETDATE()),
(N'Chính sách đổi trả', N'Đổi trả trong vòng 7 ngày với sản phẩm lỗi do nhà sản xuất.', GETDATE()),
(N'Tài khoản', N'Bạn có thể tạo và quản lý tài khoản của mình để theo dõi đơn hàng.', GETDATE());

-- INSERT dữ liệu MATHANG
INSERT INTO MATHANG (Ten, GiaGoc, GiaBan, SoLuong, MoTa, Hinh, MaDM, LuotXem, LuotMua) VALUES
(N'Sữa rửa mặt Nivea Men', 70000, 85000, 60, N'Kiểm soát nhờn cho nam giới', N'niveamen.jpg', 1, 120, 95),
(N'Sữa tắm X-Men Active', 65000, 79000, 45, N'Hương nam tính mạnh mẽ', N'xmen_active.jpg', 1, 110, 88),
(N'Sáp vuốt tóc Loreal Homme', 120000, 135000, 30, N'Giữ nếp mạnh mẽ', N'loreal_homme.jpg', 2, 95, 60),
(N'Nước hoa Bleu de Chanel', 1800000, 1990000, 10, N'Hương gỗ nam tính', N'chanel_bleu.jpg', 3, 200, 160),
(N'Kem cạo râu Gillette', 40000, 50000, 40, N'Mềm mại và mát lạnh', N'gillette_cream.jpg', 2, 85, 50),
(N'Dao cạo râu Gillette Mach3', 160000, 180000, 20, N'Cạo sát, êm ái', N'mach3.jpg', 2, 100, 80),
(N'Dầu gội Head & Shoulders Men', 95000, 110000, 35, N'Sạch gàu, mát lạnh', N'hns_men.jpg', 1, 90, 65),
(N'Nước hoa nam Versace Eros', 1450000, 1580000, 12, N'Mạnh mẽ, lôi cuốn', N'versace_eros.jpg', 3, 170, 120),
(N'Xịt toàn thân AXE Dark Temptation', 90000, 110000, 40, N'Hương chocolate đặc trưng', N'axe_dark.jpg', 2, 130, 100),
(N'Gel vuốt tóc Romano Classic', 60000, 75000, 25, N'Phong cách lịch lãm', N'romano_gel.jpg', 2, 70, 45),

(N'Sữa rửa mặt Oxy Perfect Wash', 79000, 95000, 50, N'Sạch sâu, giảm mụn', N'oxy_perfect.jpg', 1, 80, 65),
(N'Sáp tạo kiểu Gatsby', 85000, 98000, 30, N'Bám lâu, dễ rửa trôi', N'gatsby.jpg', 2, 90, 55),
(N'Nước hoa nam Dior Sauvage', 2100000, 2290000, 8, N'Hương cay nồng nam tính', N'dior_sauvage.jpg', 3, 250, 180),
(N'Sữa tắm Romano Gentleman', 70000, 85000, 30, N'Dịu nhẹ, nam tính', N'romano_gentleman.jpg', 1, 65, 40),
(N'Bộ dao cạo râu Philips', 850000, 950000, 10, N'Cạo khô và ướt tiện lợi', N'philips_shaver.jpg', 2, 100, 75),
(N'Son dưỡng môi Nivea Men', 45000, 55000, 25, N'Giữ ẩm, không bóng', N'nivea_men_lip.jpg', 4, 60, 35),
(N'Dầu gội Romano VIP', 75000, 90000, 30, N'Tỏa hương lâu dài', N'romano_vip.jpg', 1, 88, 70),
(N'Sáp vuốt tóc By Vilain Gold Digger', 250000, 270000, 15, N'Độ giữ nếp cao', N'byvilain.jpg', 2, 95, 68),
(N'Nước hoa nam CK One', 1200000, 1350000, 10, N'Hương nhẹ, trung tính', N'ckone.jpg', 3, 140, 90),
(N'Gel rửa mặt Oxy Total', 85000, 99000, 40, N'Ngừa mụn, sạch nhờn', N'oxy_total.jpg', 1, 100, 85),

(N'Sữa tắm X-Men Wood', 65000, 75000, 25, N'Hương gỗ quyến rũ', N'xmen_wood.jpg', 1, 78, 60),
(N'Sáp vuốt tóc Tigi Bed Head', 230000, 250000, 18, N'Dễ tạo kiểu, không bết', N'tigi.jpg', 2, 95, 72),
(N'Nước hoa nam Bvlgari Man', 1800000, 1980000, 10, N'Tinh tế, sang trọng', N'bvlgari_man.jpg', 3, 155, 110),
(N'Sữa rửa mặt Garnier Men', 75000, 89000, 35, N'Sạch sâu, sáng da', N'garnier_men.jpg', 1, 92, 66),
(N'Son dưỡng môi Vaseline Men', 40000, 52000, 20, N'Không màu, chống khô môi', N'vaseline_men.jpg', 4, 50, 30),
(N'Dầu gội Clear Men Cool Sport', 98000, 115000, 40, N'Mát lạnh, sạch gàu', N'clear_men.jpg', 1, 115, 95),
(N'Xịt toàn thân Old Spice', 99000, 120000, 25, N'Hương nam cổ điển', N'oldspice.jpg', 2, 85, 50),
(N'Gel vuốt tóc Schwarzkopf', 150000, 170000, 20, N'Giữ kiểu linh hoạt', N'schwarzkopf.jpg', 2, 77, 58),
(N'Nước hoa nam Paco Rabanne 1 Million', 2100000, 2250000, 8, N'Hương sang trọng, đặc biệt', N'1million.jpg', 3, 190, 160),
(N'Bộ sản phẩm cạo râu Wilkinson', 290000, 320000, 15, N'Trọn bộ tiện lợi', N'wilkinson.jpg', 2, 80, 60);
--

UPDATE MatHang SET IsHot = 1 WHERE Ten = N'Serum Dưỡng Da AHA';
UPDATE MatHang SET IsHot = 1 WHERE Ten = N'Sữa Rửa Mặt Tạo Bọt';
UPDATE MatHang SET IsHot = 1 WHERE Ten = N'Kem Chống Nắng SPF50';
UPDATE MatHang SET IsHot = 1 WHERE Ten = N'Nước Hoa Hồng Cân Bằng';
UPDATE MatHang SET IsHot = 1 WHERE Ten = N'Mặt Nạ Dưỡng Da';
UPDATE MatHang SET IsHot = 1 WHERE Ten = N'Tẩy Trang Micellar';
UPDATE MatHang SET IsHot = 1 WHERE Ten = N'Serum Vitamin C';
UPDATE MatHang SET IsHot = 1 WHERE Ten = N'Sữa Dưỡng Thể Trắng Da';

--
UPDATE MATHANG
SET GiaGoc = 1990000, GiaBan = 1800000
WHERE Ten = N'Nước hoa Bleu de Chanel';

UPDATE MATHANG
SET GiaGoc = 110000, GiaBan = 95000
WHERE Ten = N'Dầu gội Head & Shoulders Men';

UPDATE MATHANG
SET GiaGoc = 99000, GiaBan = 79000
WHERE Ten = N'Sữa tắm X-Men Active';

UPDATE MATHANG
SET GiaGoc = 99000, GiaBan = 79000
WHERE Ten = N'Son dưỡng môi Nivea Men';

UPDATE MATHANG
SET GiaGoc = 1980000, GiaBan = 1800000
WHERE Ten = N'Nước hoa nam Bvlgari Man';

UPDATE MATHANG
SET GiaGoc = 115000, GiaBan = 98000
WHERE Ten = N'Dầu gội Clear Men Cool Sport';

UPDATE MATHANG
SET GiaGoc = 270000, GiaBan = 250000
WHERE Ten = N'Sáp vuốt tóc By Vilain Gold Digger';

UPDATE MATHANG
SET GiaGoc = 2290000, GiaBan = 2100000
WHERE Ten = N'Nước hoa nam Dior Sauvage';

UPDATE MATHANG
SET GiaGoc = 75000, GiaBan = 60000
WHERE Ten = N'Gel vuốt tóc Romano Classic';

UPDATE MATHANG
SET GiaGoc = 89000, GiaBan = 75000
WHERE Ten = N'Sữa rửa mặt Garnier Men';

UPDATE MATHANG
SET GiaGoc = 170000, GiaBan = 150000
WHERE Ten = N'Gel vuốt tóc Schwarzkopf';

UPDATE MATHANG
SET GiaGoc = 99000, GiaBan = 85000
WHERE Ten = N'Gel rửa mặt Oxy Total';

UPDATE MATHANG
SET GiaGoc = 75000, GiaBan = 60000
WHERE Ten = N'Sữa tắm Romano Gentleman';

UPDATE MATHANG
SET GiaGoc = 79000, GiaBan = 65000
WHERE Ten = N'Sữa tắm X-Men Wood';

UPDATE MATHANG
SET GiaGoc = 270000, GiaBan = 230000
WHERE Ten = N'Sáp vuốt tóc Tigi Bed Head';

UPDATE MATHANG
SET GiaGoc = 55000, GiaBan = 45000
WHERE Ten = N'Son dưỡng môi Vaseline Men';

UPDATE MATHANG
SET GiaGoc = 50000, GiaBan = 40000
WHERE Ten = N'Kem cạo râu Gillette';

-- INSERT dữ liệu KHACHHANG
INSERT INTO KHACHHANG (Ten, DienThoai, Email, MatKhau) VALUES
(N'Lê Ngọc Mai', '0909123456', 'mai@gmail.com', '123456'),
(N'Trần Văn Nam', '0911123456', 'nam@gmail.com', '123456'),
(N'Nguyễn Thị Hoa', '0938123456', 'hoa@gmail.com', 'abc123'),
(N'Lê Hữu Phước', '0902123456', 'phuoc@gmail.com', 'ph123'),
(N'Trịnh Hồng Ngọc', '0907123456', 'ngoc@gmail.com', 'pw456'),
(N'Phạm Thanh Tùng', '0978123456', 'tung@gmail.com', '123456'),
(N'Đào Thị Minh', '0969123456', 'minh@gmail.com', '654321'),
(N'Lương Văn Bình', '0939123456', 'binh@gmail.com', 'pass');

-- INSERT dữ liệu DIACHI
INSERT INTO DIACHI (MaKH, Duong, Phuong, QuanHuyen, TinhThanh) VALUES
(1, N'123 Lê Lợi', N'Bến Thành', N'Quận 1', N'HCM'),
(2, N'56 Phan Đình Phùng', N'Phường 2', N'Phú Nhuận', N'HCM'),
(3, N'88 Lý Thường Kiệt', N'Phường 15', N'Tân Bình', N'HCM'),
(4, N'12 Nguyễn Trãi', N'Phường 5', N'Quận 5', N'HCM'),
(5, N'34 Hoàng Văn Thụ', N'Phường 9', N'Phú Nhuận', N'HCM'),
(6, N'67 Trường Chinh', N'Tân Sơn Nhì', N'Tân Phú', N'HCM'),
(7, N'21 Đinh Tiên Hoàng', N'Phường 3', N'Bình Thạnh', N'HCM'),
(8, N'45 Nguyễn Oanh', N'Phường 10', N'Gò Vấp', N'HCM');

-- INSERT dữ liệu CHUCVU
INSERT INTO CHUCVU (Ten, MoTa) VALUES
(N'Quản trị viên', N'Tài khoản admin'),
(N'Nhân viên bán hàng', N'Bán hàng trực tiếp'),
(N'Nhân viên kho', N'Quản lý tồn kho'),
(N'Nhân viên marketing', N'Quảng bá sản phẩm'),
(N'Chăm sóc khách hàng', N'Hỗ trợ và tư vấn'),
(N'Nhân viên IT', N'Quản lý hệ thống'),
(N'Kế toán', N'Thống kê tài chính'),
(N'Giao hàng', N'Vận chuyển đơn hàng');

-- INSERT dữ liệu NHANVIEN
INSERT INTO NHANVIEN (Ten, DienThoai, Email, MatKhau, MaCV) VALUES
(N'Nguyễn Văn An', '0901111111', 'an@gmail.com', 'admin', 1),
(N'Lê Thị Bình', '0902222222', 'binh@gmail.com', 'nv123', 2),
(N'Phạm Văn Cường', '0903333333', 'cuong@gmail.com', 'nv456', 3),
(N'Trần Thị Dung', '0904444444', 'dung@gmail.com', 'nv789', 4),
(N'Võ Hồng Em', '0905555555', 'em@gmail.com', 'cs1', 5),
(N'Đỗ Thị Gấm', '0906666666', 'gam@gmail.com', 'it123', 6),
(N'Huỳnh Nhật Hào', '0907777777', 'hao@gmail.com', 'kt123', 7),
(N'Ngô Minh Hưng', '0908888888', 'hung@gmail.com', 'gh456', 8);

--
SELECT * FROM DANHMUC
DELETE FROM DANHMUC WHERE MaDM IN (10, 11, 12, 13, 14, 15, 16);

SELECT mh.MaMH, mh.Ten AS TenMH, dm.Ten AS DanhMuc
FROM MATHANG mh
JOIN DANHMUC dm ON mh.MaDM = dm.MaDM
WHERE mh.Ten LIKE N'%nước hoa%' OR mh.Ten LIKE N'%dưỡng tóc%';

UPDATE MATHANG
SET MaDM = 4
WHERE Ten LIKE N'Nước hoa%';
DELETE FROM DANHMUC
WHERE MaDM >= 9;

ALTER TABLE DANHMUC
ADD CONSTRAINT UQ_DanhMuc_Ten UNIQUE (Ten);

SELECT mh.MaMH, mh.Ten AS TenMH, dm.Ten AS DanhMuc
FROM MATHANG mh
JOIN DANHMUC dm ON mh.MaDM = dm.MaDM
ORDER BY mh.MaMH;
SELECT * FROM DANHMUC;
--
UPDATE MATHANG SET MaDM = 7
WHERE Ten LIKE N'%môi%';

UPDATE MATHANG SET MaDM = 8
WHERE Ten LIKE N'%dao cạo%' OR Ten LIKE N'%Wilkinson%' OR Ten LIKE N'%dụng cụ%';

UPDATE MATHANG SET MaDM = 3
WHERE Ten LIKE N'%dưỡng thể%';

UPDATE MATHANG SET MaDM = 6
WHERE Ten LIKE N'%dưỡng tóc%' OR Ten LIKE N'%gội%' OR Ten LIKE N'%tóc%';

UPDATE MATHANG SET MaDM = 5
WHERE Ten LIKE N'%sữa tắm%';

UPDATE MATHANG 
SET MaDM = 6
WHERE Ten LIKE N'%tóc%' 
   OR Ten LIKE N'%gội%' 
   OR Ten LIKE N'%xả%' 
   OR Ten LIKE N'%Romano Classic%' 
   OR Ten LIKE N'%Schwarzkopf%' 
   OR Ten LIKE N'%Bed Head%' 
   OR Ten LIKE N'%Head & Shoulders%';

   SELECT * FROM KHACHHANG
  

-- Cập nhật bảng KHACHHANG
--DROP TABLE IF EXISTS KHACHHANG;

CREATE TABLE KHACHHANG (
    MaKH INT PRIMARY KEY IDENTITY(1,1),
    Ten NVARCHAR(100) NOT NULL,
    DienThoai NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100),
    MatKhau NVARCHAR(100)
);
ALTER TABLE KHACHHANG ALTER COLUMN MatKhau NVARCHAR(100);
ALTER TABLE KHACHHANG ALTER COLUMN Email NVARCHAR(100);
