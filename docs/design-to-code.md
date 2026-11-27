# Đối chiếu thiết kế với mã nguồn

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
| UC25–28, ảnh 46–52 | Trùng mã, giấy phép, chuyên khoa thiếu, khóa ngoại và dữ liệu thay đổi được kiểm tra khi ghi. | `CatalogForms.cs` → `BacSiManagement.cs`, `ChuyenKhoaManagement.cs` → `Catalogs.cs` → `Sql/Catalog.sql` | Build 0 lỗi, 15/15 SQL, WindowsChecks T08 tạo và sửa hai danh mục. |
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
