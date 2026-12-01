# Khai báo và nơi gọi theo lớp

Đối chiếu phân biệt hoa/thường trong mã C# của Domain, Application và WinForms. Cột nơi dùng gồm lời gọi trực tiếp và phương thức được gắn vào event hoặc delegate. Chạy lại bằng `dotnet run --project tests/ClinicBooking.DesignChecks` từ thư mục gốc.

| Lớp và phương thức | Khai báo | Nơi dùng trong ứng dụng |
| --- | --- | --- |
| `BacSi.capNhatGioiThieu` | [BacSi.cs L14](../src/ClinicBooking.Domain/BacSi.cs#L14) | [BacSi.cs L66](../src/ClinicBooking.Domain/BacSi.cs#L66) |
| `BacSi.capNhatVaNgungSinhCaNeuNgungHoatDong` | [BacSi.cs L60](../src/ClinicBooking.Domain/BacSi.cs#L60) | [BacSiManagement.cs L21](../src/ClinicBooking.Application/BacSiManagement.cs#L21) |
| `BacSi.chuyenChuyenKhoa` | [BacSi.cs L16](../src/ClinicBooking.Domain/BacSi.cs#L16) | [BacSi.cs L66](../src/ClinicBooking.Domain/BacSi.cs#L66) |
| `BacSi.kiemTraBacSiVaChuyenKhoaHoatDong` | [BacSi.cs L85](../src/ClinicBooking.Domain/BacSi.cs#L85) | [ScheduleEngine.cs L194](../src/ClinicBooking.Domain/ScheduleEngine.cs#L194), [Schedules.cs L33](../src/ClinicBooking.Application/Schedules.cs#L33) |
| `BacSi.kiemTraHoSoBacSiTuongUng` | [BacSi.cs L27](../src/ClinicBooking.Domain/BacSi.cs#L27) | [AccountManagement.cs L45](../src/ClinicBooking.Application/AccountManagement.cs#L45) |
| `BacSi.kiemTraHoSoBacSiVaLienKetTaiKhoan` | [BacSi.cs L20](../src/ClinicBooking.Domain/BacSi.cs#L20) | [AccountManagement.cs L38](../src/ClinicBooking.Application/AccountManagement.cs#L38) |
| `BacSi.kiemTraHoatDongBacSiVaKhoa` | [BacSi.cs L32](../src/ClinicBooking.Domain/BacSi.cs#L32) | [Booking.cs L23](../src/ClinicBooking.Domain/Booking.cs#L23) |
| `BacSi.kiemTraMaBacSiDuyNhat` | [BacSi.cs L37](../src/ClinicBooking.Domain/BacSi.cs#L37) | [BacSiManagement.cs L30](../src/ClinicBooking.Application/BacSiManagement.cs#L30) |
| `BacSi.kiemTraThongTinVaChuyenKhoa` | [BacSi.cs L45](../src/ClinicBooking.Domain/BacSi.cs#L45) | [Catalogs.cs L19](../src/ClinicBooking.Domain/Catalogs.cs#L19) |
| `BacSi.layBacSiHoatDong` | [BacSi.cs L74](../src/ClinicBooking.Domain/BacSi.cs#L74) | [Lookup.cs L23](../src/ClinicBooking.Application/Lookup.cs#L23) |
| `BacSi.layThongTinCongKhai` | [BacSi.cs L80](../src/ClinicBooking.Domain/BacSi.cs#L80) | [Lookup.cs L30](../src/ClinicBooking.Application/Lookup.cs#L30), [Lookup.cs L39](../src/ClinicBooking.Application/Lookup.cs#L39) |
| `BacSi.layThongTinHoSoHienTai` | [BacSi.cs L39](../src/ClinicBooking.Domain/BacSi.cs#L39) | [BacSi.cs L81](../src/ClinicBooking.Domain/BacSi.cs#L81), [Catalogs.cs L17](../src/ClinicBooking.Domain/Catalogs.cs#L17), [BacSiManagement.cs L9](../src/ClinicBooking.Application/BacSiManagement.cs#L9) |
| `BacSi.layTrangThaiHienTai` | [BacSi.cs L78](../src/ClinicBooking.Domain/BacSi.cs#L78) | [Lookup.cs L31](../src/ClinicBooking.Application/Lookup.cs#L31) |
| `BacSi.ngungHoatDong` | [BacSi.cs L18](../src/ClinicBooking.Domain/BacSi.cs#L18) | [BacSi.cs L67](../src/ClinicBooking.Domain/BacSi.cs#L67) |
| `BacSi.taoHoSoBacSi` | [BacSi.cs L54](../src/ClinicBooking.Domain/BacSi.cs#L54) | [BacSiManagement.cs L15](../src/ClinicBooking.Application/BacSiManagement.cs#L15) |
| `BacSi.timBacSiTheoChuyenKhoa` | [BacSi.cs L76](../src/ClinicBooking.Domain/BacSi.cs#L76) | [BacSi.cs L74](../src/ClinicBooking.Domain/BacSi.cs#L74), [Lookup.cs L25](../src/ClinicBooking.Application/Lookup.cs#L25) |
| `BacSi.xacDinhQuyTacVaCaTheoNgayLienQuan` | [BacSi.cs L52](../src/ClinicBooking.Domain/BacSi.cs#L52) | [Catalogs.cs L20](../src/ClinicBooking.Domain/Catalogs.cs#L20) |
| `BenhNhan.capNhatHoTen` | [BenhNhan.cs L10](../src/ClinicBooking.Domain/BenhNhan.cs#L10) | [TaiKhoan.cs L135](../src/ClinicBooking.Domain/TaiKhoan.cs#L135) |
| `BenhNhan.capNhatNgaySinh` | [BenhNhan.cs L12](../src/ClinicBooking.Domain/BenhNhan.cs#L12) | [TaiKhoan.cs L135](../src/ClinicBooking.Domain/TaiKhoan.cs#L135) |
| `CaTheoNgay.danhDauChinhRieng` | [CaTheoNgay.cs L26](../src/ClinicBooking.Domain/CaTheoNgay.cs#L26) | [ScheduleEngine.cs L306](../src/ClinicBooking.Domain/ScheduleEngine.cs#L306) |
| `CaTheoNgay.dong` | [CaTheoNgay.cs L22](../src/ClinicBooking.Domain/CaTheoNgay.cs#L22) | [ScheduleEngine.cs L307](../src/ClinicBooking.Domain/ScheduleEngine.cs#L307) |
| `CaTheoNgay.moLai` | [CaTheoNgay.cs L24](../src/ClinicBooking.Domain/CaTheoNgay.cs#L24) | [ScheduleEngine.cs L307](../src/ClinicBooking.Domain/ScheduleEngine.cs#L307) |
| `CaTheoNgay.themKhungGio` | [CaTheoNgay.cs L15](../src/ClinicBooking.Domain/CaTheoNgay.cs#L15) | [ScheduleEngine.cs L295](../src/ClinicBooking.Domain/ScheduleEngine.cs#L295) |
| `ChuyenKhoa.capNhatThongTin` | [ChuyenKhoa.cs L12](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L12) | [ChuyenKhoa.cs L38](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L38) |
| `ChuyenKhoa.capNhatVaNgungSinhCaNeuNgungHoatDong` | [ChuyenKhoa.cs L32](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L32) | [ChuyenKhoaManagement.cs L24](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L24) |
| `ChuyenKhoa.kiemTraChuyenKhoaHoatDong` | [ChuyenKhoa.cs L16](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L16) | [BacSi.cs L49](../src/ClinicBooking.Domain/BacSi.cs#L49), [BacSiManagement.cs L31](../src/ClinicBooking.Application/BacSiManagement.cs#L31) |
| `ChuyenKhoa.kiemTraHoatDong` | [ChuyenKhoa.cs L58](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L58) | [BacSi.cs L87](../src/ClinicBooking.Domain/BacSi.cs#L87), [Lookup.cs L31](../src/ClinicBooking.Application/Lookup.cs#L31) |
| `ChuyenKhoa.kiemTraMaChuyenKhoaDuyNhat` | [ChuyenKhoa.cs L18](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L18) | [ChuyenKhoaManagement.cs L33](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L33) |
| `ChuyenKhoa.kiemTraTrangThaiHienTai` | [ChuyenKhoa.cs L56](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L56) | [ChuyenKhoa.cs L16](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L16), [ChuyenKhoa.cs L58](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L58), [Lookup.cs L12](../src/ClinicBooking.Application/Lookup.cs#L12) |
| `ChuyenKhoa.layChuyenKhoaHoatDong` | [ChuyenKhoa.cs L45](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L45) | [Lookup.cs L8](../src/ClinicBooking.Application/Lookup.cs#L8), [Lookup.cs L23](../src/ClinicBooking.Application/Lookup.cs#L23) |
| `ChuyenKhoa.layThongTinChuyenKhoa` | [ChuyenKhoa.cs L60](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L60) | [ChuyenKhoa.cs L26](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L26), [Lookup.cs L41](../src/ClinicBooking.Application/Lookup.cs#L41) |
| `ChuyenKhoa.layThongTinHienTai` | [ChuyenKhoa.cs L26](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L26) | [Catalogs.cs L28](../src/ClinicBooking.Domain/Catalogs.cs#L28), [ChuyenKhoaManagement.cs L9](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L9) |
| `ChuyenKhoa.ngungHoatDong` | [ChuyenKhoa.cs L14](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L14) | [ChuyenKhoa.cs L38](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L38) |
| `ChuyenKhoa.taoChuyenKhoa` | [ChuyenKhoa.cs L20](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L20) | [ChuyenKhoaManagement.cs L18](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L18) |
| `ChuyenKhoa.timChuyenKhoaHoatDong` | [ChuyenKhoa.cs L47](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L47) | [ChuyenKhoa.cs L45](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L45), [Lookup.cs L9](../src/ClinicBooking.Application/Lookup.cs#L9) |
| `ChuyenKhoa.xacDinhBacSiLienQuan` | [ChuyenKhoa.cs L30](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L30) | [Catalogs.cs L32](../src/ClinicBooking.Domain/Catalogs.cs#L32) |
| `ChuyenKhoa.xacDinhQuyTacVaCaTheoNgayTheoKhoa` | [ChuyenKhoa.cs L28](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L28) | [Catalogs.cs L31](../src/ClinicBooking.Domain/Catalogs.cs#L31) |
| `DieuKhienBacSi.deXuatCapNhatBacSi` | [BacSiManagement.cs L11](../src/ClinicBooking.Application/BacSiManagement.cs#L11) | [CatalogForms.cs L36](../src/ClinicBooking.WinForms/CatalogForms.cs#L36) |
| `DieuKhienBacSi.deXuatThemBacSi` | [BacSiManagement.cs L10](../src/ClinicBooking.Application/BacSiManagement.cs#L10) | [CatalogForms.cs L36](../src/ClinicBooking.WinForms/CatalogForms.cs#L36) |
| `DieuKhienBacSi.kiemTraThongTinBatBuocVaHopLe` | [BacSiManagement.cs L7](../src/ClinicBooking.Application/BacSiManagement.cs#L7) | [BacSiManagement.cs L29](../src/ClinicBooking.Application/BacSiManagement.cs#L29) |
| `DieuKhienBacSi.xacNhanCapNhatBacSi` | [BacSiManagement.cs L19](../src/ClinicBooking.Application/BacSiManagement.cs#L19) | [CatalogForms.cs L36](../src/ClinicBooking.WinForms/CatalogForms.cs#L36) |
| `DieuKhienBacSi.xacNhanThemBacSi` | [BacSiManagement.cs L12](../src/ClinicBooking.Application/BacSiManagement.cs#L12) | [CatalogForms.cs L36](../src/ClinicBooking.WinForms/CatalogForms.cs#L36) |
| `DieuKhienBacSi.xemBacSiCanSua` | [BacSiManagement.cs L9](../src/ClinicBooking.Application/BacSiManagement.cs#L9) | [CatalogForms.cs L36](../src/ClinicBooking.WinForms/CatalogForms.cs#L36) |
| `DieuKhienChuyenKhoa.chonChuyenKhoa` | [Lookup.cs L10](../src/ClinicBooking.Application/Lookup.cs#L10) | [LookupForms.cs L23](../src/ClinicBooking.WinForms/LookupForms.cs#L23) |
| `DieuKhienChuyenKhoa.deXuatCapNhatChuyenKhoa` | [ChuyenKhoaManagement.cs L11](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L11) | [CatalogForms.cs L37](../src/ClinicBooking.WinForms/CatalogForms.cs#L37) |
| `DieuKhienChuyenKhoa.deXuatThemChuyenKhoa` | [ChuyenKhoaManagement.cs L10](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L10) | [CatalogForms.cs L37](../src/ClinicBooking.WinForms/CatalogForms.cs#L37) |
| `DieuKhienChuyenKhoa.ghiNhanLuaChonChuyenKhoa` | [Lookup.cs L17](../src/ClinicBooking.Application/Lookup.cs#L17) | [Lookup.cs L14](../src/ClinicBooking.Application/Lookup.cs#L14) |
| `DieuKhienChuyenKhoa.kiemTraThongTinBatBuocVaHopLe` | [ChuyenKhoaManagement.cs L7](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L7) | [ChuyenKhoaManagement.cs L32](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L32) |
| `DieuKhienChuyenKhoa.kiemTraThongTinChuyenKhoa` | [ChuyenKhoaManagement.cs L8](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L8) | [ChuyenKhoaManagement.cs L12](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L12) |
| `DieuKhienChuyenKhoa.moTraCuu` | [Lookup.cs L8](../src/ClinicBooking.Application/Lookup.cs#L8) | [LookupForms.cs L15](../src/ClinicBooking.WinForms/LookupForms.cs#L15) |
| `DieuKhienChuyenKhoa.traCuu` | [Lookup.cs L9](../src/ClinicBooking.Application/Lookup.cs#L9) | [LookupForms.cs L15](../src/ClinicBooking.WinForms/LookupForms.cs#L15) |
| `DieuKhienChuyenKhoa.xacNhanCapNhatChuyenKhoa` | [ChuyenKhoaManagement.cs L22](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L22) | [CatalogForms.cs L37](../src/ClinicBooking.WinForms/CatalogForms.cs#L37) |
| `DieuKhienChuyenKhoa.xacNhanThemChuyenKhoa` | [ChuyenKhoaManagement.cs L15](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L15) | [CatalogForms.cs L37](../src/ClinicBooking.WinForms/CatalogForms.cs#L37) |
| `DieuKhienChuyenKhoa.xemChuyenKhoaCanSua` | [ChuyenKhoaManagement.cs L9](../src/ClinicBooking.Application/ChuyenKhoaManagement.cs#L9) | [CatalogForms.cs L37](../src/ClinicBooking.WinForms/CatalogForms.cs#L37) |
| `DieuKhienDangKy.dangKy` | [Profiles.cs L8](../src/ClinicBooking.Application/Profiles.cs#L8) | [PersonalForms.cs L19](../src/ClinicBooking.WinForms/PersonalForms.cs#L19) |
| `DieuKhienDangKy.kiemTraThongTin` | [Profiles.cs L15](../src/ClinicBooking.Application/Profiles.cs#L15) | [Profiles.cs L10](../src/ClinicBooking.Application/Profiles.cs#L10) |
| `DieuKhienDangNhap.dangNhap` | [Sessions.cs L50](../src/ClinicBooking.Application/Sessions.cs#L50) | [ManHinhDangNhap.cs L40](../src/ClinicBooking.WinForms/ManHinhDangNhap.cs#L40) |
| `DieuKhienDatLich.ganBenhNhanTuTaiKhoanDangNhap` | [Booking.cs L16](../src/ClinicBooking.Application/Booking.cs#L16) | [Booking.cs L15](../src/ClinicBooking.Application/Booking.cs#L15) |
| `DieuKhienDatLich.kiemTraBenhNhanDatLich` | [Booking.cs L20](../src/ClinicBooking.Application/Booking.cs#L20) | [ManHinhDatLich.cs L19](../src/ClinicBooking.WinForms/ManHinhDatLich.cs#L19) |
| `DieuKhienDatLich.kiemTraBenhNhanDuocChon` | [Booking.cs L19](../src/ClinicBooking.Application/Booking.cs#L19) | [Booking.cs L18](../src/ClinicBooking.Application/Booking.cs#L18) |
| `DieuKhienDatLich.kiemTraHoSoVaPhamViTheoVaiTro` | [Booking.cs L21](../src/ClinicBooking.Application/Booking.cs#L21) | [Booking.cs L20](../src/ClinicBooking.Application/Booking.cs#L20), [Booking.cs L29](../src/ClinicBooking.Application/Booking.cs#L29), [Booking.cs L40](../src/ClinicBooking.Application/Booking.cs#L40) |
| `DieuKhienDatLich.layHoSoBenhNhanDangNhap` | [Booking.cs L15](../src/ClinicBooking.Application/Booking.cs#L15) | [ManHinhDatLich.cs L36](../src/ClinicBooking.WinForms/ManHinhDatLich.cs#L36) |
| `DieuKhienDatLich.xacDinhBenhNhan` | [Booking.cs L18](../src/ClinicBooking.Application/Booking.cs#L18) | [ManHinhDatLich.cs L30](../src/ClinicBooking.WinForms/ManHinhDatLich.cs#L30) |
| `DieuKhienDatLich.xacNhanDatLich` | [Booking.cs L34](../src/ClinicBooking.Application/Booking.cs#L34) | [ManHinhDatLich.cs L55](../src/ClinicBooking.WinForms/ManHinhDatLich.cs#L55) |
| `DieuKhienDatLich.xemTomTatDatLich` | [Booking.cs L27](../src/ClinicBooking.Application/Booking.cs#L27) | [ManHinhDatLich.cs L47](../src/ClinicBooking.WinForms/ManHinhDatLich.cs#L47) |
| `DieuKhienDieuKienDat.kiemTraDieuKienDat` | [Booking.cs L9](../src/ClinicBooking.Application/Booking.cs#L9) | [Appointments.cs L59](../src/ClinicBooking.Application/Appointments.cs#L59), [Booking.cs L30](../src/ClinicBooking.Application/Booking.cs#L30) |
| `DieuKhienHoSo.capNhatHoSo` | [Profiles.cs L21](../src/ClinicBooking.Application/Profiles.cs#L21) | [PersonalForms.cs L41](../src/ClinicBooking.WinForms/PersonalForms.cs#L41) |
| `DieuKhienHoSo.kiemTraChuSoHuuVaThongTin` | [Profiles.cs L28](../src/ClinicBooking.Application/Profiles.cs#L28) | [Profiles.cs L23](../src/ClinicBooking.Application/Profiles.cs#L23) |
| `DieuKhienHoSo.xemHoSoCaNhan` | [Profiles.cs L20](../src/ClinicBooking.Application/Profiles.cs#L20) | [PersonalForms.cs L31](../src/ClinicBooking.WinForms/PersonalForms.cs#L31) |
| `DieuKhienKhungGio.locKhungTrongDangMoChuaBatDau` | [Lookup.cs L61](../src/ClinicBooking.Application/Lookup.cs#L61) | [Lookup.cs L58](../src/ClinicBooking.Application/Lookup.cs#L58) |
| `DieuKhienKhungGio.xemKhungGio` | [Lookup.cs L54](../src/ClinicBooking.Application/Lookup.cs#L54) | [LookupForms.cs L103](../src/ClinicBooking.WinForms/LookupForms.cs#L103) |
| `DieuKhienLichHen.deXuatDoiLich` | [Appointments.cs L55](../src/ClinicBooking.Application/Appointments.cs#L55) | [ManHinhLichHen.cs L69](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L69) |
| `DieuKhienLichHen.deXuatHuyLich` | [Appointments.cs L62](../src/ClinicBooking.Application/Appointments.cs#L62) | [ManHinhLichHen.cs L62](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L62) |
| `DieuKhienLichHen.kiemTraLuaChonVaLyDoHoTro` | [Appointments.cs L50](../src/ClinicBooking.Application/Appointments.cs#L50) | [Appointments.cs L58](../src/ClinicBooking.Application/Appointments.cs#L58), [Appointments.cs L98](../src/ClinicBooking.Application/Appointments.cs#L98) |
| `DieuKhienLichHen.kiemTraLyDoHoTroNeuLaNhanVien` | [Appointments.cs L46](../src/ClinicBooking.Application/Appointments.cs#L46) | [Appointments.cs L53](../src/ClinicBooking.Application/Appointments.cs#L53), [Appointments.cs L65](../src/ClinicBooking.Application/Appointments.cs#L65), [Appointments.cs L92](../src/ClinicBooking.Application/Appointments.cs#L92) |
| `DieuKhienLichHen.kiemTraQuyenTrangThaiVaBR06` | [Appointments.cs L39](../src/ClinicBooking.Application/Appointments.cs#L39) | [Appointments.cs L36](../src/ClinicBooking.Application/Appointments.cs#L36), [Appointments.cs L38](../src/ClinicBooking.Application/Appointments.cs#L38), [Appointments.cs L57](../src/ClinicBooking.Application/Appointments.cs#L57), [Appointments.cs L64](../src/ClinicBooking.Application/Appointments.cs#L64), [Appointments.cs L88](../src/ClinicBooking.Application/Appointments.cs#L88) |
| `DieuKhienLichHen.kiemTraQuyenXemLich` | [Appointments.cs L25](../src/ClinicBooking.Application/Appointments.cs#L25) | [Appointments.cs L21](../src/ClinicBooking.Application/Appointments.cs#L21) |
| `DieuKhienLichHen.moDoiLich` | [Appointments.cs L35](../src/ClinicBooking.Application/Appointments.cs#L35) | [ManHinhLichHen.cs L57](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L57) |
| `DieuKhienLichHen.moHuyLich` | [Appointments.cs L37](../src/ClinicBooking.Application/Appointments.cs#L37) | [ManHinhLichHen.cs L57](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L57) |
| `DieuKhienLichHen.traCuuLichHen` | [Appointments.cs L28](../src/ClinicBooking.Application/Appointments.cs#L28) | [ManHinhLichHen.cs L24](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L24) |
| `DieuKhienLichHen.xacDinhThaoTacHopLeTheoTrangThai` | [Appointments.cs L32](../src/ClinicBooking.Application/Appointments.cs#L32) | [Appointments.cs L31](../src/ClinicBooking.Application/Appointments.cs#L31) |
| `DieuKhienLichHen.xacDinhThaoTacTheoVaiTroVaBR06` | [Appointments.cs L26](../src/ClinicBooking.Application/Appointments.cs#L26) | [Appointments.cs L23](../src/ClinicBooking.Application/Appointments.cs#L23), [Appointments.cs L33](../src/ClinicBooking.Application/Appointments.cs#L33) |
| `DieuKhienLichHen.xacNhanDoiLich` | [Appointments.cs L69](../src/ClinicBooking.Application/Appointments.cs#L69) | [ManHinhLichHen.cs L78](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L78) |
| `DieuKhienLichHen.xacNhanHuyLich` | [Appointments.cs L70](../src/ClinicBooking.Application/Appointments.cs#L70) | [ManHinhLichHen.cs L78](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L78) |
| `DieuKhienLichHen.xemChiTiet` | [Appointments.cs L19](../src/ClinicBooking.Application/Appointments.cs#L19) | [ManHinhLichHen.cs L38](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L38), [ManHinhThongBao.cs L30](../src/ClinicBooking.WinForms/ManHinhThongBao.cs#L30) |
| `DieuKhienLichHen.xemDanhSachLichHen` | [Appointments.cs L14](../src/ClinicBooking.Application/Appointments.cs#L14) | [ManHinhLichHen.cs L24](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L24) |
| `DieuKhienLichHen.xemLichDaChon` | [Appointments.cs L30](../src/ClinicBooking.Application/Appointments.cs#L30) | [ManHinhLichHen.cs L38](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L38) |
| `DieuKhienLichLamViec.deNghiDong` | [Schedules.cs L65](../src/ClinicBooking.Application/Schedules.cs#L65) | [ManHinhLichLamViec.cs L87](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L87) |
| `DieuKhienLichLamViec.deXuatDieuChinh` | [Schedules.cs L47](../src/ClinicBooking.Application/Schedules.cs#L47) | [ManHinhLichLamViec.cs L88](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L88) |
| `DieuKhienLichLamViec.deXuatTaoLich` | [Schedules.cs L22](../src/ClinicBooking.Application/Schedules.cs#L22) | [ManHinhLichLamViec.cs L85](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L85) |
| `DieuKhienLichLamViec.kiemTraKhoangNgayHuuHanVaGioCa` | [Schedules.cs L38](../src/ClinicBooking.Application/Schedules.cs#L38) | [Schedules.cs L32](../src/ClinicBooking.Application/Schedules.cs#L32) |
| `DieuKhienLichLamViec.xacNhanDieuChinh` | [Schedules.cs L62](../src/ClinicBooking.Application/Schedules.cs#L62) | [ManHinhLichLamViec.cs L98](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L98) |
| `DieuKhienLichLamViec.xacNhanDongKhungGio` | [Schedules.cs L75](../src/ClinicBooking.Application/Schedules.cs#L75) | [ManHinhLichLamViec.cs L97](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L97) |
| `DieuKhienLichLamViec.xacNhanTaoLich` | [Schedules.cs L44](../src/ClinicBooking.Application/Schedules.cs#L44) | [ManHinhLichLamViec.cs L96](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L96) |
| `DieuKhienLichLamViec.xemCaVaKhungGioTheoNgay` | [Schedules.cs L19](../src/ClinicBooking.Application/Schedules.cs#L19) | [ManHinhLichLamViec.cs L38](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L38) |
| `DieuKhienLichLamViec.xemLichCanDieuChinh` | [Schedules.cs L15](../src/ClinicBooking.Application/Schedules.cs#L15) | [ManHinhLichLamViec.cs L29](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L29) |
| `DieuKhienLichLamViec.xemLichLamViec` | [Schedules.cs L8](../src/ClinicBooking.Application/Schedules.cs#L8) | [ManHinhLichLamViec.cs L39](../src/ClinicBooking.WinForms/ManHinhLichLamViec.cs#L39) |
| `DieuKhienMatKhau.doiMatKhau` | [Profiles.cs L36](../src/ClinicBooking.Application/Profiles.cs#L36) | [PersonalForms.cs L53](../src/ClinicBooking.WinForms/PersonalForms.cs#L53) |
| `DieuKhienMatKhau.kiemTraChinhSachMatKhauMoi` | [Profiles.cs L44](../src/ClinicBooking.Application/Profiles.cs#L44) | [Profiles.cs L39](../src/ClinicBooking.Application/Profiles.cs#L39) |
| `DieuKhienTaiKhoan.deXuatCapNhatTaiKhoan` | [AccountManagement.cs L21](../src/ClinicBooking.Application/AccountManagement.cs#L21) | [ManHinhTaiKhoan.cs L39](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs#L39) |
| `DieuKhienTaiKhoan.deXuatCapTaiKhoan` | [AccountManagement.cs L12](../src/ClinicBooking.Application/AccountManagement.cs#L12) | [ManHinhTaiKhoan.cs L29](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs#L29) |
| `DieuKhienTaiKhoan.deXuatPhanQuyen` | [AccountManagement.cs L26](../src/ClinicBooking.Application/AccountManagement.cs#L26) | [ManHinhTaiKhoan.cs L39](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs#L39) |
| `DieuKhienTaiKhoan.kiemTraPhienVaQuyenPhanQuyen` | [AccountManagement.cs L24](../src/ClinicBooking.Application/AccountManagement.cs#L24) | [AccountManagement.cs L42](../src/ClinicBooking.Application/AccountManagement.cs#L42) |
| `DieuKhienTaiKhoan.kiemTraThongTinBatBuocVaVaiTro` | [AccountManagement.cs L7](../src/ClinicBooking.Application/AccountManagement.cs#L7) | [AccountManagement.cs L36](../src/ClinicBooking.Application/AccountManagement.cs#L36) |
| `DieuKhienTaiKhoan.xacNhanCapNhatTaiKhoan` | [AccountManagement.cs L22](../src/ClinicBooking.Application/AccountManagement.cs#L22) | [ManHinhTaiKhoan.cs L41](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs#L41) |
| `DieuKhienTaiKhoan.xacNhanCapTaiKhoan` | [AccountManagement.cs L13](../src/ClinicBooking.Application/AccountManagement.cs#L13) | [ManHinhTaiKhoan.cs L30](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs#L30) |
| `DieuKhienTaiKhoan.xacNhanPhanQuyen` | [AccountManagement.cs L27](../src/ClinicBooking.Application/AccountManagement.cs#L27) | [ManHinhTaiKhoan.cs L41](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs#L41) |
| `DieuKhienTaiKhoan.xemTaiKhoan` | [AccountManagement.cs L20](../src/ClinicBooking.Application/AccountManagement.cs#L20) | [ManHinhTaiKhoan.cs L20](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs#L20) |
| `DieuKhienTaiKhoan.xemVaiTroTaiKhoan` | [AccountManagement.cs L23](../src/ClinicBooking.Application/AccountManagement.cs#L23) | [ManHinhTaiKhoan.cs L36](../src/ClinicBooking.WinForms/ManHinhTaiKhoan.cs#L36) |
| `DieuKhienThongBao.kiemTraThongBaoThuocTaiKhoanDangNhap` | [Notifications.cs L13](../src/ClinicBooking.Application/Notifications.cs#L13) | [Notifications.cs L20](../src/ClinicBooking.Application/Notifications.cs#L20) |
| `DieuKhienThongBao.xacDinhTaiKhoanBenhNhanDangNhap` | [Notifications.cs L9](../src/ClinicBooking.Application/Notifications.cs#L9) | [Notifications.cs L12](../src/ClinicBooking.Application/Notifications.cs#L12) |
| `DieuKhienThongBao.xemDanhSachThongBao` | [Notifications.cs L11](../src/ClinicBooking.Application/Notifications.cs#L11) | [ManHinhThongBao.cs L17](../src/ClinicBooking.WinForms/ManHinhThongBao.cs#L17) |
| `DieuKhienThongBao.xemThongBao` | [Notifications.cs L17](../src/ClinicBooking.Application/Notifications.cs#L17) | [ManHinhThongBao.cs L26](../src/ClinicBooking.WinForms/ManHinhThongBao.cs#L26) |
| `DieuKhienTiepNhan.ghiNhanKhongDen` | [Reception.cs L27](../src/ClinicBooking.Application/Reception.cs#L27) | [ManHinhTiepNhan.cs L26](../src/ClinicBooking.WinForms/ManHinhTiepNhan.cs#L26) |
| `DieuKhienTiepNhan.kiemTraQuyenThoiDiemVaTrangThai` | [Reception.cs L14](../src/ClinicBooking.Application/Reception.cs#L14) | [Reception.cs L29](../src/ClinicBooking.Application/Reception.cs#L29) |
| `DieuKhienTiepNhan.kiemTraQuyenTrangThaiNgayVaGio` | [Reception.cs L10](../src/ClinicBooking.Application/Reception.cs#L10) | [Reception.cs L23](../src/ClinicBooking.Application/Reception.cs#L23) |
| `DieuKhienTiepNhan.xacNhanDenKham` | [Reception.cs L18](../src/ClinicBooking.Application/Reception.cs#L18) | [ManHinhTiepNhan.cs L26](../src/ClinicBooking.WinForms/ManHinhTiepNhan.cs#L26) |
| `DieuKhienTiepNhan.xemLichQuaGio` | [Reception.cs L8](../src/ClinicBooking.Application/Reception.cs#L8) | [ManHinhTiepNhan.cs L16](../src/ClinicBooking.WinForms/ManHinhTiepNhan.cs#L16) |
| `DieuKhienTiepNhan.xemLichTiepNhan` | [Reception.cs L7](../src/ClinicBooking.Application/Reception.cs#L7) | [ManHinhTiepNhan.cs L16](../src/ClinicBooking.WinForms/ManHinhTiepNhan.cs#L16) |
| `DieuKhienTraCuuBacSi.chiLayThongTinDaCongBo` | [Lookup.cs L48](../src/ClinicBooking.Application/Lookup.cs#L48) | [Lookup.cs L46](../src/ClinicBooking.Application/Lookup.cs#L46) |
| `DieuKhienTraCuuBacSi.chonBacSi` | [Lookup.cs L26](../src/ClinicBooking.Application/Lookup.cs#L26) | [LookupForms.cs L60](../src/ClinicBooking.WinForms/LookupForms.cs#L60) |
| `DieuKhienTraCuuBacSi.ghiNhanLuaChonBacSi` | [Lookup.cs L35](../src/ClinicBooking.Application/Lookup.cs#L35) | [Lookup.cs L33](../src/ClinicBooking.Application/Lookup.cs#L33) |
| `DieuKhienTraCuuBacSi.moTraCuu` | [Lookup.cs L22](../src/ClinicBooking.Application/Lookup.cs#L22) | [LookupForms.cs L47](../src/ClinicBooking.WinForms/LookupForms.cs#L47) |
| `DieuKhienTraCuuBacSi.timBacSi` | [Lookup.cs L24](../src/ClinicBooking.Application/Lookup.cs#L24) | [LookupForms.cs L43](../src/ClinicBooking.WinForms/LookupForms.cs#L43) |
| `DieuKhienTraCuuBacSi.tongHopThongTinCongKhai` | [Lookup.cs L49](../src/ClinicBooking.Application/Lookup.cs#L49) | [Lookup.cs L46](../src/ClinicBooking.Application/Lookup.cs#L46) |
| `DieuKhienTraCuuBacSi.xemThongTinBacSi` | [Lookup.cs L37](../src/ClinicBooking.Application/Lookup.cs#L37) | [LookupForms.cs L88](../src/ClinicBooking.WinForms/LookupForms.cs#L88) |
| `HoSoBenhNhan.taoHoSoBenhNhan` | [HoSoBenhNhan.cs L7](../src/ClinicBooking.Domain/HoSoBenhNhan.cs#L7) | [Profiles.cs L13](../src/ClinicBooking.Application/Profiles.cs#L13) |
| `KhungGio.chuaBatDau` | [KhungGio.cs L11](../src/ClinicBooking.Domain/KhungGio.cs#L11) | [Booking.cs L15](../src/ClinicBooking.Domain/Booking.cs#L15), [LichHen.cs L61](../src/ClinicBooking.Domain/LichHen.cs#L61), [LichHen.cs L102](../src/ClinicBooking.Domain/LichHen.cs#L102) |
| `KhungGio.dong` | [KhungGio.cs L13](../src/ClinicBooking.Domain/KhungGio.cs#L13) | [ScheduleEngine.cs L312](../src/ClinicBooking.Domain/ScheduleEngine.cs#L312) |
| `KhungGio.moLai` | [KhungGio.cs L15](../src/ClinicBooking.Domain/KhungGio.cs#L15) | [ScheduleEngine.cs L312](../src/ClinicBooking.Domain/ScheduleEngine.cs#L312) |
| `LichHen.coTheDoiHuy` | [LichHen.cs L12](../src/ClinicBooking.Domain/LichHen.cs#L12) | [LichHen.cs L61](../src/ClinicBooking.Domain/LichHen.cs#L61), [LichHen.cs L73](../src/ClinicBooking.Domain/LichHen.cs#L73), [Appointments.cs L27](../src/ClinicBooking.Application/Appointments.cs#L27), [Appointments.cs L42](../src/ClinicBooking.Application/Appointments.cs#L42), [ManHinhLichHen.cs L93](../src/ClinicBooking.WinForms/ManHinhLichHen.cs#L93) |
| `LichHen.datLichVaChiemChoNeuConHopLe` | [LichHen.cs L89](../src/ClinicBooking.Domain/LichHen.cs#L89) | [Booking.cs L43](../src/ClinicBooking.Application/Booking.cs#L43) |
| `LichHen.doiKhungGio` | [LichHen.cs L15](../src/ClinicBooking.Domain/LichHen.cs#L15) | [LichHen.cs L62](../src/ClinicBooking.Domain/LichHen.cs#L62) |
| `LichHen.doiLichChuyenChoVaGhiLichSuNeuHopLe` | [LichHen.cs L51](../src/ClinicBooking.Domain/LichHen.cs#L51) | [Appointments.cs L99](../src/ClinicBooking.Application/Appointments.cs#L99) |
| `LichHen.ghiKhongDenNeuVanDuDieuKien` | [LichHen.cs L135](../src/ClinicBooking.Domain/LichHen.cs#L135) | [Reception.cs L30](../src/ClinicBooking.Application/Reception.cs#L30) |
| `LichHen.ghiNhanKhongDen` | [LichHen.cs L34](../src/ClinicBooking.Domain/LichHen.cs#L34) | [LichHen.cs L140](../src/ClinicBooking.Domain/LichHen.cs#L140) |
| `LichHen.huy` | [LichHen.cs L21](../src/ClinicBooking.Domain/LichHen.cs#L21) | [LichHen.cs L74](../src/ClinicBooking.Domain/LichHen.cs#L74) |
| `LichHen.huyNeuDuQuyenVaBR06` | [LichHen.cs L66](../src/ClinicBooking.Domain/LichHen.cs#L66) | [Appointments.cs L85](../src/ClinicBooking.Application/Appointments.cs#L85), [Appointments.cs L93](../src/ClinicBooking.Application/Appointments.cs#L93) |
| `LichHen.kiemTraGiaoNhau` | [LichHen.cs L82](../src/ClinicBooking.Domain/LichHen.cs#L82) | [Booking.cs L30](../src/ClinicBooking.Domain/Booking.cs#L30) |
| `LichHen.kiemTraLichDangChiemKhungGio` | [LichHen.cs L78](../src/ClinicBooking.Domain/LichHen.cs#L78) | [Booking.cs L28](../src/ClinicBooking.Domain/Booking.cs#L28) |
| `LichHen.layChiTietVaTrangThaiHienTai` | [LichHen.cs L47](../src/ClinicBooking.Domain/LichHen.cs#L47) | [Appointments.cs L22](../src/ClinicBooking.Application/Appointments.cs#L22), [Appointments.cs L31](../src/ClinicBooking.Application/Appointments.cs#L31) |
| `LichHen.layLichDangChiemTrongPhamVi` | [LichHen.cs L149](../src/ClinicBooking.Domain/LichHen.cs#L149) | [ScheduleEngine.cs L244](../src/ClinicBooking.Domain/ScheduleEngine.cs#L244), [Schedules.cs L71](../src/ClinicBooking.Application/Schedules.cs#L71) |
| `LichHen.layLichDeKiemTraQuyen` | [LichHen.cs L49](../src/ClinicBooking.Domain/LichHen.cs#L49) | [LichHen.cs L54](../src/ClinicBooking.Domain/LichHen.cs#L54), [LichHen.cs L69](../src/ClinicBooking.Domain/LichHen.cs#L69), [LichHen.cs L127](../src/ClinicBooking.Domain/LichHen.cs#L127), [LichHen.cs L138](../src/ClinicBooking.Domain/LichHen.cs#L138), [Appointments.cs L36](../src/ClinicBooking.Application/Appointments.cs#L36), [Appointments.cs L38](../src/ClinicBooking.Application/Appointments.cs#L38), [Appointments.cs L57](../src/ClinicBooking.Application/Appointments.cs#L57), [Appointments.cs L64](../src/ClinicBooking.Application/Appointments.cs#L64), [Appointments.cs L80](../src/ClinicBooking.Application/Appointments.cs#L80) |
| `LichHen.layLichHenConHieuLuc` | [LichHen.cs L117](../src/ClinicBooking.Domain/LichHen.cs#L117) | [Lookup.cs L57](../src/ClinicBooking.Application/Lookup.cs#L57) |
| `LichHen.layLichHenLienQuan` | [LichHen.cs L152](../src/ClinicBooking.Domain/LichHen.cs#L152) | [ScheduleEngine.cs L210](../src/ClinicBooking.Domain/ScheduleEngine.cs#L210), [Schedules.cs L17](../src/ClinicBooking.Application/Schedules.cs#L17) |
| `LichHen.layLichVaTrangThaiHienTai` | [LichHen.cs L120](../src/ClinicBooking.Domain/LichHen.cs#L120) | [Reception.cs L7](../src/ClinicBooking.Application/Reception.cs#L7), [Reception.cs L12](../src/ClinicBooking.Application/Reception.cs#L12) |
| `LichHen.layTrangThaiVaGioKetThuc` | [LichHen.cs L122](../src/ClinicBooking.Domain/LichHen.cs#L122) | [Reception.cs L8](../src/ClinicBooking.Application/Reception.cs#L8), [Reception.cs L16](../src/ClinicBooking.Application/Reception.cs#L16) |
| `LichHen.tiepNhan` | [LichHen.cs L27](../src/ClinicBooking.Domain/LichHen.cs#L27) | [LichHen.cs L129](../src/ClinicBooking.Domain/LichHen.cs#L129) |
| `LichHen.tiepNhanNeuVanDuDieuKien` | [LichHen.cs L124](../src/ClinicBooking.Domain/LichHen.cs#L124) | [Reception.cs L24](../src/ClinicBooking.Application/Reception.cs#L24) |
| `LichHen.timKetQuaYeuCauDat` | [LichHen.cs L86](../src/ClinicBooking.Domain/LichHen.cs#L86) | [LichHen.cs L96](../src/ClinicBooking.Domain/LichHen.cs#L96) |
| `LichHen.timLichTheoPhamViVaTieuChi` | [LichHen.cs L41](../src/ClinicBooking.Domain/LichHen.cs#L41) | [Appointments.cs L17](../src/ClinicBooking.Application/Appointments.cs#L17) |
| `LichHen.timLichTrongPhamViCongViec` | [LichHen.cs L44](../src/ClinicBooking.Domain/LichHen.cs#L44) | [Appointments.cs L29](../src/ClinicBooking.Application/Appointments.cs#L29) |
| `LichHen.xacDinhLichBiAnhHuong` | [LichHen.cs L146](../src/ClinicBooking.Domain/LichHen.cs#L146) | [ScheduleEngine.cs L248](../src/ClinicBooking.Domain/ScheduleEngine.cs#L248), [Schedules.cs L58](../src/ClinicBooking.Application/Schedules.cs#L58) |
| `LichHen.xacDinhLichBiAnhHuongBoiBacSi` | [LichHen.cs L111](../src/ClinicBooking.Domain/LichHen.cs#L111) | [Catalogs.cs L21](../src/ClinicBooking.Domain/Catalogs.cs#L21) |
| `LichHen.xacDinhLichBiAnhHuongBoiChuyenKhoa` | [LichHen.cs L114](../src/ClinicBooking.Domain/LichHen.cs#L114) | [Catalogs.cs L33](../src/ClinicBooking.Domain/Catalogs.cs#L33) |
| `LichLamViec.apDungToanBoNeuConHopLe` | [LichLamViec.cs L66](../src/ClinicBooking.Domain/LichLamViec.cs#L66) | [Schedules.cs L63](../src/ClinicBooking.Application/Schedules.cs#L63) |
| `LichLamViec.dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng` | [LichLamViec.cs L73](../src/ClinicBooking.Domain/LichLamViec.cs#L73) | [Schedules.cs L76](../src/ClinicBooking.Application/Schedules.cs#L76) |
| `LichLamViec.kiemTraCaTheoNgayVaTrangThaiKhungGio` | [LichLamViec.cs L75](../src/ClinicBooking.Domain/LichLamViec.cs#L75) | [Booking.cs L25](../src/ClinicBooking.Domain/Booking.cs#L25) |
| `LichLamViec.kiemTraPhamViThoiDiemVaTrangThai` | [LichLamViec.cs L68](../src/ClinicBooking.Domain/LichLamViec.cs#L68) | [Schedules.cs L69](../src/ClinicBooking.Application/Schedules.cs#L69) |
| `LichLamViec.kiemTraPhamViTrangThaiVaChongLan` | [LichLamViec.cs L64](../src/ClinicBooking.Domain/LichLamViec.cs#L64) | [ScheduleEngine.cs L247](../src/ClinicBooking.Domain/ScheduleEngine.cs#L247), [Schedules.cs L57](../src/ClinicBooking.Application/Schedules.cs#L57) |
| `LichLamViec.kiemTraToanBoPhuongAn` | [LichLamViec.cs L43](../src/ClinicBooking.Domain/LichLamViec.cs#L43) | [Schedules.cs L34](../src/ClinicBooking.Application/Schedules.cs#L34) |
| `LichLamViec.lapPhuongAnDinhKy` | [LichLamViec.cs L51](../src/ClinicBooking.Domain/LichLamViec.cs#L51) | [Schedules.cs L51](../src/ClinicBooking.Application/Schedules.cs#L51) |
| `LichLamViec.lapPhuongAnGiaHan` | [LichLamViec.cs L55](../src/ClinicBooking.Domain/LichLamViec.cs#L55) | [Schedules.cs L53](../src/ClinicBooking.Application/Schedules.cs#L53) |
| `LichLamViec.lapPhuongAnMoLai` | [LichLamViec.cs L62](../src/ClinicBooking.Domain/LichLamViec.cs#L62) | [Schedules.cs L54](../src/ClinicBooking.Application/Schedules.cs#L54) |
| `LichLamViec.lapPhuongAnMotNgay` | [LichLamViec.cs L53](../src/ClinicBooking.Domain/LichLamViec.cs#L53) | [Schedules.cs L52](../src/ClinicBooking.Application/Schedules.cs#L52) |
| `LichLamViec.lapPhuongAnTheoQuyUoc` | [LichLamViec.cs L38](../src/ClinicBooking.Domain/LichLamViec.cs#L38) | [Schedules.cs L31](../src/ClinicBooking.Application/Schedules.cs#L31) |
| `LichLamViec.layCaKhungGioVaTrangThai` | [LichLamViec.cs L31](../src/ClinicBooking.Domain/LichLamViec.cs#L31) | [Schedules.cs L20](../src/ClinicBooking.Application/Schedules.cs#L20) |
| `LichLamViec.layCaVaTrangThaiTheoNgay` | [LichLamViec.cs L8](../src/ClinicBooking.Domain/LichLamViec.cs#L8) | [Lookup.cs L56](../src/ClinicBooking.Application/Lookup.cs#L56) |
| `LichLamViec.layQuyTacVaCaTheoNgay` | [LichLamViec.cs L19](../src/ClinicBooking.Domain/LichLamViec.cs#L19) | [ScheduleEngine.cs L54](../src/ClinicBooking.Domain/ScheduleEngine.cs#L54), [Schedules.cs L12](../src/ClinicBooking.Application/Schedules.cs#L12), [Schedules.cs L16](../src/ClinicBooking.Application/Schedules.cs#L16) |
| `LichLamViec.taoToanBoNeuConHopLe` | [LichLamViec.cs L45](../src/ClinicBooking.Domain/LichLamViec.cs#L45) | [Schedules.cs L45](../src/ClinicBooking.Application/Schedules.cs#L45) |
| `LichLamViec.timKetQuaYeuCau` | [LichLamViec.cs L36](../src/ClinicBooking.Domain/LichLamViec.cs#L36) | [ScheduleEngine.cs L240](../src/ClinicBooking.Domain/ScheduleEngine.cs#L240), [Schedules.cs L25](../src/ClinicBooking.Application/Schedules.cs#L25) |
| `LichNhac.danhDauDaTaoThongBao` | [LichNhac.cs L13](../src/ClinicBooking.Domain/LichNhac.cs#L13) | [Notifications.cs L23](../src/ClinicBooking.Domain/Notifications.cs#L23) |
| `LichNhac.denHan` | [LichNhac.cs L9](../src/ClinicBooking.Domain/LichNhac.cs#L9) | [Notifications.cs L16](../src/ClinicBooking.Domain/Notifications.cs#L16) |
| `LichNhac.ngungNhac` | [LichNhac.cs L11](../src/ClinicBooking.Domain/LichNhac.cs#L11) | [Appointments.cs L93](../src/ClinicBooking.Domain/Appointments.cs#L93), [Notifications.cs L25](../src/ClinicBooking.Domain/Notifications.cs#L25) |
| `ManHinhDangKy.chonDangKy` | [PersonalForms.cs L8](../src/ClinicBooking.WinForms/PersonalForms.cs#L8) | [ManHinhDangNhap.cs L28](../src/ClinicBooking.WinForms/ManHinhDangNhap.cs#L28) |
| `MauLapTuan.khop` | [MauLapTuan.cs L9](../src/ClinicBooking.Domain/MauLapTuan.cs#L9) | [ScheduleEngine.cs L99](../src/ClinicBooking.Domain/ScheduleEngine.cs#L99) |
| `NhatKyThaoTac.khopYeuCau` | [NhatKyThaoTac.cs L17](../src/ClinicBooking.Domain/NhatKyThaoTac.cs#L17) | [WorkSchedule.cs L78](../src/ClinicBooking.Domain/WorkSchedule.cs#L78) |
| `NhatKyThaoTac.tao` | [NhatKyThaoTac.cs L14](../src/ClinicBooking.Domain/NhatKyThaoTac.cs#L14) | [Profiles.cs L51](../src/ClinicBooking.Domain/Profiles.cs#L51) |
| `PhienDangNhap.thietLapPhien` | [PhienDangNhap.cs L8](../src/ClinicBooking.Domain/PhienDangNhap.cs#L8) | [Sessions.cs L53](../src/ClinicBooking.Application/Sessions.cs#L53) |
| `QuyTacLich.giaHan` | [QuyTacLich.cs L20](../src/ClinicBooking.Domain/QuyTacLich.cs#L20) | [ScheduleEngine.cs L261](../src/ClinicBooking.Domain/ScheduleEngine.cs#L261) |
| `QuyTacLich.khopNgay` | [QuyTacLich.cs L11](../src/ClinicBooking.Domain/QuyTacLich.cs#L11) | [ScheduleEngine.cs L47](../src/ClinicBooking.Domain/ScheduleEngine.cs#L47) |
| `QuyTacLich.ngungApDung` | [QuyTacLich.cs L26](../src/ClinicBooking.Domain/QuyTacLich.cs#L26) | [ScheduleEngine.cs L269](../src/ClinicBooking.Domain/ScheduleEngine.cs#L269) |
| `QuyTacLich.themMauLap` | [QuyTacLich.cs L13](../src/ClinicBooking.Domain/QuyTacLich.cs#L13) | [ScheduleEngine.cs L277](../src/ClinicBooking.Domain/ScheduleEngine.cs#L277) |
| `SuKienLichHen.laThayDoiKhungGio` | [SuKienLichHen.cs L21](../src/ClinicBooking.Domain/SuKienLichHen.cs#L21) | [Booking.cs L72](../src/ClinicBooking.Domain/Booking.cs#L72) |
| `SuKienLichHen.tao` | [SuKienLichHen.cs L16](../src/ClinicBooking.Domain/SuKienLichHen.cs#L16) | [Booking.cs L40](../src/ClinicBooking.Domain/Booking.cs#L40) |
| `TaiKhoan.capNhatLienHe` | [TaiKhoan.cs L17](../src/ClinicBooking.Domain/TaiKhoan.cs#L17) | [TaiKhoan.cs L120](../src/ClinicBooking.Domain/TaiKhoan.cs#L120), [TaiKhoan.cs L134](../src/ClinicBooking.Domain/TaiKhoan.cs#L134) |
| `TaiKhoan.capNhatNeuDuLieuVanHienHanh` | [TaiKhoan.cs L62](../src/ClinicBooking.Domain/TaiKhoan.cs#L62) | [AccountManagement.cs L22](../src/ClinicBooking.Application/AccountManagement.cs#L22) |
| `TaiKhoan.capNhatThongTinCaNhan` | [TaiKhoan.cs L132](../src/ClinicBooking.Domain/TaiKhoan.cs#L132) | [Profiles.cs L24](../src/ClinicBooking.Application/Profiles.cs#L24) |
| `TaiKhoan.capTaiKhoanVaGanVaiTro` | [TaiKhoan.cs L31](../src/ClinicBooking.Domain/TaiKhoan.cs#L31) | [AccountManagement.cs L16](../src/ClinicBooking.Application/AccountManagement.cs#L16) |
| `TaiKhoan.doiMatKhau` | [TaiKhoan.cs L23](../src/ClinicBooking.Domain/TaiKhoan.cs#L23) | [TaiKhoan.cs L145](../src/ClinicBooking.Domain/TaiKhoan.cs#L145) |
| `TaiKhoan.doiThongTinXacThucAnToan` | [TaiKhoan.cs L143](../src/ClinicBooking.Domain/TaiKhoan.cs#L143) | [Profiles.cs L40](../src/ClinicBooking.Application/Profiles.cs#L40) |
| `TaiKhoan.ganVaiTro` | [TaiKhoan.cs L25](../src/ClinicBooking.Domain/TaiKhoan.cs#L25) | [TaiKhoan.cs L86](../src/ClinicBooking.Domain/TaiKhoan.cs#L86), [TaiKhoan.cs L119](../src/ClinicBooking.Domain/TaiKhoan.cs#L119) |
| `TaiKhoan.ganVaiTroVaGhiLichSu` | [TaiKhoan.cs L83](../src/ClinicBooking.Domain/TaiKhoan.cs#L83) | [AccountManagement.cs L29](../src/ClinicBooking.Application/AccountManagement.cs#L29) |
| `TaiKhoan.kiemTraDangNhapDuyNhat` | [TaiKhoan.cs L29](../src/ClinicBooking.Domain/TaiKhoan.cs#L29) | [AccountManagement.cs L37](../src/ClinicBooking.Application/AccountManagement.cs#L37) |
| `TaiKhoan.kiemTraMatKhauHienTai` | [TaiKhoan.cs L140](../src/ClinicBooking.Domain/TaiKhoan.cs#L140) | [Profiles.cs L38](../src/ClinicBooking.Application/Profiles.cs#L38) |
| `TaiKhoan.kiemTraQuanTriCuoiCungVaVaiTro` | [TaiKhoan.cs L74](../src/ClinicBooking.Domain/TaiKhoan.cs#L74) | [AccountManagement.cs L44](../src/ClinicBooking.Application/AccountManagement.cs#L44) |
| `TaiKhoan.kiemTraTonTai` | [TaiKhoan.cs L111](../src/ClinicBooking.Domain/TaiKhoan.cs#L111) | [TaiKhoan.cs L29](../src/ClinicBooking.Domain/TaiKhoan.cs#L29), [Profiles.cs L11](../src/ClinicBooking.Application/Profiles.cs#L11) |
| `TaiKhoan.kiemTraTrungPhamViVaQuanTriCuoiCung` | [TaiKhoan.cs L43](../src/ClinicBooking.Domain/TaiKhoan.cs#L43) | [TaiKhoan.cs L66](../src/ClinicBooking.Domain/TaiKhoan.cs#L66), [AccountManagement.cs L21](../src/ClinicBooking.Application/AccountManagement.cs#L21) |
| `TaiKhoan.layHoSoCaNhan` | [TaiKhoan.cs L127](../src/ClinicBooking.Domain/TaiKhoan.cs#L127) | [Profiles.cs L20](../src/ClinicBooking.Application/Profiles.cs#L20) |
| `TaiKhoan.layTaiKhoanVaVaiTro` | [TaiKhoan.cs L41](../src/ClinicBooking.Domain/TaiKhoan.cs#L41) | [TaiKhoan.cs L76](../src/ClinicBooking.Domain/TaiKhoan.cs#L76), [TaiKhoan.cs L85](../src/ClinicBooking.Domain/TaiKhoan.cs#L85), [AccountManagement.cs L23](../src/ClinicBooking.Application/AccountManagement.cs#L23) |
| `TaiKhoan.layThongTinQuanLyTaiKhoan` | [TaiKhoan.cs L39](../src/ClinicBooking.Domain/TaiKhoan.cs#L39) | [AccountManagement.cs L20](../src/ClinicBooking.Application/AccountManagement.cs#L20) |
| `TaiKhoan.ngungHoatDong` | [TaiKhoan.cs L27](../src/ClinicBooking.Domain/TaiKhoan.cs#L27) | [TaiKhoan.cs L67](../src/ClinicBooking.Domain/TaiKhoan.cs#L67) |
| `TaiKhoan.taoTaiKhoan` | [TaiKhoan.cs L113](../src/ClinicBooking.Domain/TaiKhoan.cs#L113) | [TaiKhoan.cs L33](../src/ClinicBooking.Domain/TaiKhoan.cs#L33), [Profiles.cs L12](../src/ClinicBooking.Application/Profiles.cs#L12) |
| `TaiKhoan.xacDinhPhamViTheoVaiTro` | [TaiKhoan.cs L150](../src/ClinicBooking.Domain/TaiKhoan.cs#L150) | [Appointments.cs L64](../src/ClinicBooking.Domain/Appointments.cs#L64), [Appointments.cs L16](../src/ClinicBooking.Application/Appointments.cs#L16), [Schedules.cs L10](../src/ClinicBooking.Application/Schedules.cs#L10) |
| `TaiKhoan.xacThucVaKiemTraTrangThai` | [TaiKhoan.cs L94](../src/ClinicBooking.Domain/TaiKhoan.cs#L94) | [Sessions.cs L52](../src/ClinicBooking.Application/Sessions.cs#L52) |
| `ThongBao.layNoiDungVaThoiDiemTao` | [ThongBao.cs L44](../src/ClinicBooking.Domain/ThongBao.cs#L44) | [Notifications.cs L21](../src/ClinicBooking.Application/Notifications.cs#L21) |
| `ThongBao.layThongBaoTheoChuSoHuuVaThoiGian` | [ThongBao.cs L25](../src/ClinicBooking.Domain/ThongBao.cs#L25) | [Notifications.cs L12](../src/ClinicBooking.Application/Notifications.cs#L12) |
| `ThongBao.layThongTinChuSoHuu` | [ThongBao.cs L39](../src/ClinicBooking.Domain/ThongBao.cs#L39) | [Notifications.cs L19](../src/ClinicBooking.Application/Notifications.cs#L19) |
| `ThongBao.tao` | [ThongBao.cs L16](../src/ClinicBooking.Domain/ThongBao.cs#L16) | [Booking.cs L63](../src/ClinicBooking.Domain/Booking.cs#L63), [Notifications.cs L21](../src/ClinicBooking.Domain/Notifications.cs#L21) |
| `ThongBao.taoThongBaoDoiVaCapNhatNhac` | [ThongBao.cs L19](../src/ClinicBooking.Domain/ThongBao.cs#L19) | [Appointments.cs L106](../src/ClinicBooking.Application/Appointments.cs#L106) |
| `ThongBao.taoThongBaoHuyVaBoNhacChuaGui` | [ThongBao.cs L21](../src/ClinicBooking.Domain/ThongBao.cs#L21) | [Appointments.cs L105](../src/ClinicBooking.Application/Appointments.cs#L105) |
| `ThongBao.taoXacNhanVaLapNhacTheoBR10` | [ThongBao.cs L23](../src/ClinicBooking.Domain/ThongBao.cs#L23) | [Booking.cs L44](../src/ClinicBooking.Application/Booking.cs#L44) |
| `VaiTro.khopMa` | [VaiTro.cs L8](../src/ClinicBooking.Domain/VaiTro.cs#L8) | [Sessions.cs L42](../src/ClinicBooking.Application/Sessions.cs#L42) |

## Chữ ký mục 5.3 của Chương 5

| Lớp | Thiết kế | Chữ ký C# |
| --- | --- | --- |
| BacSi | `capNhatGioiThieu(noiDung: String [0..1]): void` | `void capNhatGioiThieu(string? noiDung)` |
| BacSi | `capNhatVaNgungSinhCaNeuNgungHoatDong(bacSi: BacSi, thayDoi: DuLieuSuaBacSi, nguoiThucHien: TaiKhoan): KetQuaThaoTac` | `KetQuaThaoTac capNhatVaNgungSinhCaNeuNgungHoatDong(BacSi bacSi, DuLieuSuaBacSi thayDoi, TaiKhoan nguoiThucHien)` |
| BacSi | `chuyenChuyenKhoa(ck: ChuyenKhoa): void` | `void chuyenChuyenKhoa(ChuyenKhoa ck)` |
| BacSi | `kiemTraBacSiVaChuyenKhoaHoatDong(bacSi: BacSi): Boolean` | `bool kiemTraBacSiVaChuyenKhoaHoatDong(BacSi bacSi)` |
| BacSi | `kiemTraHoatDongBacSiVaKhoa(khungGio: KhungGio): Boolean` | `bool kiemTraHoatDongBacSiVaKhoa(KhungGio khungGio)` |
| BacSi | `kiemTraHoSoBacSiTuongUng(taiKhoan: TaiKhoan, hoSoBacSi: BacSi): Boolean` | `bool kiemTraHoSoBacSiTuongUng(TaiKhoan taiKhoan, BacSi hoSoBacSi)` |
| BacSi | `kiemTraHoSoBacSiVaLienKetTaiKhoan(hoSoBacSi: BacSi): KetQuaThaoTac` | `KetQuaThaoTac kiemTraHoSoBacSiVaLienKetTaiKhoan(BacSi hoSoBacSi)` |
| BacSi | `kiemTraMaBacSiDuyNhat(maBacSi: String): Boolean` | `bool kiemTraMaBacSiDuyNhat(string maBacSi)` |
| BacSi | `kiemTraThongTinVaChuyenKhoa(thongTinBacSi: ThongTinBacSi, chuyenKhoa: ChuyenKhoa): KetQuaThaoTac` | `KetQuaThaoTac kiemTraThongTinVaChuyenKhoa(ThongTinBacSi thongTinBacSi, ChuyenKhoa chuyenKhoa)` |
| BacSi | `layBacSiHoatDong(): BacSi [0..*]` | `EntityRows<BacSi> layBacSiHoatDong()` |
| BacSi | `layThongTinCongKhai(bacSi: BacSi): ThongTinCongKhaiBacSi` | `ThongTinCongKhaiBacSi layThongTinCongKhai(BacSi bacSi)` |
| BacSi | `layThongTinHoSoHienTai(bacSi: BacSi): BacSi` | `BacSi layThongTinHoSoHienTai(BacSi bacSi)` |
| BacSi | `layTrangThaiHienTai(bacSi: BacSi): Boolean` | `bool layTrangThaiHienTai(BacSi bacSi)` |
| BacSi | `ngungHoatDong(): void` | `void ngungHoatDong()` |
| BacSi | `taoHoSoBacSi(maBacSi: String, hoTen: String, chuyenKhoa: ChuyenKhoa, gioiThieu: String [0..1]): KetQuaThaoTac` | `KetQuaThaoTac taoHoSoBacSi(string maBacSi, string hoTen, ChuyenKhoa chuyenKhoa, string? gioiThieu)` |
| BacSi | `timBacSiTheoChuyenKhoa(chuyenKhoa: ChuyenKhoa [0..1], tuKhoa: String [0..1]): BacSi [0..*]` | `EntityRows<BacSi> timBacSiTheoChuyenKhoa(ChuyenKhoa? chuyenKhoa, string? tuKhoa)` |
| BacSi | `xacDinhQuyTacVaCaTheoNgayLienQuan(bacSi: BacSi): QuyTacVaCa` | `QuyTacVaCa xacDinhQuyTacVaCaTheoNgayLienQuan(BacSi bacSi)` |
| BenhNhan | `capNhatHoTen(hoTen: String): void` | `void capNhatHoTen(string hoTen)` |
| BenhNhan | `capNhatNgaySinh(ngaySinh: Date [0..1]): void` | `void capNhatNgaySinh(DateOnly? ngaySinh)` |
| CaTheoNgay | `danhDauChinhRieng(): void` | `void danhDauChinhRieng()` |
| CaTheoNgay | `dong(): void` | `void dong()` |
| CaTheoNgay | `moLai(): void` | `void moLai()` |
| CaTheoNgay | `themKhungGio(khung: KhungGio): void` | `void themKhungGio(KhungGio khung)` |
| ChuyenKhoa | `capNhatThongTin(ten: String, moTa: String [0..1]): void` | `void capNhatThongTin(string ten, string? moTa)` |
| ChuyenKhoa | `capNhatVaNgungSinhCaNeuNgungHoatDong(chuyenKhoa: ChuyenKhoa, thayDoi: DuLieuSuaChuyenKhoa, nguoiThucHien: TaiKhoan): KetQuaThaoTac` | `KetQuaThaoTac capNhatVaNgungSinhCaNeuNgungHoatDong(ChuyenKhoa chuyenKhoa, DuLieuSuaChuyenKhoa thayDoi, TaiKhoan nguoiThucHien)` |
| ChuyenKhoa | `kiemTraChuyenKhoaHoatDong(chuyenKhoa: ChuyenKhoa): Boolean` | `bool kiemTraChuyenKhoaHoatDong(ChuyenKhoa chuyenKhoa)` |
| ChuyenKhoa | `kiemTraHoatDong(chuyenKhoa: ChuyenKhoa): Boolean` | `bool kiemTraHoatDong(ChuyenKhoa chuyenKhoa)` |
| ChuyenKhoa | `kiemTraMaChuyenKhoaDuyNhat(maChuyenKhoa: String): Boolean` | `bool kiemTraMaChuyenKhoaDuyNhat(string maChuyenKhoa)` |
| ChuyenKhoa | `kiemTraTrangThaiHienTai(chuyenKhoa: ChuyenKhoa): Boolean` | `bool kiemTraTrangThaiHienTai(ChuyenKhoa chuyenKhoa)` |
| ChuyenKhoa | `layChuyenKhoaHoatDong(): ChuyenKhoa [0..*]` | `EntityRows<ChuyenKhoa> layChuyenKhoaHoatDong()` |
| ChuyenKhoa | `layThongTinChuyenKhoa(chuyenKhoa: ChuyenKhoa): ChuyenKhoa` | `ChuyenKhoa layThongTinChuyenKhoa(ChuyenKhoa chuyenKhoa)` |
| ChuyenKhoa | `layThongTinHienTai(chuyenKhoa: ChuyenKhoa): ChuyenKhoa` | `ChuyenKhoa layThongTinHienTai(ChuyenKhoa chuyenKhoa)` |
| ChuyenKhoa | `ngungHoatDong(): void` | `void ngungHoatDong()` |
| ChuyenKhoa | `taoChuyenKhoa(maChuyenKhoa: String, tenChuyenKhoa: String, moTa: String [0..1]): KetQuaThaoTac` | `KetQuaThaoTac taoChuyenKhoa(string maChuyenKhoa, string tenChuyenKhoa, string? moTa)` |
| ChuyenKhoa | `timChuyenKhoaHoatDong(tuKhoa: String): ChuyenKhoa [0..*]` | `EntityRows<ChuyenKhoa> timChuyenKhoaHoatDong(string tuKhoa)` |
| ChuyenKhoa | `xacDinhBacSiLienQuan(chuyenKhoa: ChuyenKhoa): BacSi [0..*]` | `EntityRows<BacSi> xacDinhBacSiLienQuan(ChuyenKhoa chuyenKhoa)` |
| ChuyenKhoa | `xacDinhQuyTacVaCaTheoNgayTheoKhoa(chuyenKhoa: ChuyenKhoa): QuyTacVaCa` | `QuyTacVaCa xacDinhQuyTacVaCaTheoNgayTheoKhoa(ChuyenKhoa chuyenKhoa)` |
| HoSoBenhNhan | `taoHoSoBenhNhan(taiKhoan: TaiKhoan, thongTinBenhNhan: ThongTinBenhNhan): BenhNhan` | `BenhNhan taoHoSoBenhNhan(TaiKhoan taiKhoan, ThongTinBenhNhan thongTinBenhNhan)` |
| KhungGio | `chuaBatDau(luc: DateTime): Boolean` | `bool chuaBatDau(DateTime luc)` |
| KhungGio | `dong(): void` | `void dong()` |
| KhungGio | `moLai(): void` | `void moLai()` |
| LichHen | `coTheDoiHuy(luc: DateTime, nhanVien: Boolean): Boolean` | `bool coTheDoiHuy(DateTime luc, bool nhanVien)` |
| LichHen | `datLichVaChiemChoNeuConHopLe(benhNhan: BenhNhan, khungGio: KhungGio, nguoiThucHien: TaiKhoan, maYeuCau: String): KetQuaDatLich` | `KetQuaDatLich datLichVaChiemChoNeuConHopLe(BenhNhan benhNhan, KhungGio khungGio, TaiKhoan nguoiThucHien, string maYeuCau)` |
| LichHen | `doiKhungGio(moi: KhungGio): void` | `void doiKhungGio(KhungGio moi)` |
| LichHen | `doiLichChuyenChoVaGhiLichSuNeuHopLe(lichHen: LichHen, khungMoi: KhungGio, nguoiThucHien: TaiKhoan, lyDo: String [0..1]): KetQuaCapNhatLich` | `KetQuaCapNhatLich doiLichChuyenChoVaGhiLichSuNeuHopLe(LichHen lichHen, KhungGio khungMoi, TaiKhoan nguoiThucHien, string? lyDo)` |
| LichHen | `ghiKhongDenNeuVanDuDieuKien(lichHen: LichHen, nguoiThucHien: TaiKhoan, thoiDiem: DateTime): KetQuaCapNhatLich` | `KetQuaCapNhatLich ghiKhongDenNeuVanDuDieuKien(LichHen lichHen, TaiKhoan nguoiThucHien, DateTime thoiDiem)` |
| LichHen | `ghiNhanKhongDen(luc: DateTime): void` | `void ghiNhanKhongDen(DateTime luc)` |
| LichHen | `huy(): void` | `void huy()` |
| LichHen | `huyNeuDuQuyenVaBR06(lichHen: LichHen, nguoiThucHien: TaiKhoan, lyDo: String [0..1]): KetQuaCapNhatLich` | `KetQuaCapNhatLich huyNeuDuQuyenVaBR06(LichHen lichHen, TaiKhoan nguoiThucHien, string? lyDo)` |
| LichHen | `kiemTraGiaoNhau(benhNhan: BenhNhan, khungGio: KhungGio, maLichLoaiTru: Integer [0..1]): Boolean` | `bool kiemTraGiaoNhau(BenhNhan benhNhan, KhungGio khungGio, int? maLichLoaiTru)` |
| LichHen | `kiemTraLichDangChiemKhungGio(khungGio: KhungGio, maLichLoaiTru: Integer [0..1]): Boolean` | `bool kiemTraLichDangChiemKhungGio(KhungGio khungGio, int? maLichLoaiTru)` |
| LichHen | `layChiTietVaTrangThaiHienTai(lichHen: LichHen, phamVi: PhamViTruyCap): ChiTietLichHen [0..1]` | `ChiTietLichHen? layChiTietVaTrangThaiHienTai(LichHen lichHen, PhamViTruyCap phamVi)` |
| LichHen | `layLichDangChiemTrongPhamVi(phamViDong: PhamViDong): LichHen [0..*]` | `EntityRows<LichHen> layLichDangChiemTrongPhamVi(PhamViDong phamViDong)` |
| LichHen | `layLichDeKiemTraQuyen(lichHen: LichHen, phamVi: PhamViTruyCap): ChiTietLichHen [0..1]` | `ChiTietLichHen? layLichDeKiemTraQuyen(LichHen lichHen, PhamViTruyCap phamVi)` |
| LichHen | `layLichHenConHieuLuc(bacSi: BacSi, ngay: Date): LichHen [0..*]` | `IReadOnlyList<LichHen> layLichHenConHieuLuc(BacSi bacSi, DateOnly ngay)` |
| LichHen | `layLichHenLienQuan(bacSi: BacSi, tuNgay: Date, denNgay: Date): LichHen [0..*]` | `EntityRows<LichHen> layLichHenLienQuan(BacSi bacSi, DateOnly tuNgay, DateOnly denNgay)` |
| LichHen | `layLichVaTrangThaiHienTai(lichHen: LichHen, phamVi: PhamViTruyCap): ChiTietLichHen [0..1]` | `ChiTietLichHen? layLichVaTrangThaiHienTai(LichHen lichHen, PhamViTruyCap phamVi)` |
| LichHen | `layTrangThaiVaGioKetThuc(lichHen: LichHen, phamVi: PhamViTruyCap): TrangThaiVaGioKetThuc [0..1]` | `TrangThaiVaGioKetThuc? layTrangThaiVaGioKetThuc(LichHen lichHen, PhamViTruyCap phamVi)` |
| LichHen | `tiepNhan(luc: DateTime): void` | `void tiepNhan(DateTime luc)` |
| LichHen | `tiepNhanNeuVanDuDieuKien(lichHen: LichHen, nguoiThucHien: TaiKhoan, thoiDiem: DateTime): KetQuaCapNhatLich` | `KetQuaCapNhatLich tiepNhanNeuVanDuDieuKien(LichHen lichHen, TaiKhoan nguoiThucHien, DateTime thoiDiem)` |
| LichHen | `timKetQuaYeuCauDat(nguoiThucHien: TaiKhoan, maYeuCau: String): Integer [0..1]` | `int? timKetQuaYeuCauDat(TaiKhoan nguoiThucHien, string maYeuCau)` |
| LichHen | `timLichTheoPhamViVaTieuChi(phamVi: PhamViTruyCap, tieuChi: TieuChiXemLich): LichHen [0..*]` | `EntityRows<LichHen> timLichTheoPhamViVaTieuChi(PhamViTruyCap phamVi, TieuChiXemLich tieuChi)` |
| LichHen | `timLichTrongPhamViCongViec(phamVi: PhamViTruyCap, tuKhoa: String, khoangNgay: KhoangNgay [0..1]): LichHen [0..*]` | `EntityRows<LichHen> timLichTrongPhamViCongViec(PhamViTruyCap phamVi, string tuKhoa, KhoangNgay? khoangNgay)` |
| LichHen | `xacDinhLichBiAnhHuong(phuongAn: PhuongAnLich): LichHen [0..*]` | `EntityRows<LichHen> xacDinhLichBiAnhHuong(PhuongAnLich phuongAn)` |
| LichHen | `xacDinhLichBiAnhHuongBoiBacSi(bacSi: BacSi): LichHen [0..*]` | `EntityRows<LichHen> xacDinhLichBiAnhHuongBoiBacSi(BacSi bacSi)` |
| LichHen | `xacDinhLichBiAnhHuongBoiChuyenKhoa(chuyenKhoa: ChuyenKhoa): LichHen [0..*]` | `EntityRows<LichHen> xacDinhLichBiAnhHuongBoiChuyenKhoa(ChuyenKhoa chuyenKhoa)` |
| LichLamViec | `apDungToanBoNeuConHopLe(phuongAn: PhuongAnLich, nguoiThucHien: TaiKhoan): KetQuaApDungLich` | `KetQuaApDungLich apDungToanBoNeuConHopLe(PhuongAnLich phuongAn, TaiKhoan nguoiThucHien)` |
| LichLamViec | `dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng(phamViDong: PhamViDong, nguoiThucHien: TaiKhoan): KetQuaApDungLich` | `KetQuaApDungLich dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng(PhamViDong phamViDong, TaiKhoan nguoiThucHien)` |
| LichLamViec | `kiemTraCaTheoNgayVaTrangThaiKhungGio(khungGio: KhungGio): TinhTrangKhungGio` | `TinhTrangKhungGio kiemTraCaTheoNgayVaTrangThaiKhungGio(KhungGio khungGio)` |
| LichLamViec | `kiemTraPhamViThoiDiemVaTrangThai(phamViDong: PhamViDong, thoiDiem: DateTime): KetQuaThaoTac` | `KetQuaThaoTac kiemTraPhamViThoiDiemVaTrangThai(PhamViDong phamViDong, DateTime thoiDiem)` |
| LichLamViec | `kiemTraPhamViTrangThaiVaChongLan(phuongAn: PhuongAnLich): KetQuaThaoTac` | `KetQuaThaoTac kiemTraPhamViTrangThaiVaChongLan(PhuongAnLich phuongAn)` |
| LichLamViec | `kiemTraToanBoPhuongAn(phuongAn: PhuongAnLich): KetQuaThaoTac` | `KetQuaThaoTac kiemTraToanBoPhuongAn(PhuongAnLich phuongAn)` |
| LichLamViec | `lapPhuongAnDinhKy(quyTac: QuyTacLich, ngayHieuLuc: Date, thayDoi: DuLieuSuaDinhKy): PhuongAnLich` | `PhuongAnLich lapPhuongAnDinhKy(QuyTacLich quyTac, DateOnly ngayHieuLuc, DuLieuSuaDinhKy thayDoi)` |
| LichLamViec | `lapPhuongAnGiaHan(quyTac: QuyTacLich, denNgayMoi: Date): PhuongAnLich` | `PhuongAnLich lapPhuongAnGiaHan(QuyTacLich quyTac, DateOnly denNgayMoi)` |
| LichLamViec | `lapPhuongAnMoLai(phamViMoLai: PhamViMoLai): PhuongAnLich` | `PhuongAnLich lapPhuongAnMoLai(PhamViMoLai phamViMoLai)` |
| LichLamViec | `lapPhuongAnMotNgay(ca: CaTheoNgay, thayDoi: DuLieuSuaCa): PhuongAnLich` | `PhuongAnLich lapPhuongAnMotNgay(CaTheoNgay ca, DuLieuSuaCa thayDoi)` |
| LichLamViec | `lapPhuongAnTheoQuyUoc(bacSi: BacSi, duLieuLapLich: DuLieuLapLich): PhuongAnLich` | `PhuongAnLich lapPhuongAnTheoQuyUoc(BacSi bacSi, DuLieuLapLich duLieuLapLich)` |
| LichLamViec | `layCaKhungGioVaTrangThai(bacSi: BacSi, ngay: Date): CaVaKhung [0..*]` | `EntityRows<CaVaKhung> layCaKhungGioVaTrangThai(BacSi bacSi, DateOnly ngay)` |
| LichLamViec | `layCaVaTrangThaiTheoNgay(bacSi: BacSi, ngay: Date): CaTheoNgay [0..*]` | `EntityRows<CaTheoNgay> layCaVaTrangThaiTheoNgay(BacSi bacSi, DateOnly ngay)` |
| LichLamViec | `layQuyTacVaCaTheoNgay(bacSi: BacSi, tuNgay: Date, denNgay: Date): QuyTacVaCa` | `QuyTacVaCa layQuyTacVaCaTheoNgay(BacSi bacSi, DateOnly tuNgay, DateOnly denNgay)` |
| LichLamViec | `taoToanBoNeuConHopLe(phuongAn: PhuongAnLich, nguoiThucHien: TaiKhoan, maYeuCau: String): KetQuaApDungLich` | `KetQuaApDungLich taoToanBoNeuConHopLe(PhuongAnLich phuongAn, TaiKhoan nguoiThucHien, string maYeuCau)` |
| LichLamViec | `timKetQuaYeuCau(nguoiThucHien: TaiKhoan, maYeuCau: String): KetQuaApDungLich [0..1]` | `KetQuaApDungLich? timKetQuaYeuCau(TaiKhoan nguoiThucHien, string maYeuCau)` |
| LichNhac | `danhDauDaTaoThongBao(): void` | `void danhDauDaTaoThongBao()` |
| LichNhac | `denHan(luc: DateTime): Boolean` | `bool denHan(DateTime luc)` |
| LichNhac | `ngungNhac(): void` | `void ngungNhac()` |
| MauLapTuan | `khop(thu: Integer, ca: String): Boolean` | `bool khop(int thu, string ca)` |
| NhatKyThaoTac | `khopYeuCau(ma: String): Boolean` | `bool khopYeuCau(string ma)` |
| NhatKyThaoTac | `tao(nguoi: TaiKhoan, thaoTac: String, maDoiTuong: String): NhatKyThaoTac` | `NhatKyThaoTac tao(TaiKhoan nguoi, string thaoTac, string maDoiTuong)` |
| PhienDangNhap | `thietLapPhien(taiKhoan: TaiKhoan): PhienDangNhap` | `PhienDangNhap thietLapPhien(TaiKhoan taiKhoan)` |
| QuyTacLich | `giaHan(denNgayMoi: Date): void` | `void giaHan(DateOnly denNgayMoi)` |
| QuyTacLich | `khopNgay(ngay: Date): Boolean` | `bool khopNgay(DateOnly ngay)` |
| QuyTacLich | `ngungApDung(): void` | `void ngungApDung()` |
| QuyTacLich | `themMauLap(mau: MauLapTuan): void` | `void themMauLap(MauLapTuan mau)` |
| SuKienLichHen | `laThayDoiKhungGio(): Boolean` | `bool laThayDoiKhungGio()` |
| SuKienLichHen | `tao(lh: LichHen, nguoi: TaiKhoan, loai: String, truoc: KhungGio [0..1]): SuKienLichHen` | `SuKienLichHen tao(LichHen lh, TaiKhoan nguoi, string loai, KhungGio? truoc)` |
| TaiKhoan | `capNhatLienHe(email: String [0..1], sdt: String [0..1]): void` | `void capNhatLienHe(string? email, string? sdt)` |
| TaiKhoan | `capNhatNeuDuLieuVanHienHanh(taiKhoan: TaiKhoan, duLieuLucMo: ThongTinQuanLyTaiKhoan, thayDoi: DuLieuSuaTaiKhoan, nguoiThucHien: TaiKhoan): KetQuaThaoTac` | `KetQuaThaoTac capNhatNeuDuLieuVanHienHanh(TaiKhoan taiKhoan, ThongTinQuanLyTaiKhoan duLieuLucMo, DuLieuSuaTaiKhoan thayDoi, TaiKhoan nguoiThucHien)` |
| TaiKhoan | `capNhatThongTinCaNhan(taiKhoan: TaiKhoan, thongTinMoi: DuLieuSuaCaNhan): KetQuaThaoTac` | `KetQuaThaoTac capNhatThongTinCaNhan(TaiKhoan taiKhoan, DuLieuSuaCaNhan thongTinMoi)` |
| TaiKhoan | `capTaiKhoanVaGanVaiTro(thongTinTaiKhoan: ThongTinTaiKhoanMoi, vaiTro: VaiTro, hoSoBacSi: BacSi [0..1], nguoiThucHien: TaiKhoan): KetQuaThaoTac` | `KetQuaThaoTac capTaiKhoanVaGanVaiTro(ThongTinTaiKhoanMoi thongTinTaiKhoan, VaiTro vaiTro, BacSi? hoSoBacSi, TaiKhoan nguoiThucHien)` |
| TaiKhoan | `doiMatKhau(bamMoi: String): void` | `void doiMatKhau(string bamMoi)` |
| TaiKhoan | `doiThongTinXacThucAnToan(taiKhoan: TaiKhoan, matKhauMoi: String): KetQuaThaoTac` | `KetQuaThaoTac doiThongTinXacThucAnToan(TaiKhoan taiKhoan, string matKhauMoi)` |
| TaiKhoan | `ganVaiTro(vaiTro: VaiTro): void` | `void ganVaiTro(VaiTro vaiTro)` |
| TaiKhoan | `ganVaiTroVaGhiLichSu(taiKhoan: TaiKhoan, vaiTroMoi: VaiTro, hoSoBacSi: BacSi [0..1], nguoiThucHien: TaiKhoan): KetQuaThaoTac` | `KetQuaThaoTac ganVaiTroVaGhiLichSu(TaiKhoan taiKhoan, VaiTro vaiTroMoi, BacSi? hoSoBacSi, TaiKhoan nguoiThucHien)` |
| TaiKhoan | `kiemTraDangNhapDuyNhat(tenDangNhap: String): Boolean` | `bool kiemTraDangNhapDuyNhat(string tenDangNhap)` |
| TaiKhoan | `kiemTraMatKhauHienTai(taiKhoan: TaiKhoan, matKhauHienTai: String): Boolean` | `bool kiemTraMatKhauHienTai(TaiKhoan taiKhoan, string matKhauHienTai)` |
| TaiKhoan | `kiemTraQuanTriCuoiCungVaVaiTro(taiKhoan: TaiKhoan, vaiTroMoi: VaiTro): KetQuaThaoTac` | `KetQuaThaoTac kiemTraQuanTriCuoiCungVaVaiTro(TaiKhoan taiKhoan, VaiTro vaiTroMoi)` |
| TaiKhoan | `kiemTraTonTai(tenDangNhap: String): Boolean` | `bool kiemTraTonTai(string tenDangNhap)` |
| TaiKhoan | `kiemTraTrungPhamViVaQuanTriCuoiCung(taiKhoan: TaiKhoan, thayDoi: DuLieuSuaTaiKhoan, nguoiThucHien: TaiKhoan): KetQuaThaoTac` | `KetQuaThaoTac kiemTraTrungPhamViVaQuanTriCuoiCung(TaiKhoan taiKhoan, DuLieuSuaTaiKhoan thayDoi, TaiKhoan nguoiThucHien)` |
| TaiKhoan | `layHoSoCaNhan(taiKhoan: TaiKhoan): HoSoCaNhan` | `HoSoCaNhan layHoSoCaNhan(TaiKhoan taiKhoan)` |
| TaiKhoan | `layTaiKhoanVaVaiTro(taiKhoan: TaiKhoan): ThongTinQuanLyTaiKhoan` | `ThongTinQuanLyTaiKhoan layTaiKhoanVaVaiTro(TaiKhoan taiKhoan)` |
| TaiKhoan | `layThongTinQuanLyTaiKhoan(taiKhoan: TaiKhoan): ThongTinQuanLyTaiKhoan` | `ThongTinQuanLyTaiKhoan layThongTinQuanLyTaiKhoan(TaiKhoan taiKhoan)` |
| TaiKhoan | `ngungHoatDong(): void` | `void ngungHoatDong()` |
| TaiKhoan | `taoTaiKhoan(tenDangNhap: String, matKhau: String, vaiTro: VaiTro, thongTinCaNhan: ThongTinLienHe): TaiKhoan` | `TaiKhoan taoTaiKhoan(string tenDangNhap, string matKhau, VaiTro vaiTro, ThongTinLienHe thongTinCaNhan)` |
| TaiKhoan | `xacDinhPhamViTheoVaiTro(taiKhoan: TaiKhoan, nghiepVu: NghiepVuXem): PhamViTruyCap` | `PhamViTruyCap xacDinhPhamViTheoVaiTro(TaiKhoan taiKhoan, NghiepVuXem nghiepVu)` |
| TaiKhoan | `xacThucVaKiemTraTrangThai(tenDangNhap: String, matKhau: String): KetQuaXacThuc` | `KetQuaXacThuc xacThucVaKiemTraTrangThai(string tenDangNhap, string matKhau)` |
| ThongBao | `layNoiDungVaThoiDiemTao(thongBao: ThongBao): NoiDungThongBao` | `NoiDungThongBao layNoiDungVaThoiDiemTao(ThongBao thongBao)` |
| ThongBao | `layThongBaoTheoChuSoHuuVaThoiGian(chuSoHuu: TaiKhoan, khoangThoiGian: KhoangThoiGian [0..1]): ThongBao [0..*]` | `EntityRows<ThongBao> layThongBaoTheoChuSoHuuVaThoiGian(TaiKhoan chuSoHuu, KhoangThoiGian? khoangThoiGian)` |
| ThongBao | `layThongTinChuSoHuu(thongBao: ThongBao): TaiKhoan` | `TaiKhoan layThongTinChuSoHuu(ThongBao thongBao)` |
| ThongBao | `tao(sk: SuKienLichHen, loai: String, noiDung: String): ThongBao` | `ThongBao tao(SuKienLichHen sk, string loai, string noiDung)` |
| ThongBao | `taoThongBaoDoiVaCapNhatNhac(suKienDoi: SuKienLichHen): void` | `void taoThongBaoDoiVaCapNhatNhac(SuKienLichHen suKienDoi)` |
| ThongBao | `taoThongBaoHuyVaBoNhacChuaGui(suKienHuy: SuKienLichHen): void` | `void taoThongBaoHuyVaBoNhacChuaGui(SuKienLichHen suKienHuy)` |
| ThongBao | `taoXacNhanVaLapNhacTheoBR10(suKienDat: SuKienLichHen): void` | `void taoXacNhanVaLapNhacTheoBR10(SuKienLichHen suKienDat)` |
| VaiTro | `khopMa(ma: String): Boolean` | `bool khopMa(string ma)` |
