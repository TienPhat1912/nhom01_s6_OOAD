# Kiến trúc triển khai

## Solution mặc định

| Project | Trách nhiệm | Tham chiếu |
| --- | --- | --- |
| `ClinicBooking.Domain` | Entity, kiểu trạng thái, khoảng thời gian và quy tắc nội tại. | Thư viện .NET |
| `ClinicBooking.Application` | Control theo cụm use case, kiểm tra phiên/quyền, điều phối giao dịch, request/result model và giao diện lưu dữ liệu cần thiết. | Domain |
| `ClinicBooking.Infrastructure` | SQL Server với Microsoft.Data.SqlClient, truy vấn tham số, giao dịch, migration và hash mật khẩu. | Application, Domain |
| `ClinicBooking.WinForms` | Form/UserControl, điều hướng và ghép dependency tại `Program.cs`. | Application. Infrastructure chỉ tại phần ghép dependency. |
| `ClinicBooking.DbTool` | Console chạy migration và seed theo lệnh riêng, lấy chuỗi kết nối từ cấu hình quản trị cục bộ. | Infrastructure |
| `ClinicBooking.Tests` | Kiểm thử quy tắc, use case và DB thật, gồm nhiều kết nối. | Domain, Application, Infrastructure |

WinForms dùng SDK-style project, `net9.0-windows`, `UseWindowsForms=true` và `OutputType=WinExe`. Projects còn lại dùng `net9.0`. Đặt code Designer và xử lý event trong các partial phù hợp. Ghép dependency tại entry point, truyền control nghiệp vụ vào form. Giữ truy vấn và tác vụ có thể chờ khóa DB ngoài UI thread; quản lý đóng form, vô hiệu hóa nút trong lúc xử lý và cập nhật kết quả trên UI thread.

Trong UC13, event xác nhận gọi `xacNhanDatLich()` trên Control đặt lịch. Control kiểm tra phiên, xác định bệnh nhân, mở transaction và gọi `kiemTraDieuKienDat(...)` theo UC14 bằng cùng connection/transaction. Khi ghi lịch, sự kiện, lần nhắc nếu có và mã yêu cầu thành công, commit rồi trả mã lịch để form hiển thị. Worker thông báo đọc sự kiện đã commit.

## Lưu dữ liệu

Ánh xạ 14 nhóm dữ liệu theo §6.3. Giữ đầy đủ PK/FK/UQ, NULL, ràng buộc và dữ liệu truy vết. Dùng `nvarchar` cho chuỗi tiếng Việt, `bit` cho cờ, `date` cho ngày và `datetime2` theo quy ước UTC cho thời điểm. Dùng migration để bảo toàn dữ liệu khi nâng cấp, giữ tên bảng nguồn hoặc ghi ánh xạ rõ.

| Nhóm | Bảng |
| --- | --- |
| Danh tính | VAITRO, TAIKHOAN, BENHNHAN |
| Danh mục | CHUYENKHOA, BACSI |
| Lịch làm việc | QUYTACLICH, MAULAPTUAN, CATHEONGAY, KHUNGGIO |
| Lịch hẹn | LICHHEN, SUKIENLICHHEN |
| Nhắc, thông báo, nhật ký | LICHNHAC, THONGBAO, NHATKYTHAOTAC |

- Chuẩn hóa tên đăng nhập trước khi tra cứu/ghi và áp UQ trên giá trị chuẩn hóa. Bảo toàn UQ liên kết bệnh nhân–tài khoản và bác sĩ–tài khoản khi có. Khai báo PK, FK, CHECK và unique index trong migration. Giữ liên kết lịch sử với FK hạn chế xóa.
- Dùng UQ ca `(MaBacSi, NgayLamViec, MaCa)`, UQ khung `(MaCaNgay, BatDau)` và unique index có điều kiện trên `LICHHEN.MaKhungGio` với hai trạng thái chiếm chỗ. Suy ra tình trạng chiếm từ lịch đang có hiệu lực; cột mở/đóng vẫn thuộc ca và khung giờ.
- Dùng biểu diễn nhất quán cho thời gian UTC và kiểu ngày riêng cho ngày khám Việt Nam. Dùng `TimeProvider` hoặc hợp đồng đồng hồ tương đương. Định dạng theo giờ Việt Nam trên form, thống nhất khi đo biên ngày.
- Với SQL Server, mở `SqlTransaction` ở isolation `ReadCommitted` và lấy khóa nghiệp vụ bằng `sys.sp_getapplock` trước khi đọc điều kiện. Dùng cùng `@Resource = N'ClinicBooking.Write'`, `@LockMode = N'Exclusive'`, `@LockOwner = N'Transaction'` và `@DbPrincipal = N'public'` trên database ứng dụng cho các thao tác có thể xung đột. Đặt timeout hữu hạn. Chỉ tiếp tục khi mã trả về không âm. Rollback khi không lấy được khóa. Các thao tác đặt/đổi/hủy, tiếp nhận, sửa lịch, đổi vai trò và ngừng hoạt động dữ liệu nền đi qua cơ chế chung. Worker nhắc cùng tuân theo khi cập nhật dữ liệu phụ thuộc trạng thái lịch. Giữ giao dịch ngắn.
- Preview chỉ tính phương án. Khi xác nhận, dựng lại và so với dữ liệu/phương án đã xác nhận bằng version hoặc snapshot thích hợp trong cùng giao dịch. Trả xung đột nếu có thay đổi làm kết quả khác, và cho phép preview lại.
- Xử lý lock timeout, deadlock và vi phạm unique index theo hợp đồng kết quả nghiệp vụ. Khi thử lại thao tác an toàn, thực hiện lại toàn giao dịch có kiểm tra điều kiện, giới hạn số lần thử và dùng cùng mã yêu cầu. Khi kết quả commit chưa rõ, tra cứu bằng mã yêu cầu trước khi tạo hành động mới. Gắn mỗi câu lệnh với transaction tương ứng.
- Lưu mã yêu cầu, payload chuẩn hóa cần đối chiếu và mã kết quả trong nhật ký cùng commit. Giữ UQ `(MaTaiKhoan, ThaoTac, MaYeuCau)` khi có mã. Cùng khóa và nội dung trả lại kết quả gốc, khác nội dung báo xung đột. Xác thực và kiểm tra quyền trước khi trả dữ liệu replay.
- DB mặc định là `ClinicBooking` trên SQL Server từ [compose.yaml](compose.yaml). WinForms dùng login runtime giới hạn qua `CLINICBOOKING_SQLSERVER`. Công cụ DbTool dùng `CLINICBOOKING_SQLSERVER_ADMIN` cho migration/seed và chạy sau khi server healthy. Quản lý đường kết nối, sao lưu .bak và volume theo [DEPLOYMENT.md](DEPLOYMENT.md). Dùng database riêng cho kiểm thử và dữ liệu giả lập.

## Ánh xạ Boundary Control Entity

Hiện thực các loại dữ liệu và hành vi trong [CLASS_MAP.md](CLASS_MAP.md), rồi rà từng lời gọi và kết quả theo [DESIGN_CONFORMANCE.md](DESIGN_CONFORMANCE.md).

Các lớp được ghi trong Sequence Diagram là vai trò phân tích. Ví dụ nhóm UC09–UC12 có `ManHinhLichLamViec`, `DieuKhienLichLamViec` và lifeline `LichLamViec`. Form/module WinForms áp vai trò Boundary và Control điều phối nghiệp vụ. Thành phần C# `LichLamViec` hiện thực lifeline tổng hợp, dùng các lớp `QuyTacLich`, `MauLapTuan`, `CaTheoNgay`, `KhungGio` và bốn bảng tương ứng của chương 6. Dùng `LichHen` để kiểm tra chiếm chỗ và ảnh hưởng. Ghi phương thức thật vào bản đối chiếu khi có code.
