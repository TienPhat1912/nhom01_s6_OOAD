# Kết quả nghiệm thu kỹ thuật ngày 27/11/2026

Bản tự chứa `win-x64` đã chạy trên Windows 11 Home Single Language 10.0.26300, Intel Core i5-12500H, 16 bộ xử lý logic và khoảng 15,6 GiB RAM. SDK 9.0.102, SQL Server 2022 Developer trong Linux container, Docker Engine 29.8.2 và Compose 5.5.1. Kết nối qua loopback, login runtime có quyền riêng. Bản demo dùng cổng 14331. Dùng cổng 14332 và volume riêng khi diễn tập phục hồi.

## Kiểm tra ứng dụng

| Kiểm tra | Kết quả |
| --- | --- |
| Solution .NET 9 | Build 0 lỗi và 0 cảnh báo. 21/21 test xUnit đạt trên DB mới, gồm UTC+7, giờ biên, rollback, replay, hai phiên và thu hồi quyền. |
| Thiết kế | 28 UC, 42 phần ảnh. Roslyn tìm đủ 14 lớp, 76 thuộc tính, 37 phương thức chương 5. 213 cặp lớp/phương thức phân biệt trong chương 4–5 có khai báo và nơi dùng trong mã ứng dụng. |
| WinForms Release, M1 | Quản trị tạo, đóng, mở khung. Bệnh nhân tự đặt, nhân viên đặt hộ. Quản trị bị chặn đóng khung có lịch. Nhân viên đổi rồi hủy lịch, quản trị đóng được khung. Một tiến trình EXE thứ hai đăng nhập bằng tài khoản bệnh nhân, đọc được lịch đã đổi sang BS-DEMO-A ngày +2 lúc 08:00 và đã hủy. |
| WinForms Release, M2 | Đăng ký, chỉnh hồ sơ, đổi mật khẩu và đăng nhập lại. Thêm, sửa hai danh mục. Cấp, sửa và phân quyền. Tiếp nhận, ghi Không đến. Bệnh nhân mở thông báo và lịch liên quan. Các kịch bản khởi động lại EXE và dùng chung DB. |
| Tính toàn vẹn | Test gây lỗi sau thao tác thêm hồ sơ, thêm khung và ghi nhật ký. 10 bảng giữ nguyên số lượng sau rollback, gửi lại cùng mã tạo đúng một kết quả. Lỗi giao thông báo sau commit được hai worker quét bù. |

Bộ chạy giao diện mở entry point của EXE đã publish, thao tác control bằng driver riêng và đọc lại từ SQL Server. Nhóm xUnit kiểm tra các điều kiện nghiệp vụ, còn các kịch bản GUI tập trung vào đường trình diễn. Danh sách nhánh trong bảng thiết kế không phải là phép đo độ bao phủ dòng mã. [Ảnh giao diện](ui-design.md) · [Message và nhánh](design-flows.md) · [Khai báo và nơi gọi](design-symbols.md)

## Đo tải

Database `ClinicBookingTest0cb9bfbfa25f4bfa9b0bbd10e2602ab5` có 5.012 lịch trước khi đo, gồm 5.000 lịch thử chia cho 20 bệnh nhân. Mỗi hàng là một đợt 20 phiên bắt đầu cùng hàng rào đồng bộ. Đo từ lời gọi Application trước preview đến khi trả kết quả xác nhận cho thao tác ghi, gồm cả thông báo sau commit. Các bệnh nhân dùng khung riêng để đo thông lượng hợp lệ. Xung đột tranh cùng một khung được chạy riêng trong BookingTests.

| Thao tác | Trong ngưỡng | P95 | Lớn nhất |
| --- | --- | --- | --- |
| Đăng nhập | 20/20 ≤ 3 giây | 139,0 ms | 152,5 ms |
| Tra bác sĩ | 20/20 ≤ 3 giây | 12,3 ms | 15,4 ms |
| Xem lịch hẹn | 20/20 ≤ 3 giây | 147,3 ms | 148,9 ms |
| Đặt | 20/20 ≤ 5 giây | 607,6 ms | 613,4 ms |
| Đổi | 20/20 ≤ 5 giây | 529,3 ms | 534,5 ms |
| Hủy | 20/20 ≤ 5 giây | 388,9 ms | 393,7 ms |

Cả 20 lịch kết thúc ở trạng thái Đã hủy. Số lỗi và xung đột của sáu đợt đo bằng 0. Lập lịch một bác sĩ trong 8 tuần, 2 ca/ngày và 12 lượt/ca tạo 112 ca với 1.344 khung trong 1.703 ms, đạt mục tiêu 10 giây. Số liệu là một lần đo trên máy trên.

## Duy trì và khôi phục dữ liệu

Project Compose `clinicbooking-release-246b99d429` đã báo healthy, sau đó DbTool Release migrate, provision và seed DB mới. Sau các thao tác trên Windows, SQL Server tạo bản sao `WITH COPY_ONLY, CHECKSUM`. `RESTORE VERIFYONLY` thành công. Đã xuất .bak ra máy, chạy Compose down/up trên cùng volume, rồi restore dưới tên mới bằng `WITH MOVE`. `DBCC CHECKDB` hoàn thành với `NO_INFOMSGS`. Đã dừng project diễn tập sau kiểm tra.

| Bảng | Trước down | Sau up | Sau restore |
| --- | --- | --- | --- |
| LICHHEN | 8 | 8 | 8 |
| SUKIENLICHHEN | 12 | 12 | 12 |
| THONGBAO | 9 | 9 | 9 |
| NHATKYTHAOTAC | 18 | 18 | 18 |

Bản sao nằm ở `artifacts/rehearsal-246b99d429/ClinicBookingTestRelease246b99d429.bak`. SHA-256 là `43e73f4cb1f3c497763e2598389814521419ce41a965660d7e90ef99f9b76e38`.

## Tái lập từ repo

```powershell
dotnet build
./scripts/Start-Demo.ps1 -IntegrationTest
dotnet run --project tests/ClinicBooking.DesignChecks
dotnet run --project tests/ClinicBooking.WindowsChecks -- load
./scripts/Publish-Demo.ps1
./scripts/Test-Release.ps1
```

Mỗi lần đo tải cần một DB thử mới từ Start-Demo. Test-Release tạo project Compose riêng, dùng bản publish, kiểm tra hai phiên và lưu kết quả trong thư mục rehearsal tương ứng. Thư mục `artifacts/ClinicBooking` và file `artifacts/ClinicBooking-win-x64.zip` chứa bản giao chạy demo. Mật khẩu được sinh trên máy sử dụng. Phạm vi demo chính theo yêu cầu là đặt lịch khám và quản lý lịch làm việc bác sĩ. Đề chấm dẫn sang assignment riêng của môn cho quy cách nộp cuối kỳ, repo không có nội dung assignment đó.
