# Hệ thống quản lý đặt lịch khám

## Chạy bản phát hành trên Windows x64

Giải nén toàn bộ `ClinicBooking-win-x64.zip`, khởi động Docker Desktop ở chế độ Linux containers rồi mở PowerShell tại thư mục vừa giải nén. Bản này đã kèm runtime .NET 9.

```powershell
./scripts/Start-Demo.ps1
```

Để diễn tập trên dữ liệu sạch mà vẫn giữ DB cũ, truyền một tên mới, ví dụ `./scripts/Start-Demo.ps1 -DatabaseName ClinicBookingDemoLan2`. Mở phiên thứ hai bằng cùng lệnh và cùng tên database. Đọc mật khẩu demo trong `docker/.env` trên máy chạy. Dừng bằng `docker compose -p clinicbooking-ooad --env-file docker/.env down`. Khởi động lại bằng script. Kịch bản cho từng vai trò nằm ở [DEMO.md](rules/DEMO.md).

## Chạy từ mã nguồn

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
