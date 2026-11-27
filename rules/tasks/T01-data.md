# T01 SQL Server và migration

**Đọc** §5.2–5.4, §6.2–6.5, [CLASS_MAP.md](../CLASS_MAP.md), [ARCHITECTURE.md](../ARCHITECTURE.md), [DEPLOYMENT.md](../DEPLOYMENT.md) và [dữ liệu demo](../DEMO.md#chuẩn-bị-dữ-liệu-demo).

1. Khai báo đúng tên 14 entity và đủ thuộc tính trong danh mục lớp, cùng ánh xạ, quan hệ và ràng buộc. Hoàn thành phương thức theo task nghiệp vụ sử dụng và ghi đối chiếu đến lớp thực tế. Phân biệt mở/đóng khung với tình trạng bị chiếm. Kiểm tra FK, unique index, tham chiếu lịch sử và ISO thứ trong tuần.
2. Hiện thực migration T-SQL có phiên bản, Microsoft.Data.SqlClient, giao dịch theo D08, chuẩn thời gian, phản hồi lỗi SQL Server và hash mật khẩu có salt. Tạo filtered unique index dùng đúng hai mã trạng thái chiếm và lọc mã yêu cầu có giá trị cho khóa chống lặp.
3. Hiện thực DbTool chạy migration và seed theo lệnh rõ ràng. Cấp login runtime `ClinicBookingApp` có quyền cần thiết trong DB và tách quyền migration/seed. Seed demo giả lập chạy lại an toàn. Ghi lệnh, biến kết nối và cách tạo database riêng cho kiểm thử.
4. Khi repo đã có dữ liệu, kiểm tra nâng cấp từ phiên bản trước, giữ bản ghi và báo rõ dữ liệu cũ không thỏa ràng buộc. Dùng database tạm trên SQL Server để thử migration, seed và rollback.

**Xong khi** tạo mới và nâng cấp DB theo trường hợp áp dụng, lặp seed ổn định, đăng nhập được bằng cấu hình runtime, vi phạm FK/dữ liệu trùng/lịch chiếm trùng bị chặn, hủy lịch vẫn giữ FK và slot khả dụng lại khi đủ điều kiện. Ghi kết quả A17.
