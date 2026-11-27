# T05 Đặt lịch và kiểm tra điều kiện

**Đọc** §3.3.4, sequence UC13–UC14, §6.5.2–6.5.3, BR01/03/04/05/07/10/12. **Kiểm tra** A09, A10, A17.

1. Hiện thực đặt cho bản thân và nhân viên đặt hộ. Nhân viên tra và đối chiếu hồ sơ cụ thể. Trình bày hồ sơ, bác sĩ, ngày và giờ trước khi xác nhận.
2. Viết UC14 thành Control dùng chung có tham số loại trừ lịch khi đổi. Kiểm tra điều kiện thời điểm ghi, kể cả bác sĩ/chuyên khoa, ca/khung, slot bị chiếm, khoảng thời gian chồng lấn với cùng bệnh nhân.
3. Trong cùng giao dịch ghi lịch Đã xác nhận, sự kiện đặt có người/thời điểm, lịch nhắc nếu có và bản ghi chống gửi lặp. Tạo thông báo xác nhận từ sự kiện đã commit. Khi tác vụ thông báo lỗi, giữ lịch thành công và lưu cơ chế quét lại sự kiện để tạo đúng một thông báo.
4. Xử lý hết giờ, khung vừa bị đặt, xung đột bệnh nhân, hủy trước khi xác nhận và lỗi ghi. Trả mã lịch sau commit.

**Xong khi** chạy cả hai vai trò từ WinForms đến DB, mở lại vẫn thấy lịch, hai request cùng slot chỉ tạo một lịch chiếm, hai slot giao nhau của cùng bệnh nhân chỉ có một lịch được chấp nhận. Cùng mã và nội dung trả mã gốc, thay nội dung bị từ chối.
