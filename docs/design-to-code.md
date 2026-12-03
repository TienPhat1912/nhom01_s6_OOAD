# Đối chiếu thiết kế với mã nguồn

## Bản xây lại trong AnTam.sln

Luồng đã chạy trên WinForms gồm đăng nhập quản trị, tạo một ca 12 khung, đăng nhập bệnh nhân, chọn giờ và xác nhận đặt, đăng xuất rồi đăng nhập lại để xem đúng mã lịch. Bản Release dùng database `AnTam_Demo` trên SQL Server 2022 trong Docker với 14 bảng và bốn vai trò. Bộ kiểm tra SQL chạy trên database tách riêng từng lần. [Solution và hướng dẫn](../README.md) · [Kiểm thử giao diện](../tests/AnTam.UiChecks/Program.cs)

| Bước | Vị trí triển khai |
| --- | --- |
| UC02 đăng nhập và thiết lập phiên | [MainWindow.cs](../src/AnTam.Desktop/MainWindow.cs) gọi [TaiKhoan và PhienDangNhap](../src/AnTam.Core/TaiKhoan.cs). |
| UC09–UC10 xem trước và xác nhận tạo ca | [Schedule.cs](../src/AnTam.Desktop/Schedule.cs) gọi [LichLamViec](../src/AnTam.Core/LichLamViec.cs) để tạo ca, khung và nhật ký trong cùng giao dịch. |
| UC13–UC14 xác nhận đặt | [Booking.cs](../src/AnTam.Desktop/Booking.cs) gọi [PhongKham.DatLich và LichHen](../src/AnTam.Core/LichHen.cs). [DieuKhienDieuKienDat](../src/AnTam.Core/DieuKhienDieuKienDat.cs) kiểm tra bác sĩ/khoa, ca/khung, chiếm chỗ và giao giờ trước khi ghi. |
| UC15 đọc lại lịch | Màn hình lịch hẹn gọi `LichHenCuaToi` rồi `LichHen.timLichTheoPhamViVaTieuChi` theo tài khoản và vai trò vừa đăng nhập. |

Đối chiếu và bằng chứng chạy ClinicBooking được lưu tại commit `35bce71` trên nhánh lưu trữ cục bộ `archive/clinicbooking-before-restructure`.
