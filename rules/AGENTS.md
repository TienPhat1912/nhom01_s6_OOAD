# Hướng dẫn Agent

1. Đọc [rules.md](rules.md), [CONTEXT.md](CONTEXT.md), [tasks/README.md](tasks/README.md) và [PROGRESS.md](PROGRESS.md). Stack là .NET 9 WinForms và SQL Server qua Docker Compose, cấu hình theo [DEPLOYMENT.md](DEPLOYMENT.md). Khảo sát solution, project, migrations và thay đổi đang có trước khi sửa.
2. Chọn task đầu tiên còn mở có phụ thuộc đã đạt. Đọc hồ sơ task, rồi mở các mục/bảng và ảnh Sequence Diagram tương ứng trong [tài liệu nguồn](references/README.md). Dùng [DESIGN_CONFORMANCE.md](DESIGN_CONFORMANCE.md) để đối chiếu lớp và từng nhánh của sơ đồ với code. Giữ nguyên tên thực thể và phương thức trong báo cáo ở khai báo và tại nơi gọi. Dùng [TRACEABILITY.md](TRACEABILITY.md) để xác định UC và test.
3. Nếu cần thêm phương thức hoặc thuộc tính vào lớp đã mô hình hóa, tạo file `.md` theo [mẫu đề nghị sửa biểu đồ](DIAGRAM_CHANGE_REQUEST_TEMPLATE.md), dẫn file trong `PROGRESS.md` và chờ bản cập nhật đã xác nhận. Triển khai phần đã có thiết kế xuyên suốt từ WinForms qua lớp điều khiển nghiệp vụ đến dữ liệu lưu thật. Kiểm tra luồng chính, luồng thay thế, phân quyền và hậu điều kiện.
4. Chạy kiểm tra theo từng nhánh của task. Điền `docs/design-to-code.md` rồi cập nhật bằng chứng và task kế tiếp trong [PROGRESS.md](PROGRESS.md). Tiếp tục đến mốc được giao hoặc đến khi có điểm chặn thực sự.
5. Khi yêu cầu là hoàn thành toàn bộ, đạt M1 trước rồi tiếp tục đến M2. Dùng [DEMO.md](DEMO.md) trên Windows để xác nhận luồng trình diễn.

Nguồn chuẩn nghiệp vụ là báo cáo nhóm. Đề chấm xác định tiêu chí và phạm vi demo. Ghi quyết định triển khai ở [DECISIONS.md](DECISIONS.md).
