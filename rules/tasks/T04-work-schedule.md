# T04 Quản lý lịch làm việc

**Đọc** §3.3.3, Bảng 3.11–3.14, toàn bộ sequence UC09–UC12, §6.5.1, BR02/03/09/11/12. **Kiểm tra** A04–A08 và A17.

1. **UC09** hiện thực xem lịch theo ngày/tuần, gồm quy tắc, ca đã đóng, ca chỉnh riêng, bổ sung và nguồn. Bác sĩ thấy lịch của mình. Quản trị viên có thể chọn bác sĩ.
2. **UC10** tạo định kỳ theo thứ/ca/khoảng ngày bao gồm hai ngày biên hoặc bổ sung một ca riêng. Lập phương án hiển thị số lượt, cảnh báo không có ngày khớp, ca quá giờ, phạm vi trùng và ca đã đóng. Lưu quy tắc, mẫu, ca và khung trong cùng giao dịch.
3. **UC11** hỗ trợ bốn thao tác riêng. Sửa một ngày và đặt cờ chỉnh riêng. Sửa định kỳ bằng quy tắc kế tiếp, giữ ca trước mốc và các ngoại lệ. Gia hạn chỉ thêm ca chưa có sau ngày kết thúc cũ, kể cả khi đã có ca bổ sung ở phần mở rộng. Mở lại theo ngày/phạm vi và lý do, giữ mã, giờ, lịch sử và cờ chỉnh riêng.
4. **UC12** đóng một khung hoặc cả ca, yêu cầu lý do và xác nhận. Nếu đóng cả ca, cập nhật ca và khung trong phạm vi, giữ các tuần khác. Đóng riêng đánh dấu ca chỉnh riêng.
5. Cho mọi thao tác ghi, preview ngoài giao dịch. Tại confirm, xác thực lại, dựng lại phương án, kiểm tra lịch hẹn và khung đã tham chiếu, ghi toàn bộ hoặc từ chối toàn bộ. Lưu người/thời điểm và dữ liệu để replay theo BR09 và §6.5.3.
6. Tạo đối chiếu từng message và từng nhánh UC09–UC12 trong `docs/design-to-code.md`. Với mỗi thao tác, chỉ ra event, lời gọi Control và entity. Ghi chính xác code kiểm tra/xử lý phương án và thứ tự đề xuất → xác nhận → kiểm tra lại → lưu.

**Xong khi** mỗi thao tác tới được từ màn hình quản lý. Kiểm tra ghi đồng thời, sửa định kỳ giữ ngoại lệ, hồi quy trên lịch sử, lỗi lưu, lịch vừa đặt sau preview, và phương án một phần hợp lệ vẫn bị từ chối nguyên khối. Khi T06 có sẵn, kiểm thử lại đổi/hủy lịch bị ảnh hưởng rồi thử thao tác quản lý qua UI.
