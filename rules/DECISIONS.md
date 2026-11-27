# Quyết định triển khai

| ID | Quyết định | Căn cứ |
| --- | --- | --- |
| D01 | Target `net9.0-windows` cho WinForms và `net9.0` cho code dùng chung. Dùng Microsoft.Data.SqlClient, SQL Server 2022 Developer qua Docker Compose và xUnit. Với repo đã có, cập nhật các thành phần khác stack và bảo toàn chức năng đang chạy. | Người dùng yêu cầu .NET 9, C# WinForms, SQL Server và Docker Compose. |
| D02 | Chọn UC13/14 và nhóm UC09–UC12 cho demo ưu tiên. Các chức năng còn lại triển khai đến M2. | Thang điểm yêu cầu một nghiệp vụ chính và một nhóm quản lý có thể chấm từng thao tác. |
| D03 | Diễn giải giờ nghiệp vụ theo múi giờ Việt Nam. Lưu mốc thời gian so sánh theo UTC nhất quán, ngày làm việc theo ngày địa phương. Dùng đồng hồ tiêm được để tái lập kiểm thử. | Báo cáo quy định khoảng giờ, ngày khám và các mốc nhưng chưa nêu kỹ thuật lưu giờ. |
| D04 | Nếu yêu cầu đặt/đổi được ghi đúng mốc trước giờ khám 1 giờ hoặc muộn hơn, dùng thông báo của thao tác hiện tại. Lịch nhắc chỉ được lập khi thời điểm nhắc còn ở tương lai. | Chọn cách xử lý tại đúng biên giữa BR10 và §6.4. Ghi test biên. Nếu nhóm xác nhận cách khác, sửa quy ước, test và kịch bản tương ứng. |
| D05 | WinForms là ứng dụng demo trên Windows. Kiểm thử đồng thời bằng các kết nối/phiên tới cùng database SQL Server từ Compose. Xử lý nhắc khi app chạy và quét bù khi khởi động. | BR10 yêu cầu thông báo nội bộ. Ghi giới hạn lúc app đóng và đo tải trên cấu hình thật. |
| D06 | Tên thực thể và tên phương thức ghi trong chương 4–5 được dùng nguyên văn trong code, kể cả hoa/thường. Tên control giao diện và thành phần kỹ thuật chưa được đặt tên trong sơ đồ theo quy ước của repo. | Người dùng yêu cầu đối chiếu trực tiếp tên thực thể và hàm giữa sơ đồ và mã nguồn. |
| D07 | SQL Server Compose lưu dữ liệu trên named volume và bind cổng loopback. Cấu hình runtime dùng login giới hạn trong DB, migration dùng quyền riêng. | Dùng cùng một SQL Server khi demo hai phiên, tách thông tin xác thực khỏi bản phát hành. |
| D08 | Dùng `sp_getapplock` theo transaction để tuần tự hóa các đường ghi có ràng buộc liên bản ghi. Kiểm chứng tải 20 phiên rồi mới cân nhắc chia khóa. | Các thao tác đồng thời phải giữ BR03, BR04, BR07, BR09 và BR11 trên SQL Server. |

## Mẫu ghi phát sinh

Thêm một dòng gồm `ID`, `UC/BR và mục nguồn`, `vấn đề`, `phương án đã chọn`, `lý do`, `màn hình/test bị tác động` và `trạng thái`. Dùng `Cần xác nhận` khi phương án làm thay đổi hành vi. Với thay đổi cần sửa biểu đồ, ghi chi tiết trong file `.md` theo [mẫu đề nghị sửa biểu đồ](DIAGRAM_CHANGE_REQUEST_TEMPLATE.md). Khi quyết định thiết kế được chốt, dẫn file đề nghị và phiên bản biểu đồ đã cập nhật ở đây. Xác nhận kỹ thuật có thể đảo ngược trong phạm vi task được ghi là `Đã áp dụng`.
