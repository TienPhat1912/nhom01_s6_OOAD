# Triển khai SQL Server bằng Docker Compose

Máy demo dùng Windows x64, .NET 9 SDK để build và Docker Desktop ở chế độ Linux containers. `compose.yaml` dùng SQL Server 2022 Developer cho phát triển và demo. WinForms khởi động trên Windows. SQL Server đặt trong container Linux x64 và chỉ công bố cổng ở loopback. Việc khởi động container chấp nhận EULA của image Microsoft.

## Khởi động và tạo cơ sở dữ liệu

Chạy các lệnh PowerShell dưới đây từ thư mục gốc của repo.

```powershell
Copy-Item docker/.env.example docker/.env
notepad docker/.env
```

Đặt mật khẩu `sa` riêng trong `docker/.env`. SQL Server yêu cầu ít nhất 8 ký tự từ ít nhất 3 nhóm trong chữ hoa, chữ thường, số và ký hiệu. Nếu cổng 1433 đang được dùng trên máy Windows, đặt `MSSQL_HOST_PORT` sang cổng khác, ví dụ 14330. Giữ `docker/.env` ở máy cục bộ.

```powershell
docker compose --env-file docker/.env config --quiet
docker compose --env-file docker/.env up -d --wait
docker compose --env-file docker/.env ps
docker compose --env-file docker/.env exec -T sqlserver sh -ec 'SQLCMDPASSWORD=$MSSQL_SA_PASSWORD exec /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -i /opt/clinicbooking/init.sql'
```

Healthcheck xác thực và chạy `SELECT 1` trên SQL Server. Lệnh cuối tạo `ClinicBooking` nếu chưa tồn tại. Chạy lại giữ nguyên database đã có. Sau T01, dùng công cụ migration/seed của dự án để tạo bảng, tài khoản demo và dữ liệu mở lịch.

```powershell
docker compose --env-file docker/.env logs --tail 100 sqlserver
```

Khi thay đổi mật khẩu trên volume đã khởi tạo, đổi mật khẩu login `sa` trong SQL Server trước rồi đồng bộ giá trị env. Đổi file env riêng lẻ không cập nhật login đã lưu.

## Kết nối ứng dụng trên Windows

- Host SQL Server là `tcp:127.0.0.1,1433`, hoặc cổng đã đặt trong `MSSQL_HOST_PORT`. Database mặc định là `ClinicBooking`. Dịch vụ Compose tên `sqlserver` chỉ dùng làm hostname cho các container chung network.
- Infrastructure đọc chuỗi kết nối runtime từ biến môi trường `CLINICBOOKING_SQLSERVER` hoặc cấu hình cục bộ tương đương đã ghi trong README. Ví dụ cấu hình PowerShell cho login runtime do T01 cấp. Thay cổng và mật khẩu bằng giá trị thực tế.

  ```powershell
  $env:CLINICBOOKING_SQLSERVER = 'Server=tcp:127.0.0.1,1433;Database=ClinicBooking;User ID=ClinicBookingApp;Password=<mat-khau-app>;Encrypt=True;TrustServerCertificate=True'
  ```

- T01 cấp login runtime giới hạn trong DB ứng dụng và tài khoản riêng để migration/seed. Dùng `sa` cho bootstrap SQL cục bộ. Giữ bí mật ra ngoài repo, log và ảnh demo. Nếu giá trị cần thoát ký tự, dùng API `SqlConnectionStringBuilder` hoặc cấu hình cục bộ có cấu trúc.
- `TrustServerCertificate=True` là cấu hình demo vòng lặp cục bộ có TLS tự ký. Với kết nối qua mạng, cấu hình chứng chỉ tin cậy và bật kiểm tra chứng chỉ.
- Microsoft đã kết thúc hỗ trợ .NET 9 ngày 10/11/2026. Target triển khai của đồ án theo yêu cầu là `net9.0-windows` và `net9.0`. [Microsoft .NET and .NET Core Lifecycle](https://learn.microsoft.com/en-us/lifecycle/products/microsoft-net-and-net-core)

## Vòng đời dữ liệu và bản phát hành

- `docker compose --env-file docker/.env down` dừng và gỡ container. Volume `sqlserver-data` giữ cơ sở dữ liệu. Kiểm tra dữ liệu còn tồn tại sau khi chạy `up -d --wait` lần nữa.
- Ghi tên dự án Compose và cổng khi đổi bộ test hoặc máy. Dùng database riêng cho test/seed. Khi kiểm tra nâng cấp, chạy migration trên bản sao trước.
- Sao lưu bằng `BACKUP DATABASE` vào file `.bak` có tên riêng, xuất file khỏi container, rồi thử restore sang database thử nghiệm và kiểm tra bảng/khóa. Nếu restore sang DB khác trên cùng instance, dùng `RESTORE FILELISTONLY` và `WITH MOVE` với đường dẫn dữ liệu riêng. Không xóa volume để đặt lại dữ liệu thường nhật.
- Khi bàn giao, ghi tag/digest image đã dùng để diễn tập, runtime, cổng và tên database. Chạy bản publish WinForms trên Windows sau khi SQL Server báo healthy, migration hoàn tất và dữ liệu demo đã nạp.
