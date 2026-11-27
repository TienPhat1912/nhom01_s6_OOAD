# T12 Kiểm tra triển khai và đóng gói demo

**Đọc** [ACCEPTANCE.md](../ACCEPTANCE.md), [DEMO.md](../DEMO.md), [DEPLOYMENT.md](../DEPLOYMENT.md), tài liệu chấm và §2.2.3.

1. Rà đủ 14 lớp và UC01–UC28 theo [DESIGN_CONFORMANCE.md](../DESIGN_CONFORMANCE.md). Chốt `docs/design-to-code.md` và `docs/ui-design.md`. Xác minh mọi phương thức, quan hệ, lời gọi và nhánh trong các ảnh có hiện thực tương ứng, với bằng chứng kiểm thử. Xác minh chính tả và chữ hoa/thường của tên thực thể, tên hàm tại khai báo và nơi gọi. Dùng bảng đối chiếu để trình bày nhóm quản lý được chọn.
2. Chạy unit/integration và kiểm tra WinForms trên Windows theo kịch bản. Đo tải theo số liệu mục tiêu. Kiểm tra Compose lên healthy, down/up giữ dữ liệu, backup/restore DB demo và lưu bằng chứng.
3. Tạo bản Release đã publish phù hợp máy demo cùng Compose, mẫu env, hướng dẫn cài đặt/khởi tạo/reset, tài khoản demo và kịch bản. Diễn tập từ DB sạch bằng bản publish, gồm mở hai phiên, đóng/mở lại để kiểm tra dữ liệu và ca bị từ chối.
4. Với yêu cầu nộp cuối kỳ, dùng cấu trúc theo assignment. Tài liệu chấm quy định có thiết kế giao diện cho tất cả chức năng. Chuẩn bị phần đó từ bản thiết kế trong repo và xác nhận với nhóm phạm vi trình diễn.

**Xong khi** M2 có kết quả kiểm tra tám nhóm, báo cáo bằng chứng đo tải, kết quả restore, Compose và xác nhận chạy trên Windows. Mọi việc chưa kiểm chứng có trạng thái và lý do trong PROGRESS.
