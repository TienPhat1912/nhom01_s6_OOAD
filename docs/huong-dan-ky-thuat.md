# Hướng dẫn kỹ thuật An Tâm

Hướng dẫn cài đặt, tài khoản demo và lệnh khởi động nằm trong [README ở gốc dự án](../README.md).

## Kiểm thử

Chạy các lệnh từ thư mục chứa `AnTam.sln`. Mặc định hai bộ kiểm thử dùng SQL Server Express trên máy bằng tài khoản Windows. Nếu dùng SQL Server khác, đặt `ANTAM_SQL` thành chuỗi kết nối của tài khoản có quyền tạo database kiểm thử.

```powershell
dotnet run --project tests/AnTam.IntegrationTests
dotnet run --project tests/AnTam.UiChecks
```

Mỗi lần kiểm thử sử dụng một database SQL Server riêng với tên bắt đầu bằng `AnTam_Test_`. Bộ SQL kiểm tra đăng nhập, quyền, trạng thái, tranh chấp cùng khung, lịch giao giờ, dữ liệu lịch sử, lịch định kỳ, danh mục và nhắc lịch. Bộ WinForms thao tác trên cửa sổ thật và hai hộp thoại xác nhận của luồng demo.

Ứng dụng xử lý nhắc đến hạn khi đang mở phiên và khi mở hộp thư. Có thể gọi `dotnet run --project tools/AnTam.Tools -- remind` từ tác vụ định kỳ khi cần phát nhắc cả lúc người dùng đóng ứng dụng.

## Đối chiếu thiết kế

- Luồng tài khoản và hồ sơ bệnh nhân nằm ở [TaiKhoan.cs](../src/AnTam.Core/TaiKhoan.cs). Tên lớp triển khai là `BenhNhan`. [Đối chiếu Chương 4](chuong-4-doi-chieu-thiet-ke-moi.md)
- Lập, sửa, đóng và mở ca nằm ở [LichLamViec.cs](../src/AnTam.Core/LichLamViec.cs), [QuyTac.cs](../src/AnTam.Core/QuyTac.cs) và [DieuChinh.cs](../src/AnTam.Core/DieuChinh.cs).
- Kiểm tra điều kiện đặt/đổi, lưu lịch hẹn và thông báo nằm ở [DieuKhienDieuKienDat.cs](../src/AnTam.Core/DieuKhienDieuKienDat.cs) và [LichHen.cs](../src/AnTam.Core/LichHen.cs).
- Mô hình SQL có 14 bảng, thời điểm lưu UTC và hiển thị theo UTC+7. Lược đồ áp dụng trong một giao dịch. [Schema.sql](../src/AnTam.Core/Schema.sql) · [Chương 6](chuong-6-du-thao.md)
- Các form dùng chung một cửa sổ điều hướng và các hộp thoại xác nhận. [Thiết kế UI](thiet-ke-ui-ux.md) · [Mô tả control và event](mo-ta-giao-dien.md)
