# T06 Xem tra cứu đổi và hủy lịch hẹn

**Đọc** Bảng 3.17–3.20, sequence UC15–UC18, BR01/04/05/06/07, §6.5.2–6.5.3. **Kiểm tra** A08, A11, A12, A17.

1. UC15 lọc danh sách/chi tiết đúng phạm vi của bệnh nhân, bác sĩ và nhân viên. UC16 tra mã hoặc thông tin bệnh nhân và ngày, hiển thị nhiều kết quả để đối chiếu.
2. UC17 kiểm tra thời hạn trên lịch hiện tại, quyền, trạng thái và lý do của nhân viên. Gọi UC14 cho khung mới và loại lịch hiện tại. Nếu đúng khung cũ thì trả không thay đổi. Giữ mã lịch, ghi sự kiện trước/sau và chuyển chỗ trong một giao dịch.
3. UC18 xác nhận, kiểm tra lại thời điểm, lý do và trạng thái. Chuyển Đã hủy, giữ lịch và tham chiếu cuối, ghi sự kiện và giải phóng khả năng đặt. Lập kế hoạch nhắc mới khi đổi hoặc ngừng nhắc cũ khi đổi/hủy. Tạo thông báo tương ứng từ sự kiện đã commit, với khả năng quét lại khi lỗi.
4. Hoàn thành bản kiểm tra M1 cùng UC09–UC14. Khi quản trị viên gặp lịch Đã xác nhận bị ảnh hưởng, nhân viên xử lý trước theo BR06, sau đó quản trị viên tải lại và lập phương án quản lý mới.

**Xong khi** có bằng chứng cho mốc đúng 2 giờ, dưới 2 giờ, nhân viên trước/đúng giờ bắt đầu, quyền ngoài phạm vi, slot mới mất, lịch cũ còn nguyên khi đổi thất bại và lịch/slot phục hồi đúng sau hủy.
