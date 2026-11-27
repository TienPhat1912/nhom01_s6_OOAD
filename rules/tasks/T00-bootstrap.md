# T00 Khảo sát và thiết lập solution

**Đọc** [rules.md](../rules.md), [CONTEXT.md](../CONTEXT.md), [ARCHITECTURE.md](../ARCHITECTURE.md), [DEPLOYMENT.md](../DEPLOYMENT.md) và D01.

1. Xác định solution, test project, target .NET, DB, conventions và tính năng đã tồn tại. Ghi kết quả vào PROGRESS và dùng chung code hiện có.
2. Tạo hoặc cập nhật solution target .NET 9 theo kiến trúc. Có entry point WinForms thực, cấu hình chuỗi kết nối SQL Server và nơi tách dependency. Chuẩn hóa lệnh restore/build/test từ thư mục gốc.
3. Khởi động SQL Server bằng Compose, xác nhận healthy và chạy init tạo database. Ghi cổng, tag/digest và lệnh kiểm tra.
4. Tạo skeleton `docs/design-to-code.md` có bảng lớp và bảng message/nhánh theo [DESIGN_CONFORMANCE.md](../DESIGN_CONFORMANCE.md), cùng `docs/ui-design.md`. Điền dần theo task, giữ nguyên tham chiếu nguồn. Chỉ đánh dấu các use case đã hiện thực và kiểm chứng.

**Xong khi** solution restore và build, SQL Server Compose healthy, chương trình khởi động trên Windows, code dùng chung có thể chạy kiểm thử độc lập. Ghi OS, SDK, đường dẫn project và kết quả, kể cả giới hạn môi trường nếu có.
