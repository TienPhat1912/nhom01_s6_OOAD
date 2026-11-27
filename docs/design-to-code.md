# Đối chiếu thiết kế với mã nguồn

## Ba entity bổ sung khi đối chiếu Chương 4 với Chương 5

Ba lifeline dưới đây có nhãn `«entity»` trong sơ đồ tuần tự. Mỗi lớp hiện có một file cùng tên trong `ClinicBooking.Domain`. Cả ba là `static class`. Khi mô tả bằng UML, có thể gạch chân tên các phương thức tĩnh.

| Lớp | Use case | Phương thức và dữ liệu liên quan |
| --- | --- | --- |
| [HoSoBenhNhan](../src/ClinicBooking.Domain/HoSoBenhNhan.cs) | UC01 | `taoHoSoBenhNhan` ghi vào bảng `BENHNHAN` với mã tài khoản vừa tạo, trả về mã bệnh nhân trong cùng giao dịch đăng ký. |
| [PhienDangNhap](../src/ClinicBooking.Domain/PhienDangNhap.cs) | UC02 | `thietLapPhien` nhận tài khoản đã xác thực cùng `ISessionIssuer` và trả về `SessionTicket`. `SessionRegistry` trong Application cấp và lưu phiên trong bộ nhớ, kiểm tra hạn và thu hồi khi đăng xuất. |
| [LichLamViec](../src/ClinicBooking.Domain/LichLamViec.cs) | UC08–UC12, UC14 | Nhận các lời gọi đọc và xử lý lịch làm việc, chẳng hạn `layQuyTacVaCaTheoNgay`. Dữ liệu lịch nằm trong `QUYTACLICH`, `MAULAPTUAN`, `CATHEONGAY` và `KHUNGGIO`. |

Để tra các phương thức cần thể hiện cho từng lớp, xem [các thông điệp theo thứ tự từng UC](design-flows.md) và [khai báo cùng nơi gọi trong C#](design-symbols.md).

## Phương thức của 14 lớp trong mục 5.3 của báo cáo

Mỗi lớp dữ liệu Chương 5 có một khai báo duy nhất trong file mang tên lớp ở `src/ClinicBooking.Domain/`. Ngay sau các thuộc tính là các phương thức theo thứ tự mục 5.3, tiếp đến là các phương thức của sơ đồ tuần tự. Lớp tổng hợp lịch làm việc của Chương 4 nằm trong [LichLamViec.cs](../src/ClinicBooking.Domain/LichLamViec.cs).

Bảng sau giữ thứ tự của [báo cáo gốc, mục 5.3](../rules/references/S6_Nhom01_Lan04.docx). Cột khai báo trỏ đến dòng định nghĩa của chính phương thức. Cột nơi dùng trỏ đến mã ứng dụng gọi hoặc truyền phương thức làm delegate.

| Mục | Lớp | Phương thức | Khai báo trong Domain | Nơi dùng |
| --- | --- | --- | --- | --- |
| 5.3.1 | `VaiTro` | `khopMa` | [VaiTro.cs L8](../src/ClinicBooking.Domain/VaiTro.cs#L8) | [Sessions.cs L42](../src/ClinicBooking.Application/Sessions.cs#L42) |
| 5.3.2 | `TaiKhoan` | `capNhatLienHe` | [TaiKhoan.cs L17](../src/ClinicBooking.Domain/TaiKhoan.cs#L17) | [TaiKhoan.cs L107](../src/ClinicBooking.Domain/TaiKhoan.cs#L107) |
| 5.3.2 | `TaiKhoan` | `doiMatKhau` | [TaiKhoan.cs L23](../src/ClinicBooking.Domain/TaiKhoan.cs#L23) | [TaiKhoan.cs L117](../src/ClinicBooking.Domain/TaiKhoan.cs#L117) |
| 5.3.2 | `TaiKhoan` | `ganVaiTro` | [TaiKhoan.cs L25](../src/ClinicBooking.Domain/TaiKhoan.cs#L25) | [TaiKhoan.cs L33](../src/ClinicBooking.Domain/TaiKhoan.cs#L33), [TaiKhoan.cs L74](../src/ClinicBooking.Domain/TaiKhoan.cs#L74) |
| 5.3.2 | `TaiKhoan` | `ngungHoatDong` | [TaiKhoan.cs L27](../src/ClinicBooking.Domain/TaiKhoan.cs#L27) | [TaiKhoan.cs L57](../src/ClinicBooking.Domain/TaiKhoan.cs#L57) |
| 5.3.3 | `BenhNhan` | `capNhatHoTen` | [BenhNhan.cs L10](../src/ClinicBooking.Domain/BenhNhan.cs#L10) | [TaiKhoan.cs L108](../src/ClinicBooking.Domain/TaiKhoan.cs#L108) |
| 5.3.3 | `BenhNhan` | `capNhatNgaySinh` | [BenhNhan.cs L12](../src/ClinicBooking.Domain/BenhNhan.cs#L12) | [TaiKhoan.cs L108](../src/ClinicBooking.Domain/TaiKhoan.cs#L108) |
| 5.3.4 | `ChuyenKhoa` | `capNhatThongTin` | [ChuyenKhoa.cs L12](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L12) | [ChuyenKhoa.cs L35](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L35) |
| 5.3.4 | `ChuyenKhoa` | `ngungHoatDong` | [ChuyenKhoa.cs L14](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L14) | [ChuyenKhoa.cs L35](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L35) |
| 5.3.5 | `BacSi` | `capNhatGioiThieu` | [BacSi.cs L14](../src/ClinicBooking.Domain/BacSi.cs#L14) | [BacSi.cs L63](../src/ClinicBooking.Domain/BacSi.cs#L63) |
| 5.3.5 | `BacSi` | `chuyenChuyenKhoa` | [BacSi.cs L16](../src/ClinicBooking.Domain/BacSi.cs#L16) | [BacSi.cs L63](../src/ClinicBooking.Domain/BacSi.cs#L63) |
| 5.3.5 | `BacSi` | `ngungHoatDong` | [BacSi.cs L18](../src/ClinicBooking.Domain/BacSi.cs#L18) | [BacSi.cs L64](../src/ClinicBooking.Domain/BacSi.cs#L64) |
| 5.3.6 | `QuyTacLich` | `khopNgay` | [QuyTacLich.cs L11](../src/ClinicBooking.Domain/QuyTacLich.cs#L11) | [ScheduleEngine.cs L45](../src/ClinicBooking.Domain/ScheduleEngine.cs#L45) |
| 5.3.6 | `QuyTacLich` | `themMauLap` | [QuyTacLich.cs L13](../src/ClinicBooking.Domain/QuyTacLich.cs#L13) | [ScheduleEngine.cs L258](../src/ClinicBooking.Domain/ScheduleEngine.cs#L258) |
| 5.3.6 | `QuyTacLich` | `giaHan` | [QuyTacLich.cs L20](../src/ClinicBooking.Domain/QuyTacLich.cs#L20) | [ScheduleEngine.cs L242](../src/ClinicBooking.Domain/ScheduleEngine.cs#L242) |
| 5.3.6 | `QuyTacLich` | `ngungApDung` | [QuyTacLich.cs L26](../src/ClinicBooking.Domain/QuyTacLich.cs#L26) | [ScheduleEngine.cs L250](../src/ClinicBooking.Domain/ScheduleEngine.cs#L250) |
| 5.3.7 | `MauLapTuan` | `khop` | [MauLapTuan.cs L9](../src/ClinicBooking.Domain/MauLapTuan.cs#L9) | [ScheduleEngine.cs L97](../src/ClinicBooking.Domain/ScheduleEngine.cs#L97) |
| 5.3.8 | `CaTheoNgay` | `themKhungGio` | [CaTheoNgay.cs L15](../src/ClinicBooking.Domain/CaTheoNgay.cs#L15) | [ScheduleEngine.cs L273](../src/ClinicBooking.Domain/ScheduleEngine.cs#L273) |
| 5.3.8 | `CaTheoNgay` | `dong` | [CaTheoNgay.cs L22](../src/ClinicBooking.Domain/CaTheoNgay.cs#L22) | [ScheduleEngine.cs L285](../src/ClinicBooking.Domain/ScheduleEngine.cs#L285) |
| 5.3.8 | `CaTheoNgay` | `moLai` | [CaTheoNgay.cs L24](../src/ClinicBooking.Domain/CaTheoNgay.cs#L24) | [ScheduleEngine.cs L285](../src/ClinicBooking.Domain/ScheduleEngine.cs#L285) |
| 5.3.8 | `CaTheoNgay` | `danhDauChinhRieng` | [CaTheoNgay.cs L26](../src/ClinicBooking.Domain/CaTheoNgay.cs#L26) | [ScheduleEngine.cs L284](../src/ClinicBooking.Domain/ScheduleEngine.cs#L284) |
| 5.3.9 | `KhungGio` | `chuaBatDau` | [KhungGio.cs L11](../src/ClinicBooking.Domain/KhungGio.cs#L11) | [LichHen.cs L54](../src/ClinicBooking.Domain/LichHen.cs#L54), [LichHen.cs L85](../src/ClinicBooking.Domain/LichHen.cs#L85), [LichLamViec.cs L52](../src/ClinicBooking.Domain/LichLamViec.cs#L52), [Lookup.cs L69](../src/ClinicBooking.Application/Lookup.cs#L69) |
| 5.3.9 | `KhungGio` | `dong` | [KhungGio.cs L13](../src/ClinicBooking.Domain/KhungGio.cs#L13) | [ScheduleEngine.cs L290](../src/ClinicBooking.Domain/ScheduleEngine.cs#L290) |
| 5.3.9 | `KhungGio` | `moLai` | [KhungGio.cs L15](../src/ClinicBooking.Domain/KhungGio.cs#L15) | [ScheduleEngine.cs L290](../src/ClinicBooking.Domain/ScheduleEngine.cs#L290) |
| 5.3.10 | `LichHen` | `coTheDoiHuy` | [LichHen.cs L12](../src/ClinicBooking.Domain/LichHen.cs#L12) | [LichHen.cs L54](../src/ClinicBooking.Domain/LichHen.cs#L54), [LichHen.cs L63](../src/ClinicBooking.Domain/LichHen.cs#L63), [Appointments.cs L26](../src/ClinicBooking.Application/Appointments.cs#L26), [Appointments.cs L41](../src/ClinicBooking.Application/Appointments.cs#L41), [ManHinhLichHen.cs L92](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L92) |
| 5.3.10 | `LichHen` | `doiKhungGio` | [LichHen.cs L15](../src/ClinicBooking.Domain/LichHen.cs#L15) | [LichHen.cs L55](../src/ClinicBooking.Domain/LichHen.cs#L55) |
| 5.3.10 | `LichHen` | `huy` | [LichHen.cs L21](../src/ClinicBooking.Domain/LichHen.cs#L21) | [LichHen.cs L64](../src/ClinicBooking.Domain/LichHen.cs#L64) |
| 5.3.10 | `LichHen` | `tiepNhan` | [LichHen.cs L27](../src/ClinicBooking.Domain/LichHen.cs#L27) | [LichHen.cs L106](../src/ClinicBooking.Domain/LichHen.cs#L106), [Reception.cs L13](../src/ClinicBooking.Application/Reception.cs#L13) |
| 5.3.10 | `LichHen` | `ghiNhanKhongDen` | [LichHen.cs L34](../src/ClinicBooking.Domain/LichHen.cs#L34) | [LichHen.cs L113](../src/ClinicBooking.Domain/LichHen.cs#L113), [Reception.cs L20](../src/ClinicBooking.Application/Reception.cs#L20) |
| 5.3.11 | `SuKienLichHen` | `tao` | [SuKienLichHen.cs L16](../src/ClinicBooking.Domain/SuKienLichHen.cs#L16) | [Booking.cs L13](../src/ClinicBooking.Domain/Booking.cs#L13) |
| 5.3.11 | `SuKienLichHen` | `laThayDoiKhungGio` | [SuKienLichHen.cs L21](../src/ClinicBooking.Domain/SuKienLichHen.cs#L21) | [Booking.cs L19](../src/ClinicBooking.Domain/Booking.cs#L19) |
| 5.3.12 | `LichNhac` | `denHan` | [LichNhac.cs L9](../src/ClinicBooking.Domain/LichNhac.cs#L9) | [Notifications.cs L16](../src/ClinicBooking.Domain/Notifications.cs#L16) |
| 5.3.12 | `LichNhac` | `ngungNhac` | [LichNhac.cs L11](../src/ClinicBooking.Domain/LichNhac.cs#L11) | [Appointments.cs L33](../src/ClinicBooking.Domain/Appointments.cs#L33), [Notifications.cs L25](../src/ClinicBooking.Domain/Notifications.cs#L25) |
| 5.3.12 | `LichNhac` | `danhDauDaTaoThongBao` | [LichNhac.cs L13](../src/ClinicBooking.Domain/LichNhac.cs#L13) | [Notifications.cs L23](../src/ClinicBooking.Domain/Notifications.cs#L23) |
| 5.3.13 | `ThongBao` | `tao` | [ThongBao.cs L13](../src/ClinicBooking.Domain/ThongBao.cs#L13) | [Booking.cs L32](../src/ClinicBooking.Domain/Booking.cs#L32), [Notifications.cs L21](../src/ClinicBooking.Domain/Notifications.cs#L21) |
| 5.3.14 | `NhatKyThaoTac` | `tao` | [NhatKyThaoTac.cs L14](../src/ClinicBooking.Domain/NhatKyThaoTac.cs#L14) | [Profiles.cs L30](../src/ClinicBooking.Domain/Profiles.cs#L30) |
| 5.3.14 | `NhatKyThaoTac` | `khopYeuCau` | [NhatKyThaoTac.cs L17](../src/ClinicBooking.Domain/NhatKyThaoTac.cs#L17) | [WorkSchedule.cs L20](../src/ClinicBooking.Domain/WorkSchedule.cs#L20) |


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
