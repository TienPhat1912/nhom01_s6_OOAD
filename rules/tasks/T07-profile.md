# T07 Đăng ký và tài khoản cá nhân

**Đọc** Bảng 3.3, 3.5–3.6, sequence UC01/03/04, BR01/11/12. **Kiểm tra** A02.

1. Đăng ký khách chưa đăng nhập. Chuẩn hóa định danh, kiểm tra duy nhất, băm mật khẩu và tạo tài khoản bệnh nhân cùng hồ sơ trong một giao dịch.
2. Cập nhật thông tin cá nhân của chính người đăng nhập. Chỉ ghi trường được phép, kiểm tra quyền chủ sở hữu và lưu nhật ký thay đổi phù hợp.
3. Đổi mật khẩu sau khi xác thực mật khẩu cũ và kiểm tra chính sách đã ghi. Lưu hash mới. Không ghi mật khẩu vào URL, log, nhật ký hoặc thông tin lỗi.

**Xong khi** ba luồng chạy qua form với trường hợp dữ liệu trùng, sai, hủy, quyền sai, đổi mật khẩu sai và đăng nhập lại bằng mật khẩu mới. Đăng ký lỗi không tạo hồ sơ mồ côi.
