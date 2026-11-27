# Thứ tự triển khai

Thực hiện theo phụ thuộc trong bảng. Nếu repo đã có tính năng, kiểm tra theo tiêu chí của task rồi bổ sung phần thiếu. Mỗi task có đầu ra và bằng chứng riêng. Áp dụng [DESIGN_CONFORMANCE.md](../DESIGN_CONFORMANCE.md) cho lớp và từng nhánh thuộc phạm vi task. Cập nhật [PROGRESS.md](../PROGRESS.md) sau khi kiểm tra.

| Task | Công việc | Phụ thuộc | Mốc |
| --- | --- | --- | --- |
| [T00](T00-bootstrap.md) | Khảo sát repo, thiết lập solution .NET 9 và Compose | — | M1 |
| [T01](T01-data.md) | SQL Server, migration, ràng buộc và dữ liệu demo | T00 | M1 |
| [T02](T02-login.md) | Đăng nhập và phân quyền nền · UC02 | T01 | M1 |
| [T03](T03-lookup.md) | Tra cứu chuyên khoa, bác sĩ, giờ trống · UC05–UC08 | T02 | M1 |
| [T04](T04-work-schedule.md) | Quản lý lịch làm việc · UC09–UC12 | T01, T02 | M1 |
| [T05](T05-booking.md) | Đặt lịch và kiểm tra điều kiện · UC13–UC14 | T03, T04 | M1 |
| [T06](T06-appointments.md) | Xem, tra cứu, đổi và hủy lịch · UC15–UC18 | T05 | M1 |
| [T07](T07-profile.md) | Đăng ký, cập nhật hồ sơ, đổi mật khẩu · UC01, UC03, UC04 | T02 | M2 |
| [T08](T08-catalogs.md) | Quản lý bác sĩ và chuyên khoa · UC25–UC28 | T04, T06 | M2 |
| [T09](T09-account-admin.md) | Quản trị tài khoản và phân quyền · UC22–UC24 | T02, T08 | M2 |
| [T10](T10-reception.md) | Tiếp nhận và ghi Không đến · UC19–UC20 | T06 | M2 |
| [T11](T11-notifications.md) | Thông báo nội bộ và nhắc lịch · UC21, BR10 | T06, T10 | M2 |
| [T12](T12-release.md) | Kiểm tra tích hợp, thiết kế, publish và diễn tập | T00–T11 | M2 |

Với T04, kiểm tra ảnh hưởng của lịch hẹn bằng fixture trên SQL Server thật trước khi có màn hình đặt. Sau T05/T06, chạy lại tình huống đó qua hai vai trò. T05/T06 tạo sự kiện, lịch nhắc và thông báo sự kiện sau commit. T11 bổ sung worker nhắc, quét bù và màn hình xem thông báo.

Khi T00–T06 xong, chạy [kịch bản M1](../DEMO.md#m1--kịch-bản-chấm-điểm) trên bản build Windows trước khi coi demo chính đã sẵn sàng. Nếu đang làm trong môi trường không chạy WinForms, lưu các kết quả kiểm thử đã thực hiện rồi tiếp tục phần code độc lập.
