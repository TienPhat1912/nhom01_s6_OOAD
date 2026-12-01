# Đối chiếu 28 sơ đồ tuần tự

Tra phương thức của sơ đồ lớp Chương 5 theo thứ tự trong báo cáo tại [bảng chữ ký của 17 lớp](design-symbols.md#chữ-ký-mục-53-của-chương-5).

Số ở cột đầu là message của §4.2. Số ảnh là số tài nguyên PNG nhúng trong báo cáo. Các nhánh bên dưới dùng mã của chương 3. Nhánh bị từ chối khi ghi kết thúc giao dịch trước commit. Các thao tác đọc, đề xuất và bỏ xác nhận giữ dữ liệu đã lưu. Xem vị trí khai báo và các lời gọi C# trong [bảng phương thức](design-symbols.md).

## UC01 · Đăng ký tài khoản

Bệnh nhân. Màn hình `ManHinhDangKy`. Ảnh 11. Kiểm thử liên quan [ProfileTests](../src/ClinicBooking.Tests/ProfileTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1 | `ManHinhDangKy.chonDangKy` |
| 2.1 | `DieuKhienDangKy.dangKy` |
| 2.1.1 | `DieuKhienDangKy.kiemTraThongTin` |
| 2.1.2 | `TaiKhoan.kiemTraTonTai` |
| 2.1.3 | `TaiKhoan.taoTaiKhoan` |
| 2.1.4 | `HoSoBenhNhan.taoHoSoBenhNhan` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Thông tin đăng nhập đã tồn tại | không tạo thêm tài khoản; yêu cầu dùng thông tin khác hoặc đăng nhập tài khoản hiện có. |
| 3b | Thiếu thông tin bắt buộc hoặc thông tin không hợp lệ | chỉ rõ nội dung cần sửa, bệnh nhân điều chỉnh tại bước 2. |

## UC02 · Đăng nhập

Bệnh nhân, bác sĩ, nhân viên và quản trị viên. Màn hình `ManHinhDangNhap`. Ảnh 12. Kiểm thử liên quan [LoginTests](../src/ClinicBooking.Tests/LoginTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 2.1 | `DieuKhienDangNhap.dangNhap` |
| 2.1.1 | `TaiKhoan.xacThucVaKiemTraTrangThai` |
| 2.1.2 | `PhienDangNhap.thietLapPhien` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Thông tin không khớp | từ chối đăng nhập, cho phép nhập lại; không tiết lộ tài khoản nào tồn tại. |
| 3b | Tài khoản bị ngừng hoạt động | từ chối truy cập và thông báo liên hệ người phụ trách. |

## UC03 · Cập nhật thông tin cá nhân

Bệnh nhân, bác sĩ, nhân viên và quản trị viên. Màn hình `ManHinhHoSoCaNhan`. Ảnh 13. Kiểm thử liên quan [ProfileTests](../src/ClinicBooking.Tests/ProfileTests.cs), [GuardMatrixTests](../src/ClinicBooking.Tests/GuardMatrixTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienHoSo.xemHoSoCaNhan` |
| 1.1.1 | `TaiKhoan.layHoSoCaNhan` |
| 3.1 | `DieuKhienHoSo.capNhatHoSo` |
| 3.1.1 | `DieuKhienHoSo.kiemTraChuSoHuuVaThongTin` |
| 3.1.2 | `TaiKhoan.capNhatThongTinCaNhan` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Thông tin cập nhật thiếu hoặc không hợp lệ | yêu cầu sửa nội dung tại bước 2; chưa áp dụng thay đổi. |
| 2a | Người dùng bỏ thay đổi | kết thúc, giữ hồ sơ hiện tại. |

## UC04 · Đổi mật khẩu

Bệnh nhân, bác sĩ, nhân viên và quản trị viên. Màn hình `ManHinhDoiMatKhau`. Ảnh 14. Kiểm thử liên quan [ProfileTests](../src/ClinicBooking.Tests/ProfileTests.cs), [GuardMatrixTests](../src/ClinicBooking.Tests/GuardMatrixTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 2.1 | `DieuKhienMatKhau.doiMatKhau` |
| 2.1.1 | `TaiKhoan.kiemTraMatKhauHienTai` |
| 2.1.2 | `DieuKhienMatKhau.kiemTraChinhSachMatKhauMoi` |
| 2.1.3 | `TaiKhoan.doiThongTinXacThucAnToan` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Mật khẩu hiện tại không đúng | từ chối thay đổi; quay lại bước 2. |
| 3b | Mật khẩu mới không đáp ứng chính sách | yêu cầu lựa chọn lại tại bước 2. |

## UC05 · Tra cứu chuyên khoa

Bệnh nhân hoặc nhân viên. Màn hình `ManHinhChuyenKhoa`. Ảnh 15. Kiểm thử liên quan [LookupTests](../src/ClinicBooking.Tests/LookupTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienChuyenKhoa.moTraCuu` |
| 1.1.1 | `ChuyenKhoa.layChuyenKhoaHoatDong` |
| 2.1 | `DieuKhienChuyenKhoa.traCuu` |
| 2.1.1 | `ChuyenKhoa.timChuyenKhoaHoatDong` |
| 3.1 | `DieuKhienChuyenKhoa.chonChuyenKhoa` |
| 3.1.1 | `ChuyenKhoa.kiemTraTrangThaiHienTai` |
| 3.1.2 | `DieuKhienChuyenKhoa.ghiNhanLuaChonChuyenKhoa` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Không có kết quả | hiển thị danh sách rỗng; người dùng thay đổi tiêu chí ở bước 2. |
| 4a | Chuyên khoa vừa ngừng hoạt động | không tiếp tục đặt lịch với lựa chọn đó, làm mới danh sách. |

## UC06 · Tra cứu bác sĩ

Bệnh nhân hoặc nhân viên. Màn hình `ManHinhTraCuuBacSi`. Ảnh 16. Kiểm thử liên quan [LookupTests](../src/ClinicBooking.Tests/LookupTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienTraCuuBacSi.moTraCuu` |
| 1.1.1 | `ChuyenKhoa.layChuyenKhoaHoatDong` |
| 1.1.2 | `BacSi.layBacSiHoatDong` |
| 2.1 | `DieuKhienTraCuuBacSi.timBacSi` |
| 2.1.1 | `BacSi.timBacSiTheoChuyenKhoa` |
| 3.1 | `DieuKhienTraCuuBacSi.chonBacSi` |
| 3.1.1 | `BacSi.layTrangThaiHienTai` |
| 3.1.2 | `ChuyenKhoa.kiemTraHoatDong` |
| 3.1.3 | `DieuKhienTraCuuBacSi.ghiNhanLuaChonBacSi` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Không có bác sĩ phù hợp | người dùng thay đổi tiêu chí hoặc chọn chuyên khoa khác. |
| 4a | Bác sĩ hoặc chuyên khoa vừa ngừng hoạt động | thông báo và yêu cầu chọn lại. |

## UC07 · Xem thông tin bác sĩ

Bệnh nhân hoặc nhân viên. Màn hình `ManHinhThongTinBacSi`. Ảnh 17. Kiểm thử liên quan [LookupTests](../src/ClinicBooking.Tests/LookupTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienTraCuuBacSi.xemThongTinBacSi` |
| 1.1.1 | `BacSi.layThongTinCongKhai` |
| 1.1.2 | `ChuyenKhoa.layThongTinChuyenKhoa` |
| 1.1.3 | `DieuKhienTraCuuBacSi.chiLayThongTinDaCongBo` |
| 1.1.4 | `DieuKhienTraCuuBacSi.tongHopThongTinCongKhai` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 2a | Bác sĩ không còn khả dụng | thông báo và đưa người dùng về danh sách tra cứu. |
| 3a | Một số thông tin giới thiệu chưa được cung cấp | hiển thị các thông tin hiện có, không tự suy diễn. |

## UC08 · Xem khung giờ trống

Bệnh nhân hoặc nhân viên. Màn hình `ManHinhKhungGio`. Ảnh 18. Kiểm thử liên quan [LookupTests](../src/ClinicBooking.Tests/LookupTests.cs), [BookingTests](../src/ClinicBooking.Tests/BookingTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienKhungGio.xemKhungGio` |
| 1.1.1 | `LichLamViec.layCaVaTrangThaiTheoNgay` |
| 1.1.2 | `LichHen.layLichHenConHieuLuc` |
| 1.1.3 | `DieuKhienKhungGio.locKhungTrongDangMoChuaBatDau` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Không có khung giờ trống | người dùng chọn ngày hoặc bác sĩ khác. |
| 4a | Khung giờ bị người khác đặt sau lúc hiển thị | lựa chọn chưa bảo đảm giữ chỗ; UC14 kiểm tra lại khi xác nhận. |

## UC09 · Xem lịch làm việc

Bác sĩ hoặc quản trị viên. Màn hình `ManHinhLichLamViec`. Ảnh 19. Kiểm thử liên quan [ScheduleTests](../src/ClinicBooking.Tests/ScheduleTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienLichLamViec.xemLichLamViec` |
| 1.1.1 | `TaiKhoan.xacDinhPhamViTheoVaiTro` |
| 1.1.2 | `LichLamViec.layQuyTacVaCaTheoNgay` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Không có ca theo ngày trong phạm vi quy tắc hoặc chưa có quy tắc liên quan | thông báo chưa thiết lập ca trong khoảng chọn; cho phép chọn khoảng khác. |
| 3b | Không có ca theo ngày và ngày xem nằm ngoài thời gian áp dụng của quy tắc | thông báo ngoài phạm vi quy tắc; không suy ra ca có thể đặt. Nếu đã có ca bổ sung của ngày đó thì hiển thị theo luồng chính. |

## UC10 · Tạo lịch làm việc

Quản trị viên. Màn hình `ManHinhLichLamViec`. Ảnh 20, 21. Kiểm thử liên quan [ScheduleTests](../src/ClinicBooking.Tests/ScheduleTests.cs), [GuardMatrixTests](../src/ClinicBooking.Tests/GuardMatrixTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 5.1 | `DieuKhienLichLamViec.deXuatTaoLich` |
| 5.1.1 | `LichLamViec.timKetQuaYeuCau` |
| 5.1.2 | `LichLamViec.lapPhuongAnTheoQuyUoc` |
| 5.1.3 | `DieuKhienLichLamViec.kiemTraKhoangNgayHuuHanVaGioCa` |
| 5.1.4 | `BacSi.kiemTraBacSiVaChuyenKhoaHoatDong` |
| 5.1.5 | `LichLamViec.kiemTraToanBoPhuongAn` |
| 7.1 | `DieuKhienLichLamViec.xacNhanTaoLich` |
| 7.1.1 | `LichLamViec.taoToanBoNeuConHopLe` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 1a | Bổ sung ca theo ngày | quản trị viên chọn một ngày và ca; hệ thống thực hiện bước 3–7 nhưng không tạo quy tắc lặp. Ngày bổ sung có thể ngoài thời hạn quy tắc định kỳ; mọi ca vẫn phải chưa bắt đầu và đáp ứng BR02, BR03. |
| 4a | Khoảng ngày hoặc ca không hợp lệ, trùng ca hay chồng lấn | chỉ rõ ngày/ca xung đột, yêu cầu sửa; chưa tạo lịch. |
| 4b | Không có ngày khớp thứ đã chọn trong khoảng áp dụng | yêu cầu chọn lại khoảng ngày hoặc ca. |
| 4c | Bác sĩ hoặc chuyên khoa không còn hoạt động | từ chối tạo. |
| 4d | Có ca dự kiến đã bắt đầu hoặc thuộc ngày quá khứ | từ chối yêu cầu và yêu cầu sửa phạm vi. |
| 4e | Ca cần bổ sung đã tồn tại nhưng bị đóng | không tạo bản sao; quản trị viên thực hiện mở lại qua UC11 nếu đủ điều kiện. |
| 5a | Quản trị viên không tiếp tục xác nhận | kết thúc, không tạo quy tắc, ca hoặc khung giờ. |
| 6a | Có lịch vừa phát sinh gây xung đột | không áp dụng toàn bộ yêu cầu; làm mới danh sách để kiểm tra lại. |
| 6b | Gửi lại cùng yêu cầu đã tạo thành công | trả kết quả hiện có, không tạo lịch trùng. |

## UC11 · Điều chỉnh lịch làm việc

Quản trị viên. Màn hình `ManHinhLichLamViec`. Ảnh 22, 23. Kiểm thử liên quan [ScheduleTests](../src/ClinicBooking.Tests/ScheduleTests.cs), [GuardMatrixTests](../src/ClinicBooking.Tests/GuardMatrixTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienLichLamViec.xemLichCanDieuChinh` |
| 1.1.1 | `LichLamViec.layQuyTacVaCaTheoNgay` |
| 1.1.2 | `LichHen.layLichHenLienQuan` |
| 2.1 | `DieuKhienLichLamViec.deXuatDieuChinh` |
| 2.1.1 | `LichLamViec.lapPhuongAnDinhKy` |
| 2.1.2 | `LichLamViec.lapPhuongAnMotNgay` |
| 2.1.3 | `LichLamViec.lapPhuongAnGiaHan` |
| 2.1.4 | `LichLamViec.lapPhuongAnMoLai` |
| 2.1.5 | `LichLamViec.kiemTraPhamViTrangThaiVaChongLan` |
| 2.1.6 | `LichHen.xacDinhLichBiAnhHuong` |
| 4.1 | `DieuKhienLichLamViec.xacNhanDieuChinh` |
| 4.1.1 | `LichLamViec.apDungToanBoNeuConHopLe` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 2a | Điều chỉnh một ngày | quản trị viên chọn ngày, ca và nội dung cần thay đổi của ngày đó; không sửa các thứ lặp hay ngày kết thúc quy tắc. Chuyển sang bước 3; chỉ cập nhật ca/khung giờ được chọn và ghi nhận ca đã chỉnh riêng. |
| 2b | Gia hạn định kỳ | quản trị viên chọn ngày kết thúc mới muộn hơn ngày kết thúc hiện tại; giữ các thứ và ca hiện có. Ở bước 3 chỉ lập phương án tạo các ca còn thiếu sau ngày kết thúc cũ đến ngày kết thúc mới, không sinh lại ca/khung giờ đã có và không ghi đè hoặc mở lại các ca đã có. |
| 2c | Mở lại | quản trị viên chọn ca/khung giờ đã đóng của ngày cụ thể và nhập lý do. Ở bước 3 chỉ lập phương án đổi trạng thái mở; chỉ ca/khung giờ thuộc phạm vi đã xác nhận được mở lại; ca đã chỉnh riêng vẫn được giữ khi sửa định kỳ sau này. Không đổi mã, thời gian hoặc tạo bản sao ca/khung giờ; không khôi phục các lịch hẹn đã hủy. |
| 3a | Khi sửa định kỳ có ca đã đóng, đã chỉnh riêng hoặc ca bổ sung | giữ nguyên các ca đó và đưa vào danh sách để quản trị viên kiểm tra. Muốn sửa chúng phải chọn phạm vi một ngày ở nhánh 2a; muốn mở lại phải chọn nhánh 2c. Nếu lịch mới chồng lấn các ca được giữ nguyên thì xử lý theo nhánh 4b. |
| 4a | Phạm vi, ngày hiệu lực hoặc ngày kết thúc không hợp lệ, có ca cần thay đổi đã bắt đầu | từ chối toàn bộ yêu cầu, đề nghị sửa phạm vi. |
| 4b | Phương án trùng ca hoặc chồng lấn | chỉ rõ ngày/ca để sửa; chưa áp dụng thay đổi. |
| 4c | Có lịch Đã xác nhận bị ảnh hưởng | từ chối yêu cầu; nhân viên liên hệ bệnh nhân và xử lý UC17/UC18 theo BR06 trước. |
| 4d | Có lịch Đã tiếp nhận bị ảnh hưởng hoặc đề xuất dịch chuyển/xóa khung giờ đã được lịch hẹn tham chiếu | từ chối toàn bộ phương án. Quản trị viên chọn lại phạm vi; không sửa thời gian hay xóa dữ liệu lịch sử. |
| 4e | Bác sĩ hoặc chuyên khoa ngừng hoạt động | không tạo, chuyển hoặc mở lại ca tại thời điểm đó. |
| 4f | Ca/khung giờ đã mở | trả trạng thái hiện có; không mở lại hoặc ghi nhận mở thêm lần nữa. |
| 5a | Phương án không tạo ra thay đổi | thông báo và giữ lịch hiện tại. |
| 6a | Không xác nhận | kết thúc, giữ lịch hiện tại. |
| 7a | Điều kiện hoặc dữ liệu liên quan vừa thay đổi | không áp dụng toàn bộ yêu cầu; làm mới phương án để kiểm tra lại. |

## UC12 · Đóng khung giờ

Quản trị viên. Màn hình `ManHinhLichLamViec`. Ảnh 24, 25. Kiểm thử liên quan [ScheduleTests](../src/ClinicBooking.Tests/ScheduleTests.cs), [AppointmentTests](../src/ClinicBooking.Tests/AppointmentTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienLichLamViec.xemCaVaKhungGioTheoNgay` |
| 1.1.1 | `LichLamViec.layCaKhungGioVaTrangThai` |
| 2.1 | `DieuKhienLichLamViec.deNghiDong` |
| 2.1.1 | `LichLamViec.kiemTraPhamViThoiDiemVaTrangThai` |
| 2.1.2 | `LichHen.layLichDangChiemTrongPhamVi` |
| 4.1 | `DieuKhienLichLamViec.xacNhanDongKhungGio` |
| 4.1.1 | `LichLamViec.dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Có lịch Đã xác nhận bị ảnh hưởng | không đóng; nhân viên xử lý đổi/hủy theo BR06 và BR09 trước. |
| 3b | Khung giờ/ca đã đóng hoặc đã bắt đầu | thông báo tình trạng, không thực hiện thêm. |
| 3c | Có lịch Đã tiếp nhận | từ chối; không yêu cầu đổi/hủy lịch đã tiếp nhận. |
| 4a | Không xác nhận | giữ trạng thái hiện tại. |
| 5a | Điều kiện đóng không còn thỏa tại thời điểm lưu, như ca/khung giờ đã bắt đầu, trạng thái hoặc quyền vừa đổi, hay có lịch mới phát sinh trong phạm vi | không áp dụng yêu cầu và không đóng một phần; giữ dữ liệu hiện có, làm mới để kiểm tra lại. |

## UC13 · Đặt lịch khám

Bệnh nhân hoặc nhân viên. Màn hình `ManHinhDatLich`. Ảnh 26, 27. Kiểm thử liên quan [BookingTests](../src/ClinicBooking.Tests/BookingTests.cs), [GuardMatrixTests](../src/ClinicBooking.Tests/GuardMatrixTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienDatLich.layHoSoBenhNhanDangNhap` |
| 1.1.1 | `DieuKhienDatLich.ganBenhNhanTuTaiKhoanDangNhap` |
| 2.1 | `DieuKhienDatLich.xacDinhBenhNhan` |
| 2.1.1 | `DieuKhienDatLich.kiemTraBenhNhanDuocChon` |
| 3.1 | `DieuKhienDatLich.kiemTraBenhNhanDatLich` |
| 3.1.1 | `DieuKhienDatLich.kiemTraHoSoVaPhamViTheoVaiTro` |
| 4.1 | `DieuKhienDatLich.xemTomTatDatLich` |
| 6.1 | `DieuKhienDatLich.xacNhanDatLich` |
| 6.1.1 | `LichHen.timKetQuaYeuCauDat` |
| 6.1.2 | `LichHen.datLichVaChiemChoNeuConHopLe` |
| 6.1.3 | `ThongBao.taoXacNhanVaLapNhacTheoBR10` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 1a | Nhân viên chưa xác định được bệnh nhân | tra cứu lại; không đặt vào hồ sơ khác hoặc tự tạo tài khoản thay bệnh nhân. |
| 5a | UC14 từ chối | nêu lý do khung giờ hoặc xung đột; tác nhân chọn lại ở bước 2. |
| 6a | Hai yêu cầu cùng chọn khung giờ | chỉ yêu cầu được lưu hợp lệ thành công; yêu cầu còn lại chọn giờ khác. |
| 4a | Tác nhân không xác nhận | kết thúc, không giữ chỗ. |
| 6b | Điều kiện vừa thay đổi sau kiểm tra, như bệnh nhân phát sinh lịch chồng lấn hoặc ca không còn khả dụng | không tạo lịch/chiếm chỗ; nêu lý do và yêu cầu chọn lại ở bước 2. |

Khi lập tóm tắt, `DieuKhienDatLich` gọi `DieuKhienDieuKienDat.kiemTraDieuKienDat`. Khi xác nhận, `LichHen.datLichVaChiemChoNeuConHopLe` dùng lại bốn phép kiểm tra qua `BookingAvailability.Check` trong giao dịch đặt lịch.

## UC14 · Kiểm tra điều kiện đặt

Không có tác nhân khởi tạo độc lập; được UC13 và UC17 sử dụng. Lifeline `DieuKhienGoi` biểu diễn hai bên gọi UC13 và UC17. Ảnh 28. Kiểm thử liên quan [BookingTests](../src/ClinicBooking.Tests/BookingTests.cs), [AppointmentTests](../src/ClinicBooking.Tests/AppointmentTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1 | `DieuKhienDieuKienDat.kiemTraDieuKienDat` |
| 1.1 | `BacSi.kiemTraHoatDongBacSiVaKhoa` |
| 1.2 | `LichLamViec.kiemTraCaTheoNgayVaTrangThaiKhungGio` |
| 1.3 | `LichHen.kiemTraLichDangChiemKhungGio` |
| 1.4 | `LichHen.kiemTraGiaoNhau` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 2a | Bác sĩ hoặc chuyên khoa không còn hoạt động | trả kết quả từ chối và lý do cho Use Case gọi. |
| 3a | Khung giờ không thuộc ca theo ngày, ca đã đóng, khung giờ đã đóng hoặc đã bắt đầu | trả kết quả từ chối và yêu cầu chọn khung giờ khác. |
| 4a | Khung giờ đã bị lịch hẹn có hiệu lực khác chiếm | trả kết quả từ chối và yêu cầu chọn khung giờ khác. |
| 5a | Bệnh nhân có lịch giao nhau | trả kết quả từ chối và yêu cầu lựa chọn thời gian khác. |

## UC15 · Xem lịch hẹn

Bệnh nhân, bác sĩ hoặc nhân viên. Màn hình `ManHinhLichHen`. Ảnh 29. Kiểm thử liên quan [AppointmentTests](../src/ClinicBooking.Tests/AppointmentTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienLichHen.xemDanhSachLichHen` |
| 1.1.1 | `TaiKhoan.xacDinhPhamViTheoVaiTro` |
| 1.1.2 | `LichHen.timLichTheoPhamViVaTieuChi` |
| 2.1 | `DieuKhienLichHen.xemChiTiet` |
| 2.1.1 | `DieuKhienLichHen.kiemTraQuyenXemLich` |
| 2.1.2 | `LichHen.layChiTietVaTrangThaiHienTai` |
| 2.1.3 | `DieuKhienLichHen.xacDinhThaoTacTheoVaiTroVaBR06` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Không có lịch phù hợp | hiển thị danh sách rỗng, cho phép đổi tiêu chí. |
| 4a | Yêu cầu xem lịch ngoài phạm vi | từ chối và không tiết lộ chi tiết. |
| 5a | Trạng thái vừa thay đổi | hiển thị trạng thái hiện tại; chỉ bệnh nhân hoặc nhân viên có quyền và đáp ứng BR06 mới được đổi hoặc hủy. Bác sĩ chỉ xem lịch. |

UC15 bước 2.1.2 và UC16 bước 2.1.1 gọi `layChiTietVaTrangThaiHienTai(LichHen lichHen, PhamViTruyCap phamVi)`. Entity trả về `ChiTietLichHen?`. Nếu mã lịch sai hoặc nằm ngoài phạm vi của phiên, kết quả là `null` và controller từ chối hiển thị chi tiết. [Đối chiếu lớp LichHen](chuong-5.md#5310-lớp-lichhen).

## UC16 · Tra cứu lịch hẹn

Nhân viên. Màn hình `ManHinhTraCuuLichHen`. Ảnh 30. Kiểm thử liên quan [AppointmentTests](../src/ClinicBooking.Tests/AppointmentTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienLichHen.traCuuLichHen` |
| 1.1.1 | `LichHen.timLichTrongPhamViCongViec` |
| 2.1 | `DieuKhienLichHen.xemLichDaChon` |
| 2.1.1 | `LichHen.layChiTietVaTrangThaiHienTai` |
| 2.1.2 | `DieuKhienLichHen.xacDinhThaoTacHopLeTheoTrangThai` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 2a | Không tìm thấy | nhân viên kiểm tra lại thông tin tại bước 1. |
| 3a | Có nhiều kết quả | đối chiếu bệnh nhân, bác sĩ và giờ khám trước khi chọn; không tự chọn theo tên trùng. |
| 5a | Lịch đã hủy hoặc đã tiếp nhận | vẫn cho xem, nhưng không cung cấp thao tác trái trạng thái. |

## UC17 · Đổi lịch hẹn

Bệnh nhân hoặc nhân viên. Màn hình `ManHinhLichHen`. Ảnh 31, 32. Kiểm thử liên quan [AppointmentTests](../src/ClinicBooking.Tests/AppointmentTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienLichHen.moDoiLich` |
| 1.1.1 | `LichHen.layLichDeKiemTraQuyen` |
| 1.1.2 | `DieuKhienLichHen.kiemTraQuyenTrangThaiVaBR06` |
| 2.1 | `DieuKhienLichHen.deXuatDoiLich` |
| 2.1.1 | `DieuKhienLichHen.kiemTraLuaChonVaLyDoHoTro` |
| 4.1 | `DieuKhienLichHen.xacNhanDoiLich` |
| 4.1.1 | `LichHen.doiLichChuyenChoVaGhiLichSuNeuHopLe` |
| 4.1.2 | `ThongBao.taoThongBaoDoiVaCapNhatNhac` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 1a hoặc 5a | Hết thời hạn, lịch đổi trạng thái hoặc không đúng quyền | từ chối yêu cầu và giữ dữ liệu lịch hiện có. |
| 2a | Chọn đúng khung giờ hiện tại | thông báo không có thay đổi, không chuyển chỗ. |
| 2b | Đã chọn khung giờ mới nhưng nhân viên chưa ghi lý do hỗ trợ | yêu cầu bổ sung lý do trước khi xác nhận. |
| 4a | Khung giờ mới không hợp lệ hoặc bị chiếm | yêu cầu chọn lại ở bước 2; yêu cầu đổi chưa được áp dụng. |
| 3a | Không xác nhận | kết thúc, không thực hiện yêu cầu đổi lịch. |

Khi đề xuất đổi, `DieuKhienLichHen` gọi `DieuKhienDieuKienDat.kiemTraDieuKienDat` với mã lịch loại trừ. Khi xác nhận, `LichHen.doiLichChuyenChoVaGhiLichSuNeuHopLe` dùng lại bốn phép kiểm tra qua `BookingAvailability.Check` trong giao dịch đổi lịch.

## UC18 · Hủy lịch hẹn

Bệnh nhân hoặc nhân viên. Màn hình `ManHinhLichHen`. Ảnh 33, 34. Kiểm thử liên quan [AppointmentTests](../src/ClinicBooking.Tests/AppointmentTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienLichHen.moHuyLich` |
| 1.1.1 | `LichHen.layLichDeKiemTraQuyen` |
| 1.1.2 | `DieuKhienLichHen.kiemTraQuyenTrangThaiVaBR06` |
| 2.1 | `DieuKhienLichHen.deXuatHuyLich` |
| 2.1.1 | `DieuKhienLichHen.kiemTraLyDoHoTroNeuLaNhanVien` |
| 4.1 | `DieuKhienLichHen.xacNhanHuyLich` |
| 4.1.1 | `LichHen.huyNeuDuQuyenVaBR06` |
| 4.1.2 | `ThongBao.taoThongBaoHuyVaBoNhacChuaGui` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 1a hoặc 4a | Không đúng quyền, hết hạn hoặc lịch chuyển sang Đã tiếp nhận hay Không đến | từ chối yêu cầu và giữ dữ liệu hiện tại. |
| 2a | Nhân viên chưa ghi lý do hỗ trợ | yêu cầu bổ sung lý do trước khi xác nhận. |
| 3a | Tác nhân không xác nhận | kết thúc, không thực hiện yêu cầu hủy. |
| 1b hoặc 4b | Lịch đã hủy từ yêu cầu trước | trả trạng thái hiện có, không giải phóng khung giờ hoặc ghi nhận hủy thêm lần nữa. |

## UC19 · Tiếp nhận bệnh nhân

Nhân viên. Màn hình `ManHinhTiepNhan`. Ảnh 35, 36. Kiểm thử liên quan [ReceptionTests](../src/ClinicBooking.Tests/ReceptionTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienTiepNhan.xemLichTiepNhan` |
| 1.1.1 | `LichHen.layLichVaTrangThaiHienTai` |
| 2.1 | `DieuKhienTiepNhan.xacNhanDenKham` |
| 2.1.1 | `DieuKhienTiepNhan.kiemTraQuyenTrangThaiNgayVaGio` |
| 2.1.2 | `LichHen.tiepNhanNeuVanDuDieuKien` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 1a | Thông tin không khớp | không tiếp nhận; nhân viên xác minh lại hoặc tra cứu lịch khác. |
| 4a | Lịch đã hủy hoặc Không đến | từ chối tiếp nhận trong luồng này. |
| 4b | Lịch đã tiếp nhận | hiển thị kết quả hiện có, không ghi nhận lần thứ hai. |
| 4c | Không đúng ngày khám hoặc khung giờ đã kết thúc | từ chối tiếp nhận theo BR08; không tự chuyển lịch sang Không đến. |
| 4d | Không đủ quyền tiếp nhận | từ chối thao tác, không thay đổi lịch. |

## UC20 · Ghi nhận bệnh nhân không đến

Nhân viên. Màn hình `ManHinhTiepNhan`. Ảnh 37. Kiểm thử liên quan [ReceptionTests](../src/ClinicBooking.Tests/ReceptionTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienTiepNhan.xemLichQuaGio` |
| 1.1.1 | `LichHen.layTrangThaiVaGioKetThuc` |
| 2.1 | `DieuKhienTiepNhan.ghiNhanKhongDen` |
| 2.1.1 | `DieuKhienTiepNhan.kiemTraQuyenThoiDiemVaTrangThai` |
| 2.1.2 | `LichHen.ghiKhongDenNeuVanDuDieuKien` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 4a | Chưa đến thời điểm kết thúc khung giờ | từ chối ghi Không đến. |
| 4b | Lịch đã tiếp nhận hoặc đã hủy | từ chối cập nhật; nếu đã Không đến, trả trạng thái hiện có. |
| 4c | Không đủ quyền thực hiện | từ chối ghi Không đến. |
| 5a | Có thao tác tiếp nhận đồng thời | không ghi đè trạng thái hiện có; yêu cầu làm mới dữ liệu. |

## UC21 · Xem thông báo

Bệnh nhân. Màn hình `ManHinhThongBao`. Ảnh 38, 39. Kiểm thử liên quan [NotificationTests](../src/ClinicBooking.Tests/NotificationTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienThongBao.xemDanhSachThongBao` |
| 1.1.1 | `DieuKhienThongBao.xacDinhTaiKhoanBenhNhanDangNhap` |
| 1.1.2 | `ThongBao.layThongBaoTheoChuSoHuuVaThoiGian` |
| 2.1 | `DieuKhienThongBao.xemThongBao` |
| 2.1.1 | `ThongBao.layThongTinChuSoHuu` |
| 2.1.2 | `DieuKhienThongBao.kiemTraThongBaoThuocTaiKhoanDangNhap` |
| 2.1.3 | `ThongBao.layNoiDungVaThoiDiemTao` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 2a | Chưa có thông báo | hiển thị danh sách rỗng. |
| 4a | Thông báo cũ nói về lịch đã đổi hoặc hủy | giữ nội dung sự kiện lịch sử; khi mở lịch, hiển thị trạng thái mới nhất. |
| 4b | Yêu cầu thông báo của tài khoản khác | từ chối truy cập. |

## UC22 · Cấp tài khoản

Quản trị viên. Màn hình `ManHinhTaiKhoan`. Ảnh 40, 41. Kiểm thử liên quan [AccountTests](../src/ClinicBooking.Tests/AccountTests.cs), [GuardMatrixTests](../src/ClinicBooking.Tests/GuardMatrixTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 2.1 | `DieuKhienTaiKhoan.deXuatCapTaiKhoan` |
| 2.1.1 | `DieuKhienTaiKhoan.kiemTraThongTinBatBuocVaVaiTro` |
| 2.1.2 | `TaiKhoan.kiemTraDangNhapDuyNhat` |
| 2.1.3 | `BacSi.kiemTraHoSoBacSiVaLienKetTaiKhoan` |
| 4.1 | `DieuKhienTaiKhoan.xacNhanCapTaiKhoan` |
| 4.1.1 | `TaiKhoan.capTaiKhoanVaGanVaiTro` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Thông tin đăng nhập đã tồn tại | không cấp trùng; quản trị viên kiểm tra tài khoản hiện có. |
| 3b | Tài khoản bác sĩ chưa xác định được hồ sơ tương ứng hoặc hồ sơ đã liên kết tài khoản khác | yêu cầu chọn hồ sơ hợp lệ; nếu chưa có hồ sơ thì tạo qua UC25 trước. |
| 3c | Thiếu thông tin bắt buộc hoặc vai trò không phù hợp | yêu cầu chỉnh thông tin tại bước 1–2. |
| 4a | Quản trị viên không xác nhận | kết thúc, không tạo tài khoản. |

## UC23 · Cập nhật tài khoản

Quản trị viên. Màn hình `ManHinhTaiKhoan`. Ảnh 42, 43. Kiểm thử liên quan [AccountTests](../src/ClinicBooking.Tests/AccountTests.cs), [GuardMatrixTests](../src/ClinicBooking.Tests/GuardMatrixTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienTaiKhoan.xemTaiKhoan` |
| 1.1.1 | `TaiKhoan.layThongTinQuanLyTaiKhoan` |
| 2.1 | `DieuKhienTaiKhoan.deXuatCapNhatTaiKhoan` |
| 2.1.1 | `TaiKhoan.kiemTraTrungPhamViVaQuanTriCuoiCung` |
| 4.1 | `DieuKhienTaiKhoan.xacNhanCapNhatTaiKhoan` |
| 4.1.1 | `TaiKhoan.capNhatNeuDuLieuVanHienHanh` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Thông tin đăng nhập bị trùng | không lưu, yêu cầu sửa lại. |
| 3b | Đề xuất thay đổi vai trò | chuyển sang UC24; không sửa quyền qua hồ sơ thông thường. |
| 3c | Thay đổi có thể làm mất người quản trị đang hoạt động cuối cùng | từ chối để duy trì khả năng quản trị. |
| 5a | Dữ liệu vừa được sửa | giữ dữ liệu đã lưu, yêu cầu kiểm tra lại. |

## UC24 · Phân quyền tài khoản

Quản trị viên. Màn hình `ManHinhTaiKhoan`. Ảnh 44, 45. Kiểm thử liên quan [AccountTests](../src/ClinicBooking.Tests/AccountTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienTaiKhoan.xemVaiTroTaiKhoan` |
| 1.1.1 | `TaiKhoan.layTaiKhoanVaVaiTro` |
| 2.1 | `DieuKhienTaiKhoan.deXuatPhanQuyen` |
| 2.1.1 | `DieuKhienTaiKhoan.kiemTraPhienVaQuyenPhanQuyen` |
| 2.1.2 | `TaiKhoan.kiemTraQuanTriCuoiCungVaVaiTro` |
| 2.1.3 | `BacSi.kiemTraHoSoBacSiTuongUng` |
| 4.1 | `DieuKhienTaiKhoan.xacNhanPhanQuyen` |
| 4.1.1 | `TaiKhoan.ganVaiTroVaGhiLichSu` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Vai trò bác sĩ không có hồ sơ bác sĩ tương ứng | từ chối, yêu cầu hoàn thiện hồ sơ. |
| 3b | Thay đổi làm mất quyền của quản trị viên đang hoạt động cuối cùng | từ chối. |
| 3c | Không đủ quyền hoặc phiên đăng nhập hết hiệu lực | từ chối thao tác, không áp dụng thay đổi. |
| 4a | Không xác nhận | giữ quyền hiện tại. |

## UC25 · Thêm bác sĩ

Quản trị viên. Màn hình `ManHinhBacSi`. Ảnh 46, 47. Kiểm thử liên quan [CatalogTests](../src/ClinicBooking.Tests/CatalogTests.cs), [GuardMatrixTests](../src/ClinicBooking.Tests/GuardMatrixTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 2.1 | `DieuKhienBacSi.deXuatThemBacSi` |
| 2.1.1 | `DieuKhienBacSi.kiemTraThongTinBatBuocVaHopLe` |
| 2.1.2 | `BacSi.kiemTraMaBacSiDuyNhat` |
| 2.1.3 | `ChuyenKhoa.kiemTraChuyenKhoaHoatDong` |
| 4.1 | `DieuKhienBacSi.xacNhanThemBacSi` |
| 4.1.1 | `BacSi.taoHoSoBacSi` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Mã bác sĩ đã tồn tại | không tạo thêm; kiểm tra hồ sơ hiện có. |
| 3b | Chuyên khoa không còn hoạt động | yêu cầu chọn chuyên khoa hợp lệ. |
| 3c | Thiếu thông tin bắt buộc hoặc thông tin không hợp lệ | yêu cầu sửa nội dung tại bước 2. |
| 4a | Quản trị viên không xác nhận | kết thúc, không tạo hồ sơ. |

## UC26 · Cập nhật bác sĩ

Quản trị viên. Màn hình `ManHinhBacSi`. Ảnh 48, 49. Kiểm thử liên quan [CatalogTests](../src/ClinicBooking.Tests/CatalogTests.cs), [GuardMatrixTests](../src/ClinicBooking.Tests/GuardMatrixTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienBacSi.xemBacSiCanSua` |
| 1.1.1 | `BacSi.layThongTinHoSoHienTai` |
| 2.1 | `DieuKhienBacSi.deXuatCapNhatBacSi` |
| 2.1.1 | `BacSi.kiemTraThongTinVaChuyenKhoa` |
| 2.1.2 | `BacSi.xacDinhQuyTacVaCaTheoNgayLienQuan` |
| 2.1.3 | `LichHen.xacDinhLichBiAnhHuongBoiBacSi` |
| 4.1 | `DieuKhienBacSi.xacNhanCapNhatBacSi` |
| 4.1.1 | `BacSi.capNhatVaNgungSinhCaNeuNgungHoatDong` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Chuyên khoa không hợp lệ | từ chối cập nhật và yêu cầu sửa lựa chọn. |
| 3b | Ngừng hoạt động hoặc thay đổi làm ảnh hưởng lịch Đã xác nhận | yêu cầu nhân viên xử lý lịch trước theo BR09; không tự hủy lịch. |
| 3c | Thiếu thông tin bắt buộc hoặc thông tin cập nhật không hợp lệ | yêu cầu sửa nội dung tại bước 2. |
| 3d | Thay đổi làm ảnh hưởng lịch Đã tiếp nhận hoặc dữ liệu lịch sử | từ chối phần thay đổi đó; giữ nguyên thông tin của các lịch đã ghi nhận. |
| 4a | Quản trị viên không xác nhận | kết thúc, không áp dụng thay đổi. |
| 5a | Có lịch vừa phát sinh gây xung đột | không áp dụng yêu cầu cập nhật; giữ dữ liệu hiện có để kiểm tra lại. |

## UC27 · Thêm chuyên khoa

Quản trị viên. Màn hình `ManHinhChuyenKhoa`. Ảnh 50. Kiểm thử liên quan [CatalogTests](../src/ClinicBooking.Tests/CatalogTests.cs), [GuardMatrixTests](../src/ClinicBooking.Tests/GuardMatrixTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 2.1 | `DieuKhienChuyenKhoa.deXuatThemChuyenKhoa` |
| 2.1.1 | `DieuKhienChuyenKhoa.kiemTraThongTinBatBuocVaHopLe` |
| 2.1.2 | `ChuyenKhoa.kiemTraMaChuyenKhoaDuyNhat` |
| 4.1 | `DieuKhienChuyenKhoa.xacNhanThemChuyenKhoa` |
| 4.1.1 | `ChuyenKhoa.taoChuyenKhoa` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Mã đã tồn tại | từ chối tạo trùng, cho phép sửa thông tin hoặc xem bản ghi hiện có. |
| 3b | Thiếu thông tin bắt buộc hoặc thông tin không hợp lệ | yêu cầu sửa nội dung tại bước 2. |
| 4a | Quản trị viên dừng thao tác | kết thúc, không thêm chuyên khoa. |

## UC28 · Cập nhật chuyên khoa

Quản trị viên. Màn hình `ManHinhChuyenKhoa`. Ảnh 51, 52. Kiểm thử liên quan [CatalogTests](../src/ClinicBooking.Tests/CatalogTests.cs), [GuardMatrixTests](../src/ClinicBooking.Tests/GuardMatrixTests.cs).

| Bước | Phương thức nhận |
| --- | --- |
| 1.1 | `DieuKhienChuyenKhoa.xemChuyenKhoaCanSua` |
| 1.1.1 | `ChuyenKhoa.layThongTinHienTai` |
| 2.1 | `DieuKhienChuyenKhoa.deXuatCapNhatChuyenKhoa` |
| 2.1.1 | `DieuKhienChuyenKhoa.kiemTraThongTinChuyenKhoa` |
| 2.1.2 | `ChuyenKhoa.xacDinhQuyTacVaCaTheoNgayTheoKhoa` |
| 2.1.3 | `ChuyenKhoa.xacDinhBacSiLienQuan` |
| 2.1.4 | `LichHen.xacDinhLichBiAnhHuongBoiChuyenKhoa` |
| 4.1 | `DieuKhienChuyenKhoa.xacNhanCapNhatChuyenKhoa` |
| 4.1.1 | `ChuyenKhoa.capNhatVaNgungSinhCaNeuNgungHoatDong` |

| Nhánh | Điều kiện | Phản hồi và dữ liệu |
| --- | --- | --- |
| 3a | Thông tin không hợp lệ | yêu cầu sửa nội dung tại bước 2. |
| 3b | Ngừng hoạt động ảnh hưởng lịch Đã xác nhận | yêu cầu xử lý lịch theo BR09; không tự hủy các lịch đang tồn tại. |
| 3c | Thay đổi làm ảnh hưởng lịch Đã tiếp nhận hoặc dữ liệu lịch sử | từ chối phần thay đổi đó; giữ nguyên thông tin của các lịch đã ghi nhận. |
| 4a | Không xác nhận | giữ thông tin hiện tại. |
| 5a | Dữ liệu liên quan vừa đổi | không áp dụng yêu cầu cập nhật; yêu cầu làm mới để kiểm tra lại. |
