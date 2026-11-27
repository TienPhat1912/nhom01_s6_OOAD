# T02 Đăng nhập và phiên

**Đọc** Bảng 3.4, sequence UC02, BR01/12. **Kiểm tra** A01.

1. Kết nối LoginForm với Control xác thực, phiên và MainForm. Dùng mật khẩu băm. Sai thông tin trả lỗi chung; xử lý tài khoản ngừng hoạt động theo đặc tả sau khi kiểm tra thông tin xác thực.
2. Xây cơ chế kiểm tra quyền phía Application, lấy vai trò hiện hành và hồ sơ liên kết. Đăng xuất hoặc hết hiệu lực đóng quyền truy cập và dữ liệu từ phiên cũ. Chuẩn bị mỗi vai trò một tài khoản demo.
3. Lưu quy ước chính sách phiên/thời hạn có thể cấu hình nếu nguồn chưa quy định chi tiết. Kiểm tra cả đường gọi nghiệp vụ khi UI bị bỏ qua.

**Xong khi** bốn vai trò vào đúng màn hình, sai/khóa/hết phiên bị từ chối, không có mật khẩu rõ trong DB hoặc log, đăng xuất và đăng nhập vai trò khác không giữ dữ liệu cũ.
