# An Tâm · Hệ thống quản lý đặt lịch khám

Ứng dụng WinForms nằm trong thư mục `an-tam`. Mở **PowerShell tại thư mục chứa README này** (`demos`) để chạy các lệnh bên dưới. [Solution An Tâm](an-tam/AnTam.sln)

## Chạy An Tâm lần đầu

### Dùng Docker Compose

Trên Windows có .NET SDK 9, mở Docker Desktop ở chế độ Linux containers rồi chạy các lệnh sau tại thư mục `demos`. WinForms chạy trên Windows. Docker chạy SQL Server 2022 và lưu dữ liệu trong volume riêng của An Tâm. [Cấu hình Compose](an-tam/compose.yaml)

```powershell
.\an-tam\Start-AnTam.ps1 -Docker -PrepareOnly
.\an-tam\Start-AnTam.ps1 -Docker -ShowDemoPassword
.\an-tam\Start-AnTam.ps1 -Docker
```

Lệnh đầu chờ SQL Server sẵn sàng tại `127.0.0.1,14332`, tạo database `AnTam_Demo` và cấp bốn tài khoản demo. Lệnh thứ hai hiển thị mật khẩu đăng nhập ứng dụng. Từ lần sau, dùng lệnh thứ ba để mở lại. Khi kết thúc buổi demo, dừng SQL Server bằng `docker compose -f .\an-tam\compose.yaml stop`.

### Dùng SQL Server Express trên Windows

Cần Windows, .NET SDK 9 và SQL Server đang chạy. Mặc định ứng dụng kết nối đến `.\SQLEXPRESS` bằng tài khoản Windows hiện tại. Tài khoản này cần quyền tạo cơ sở dữ liệu `AnTam_Demo` ở lần khởi tạo. Nếu dùng SQL Server ở địa chỉ khác, đặt biến môi trường `ANTAM_SQL` thành chuỗi kết nối trước khi chạy script.

```powershell
# 1. Build bản Release nếu cần và tạo cơ sở dữ liệu cùng bốn tài khoản demo
.\an-tam\Start-AnTam.ps1 -PrepareOnly

# 2. Xem mật khẩu ban đầu dùng chung cho bốn tài khoản
.\an-tam\Start-AnTam.ps1 -ShowDemoPassword

# 3. Mở ứng dụng
.\an-tam\Start-AnTam.ps1
```

Ở các lần sau, chỉ cần chạy lệnh thứ ba. Nếu vừa sửa mã nguồn, chạy `dotnet build .\an-tam\AnTam.sln -c Release` trước khi mở lại. Để chạy bằng Visual Studio, sau bước 1 và 2, mở `an-tam/AnTam.sln`, chọn **AnTam.Desktop** làm **Startup Project** rồi nhấn **F5**.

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

Lệnh chạy bộ kiểm thử SQL và kiểm thử giao diện được ghi trong [README của An Tâm](an-tam/README.md#kiểm-thử).

## Phiên bản ClinicBooking trước đây

### Chạy bản phát hành ClinicBooking trên Windows x64

Giải nén toàn bộ `ClinicBooking-win-x64.zip`, khởi động Docker Desktop ở chế độ Linux containers rồi mở PowerShell tại thư mục vừa giải nén. Bản này đã kèm runtime .NET 9.

```powershell
./scripts/Start-Demo.ps1
```

Để diễn tập trên dữ liệu sạch mà vẫn giữ DB cũ, truyền một tên mới, ví dụ `./scripts/Start-Demo.ps1 -DatabaseName ClinicBookingDemoLan2`. Mở phiên thứ hai bằng cùng lệnh và cùng tên database. Đọc mật khẩu demo trong `docker/.env` trên máy chạy. Dừng bằng `docker compose -p clinicbooking-ooad --env-file docker/.env down`. Khởi động lại bằng script. Kịch bản cho từng vai trò nằm ở [DEMO.md](rules/DEMO.md).

### Chạy ClinicBooking từ mã nguồn

Phiên WinForms hết hạn sau 8 giờ. Đặt `CLINICBOOKING_SESSION_HOURS` từ 1 đến 24 để đổi thời hạn. Thay đổi quyền hoặc khóa tài khoản có hiệu lực ở lần truy cập nghiệp vụ tiếp theo.

Trên Windows x64 có .NET SDK 9 và Docker Desktop chạy Linux containers, mở PowerShell tại thư mục chứa `ClinicBooking.sln`.

```powershell
dotnet restore
dotnet build
./scripts/Start-Demo.ps1
```

Script khởi động SQL Server 2022 Developer tại `127.0.0.1:14331`, tạo database `ClinicBookingDemo`, áp dụng migration, cấp login runtime, seed rồi mở WinForms. Chạy lại để mở cửa sổ thứ hai. Thêm `-InitializeOnly` để chỉ chuẩn bị dữ liệu. Tài khoản giả lập gồm `admin`, `nhanvien`, `bacsi1`, `bacsi2`, `benhnhan1`, `benhnhan2`. Mật khẩu đăng nhập demo nằm ở mục `CLINICBOOKING_DEMO_PASSWORD` trong file cục bộ `docker/.env`. Seed giữ mật khẩu và dữ liệu hiện có khi chạy lại.

```powershell
./scripts/Start-Demo.ps1 -IntegrationTest
docker compose -p clinicbooking-ooad --env-file docker/.env down
```

Mỗi lần chạy kiểm thử tích hợp tạo một database `ClinicBookingTest<GUID>` riêng trong volume để kiểm tra lại. `dotnet test` chạy nhóm độc lập và bỏ qua test SQL nếu thiếu cấu hình test. DbTool có ba lệnh `migrate`, `provision`, `seed`. Biến môi trường chi tiết xem [triển khai](rules/DEPLOYMENT.md) và [script khởi động](scripts/Start-Demo.ps1). Tiến độ các use case được ghi trong [PROGRESS](rules/PROGRESS.md) và [đối chiếu thiết kế](docs/design-to-code.md).
