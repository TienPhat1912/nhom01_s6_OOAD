# Đối chiếu thiết kế với mã nguồn

## Lớp và dữ liệu

| Nguồn | Thành phần C# | Ràng buộc | File và kiểm thử |
| --- | --- | --- | --- |

## Thông điệp và nhánh

| UC và phần ảnh | Guard và kết quả | Đường gọi | Kiểm thử |
| --- | --- | --- | --- |

## Hạ tầng T00

Windows x64, SDK 9.0.102. `dotnet restore ClinicBooking.sln`, `dotnet build --no-restore -m:1` đạt, `dotnet test --no-build -m:1` đạt 1/1. Smoke test chạy EXE, chờ input idle và kiểm tra main window handle. SQL Server 2022 Developer healthy ở loopback 14331, digest `sha256:4402d880dd4c34bfa7d8705e56a86cd6c88da80a1f6bbbe741f999e76264a090`. Đã chạy init.sql trong container.

`ClinicBooking.sln` gồm sáu project trong `src/`. `Program.Main` khởi động WinForms trên Windows. `Infrastructure/Database.cs` tách cấu hình runtime khỏi quản trị. `ConfigurationTests` thử lỗi thiếu cấu hình.
