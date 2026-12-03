# Đối chiếu thiết kế với mã nguồn

## Bản xây lại trong AnTam.sln

Luồng đã chạy trên WinForms gồm đăng nhập quản trị, tạo một ca 12 khung, đăng nhập bệnh nhân, chọn giờ và xác nhận đặt, đăng xuất rồi đăng nhập lại để xem đúng mã lịch. Bản Release dùng database `AnTam_Demo` trên SQL Server Express với 14 bảng và bốn vai trò. Bộ kiểm tra SQL chạy trên database tách riêng từng lần. [Solution và hướng dẫn](../an-tam/README.md) · [Kiểm thử giao diện](../an-tam/UiChecks/Program.cs)

| Bước | Vị trí triển khai |
| --- | --- |
| UC02 đăng nhập và thiết lập phiên | [MainWindow.cs](../an-tam/Desktop/MainWindow.cs) gọi [TaiKhoan và PhienDangNhap](../an-tam/Core/TaiKhoan.cs). |
| UC09–UC10 xem trước và xác nhận tạo ca | [Schedule.cs](../an-tam/Desktop/Schedule.cs) gọi [LichLamViec](../an-tam/Core/LichLamViec.cs) để tạo ca, khung và nhật ký trong cùng giao dịch. |
| UC13–UC14 xác nhận đặt | [Booking.cs](../an-tam/Desktop/Booking.cs) gọi [PhongKham.DatLich và LichHen](../an-tam/Core/LichHen.cs). [DieuKhienDieuKienDat](../an-tam/Core/DieuKhienDieuKienDat.cs) kiểm tra bác sĩ/khoa, ca/khung, chiếm chỗ và giao giờ trước khi ghi. |
| UC15 đọc lại lịch | Màn hình lịch hẹn gọi `LichHenCuaToi` rồi `LichHen.timLichTheoPhamViVaTieuChi` theo tài khoản và vai trò vừa đăng nhập. |

Các mục dưới đây ghi nhận bản `ClinicBooking.sln` trước khi xây lại. Kết quả đối chiếu 123 chữ ký bên dưới thuộc bản đó.

## Đối chiếu với Chương 5 đính kèm

Bản thiết kế hiện hành là `chuong5.docx` ngày 01/12/2026. [Chi tiết 17 lớp](chuong-5.md) đặt trách nhiệm, thuộc tính, chữ ký UML và chữ ký C# cạnh nhau, kèm cấu trúc các kiểu dữ liệu. Bản này gồm mục 5.3. Các số bước UC được đối chiếu riêng với [bảng Chương 4](design-flows.md).

| UC và bước Entity | Kết quả đối chiếu trong ứng dụng |
| --- | --- |
| UC01–07, UC16, UC22–25, UC27 | Đường gọi hiện có đã khớp. UC01 truyền đối tượng tài khoản vừa tạo sang bước tạo hồ sơ trong cùng giao dịch. UC16 giới hạn tra cứu cho nhân viên. UC22–25 và UC27 kiểm tra lại quyền và dữ liệu trước khi ghi. |
| UC08 · 1.1.1–1.1.2 | Màn hình giờ trống lấy ca trong ngày và danh sách lịch còn chiếm chỗ. Bộ lọc sử dụng trạng thái bác sĩ, chuyên khoa, ca và khung cùng thời lượng 20 phút. |
| UC09 · 1.1.1–1.1.2, UC15 · 1.1.1–1.1.2 | `TaiKhoan.xacDinhPhamViTheoVaiTro` trả phạm vi bệnh nhân, bác sĩ hoặc nhân viên. UC09 hiển thị các quy tắc giao với khoảng ngày chọn. |
| UC10 · 5.1.5, 7.1.1, UC11 · 1.1.1–1.1.2, 2.1.5–2.1.6, 4.1.1, UC12 · 1.1.1, 2.1.2, 4.1.1 | Màn hình dùng kết quả đọc để hiển thị ca, khung và lịch liên quan khi chọn thao tác. `LichHen` trả các tham chiếu trong phạm vi phương án. Khi đóng, chỉ các lịch đang chiếm khung cản trở thao tác. Khi dịch hoặc xóa khung, cả tham chiếu lịch sử cũng cản trở. Khi xác nhận, `LichLamViec` kiểm tra đúng loại phương án và đọc lại dữ liệu trong giao dịch. |
| UC13 · 6.1.1–6.1.3, UC14 · 1.1–1.4, UC17 · 4.1.1–4.1.2, UC18 · 4.1.1–4.1.2 | Đặt và đổi cùng dùng UC14 khi lập đề xuất và khi lưu. Hai phương thức của `LichHen` trả giá trị Boolean cho chiếm khung và giao giờ. Đổi loại trừ chính lịch đang sửa. Các phương thức của `ThongBao` lập nội dung và cập nhật nhắc theo sự kiện trong giao dịch. Sau commit, ứng dụng ghi thông báo vào hộp thư. Worker có thể phát lại từ sự kiện nếu lần ghi hộp thư thất bại. |
| UC19, UC20 · 1.1.1 và 2.1.2 | Controller đọc lại trạng thái, bệnh nhân, bác sĩ và giờ của lịch trong giao dịch. `LichHen` xử lý mốc kết thúc và trả trạng thái hiện hành khi lặp lại thao tác thành công. |
| UC21 · 1.1.2 | Hai ngày lọc tùy chọn đi từ `ManHinhThongBao` qua `DieuKhienThongBao` tới `ThongBao.layThongBaoTheoChuSoHuuVaThoiGian`. SQL lọc theo chủ sở hữu và hai biên UTC của các ngày địa phương. Bỏ cả hai ngày sẽ hiển thị toàn bộ hộp thư của bệnh nhân. |
| UC26 · 2.1.1–2.1.3 và 4.1.1, UC28 · 2.1.2–2.1.4 và 4.1.1 | Màn hình gửi bản đã mở cùng dữ liệu đề xuất. Khi xác nhận, phương thức trên `BacSi` hoặc `ChuyenKhoa` kiểm tra lại đề xuất, áp dụng thay đổi, ngừng quy tắc nếu cần và ghi người thực hiện. Phạm vi ảnh hưởng gồm cả khung trước và sau của các sự kiện đổi lịch. |

Để kiểm tra trên bản báo cáo khác cùng định dạng, truyền đường dẫn DOCX cho `dotnet run --project tests/ClinicBooking.DesignChecks -- "<đường dẫn DOCX>"`. Công cụ đối chiếu bộ ba UC, số bước, lớp/phương thức với bảng luồng trong repo rồi dùng Roslyn kiểm tra đường gọi từ controller. Kiểm thử với SQL Server và các kịch bản WinForms chạy riêng để kiểm tra kết quả nghiệp vụ.

### Chữ ký trên 17 lớp của bản Chương 5 đính kèm

[Bảng 123 chữ ký UML và C#](design-symbols.md#chữ-ký-mục-53-của-chương-5) ghi kiểu tham số, kết quả và bội số của mỗi thao tác. Chỉ mục ở đầu cùng tệp dẫn đến khai báo và nơi gọi. Phép đối chiếu tự động kiểm tra đúng lớp nhận, tên, số lượng và thứ tự tham số, tên tham số, kiểu đã ghi trong báo cáo, tính tùy chọn và kiểu phần tử của tập hợp kết quả.

| Phạm vi | Cách cài đặt các chi tiết kỹ thuật |
| --- | --- |
| UC01 · 2.1.3–2.1.4 | `taoTaiKhoan` nhận mật khẩu, băm trước khi lưu và trả về `TaiKhoan`. `taoHoSoBenhNhan` nhận đối tượng đó, ghi hồ sơ trong cùng giao dịch và trả về `BenhNhan`. |
| UC02 | `PhienDangNhap` nhận dịch vụ cấp phiên trong hàm khởi tạo. `thietLapPhien(TaiKhoan taiKhoan)` trả về `PhienDangNhap` chứa tài khoản và vai trò. Controller dùng vé phiên để thực hiện các yêu cầu sau khi đăng nhập. |
| UC15 · 2.1.2 và UC16 · 2.1.1 | `ChiTietLichHen? layChiTietVaTrangThaiHienTai(LichHen lichHen, PhamViTruyCap phamVi)` dùng mã của đối tượng để tải trạng thái, bệnh nhân, bác sĩ và khung hiện hành. Controller truyền phạm vi của phiên vào phương thức. Entity trả về `null` cho mã lịch không tồn tại hoặc ngoài phạm vi. |
| UC08, UC11–13, UC15–16, UC21, UC26, UC28 | Với tập hợp có dữ liệu để hiển thị, `EntityRows<T>` chứa các đối tượng đúng kiểu và bảng kết quả SQL của cùng lần đọc. Bảng giữ cả thông tin liên kết phục vụ WinForms và kiểm tra lịch sử. Một lịch có thể xuất hiện qua nhiều sự kiện, còn tập hợp `LichHen` có một phần tử cho mỗi mã lịch. |
| Truy vấn và cập nhật dữ liệu | Lớp cơ sở kỹ thuật `StoredEntity` cho phép các đối tượng dùng chung ngữ cảnh đọc hoặc giao dịch ghi do controller mở. Các đối tượng chỉ dùng làm tham số nghiệp vụ có thể tạo bằng mã của chúng. `LichLamViec` nhận trực tiếp ngữ cảnh này trong hàm khởi tạo. |
| Cách biểu diễn giá trị | Ngày dùng `DateOnly`, thời điểm dùng `DateTime`. Tiêu chí, khoảng ngày và khoảng thời gian dùng các kiểu kết quả và tham số liệt kê trong bảng lớp. Các thao tác sửa dùng các kiểu hiện có như `DuLieuSuaTaiKhoan`, `CatalogProposal` và `PhuongAnLich` để kiểm tra lại bản người dùng đã xem. Mã yêu cầu được truyền dưới dạng chuỗi GUID theo định dạng mà ứng dụng lưu trong nhật ký. |

### Tệp đã sửa trong repo

| Thư mục | Tệp |
| --- | --- |
| docs | [chuong-5.md](../docs/chuong-5.md), [design-flows.md](../docs/design-flows.md), [design-symbols.md](../docs/design-symbols.md), [design-to-code.md](../docs/design-to-code.md) |
| rules | [PROGRESS.md](../rules/PROGRESS.md) |
| src/ClinicBooking.Application | [AccountManagement.cs](../src/ClinicBooking.Application/AccountManagement.cs), [Appointments.cs](../src/ClinicBooking.Application/Appointments.cs), [BacSiManagement.cs](../src/ClinicBooking.Application/BacSiManagement.cs), [Booking.cs](../src/ClinicBooking.Application/Booking.cs), [ChuyenKhoaManagement.cs](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs), [Lookup.cs](../src/ClinicBooking.Application/Lookup.cs), [Notifications.cs](../src/ClinicBooking.Application/Notifications.cs), [Profiles.cs](../src/ClinicBooking.Application/Profiles.cs), [Reception.cs](../src/ClinicBooking.Application/Reception.cs), [Schedules.cs](../src/ClinicBooking.Application/Schedules.cs), [Sessions.cs](../src/ClinicBooking.Application/Sessions.cs) |
| src/ClinicBooking.Domain | [AccountManagement.cs](../src/ClinicBooking.Domain/AccountManagement.cs), [Appointments.cs](../src/ClinicBooking.Domain/Appointments.cs), [BacSi.cs](../src/ClinicBooking.Domain/BacSi.cs), [Booking.cs](../src/ClinicBooking.Domain/Booking.cs), [Catalogs.cs](../src/ClinicBooking.Domain/Catalogs.cs), [ChuyenKhoa.cs](../src/ClinicBooking.Domain/ChuyenKhoa.cs), [ClinicData.cs](../src/ClinicBooking.Domain/ClinicData.cs), [HoSoBenhNhan.cs](../src/ClinicBooking.Domain/HoSoBenhNhan.cs), [LichHen.cs](../src/ClinicBooking.Domain/LichHen.cs), [LichLamViec.cs](../src/ClinicBooking.Domain/LichLamViec.cs), [PhienDangNhap.cs](../src/ClinicBooking.Domain/PhienDangNhap.cs), [Profiles.cs](../src/ClinicBooking.Domain/Profiles.cs), [ScheduleEngine.cs](../src/ClinicBooking.Domain/ScheduleEngine.cs), [SuKienLichHen.cs](../src/ClinicBooking.Domain/SuKienLichHen.cs), [TaiKhoan.cs](../src/ClinicBooking.Domain/TaiKhoan.cs), [ThongBao.cs](../src/ClinicBooking.Domain/ThongBao.cs), [WorkSchedule.cs](../src/ClinicBooking.Domain/WorkSchedule.cs) |
| src/ClinicBooking.Infrastructure/Sql | [Appointments.sql](../src/ClinicBooking.Infrastructure/Sql/Appointments.sql), [Booking.sql](../src/ClinicBooking.Infrastructure/Sql/Booking.sql), [Catalog.sql](../src/ClinicBooking.Infrastructure/Sql/Catalog.sql), [Lookup.sql](../src/ClinicBooking.Infrastructure/Sql/Lookup.sql), [Notifications.sql](../src/ClinicBooking.Infrastructure/Sql/Notifications.sql), [Profiles.sql](../src/ClinicBooking.Infrastructure/Sql/Profiles.sql), [Schedules.sql](../src/ClinicBooking.Infrastructure/Sql/Schedules.sql) |
| src/ClinicBooking.Tests | [AccountTests.cs](../src/ClinicBooking.Tests/AccountTests.cs), [AppointmentTests.cs](../src/ClinicBooking.Tests/AppointmentTests.cs), [BookingTests.cs](../src/ClinicBooking.Tests/BookingTests.cs), [CatalogTests.cs](../src/ClinicBooking.Tests/CatalogTests.cs), [GuardMatrixTests.cs](../src/ClinicBooking.Tests/GuardMatrixTests.cs), [NotificationTests.cs](../src/ClinicBooking.Tests/NotificationTests.cs), [ProfileTests.cs](../src/ClinicBooking.Tests/ProfileTests.cs), [ReceptionTests.cs](../src/ClinicBooking.Tests/ReceptionTests.cs), [ScheduleTests.cs](../src/ClinicBooking.Tests/ScheduleTests.cs) |
| src/ClinicBooking.WinForms | [CatalogForms.cs](../src/ClinicBooking.WinForms/CatalogForms.cs), [EntryForm.cs](../src/ClinicBooking.WinForms/EntryForm.cs), [ManHinhLichHen.cs](../src/ClinicBooking.WinForms/ManHinhLichHen.cs), [ManHinhLichLamViec.cs](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs), [ManHinhTaiKhoan.cs](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs), [ManHinhThongBao.cs](../src/ClinicBooking.WinForms/ManHinhThongBao.cs), [ManHinhTiepNhan.cs](../src/ClinicBooking.WinForms/ManHinhTiepNhan.cs), [PersonalForms.cs](../src/ClinicBooking.WinForms/PersonalForms.cs) |
| tests/ClinicBooking.DesignChecks | [Program.cs](../tests/ClinicBooking.DesignChecks/Program.cs) |
| tests/ClinicBooking.WindowsChecks | [Notices.cs](../tests/ClinicBooking.WindowsChecks/Notices.cs), [Performance.cs](../tests/ClinicBooking.WindowsChecks/Performance.cs), [Reception.cs](../tests/ClinicBooking.WindowsChecks/Reception.cs) |

## Nghiệm thu T12

Đối chiếu 42 phần ảnh theo số message, màn hình nhận và mã nhánh chương 3 tại [28 luồng](design-flows.md). [Bảng ký hiệu C#](design-symbols.md) dẫn tới từng khai báo và nơi gọi thật, kể cả các delegate gắn vào WinForms. Bộ kiểm tra Roslyn kiểm tra đúng lớp và hoa/thường cho 14 lớp dữ liệu, 76 thuộc tính, 37 phương thức chương 5 và các phương thức của sơ đồ tuần tự.

Các FK và unique index trong migration 001 bảo vệ đầu liên kết và giới hạn tối đa. Đường ghi `ScheduleEngine.Apply` tạo mẫu khi tạo quy tắc và đủ 12 khung khi tạo ca. `AppointmentHistory.Save` tạo sự kiện đầu cùng lịch hẹn. `GuardMatrixTests.TransactionFaultRollsBackRegistrationScheduleAndBooking` so sánh số bản ghi của 10 bảng trước và sau lỗi đặt tại AddPatient, AddSlot và LogWrite, rồi gửi lại cùng mã yêu cầu. [Kết quả chạy Windows, đo tải và phục hồi](release-verification.md).

## Lớp và dữ liệu

| Nguồn | Thành phần C# | Ràng buộc | File và kiểm thử |
| --- | --- | --- | --- |
| §5.3.1 · `VaiTro` | `maVaiTro`, `tenVaiTro` | VAITRO · PK | [VaiTro.cs](../src/ClinicBooking.Domain/VaiTro.cs), [migration 001](../src/ClinicBooking.DbTool/Sql/001-schema.sql) |
| §5.3.2 · `TaiKhoan` | `maTaiKhoan`, `maVaiTro`, `tenDangNhap`, `matKhauBam`, `tenHienThi`, `email`, `soDienThoai`, `dangHoatDong` | TAIKHOAN · PK, FK VaiTro | [TaiKhoan.cs](../src/ClinicBooking.Domain/TaiKhoan.cs), [migration 001](../src/ClinicBooking.DbTool/Sql/001-schema.sql) |
| §5.3.3 · `BenhNhan` | `maBenhNhan`, `maTaiKhoan`, `hoTen`, `ngaySinh` | BENHNHAN · PK, FK TaiKhoan | [BenhNhan.cs](../src/ClinicBooking.Domain/BenhNhan.cs), [migration 001](../src/ClinicBooking.DbTool/Sql/001-schema.sql) |
| §5.3.4 · `ChuyenKhoa` | `maChuyenKhoa`, `tenChuyenKhoa`, `moTa`, `dangHoatDong` | CHUYENKHOA · PK | [ChuyenKhoa.cs](../src/ClinicBooking.Domain/ChuyenKhoa.cs), [migration 001](../src/ClinicBooking.DbTool/Sql/001-schema.sql) |
| §5.3.5 · `BacSi` | `maBacSi`, `maChuyenKhoa`, `maTaiKhoan`, `hoTen`, `gioiThieu`, `dangHoatDong` | BACSI · PK, FK ChuyenKhoa, TaiKhoan | [BacSi.cs](../src/ClinicBooking.Domain/BacSi.cs), [migration 001](../src/ClinicBooking.DbTool/Sql/001-schema.sql) |
| §5.3.6 · `QuyTacLich` | `maQuyTac`, `maBacSi`, `tuNgay`, `denNgay`, `dangApDung` | QUYTACLICH · PK, FK BacSi | [QuyTacLich.cs](../src/ClinicBooking.Domain/QuyTacLich.cs), [migration 001](../src/ClinicBooking.DbTool/Sql/001-schema.sql) |
| §5.3.7 · `MauLapTuan` | `maQuyTac`, `thuTrongTuan`, `maCa` | MAULAPTUAN · PK, FK QuyTacLich | [MauLapTuan.cs](../src/ClinicBooking.Domain/MauLapTuan.cs), [migration 001](../src/ClinicBooking.DbTool/Sql/001-schema.sql) |
| §5.3.8 · `CaTheoNgay` | `maCaNgay`, `maBacSi`, `maQuyTacNguon`, `ngayLamViec`, `maCa`, `batDau`, `ketThuc`, `dangMo`, `daChinhRieng` | CATHEONGAY · PK, FK BacSi | [CaTheoNgay.cs](../src/ClinicBooking.Domain/CaTheoNgay.cs), [migration 001](../src/ClinicBooking.DbTool/Sql/001-schema.sql) |
| §5.3.9 · `KhungGio` | `maKhungGio`, `maCaNgay`, `batDau`, `ketThuc`, `dangMo` | KHUNGGIO · PK, FK CaTheoNgay | [KhungGio.cs](../src/ClinicBooking.Domain/KhungGio.cs), [migration 001](../src/ClinicBooking.DbTool/Sql/001-schema.sql) |
| §5.3.10 · `LichHen` | `maLichHen`, `maBenhNhan`, `maKhungGio`, `trangThai` | LICHHEN · PK, FK BenhNhan, KhungGio | [LichHen.cs](../src/ClinicBooking.Domain/LichHen.cs), [migration 001](../src/ClinicBooking.DbTool/Sql/001-schema.sql) |
| §5.3.11 · `SuKienLichHen` | `maSuKien`, `maLichHen`, `maTaiKhoan`, `loaiSuKien`, `thoiDiem`, `trangThaiTruoc`, `trangThaiSau`, `maKhungGioTruoc`, `maKhungGioSau`, `lyDo` | SUKIENLICHHEN · PK, FK LichHen, TaiKhoan, KhungGio | [SuKienLichHen.cs](../src/ClinicBooking.Domain/SuKienLichHen.cs), [migration 001](../src/ClinicBooking.DbTool/Sql/001-schema.sql) |
| §5.3.12 · `LichNhac` | `maSuKien`, `thoiDiemNhac`, `trangThaiNhac` | LICHNHAC · PK, FK SuKienLichHen | [LichNhac.cs](../src/ClinicBooking.Domain/LichNhac.cs), [migration 001](../src/ClinicBooking.DbTool/Sql/001-schema.sql) |
| §5.3.13 · `ThongBao` | `maThongBao`, `maSuKien`, `loaiThongBao`, `noiDung`, `thoiDiemTao` | THONGBAO · PK, FK SuKienLichHen | [ThongBao.cs](../src/ClinicBooking.Domain/ThongBao.cs), [migration 001](../src/ClinicBooking.DbTool/Sql/001-schema.sql) |
| §5.3.14 · `NhatKyThaoTac` | `maNhatKy`, `maTaiKhoan`, `thaoTac`, `thoiDiem`, `loaiDoiTuong`, `maDoiTuong`, `chiTiet`, `maYeuCau` | NHATKYTHAOTAC · PK, FK TaiKhoan | [NhatKyThaoTac.cs](../src/ClinicBooking.Domain/NhatKyThaoTac.cs), [migration 001](../src/ClinicBooking.DbTool/Sql/001-schema.sql) |

## Thông điệp và nhánh

T03 · Build 0 lỗi/cảnh báo, SQL/xUnit 8/8. `LookupTests.StaleCatalogSelectionAndMissingIntroduction` đạt trên SQL thật. Windows `Test-LoginWindows.ps1 -Lookup` đi từ chọn chuyên khoa tới form khung giờ.

T01 · `scripts/Start-Demo.ps1 -IntegrationTest` trên SQL Server 2022, sau hai lần migrate và seed. Build 0 lỗi/cảnh báo, 5/5 test đạt. `DataTests` kiểm tra salt/hash, FK bệnh nhân, UQ hồ sơ, filtered index hai trạng thái chiếm, tham chiếu sau hủy, quyền runtime và rollback. Quan hệ ca–quy tắc nguồn có FK ghép cùng bác sĩ. Bội số tối thiểu của nhóm nhiều bản ghi được kiểm tra tiếp theo đường ghi ở task nghiệp vụ.

| UC và phần ảnh | Guard và kết quả | Đường gọi | Kiểm thử |
| --- | --- | --- | --- |
| UC21, ảnh 38–39 | Chủ sở hữu được đọc nội dung lịch sử, mở UC15 để đọc trạng thái hiện hành. Sai chủ bị từ chối trước khi trả nội dung. | `ManHinhThongBao` → `DieuKhienThongBao` → `ThongBao.cs` | NotificationTests, Windows T11 |
| BR10, D04 | Ghi thông báo sau commit, quét bù lúc khởi động và mỗi 15 giây. Đến hạn đọc lại sự kiện, lịch và khung trong cùng transaction. | `NotificationWorker` → `NotificationDelivery.Scan` → `denHan`, `danhDauDaTaoThongBao` hoặc `ngungNhac` | 18/18 SQL. Hai worker, lỗi sau AddNotice, biên đúng 1 giờ, mở quá muộn. |
| UC19, ảnh 35–36 | Sai bệnh nhân, quyền, ngày hoặc đã hết giờ đều chặn. Hai phiên cùng tiếp nhận trả trạng thái hiện có. | `ManHinhTiepNhan` → `xemLichTiepNhan`, `xacNhanDenKham` → `kiemTraQuyenTrangThaiNgayVaGio` → `tiepNhanNeuVanDuDieuKien` → `tiepNhan` | ReceptionTests, Windows T10 |
| UC20, ảnh 37 | Từ đúng giờ kết thúc, giữ trạng thái cuối và một sự kiện. | `xemLichQuaGio` → `layTrangThaiVaGioKetThuc`, `ghiNhanKhongDen` → `kiemTraQuyenThoiDiemVaTrangThai` → `ghiKhongDenNeuVanDuDieuKien` | Build 0 lỗi, 17/17 SQL, UI nhân viên xử lý cả hai lịch. |
| UC22, ảnh 40–41 | Vai trò nội bộ, trùng tên, liên kết bác sĩ độc quyền | `ManHinhTaiKhoan` → `deXuatCapTaiKhoan`, `xacNhanCapTaiKhoan` → `capTaiKhoanVaGanVaiTro` | AccountTests, Windows T09 |
| UC23–24, ảnh 42–45 | Kiểm tra dữ liệu vừa sửa, quyền hiện tại, bác sĩ liên kết và quản trị viên cuối ngay trong giao dịch | `Application/AccountManagement.cs` → `TaiKhoan.cs`, `BacSi.cs` → `Sql/AccountManagement.sql` | Hai phiên tự hạ quyền, một thành công. 16/16 SQL, build và Windows T09 đạt. |
| UC25–28, ảnh 46–52 | Kiểm tra mã trùng, tên bắt buộc, chuyên khoa hoạt động, lịch ảnh hưởng và dữ liệu thay đổi khi ghi. | `CatalogForms.cs` → `BacSiManagement.cs`, `ChuyenKhoaManagement.cs` → `BacSi.cs`, `ChuyenKhoa.cs`, `LichHen.cs` → `Sql/Catalog.sql` | Build 0 lỗi, 15/15 SQL, WindowsChecks T08 tạo và sửa hai danh mục. |
| UC01 · 1, 2.1–2.1.4 | Sai dữ liệu, trùng định danh, thành công tạo hai bản ghi | `chonDangKy` → `dangKy` → `kiemTraThongTin`, `kiemTraTonTai`, `taoTaiKhoan`, `HoSoBenhNhan.taoHoSoBenhNhan` | `ProfileTests`, WindowsChecks.Profile đạt |
| UC03 · 1.1–3.1.2 | Hồ sơ hiện tại, bỏ thay đổi, sai chủ, cập nhật | `xemHoSoCaNhan`, `layHoSoCaNhan`, `capNhatHoSo`, `kiemTraChuSoHuuVaThongTin`, `capNhatThongTinCaNhan` | SQL và Windows đọc lại tên mới |
| UC04 · 2.1–2.1.3 | Sai mật khẩu cũ, mật khẩu mới vi phạm chính sách, lưu hash | `doiMatKhau`, `kiemTraMatKhauHienTai`, `kiemTraChinhSachMatKhauMoi`, `doiThongTinXacThucAnToan` | Đăng nhập lại bằng mật khẩu mới đạt |
| UC15–16 · danh sách/chi tiết | Lọc theo vai trò và hồ sơ, đọc lại trạng thái, nhiều kết quả cần chọn | `ManHinhLichHen`, `ManHinhTraCuuLichHen` → `xemDanhSachLichHen`, `xemChiTiet` hoặc `traCuuLichHen`, `xemLichDaChon` → `timLichTheoPhamViVaTieuChi`, `timLichTrongPhamViCongViec`, `layChiTietVaTrangThaiHienTai` | `AppointmentTests`, Windows staff tra theo mã, bệnh nhân đọc lại lịch |
| UC17 · hai ảnh 1.1–4.1.2 | Đúng BR06, lý do hỗ trợ, loại chính lịch đang đổi, giữ mã, bảo toàn khi lỗi | `moDoiLich` → `deXuatDoiLich` → `xacNhanDoiLich` → UC14 → `doiLichChuyenChoVaGhiLichSuNeuHopLe` → `doiKhungGio` → `taoThongBaoDoiVaCapNhatNhac` | `ExactTwoHoursAndReceptionCutoffs`, `RescheduleThenCancelReleasesSlotsAndPermitsClosing` |
| UC18 · hai ảnh 1.1–4.1.2 | Từ chối sai quyền/hết hạn, cho phép hủy đã xác nhận, lặp lại không ghi thêm | `moHuyLich`, `deXuatHuyLich`, `xacNhanHuyLich`, `huyNeuDuQuyenVaBR06`, `huy`, `taoThongBaoHuyVaBoNhacChuaGui` | WindowsChecks.M1, SQL/xUnit đạt |
| UC13 · 1–4 | Bệnh nhân dùng hồ sơ mình, nhân viên tìm/chọn đúng hồ sơ, chưa giữ chỗ | `ManHinhDatLich` → `layHoSoBenhNhanDangNhap`/`xacDinhBenhNhan`, `kiemTraBenhNhanDatLich`, UC05–UC08, `xemTomTatDatLich` | `BookingTests` và WindowsChecks.M1 tự đặt và đặt hộ đạt |
| UC13 · tiếp theo 6.1–6.1.3 | Replay trước UC14, từ chối xung đột, commit trước thông báo | `xacNhanDatLich` → `timKetQuaYeuCauDat` → UC14 → `datLichVaChiemChoNeuConHopLe` → `taoXacNhanVaLapNhacTheoBR10` | `ConcurrentBookingAndReplay` hai phiên, 1 lịch, 1 sự kiện/nhắc/thông báo |
| UC14 · 1.1–1.4 | Bác sĩ/khoa, ca/khung, lịch chiếm, giao nhau | `DieuKhienDieuKienDat.kiemTraDieuKienDat` → `kiemTraHoatDongBacSiVaKhoa`, `kiemTraCaTheoNgayVaTrangThaiKhungGio`, `kiemTraLichDangChiemKhungGio`, `kiemTraGiaoNhau` trong cùng giao dịch | `BookingTests` và `AppointmentTests` |
| UC09 · 1.1–1.1.2 | Giới hạn bác sĩ, ca bổ sung, khoảng ngoài quy tắc, chưa có ca | `ManHinhLichLamViec` → `xemLichLamViec` → `TaiKhoan.xacDinhPhamViTheoVaiTro` → `LichLamViec.layQuyTacVaCaTheoNgay` | `ScheduleTests`, Windows đọc 24 khung sau commit |
| UC10 · 5.1.1–5.1.5, tiếp theo 7.1–7.1.1 | Replay, thứ/ngày, trạng thái hoạt động, ca quá khứ/trùng/đóng, hủy hoặc xác nhận | `deXuatTaoLich` → `timKetQuaYeuCau` → `lapPhuongAnTheoQuyUoc` → `kiemTraKhoangNgayHuuHanVaGioCa` → `kiemTraBacSiVaChuyenKhoaHoatDong` → `kiemTraToanBoPhuongAn`. `xacNhanTaoLich` → `taoToanBoNeuConHopLe` dựng lại trong transaction | Windows preview + confirm, test replay và đổi payload đạt |
| UC11 · 1.1–2.1.6, tiếp theo 4.1–4.1.1 | Định kỳ, một ngày, gia hạn, mở lại, giữ lịch sử, từ chối khi dữ liệu thay đổi | `xemLichCanDieuChinh`, `deXuatDieuChinh` → `lapPhuongAnDinhKy`, `lapPhuongAnMotNgay`, `lapPhuongAnGiaHan` hoặc `lapPhuongAnMoLai` → `kiemTraPhamViTrangThaiVaChongLan` → `xacDinhLichBiAnhHuong`. `xacNhanDieuChinh` → `apDungToanBoNeuConHopLe` | `ScheduleTests.PreviewReplayAdjustmentAndAtomicConflict` đạt |
| UC12 · 1.1–2.1.2, tiếp theo 4.1–4.1.1 | Lý do bắt buộc, ca chưa bắt đầu, trạng thái mở, lịch bị ảnh hưởng, rollback | `xemCaVaKhungGioTheoNgay` → `layCaKhungGioVaTrangThai`. `deNghiDong` → `kiemTraPhamViThoiDiemVaTrangThai`, `layLichDangChiemTrongPhamVi`; `xacNhanDongKhungGio` → `dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng` | `ScheduleTests.NewAppointmentAfterPreviewPreventsClosingEntireShift` đạt |
| UC05 · 1.1–3.1.2 | Tải, lọc, danh sách trống, kiểm tra lại khi chọn | `ManHinhChuyenKhoa` → `moTraCuu`/`traCuu`/`chonChuyenKhoa` → `layChuyenKhoaHoatDong`, `timChuyenKhoaHoatDong`, `kiemTraTrangThaiHienTai`, `ghiNhanLuaChonChuyenKhoa` | `LookupTests`, Windows UC05→08 đạt |
| UC06 · 1.1–3.1.3 | Hai danh mục hoạt động, tìm theo khoa, từ chối bác sĩ/khoa hết hiệu lực | `ManHinhTraCuuBacSi` → `moTraCuu`, `timBacSi`, `chonBacSi` → `layChuyenKhoaHoatDong`, `layBacSiHoatDong`, `timBacSiTheoChuyenKhoa`, `layTrangThaiHienTai`, `kiemTraHoatDong`, `ghiNhanLuaChonBacSi` | `LookupTests`, UI chọn dòng trên Windows |
| UC07 · 1.1–1.1.4 | Chỉ công bố họ tên/khoa khi thiếu giới thiệu | `ManHinhThongTinBacSi` → `xemThongTinBacSi` → `layThongTinCongKhai`, `layThongTinChuyenKhoa`, `chiLayThongTinDaCongBo` hoặc `tongHopThongTinCongKhai` | Nhánh đủ giới thiệu đạt qua SQL và Windows |
| UC08 · 1.1–1.1.3 | Ca/khung mở, chưa bắt đầu, loại lịch chiếm chỗ, danh sách rỗng | `ManHinhKhungGio` → `xemKhungGio` → `layCaVaTrangThaiTheoNgay`, `layLichHenConHieuLuc`, `locKhungTrongDangMoChuaBatDau` | `LookupTests` trả 12 khung ca, ngày quá khứ trống, bác sĩ bị từ chối |
| UC02 · §4.2.1 · 2.1, 2.1.1 | Sai thông tin trả lỗi chung, đúng mật khẩu mới xét khóa | `ManHinhDangNhap.submit.Click` → `DieuKhienDangNhap.dangNhap` → `TaiKhoan.xacThucVaKiemTraTrangThai` → `AccountByLogin` | `LoginTests` chạy SQL thật, đạt |
| UC02 · 2.1.2 | Tài khoản hoạt động có phiên theo vai trò, thoát trả về đăng nhập | `PhienDangNhap.thietLapPhien`, `SessionRegistry.Require/SignOut`, `MainForm` | `Test-LoginWindows.ps1` đăng nhập và đăng xuất đủ bốn vai trò. `LoginTests` thử hết hạn, khóa và truy cập sai quyền |

## Hạ tầng T00

Windows x64, SDK 9.0.102. `dotnet restore ClinicBooking.sln`, `dotnet build --no-restore -m:1` đạt, `dotnet test --no-build -m:1` đạt 1/1. Smoke test chạy EXE, chờ input idle và kiểm tra main window handle. SQL Server 2022 Developer healthy ở loopback 14331, digest `sha256:4402d880dd4c34bfa7d8705e56a86cd6c88da80a1f6bbbe741f999e76264a090`. Đã chạy init.sql trong container.

`ClinicBooking.sln` gồm sáu project trong `src/`. `Program.Main` khởi động WinForms trên Windows. `Infrastructure/Database.cs` tách cấu hình runtime khỏi quản trị. `ConfigurationTests` thử lỗi thiếu cấu hình.
