# T11 Thông báo và nhắc lịch

**Đọc** §3.3.7, Bảng 3.23, sequence UC21, BR10, §6.5.3. **Kiểm tra** A14.

1. Hoàn thiện phần tạo thông báo từ sự kiện đặt/đổi/hủy đã commit và quét bù khi mở app. Dùng khóa `(MaSuKien, LoaiThongBao)` để chống lặp.
2. Quét lần nhắc đến hạn và chưa bắt đầu giờ khám. Dùng clock chung, kiểm tra lịch Đã xác nhận và sự kiện đặt/đổi gần nhất trong giao dịch; lập mốc trước 1 giờ theo D04. Đổi/hủy/tiếp nhận ngăn worker gửi lời nhắc cũ. Nếu app mở lại sau giờ bắt đầu, ngừng lời nhắc đã quá hạn.
3. UC21 hiển thị thông báo đúng tài khoản bệnh nhân theo thời gian. Nội dung sự kiện giữ nguyên; mở lịch liên quan qua UC15 để hiện trạng thái hiện tại.

**Xong khi** có bằng chứng nhắc đúng hạn trong app, quét bù khi mở lại, đổi/hủy/tiếp nhận không gửi nhắc cũ, thông báo không lặp khi chạy hai phiên và lỗi xử lý thông báo không làm mất lịch đã lưu.
