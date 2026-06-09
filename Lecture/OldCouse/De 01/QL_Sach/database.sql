CREATE DATABASE QLSach
USE QLSach;
CREATE TABLE Sach (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TenSach NVARCHAR(200) NOT NULL,
    GiaBan DECIMAL(18, 2) NOT NULL,
    MoTa NVARCHAR(MAX),
    NhaXuatBan NVARCHAR(200),
    Hinh NVARCHAR(255),
    TheLoaiId INT FOREIGN KEY REFERENCES TheLoai(Id)
);
CREATE TABLE TheLoai (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Ten NVARCHAR(100) NOT NULL
);
INSERT INTO Sach (TenSach, GiaBan, MoTa, NhaXuatBan, Hinh, TheLoaiId)
VALUES 
    (N'Vũ trụ quanh ta', 95000, N'Sách khoa học về không gian và thời gian.', N'NXB Trẻ', 'vu-tru.jpg', 1),
    (N'Tôi thấy hoa vàng trên cỏ xanh', 87000, N'Tiểu thuyết nổi tiếng của Nguyễn Nhật Ánh.', N'NXB Trẻ', 'hoa-vang.jpg', 2),
    (N'Chiến tranh thế giới thứ hai', 120000, N'Tổng hợp sự kiện lịch sử Thế chiến II.', N'NXB Chính Trị', 'chien-tranh.jpg', 3);
INSERT INTO TheLoai (Ten)
VALUES 
    (N'Khoa học'),
    (N'Tiểu thuyết'),
    (N'Lịch sử');
	SELECT * FROM TheLoai;
SELECT * FROM Sach;
