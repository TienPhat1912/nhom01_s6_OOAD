# Hướng dẫn Agent

1. Đối chiếu yêu cầu được giao với báo cáo nhóm, các mã UC/BR và [quy tắc nghiệp vụ](BUSINESS_RULES.md). Mở các hình tương ứng khi kiểm tra thông điệp và nhánh xử lý. [Đề chấm cuối kỳ](references/261_BaoCaoCuoiKi.docx)
2. Khảo sát mã nguồn và thay đổi đang có trước khi sửa. Ứng dụng dùng .NET 9 WinForms và SQL Server qua Docker Compose. [Hướng dẫn chạy](../README.md) · [Hướng dẫn kỹ thuật](../docs/huong-dan-ky-thuat.md)
3. Giữ tên thực thể và phương thức đã mô hình hóa. Khi cần bổ sung thuộc tính hoặc phương thức, ghi [đề nghị sửa biểu đồ](DIAGRAM_CHANGE_REQUEST_TEMPLATE.md), chờ cập nhật được xác nhận và tiếp tục các phần độc lập. [Đối chiếu Chương 4](../docs/chuong-4-doi-chieu-thiet-ke-moi.md) · [Thiết kế lớp](../docs/chuong-5-thiet-ke-moi.md)
4. Kiểm tra luồng chính, luồng thay thế, quyền và hậu điều kiện từ giao diện đến dữ liệu đã lưu. Cập nhật [bảng đối chiếu thiết kế với mã nguồn](../docs/design-to-code.md) khi thay đổi triển khai. [Quy trình kiểm thử](../docs/chuong-7-trien-khai-va-kiem-thu.md#73-kiểm-thử-tự-động)
5. Khi được giao hoàn thành toàn bộ, kiểm tra hai luồng trình diễn đặt lịch khám và quản lý lịch làm việc trên Windows trước, sau đó kiểm tra các chức năng còn lại.
