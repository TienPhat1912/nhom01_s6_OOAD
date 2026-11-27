# Khai báo và nơi gọi theo lớp

Đối chiếu phân biệt hoa/thường trong mã C# của Domain, Application và WinForms. Cột nơi dùng gồm lời gọi trực tiếp và phương thức được gắn vào event hoặc delegate. Chạy lại bằng `dotnet run --project tests/ClinicBooking.DesignChecks` từ thư mục gốc.

| Lớp và phương thức | Khai báo | Nơi dùng trong ứng dụng |
| --- | --- | --- |
| `BacSi.capNhatGioiThieu` | [BacSi.cs L14](../src/ClinicBooking.Domain/BacSi.cs#L14) | [BacSi.cs L63](../src/ClinicBooking.Domain/BacSi.cs#L63) |
| `BacSi.capNhatVaNgungSinhCaNeuNgungHoatDong` | [BacSi.cs L60](../src/ClinicBooking.Domain/BacSi.cs#L60) | [BacSiManagement.cs L23](../src/ClinicBooking.Application/BacSiManagement.cs#L23) |
| `BacSi.chuyenChuyenKhoa` | [BacSi.cs L16](../src/ClinicBooking.Domain/BacSi.cs#L16) | [BacSi.cs L63](../src/ClinicBooking.Domain/BacSi.cs#L63) |
| `BacSi.kiemTraBacSiVaChuyenKhoaHoatDong` | [BacSi.cs L78](../src/ClinicBooking.Domain/BacSi.cs#L78) | [LichLamViec.cs L41](../src/ClinicBooking.Domain/LichLamViec.cs#L41), [ScheduleEngine.cs L227](../src/ClinicBooking.Domain/ScheduleEngine.cs#L227), [Schedules.cs L28](../src/ClinicBooking.Application/Schedules.cs#L28) |
| `BacSi.kiemTraHoSoBacSiTuongUng` | [BacSi.cs L26](../src/ClinicBooking.Domain/BacSi.cs#L26) | [AccountManagement.cs L42](../src/ClinicBooking.Application/AccountManagement.cs#L42) |
| `BacSi.kiemTraHoSoBacSiVaLienKetTaiKhoan` | [BacSi.cs L20](../src/ClinicBooking.Domain/BacSi.cs#L20) | [AccountManagement.cs L36](../src/ClinicBooking.Application/AccountManagement.cs#L36) |
| `BacSi.kiemTraHoatDongBacSiVaKhoa` | [BacSi.cs L33](../src/ClinicBooking.Domain/BacSi.cs#L33) | [Booking.cs L11](../src/ClinicBooking.Application/Booking.cs#L11) |
| `BacSi.kiemTraMaBacSiDuyNhat` | [BacSi.cs L41](../src/ClinicBooking.Domain/BacSi.cs#L41) | [BacSiManagement.cs L33](../src/ClinicBooking.Application/BacSiManagement.cs#L33) |
| `BacSi.kiemTraThongTinVaChuyenKhoa` | [BacSi.cs L49](../src/ClinicBooking.Domain/BacSi.cs#L49) | [BacSiManagement.cs L40](../src/ClinicBooking.Application/BacSiManagement.cs#L40) |
| `BacSi.layBacSiHoatDong` | [BacSi.cs L69](../src/ClinicBooking.Domain/BacSi.cs#L69) | [Lookup.cs L23](../src/ClinicBooking.Application/Lookup.cs#L23) |
| `BacSi.layThongTinCongKhai` | [BacSi.cs L76](../src/ClinicBooking.Domain/BacSi.cs#L76) | [Lookup.cs L37](../src/ClinicBooking.Application/Lookup.cs#L37) |
| `BacSi.layThongTinHoSoHienTai` | [BacSi.cs L43](../src/ClinicBooking.Domain/BacSi.cs#L43) | [BacSiManagement.cs L9](../src/ClinicBooking.Application/BacSiManagement.cs#L9), [BacSiManagement.cs L39](../src/ClinicBooking.Application/BacSiManagement.cs#L39) |
| `BacSi.layTrangThaiHienTai` | [BacSi.cs L74](../src/ClinicBooking.Domain/BacSi.cs#L74) | [BacSi.cs L41](../src/ClinicBooking.Domain/BacSi.cs#L41), [BacSi.cs L45](../src/ClinicBooking.Domain/BacSi.cs#L45), [BacSi.cs L80](../src/ClinicBooking.Domain/BacSi.cs#L80), [Lookup.cs L28](../src/ClinicBooking.Application/Lookup.cs#L28) |
| `BacSi.ngungHoatDong` | [BacSi.cs L18](../src/ClinicBooking.Domain/BacSi.cs#L18) | [BacSi.cs L64](../src/ClinicBooking.Domain/BacSi.cs#L64) |
| `BacSi.taoHoSoBacSi` | [BacSi.cs L57](../src/ClinicBooking.Domain/BacSi.cs#L57) | [BacSiManagement.cs L15](../src/ClinicBooking.Application/BacSiManagement.cs#L15) |
| `BacSi.timBacSiTheoChuyenKhoa` | [BacSi.cs L71](../src/ClinicBooking.Domain/BacSi.cs#L71) | [Lookup.cs L25](../src/ClinicBooking.Application/Lookup.cs#L25) |
| `BacSi.xacDinhQuyTacVaCaTheoNgayLienQuan` | [BacSi.cs L55](../src/ClinicBooking.Domain/BacSi.cs#L55) | [BacSiManagement.cs L41](../src/ClinicBooking.Application/BacSiManagement.cs#L41) |
| `BenhNhan.capNhatHoTen` | [BenhNhan.cs L10](../src/ClinicBooking.Domain/BenhNhan.cs#L10) | [TaiKhoan.cs L108](../src/ClinicBooking.Domain/TaiKhoan.cs#L108) |
| `BenhNhan.capNhatNgaySinh` | [BenhNhan.cs L12](../src/ClinicBooking.Domain/BenhNhan.cs#L12) | [TaiKhoan.cs L108](../src/ClinicBooking.Domain/TaiKhoan.cs#L108) |
| `CaTheoNgay.danhDauChinhRieng` | [CaTheoNgay.cs L26](../src/ClinicBooking.Domain/CaTheoNgay.cs#L26) | [ScheduleEngine.cs L284](../src/ClinicBooking.Domain/ScheduleEngine.cs#L284) |
| `CaTheoNgay.dong` | [CaTheoNgay.cs L22](../src/ClinicBooking.Domain/CaTheoNgay.cs#L22) | [ScheduleEngine.cs L285](../src/ClinicBooking.Domain/ScheduleEngine.cs#L285) |
| `CaTheoNgay.moLai` | [CaTheoNgay.cs L24](../src/ClinicBooking.Domain/CaTheoNgay.cs#L24) | [ScheduleEngine.cs L285](../src/ClinicBooking.Domain/ScheduleEngine.cs#L285) |
| `CaTheoNgay.themKhungGio` | [CaTheoNgay.cs L15](../src/ClinicBooking.Domain/CaTheoNgay.cs#L15) | [ScheduleEngine.cs L273](../src/ClinicBooking.Domain/ScheduleEngine.cs#L273) |
| `ChuyenKhoa.capNhatThongTin` | [ChuyenKhoa.cs L12](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L12) | [ChuyenKhoa.cs L35](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L35) |
| `ChuyenKhoa.capNhatVaNgungSinhCaNeuNgungHoatDong` | [ChuyenKhoa.cs L32](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L32) | [ChuyenKhoaManagement.cs L23](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L23) |
| `ChuyenKhoa.kiemTraChuyenKhoaHoatDong` | [ChuyenKhoa.cs L16](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L16) | [BacSi.cs L52](../src/ClinicBooking.Domain/BacSi.cs#L52), [BacSiManagement.cs L34](../src/ClinicBooking.Application/BacSiManagement.cs#L34) |
| `ChuyenKhoa.kiemTraHoatDong` | [ChuyenKhoa.cs L47](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L47) | [BacSi.cs L81](../src/ClinicBooking.Domain/BacSi.cs#L81), [Lookup.cs L29](../src/ClinicBooking.Application/Lookup.cs#L29) |
| `ChuyenKhoa.kiemTraMaChuyenKhoaDuyNhat` | [ChuyenKhoa.cs L18](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L18) | [ChuyenKhoaManagement.cs L33](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L33) |
| `ChuyenKhoa.kiemTraTrangThaiHienTai` | [ChuyenKhoa.cs L44](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L44) | [ChuyenKhoa.cs L16](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L16), [ChuyenKhoa.cs L47](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L47), [Lookup.cs L12](../src/ClinicBooking.Application/Lookup.cs#L12) |
| `ChuyenKhoa.layChuyenKhoaHoatDong` | [ChuyenKhoa.cs L40](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L40) | [Lookup.cs L8](../src/ClinicBooking.Application/Lookup.cs#L8), [Lookup.cs L23](../src/ClinicBooking.Application/Lookup.cs#L23) |
| `ChuyenKhoa.layThongTinChuyenKhoa` | [ChuyenKhoa.cs L49](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L49) | [ChuyenKhoa.cs L18](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L18), [ChuyenKhoa.cs L24](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L24), [Lookup.cs L39](../src/ClinicBooking.Application/Lookup.cs#L39) |
| `ChuyenKhoa.layThongTinHienTai` | [ChuyenKhoa.cs L22](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L22) | [ChuyenKhoaManagement.cs L9](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L9), [ChuyenKhoaManagement.cs L39](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L39) |
| `ChuyenKhoa.ngungHoatDong` | [ChuyenKhoa.cs L14](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L14) | [ChuyenKhoa.cs L35](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L35) |
| `ChuyenKhoa.taoChuyenKhoa` | [ChuyenKhoa.cs L20](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L20) | [ChuyenKhoaManagement.cs L15](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L15) |
| `ChuyenKhoa.timChuyenKhoaHoatDong` | [ChuyenKhoa.cs L42](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L42) | [Lookup.cs L9](../src/ClinicBooking.Application/Lookup.cs#L9) |
| `ChuyenKhoa.xacDinhBacSiLienQuan` | [ChuyenKhoa.cs L30](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L30) | [ChuyenKhoaManagement.cs L42](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L42) |
| `ChuyenKhoa.xacDinhQuyTacVaCaTheoNgayTheoKhoa` | [ChuyenKhoa.cs L28](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L28) | [ChuyenKhoaManagement.cs L41](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L41) |
| `DieuKhienBacSi.deXuatCapNhatBacSi` | [BacSiManagement.cs L11](../src/ClinicBooking.Application/BacSiManagement.cs#L11) | [CatalogForms.cs L37](../src/ClinicBooking.WinForms/CatalogForms.cs#L37) |
| `DieuKhienBacSi.deXuatThemBacSi` | [BacSiManagement.cs L10](../src/ClinicBooking.Application/BacSiManagement.cs#L10) | [CatalogForms.cs L37](../src/ClinicBooking.WinForms/CatalogForms.cs#L37) |
| `DieuKhienBacSi.kiemTraThongTinBatBuocVaHopLe` | [BacSiManagement.cs L7](../src/ClinicBooking.Application/BacSiManagement.cs#L7) | [BacSiManagement.cs L32](../src/ClinicBooking.Application/BacSiManagement.cs#L32) |
| `DieuKhienBacSi.xacNhanCapNhatBacSi` | [BacSiManagement.cs L19](../src/ClinicBooking.Application/BacSiManagement.cs#L19) | [CatalogForms.cs L37](../src/ClinicBooking.WinForms/CatalogForms.cs#L37) |
| `DieuKhienBacSi.xacNhanThemBacSi` | [BacSiManagement.cs L12](../src/ClinicBooking.Application/BacSiManagement.cs#L12) | [CatalogForms.cs L37](../src/ClinicBooking.WinForms/CatalogForms.cs#L37) |
| `DieuKhienBacSi.xemBacSiCanSua` | [BacSiManagement.cs L9](../src/ClinicBooking.Application/BacSiManagement.cs#L9) | [CatalogForms.cs L37](../src/ClinicBooking.WinForms/CatalogForms.cs#L37) |
| `DieuKhienChuyenKhoa.chonChuyenKhoa` | [Lookup.cs L10](../src/ClinicBooking.Application/Lookup.cs#L10) | [LookupForms.cs L23](../src/ClinicBooking.WinForms/LookupForms.cs#L23) |
| `DieuKhienChuyenKhoa.deXuatCapNhatChuyenKhoa` | [ChuyenKhoaManagement.cs L11](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L11) | [CatalogForms.cs L38](../src/ClinicBooking.WinForms/CatalogForms.cs#L38) |
| `DieuKhienChuyenKhoa.deXuatThemChuyenKhoa` | [ChuyenKhoaManagement.cs L10](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L10) | [CatalogForms.cs L38](../src/ClinicBooking.WinForms/CatalogForms.cs#L38) |
| `DieuKhienChuyenKhoa.ghiNhanLuaChonChuyenKhoa` | [Lookup.cs L17](../src/ClinicBooking.Application/Lookup.cs#L17) | [Lookup.cs L14](../src/ClinicBooking.Application/Lookup.cs#L14) |
| `DieuKhienChuyenKhoa.kiemTraThongTinBatBuocVaHopLe` | [ChuyenKhoaManagement.cs L7](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L7) | [ChuyenKhoaManagement.cs L32](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L32) |
| `DieuKhienChuyenKhoa.kiemTraThongTinChuyenKhoa` | [ChuyenKhoaManagement.cs L8](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L8) | [ChuyenKhoaManagement.cs L40](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L40) |
| `DieuKhienChuyenKhoa.moTraCuu` | [Lookup.cs L8](../src/ClinicBooking.Application/Lookup.cs#L8) | [LookupForms.cs L15](../src/ClinicBooking.WinForms/LookupForms.cs#L15) |
| `DieuKhienChuyenKhoa.traCuu` | [Lookup.cs L9](../src/ClinicBooking.Application/Lookup.cs#L9) | [LookupForms.cs L15](../src/ClinicBooking.WinForms/LookupForms.cs#L15) |
| `DieuKhienChuyenKhoa.xacNhanCapNhatChuyenKhoa` | [ChuyenKhoaManagement.cs L19](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L19) | [CatalogForms.cs L38](../src/ClinicBooking.WinForms/CatalogForms.cs#L38) |
| `DieuKhienChuyenKhoa.xacNhanThemChuyenKhoa` | [ChuyenKhoaManagement.cs L12](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L12) | [CatalogForms.cs L38](../src/ClinicBooking.WinForms/CatalogForms.cs#L38) |
| `DieuKhienChuyenKhoa.xemChuyenKhoaCanSua` | [ChuyenKhoaManagement.cs L9](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L9) | [CatalogForms.cs L38](../src/ClinicBooking.WinForms/CatalogForms.cs#L38) |
| `DieuKhienDangKy.dangKy` | [Profiles.cs L8](../src/ClinicBooking.Application/Profiles.cs#L8) | [PersonalForms.cs L19](../src/ClinicBooking.WinForms/PersonalForms.cs#L19) |
| `DieuKhienDangKy.kiemTraThongTin` | [Profiles.cs L15](../src/ClinicBooking.Application/Profiles.cs#L15) | [Profiles.cs L10](../src/ClinicBooking.Application/Profiles.cs#L10) |
| `DieuKhienDangNhap.dangNhap` | [Sessions.cs L50](../src/ClinicBooking.Application/Sessions.cs#L50) | [ManHinhDangNhap.cs L40](../src/ClinicBooking.WinForms/ManHinhDangNhap.cs#L40) |
| `DieuKhienDatLich.ganBenhNhanTuTaiKhoanDangNhap` | [Booking.cs L22](../src/ClinicBooking.Application/Booking.cs#L22) | [Booking.cs L21](../src/ClinicBooking.Application/Booking.cs#L21) |
| `DieuKhienDatLich.kiemTraBenhNhanDatLich` | [Booking.cs L26](../src/ClinicBooking.Application/Booking.cs#L26) | [ManHinhDatLich.cs L19](../src/ClinicBooking.WinForms/ManHinhDatLich.cs#L19) |
| `DieuKhienDatLich.kiemTraBenhNhanDuocChon` | [Booking.cs L25](../src/ClinicBooking.Application/Booking.cs#L25) | [Booking.cs L24](../src/ClinicBooking.Application/Booking.cs#L24) |
| `DieuKhienDatLich.kiemTraHoSoVaPhamViTheoVaiTro` | [Booking.cs L27](../src/ClinicBooking.Application/Booking.cs#L27) | [Booking.cs L26](../src/ClinicBooking.Application/Booking.cs#L26), [Booking.cs L35](../src/ClinicBooking.Application/Booking.cs#L35), [Booking.cs L46](../src/ClinicBooking.Application/Booking.cs#L46) |
| `DieuKhienDatLich.layHoSoBenhNhanDangNhap` | [Booking.cs L21](../src/ClinicBooking.Application/Booking.cs#L21) | [ManHinhDatLich.cs L36](../src/ClinicBooking.WinForms/ManHinhDatLich.cs#L36) |
| `DieuKhienDatLich.xacDinhBenhNhan` | [Booking.cs L24](../src/ClinicBooking.Application/Booking.cs#L24) | [ManHinhDatLich.cs L30](../src/ClinicBooking.WinForms/ManHinhDatLich.cs#L30) |
| `DieuKhienDatLich.xacNhanDatLich` | [Booking.cs L41](../src/ClinicBooking.Application/Booking.cs#L41) | [ManHinhDatLich.cs L55](../src/ClinicBooking.WinForms/ManHinhDatLich.cs#L55) |
| `DieuKhienDatLich.xemTomTatDatLich` | [Booking.cs L33](../src/ClinicBooking.Application/Booking.cs#L33) | [ManHinhDatLich.cs L47](../src/ClinicBooking.WinForms/ManHinhDatLich.cs#L47) |
| `DieuKhienDieuKienDat.kiemTraDieuKienDat` | [Booking.cs L9](../src/ClinicBooking.Application/Booking.cs#L9) | [Appointments.cs L97](../src/ClinicBooking.Application/Appointments.cs#L97), [Booking.cs L49](../src/ClinicBooking.Application/Booking.cs#L49) |
| `DieuKhienHoSo.capNhatHoSo` | [Profiles.cs L21](../src/ClinicBooking.Application/Profiles.cs#L21) | [PersonalForms.cs L41](../src/ClinicBooking.WinForms/PersonalForms.cs#L41) |
| `DieuKhienHoSo.kiemTraChuSoHuuVaThongTin` | [Profiles.cs L28](../src/ClinicBooking.Application/Profiles.cs#L28) | [Profiles.cs L23](../src/ClinicBooking.Application/Profiles.cs#L23) |
| `DieuKhienHoSo.xemHoSoCaNhan` | [Profiles.cs L20](../src/ClinicBooking.Application/Profiles.cs#L20) | [PersonalForms.cs L31](../src/ClinicBooking.WinForms/PersonalForms.cs#L31) |
| `DieuKhienKhungGio.locKhungTrongDangMoChuaBatDau` | [Lookup.cs L59](../src/ClinicBooking.Application/Lookup.cs#L59) | [Lookup.cs L56](../src/ClinicBooking.Application/Lookup.cs#L56) |
| `DieuKhienKhungGio.xemKhungGio` | [Lookup.cs L52](../src/ClinicBooking.Application/Lookup.cs#L52) | [LookupForms.cs L103](../src/ClinicBooking.WinForms/LookupForms.cs#L103) |
| `DieuKhienLichHen.deXuatDoiLich` | [Appointments.cs L54](../src/ClinicBooking.Application/Appointments.cs#L54) | [ManHinhLichHen.cs L69](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L69) |
| `DieuKhienLichHen.deXuatHuyLich` | [Appointments.cs L61](../src/ClinicBooking.Application/Appointments.cs#L61) | [ManHinhLichHen.cs L62](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L62) |
| `DieuKhienLichHen.kiemTraLuaChonVaLyDoHoTro` | [Appointments.cs L49](../src/ClinicBooking.Application/Appointments.cs#L49) | [Appointments.cs L57](../src/ClinicBooking.Application/Appointments.cs#L57), [Appointments.cs L96](../src/ClinicBooking.Application/Appointments.cs#L96) |
| `DieuKhienLichHen.kiemTraLyDoHoTroNeuLaNhanVien` | [Appointments.cs L45](../src/ClinicBooking.Application/Appointments.cs#L45) | [Appointments.cs L52](../src/ClinicBooking.Application/Appointments.cs#L52), [Appointments.cs L64](../src/ClinicBooking.Application/Appointments.cs#L64), [Appointments.cs L90](../src/ClinicBooking.Application/Appointments.cs#L90) |
| `DieuKhienLichHen.kiemTraQuyenTrangThaiVaBR06` | [Appointments.cs L38](../src/ClinicBooking.Application/Appointments.cs#L38) | [Appointments.cs L35](../src/ClinicBooking.Application/Appointments.cs#L35), [Appointments.cs L37](../src/ClinicBooking.Application/Appointments.cs#L37), [Appointments.cs L56](../src/ClinicBooking.Application/Appointments.cs#L56), [Appointments.cs L63](../src/ClinicBooking.Application/Appointments.cs#L63), [Appointments.cs L86](../src/ClinicBooking.Application/Appointments.cs#L86) |
| `DieuKhienLichHen.kiemTraQuyenXemLich` | [Appointments.cs L24](../src/ClinicBooking.Application/Appointments.cs#L24) | [Appointments.cs L20](../src/ClinicBooking.Application/Appointments.cs#L20) |
| `DieuKhienLichHen.moDoiLich` | [Appointments.cs L34](../src/ClinicBooking.Application/Appointments.cs#L34) | [ManHinhLichHen.cs L57](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L57) |
| `DieuKhienLichHen.moHuyLich` | [Appointments.cs L36](../src/ClinicBooking.Application/Appointments.cs#L36) | [ManHinhLichHen.cs L57](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L57) |
| `DieuKhienLichHen.traCuuLichHen` | [Appointments.cs L27](../src/ClinicBooking.Application/Appointments.cs#L27) | [ManHinhLichHen.cs L24](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L24) |
| `DieuKhienLichHen.xacDinhThaoTacHopLeTheoTrangThai` | [Appointments.cs L31](../src/ClinicBooking.Application/Appointments.cs#L31) | [Appointments.cs L30](../src/ClinicBooking.Application/Appointments.cs#L30) |
| `DieuKhienLichHen.xacDinhThaoTacTheoVaiTroVaBR06` | [Appointments.cs L25](../src/ClinicBooking.Application/Appointments.cs#L25) | [Appointments.cs L22](../src/ClinicBooking.Application/Appointments.cs#L22), [Appointments.cs L32](../src/ClinicBooking.Application/Appointments.cs#L32) |
| `DieuKhienLichHen.xacNhanDoiLich` | [Appointments.cs L68](../src/ClinicBooking.Application/Appointments.cs#L68) | [ManHinhLichHen.cs L77](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L77) |
| `DieuKhienLichHen.xacNhanHuyLich` | [Appointments.cs L69](../src/ClinicBooking.Application/Appointments.cs#L69) | [ManHinhLichHen.cs L77](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L77) |
| `DieuKhienLichHen.xemChiTiet` | [Appointments.cs L18](../src/ClinicBooking.Application/Appointments.cs#L18) | [ManHinhLichHen.cs L38](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L38), [ManHinhThongBao.cs L26](../src/ClinicBooking.WinForms/ManHinhThongBao.cs#L26) |
| `DieuKhienLichHen.xemDanhSachLichHen` | [Appointments.cs L13](../src/ClinicBooking.Application/Appointments.cs#L13) | [ManHinhLichHen.cs L24](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L24) |
| `DieuKhienLichHen.xemLichDaChon` | [Appointments.cs L29](../src/ClinicBooking.Application/Appointments.cs#L29) | [ManHinhLichHen.cs L38](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L38) |
| `DieuKhienLichLamViec.deNghiDong` | [Schedules.cs L59](../src/ClinicBooking.Application/Schedules.cs#L59) | [ManHinhLichLamViec.cs L73](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L73) |
| `DieuKhienLichLamViec.deXuatDieuChinh` | [Schedules.cs L41](../src/ClinicBooking.Application/Schedules.cs#L41) | [ManHinhLichLamViec.cs L76](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L76) |
| `DieuKhienLichLamViec.deXuatTaoLich` | [Schedules.cs L21](../src/ClinicBooking.Application/Schedules.cs#L21) | [ManHinhLichLamViec.cs L69](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L69) |
| `DieuKhienLichLamViec.kiemTraKhoangNgayHuuHanVaGioCa` | [Schedules.cs L32](../src/ClinicBooking.Application/Schedules.cs#L32) | [Schedules.cs L27](../src/ClinicBooking.Application/Schedules.cs#L27) |
| `DieuKhienLichLamViec.xacNhanDieuChinh` | [Schedules.cs L56](../src/ClinicBooking.Application/Schedules.cs#L56) | [ManHinhLichLamViec.cs L86](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L86) |
| `DieuKhienLichLamViec.xacNhanDongKhungGio` | [Schedules.cs L67](../src/ClinicBooking.Application/Schedules.cs#L67) | [ManHinhLichLamViec.cs L85](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L85) |
| `DieuKhienLichLamViec.xacNhanTaoLich` | [Schedules.cs L38](../src/ClinicBooking.Application/Schedules.cs#L38) | [ManHinhLichLamViec.cs L84](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L84) |
| `DieuKhienLichLamViec.xemCaVaKhungGioTheoNgay` | [Schedules.cs L18](../src/ClinicBooking.Application/Schedules.cs#L18) | [ManHinhLichLamViec.cs L72](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L72) |
| `DieuKhienLichLamViec.xemLichCanDieuChinh` | [Schedules.cs L14](../src/ClinicBooking.Application/Schedules.cs#L14) | [ManHinhLichLamViec.cs L75](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L75) |
| `DieuKhienLichLamViec.xemLichLamViec` | [Schedules.cs L8](../src/ClinicBooking.Application/Schedules.cs#L8) | [ManHinhLichLamViec.cs L25](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L25) |
| `DieuKhienMatKhau.doiMatKhau` | [Profiles.cs L36](../src/ClinicBooking.Application/Profiles.cs#L36) | [PersonalForms.cs L53](../src/ClinicBooking.WinForms/PersonalForms.cs#L53) |
| `DieuKhienMatKhau.kiemTraChinhSachMatKhauMoi` | [Profiles.cs L44](../src/ClinicBooking.Application/Profiles.cs#L44) | [Profiles.cs L39](../src/ClinicBooking.Application/Profiles.cs#L39) |
| `DieuKhienTaiKhoan.deXuatCapNhatTaiKhoan` | [AccountManagement.cs L19](../src/ClinicBooking.Application/AccountManagement.cs#L19) | [ManHinhTaiKhoan.cs L39](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs#L39) |
| `DieuKhienTaiKhoan.deXuatCapTaiKhoan` | [AccountManagement.cs L12](../src/ClinicBooking.Application/AccountManagement.cs#L12) | [ManHinhTaiKhoan.cs L29](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs#L29) |
| `DieuKhienTaiKhoan.deXuatPhanQuyen` | [AccountManagement.cs L24](../src/ClinicBooking.Application/AccountManagement.cs#L24) | [ManHinhTaiKhoan.cs L39](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs#L39) |
| `DieuKhienTaiKhoan.kiemTraPhienVaQuyenPhanQuyen` | [AccountManagement.cs L22](../src/ClinicBooking.Application/AccountManagement.cs#L22) | [AccountManagement.cs L40](../src/ClinicBooking.Application/AccountManagement.cs#L40) |
| `DieuKhienTaiKhoan.kiemTraThongTinBatBuocVaVaiTro` | [AccountManagement.cs L7](../src/ClinicBooking.Application/AccountManagement.cs#L7) | [AccountManagement.cs L34](../src/ClinicBooking.Application/AccountManagement.cs#L34) |
| `DieuKhienTaiKhoan.xacNhanCapNhatTaiKhoan` | [AccountManagement.cs L20](../src/ClinicBooking.Application/AccountManagement.cs#L20) | [ManHinhTaiKhoan.cs L41](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs#L41) |
| `DieuKhienTaiKhoan.xacNhanCapTaiKhoan` | [AccountManagement.cs L13](../src/ClinicBooking.Application/AccountManagement.cs#L13) | [ManHinhTaiKhoan.cs L30](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs#L30) |
| `DieuKhienTaiKhoan.xacNhanPhanQuyen` | [AccountManagement.cs L25](../src/ClinicBooking.Application/AccountManagement.cs#L25) | [ManHinhTaiKhoan.cs L41](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs#L41) |
| `DieuKhienTaiKhoan.xemTaiKhoan` | [AccountManagement.cs L18](../src/ClinicBooking.Application/AccountManagement.cs#L18) | [ManHinhTaiKhoan.cs L20](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs#L20) |
| `DieuKhienTaiKhoan.xemVaiTroTaiKhoan` | [AccountManagement.cs L21](../src/ClinicBooking.Application/AccountManagement.cs#L21) | [ManHinhTaiKhoan.cs L36](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs#L36) |
| `DieuKhienThongBao.kiemTraThongBaoThuocTaiKhoanDangNhap` | [Notifications.cs L13](../src/ClinicBooking.Application/Notifications.cs#L13) | [Notifications.cs L20](../src/ClinicBooking.Application/Notifications.cs#L20) |
| `DieuKhienThongBao.xacDinhTaiKhoanBenhNhanDangNhap` | [Notifications.cs L9](../src/ClinicBooking.Application/Notifications.cs#L9) | [Notifications.cs L12](../src/ClinicBooking.Application/Notifications.cs#L12) |
| `DieuKhienThongBao.xemDanhSachThongBao` | [Notifications.cs L11](../src/ClinicBooking.Application/Notifications.cs#L11) | [ManHinhThongBao.cs L13](../src/ClinicBooking.WinForms/ManHinhThongBao.cs#L13) |
| `DieuKhienThongBao.xemThongBao` | [Notifications.cs L17](../src/ClinicBooking.Application/Notifications.cs#L17) | [ManHinhThongBao.cs L22](../src/ClinicBooking.WinForms/ManHinhThongBao.cs#L22) |
| `DieuKhienTiepNhan.ghiNhanKhongDen` | [Reception.cs L32](../src/ClinicBooking.Application/Reception.cs#L32) | [ManHinhTiepNhan.cs L26](../src/ClinicBooking.WinForms/ManHinhTiepNhan.cs#L26) |
| `DieuKhienTiepNhan.kiemTraQuyenThoiDiemVaTrangThai` | [Reception.cs L16](../src/ClinicBooking.Application/Reception.cs#L16) | [Reception.cs L34](../src/ClinicBooking.Application/Reception.cs#L34) |
| `DieuKhienTiepNhan.kiemTraQuyenTrangThaiNgayVaGio` | [Reception.cs L10](../src/ClinicBooking.Application/Reception.cs#L10) | [Reception.cs L28](../src/ClinicBooking.Application/Reception.cs#L28) |
| `DieuKhienTiepNhan.xacNhanDenKham` | [Reception.cs L23](../src/ClinicBooking.Application/Reception.cs#L23) | [ManHinhTiepNhan.cs L26](../src/ClinicBooking.WinForms/ManHinhTiepNhan.cs#L26) |
| `DieuKhienTiepNhan.xemLichQuaGio` | [Reception.cs L8](../src/ClinicBooking.Application/Reception.cs#L8) | [ManHinhTiepNhan.cs L16](../src/ClinicBooking.WinForms/ManHinhTiepNhan.cs#L16) |
| `DieuKhienTiepNhan.xemLichTiepNhan` | [Reception.cs L7](../src/ClinicBooking.Application/Reception.cs#L7) | [ManHinhTiepNhan.cs L16](../src/ClinicBooking.WinForms/ManHinhTiepNhan.cs#L16) |
| `DieuKhienTraCuuBacSi.chiLayThongTinDaCongBo` | [Lookup.cs L46](../src/ClinicBooking.Application/Lookup.cs#L46) | [Lookup.cs L44](../src/ClinicBooking.Application/Lookup.cs#L44) |
| `DieuKhienTraCuuBacSi.chonBacSi` | [Lookup.cs L26](../src/ClinicBooking.Application/Lookup.cs#L26) | [LookupForms.cs L60](../src/ClinicBooking.WinForms/LookupForms.cs#L60) |
| `DieuKhienTraCuuBacSi.ghiNhanLuaChonBacSi` | [Lookup.cs L33](../src/ClinicBooking.Application/Lookup.cs#L33) | [Lookup.cs L31](../src/ClinicBooking.Application/Lookup.cs#L31) |
| `DieuKhienTraCuuBacSi.moTraCuu` | [Lookup.cs L22](../src/ClinicBooking.Application/Lookup.cs#L22) | [LookupForms.cs L47](../src/ClinicBooking.WinForms/LookupForms.cs#L47) |
| `DieuKhienTraCuuBacSi.timBacSi` | [Lookup.cs L24](../src/ClinicBooking.Application/Lookup.cs#L24) | [LookupForms.cs L43](../src/ClinicBooking.WinForms/LookupForms.cs#L43) |
| `DieuKhienTraCuuBacSi.tongHopThongTinCongKhai` | [Lookup.cs L47](../src/ClinicBooking.Application/Lookup.cs#L47) | [Lookup.cs L44](../src/ClinicBooking.Application/Lookup.cs#L44) |
| `DieuKhienTraCuuBacSi.xemThongTinBacSi` | [Lookup.cs L35](../src/ClinicBooking.Application/Lookup.cs#L35) | [LookupForms.cs L88](../src/ClinicBooking.WinForms/LookupForms.cs#L88) |
| `HoSoBenhNhan.taoHoSoBenhNhan` | [HoSoBenhNhan.cs L7](../src/ClinicBooking.Domain/HoSoBenhNhan.cs#L7) | [Profiles.cs L13](../src/ClinicBooking.Application/Profiles.cs#L13) |
| `KhungGio.chuaBatDau` | [KhungGio.cs L11](../src/ClinicBooking.Domain/KhungGio.cs#L11) | [LichHen.cs L54](../src/ClinicBooking.Domain/LichHen.cs#L54), [LichHen.cs L85](../src/ClinicBooking.Domain/LichHen.cs#L85), [LichLamViec.cs L52](../src/ClinicBooking.Domain/LichLamViec.cs#L52), [Lookup.cs L69](../src/ClinicBooking.Application/Lookup.cs#L69) |
| `KhungGio.dong` | [KhungGio.cs L13](../src/ClinicBooking.Domain/KhungGio.cs#L13) | [ScheduleEngine.cs L290](../src/ClinicBooking.Domain/ScheduleEngine.cs#L290) |
| `KhungGio.moLai` | [KhungGio.cs L15](../src/ClinicBooking.Domain/KhungGio.cs#L15) | [ScheduleEngine.cs L290](../src/ClinicBooking.Domain/ScheduleEngine.cs#L290) |
| `LichHen.coTheDoiHuy` | [LichHen.cs L12](../src/ClinicBooking.Domain/LichHen.cs#L12) | [LichHen.cs L54](../src/ClinicBooking.Domain/LichHen.cs#L54), [LichHen.cs L63](../src/ClinicBooking.Domain/LichHen.cs#L63), [Appointments.cs L26](../src/ClinicBooking.Application/Appointments.cs#L26), [Appointments.cs L41](../src/ClinicBooking.Application/Appointments.cs#L41), [ManHinhLichHen.cs L92](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L92) |
| `LichHen.datLichVaChiemChoNeuConHopLe` | [LichHen.cs L83](../src/ClinicBooking.Domain/LichHen.cs#L83) | [Booking.cs L51](../src/ClinicBooking.Application/Booking.cs#L51) |
| `LichHen.doiKhungGio` | [LichHen.cs L15](../src/ClinicBooking.Domain/LichHen.cs#L15) | [LichHen.cs L55](../src/ClinicBooking.Domain/LichHen.cs#L55) |
| `LichHen.doiLichChuyenChoVaGhiLichSuNeuHopLe` | [LichHen.cs L51](../src/ClinicBooking.Domain/LichHen.cs#L51) | [Appointments.cs L99](../src/ClinicBooking.Application/Appointments.cs#L99) |
| `LichHen.ghiKhongDenNeuVanDuDieuKien` | [LichHen.cs L111](../src/ClinicBooking.Domain/LichHen.cs#L111) | [Reception.cs L35](../src/ClinicBooking.Application/Reception.cs#L35) |
| `LichHen.ghiNhanKhongDen` | [LichHen.cs L34](../src/ClinicBooking.Domain/LichHen.cs#L34) | [LichHen.cs L113](../src/ClinicBooking.Domain/LichHen.cs#L113), [Reception.cs L20](../src/ClinicBooking.Application/Reception.cs#L20) |
| `LichHen.huy` | [LichHen.cs L21](../src/ClinicBooking.Domain/LichHen.cs#L21) | [LichHen.cs L64](../src/ClinicBooking.Domain/LichHen.cs#L64) |
| `LichHen.huyNeuDuQuyenVaBR06` | [LichHen.cs L59](../src/ClinicBooking.Domain/LichHen.cs#L59) | [Appointments.cs L91](../src/ClinicBooking.Application/Appointments.cs#L91) |
| `LichHen.kiemTraGiaoNhau` | [LichHen.cs L74](../src/ClinicBooking.Domain/LichHen.cs#L74) | [Booking.cs L14](../src/ClinicBooking.Application/Booking.cs#L14) |
| `LichHen.kiemTraLichDangChiemKhungGio` | [LichHen.cs L68](../src/ClinicBooking.Domain/LichHen.cs#L68) | [Booking.cs L13](../src/ClinicBooking.Application/Booking.cs#L13) |
| `LichHen.layChiTietVaTrangThaiHienTai` | [LichHen.cs L47](../src/ClinicBooking.Domain/LichHen.cs#L47) | [Appointments.cs L21](../src/ClinicBooking.Application/Appointments.cs#L21), [Appointments.cs L30](../src/ClinicBooking.Application/Appointments.cs#L30) |
| `LichHen.layLichDangChiemTrongPhamVi` | [LichHen.cs L120](../src/ClinicBooking.Domain/LichHen.cs#L120) | [Schedules.cs L63](../src/ClinicBooking.Application/Schedules.cs#L63) |
| `LichHen.layLichDeKiemTraQuyen` | [LichHen.cs L49](../src/ClinicBooking.Domain/LichHen.cs#L49) | [Appointments.cs L35](../src/ClinicBooking.Application/Appointments.cs#L35), [Appointments.cs L37](../src/ClinicBooking.Application/Appointments.cs#L37), [Appointments.cs L56](../src/ClinicBooking.Application/Appointments.cs#L56), [Appointments.cs L63](../src/ClinicBooking.Application/Appointments.cs#L63), [Appointments.cs L78](../src/ClinicBooking.Application/Appointments.cs#L78) |
| `LichHen.layLichHenConHieuLuc` | [LichHen.cs L97](../src/ClinicBooking.Domain/LichHen.cs#L97) | [Lookup.cs L55](../src/ClinicBooking.Application/Lookup.cs#L55) |
| `LichHen.layLichHenLienQuan` | [LichHen.cs L122](../src/ClinicBooking.Domain/LichHen.cs#L122) | [ScheduleEngine.cs L228](../src/ClinicBooking.Domain/ScheduleEngine.cs#L228), [ScheduleEngine.cs L235](../src/ClinicBooking.Domain/ScheduleEngine.cs#L235), [Schedules.cs L16](../src/ClinicBooking.Application/Schedules.cs#L16) |
| `LichHen.layLichVaTrangThaiHienTai` | [LichHen.cs L100](../src/ClinicBooking.Domain/LichHen.cs#L100) | [Reception.cs L7](../src/ClinicBooking.Application/Reception.cs#L7) |
| `LichHen.layTrangThaiVaGioKetThuc` | [LichHen.cs L102](../src/ClinicBooking.Domain/LichHen.cs#L102) | [Reception.cs L8](../src/ClinicBooking.Application/Reception.cs#L8) |
| `LichHen.tiepNhan` | [LichHen.cs L27](../src/ClinicBooking.Domain/LichHen.cs#L27) | [LichHen.cs L106](../src/ClinicBooking.Domain/LichHen.cs#L106), [Reception.cs L13](../src/ClinicBooking.Application/Reception.cs#L13) |
| `LichHen.tiepNhanNeuVanDuDieuKien` | [LichHen.cs L104](../src/ClinicBooking.Domain/LichHen.cs#L104) | [Reception.cs L29](../src/ClinicBooking.Application/Reception.cs#L29) |
| `LichHen.timKetQuaYeuCauDat` | [LichHen.cs L80](../src/ClinicBooking.Domain/LichHen.cs#L80) | [Booking.cs L47](../src/ClinicBooking.Application/Booking.cs#L47) |
| `LichHen.timLichTheoPhamViVaTieuChi` | [LichHen.cs L41](../src/ClinicBooking.Domain/LichHen.cs#L41) | [Appointments.cs L16](../src/ClinicBooking.Application/Appointments.cs#L16) |
| `LichHen.timLichTrongPhamViCongViec` | [LichHen.cs L44](../src/ClinicBooking.Domain/LichHen.cs#L44) | [Appointments.cs L28](../src/ClinicBooking.Application/Appointments.cs#L28) |
| `LichHen.xacDinhLichBiAnhHuong` | [LichHen.cs L118](../src/ClinicBooking.Domain/LichHen.cs#L118) | [Schedules.cs L52](../src/ClinicBooking.Application/Schedules.cs#L52) |
| `LichHen.xacDinhLichBiAnhHuongBoiBacSi` | [LichHen.cs L93](../src/ClinicBooking.Domain/LichHen.cs#L93) | [BacSiManagement.cs L43](../src/ClinicBooking.Application/BacSiManagement.cs#L43) |
| `LichHen.xacDinhLichBiAnhHuongBoiChuyenKhoa` | [LichHen.cs L95](../src/ClinicBooking.Domain/LichHen.cs#L95) | [ChuyenKhoaManagement.cs L43](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L43) |
| `LichLamViec.apDungToanBoNeuConHopLe` | [LichLamViec.cs L42](../src/ClinicBooking.Domain/LichLamViec.cs#L42) | [Schedules.cs L57](../src/ClinicBooking.Application/Schedules.cs#L57) |
| `LichLamViec.dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng` | [LichLamViec.cs L45](../src/ClinicBooking.Domain/LichLamViec.cs#L45) | [Schedules.cs L68](../src/ClinicBooking.Application/Schedules.cs#L68) |
| `LichLamViec.kiemTraCaTheoNgayVaTrangThaiKhungGio` | [LichLamViec.cs L48](../src/ClinicBooking.Domain/LichLamViec.cs#L48) | [Booking.cs L12](../src/ClinicBooking.Application/Booking.cs#L12) |
| `LichLamViec.kiemTraPhamViThoiDiemVaTrangThai` | [LichLamViec.cs L44](../src/ClinicBooking.Domain/LichLamViec.cs#L44) | [Schedules.cs L62](../src/ClinicBooking.Application/Schedules.cs#L62) |
| `LichLamViec.kiemTraPhamViTrangThaiVaChongLan` | [LichLamViec.cs L40](../src/ClinicBooking.Domain/LichLamViec.cs#L40) | [Schedules.cs L51](../src/ClinicBooking.Application/Schedules.cs#L51) |
| `LichLamViec.kiemTraToanBoPhuongAn` | [LichLamViec.cs L30](../src/ClinicBooking.Domain/LichLamViec.cs#L30) | [Schedules.cs L29](../src/ClinicBooking.Application/Schedules.cs#L29) |
| `LichLamViec.lapPhuongAnDinhKy` | [LichLamViec.cs L36](../src/ClinicBooking.Domain/LichLamViec.cs#L36) | [Schedules.cs L45](../src/ClinicBooking.Application/Schedules.cs#L45) |
| `LichLamViec.lapPhuongAnGiaHan` | [LichLamViec.cs L38](../src/ClinicBooking.Domain/LichLamViec.cs#L38) | [Schedules.cs L47](../src/ClinicBooking.Application/Schedules.cs#L47) |
| `LichLamViec.lapPhuongAnMoLai` | [LichLamViec.cs L39](../src/ClinicBooking.Domain/LichLamViec.cs#L39) | [Schedules.cs L48](../src/ClinicBooking.Application/Schedules.cs#L48) |
| `LichLamViec.lapPhuongAnMotNgay` | [LichLamViec.cs L37](../src/ClinicBooking.Domain/LichLamViec.cs#L37) | [Schedules.cs L46](../src/ClinicBooking.Application/Schedules.cs#L46) |
| `LichLamViec.lapPhuongAnTheoQuyUoc` | [LichLamViec.cs L27](../src/ClinicBooking.Domain/LichLamViec.cs#L27) | [Schedules.cs L26](../src/ClinicBooking.Application/Schedules.cs#L26) |
| `LichLamViec.layCaKhungGioVaTrangThai` | [LichLamViec.cs L21](../src/ClinicBooking.Domain/LichLamViec.cs#L21) | [Schedules.cs L19](../src/ClinicBooking.Application/Schedules.cs#L19) |
| `LichLamViec.layCaVaTrangThaiTheoNgay` | [LichLamViec.cs L8](../src/ClinicBooking.Domain/LichLamViec.cs#L8) | [Lookup.cs L54](../src/ClinicBooking.Application/Lookup.cs#L54) |
| `LichLamViec.layQuyTacVaCaTheoNgay` | [LichLamViec.cs L11](../src/ClinicBooking.Domain/LichLamViec.cs#L11) | [LichLamViec.cs L22](../src/ClinicBooking.Domain/LichLamViec.cs#L22), [ScheduleEngine.cs L52](../src/ClinicBooking.Domain/ScheduleEngine.cs#L52), [Schedules.cs L11](../src/ClinicBooking.Application/Schedules.cs#L11), [Schedules.cs L15](../src/ClinicBooking.Application/Schedules.cs#L15) |
| `LichLamViec.taoToanBoNeuConHopLe` | [LichLamViec.cs L33](../src/ClinicBooking.Domain/LichLamViec.cs#L33) | [Schedules.cs L39](../src/ClinicBooking.Application/Schedules.cs#L39) |
| `LichLamViec.timKetQuaYeuCau` | [LichLamViec.cs L24](../src/ClinicBooking.Domain/LichLamViec.cs#L24) | [ScheduleEngine.cs L224](../src/ClinicBooking.Domain/ScheduleEngine.cs#L224), [Schedules.cs L24](../src/ClinicBooking.Application/Schedules.cs#L24) |
| `LichNhac.danhDauDaTaoThongBao` | [LichNhac.cs L13](../src/ClinicBooking.Domain/LichNhac.cs#L13) | [Notifications.cs L23](../src/ClinicBooking.Domain/Notifications.cs#L23) |
| `LichNhac.denHan` | [LichNhac.cs L9](../src/ClinicBooking.Domain/LichNhac.cs#L9) | [Notifications.cs L16](../src/ClinicBooking.Domain/Notifications.cs#L16) |
| `LichNhac.ngungNhac` | [LichNhac.cs L11](../src/ClinicBooking.Domain/LichNhac.cs#L11) | [Appointments.cs L33](../src/ClinicBooking.Domain/Appointments.cs#L33), [Notifications.cs L25](../src/ClinicBooking.Domain/Notifications.cs#L25) |
| `ManHinhDangKy.chonDangKy` | [PersonalForms.cs L8](../src/ClinicBooking.WinForms/PersonalForms.cs#L8) | [ManHinhDangNhap.cs L28](../src/ClinicBooking.WinForms/ManHinhDangNhap.cs#L28) |
| `MauLapTuan.khop` | [MauLapTuan.cs L9](../src/ClinicBooking.Domain/MauLapTuan.cs#L9) | [ScheduleEngine.cs L97](../src/ClinicBooking.Domain/ScheduleEngine.cs#L97) |
| `NhatKyThaoTac.khopYeuCau` | [NhatKyThaoTac.cs L17](../src/ClinicBooking.Domain/NhatKyThaoTac.cs#L17) | [WorkSchedule.cs L20](../src/ClinicBooking.Domain/WorkSchedule.cs#L20) |
| `NhatKyThaoTac.tao` | [NhatKyThaoTac.cs L14](../src/ClinicBooking.Domain/NhatKyThaoTac.cs#L14) | [Profiles.cs L30](../src/ClinicBooking.Domain/Profiles.cs#L30) |
| `PhienDangNhap.thietLapPhien` | [PhienDangNhap.cs L5](../src/ClinicBooking.Domain/PhienDangNhap.cs#L5) | [Sessions.cs L53](../src/ClinicBooking.Application/Sessions.cs#L53) |
| `QuyTacLich.giaHan` | [QuyTacLich.cs L20](../src/ClinicBooking.Domain/QuyTacLich.cs#L20) | [ScheduleEngine.cs L242](../src/ClinicBooking.Domain/ScheduleEngine.cs#L242) |
| `QuyTacLich.khopNgay` | [QuyTacLich.cs L11](../src/ClinicBooking.Domain/QuyTacLich.cs#L11) | [ScheduleEngine.cs L45](../src/ClinicBooking.Domain/ScheduleEngine.cs#L45) |
| `QuyTacLich.ngungApDung` | [QuyTacLich.cs L26](../src/ClinicBooking.Domain/QuyTacLich.cs#L26) | [ScheduleEngine.cs L250](../src/ClinicBooking.Domain/ScheduleEngine.cs#L250) |
| `QuyTacLich.themMauLap` | [QuyTacLich.cs L13](../src/ClinicBooking.Domain/QuyTacLich.cs#L13) | [ScheduleEngine.cs L258](../src/ClinicBooking.Domain/ScheduleEngine.cs#L258) |
| `SuKienLichHen.laThayDoiKhungGio` | [SuKienLichHen.cs L21](../src/ClinicBooking.Domain/SuKienLichHen.cs#L21) | [Booking.cs L19](../src/ClinicBooking.Domain/Booking.cs#L19) |
| `SuKienLichHen.tao` | [SuKienLichHen.cs L16](../src/ClinicBooking.Domain/SuKienLichHen.cs#L16) | [Booking.cs L13](../src/ClinicBooking.Domain/Booking.cs#L13) |
| `TaiKhoan.capNhatLienHe` | [TaiKhoan.cs L17](../src/ClinicBooking.Domain/TaiKhoan.cs#L17) | [TaiKhoan.cs L107](../src/ClinicBooking.Domain/TaiKhoan.cs#L107) |
| `TaiKhoan.capNhatNeuDuLieuVanHienHanh` | [TaiKhoan.cs L54](../src/ClinicBooking.Domain/TaiKhoan.cs#L54) | [AccountManagement.cs L20](../src/ClinicBooking.Application/AccountManagement.cs#L20) |
| `TaiKhoan.capNhatThongTinCaNhan` | [TaiKhoan.cs L105](../src/ClinicBooking.Domain/TaiKhoan.cs#L105) | [Profiles.cs L24](../src/ClinicBooking.Application/Profiles.cs#L24) |
| `TaiKhoan.capTaiKhoanVaGanVaiTro` | [TaiKhoan.cs L31](../src/ClinicBooking.Domain/TaiKhoan.cs#L31) | [AccountManagement.cs L16](../src/ClinicBooking.Application/AccountManagement.cs#L16) |
| `TaiKhoan.doiMatKhau` | [TaiKhoan.cs L23](../src/ClinicBooking.Domain/TaiKhoan.cs#L23) | [TaiKhoan.cs L117](../src/ClinicBooking.Domain/TaiKhoan.cs#L117) |
| `TaiKhoan.doiThongTinXacThucAnToan` | [TaiKhoan.cs L115](../src/ClinicBooking.Domain/TaiKhoan.cs#L115) | [Profiles.cs L40](../src/ClinicBooking.Application/Profiles.cs#L40) |
| `TaiKhoan.ganVaiTro` | [TaiKhoan.cs L25](../src/ClinicBooking.Domain/TaiKhoan.cs#L25) | [TaiKhoan.cs L33](../src/ClinicBooking.Domain/TaiKhoan.cs#L33), [TaiKhoan.cs L74](../src/ClinicBooking.Domain/TaiKhoan.cs#L74) |
| `TaiKhoan.ganVaiTroVaGhiLichSu` | [TaiKhoan.cs L72](../src/ClinicBooking.Domain/TaiKhoan.cs#L72) | [AccountManagement.cs L27](../src/ClinicBooking.Application/AccountManagement.cs#L27) |
| `TaiKhoan.kiemTraDangNhapDuyNhat` | [TaiKhoan.cs L29](../src/ClinicBooking.Domain/TaiKhoan.cs#L29) | [AccountManagement.cs L35](../src/ClinicBooking.Application/AccountManagement.cs#L35) |
| `TaiKhoan.kiemTraMatKhauHienTai` | [TaiKhoan.cs L112](../src/ClinicBooking.Domain/TaiKhoan.cs#L112) | [Profiles.cs L38](../src/ClinicBooking.Application/Profiles.cs#L38) |
| `TaiKhoan.kiemTraQuanTriCuoiCungVaVaiTro` | [TaiKhoan.cs L63](../src/ClinicBooking.Domain/TaiKhoan.cs#L63) | [AccountManagement.cs L41](../src/ClinicBooking.Application/AccountManagement.cs#L41) |
| `TaiKhoan.kiemTraTonTai` | [TaiKhoan.cs L98](../src/ClinicBooking.Domain/TaiKhoan.cs#L98) | [TaiKhoan.cs L29](../src/ClinicBooking.Domain/TaiKhoan.cs#L29), [Profiles.cs L11](../src/ClinicBooking.Application/Profiles.cs#L11) |
| `TaiKhoan.kiemTraTrungPhamViVaQuanTriCuoiCung` | [TaiKhoan.cs L43](../src/ClinicBooking.Domain/TaiKhoan.cs#L43) | [TaiKhoan.cs L56](../src/ClinicBooking.Domain/TaiKhoan.cs#L56), [AccountManagement.cs L19](../src/ClinicBooking.Application/AccountManagement.cs#L19) |
| `TaiKhoan.layHoSoCaNhan` | [TaiKhoan.cs L103](../src/ClinicBooking.Domain/TaiKhoan.cs#L103) | [Profiles.cs L20](../src/ClinicBooking.Application/Profiles.cs#L20) |
| `TaiKhoan.layTaiKhoanVaVaiTro` | [TaiKhoan.cs L41](../src/ClinicBooking.Domain/TaiKhoan.cs#L41) | [AccountManagement.cs L21](../src/ClinicBooking.Application/AccountManagement.cs#L21) |
| `TaiKhoan.layThongTinQuanLyTaiKhoan` | [TaiKhoan.cs L39](../src/ClinicBooking.Domain/TaiKhoan.cs#L39) | [AccountManagement.cs L18](../src/ClinicBooking.Application/AccountManagement.cs#L18) |
| `TaiKhoan.ngungHoatDong` | [TaiKhoan.cs L27](../src/ClinicBooking.Domain/TaiKhoan.cs#L27) | [TaiKhoan.cs L57](../src/ClinicBooking.Domain/TaiKhoan.cs#L57) |
| `TaiKhoan.taoTaiKhoan` | [TaiKhoan.cs L100](../src/ClinicBooking.Domain/TaiKhoan.cs#L100) | [TaiKhoan.cs L34](../src/ClinicBooking.Domain/TaiKhoan.cs#L34), [Profiles.cs L12](../src/ClinicBooking.Application/Profiles.cs#L12) |
| `TaiKhoan.xacDinhPhamViTheoVaiTro` | [TaiKhoan.cs L121](../src/ClinicBooking.Domain/TaiKhoan.cs#L121) | [Appointments.cs L15](../src/ClinicBooking.Application/Appointments.cs#L15), [Schedules.cs L10](../src/ClinicBooking.Application/Schedules.cs#L10) |
| `TaiKhoan.xacThucVaKiemTraTrangThai` | [TaiKhoan.cs L81](../src/ClinicBooking.Domain/TaiKhoan.cs#L81) | [Sessions.cs L52](../src/ClinicBooking.Application/Sessions.cs#L52) |
| `ThongBao.layNoiDungVaThoiDiemTao` | [ThongBao.cs L26](../src/ClinicBooking.Domain/ThongBao.cs#L26) | [Notifications.cs L21](../src/ClinicBooking.Application/Notifications.cs#L21) |
| `ThongBao.layThongBaoTheoChuSoHuuVaThoiGian` | [ThongBao.cs L22](../src/ClinicBooking.Domain/ThongBao.cs#L22) | [Notifications.cs L12](../src/ClinicBooking.Application/Notifications.cs#L12) |
| `ThongBao.layThongTinChuSoHuu` | [ThongBao.cs L24](../src/ClinicBooking.Domain/ThongBao.cs#L24) | [Notifications.cs L19](../src/ClinicBooking.Application/Notifications.cs#L19) |
| `ThongBao.tao` | [ThongBao.cs L13](../src/ClinicBooking.Domain/ThongBao.cs#L13) | [Booking.cs L32](../src/ClinicBooking.Domain/Booking.cs#L32), [Notifications.cs L21](../src/ClinicBooking.Domain/Notifications.cs#L21) |
| `ThongBao.taoThongBaoDoiVaCapNhatNhac` | [ThongBao.cs L16](../src/ClinicBooking.Domain/ThongBao.cs#L16) | [Appointments.cs L107](../src/ClinicBooking.Application/Appointments.cs#L107) |
| `ThongBao.taoThongBaoHuyVaBoNhacChuaGui` | [ThongBao.cs L18](../src/ClinicBooking.Domain/ThongBao.cs#L18) | [Appointments.cs L106](../src/ClinicBooking.Application/Appointments.cs#L106) |
| `ThongBao.taoXacNhanVaLapNhacTheoBR10` | [ThongBao.cs L20](../src/ClinicBooking.Domain/ThongBao.cs#L20) | [Booking.cs L54](../src/ClinicBooking.Application/Booking.cs#L54) |
| `VaiTro.khopMa` | [VaiTro.cs L8](../src/ClinicBooking.Domain/VaiTro.cs#L8) | [Sessions.cs L42](../src/ClinicBooking.Application/Sessions.cs#L42) |
