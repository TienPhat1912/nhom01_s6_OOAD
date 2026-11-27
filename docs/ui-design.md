# Thiết kế giao diện

## Ảnh chạy bản Release trên Windows

| Use case | Màn hình |
| --- | --- |
| UC01 | [Đăng ký bệnh nhân](screens/T07-ManHinhDangKy-register.png) |
| UC02 | [Đăng nhập](screens/M1-ManHinhDangNhap-submit.png) |
| UC03 | [Hồ sơ cá nhân](screens/T07-ManHinhHoSoCaNhan-save.png) |
| UC04 | [Đổi mật khẩu](screens/T07-ManHinhDoiMatKhau-save.png) |
| UC05 | [Chọn chuyên khoa](screens/M1-ManHinhChuyenKhoa-select.png) |
| UC06 | [Tra cứu bác sĩ](screens/M1-ManHinhTraCuuBacSi-details.png) |
| UC07 | [Thông tin bác sĩ](screens/M1-ManHinhThongTinBacSi-slots.png) |
| UC08 | [Chọn khung giờ](screens/M1-ManHinhKhungGio-chooseSlot.png) |
| UC09–12 | [Quy tắc, ca làm việc và khung giờ](screens/M1-ManHinhLichLamViec-preview.png) |
| UC10–12 | [Xác nhận phương án quản trị](screens/M1-ScheduleConfirmation-confirm.png) |
| UC13–14 | [Tự đặt lịch](screens/T11-ManHinhDatLich-book.png) |
| UC13–14 | [Đặt hộ theo hồ sơ đã đối chiếu](screens/M1-ManHinhDatLich-book.png) |
| UC15 | [Lịch của bệnh nhân](screens/Peer-ManHinhLichHen-refresh.png) |
| UC16–18 | [Tra cứu, đổi và hủy lịch](screens/M1-ManHinhTraCuuLichHen-move.png) |
| UC19–20 | [Đối chiếu khi tiếp nhận, ghi Không đến](screens/T10-ManHinhTiepNhan-apply.png) |
| UC21 | [Thông báo và lịch liên quan](screens/T11-ManHinhThongBao-related.png) |
| UC22–24 | [Cấp, cập nhật và phân quyền](screens/T09-ManHinhTaiKhoan-grant.png) |
| UC25–26 | [Thêm và sửa bác sĩ](screens/T08-ManHinhBacSi-save.png) |
| UC27–28 | [Thêm và sửa chuyên khoa](screens/T08-ManHinhChuyenKhoa-save.png) |

UC14 được gọi ở bước xác nhận đặt hoặc đổi lịch. Lỗi điều kiện đặt hiển thị trên màn hình gọi. Kiểm tra bảo vệ trạng thái chạy lại trong giao dịch khi lưu.

UC21 dùng danh sách theo thời điểm, nút đọc nội dung gốc và nút xem trạng thái lịch liên quan.

T10 chọn lịch trong màn hình tra cứu nhân viên, mở tiếp nhận hoặc Không đến, đối chiếu mã hồ sơ, tên và giờ khám trước khi xác nhận.

T09 mở từ menu quản trị. Mã tài khoản dùng để tải bản hiện hành. Ba nút cấp, cập nhật và phân quyền hiển thị bản xác nhận riêng.

T08 có hai màn hình quản trị. Nhập mã để thêm hoặc tải bản ghi hiện hành. Sửa thông tin rồi xem lại và xác nhận trước khi lưu.

UC01/03/04 · `PersonalForms.cs` và `EntryForm.cs`. Đăng ký từ màn hình đăng nhập. Hồ sơ cá nhân có tải lại/bỏ thay đổi và lưu. Form đổi mật khẩu dùng hai ô ẩn và xóa giá trị sau khi thành công.

UC15–18 · `ManHinhLichHen.cs` chứa danh sách theo khoảng ngày/trạng thái, xem chi tiết, chọn giờ mới, lý do và hộp xác nhận. `ManHinhTraCuuLichHen` dành cho nhân viên, tra mã/tên/điện thoại và chọn dòng trước khi xử lý.

UC13/14 · `ManHinhDatLich.cs` gắn hồ sơ đăng nhập hoặc cho nhân viên tra cứu rồi chọn hồ sơ. Chọn giờ khám mở UC05–08. Form hiển thị tên bệnh nhân, bác sĩ, ngày và giờ. Nút Xác nhận chỉ lưu lựa chọn đã xem.

UC09–UC12 · `ManHinhLichLamViec.cs` hiển thị quy tắc và lưới ca/khung. Vai trò bác sĩ được đọc. Quản trị viên chọn hình thức, ngày/ca/thứ, phạm vi và lý do, xem phương án, sau đó xác nhận hoặc quay lại.

UC05–UC08 · `LookupForms.cs` chứa các màn hình chuyên khoa, bác sĩ, thông tin công khai và khung giờ. `Shown` tải danh sách, `Tìm` lọc, `Chọn` kiểm tra lại bản ghi, `Xem giờ trống` đọc lại theo ngày. Grid chỉ đọc, trạng thái trống và lỗi hiển thị ở cuối cửa sổ.

UC02 · `ManHinhDangNhap` có ô tên đăng nhập, mật khẩu ẩn, nút Đăng nhập và nhãn lỗi. Enter hoặc Click gửi dữ liệu. `MainForm` hiển thị vai trò và tên, Đăng xuất hủy phiên rồi mở form đăng nhập mới. File nằm trong `src/ClinicBooking.WinForms/`.

T00 mở cửa sổ khởi động từ `src/ClinicBooking.WinForms/Program.cs`. Bản đồ màn hình theo UC nằm trong [UI_MAP](../rules/UI_MAP.md).
