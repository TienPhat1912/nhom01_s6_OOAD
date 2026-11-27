# Tiến độ triển khai

Cập nhật file này cùng mỗi task. Các dòng khởi tạo chờ kiểm tra repo ở T00.

| Task | Trạng thái | Bằng chứng và ghi chú |
| --- | --- | --- |
| T00 | Done | Windows x64, SDK 9.0.102. Restore, build 6 project (0 lỗi/cảnh báo), xUnit 1/1 đạt. EXE WinForms khởi động có main window handle. Compose `clinicbooking-ooad` healthy tại 127.0.0.1:14331, init.sql đã chạy. |
| T01 | Done | 14 entity, migration 001, login runtime, seed tương đối và fixture. Build đạt, kiểm thử 5/5 trên database test mới, migrate/seed lặp thành công. [Vị trí code](../docs/design-to-code.md). |
| T02 | Done | Build 0 lỗi/cảnh báo, SQL/xUnit 6/6, UI Automation trên Windows đạt đăng nhập và đăng xuất cho admin, benhnhan1, nhanvien, bacsi1. |
| T03 | Done | Build đạt, SQL/xUnit 8/8, UI Windows đi từ UC05 đến UC08. Đã thử dữ liệu ngừng hoạt động ngay sau khi tải và bác sĩ thiếu giới thiệu. |
| T04 | Done | Build, SQL/xUnit 10/10. Windows tạo 2 ca, đọc lại 24 khung, đóng/mở một khung, từ chối đóng khi có lịch và đóng thành công sau khi xử lý lịch. |
| T05 | Done | SQL/xUnit 11/11, Windows tự đặt và đặt hộ thành công. Kiểm thử hai phiên tranh một khung, replay và giao nhau giữa hai bác sĩ. |
| T06 | Done | Build 0 cảnh báo, SQL/xUnit 13/13. Windows thật chạy UC15/16/17/18, đọc lại lịch Đã hủy rồi quản trị viên đóng lại khung thành công. |
| T07 | Done | Build, SQL/xUnit 14/14. Windows đăng ký, thử trùng, sửa hồ sơ, thử mật khẩu cũ sai, đổi thành công và đăng nhập lại. |
| T08 | Done | UC25–28. Build, SQL 15/15 và Windows T08 đạt. |
| T09 | Done | UC22–24, 16/16 SQL, Windows T09 đạt. Đã sửa kiểm tra phương án lịch để bỏ qua thay đổi quy tắc ngoài khoảng liên quan. |
| T10 | Done | UC19/20, 17/17 SQL, Windows T10 đạt. |
| T11 | Done | 18/18 SQL, Windows UC21 đạt. Hai worker khôi phục thông báo và chống lặp. |
| T12 | Done | M1 và M2 chạy trên Windows x64 từ bản publish. 21/21 test, 14 lớp, 76 thuộc tính, 37 phương thức chương 5, 42 phần ảnh. 20 phiên × 5.012 lịch đạt ngưỡng. Down/up, backup/restore và CHECKDB đạt. [Bằng chứng](../docs/release-verification.md). |

## Nhật ký phiên

- Đã tách `HoSoBenhNhan` và `PhienDangNhap` thành hai file riêng trong Domain. Cùng với `LichLamViec`, cả ba entity bổ sung từ Chương 4 đều tra được theo tên file. Build 0 cảnh báo, 0 lỗi, đối chiếu 213 phương thức có nơi dùng, SQL 21/21 đạt. Kịch bản WinForms T07 đạt đăng ký, thử trùng, cập nhật hồ sơ, đổi mật khẩu và đăng nhập lại. [Bảng đối chiếu cho Chương 5](../docs/design-to-code.md).

- Đã gom 14 lớp dữ liệu Chương 5 và lớp tổng hợp `LichLamViec` vào các file cùng tên. Đối chiếu sau khi gom đạt 76 thuộc tính, 37 phương thức Chương 5 và 213 phương thức có nơi dùng trong ứng dụng. Build 0 cảnh báo, 0 lỗi. xUnit đạt 21/21 với SQL Server Compose. [Vị trí khai báo và nơi gọi](../docs/design-to-code.md).

- Task đang làm và phạm vi.
- UC/BR, tên chính xác của lớp/phương thức và message/nhánh trong ảnh đã có vị trí code và test ở `docs/design-to-code.md`. Ghi phần còn thiếu hoặc đang chờ nhóm xác nhận.
- File và entry point đã thay đổi.
- Lệnh build/test, OS, kết quả, ảnh chụp hoặc tệp log liên quan.
- Trạng thái M1/M2 và phần cần chạy trên Windows.
- Điểm chặn nếu có, gồm liên kết đến file `.md` đề nghị sửa biểu đồ, phần code đang chờ và task độc lập tiếp theo.

Trạng thái dùng `Todo`, `In progress`, `Needs Windows`, `Blocked` hoặc `Done`. Ghi rõ kiểm tra kỹ thuật nào đã đạt để task phụ thuộc có thể tiếp tục khi chỉ còn kiểm tra UI Windows.
