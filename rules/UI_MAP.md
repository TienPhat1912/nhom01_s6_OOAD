# Thiết kế màn hình Windows Forms

Mỗi dòng mô tả control và event phục vụ một nhóm thao tác theo yêu cầu của đề chấm. Các tên màn hình và control dưới đây dùng để gợi ý bố trí. Tên thực thể và hàm nghiệp vụ dùng nguyên văn theo sơ đồ như quy định trong [DESIGN_CONFORMANCE.md](DESIGN_CONFORMANCE.md). Màn hình có thể dùng Form hoặc UserControl trong `MainForm`. Ghi tên thật, ảnh chụp và trạng thái tương ứng khi đưa vào tài liệu giao diện của repo.

| UC | Màn hình và control | Event → Control nghiệp vụ |
| --- | --- | --- |
| UC01 | `RegisterForm` với tên đăng nhập, mật khẩu/xác nhận, họ tên, liên hệ, ngày sinh tùy theo đặc tả, `btnRegister`, `ErrorProvider`. | `Click` / Enter gửi đăng ký theo UC01. Thành công quay về đăng nhập. |
| UC02 | `LoginForm` với tên đăng nhập, mật khẩu che ký tự, `btnLogin`, `lnkRegister`. `MainForm` hiển thị vai trò và đăng xuất. | `btnLogin.Click` / Enter xác thực theo UC02. Khi đăng xuất, xóa phiên và đóng màn hình chứa dữ liệu của người dùng cũ. |
| UC03 | `ProfileForm` với thông tin được phép chỉnh, ô quyền/định danh chỉ đọc khi phù hợp, `btnSave`. | `Shown` tải hồ sơ hiện tại. `Click` lưu thay đổi theo UC03. |
| UC04 | `ChangePasswordForm` với mật khẩu hiện tại, mới, xác nhận, `btnChange`. | `Click` đổi mật khẩu theo UC04. Xóa dữ liệu mật khẩu trong control khi đóng. |
| UC05 | `SpecialtyLookupView` với từ khóa, `dgvSpecialties`, `btnSearch`, `btnSelect`. | `Shown` hoặc tìm tải chuyên khoa đang hoạt động. Chọn để chuyển mã sang tra cứu bác sĩ. |
| UC06–07 | `DoctorLookupView` với bộ lọc chuyên khoa, từ khóa, `dgvDoctors`, `btnDetails`; `DoctorDetailsForm` với thông tin công khai và `btnViewSlots`. | Tìm bác sĩ và mở chi tiết theo UC06–UC07. Giữ mã bác sĩ khi chọn khung giờ. |
| UC08 | `SlotPickerView` với bác sĩ, `dtpVisitDate`, ca, `dgvAvailableSlots`, `btnRefresh`, `btnContinue`. | Đổi ngày/bác sĩ hoặc tải lại để nạp danh sách theo UC08. Chuyển lựa chọn vào đặt/đổi khi tiếp tục. |
| UC09 | `WorkScheduleView` với tuần/khoảng ngày, bộ lọc bác sĩ cho quản trị, `dgvRules`, `dgvShifts`, `dgvSlots`. | `Shown`, lọc hoặc chọn ca để xem lịch theo UC09. Hiển thị nguồn và cờ đóng, chỉnh riêng, bổ sung. |
| UC10 | `CreateScheduleForm` với chế độ định kỳ/bổ sung, bác sĩ, thứ, ca, khoảng ngày/ngày riêng, số lượt dự kiến, `btnPreview`, `btnConfirm`. | Chọn chế độ để cập nhật các trường. Lập phương án qua `deXuatTaoLich()`, xác nhận qua `xacNhanTaoLich()`. |
| UC11 | `AdjustScheduleForm` với chế độ một ngày/định kỳ/gia hạn/mở lại, ngày hiệu lực hoặc kết thúc mới, ca/khung, lý do mở, bảng thay đổi và bảng giữ lại. | Chọn chế độ, xem trước và xác nhận theo UC11. Khi xung đột, hiển thị ngày/ca và yêu cầu tải lại. |
| UC12 | `CloseScheduleForm` với phạm vi ca/khung, ngày, lịch bị ảnh hưởng, lý do và xác nhận. | Xem trước và xác nhận đóng theo UC12. Đóng form hoặc hủy xác nhận để kết thúc. |
| UC13–14 | `ConfirmBookingForm` với hồ sơ bệnh nhân, bác sĩ, ngày/giờ đã chọn, `btnPickPatient` khi nhân viên hỗ trợ, `btnConfirm`, `lblAppointmentCode`. | Nhân viên tra và chọn hồ sơ. Event xác nhận gọi `xacNhanDatLich()`, dùng `kiemTraDieuKienDat(...)` của UC14. Khi xung đột, quay lại giờ trống. |
| UC15 | `AppointmentListView` với thời gian, trạng thái, bảng lịch hẹn, chi tiết, nút đổi/hủy theo quyền. | Tải/lọc danh sách và mở chi tiết theo UC15. Kiểm tra lại phạm vi khi mở. |
| UC16 | `AppointmentSearchView` với mã lịch hoặc thông tin bệnh nhân/ngày, bảng có cột phân biệt bệnh nhân, bác sĩ, giờ. | Tra cứu theo UC16. Chọn dòng để mở lịch hiện tại và đối chiếu trước khi thao tác. |
| UC17–18 | `RescheduleForm` hoặc `CancelAppointmentForm` với lịch hiện tại, khung mới ở UC17, lý do và xác nhận. | Xác nhận đổi theo UC17 dùng UC14. Xác nhận hủy theo UC18. Tải lại chi tiết sau khi ghi. |
| UC19–20 | `ReceptionForm` mở từ kết quả UC16, thông tin đối chiếu, trạng thái và giờ kết thúc, `btnCheckIn`, `btnNoShow`. | Mở chi tiết lịch. Xác nhận tiếp nhận theo UC19 hoặc ghi Không đến theo UC20. |
| UC21 | `NotificationsView` với danh sách theo thời gian, nội dung lịch sử và `btnOpenAppointment`. | Mở/làm mới danh sách và xem nội dung đã chọn theo UC21. Mở lịch liên quan qua UC15. |
| UC22–24 | `AccountManagementView` với bảng tài khoản, nút cấp/sửa/phân quyền, vai trò, hồ sơ bác sĩ nếu cần và xác nhận riêng. | Mở chi tiết, xác nhận cấp, sửa hoặc phân quyền theo UC22–UC24. |
| UC25–26 | `DoctorManagementView` với bảng danh sách, mã, họ tên, chuyên khoa, giới thiệu, trạng thái, thêm/sửa và xác nhận. | Chọn bác sĩ để mở chi tiết. Lưu tạo mới hoặc cập nhật theo UC25–UC26. Hiển thị xung đột lịch nếu thay đổi ảnh hưởng lịch. |
| UC27–28 | `SpecialtyManagementView` với bảng danh mục, mã, tên, mô tả, trạng thái, thêm/sửa và xác nhận. | Chọn chuyên khoa để mở chi tiết. Quản trị viên xác nhận thêm hoặc cập nhật theo UC27–UC28. |

- Ưu tiên `DataGridView` chỉ đọc cho danh sách, `DateTimePicker` cho ngày, `ComboBox` có lựa chọn hợp lệ, thông báo lỗi tại trường liên quan. Dùng `TableLayoutPanel`, dock/anchor và tab order để thao tác ở màn hình phổ biến.
- Mọi màn hình danh sách có trạng thái chưa có dữ liệu, chưa tìm thấy, đang tải và lỗi có thể thử lại. Làm mới sau thao tác thành công, giữ tiêu chí lọc nếu còn hợp lệ. Thông báo xác nhận hiển thị rõ bản ghi/phạm vi bị tác động.
- Kiểm tra tiếng Việt, kích thước mặc định và chế độ 125% DPI trên Windows; xem lại thao tác chuột, bàn phím, đóng/mở lại form và đăng xuất đổi vai trò.
