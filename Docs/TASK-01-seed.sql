-- Chỉ chèn dữ liệu còn thiếu; không cập nhật/xóa dữ liệu hiện có.
USE dbQUANLYPHONG;
GO
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
BEGIN TRANSACTION;
INSERT dbo.tbTOANHA(KyHieu,TenToa,DiaChi,SoTang)
SELECT v.KyHieu,v.TenToa,v.DiaChi,v.SoTang FROM (VALUES
 (N'A',N'Tòa A',N'Khu giảng đường phía Đông',5),
 (N'B',N'Tòa B',N'Khu hội thảo trung tâm',4),
 (N'C',N'Tòa C',N'Khu thực hành phía Tây',3)
) v(KyHieu,TenToa,DiaChi,SoTang) WHERE NOT EXISTS (SELECT 1 FROM dbo.tbTOANHA x WHERE x.KyHieu=v.KyHieu);
INSERT dbo.tbLOAIPHONG(KyHieu,TenLoai,MoTa)
SELECT v.KyHieu,v.TenLoai,v.MoTa FROM (VALUES
 (N'LP01',N'Phòng học',N'Phòng học tiêu chuẩn'),(N'LP02',N'Phòng máy tính',N'Thực hành công nghệ thông tin'),
 (N'LP03',N'Phòng hội thảo',N'Hội thảo và sinh hoạt học thuật')
) v(KyHieu,TenLoai,MoTa) WHERE NOT EXISTS (SELECT 1 FROM dbo.tbLOAIPHONG x WHERE x.KyHieu=v.KyHieu);
INSERT dbo.tbTHIETBI(KyHieu,TenTB,MoTa)
SELECT v.KyHieu,v.TenTB,v.MoTa FROM (VALUES
 (N'TB01',N'Máy chiếu',N'Thiết bị trình chiếu'),(N'TB02',N'Máy tính',N'Máy tính để bàn'),
 (N'TB03',N'Điều hòa',N'Điều hòa không khí'),(N'TB04',N'Bảng tương tác',N'Bảng tương tác điện tử')
) v(KyHieu,TenTB,MoTa) WHERE NOT EXISTS (SELECT 1 FROM dbo.tbTHIETBI x WHERE x.KyHieu=v.KyHieu);
INSERT dbo.tbPHONG(KyHieu,TenPhong,MaToa,MaLoai,Tang,SucChua,TrangThai)
SELECT v.KyHieu,v.TenPhong,t.MaToa,l.MaLoai,v.Tang,v.SucChua,v.TrangThai FROM (VALUES
 (N'A101',N'Phòng A101',N'A',N'LP01',1,40,'HoatDong'),(N'A102',N'Phòng A102',N'A',N'LP01',1,50,'HoatDong'),
 (N'A201',N'Phòng A201',N'A',N'LP01',2,60,'HoatDong'),(N'A202',N'Phòng A202',N'A',N'LP02',2,35,'HoatDong'),
 (N'B101',N'Phòng B101',N'B',N'LP03',1,80,'HoatDong'),(N'B102',N'Phòng B102',N'B',N'LP03',1,30,'HoatDong'),
 (N'B201',N'Phòng B201',N'B',N'LP01',2,45,'HoatDong'),(N'C101',N'Phòng C101',N'C',N'LP02',1,30,'HoatDong'),
 (N'C102',N'Phòng C102',N'C',N'LP02',1,40,'HoatDong'),(N'C201',N'Phòng C201',N'C',N'LP01',2,50,'BaoTri')
) v(KyHieu,TenPhong,Toa,Loai,Tang,SucChua,TrangThai)
JOIN dbo.tbTOANHA t ON t.KyHieu=v.Toa JOIN dbo.tbLOAIPHONG l ON l.KyHieu=v.Loai
WHERE NOT EXISTS (SELECT 1 FROM dbo.tbPHONG x WHERE x.KyHieu=v.KyHieu);
INSERT dbo.tbPHONG_THIETBI(MaPhong,MaTB,SoLuong)
SELECT p.MaPhong,t.MaTB,v.SoLuong FROM (VALUES
 (N'A101',N'TB01',1),(N'A101',N'TB03',2),(N'A202',N'TB02',35),
 (N'B101',N'TB01',1),(N'B101',N'TB04',1),(N'C101',N'TB02',30)
) v(Phong,ThietBi,SoLuong) JOIN dbo.tbPHONG p ON p.KyHieu=v.Phong JOIN dbo.tbTHIETBI t ON t.KyHieu=v.ThietBi
WHERE NOT EXISTS (SELECT 1 FROM dbo.tbPHONG_THIETBI x WHERE x.MaPhong=p.MaPhong AND x.MaTB=t.MaTB);
IF NOT EXISTS (SELECT 1 FROM dbo.tbCAIDAT WHERE MaCaiDat=1)
 INSERT dbo.tbCAIDAT VALUES (1,30,2,'07:00','21:00',1);
-- Mật khẩu dùng chung chỉ dành cho dữ liệu demo: SpaceBookDemo123!
-- Hash BCrypt được tạo và xác minh bằng BCrypt.Net-Next; không dùng trên môi trường thật.
INSERT dbo.tbNGUOIDUNG(TenND,Email,MatKhauHash,VaiTro,MaDinhDanh)
SELECT v.TenND,v.Email,'$2a$11$lfBeiYQ82z54VjUi8nvwn.Dk9D5nRXZSQYQvoOo4dcrxBMQwhWAge',v.VaiTro,v.MaDinhDanh
FROM (VALUES
 (N'Quản trị demo',N'admin@demo.local','Admin',N'ADMIN01'),
 (N'Quản lý demo',N'manager@demo.local','Manager',N'MANAGER01'),
 (N'Giảng viên demo',N'gv@demo.local','GV',N'GV01'),
 (N'Sinh viên demo',N'sv@demo.local','SV',N'SV01')
) v(TenND,Email,VaiTro,MaDinhDanh)
WHERE NOT EXISTS (SELECT 1 FROM dbo.tbNGUOIDUNG n WHERE n.Email=v.Email);

-- Tài khoản Admin bổ sung cho môi trường demo.
IF NOT EXISTS (SELECT 1 FROM dbo.tbNGUOIDUNG WHERE Email=N'admin2@spacebook.local')
BEGIN
    INSERT dbo.tbNGUOIDUNG(TenND,Email,MatKhauHash,VaiTro,MaDinhDanh)
    VALUES (N'Quản trị viên 2',N'admin2@spacebook.local',
            '$2a$11$gnpLqPbp/26z/71TVziuCexqngsedLzCnTdyhoor.u.nwzJ6bMt5S',
            'Admin',N'ADMIN02');
END;

-- Mã mục đích là nhãn duy nhất của dữ liệu mẫu để seed chạy lại không nhân đôi.
INSERT dbo.tbLICHDAT(MaPhong,MaND,ThoiGianBatDau,ThoiGianKetThuc,SoNguoi,MucDich,TrangThai)
SELECT p.MaPhong,n.MaND,v.BatDau,v.KetThuc,v.SoNguoi,v.MucDich,v.TrangThai
FROM (VALUES
 (N'A101',N'sv@demo.local',CONVERT(datetime2(0),'2030-10-25T08:00:00'),CONVERT(datetime2(0),'2030-10-25T10:00:00'),20,N'Demo: học nhóm','ChoDuyet'),
 (N'B101',N'gv@demo.local',CONVERT(datetime2(0),'2030-10-26T08:00:00'),CONVERT(datetime2(0),'2030-10-26T10:00:00'),30,N'Demo: hội thảo','DaDuyet')
) v(Phong,Email,BatDau,KetThuc,SoNguoi,MucDich,TrangThai)
JOIN dbo.tbPHONG p ON p.KyHieu=v.Phong JOIN dbo.tbNGUOIDUNG n ON n.Email=v.Email
WHERE NOT EXISTS (SELECT 1 FROM dbo.tbLICHDAT l WHERE l.MaPhong=p.MaPhong AND l.MaND=n.MaND AND l.ThoiGianBatDau=v.BatDau AND l.MucDich=v.MucDich);
COMMIT TRANSACTION;
GO
