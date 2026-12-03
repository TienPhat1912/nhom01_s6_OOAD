# Bộ hướng dẫn triển khai hệ thống quản lý đặt lịch khám

Các đặc tả và tài liệu tham chiếu trong thư mục này phục vụ đồ án OOAD. Những hướng dẫn bên dưới dùng tên project và script của ClinicBooking ở thời điểm lập kế hoạch. Để build, chạy hoặc kiểm thử An Tâm hiện tại, dùng [README của dự án](../README.md) và [hướng dẫn kỹ thuật](../docs/huong-dan-ky-thuat.md).

Bộ file dành cho Agent triển khai đồ án bằng **C# WinForms trên .NET 9** và **SQL Server 2022 chạy qua Docker Compose**. Tài liệu bao phủ 28 use case của báo cáo nhóm. Hai phần ưu tiên chạy demo là **Đặt lịch khám** và **Quản lý lịch làm việc của bác sĩ**.

## Cách đưa vào repo

1. Giải nén các file vào thư mục gốc của repo. Nếu repo đã có `AGENTS.md`, gộp hướng dẫn vào file hiện có sau khi rà quy tắc của repo. Giữ các đường dẫn tương đối trong bộ file.
2. Dùng prompt dưới đây. Agent bắt đầu bằng việc kiểm tra repo, cập nhật trạng thái và chọn task theo phụ thuộc.
3. Theo dõi kết quả trong [PROGRESS.md](PROGRESS.md). Các kịch bản kiểm tra nằm ở [ACCEPTANCE.md](ACCEPTANCE.md) và [DEMO.md](DEMO.md).

```text
Đọc AGENTS.md, rules.md, DESIGN_CONFORMANCE.md, CONTEXT.md và tasks/README.md.
Kiểm tra code hiện có rồi triển khai các task theo thứ tự phụ thuộc.
Dùng .NET 9, Microsoft.Data.SqlClient và SQL Server từ compose.yaml.
Chạy qua mốc M1 trước, sau đó tiếp tục đủ 28 use case và mốc M2.
Với từng task, dùng đúng tên thực thể và phương thức trong báo cáo,
kể cả hoa/thường. Triển khai theo CLASS_MAP.md và ảnh sequence.
Nếu cần thêm phương thức hoặc thuộc tính vào lớp đã mô hình hóa, viết
file .md đề nghị sửa biểu đồ theo DIAGRAM_CHANGE_REQUEST_TEMPLATE.md.
Chờ bản cập nhật được xác nhận rồi mới thêm code đó.
Đối chiếu khai báo, nơi gọi, từng message và từng nhánh với code và test.
Điền docs/design-to-code.md và cập nhật PROGRESS.md cùng bằng chứng.
Nếu không chạy được WinForms trong môi trường hiện tại, vẫn hoàn thành
phần có thể kiểm chứng và ghi rõ kiểm tra Windows còn chờ.
```

| File | Nội dung |
| --- | --- |
| [AGENTS.md](AGENTS.md) · [rules.md](rules.md) | Điểm vào và quy tắc bắt buộc cho Agent |
| [CONTEXT.md](CONTEXT.md) · [BUSINESS_RULES.md](BUSINESS_RULES.md) | Bối cảnh, vai trò, phạm vi, 12 quy tắc nghiệp vụ và các điều kiện biên |
| [ARCHITECTURE.md](ARCHITECTURE.md) · [UI_MAP.md](UI_MAP.md) | Kiến trúc, hợp đồng lưu dữ liệu và bản đồ màn hình, control, event |
| [DESIGN_CONFORMANCE.md](DESIGN_CONFORMANCE.md) | Quy tắc giữ nguyên tên lớp và phương thức, đối chiếu lời gọi và từng nhánh của sơ đồ với code |
| [DIAGRAM_CHANGE_REQUEST_TEMPLATE.md](DIAGRAM_CHANGE_REQUEST_TEMPLATE.md) | Mẫu file Markdown đề nghị sửa biểu đồ khi thiết kế cần bổ sung |
| [CLASS_MAP.md](CLASS_MAP.md) · [SEQUENCE_COVERAGE.md](SEQUENCE_COVERAGE.md) | Danh mục 14 lớp, 76 thuộc tính, 37 phương thức, 17 quan hệ và chỉ mục 42 phần ảnh của 28 sequence |
| [TRACEABILITY.md](TRACEABILITY.md) | Đối chiếu từng UC với mục/bảng đặc tả, sơ đồ, Boundary, Control, Entity, task và kiểm thử |
| [tasks/README.md](tasks/README.md) · [PROGRESS.md](PROGRESS.md) | Thứ tự bắt đầu, task có tiêu chí xong và điểm tiếp tục giữa các phiên |
| [DEPLOYMENT.md](DEPLOYMENT.md) · [compose.yaml](compose.yaml) | Cấu hình SQL Server, healthcheck, dữ liệu bền vững và kết nối WinForms |
| [ACCEPTANCE.md](ACCEPTANCE.md) · [DEMO.md](DEMO.md) | Kiểm thử, kịch bản chấm điểm và cách chuẩn bị dữ liệu |
| [DECISIONS.md](DECISIONS.md) · [references/README.md](references/README.md) | Quyết định kỹ thuật, cách giải quyết khác biệt và nguồn gốc yêu cầu |

Trước khi triển khai phần cơ sở dữ liệu, dùng [DEPLOYMENT.md](DEPLOYMENT.md) để khởi động và xác minh dịch vụ SQL Server. Mở WinForms trên Windows sau khi migration và nạp dữ liệu demo hoàn tất.
