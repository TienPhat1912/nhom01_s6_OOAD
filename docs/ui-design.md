# Thiết kế giao diện

UC05–UC08 · `LookupForms.cs` chứa các màn hình chuyên khoa, bác sĩ, thông tin công khai và khung giờ. `Shown` tải danh sách, `Tìm` lọc, `Chọn` kiểm tra lại bản ghi, `Xem giờ trống` đọc lại theo ngày. Grid chỉ đọc, trạng thái trống và lỗi hiển thị ở cuối cửa sổ.

UC02 · `ManHinhDangNhap` có ô tên đăng nhập, mật khẩu ẩn, nút Đăng nhập và nhãn lỗi. Enter hoặc Click gửi dữ liệu. `MainForm` hiển thị vai trò và tên, Đăng xuất hủy phiên rồi mở form đăng nhập mới. File nằm trong `src/ClinicBooking.WinForms/`.

T00 mở cửa sổ khởi động từ `src/ClinicBooking.WinForms/Program.cs`. Bản đồ màn hình theo UC nằm trong [UI_MAP](../rules/UI_MAP.md).
