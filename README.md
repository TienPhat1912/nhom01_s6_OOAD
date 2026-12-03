# An Tâm · Hệ thống quản lý đặt lịch khám

Ứng dụng WinForms nằm trong `src/AnTam.Desktop`, nghiệp vụ và lược đồ SQL nằm trong `src/AnTam.Core`. Sau khi tải mã nguồn, mở **PowerShell tại thư mục chứa `AnTam.sln` và `Start-AnTam.ps1`**. [Solution An Tâm](AnTam.sln)

## Chạy An Tâm lần đầu

Trên Windows có .NET SDK 9, mở Docker Desktop ở chế độ Linux containers rồi chạy lần lượt ba lệnh bên dưới. WinForms chạy trên Windows. Docker chạy SQL Server 2022 và lưu dữ liệu trong volume riêng của An Tâm. [Cấu hình Compose](compose.yaml)

```powershell
.\Start-AnTam.ps1 -PrepareOnly
.\Start-AnTam.ps1 -ShowDemoPassword
.\Start-AnTam.ps1
```

Lệnh đầu chờ SQL Server sẵn sàng tại `127.0.0.1,14332`, tạo database `AnTam_Demo` và cấp bốn tài khoản demo. Lệnh thứ hai hiển thị mật khẩu đăng nhập ứng dụng. Từ lần sau, dùng lệnh thứ ba để mở lại. Khi kết thúc buổi demo, dừng SQL Server bằng `docker compose stop`.

Để chạy bằng Visual Studio, chạy `.\Start-AnTam.ps1 -PrepareOnly` một lần để khởi tạo Docker và database. Mở `AnTam.sln`, chọn **AnTam.Desktop** làm **Startup Project** rồi nhấn **F5** khi container đang chạy.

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
| [Quy tắc nghiệp vụ](rules/BUSINESS_RULES.md) | Các điều kiện xử lý tài khoản, lịch làm việc và lịch hẹn |

## Tài liệu đồ án

- [Hướng dẫn cài đặt (Word)](S6_Nhom01/ChuongTrinh/S6_Nhom01_HD_CaiDat.docx)
- [Kịch bản tạo cơ sở dữ liệu (SQL Server)](S6_Nhom01/ChuongTrinh/Database/S6_Nhom01_DB.sql)
- [Chương 7 – Triển khai và kiểm thử](docs/chuong-7-trien-khai-va-kiem-thu.md)
