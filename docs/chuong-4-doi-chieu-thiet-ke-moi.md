# Đối chiếu thông điệp Entity giữa Chương 4 và Chương 5

Thiết kế lớp ánh xạ các lifeline Entity và thông điệp trong UC01–UC28. Đối chiếu 42 phần hình từ Hình 11 đến Hình 52 xác định tám tên lifeline Entity. Bảng dưới đối chiếu 91 lượt gọi với 86 phương thức của tám lớp tương ứng. Phương thức dùng ở nhiều UC được khai báo một lần trên lớp nhận. [Báo cáo nguồn](../rules/references/S6_Nhom01_Lan04.docx) · [Bảng thông điệp Chương 4](design-flows.md) · [Đặc tả lớp và chữ ký](chuong-5-thiet-ke-moi.md#53-đặc-tả-các-lớp-từ-biểu-đồ-tuần-tự)

| Use case | Hình | Thông điệp → phương thức trên lớp nhận |
| --- | --- | --- |
| UC01 · Đăng ký tài khoản | 11 | `2.1.2` → `TaiKhoan.kiemTraTonTai()` · `2.1.3` → `TaiKhoan.taoTaiKhoan()` · `2.1.4` → `BenhNhan.taoHoSoBenhNhan()` |
| UC02 · Đăng nhập | 12 | `2.1.1` → `TaiKhoan.xacThucVaKiemTraTrangThai()` · `2.1.2` → `PhienDangNhap.thietLapPhien()` |
| UC03 · Cập nhật thông tin cá nhân | 13 | `1.1.1` → `TaiKhoan.layHoSoCaNhan()` · `3.1.2` → `TaiKhoan.capNhatThongTinCaNhan()` |
| UC04 · Đổi mật khẩu | 14 | `2.1.1` → `TaiKhoan.kiemTraMatKhauHienTai()` · `2.1.3` → `TaiKhoan.doiThongTinXacThucAnToan()` |
| UC05 · Tra cứu chuyên khoa | 15 | `1.1.1` → `ChuyenKhoa.layChuyenKhoaHoatDong()` · `2.1.1` → `ChuyenKhoa.timChuyenKhoaHoatDong()` · `3.1.1` → `ChuyenKhoa.kiemTraTrangThaiHienTai()` |
| UC06 · Tra cứu bác sĩ | 16 | `1.1.1` → `ChuyenKhoa.layChuyenKhoaHoatDong()` · `1.1.2` → `BacSi.layBacSiHoatDong()` · `2.1.1` → `BacSi.timBacSiTheoChuyenKhoa()` · `3.1.1` → `BacSi.layTrangThaiHienTai()` · `3.1.2` → `ChuyenKhoa.kiemTraHoatDong()` |
| UC07 · Xem thông tin bác sĩ | 17 | `1.1.1` → `BacSi.layThongTinCongKhai()` · `1.1.2` → `ChuyenKhoa.layThongTinChuyenKhoa()` |
| UC08 · Xem khung giờ trống | 18 | `1.1.1` → `LichLamViec.layCaVaTrangThaiTheoNgay()` · `1.1.2` → `LichHen.layLichHenConHieuLuc()` |
| UC09 · Xem lịch làm việc | 19 | `1.1.1` → `TaiKhoan.xacDinhPhamViTheoVaiTro()` · `1.1.2` → `LichLamViec.layQuyTacVaCaTheoNgay()` |
| UC10 · Tạo lịch làm việc | 20, 21 | `5.1.1` → `LichLamViec.timKetQuaYeuCau()` · `5.1.2` → `LichLamViec.lapPhuongAnTheoQuyUoc()` · `5.1.4` → `BacSi.kiemTraBacSiVaChuyenKhoaHoatDong()` · `5.1.5` → `LichLamViec.kiemTraToanBoPhuongAn()` · `7.1.1` → `LichLamViec.taoToanBoNeuConHopLe()` |
| UC11 · Điều chỉnh lịch làm việc | 22, 23 | `1.1.1` → `LichLamViec.layQuyTacVaCaTheoNgay()` · `1.1.2` → `LichHen.layLichHenLienQuan()` · `2.1.1` → `LichLamViec.lapPhuongAnDinhKy()` · `2.1.2` → `LichLamViec.lapPhuongAnMotNgay()` · `2.1.3` → `LichLamViec.lapPhuongAnGiaHan()` · `2.1.4` → `LichLamViec.lapPhuongAnMoLai()` · `2.1.5` → `LichLamViec.kiemTraPhamViTrangThaiVaChongLan()` · `2.1.6` → `LichHen.xacDinhLichBiAnhHuong()` · `4.1.1` → `LichLamViec.apDungToanBoNeuConHopLe()` |
| UC12 · Đóng khung giờ | 24, 25 | `1.1.1` → `LichLamViec.layCaKhungGioVaTrangThai()` · `2.1.1` → `LichLamViec.kiemTraPhamViThoiDiemVaTrangThai()` · `2.1.2` → `LichHen.layLichDangChiemTrongPhamVi()` · `4.1.1` → `LichLamViec.dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng()` |
| UC13 · Đặt lịch khám | 26, 27 | `6.1.1` → `LichHen.timKetQuaYeuCauDat()` · `6.1.2` → `LichHen.datLichVaChiemChoNeuConHopLe()` · `6.1.3` → `ThongBao.taoXacNhanVaLapNhacTheoBR10()` |
| UC14 · Kiểm tra điều kiện đặt | 28 | `1.1` → `BacSi.kiemTraHoatDongBacSiVaKhoa()` · `1.2` → `LichLamViec.kiemTraCaTheoNgayVaTrangThaiKhungGio()` · `1.3` → `LichHen.kiemTraLichDangChiemKhungGio()` · `1.4` → `LichHen.kiemTraGiaoNhau()` |
| UC15 · Xem lịch hẹn | 29 | `1.1.1` → `TaiKhoan.xacDinhPhamViTheoVaiTro()` · `1.1.2` → `LichHen.timLichTheoPhamViVaTieuChi()` · `2.1.2` → `LichHen.layChiTietVaTrangThaiHienTai()` |
| UC16 · Tra cứu lịch hẹn | 30 | `1.1.1` → `LichHen.timLichTrongPhamViCongViec()` · `2.1.1` → `LichHen.layChiTietVaTrangThaiHienTai()` |
| UC17 · Đổi lịch hẹn | 31, 32 | `1.1.1` → `LichHen.layLichDeKiemTraQuyen()` · `4.1.1` → `LichHen.doiLichChuyenChoVaGhiLichSuNeuHopLe()` · `4.1.2` → `ThongBao.taoThongBaoDoiVaCapNhatNhac()` |
| UC18 · Hủy lịch hẹn | 33, 34 | `1.1.1` → `LichHen.layLichDeKiemTraQuyen()` · `4.1.1` → `LichHen.huyNeuDuQuyenVaBR06()` · `4.1.2` → `ThongBao.taoThongBaoHuyVaBoNhacChuaGui()` |
| UC19 · Tiếp nhận bệnh nhân | 35, 36 | `1.1.1` → `LichHen.layLichVaTrangThaiHienTai()` · `2.1.2` → `LichHen.tiepNhanNeuVanDuDieuKien()` |
| UC20 · Ghi nhận bệnh nhân không đến | 37 | `1.1.1` → `LichHen.layTrangThaiVaGioKetThuc()` · `2.1.2` → `LichHen.ghiKhongDenNeuVanDuDieuKien()` |
| UC21 · Xem thông báo | 38, 39 | `1.1.2` → `ThongBao.layThongBaoTheoChuSoHuuVaThoiGian()` · `2.1.1` → `ThongBao.layThongTinChuSoHuu()` · `2.1.3` → `ThongBao.layNoiDungVaThoiDiemTao()` |
| UC22 · Cấp tài khoản | 40, 41 | `2.1.2` → `TaiKhoan.kiemTraDangNhapDuyNhat()` · `2.1.3` → `BacSi.kiemTraHoSoBacSiVaLienKetTaiKhoan()` · `4.1.1` → `TaiKhoan.capTaiKhoanVaGanVaiTro()` |
| UC23 · Cập nhật tài khoản | 42, 43 | `1.1.1` → `TaiKhoan.layThongTinQuanLyTaiKhoan()` · `2.1.1` → `TaiKhoan.kiemTraTrungPhamViVaQuanTriCuoiCung()` · `4.1.1` → `TaiKhoan.capNhatNeuDuLieuVanHienHanh()` |
| UC24 · Phân quyền tài khoản | 44, 45 | `1.1.1` → `TaiKhoan.layTaiKhoanVaVaiTro()` · `2.1.2` → `TaiKhoan.kiemTraQuanTriCuoiCungVaVaiTro()` · `2.1.3` → `BacSi.kiemTraHoSoBacSiTuongUng()` · `4.1.1` → `TaiKhoan.ganVaiTroVaGhiLichSu()` |
| UC25 · Thêm bác sĩ | 46, 47 | `2.1.2` → `BacSi.kiemTraMaBacSiDuyNhat()` · `2.1.3` → `ChuyenKhoa.kiemTraChuyenKhoaHoatDong()` · `4.1.1` → `BacSi.taoHoSoBacSi()` |
| UC26 · Cập nhật bác sĩ | 48, 49 | `1.1.1` → `BacSi.layThongTinHoSoHienTai()` · `2.1.1` → `BacSi.kiemTraThongTinVaChuyenKhoa()` · `2.1.2` → `BacSi.xacDinhQuyTacVaCaTheoNgayLienQuan()` · `2.1.3` → `LichHen.xacDinhLichBiAnhHuongBoiBacSi()` · `4.1.1` → `BacSi.capNhatVaNgungSinhCaNeuNgungHoatDong()` |
| UC27 · Thêm chuyên khoa | 50 | `2.1.2` → `ChuyenKhoa.kiemTraMaChuyenKhoaDuyNhat()` · `4.1.1` → `ChuyenKhoa.taoChuyenKhoa()` |
| UC28 · Cập nhật chuyên khoa | 51, 52 | `1.1.1` → `ChuyenKhoa.layThongTinHienTai()` · `2.1.2` → `ChuyenKhoa.xacDinhQuyTacVaCaTheoNgayTheoKhoa()` · `2.1.3` → `ChuyenKhoa.xacDinhBacSiLienQuan()` · `2.1.4` → `LichHen.xacDinhLichBiAnhHuongBoiChuyenKhoa()` · `4.1.1` → `ChuyenKhoa.capNhatVaNgungSinhCaNeuNgungHoatDong()` |

## Phạm vi chỉnh sửa Chương 4

Để đồng bộ tên lớp `BenhNhan`, cần cập nhật nhãn lifeline ở một sơ đồ (Hình 11). Bảng trên ghi tên trong bản thiết kế mới. Các bước và tên thông điệp vẫn đối chiếu được với báo cáo nguồn.

- Hình 11 dùng tên mới `BenhNhan.taoHoSoBenhNhan()` tại bước 2.1.4. Kết quả thành công chứa mã hồ sơ đã liên kết với mã tài khoản từ bước 2.1.3.
- Hình 12 tiếp tục dùng `PhienDangNhap.thietLapPhien()` tại bước 2.1.2. Kết quả thành công chứa phiên và phạm vi truy cập.
- Hình 28 giữ `LichHen.kiemTraGiaoNhau(benhNhan, khungGio, maLichLoaiTru)`. Phương thức trả có hoặc không có giao giờ, với mã loại trừ được truyền khi đổi lịch.

Năm lớp bổ sung đi vào phần thiết kế chi tiết. `LichLamViec` sử dụng `QuyTacLich`, `CaTheoNgay` và `KhungGio` khi lập và cập nhật lịch. `LichHen` sử dụng `SuKienLichHen` để ghi lịch sử. `ThongBao` sử dụng `LichNhac` để lập, cập nhật và ngừng lần nhắc. Các lời gọi nội bộ này nằm bên trong thao tác đã được mô tả ở cấp Chương 4.
