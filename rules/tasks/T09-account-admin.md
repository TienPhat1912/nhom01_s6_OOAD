# T09 Quản trị tài khoản và vai trò

**Đọc** Bảng 3.24–3.26, sequence UC22–UC24, BR01/11/12. **Kiểm tra** A16.

1. Cấp tài khoản nội bộ cho bác sĩ, nhân viên, quản trị viên theo UC22. Với bác sĩ cần hồ sơ phù hợp, chưa liên kết tài khoản khác. Lưu hash và liên kết hồ sơ trong giao dịch.
2. Cập nhật thông tin/trạng thái qua UC23. Thay đổi vai trò đi qua UC24, kiểm tra liên kết hồ sơ và quyền hiện hành.
3. Bảo vệ quản trị viên đang hoạt động cuối cùng ngay trong giao dịch, kể cả hai yêu cầu đồng thời. Ghi người, lúc thực hiện và thay đổi cần truy vết. Áp dụng quyền mới khi kiểm tra truy cập tiếp theo.

**Xong khi** xác nhận cấp/sửa/gán vai trò hoạt động đúng, xung đột dữ liệu và hồ sơ không hợp lệ được báo ngay, quyền cũ bị thu hồi theo đặc tả, thử vô hiệu hóa/đổi vai trò quản trị cuối bị từ chối.
