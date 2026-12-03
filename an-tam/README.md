# An Tâm · Ứng dụng đặt lịch khám

Mở `AnTam.sln` bằng Visual Studio trên Windows. Ứng dụng sử dụng WinForms .NET 9 và Microsoft.Data.SqlClient (ADO.NET). Database demo tên `AnTam_Demo`. Mặc định chương trình kết nối tới `.\SQLEXPRESS` bằng tài khoản Windows. Có thể đặt biến môi trường `ANTAM_SQL` để dùng SQL Server ở địa chỉ khác, kể cả instance chạy bằng Docker. Tài khoản dùng để khởi tạo cần quyền tạo database.

## Chạy demo

### SQL Server trong Docker

Mở Docker Desktop ở chế độ Linux containers. Từ thư mục `demos`, chạy bằng PowerShell.

```powershell
.\an-tam\Start-AnTam.ps1 -Docker -PrepareOnly
.\an-tam\Start-AnTam.ps1 -Docker -ShowDemoPassword
.\an-tam\Start-AnTam.ps1 -Docker
```

Compose dùng project `antam-demo`, cổng `127.0.0.1:14332` và volume `antam-demo_sql-data`. Script sinh mật khẩu SQL trong `an-tam/.env` ở lần đầu. Giữ tệp này cùng volume để kết nối lại. WinForms kết nối bằng login `antam_app` có quyền đọc và ghi trong `AnTam_Demo`. Mật khẩu của bốn tài khoản đăng nhập WinForms được lưu riêng cho chế độ Docker.

Xem trạng thái và dừng dịch vụ bằng các lệnh sau. Khi cần mở lại ứng dụng, chạy `Start-AnTam.ps1 -Docker`. [Cấu hình Compose](compose.yaml)

```powershell
docker compose -f .\an-tam\compose.yaml ps
docker compose -f .\an-tam\compose.yaml stop
```

### SQL Server Express trên Windows

Tại thư mục `demos`, chạy bằng PowerShell.

```powershell
.\an-tam\Start-AnTam.ps1
.\an-tam\Start-AnTam.ps1 -ShowDemoPassword
```

Lệnh đầu khởi tạo dữ liệu và mở ứng dụng. Lệnh thứ hai hiển thị mật khẩu demo ban đầu đã lưu bằng cơ chế mã hóa của Windows cho người dùng hiện tại. Với lần tạo đầu tiên, có thể đặt `ANTAM_DEMO_PASSWORD` để chọn mật khẩu từ tám ký tự. Khi chạy lại, công cụ giữ dữ liệu đã lưu. Sau khi sửa mã nguồn, chạy `dotnet build an-tam/AnTam.sln -c Release` để cập nhật bản chạy.

| Tài khoản | Vai trò | Chức năng |
| --- | --- | --- |
| quantri | Quản trị viên | Lập, điều chỉnh, đóng/mở lịch làm việc, quản lý tài khoản và danh mục |
| benhnhan | Bệnh nhân | Tra cứu, đặt/đổi/hủy, xem lịch của mình và đọc thông báo |
| nhanvien | Nhân viên | Chọn hồ sơ để đặt hộ, tra cứu, tiếp nhận và ghi không đến |
| bacsi | Bác sĩ | Xem ca và lịch hẹn của bác sĩ gắn với tài khoản |

1. Đăng nhập bằng `quantri`. Chọn bác sĩ, chọn một ngày tương lai, mở **Tạo ca làm việc**, chọn ca, xem trước và xác nhận.
2. Đăng nhập bằng `benhnhan`. Chọn cùng bác sĩ, ngày và một giờ trống. Xác nhận sau khi đối chiếu thông tin. Màn hình kết quả có mã lịch và nút **Xem lịch đã lưu**.
3. Đăng xuất và đăng nhập lại, mở **Lịch hẹn** để kiểm tra mã lịch. Khung giờ này đã được chiếm cho tới khi lịch được đổi hoặc hủy hợp lệ.

## Kiểm thử

```powershell
dotnet run --project an-tam/Tools -- test
dotnet run --project an-tam/UiChecks
```

Mỗi lần kiểm thử sử dụng một database SQL Server riêng với tên bắt đầu bằng `AnTam_Test_`. Bộ SQL kiểm tra đăng nhập, quyền, trạng thái, tranh chấp cùng khung, lịch giao giờ, dữ liệu lịch sử, lịch định kỳ, danh mục và nhắc lịch. Bộ WinForms thao tác trên cửa sổ thật và hai hộp thoại xác nhận của luồng demo.

Ứng dụng xử lý nhắc đến hạn khi đang mở phiên và khi mở hộp thư. Có thể gọi `dotnet run --project an-tam/Tools -- remind` từ tác vụ định kỳ khi cần phát nhắc cả lúc người dùng đóng ứng dụng.

## Đối chiếu thiết kế

- Luồng tài khoản và hồ sơ bệnh nhân nằm ở [TaiKhoan.cs](Core/TaiKhoan.cs). Tên lớp triển khai là `BenhNhan`. [Đối chiếu Chương 4](../docs/chuong-4-doi-chieu-thiet-ke-moi.md)
- Lập, sửa, đóng và mở ca nằm ở [LichLamViec.cs](Core/LichLamViec.cs), [QuyTac.cs](Core/QuyTac.cs) và [DieuChinh.cs](Core/DieuChinh.cs).
- Kiểm tra điều kiện đặt/đổi, lưu lịch hẹn và thông báo nằm ở [DieuKhienDieuKienDat.cs](Core/DieuKhienDieuKienDat.cs) và [LichHen.cs](Core/LichHen.cs).
- Mô hình SQL có 14 bảng, thời điểm lưu UTC và hiển thị theo UTC+7. Lược đồ áp dụng trong một giao dịch. [Schema.sql](Core/Schema.sql) · [Chương 6](../docs/chuong-6-du-thao.md)
- Các form dùng chung một cửa sổ điều hướng và các hộp thoại xác nhận. [Thiết kế UI](../docs/thiet-ke-ui-ux.md) · [Mô tả control và event](../docs/mo-ta-giao-dien.md)
