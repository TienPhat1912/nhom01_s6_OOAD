# T10 Tiếp nhận và ghi Không đến

**Đọc** Bảng 3.21–3.22, sequence UC19–UC20, BR05/08/11 và §6.5.2. **Kiểm tra** A13.

1. Mở từ lịch nhân viên đã chọn ở UC16. Hiển thị hồ sơ, lịch, ngày và giờ, yêu cầu đối chiếu/xác nhận.
2. Tiếp nhận lịch Đã xác nhận vào ngày khám và trước khi khung kết thúc. Ghi Không đến từ đúng giờ kết thúc trở đi nếu lịch vẫn Đã xác nhận và bệnh nhân chưa được tiếp nhận.
3. Cập nhật trạng thái và sự kiện trong một giao dịch, lưu nhân viên và thời điểm. Chặn chuyển trạng thái không hợp lệ hoặc lặp sự kiện. Bác sĩ thấy trạng thái mới của lịch gắn với mình.

**Xong khi** chạy UI và test theo giờ biên, phiên khác cùng xác nhận, sai vai trò và nhấn hai lần. Trạng thái hợp lệ được giữ, nhật ký chỉ ghi một lần cho mỗi chuyển đổi.
