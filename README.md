# An Tâm · Hệ thống quản lý đặt lịch khám

Ứng dụng WinForms nằm trong `src/AnTam.Desktop`, nghiệp vụ và lược đồ SQL nằm trong `src/AnTam.Core`. Mở **PowerShell tại thư mục chứa README này** (`demos`) để chạy các lệnh bên dưới. [Solution An Tâm](AnTam.sln)

## Chạy An Tâm lần đầu

### Dùng Docker Compose

Trên Windows có .NET SDK 9, mở Docker Desktop ở chế độ Linux containers rồi chạy các lệnh sau tại thư mục `demos`. WinForms chạy trên Windows. Docker chạy SQL Server 2022 và lưu dữ liệu trong volume riêng của An Tâm. [Cấu hình Compose](compose.yaml)

```powershell
.\Start-AnTam.ps1 -Docker -PrepareOnly
.\Start-AnTam.ps1 -Docker -ShowDemoPassword
.\Start-AnTam.ps1 -Docker
```

Lệnh đầu chờ SQL Server sẵn sàng tại `127.0.0.1,14332`, tạo database `AnTam_Demo` và cấp bốn tài khoản demo. Lệnh thứ hai hiển thị mật khẩu đăng nhập ứng dụng. Từ lần sau, dùng lệnh thứ ba để mở lại. Khi kết thúc buổi demo, dừng SQL Server bằng `docker compose stop`.

### Dùng SQL Server Express trên Windows

Cần Windows, .NET SDK 9 và SQL Server đang chạy. Mặc định ứng dụng kết nối đến `.\SQLEXPRESS` bằng tài khoản Windows hiện tại. Tài khoản này cần quyền tạo cơ sở dữ liệu `AnTam_Demo` ở lần khởi tạo. Nếu dùng SQL Server ở địa chỉ khác, đặt biến môi trường `ANTAM_SQL` thành chuỗi kết nối trước khi chạy script.

```powershell
# 1. Build bản Release nếu cần và tạo cơ sở dữ liệu cùng bốn tài khoản demo
.\Start-AnTam.ps1 -PrepareOnly

# 2. Xem mật khẩu ban đầu dùng chung cho bốn tài khoản
.\Start-AnTam.ps1 -ShowDemoPassword

# 3. Mở ứng dụng
.\Start-AnTam.ps1
```

Ở các lần sau, chỉ cần chạy lệnh thứ ba. Nếu vừa sửa mã nguồn, chạy `dotnet build .\AnTam.sln -c Release` trước khi mở lại. Để chạy bằng Visual Studio, sau bước 1 và 2, mở `AnTam.sln`, chọn **AnTam.Desktop** làm **Startup Project** rồi nhấn **F5**.

## Tài khoản và luồng chạy thử

| Tên đăng nhập | Vai trò | Thao tác có thể thử |
| --- | --- | --- |
| `quantri` | Quản trị viên | Tạo ca làm việc cho bác sĩ |
| `benhnhan` | Bệnh nhân | Chọn giờ khám, đặt lịch và xem lịch đã lưu |
| `nhanvien` | Nhân viên | Đặt lịch hộ hoặc tiếp nhận bệnh nhân |
| `bacsi` | Bác sĩ | Xem ca làm việc và lịch hẹn của mình |

1. Đăng nhập bằng `quantri`. Trong **Lịch làm việc**, chọn bác sĩ **Trần Minh An** và ngày mai. Bấm **Tạo ca làm việc**, chọn ca sáng, bấm **Xem trước và tạo ca** rồi xác nhận.
2. Đăng xuất và đăng nhập bằng `benhnhan`. Trong **Đặt lịch khám**, chọn cùng bác sĩ và ngày, bấm một giờ còn trống rồi xác nhận. Màn hình kết quả hiển thị mã lịch.
3. Đăng xuất và đăng nhập lại bằng `benhnhan`. Mở **Lịch hẹn** để kiểm tra đúng mã lịch và giờ vừa đặt.

Lệnh chạy bộ kiểm thử SQL và kiểm thử giao diện được ghi trong [hướng dẫn kỹ thuật](docs/huong-dan-ky-thuat.md#kiểm-thử).

## Cấu trúc dự án

| Đường dẫn | Nội dung |
| --- | --- |
| [AnTam.sln](AnTam.sln) | Solution để mở trong Visual Studio, gồm năm project |
| [src/AnTam.Desktop](src/AnTam.Desktop) | Điểm khởi chạy và các màn hình WinForms |
| [src/AnTam.Core](src/AnTam.Core) | Nghiệp vụ, kết nối SQL Server và lược đồ 14 bảng |
| [tools/AnTam.Tools](tools/AnTam.Tools) | Khởi tạo database, cấp login Docker và xử lý nhắc lịch |
| [tests](tests) | Kiểm thử tích hợp SQL Server và kiểm thử qua cửa sổ WinForms |
| [docs](docs) | Thiết kế lớp, cơ sở dữ liệu, giao diện và ảnh minh họa |
| [rules/references](rules/references) | Báo cáo nguồn và yêu cầu đồ án |
