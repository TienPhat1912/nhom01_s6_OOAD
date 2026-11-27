# Đối chiếu use case với thiết kế và kiểm thử

Mỗi dòng trỏ đến đặc tả chương 3 và Sequence Diagram cùng mã tại §4.2 trong [báo cáo](references/S6_Nhom01_Lan04.docx). Cột Boundary và Control ghi tên lifeline phân tích. [UI_MAP.md](UI_MAP.md) mô tả event và cách bố trí màn hình. Xác định tên hàm nghiệp vụ từ ảnh gốc ở §4.2. Cột lớp ghi lớp dữ liệu trọng tâm của chương 5, gồm các lớp hiện thực lifeline phân tích tổng hợp. Đọc cả phần “tiếp theo” nếu một sequence có nhiều ảnh.

| UC | Bảng đặc tả | Boundary → Control trong sequence | Lớp dữ liệu trọng tâm | Task · Kịch bản |
| --- | --- | --- | --- | --- |
| UC01 Đăng ký | 3.3 | ManHinhDangKy → DieuKhienDangKy | TaiKhoan, BenhNhan | T07 · A02 |
| UC02 Đăng nhập | 3.4 | ManHinhDangNhap → DieuKhienDangNhap | TaiKhoan, VaiTro | T02 · A01 |
| UC03 Cập nhật thông tin cá nhân | 3.5 | ManHinhHoSoCaNhan → DieuKhienHoSo | TaiKhoan, BenhNhan khi liên quan | T07 · A02 |
| UC04 Đổi mật khẩu | 3.6 | ManHinhDoiMatKhau → DieuKhienMatKhau | TaiKhoan | T07 · A02 |
| UC05 Tra cứu chuyên khoa | 3.7 | ManHinhChuyenKhoa → DieuKhienChuyenKhoa | ChuyenKhoa | T03 · A03 |
| UC06 Tra cứu bác sĩ | 3.8 | ManHinhTraCuuBacSi → DieuKhienTraCuuBacSi | BacSi, ChuyenKhoa | T03 · A03 |
| UC07 Xem thông tin bác sĩ | 3.9 | ManHinhThongTinBacSi → DieuKhienTraCuuBacSi | BacSi, ChuyenKhoa | T03 · A03 |
| UC08 Xem khung giờ trống | 3.10 | ManHinhKhungGio → DieuKhienKhungGio | CaTheoNgay, KhungGio, LichHen | T03 · A03 |
| UC09 Xem lịch làm việc | 3.11 | ManHinhLichLamViec → DieuKhienLichLamViec | TaiKhoan, QuyTacLich, MauLapTuan, CaTheoNgay, KhungGio | T04 · A04 |
| UC10 Tạo lịch làm việc | 3.12 | ManHinhLichLamViec → DieuKhienLichLamViec | BacSi, QuyTacLich, MauLapTuan, CaTheoNgay, KhungGio | T04 · A05 |
| UC11 Điều chỉnh lịch làm việc | 3.13 | ManHinhLichLamViec → DieuKhienLichLamViec | QuyTacLich, MauLapTuan, CaTheoNgay, KhungGio, LichHen | T04 · A06, A08 |
| UC12 Đóng khung giờ | 3.14 | ManHinhLichLamViec → DieuKhienLichLamViec | CaTheoNgay, KhungGio, LichHen | T04 · A07, A08 |
| UC13 Đặt lịch khám | 3.15 | ManHinhDatLich → DieuKhienDatLich | BenhNhan, LichHen, SuKienLichHen, LichNhac, ThongBao | T05 · A09, A10 |
| UC14 Kiểm tra điều kiện đặt | 3.16 | DieuKhienGoi → DieuKhienDieuKienDat | BacSi, ChuyenKhoa, CaTheoNgay, KhungGio, LichHen | T05 · A09, A10, A12 |
| UC15 Xem lịch hẹn | 3.17 | ManHinhLichHen → DieuKhienLichHen | TaiKhoan, LichHen | T06 · A11 |
| UC16 Tra cứu lịch hẹn | 3.18 | ManHinhTraCuuLichHen → DieuKhienLichHen | LichHen, BenhNhan | T06 · A11 |
| UC17 Đổi lịch hẹn | 3.19 | ManHinhLichHen → DieuKhienLichHen | LichHen, SuKienLichHen, LichNhac, ThongBao | T06 · A12 |
| UC18 Hủy lịch hẹn | 3.20 | ManHinhLichHen → DieuKhienLichHen | LichHen, SuKienLichHen, LichNhac, ThongBao | T06 · A12 |
| UC19 Tiếp nhận bệnh nhân | 3.21 | ManHinhTiepNhan → DieuKhienTiepNhan | LichHen, SuKienLichHen | T10 · A13 |
| UC20 Ghi nhận bệnh nhân không đến | 3.22 | ManHinhTiepNhan → DieuKhienTiepNhan | LichHen, SuKienLichHen | T10 · A13 |
| UC21 Xem thông báo | 3.23 | ManHinhThongBao → DieuKhienThongBao | ThongBao, SuKienLichHen, LichHen, LichNhac | T11 · A14 |
| UC22 Cấp tài khoản | 3.24 | ManHinhTaiKhoan → DieuKhienTaiKhoan | TaiKhoan, VaiTro, BacSi, NhatKyThaoTac | T09 · A16 |
| UC23 Cập nhật tài khoản | 3.25 | ManHinhTaiKhoan → DieuKhienTaiKhoan | TaiKhoan, NhatKyThaoTac | T09 · A16 |
| UC24 Phân quyền tài khoản | 3.26 | ManHinhTaiKhoan → DieuKhienTaiKhoan | TaiKhoan, VaiTro, BacSi, NhatKyThaoTac | T09 · A16 |
| UC25 Thêm bác sĩ | 3.27 | ManHinhBacSi → DieuKhienBacSi | BacSi, ChuyenKhoa, NhatKyThaoTac | T08 · A15 |
| UC26 Cập nhật bác sĩ | 3.28 | ManHinhBacSi → DieuKhienBacSi | BacSi, ChuyenKhoa, LichHen, NhatKyThaoTac | T08 · A15 |
| UC27 Thêm chuyên khoa | 3.29 | ManHinhChuyenKhoa → DieuKhienChuyenKhoa | ChuyenKhoa, NhatKyThaoTac | T08 · A15 |
| UC28 Cập nhật chuyên khoa | 3.30 | ManHinhChuyenKhoa → DieuKhienChuyenKhoa | ChuyenKhoa, BacSi, LichHen, NhatKyThaoTac | T08 · A15 |

`HoSoBenhNhan` ở UC01 là thành phần biểu diễn hồ sơ, dùng `BenhNhan` và liên kết tài khoản. `PhienDangNhap` ở UC02 là kiểu trạng thái xác thực khi chạy chương trình. Giữ nguyên tên hai thành phần theo sơ đồ. `DieuKhienGoi` ở UC14 là Control của UC13 hoặc UC17. `LichLamViec` là thành phần cùng tên sử dụng cụm lớp và bảng lịch làm việc ở [ARCHITECTURE.md](ARCHITECTURE.md). Entity bổ sung trong một dòng thể hiện tác động phải lưu theo chương 6.

## Bảng bằng chứng code sau triển khai

Tạo `docs/design-to-code.md` với bảng lớp và bảng luồng theo [DESIGN_CONFORMANCE.md](DESIGN_CONFORMANCE.md). Danh mục lớp gốc ở [CLASS_MAP.md](CLASS_MAP.md). Số phần ảnh sequence và mã nhánh đặc tả ở [SEQUENCE_COVERAGE.md](SEQUENCE_COVERAGE.md). Với mỗi UC, ghi từng thông điệp nghiệp vụ với tên phương thức đúng theo ảnh, nhánh và kết quả liên quan cùng đường dẫn code thật và tên test. Bảng 28 dòng ở trên dùng để định vị tài liệu, task và nhóm kiểm thử.
