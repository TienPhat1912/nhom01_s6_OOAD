# Mô tả giao diện An Tâm

Mỗi màn hình hoặc trạng thái chính có hai bảng. Bảng đầu nêu tên item, loại control, kiểu dữ liệu, giá trị mặc định và ý nghĩa. Bảng sau nêu sự kiện và phản hồi. Tên và loại control dùng cho thiết kế WinForms. `?` biểu thị dữ liệu có thể để trống, `List<T>` biểu thị danh sách và `—` biểu thị control không mang giá trị nghiệp vụ.

Giá trị mặc định được tính khi mở màn hình hoặc khi vào trạng thái mô tả. Chẳng hạn, bảng xác nhận nhận dữ liệu từ bước trước, còn biểu mẫu thêm mới bắt đầu trống. Số hiệu và dữ liệu người dùng trong ảnh là ví dụ. [Thiết kế UI/UX](thiet-ke-ui-ux.md) · [Bộ ảnh giao diện](ui-ux-screens/index.md)

## Tài khoản và hồ sơ cá nhân

### 01. Đăng nhập

UC02 · [Ảnh giao diện](ui-ux-screens/01-dang-nhap.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `txtTenDangNhap` | `TextBox` | `String` | Rỗng | Nhập tên đăng nhập. Nhận focus đầu tiên. |
| `txtMatKhau` | `TextBox` | `String` | Rỗng | Nhập mật khẩu dưới dạng ký tự che. |
| `chkHienMatKhau` | `CheckBox` | `Boolean` | False | Cho phép quan sát mật khẩu đang nhập. |
| `btnDangNhap` | `Button` | — | Bật | Gửi thông tin xác thực. |
| `lnkDangKy` | `LinkLabel` | — | Hiện | Mở đăng ký tài khoản bệnh nhân. |
| `lblLoi` | `Label` | `String` | Ẩn | Hiện phản hồi đăng nhập. |

| Event | Ý nghĩa |
| --- | --- |
| `chkHienMatKhau.CheckedChanged` | Chuyển giữa hiển thị và che mật khẩu. |
| `btnDangNhap.Click / Form.KeyDown (Enter)` | Kiểm tra trường bắt buộc rồi xác thực. Thành công mở không gian đúng vai trò. Với thông tin sai hoặc tài khoản ngừng hoạt động, hiển thị phản hồi phù hợp. |
| `lnkDangKy.LinkClicked` | Mở biểu mẫu đăng ký bệnh nhân. |

### 02. Đăng ký bệnh nhân

UC01 · [Ảnh giao diện](ui-ux-screens/02-dang-ky-benh-nhan.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `txtTenDangNhap` | `TextBox` | `String` | Rỗng | Nhập tên đăng nhập mong muốn. |
| `txtMatKhau` | `TextBox` | `String` | Rỗng | Nhập mật khẩu mới dưới dạng ký tự che. |
| `txtNhapLai` | `TextBox` | `String` | Rỗng | Nhập lại mật khẩu để đối chiếu. |
| `txtHoTen` | `TextBox` | `String` | Rỗng | Nhập họ tên bệnh nhân. |
| `dtpNgaySinh` | `DateTimePicker` | `Date?` | Chưa chọn | Ghi ngày sinh nếu được cung cấp. |
| `txtEmail` | `TextBox` | `String?` | Rỗng | Nhập email liên hệ nếu có. |
| `txtDienThoai` | `TextBox` | `String?` | Rỗng | Nhập số điện thoại, giữ số 0 đầu. |
| `chkHienMatKhau` | `CheckBox` | `Boolean` | False | Hiện hoặc che hai ô mật khẩu. |
| `btnDangKy` | `Button` | — | Bật | Gửi yêu cầu tạo tài khoản và hồ sơ. |
| `lnkQuayLai` | `LinkLabel` | — | Hiện | Quay lại đăng nhập. |
| `lblKetQua` | `Label` | `String` | Ẩn | Hiện lỗi hoặc xác nhận đăng ký thành công. |

| Event | Ý nghĩa |
| --- | --- |
| `Validating trên các trường nhập` | Kiểm tra trường bắt buộc, thông tin liên hệ và hai ô mật khẩu. Đưa focus đến trường sai đầu tiên. |
| `chkHienMatKhau.CheckedChanged` | Đổi trạng thái che của hai ô mật khẩu. |
| `btnDangKy.Click` | Gửi yêu cầu một lần. Báo trùng tên hoặc lỗi theo trường. Khi cả tài khoản và hồ sơ đã được lưu, thông báo thành công và dẫn về đăng nhập. |
| `lnkQuayLai.LinkClicked` | Đóng biểu mẫu và mở màn hình đăng nhập. |

### 03. Xem hồ sơ cá nhân

UC03 · [Ảnh giao diện](ui-ux-screens/03-ho-so-ca-nhan.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `lblTaiKhoan` | `Label` | `String` | Theo phiên | Hiện tên đăng nhập đang sử dụng. |
| `lblVaiTro` | `Label` | `VaiTro` | Theo phiên | Hiện vai trò của người dùng. |
| `lblTenHienThi` | `Label` | `String` | Đọc từ hồ sơ | Hiện tên dùng trong ứng dụng. |
| `lblEmail` | `Label` | `String?` | Đọc từ hồ sơ | Hiện email liên hệ nếu có. |
| `lblDienThoai` | `Label` | `String?` | Đọc từ hồ sơ | Hiện số điện thoại liên hệ nếu có. |
| `btnSua` | `Button` | — | Bật | Mở chế độ sửa thông tin cá nhân. |
| `btnDoiMatKhau` | `Button` | — | Bật | Mở hộp thoại đổi mật khẩu. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Đọc hồ sơ của tài khoản trong phiên và đưa dữ liệu lên các nhãn. |
| `btnSua.Click` | Mở biểu mẫu sửa với thông tin vừa đọc. |
| `btnDoiMatKhau.Click` | Mở hộp thoại đổi mật khẩu và đặt focus vào ô mật khẩu hiện tại. |

### 04. Cập nhật hồ sơ cá nhân

UC03 · [Ảnh giao diện](ui-ux-screens/04-cap-nhat-ho-so.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `txtTenHienThi` | `TextBox` | `String` | Tên hiện tại | Sửa tên hiển thị. |
| `txtEmail` | `TextBox` | `String?` | Email hiện tại hoặc rỗng | Sửa email liên hệ. |
| `txtDienThoai` | `TextBox` | `String?` | Số hiện tại hoặc rỗng | Sửa số điện thoại liên hệ. |
| `btnLuu` | `Button` | — | Bật | Gửi thay đổi đã nhập. |
| `btnBoQua` | `Button` | — | Bật | Quay về hồ sơ đang lưu. |
| `lblKetQua` | `Label` | `String` | Ẩn | Hiện kết quả lưu hoặc lỗi. |

| Event | Ý nghĩa |
| --- | --- |
| `txtTenHienThi.Validating / txtEmail.Validating / txtDienThoai.Validating` | Kiểm tra tên bắt buộc và định dạng trường liên hệ khi có giá trị. |
| `btnLuu.Click` | Lưu trong phạm vi tài khoản hiện tại, tải lại thông tin đã lưu và hiển thị kết quả. |
| `btnBoQua.Click` | Bỏ thay đổi đang nhập và quay về chế độ đọc. |

### 05. Đổi mật khẩu

UC04 · [Ảnh giao diện](ui-ux-screens/05-doi-mat-khau.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `txtMatKhauHienTai` | `TextBox` | `String` | Rỗng | Nhập mật khẩu đang sử dụng. |
| `txtMatKhauMoi` | `TextBox` | `String` | Rỗng | Nhập mật khẩu mới. |
| `txtNhapLai` | `TextBox` | `String` | Rỗng | Nhập lại mật khẩu mới. |
| `chkHienMatKhau` | `CheckBox` | `Boolean` | False | Hiện hoặc che dữ liệu mật khẩu. |
| `btnCapNhat` | `Button` | — | Bật | Gửi yêu cầu đổi mật khẩu. |
| `btnQuayLai` | `Button` | — | Bật | Đóng hộp thoại. |
| `lblLoi` | `Label` | `String` | Ẩn | Hiện phản hồi theo trường. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Đặt focus vào mật khẩu hiện tại và che dữ liệu nhập. |
| `chkHienMatKhau.CheckedChanged` | Cập nhật chế độ hiển thị của ba ô. |
| `txtNhapLai.Validating` | Kiểm tra hai ô mật khẩu mới khớp nhau. |
| `btnCapNhat.Click` | Xác minh mật khẩu hiện tại và điều kiện mật khẩu mới. Báo lỗi tại trường tương ứng hoặc xác nhận cập nhật thành công. |
| `btnQuayLai.Click / Form.KeyDown (Esc)` | Xóa dữ liệu nhập mật khẩu, đóng hộp thoại và trả focus cho nút đã mở. |

## Tra cứu và đặt lịch khám

### 06. Tra cứu chuyên khoa

UC05 · [Ảnh giao diện](ui-ux-screens/06-tra-cuu-chuyen-khoa.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `txtTimChuyenKhoa` | `TextBox` | `String` | Rỗng | Tìm theo tên hoặc mã khoa. |
| `lstChuyenKhoa` | `ListView` | `List<ChuyenKhoa>` | Các khoa đang hoạt động | Hiện mã, tên và thông tin tóm tắt. |
| `lblTrangThai` | `Label` | `String` | Nhắc chọn chuyên khoa | Hiện hướng dẫn hoặc kết quả rỗng. |
| `btnXemBacSi` | `Button` | — | Tắt đến khi có khoa | Mở danh sách bác sĩ của khoa được chọn. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Đọc danh sách khoa đang hoạt động. |
| `txtTimChuyenKhoa.TextChanged` | Lọc theo tên hoặc mã, hiện thông báo khi danh sách rỗng. |
| `lstChuyenKhoa.SelectedIndexChanged` | Đọc lại trạng thái khoa và cập nhật lựa chọn. |
| `btnXemBacSi.Click` | Mở bác sĩ theo khoa còn hiệu lực, yêu cầu chọn lại nếu trạng thái vừa thay đổi. |

### 07. Tra cứu bác sĩ

UC06 · [Ảnh giao diện](ui-ux-screens/07-tra-cuu-bac-si.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `txtTimBacSi` | `TextBox` | `String` | Rỗng | Tìm theo tên hoặc mã bác sĩ. |
| `cboChuyenKhoa` | `ComboBox` | `MaChuyenKhoa?` | Khoa chuyển sang hoặc Tất cả | Giới hạn danh sách theo chuyên khoa. |
| `lstBacSi` | `ListView` | `List<BacSi>` | Bác sĩ đang hoạt động phù hợp bộ lọc | Hiện mã, tên và khoa của từng bác sĩ. |
| `pnlThongTinBacSi` | `Panel` | `ThongTinBacSi?` | Chưa chọn bác sĩ | Vùng hiển thị thông tin khi có lựa chọn. |
| `btnThongTinBacSi` | `Button` | — | Tắt đến khi có bác sĩ | Mở thông tin bác sĩ được chọn. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Nạp khoa, khôi phục khoa được truyền nếu có và tải kết quả. |
| `txtTimBacSi.TextChanged / cboChuyenKhoa.SelectedIndexChanged` | Làm mới kết quả theo từ khóa và khoa. |
| `lstBacSi.SelectedIndexChanged` | Đối chiếu bác sĩ và khoa đang hoạt động trước khi mở chi tiết. |
| `btnThongTinBacSi.Click` | Hiện thông tin công khai của bác sĩ. |

### 08. Xem thông tin bác sĩ

UC07 · [Ảnh giao diện](ui-ux-screens/08-thong-tin-bac-si.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `lstBacSi` | `ListView` | `List<BacSi>` | Giữ bộ lọc và bác sĩ đã chọn | Cho phép xem một hồ sơ khác. |
| `lblTenBacSi` | `Label` | `String` | Bác sĩ đã chọn | Hiện tên bác sĩ. |
| `lblChuyenKhoa` | `Label` | `String` | Khoa của bác sĩ đã chọn | Hiện tên chuyên khoa. |
| `lblGioiThieu` | `Label` | `String?` | Nội dung công khai hoặc rỗng | Trình bày phần giới thiệu nếu có. |
| `btnChonGio` | `Button` | — | Bật nếu bác sĩ và khoa còn hoạt động | Chuyển sang chọn ngày và giờ của bác sĩ. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Đọc thông tin công khai mới nhất, hiện tên và khoa cả khi chưa có giới thiệu. |
| `lstBacSi.SelectedIndexChanged` | Đọc và hiển thị thông tin bác sĩ mới chọn. |
| `btnChonGio.Click` | Mở màn hình đặt lịch với khoa và bác sĩ hiện tại. |

### 09. Chọn ngày và khung giờ

UC08, UC13 · [Ảnh giao diện](ui-ux-screens/09-chon-ngay-va-khung-gio.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `cboChuyenKhoa` | `ComboBox` | `MaChuyenKhoa?` | Khoa đã chọn khi tra cứu hoặc chưa chọn | Xác định phạm vi bác sĩ. |
| `cboBacSi` | `ComboBox` | `MaBacSi?` | Bác sĩ chuyển sang hoặc chưa chọn | Xác định bác sĩ cần đọc lịch. |
| `calNgayKham` | `DateTimePicker` | `Date` | Ngày đã chọn hoặc ngày hiện tại | Chọn ngày khám. |
| `grpBuoiSang` | `FlowLayoutPanel` | `List<KhungGio>` | Nạp theo bác sĩ và ngày | Hiện các lượt trong ca sáng và trạng thái khả dụng. |
| `grpBuoiChieu` | `FlowLayoutPanel` | `List<KhungGio>` | Nạp theo bác sĩ và ngày | Hiện các lượt trong ca chiều và trạng thái khả dụng. |
| `btnKhungGio` | `Button` | `MaKhungGio` | Chưa có khung được chọn | Chọn một lượt còn trống. Khung không khả dụng ở trạng thái tắt. |
| `pnlTomTat` | `Panel` | `TomTatDatLich` | Có người khám, chưa có giờ | Hiện người khám, bác sĩ, ngày và giờ đang chọn. |
| `btnXemLai` | `Button` | — | Tắt khi thiếu lựa chọn | Sang bước xem lại thông tin. |

| Event | Ý nghĩa |
| --- | --- |
| `cboChuyenKhoa.SelectedIndexChanged` | Nạp bác sĩ theo khoa và làm mới khung. |
| `cboBacSi.SelectedIndexChanged / calNgayKham.ValueChanged` | Đọc khung của bác sĩ theo ngày và xóa giờ đã chọn. |
| `btnKhungGio.Click` | Chọn đúng một khung và cập nhật tóm tắt. |
| `btnXemLai.Click` | Kiểm tra đủ thông tin và điều kiện đặt rồi mở bước xác nhận. |

### 10. Chọn hồ sơ khi đặt hộ

UC13 · [Ảnh giao diện](ui-ux-screens/10-dat-ho-chon-benh-nhan.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `txtTimBenhNhan` | `TextBox` | `String` | Rỗng | Tìm theo họ tên, mã hồ sơ hoặc số điện thoại. |
| `dgvBenhNhan` | `DataGridView` | `List<HoSoBenhNhan>` | Chưa có kết quả tìm | Hiện tên, mã và thông tin đối chiếu để phân biệt người trùng tên. |
| `btnChonHoSo` | `Button` | `MaBenhNhan` | Tắt khi chưa có dòng chọn | Xác nhận người khám được đặt hộ. |
| `lblBenhNhanDaChon` | `Label` | `String?` | Chưa chọn hồ sơ | Hiện tên và mã người khám sau khi chọn. |
| `btnChonLai` | `Button` | — | Ẩn khi chưa chọn | Xóa lựa chọn để tìm hồ sơ khác. |
| `pnlChonLich` | `Panel` | `TomTatDatLich?` | Chưa đủ dữ liệu để tiếp tục | Giữ thông tin bác sĩ, ngày và giờ đang chọn. |

| Event | Ý nghĩa |
| --- | --- |
| `txtTimBenhNhan.TextChanged` | Tìm hồ sơ trong phạm vi của nhân viên, hiển thị kết quả phân biệt đủ thông tin. |
| `dgvBenhNhan.SelectionChanged` | Cho phép xác nhận hồ sơ đang chọn. |
| `btnChonHoSo.Click` | Gắn người khám vào yêu cầu đặt hộ và cập nhật tóm tắt. |
| `btnChonLai.Click` | Bỏ hồ sơ đã chọn để đối chiếu lại. |

### 11. Xác nhận đặt lịch

UC13, UC14 · [Ảnh giao diện](ui-ux-screens/11-xac-nhan-dat-lich.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `lblNguoiKham` | `Label` | `String` | Họ tên và mã hồ sơ đã chọn | Kiểm tra người sẽ đến khám. |
| `lblBacSiChuyenKhoa` | `Label` | `String` | Bác sĩ và khoa đã chọn | Nhắc lại bác sĩ khám. |
| `lblNgayGio` | `Label` | `DateTime` | Khung đã chọn | Nhắc lại thời điểm khám theo giờ Việt Nam. |
| `btnChonLai` | `Button` | — | Bật | Quay về bước chọn giờ. |
| `btnXacNhan` | `Button` | — | Bật khi yêu cầu đủ điều kiện ban đầu | Gửi yêu cầu đặt lịch. |
| `lblKetQua` | `Label` | `String` | Ẩn | Hiện trạng thái đang xử lý hoặc lỗi. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Nạp dữ liệu đã chọn vào phần xác nhận. |
| `btnChonLai.Click` | Quay lại, giữ người khám, bác sĩ và ngày đang chọn. |
| `btnXacNhan.Click` | Tạm khóa nút, kiểm tra lại điều kiện và ghi lịch. Thành công mở kết quả. Nếu mất khả dụng, quay về chọn giờ với lý do cụ thể. |

### 12. Đặt lịch thành công

UC13 · [Ảnh giao diện](ui-ux-screens/12-dat-lich-thanh-cong.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `lblTrangThai` | `Label` | `TrangThaiLichHen` | Đã xác nhận | Cho biết lịch đã được ghi. |
| `lblMaLich` | `Label` | `MaLichHen` | Mã lịch vừa tạo | Dùng để tra cứu khi cần. |
| `lblBacSi` | `Label` | `String` | Bác sĩ đã xác nhận | Hiện tên bác sĩ thực hiện khám. |
| `lblNgayGio` | `Label` | `DateTime` | Thời điểm đã xác nhận | Hiện ngày và giờ khám. |
| `btnXemLich` | `Button` | — | Bật | Mở chi tiết của mã lịch vừa tạo. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Hiển thị thông tin của lịch đã lưu thành công. |
| `btnXemLich.Click` | Chuyển tới danh sách và mở đúng chi tiết lịch. |

### 13. Xử lý giờ vừa mất khả dụng

UC13, UC14 · [Ảnh giao diện](ui-ux-screens/13-xung-dot-khung-gio.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `lblLoiKhungGio` | `Label` | `String` | Lý do trả về từ lần xác nhận | Báo giờ vừa bị chiếm, đã đóng hoặc điều kiện vừa thay đổi. |
| `cboBacSi` | `ComboBox` | `MaBacSi` | Bác sĩ trước khi lỗi | Giữ lựa chọn bác sĩ để phục hồi nhanh. |
| `calNgayKham` | `DateTimePicker` | `Date` | Ngày đã chọn | Giữ ngày để xem lại các giờ còn trống. |
| `btnKhungGio` | `Button` | `MaKhungGio` | Chưa chọn giờ thay thế | Chỉ bật các khung còn khả dụng. |
| `pnlTomTat` | `Panel` | `TomTatDatLich` | Giữ người khám, xóa giờ cũ | Hiện lựa chọn còn hiệu lực. |
| `btnXemLai` | `Button` | — | Tắt khi chưa chọn giờ mới | Xem lại sau khi người dùng chọn giờ khác. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Làm mới khung giờ, hiển thị lý do và đặt focus vào vùng chọn giờ. |
| `btnKhungGio.Click` | Chọn giờ thay thế, cập nhật tóm tắt và bật nút xem lại. |
| `btnXemLai.Click` | Mở lại bước xác nhận cho giờ mới. |

## Lịch hẹn, tiếp nhận và thông báo

### 14. Lịch hẹn của tôi

UC15 · [Ảnh giao diện](ui-ux-screens/14-lich-hen-cua-toi.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `tabSapToiLichSu` | `TabControl` | `NhomLichHen` | Sắp tới | Chuyển giữa các lịch còn sắp khám và lịch sử. |
| `dgvLichHen` | `DataGridView` | `List<LichHen>` | Lịch trong phạm vi bệnh nhân | Hiện mã, ngày, giờ, bác sĩ và trạng thái. |
| `pnlChiTiet` | `Panel` | `ChiTietLichHen?` | Chưa chọn hoặc lịch được truyền tới | Hiện chi tiết hiện hành của lịch đã chọn. |
| `btnDoiLich` | `Button` | — | Tắt khi chưa chọn lịch hợp lệ | Bắt đầu đổi giờ khám. |
| `btnHuyLich` | `Button` | — | Tắt khi chưa chọn lịch hợp lệ | Mở xác nhận hủy. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown / tabSapToiLichSu.SelectedIndexChanged` | Đọc nhóm lịch trong phạm vi tài khoản. |
| `dgvLichHen.SelectionChanged` | Đọc trạng thái mới nhất và cập nhật các thao tác được phép theo quyền và hạn. |
| `btnDoiLich.Click` | Kiểm tra lại trước khi mở bộ chọn giờ mới. |
| `btnHuyLich.Click` | Kiểm tra lại trước khi mở hộp thoại xác nhận. |

### 15. Tra cứu lịch hẹn

UC16 · [Ảnh giao diện](ui-ux-screens/15-tra-cuu-lich-hen.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `txtTuKhoa` | `TextBox` | `String` | Rỗng | Nhập mã lịch, tên bệnh nhân hoặc số điện thoại. |
| `btnTim` | `Button` | — | Bật | Áp dụng tiêu chí tìm kiếm. |
| `dgvKetQua` | `DataGridView` | `List<LichHen>` | Chưa có kết quả tìm | Hiện người khám, mã lịch, bác sĩ, giờ và trạng thái. |
| `pnlChiTiet` | `Panel` | `ChiTietLichHen?` | Chưa chọn dòng | Trình bày thông tin đối chiếu của lịch. |
| `lblKetQua` | `Label` | `String` | Ẩn | Hiện kết quả rỗng hoặc từ chối truy cập. |

| Event | Ý nghĩa |
| --- | --- |
| `txtTuKhoa.TextChanged` | Cập nhật tiêu chí và bỏ thông tin chi tiết nếu dòng cũ nằm ngoài kết quả. |
| `btnTim.Click / txtTuKhoa.KeyDown (Enter)` | Tra cứu theo phạm vi công việc. Nếu nhiều kết quả, yêu cầu nhân viên chọn đúng hồ sơ và lịch. |
| `dgvKetQua.SelectionChanged` | Đọc chi tiết theo quyền và hiện trạng thái hiện hành. |

### 16. Chọn giờ mới khi đổi lịch

UC17 · [Ảnh giao diện](ui-ux-screens/16-doi-lich-chon-gio.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `lblMaLich` | `Label` | `MaLichHen` | Mã lịch đang đổi | Giữ ngữ cảnh lịch hẹn ban đầu. |
| `cboChuyenKhoa` | `ComboBox` | `MaChuyenKhoa` | Khoa của lịch hiện tại | Lọc bác sĩ để chọn giờ mới. |
| `cboBacSi` | `ComboBox` | `MaBacSi` | Bác sĩ của lịch hiện tại | Chọn bác sĩ cho giờ đề xuất. |
| `calNgayKham` | `DateTimePicker` | `Date` | Ngày của lịch hiện tại | Xác định ngày dự kiến khám. |
| `btnKhungGio` | `Button` | `MaKhungGio` | Chưa chọn giờ mới | Chọn một khung có thể đổi tới. |
| `pnlTomTat` | `Panel` | `TomTatDatLich` | Giữ người khám và lịch đang đổi | Hiện bác sĩ, ngày và giờ mới đang chọn. |
| `btnXemLai` | `Button` | — | Tắt đến khi chọn giờ | Chuyển sang so sánh lịch cũ và mới. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Đọc lại lịch và kiểm tra quyền, trạng thái, thời hạn trên khung hiện tại. |
| `cboChuyenKhoa.SelectedIndexChanged / cboBacSi.SelectedIndexChanged / calNgayKham.ValueChanged` | Cập nhật bác sĩ hoặc khung phù hợp và bỏ giờ đề xuất cũ. |
| `btnKhungGio.Click` | Chọn giờ đề xuất. Nếu trùng giờ và khung hiện tại, thông báo giữ nguyên. |
| `btnXemLai.Click` | Kiểm tra sơ bộ khả dụng, loại trừ chính lịch đang đổi khi xét giao giờ. |

### 17. Xác nhận đổi lịch

UC17 · [Ảnh giao diện](ui-ux-screens/17-xac-nhan-doi-lich.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `lblNguoiKham` | `Label` | `String` | Người khám của lịch hiện tại | Nhắc lại danh tính người khám. |
| `lblLichHienTai` | `Label` | `ThongTinLichHen` | Lịch đang lưu | Hiện khung và bác sĩ trước khi đổi. |
| `lblGioDeXuat` | `Label` | `ThongTinKhungDat` | Khung mới đã chọn | Hiện khung và bác sĩ sau khi đổi. |
| `txtLyDoHoTro` | `TextBox` | `String?` | Rỗng, hiện khi nhân viên hỗ trợ | Nhập lý do đổi hộ bắt buộc đối với nhân viên. |
| `btnChonLai` | `Button` | — | Bật | Quay lại bộ chọn giờ. |
| `btnXacNhanDoi` | `Button` | — | Bật khi đủ dữ liệu | Xác nhận đổi lịch. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Hiện giờ cũ và giờ mới cạnh nhau và hiển thị trường lý do theo vai trò. |
| `txtLyDoHoTro.Validating` | Yêu cầu lý do nếu nhân viên thực hiện. |
| `btnChonLai.Click` | Quay về bước chọn giờ, giữ thông tin còn hiệu lực. |
| `btnXacNhanDoi.Click` | Kiểm tra lại quyền, hạn và khả dụng khi ghi. Thành công giữ mã lịch và hiển thị khung mới. Nếu khung không còn trống, yêu cầu chọn lại. |

### 18. Xác nhận hủy lịch

UC18 · [Ảnh giao diện](ui-ux-screens/18-xac-nhan-huy-lich.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `lblLichSeHuy` | `Label` | `ThongTinLichHen` | Lịch đang chọn | Hiện người khám, mã và giờ sẽ hủy. |
| `txtLyDoHoTro` | `TextBox` | `String?` | Rỗng, hiện khi nhân viên hỗ trợ | Ghi lý do hủy hộ. |
| `btnGiuLich` | `Button` | — | Bật, nhận focus đầu tiên | Đóng xác nhận và giữ lịch. |
| `btnXacNhanHuy` | `Button` | — | Bật khi đủ điều kiện ban đầu | Gửi yêu cầu hủy. |
| `lblKetQua` | `Label` | `String` | Ẩn | Hiện lý do từ chối hoặc trạng thái đã hủy. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Đọc lại lịch và xác định hành động được phép. |
| `txtLyDoHoTro.Validating` | Bắt buộc nhập lý do khi nhân viên hủy hộ. |
| `btnGiuLich.Click / Form.KeyDown (Esc)` | Đóng hộp thoại và trả focus về nút mở. |
| `btnXacNhanHuy.Click` | Kiểm tra lại quyền và hạn. Thành công giữ mã cùng lịch sử và hiển thị Đã hủy. Khi lịch đã hủy trước đó, trả trạng thái hiện có. |

### 19. Tiếp nhận hôm nay

UC19, UC20 · [Ảnh giao diện](ui-ux-screens/19-tiep-nhan-hom-nay.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `txtTim` | `TextBox` | `String` | Rỗng | Tìm theo tên, số điện thoại hoặc mã lịch. |
| `tabTrangThai` | `TabControl` | `NhomTiepNhan` | Tất cả | Chuyển giữa Tất cả, Chờ tiếp nhận và Đã quá giờ. |
| `dgvLichTiepNhan` | `DataGridView` | `List<LichHen>` | Lịch trong ngày, giờ tăng dần | Hiện danh sách lịch theo bộ lọc. |
| `pnlChiTiet` | `Panel` | `ChiTietLichHen?` | Chưa chọn dòng | Hiện hồ sơ, bác sĩ, khung và trạng thái hiện hành. |
| `chkDaDoiChieu` | `CheckBox` | `Boolean` | False | Xác nhận đã đối chiếu đúng người và đúng lịch. |
| `btnTiepNhan` | `Button` | — | Tắt khi chưa đối chiếu | Mở xác nhận tiếp nhận khi lịch hợp lệ. |
| `btnGhiKhongDen` | `Button` | — | Ẩn khi chưa tới giờ kết thúc hoặc lịch không phù hợp | Mở xác nhận Không đến. |

| Event | Ý nghĩa |
| --- | --- |
| `txtTim.TextChanged / tabTrangThai.SelectedIndexChanged` | Áp dụng bộ lọc và làm mới danh sách trong ngày. |
| `dgvLichTiepNhan.SelectionChanged` | Đọc chi tiết hiện tại và bỏ dấu đối chiếu của dòng trước. |
| `chkDaDoiChieu.CheckedChanged` | Bật hành động phù hợp khi đã đối chiếu và trạng thái cho phép. |
| `btnTiepNhan.Click` | Mở hộp thoại tiếp nhận đúng lịch đang chọn. |
| `btnGhiKhongDen.Click` | Mở hộp thoại ghi không đến khi lịch đã quá giờ. |

### 20. Xác nhận tiếp nhận

UC19 · [Ảnh giao diện](ui-ux-screens/20-xac-nhan-tiep-nhan.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `lblThongTinXacNhan` | `Label` | `ThongTinLichHen` | Lịch đã đối chiếu | Hiện người khám, mã lịch và giờ khám. |
| `btnQuayLai` | `Button` | — | Bật | Đóng hộp thoại. |
| `btnXacNhanTiepNhan` | `Button` | — | Bật khi hồ sơ đã được đối chiếu | Xác nhận bệnh nhân đến khám. |
| `lblKetQua` | `Label` | `String` | Ẩn | Hiện từ chối hoặc kết quả tiếp nhận. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Hiện lại thông tin nhận diện để nhân viên kiểm tra lần cuối. |
| `btnQuayLai.Click / Form.KeyDown (Esc)` | Đóng hộp thoại và trở về dòng lịch đã chọn. |
| `btnXacNhanTiepNhan.Click` | Kiểm tra lại quyền, ngày, mốc giờ và trạng thái trước khi ghi. Phân biệt mới tiếp nhận, đã tiếp nhận từ trước và từ chối. |

### 21. Xác nhận ghi không đến

UC20 · [Ảnh giao diện](ui-ux-screens/21-xac-nhan-khong-den.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `lblThongTinXacNhan` | `Label` | `ThongTinLichHen` | Lịch quá giờ đã chọn | Hiện người khám, mã lịch và giờ. |
| `lblGioKetThuc` | `Label` | `DateTime` | Mốc kết thúc của khung | Giúp xác minh lịch đã tới hoặc qua giờ kết thúc. |
| `btnQuayLai` | `Button` | — | Bật | Quay lại danh sách đã lọc. |
| `btnXacNhanKhongDen` | `Button` | — | Bật khi lịch quá giờ và vẫn Đã xác nhận | Gửi yêu cầu ghi Không đến. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Hiện đúng lịch và mốc kết thúc để kiểm tra. |
| `btnQuayLai.Click / Form.KeyDown (Esc)` | Đóng hộp thoại và giữ lựa chọn hiện tại. |
| `btnXacNhanKhongDen.Click` | Kiểm tra lại mốc giờ và trạng thái. Nếu lịch vừa được tiếp nhận, trả trạng thái mới nhất và giữ kết quả đã ghi. |

### 22. Hộp thư thông báo

UC21 · [Ảnh giao diện](ui-ux-screens/22-hop-thu-thong-bao.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `dtpTuNgay` | `DateTimePicker` | `Date?` | Chưa giới hạn | Chọn ngày bắt đầu khi lọc. |
| `dtpDenNgay` | `DateTimePicker` | `Date?` | Chưa giới hạn | Chọn ngày kết thúc khi lọc. |
| `btnLoc` | `Button` | — | Bật | Áp dụng khoảng ngày đã chọn. |
| `lstThongBao` | `ListView` | `List<ThongBao>` | Thông báo của tài khoản, mới trước | Hiện loại thông báo, thời điểm và mã lịch. |
| `pnlNoiDung` | `Panel` | `ChiTietThongBao?` | Chưa chọn hoặc mục mới nhất | Hiện nội dung gốc và thời điểm tạo. |
| `btnXemLichLienQuan` | `Button` | — | Tắt khi chưa có thông báo hợp lệ | Mở lịch hẹn được nhắc tới. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Tải hộp thư của đúng tài khoản. |
| `btnLoc.Click` | Kiểm tra khoảng ngày và cập nhật kết quả. |
| `lstThongBao.SelectedIndexChanged` | Kiểm tra chủ sở hữu trước khi đọc nội dung và mã lịch liên quan. |
| `btnXemLichLienQuan.Click` | Mở lịch theo quyền và hiển thị trạng thái hiện hành. |

### 23. Lịch làm việc của bác sĩ

UC09 · [Ảnh giao diện](ui-ux-screens/23-bac-si-lich-lam-viec.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `cboBacSi` | `ComboBox` | `MaBacSi` | Bác sĩ trong phiên, khóa chọn | Giới hạn lịch theo bác sĩ đang đăng nhập. |
| `calNgayLamViec` | `DateTimePicker` | `Date` | Ngày hiện tại | Chọn ngày cần xem. |
| `lstCa` | `ListView` | `List<CaTheoNgay>` | Các ca theo ngày nếu có | Hiện ca sáng hoặc chiều và tình trạng mở. |
| `grpKhungGio` | `FlowLayoutPanel` | `List<KhungGio>` | Khung của ca đã chọn | Hiện giờ và trạng thái từng khung ở chế độ xem. |
| `lblTrangThai` | `Label` | `String` | Ẩn khi có lịch | Giải thích khi ngày chọn chưa có ca. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown / calNgayLamViec.ValueChanged` | Đọc lịch của bác sĩ trong phiên theo ngày chọn. |
| `lstCa.SelectedIndexChanged` | Hiển thị khung và trạng thái của ca tương ứng. |

### 24. Lịch khám của bác sĩ

UC15 · [Ảnh giao diện](ui-ux-screens/24-bac-si-lich-kham.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `dgvLichKham` | `DataGridView` | `List<LichHen>` | Lịch thuộc bác sĩ trong phiên | Hiện giờ, mã lịch, bệnh nhân và trạng thái. |
| `pnlChiTiet` | `Panel` | `ChiTietLichHen?` | Chưa chọn hoặc lịch được chuyển tới | Hiện dữ liệu của lịch đang xem. |
| `lblTrangThai` | `Label` | `TrangThaiLichHen?` | Theo lịch chọn | Hiện trạng thái đọc từ lịch hẹn. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Đọc lịch khám trong phạm vi bác sĩ và hiển thị danh sách. |
| `dgvLichKham.SelectionChanged` | Đọc lại chi tiết của lịch được chọn và kiểm tra phạm vi trước khi hiện. |

## Quản lý lịch làm việc

### 25. Quản trị lịch làm việc

UC09, UC10, UC11, UC12 · [Ảnh giao diện](ui-ux-screens/25-quan-tri-lich-lam-viec.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `cboBacSi` | `ComboBox` | `MaBacSi?` | Chưa chọn hoặc bác sĩ từ màn hình trước | Xác định phạm vi quản lý. |
| `calNgayLamViec` | `DateTimePicker` | `Date` | Ngày hiện tại hoặc ngày đã chọn | Chọn ngày làm việc. |
| `grpKhungGio` | `FlowLayoutPanel` | `List<KhungGio>` | Nạp theo bác sĩ và ngày | Hiện giờ, trạng thái và lựa chọn một khung. |
| `btnKhungGio` | `Button` | `MaKhungGio` | Chưa chọn khung | Chọn một khung để xác định phạm vi thay đổi. |
| `btnChonCa` | `Button` | `MaCaNgay` | Bật khi có ca phù hợp | Chọn cả ca làm phạm vi thay đổi. |
| `grpThaoTac` | `TabControl` | `LoaiThaoTacLich` | Chế độ xem trước hoặc thao tác đang chọn | Chuyển tới tạo, điều chỉnh, đóng hoặc mở lịch. |
| `pnlPhuongAn` | `Panel` | `PhuongAnLich?` | Chưa có phương án | Hiện đối tượng, phạm vi và thông tin xem trước. |

| Event | Ý nghĩa |
| --- | --- |
| `cboBacSi.SelectedIndexChanged / calNgayLamViec.ValueChanged` | Nạp lịch theo bác sĩ và ngày, bỏ phạm vi và phương án cũ. |
| `btnKhungGio.Click / btnChonCa.Click` | Chọn một khung hoặc cả ca và cập nhật phần tóm tắt. |
| `grpThaoTac.SelectedIndexChanged` | Mở đúng biểu mẫu và dữ liệu cần nhập cho thao tác. |

### 26. Tạo lịch định kỳ

UC10 · [Ảnh giao diện](ui-ux-screens/26-tao-lich-dinh-ky.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `radDinhKy` | `RadioButton` | `Boolean` | True | Chọn cách tạo lịch theo mẫu tuần. |
| `cboBacSi` | `ComboBox` | `MaBacSi?` | Bác sĩ đang xem hoặc chưa chọn | Gắn quy tắc cho bác sĩ. |
| `dtpTuNgay` | `DateTimePicker` | `Date` | Ngày hiện tại hoặc ngày được truyền tới | Chọn ngày đầu áp dụng. |
| `dtpDenNgay` | `DateTimePicker` | `Date?` | Chưa chốt ngày kết thúc | Chọn ngày cuối áp dụng. |
| `chkThuTrongTuan` | `CheckedListBox` | `List<ThuTrongTuan>` | Chưa chọn thứ | Chọn những thứ cần lặp. |
| `chkCa` | `CheckedListBox` | `List<CaLamViec>` | Chưa chọn ca | Chọn ca sáng, chiều hoặc cả hai. |
| `dgvPhuongAn` | `DataGridView` | `PhuongAnLich?` | Chưa có phương án | Trình bày ca và khung dự kiến, kèm xung đột nếu có. |
| `btnXemTruoc` | `Button` | — | Bật khi đủ dữ liệu | Lập phương án xem trước. |
| `btnXacNhanTao` | `Button` | — | Tắt đến khi có phương án hợp lệ | Ghi lịch sau xác nhận. |

| Event | Ý nghĩa |
| --- | --- |
| `radDinhKy.CheckedChanged` | Hiện trường khoảng ngày, các thứ và ca cần lặp. |
| `dtpTuNgay.ValueChanged / dtpDenNgay.ValueChanged / chkThuTrongTuan.ItemCheck / chkCa.ItemCheck` | Cập nhật dữ liệu đề xuất và hủy xác nhận phương án cũ. |
| `btnXemTruoc.Click` | Kiểm tra khoảng ngày, mẫu, trùng ca, chồng giờ và trạng thái bác sĩ, khoa. |
| `btnXacNhanTao.Click` | Kiểm tra lại toàn bộ và ghi trong một giao dịch. Trả kết quả cũ nếu cùng yêu cầu đã được lưu. |

### 27. Bổ sung ca theo ngày

UC10 · [Ảnh giao diện](ui-ux-screens/27-bo-sung-ca.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `radBoSung` | `RadioButton` | `Boolean` | True | Chọn bổ sung một ca thực tế. |
| `cboBacSi` | `ComboBox` | `MaBacSi?` | Bác sĩ đang xem hoặc chưa chọn | Chọn bác sĩ cần bổ sung ca. |
| `dtpNgayBoSung` | `DateTimePicker` | `Date` | Ngày đang xem hoặc ngày hiện tại | Chọn ngày bổ sung. |
| `cboCa` | `ComboBox` | `CaLamViec?` | Chưa chọn | Chọn buổi làm việc cần bổ sung. |
| `pnlPhuongAn` | `Panel` | `PhuongAnLich?` | Chưa có phương án | Hiện ca, các khung được tạo và lý do nếu trùng. |
| `btnXemTruoc` | `Button` | — | Tắt khi chưa đủ thông tin | Kiểm tra phương án bổ sung. |
| `btnXacNhanTao` | `Button` | — | Tắt trước khi phương án hợp lệ | Ghi ca và các khung. |

| Event | Ý nghĩa |
| --- | --- |
| `radBoSung.CheckedChanged` | Hiện trường chọn ngày và ca bổ sung. |
| `cboBacSi.SelectedIndexChanged / dtpNgayBoSung.ValueChanged / cboCa.SelectedIndexChanged` | Đổi phạm vi và yêu cầu xem lại. |
| `btnXemTruoc.Click` | Kiểm tra ca chưa bắt đầu, bác sĩ và khoa còn hoạt động, ca chưa tồn tại hoặc chồng giờ. |
| `btnXacNhanTao.Click` | Đọc lại điều kiện rồi ghi ca bổ sung và các khung trong cùng giao dịch. |

### 28. Điều chỉnh lịch định kỳ

UC11 · [Ảnh giao diện](ui-ux-screens/28-dieu-chinh-dinh-ky.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `cboKieuDieuChinh` | `ComboBox` | `LoaiDieuChinhLich` | Sửa định kỳ | Chọn nhánh chỉnh quy tắc lặp. |
| `cboBacSi` | `ComboBox` | `MaBacSi` | Bác sĩ đang xem | Xác định lịch bị tác động. |
| `lstQuyTac` | `ListView` | `List<QuyTacLich>` | Nạp theo bác sĩ | Chọn quy tắc định kỳ cần sửa. |
| `dtpNgayHieuLuc` | `DateTimePicker` | `Date?` | Chưa chốt | Xác định mốc bắt đầu áp dụng thay đổi. |
| `dtpDenNgayMoi` | `DateTimePicker` | `Date?` | Theo quy tắc đã chọn | Xác định biên cuối mới nếu có. |
| `chkThuTrongTuan` | `CheckedListBox` | `List<ThuTrongTuan>` | Các thứ trong mẫu hiện tại | Nhập các thứ cho mẫu mới. |
| `chkCa` | `CheckedListBox` | `List<CaLamViec>` | Ca trong mẫu hiện tại | Chọn ca của mẫu mới. |
| `dgvPhuongAn` | `DataGridView` | `PhuongAnLich?` | Chưa có phương án | Phân biệt ca sẽ đổi, ca được giữ và các lịch bị tác động. |
| `btnXemAnhHuong` | `Button` | — | Bật khi đủ thông tin | Lập và kiểm tra phương án. |
| `btnApDung` | `Button` | — | Tắt khi chưa hợp lệ | Áp dụng sau khi kiểm tra lại. |

| Event | Ý nghĩa |
| --- | --- |
| `lstQuyTac.SelectedIndexChanged` | Nạp mẫu và thời hạn ban đầu của quy tắc. |
| `dtpNgayHieuLuc.ValueChanged / dtpDenNgayMoi.ValueChanged / chkThuTrongTuan.ItemCheck / chkCa.ItemCheck` | Cập nhật dữ liệu đã nhập và bỏ kết quả xem thử cũ. |
| `btnXemAnhHuong.Click` | Liệt kê ca được giữ theo BR09 và lịch ảnh hưởng. Báo ca trùng, chồng giờ hoặc tham chiếu cản thao tác. |
| `btnApDung.Click` | Đối chiếu dữ liệu mới nhất và ghi toàn bộ phương án nếu còn hợp lệ. |

### 29. Điều chỉnh một ngày

UC11 · [Ảnh giao diện](ui-ux-screens/29-dieu-chinh-mot-ngay.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `cboKieuDieuChinh` | `ComboBox` | `LoaiDieuChinhLich` | Sửa một ngày | Chọn nhánh điều chỉnh một ca thực tế. |
| `lstCa` | `ListView` | `List<CaTheoNgay>` | Các ca của bác sĩ theo ngày | Chọn đúng ca cần sửa. |
| `dtpBatDauMoi` | `DateTimePicker` | `Time` | Giờ bắt đầu hiện tại | Nhập giờ bắt đầu đề xuất. |
| `dtpKetThucMoi` | `DateTimePicker` | `Time` | Giờ kết thúc hiện tại | Nhập giờ kết thúc đề xuất. |
| `txtLyDo` | `TextBox` | `String?` | Rỗng | Ghi chú mục đích điều chỉnh. |
| `dgvPhuongAn` | `DataGridView` | `PhuongAnLich?` | Chưa có phương án | Hiện giờ trước/sau và những lịch cản thao tác. |
| `btnXemAnhHuong` | `Button` | — | Bật khi chọn ca và đủ giờ | Kiểm tra tác động. |
| `btnApDung` | `Button` | — | Tắt khi có xung đột | Ghi ca và khung đã xác nhận. |

| Event | Ý nghĩa |
| --- | --- |
| `lstCa.SelectedIndexChanged` | Hiện ngày, ca và giờ đang lưu. |
| `dtpBatDauMoi.ValueChanged / dtpKetThucMoi.ValueChanged` | Đánh dấu phương án cũ hết hiệu lực. |
| `btnXemAnhHuong.Click` | Đối chiếu giờ, lịch đang chiếm chỗ và lịch sử khung. Nếu bị chặn, hiển thị mã lịch và nguyên nhân. |
| `btnApDung.Click` | Kiểm tra lại và đánh dấu ca chỉnh riêng khi lưu thành công. |

### 30. Gia hạn lịch định kỳ

UC11 · [Ảnh giao diện](ui-ux-screens/30-gia-han-lich.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `cboKieuDieuChinh` | `ComboBox` | `LoaiDieuChinhLich` | Gia hạn | Chọn nhánh mở rộng thời hạn quy tắc. |
| `lstQuyTac` | `ListView` | `List<QuyTacLich>` | Nạp theo bác sĩ | Chọn quy tắc cần gia hạn. |
| `lblDenNgayCu` | `Label` | `Date` | Biên cuối quy tắc hiện tại | Cho biết mốc dùng để sinh ca bổ sung. |
| `dtpDenNgayMoi` | `DateTimePicker` | `Date?` | Chưa chọn mốc mới | Chọn ngày cuối mới sau mốc cũ. |
| `dgvPhuongAn` | `DataGridView` | `PhuongAnLich?` | Chưa có phương án | Liệt kê các ca còn thiếu được đề xuất. |
| `btnXemAnhHuong` | `Button` | — | Bật khi đủ dữ liệu | Xem các ca sẽ được thêm. |
| `btnApDung` | `Button` | — | Tắt trước khi có phương án hợp lệ | Lưu gia hạn. |

| Event | Ý nghĩa |
| --- | --- |
| `lstQuyTac.SelectedIndexChanged` | Cập nhật mốc cũ và mẫu thứ, ca cần giữ. |
| `dtpDenNgayMoi.ValueChanged` | Kiểm tra mốc mới sau mốc cũ và bỏ phương án xem trước cũ. |
| `btnXemAnhHuong.Click` | Lập danh sách ca còn thiếu sau ngày cuối cũ, giữ các ca có sẵn. |
| `btnApDung.Click` | Kiểm tra lại rồi lưu mốc mới và các ca còn thiếu. |

### 31. Mở lại ca hoặc khung

UC11 · [Ảnh giao diện](ui-ux-screens/31-mo-lai-khung-gio.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `cboKieuDieuChinh` | `ComboBox` | `LoaiDieuChinhLich` | Mở lại | Chọn nhánh khôi phục trạng thái mở. |
| `lstCa` | `ListView` | `List<CaTheoNgay>` | Các ca theo bác sĩ và ngày | Chọn ca chứa phạm vi cần mở lại. |
| `cboPhamVi` | `ComboBox` | `PhamViCa?` | Chưa chọn | Chọn cả ca hoặc một khung đã đóng. |
| `txtLyDo` | `TextBox` | `String` | Rỗng | Nhập lý do mở lại. |
| `pnlPhuongAn` | `Panel` | `PhuongAnLich?` | Chưa có phương án | Hiện chính xác phạm vi, trạng thái cũ và trạng thái dự kiến. |
| `btnXemAnhHuong` | `Button` | — | Tắt khi chưa đủ dữ liệu | Kiểm tra điều kiện mở lại. |
| `btnApDung` | `Button` | — | Tắt trước khi phương án hợp lệ | Áp dụng việc mở lại. |

| Event | Ý nghĩa |
| --- | --- |
| `lstCa.SelectedIndexChanged / cboPhamVi.SelectedIndexChanged` | Tải trạng thái và bỏ xem trước cũ. |
| `txtLyDo.Validating` | Yêu cầu lý do khi đề xuất mở lại. |
| `btnXemAnhHuong.Click` | Kiểm tra ca hoặc khung chưa bắt đầu, đúng phạm vi và điều kiện mở lại. |
| `btnApDung.Click` | Đọc lại và chỉ cập nhật trạng thái trong phạm vi, bảo toàn mã, giờ và lịch sử. |

### 32. Đóng khung bị chặn

UC12 · [Ảnh giao diện](ui-ux-screens/32-dong-khung-bi-chan.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `lstKhung` | `ListView` | `List<KhungGio>` | Khung của ngày đang xem | Cho phép chọn lại giờ khác để đóng. |
| `lblPhamVi` | `Label` | `PhamViCa` | Khung vừa kiểm tra | Xác định khung không thể đóng. |
| `txtLyDo` | `TextBox` | `String` | Giữ lý do đã nhập | Giữ nội dung khi người dùng sửa phạm vi. |
| `dgvLichBiAnhHuong` | `DataGridView` | `List<AnhHuongLichHen>` | Lịch cản thao tác | Hiện mã, giờ và trạng thái cần xử lý. |
| `lblCanhBao` | `Label` | `String` | Lý do phương án bị chặn | Giải thích điều kiện không thỏa. |
| `btnXemAnhHuong` | `Button` | — | Bật | Chạy lại kiểm tra sau khi đổi phạm vi. |
| `btnXacNhanDong` | `Button` | — | Tắt hoặc ẩn | Chặn xác nhận phương án đang xung đột. |

| Event | Ý nghĩa |
| --- | --- |
| `lstKhung.SelectedIndexChanged` | Chọn lại phạm vi và làm mất hiệu lực phương án cũ. |
| `btnXemAnhHuong.Click` | Đọc lại lịch ảnh hưởng. Hiện hướng xử lý phù hợp với Đã xác nhận hoặc Đã tiếp nhận. |

### 33. Xem trước đóng cả ca

UC12 · [Ảnh giao diện](ui-ux-screens/33-dong-ca-xem-truoc.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `btnChonCa` | `Button` | `MaCaNgay` | Ca đã chọn | Xác định toàn bộ ca cần đóng. |
| `lblPhamVi` | `Label` | `PhamViCa` | Cả ca đã xác nhận xem trước | Hiện ngày, buổi và số khung. |
| `txtLyDo` | `TextBox` | `String` | Lý do đã nhập hoặc rỗng | Ghi lý do đóng ca. |
| `dgvLichBiAnhHuong` | `DataGridView` | `List<AnhHuongLichHen>` | Danh sách trống ở trạng thái đủ điều kiện | Xác nhận phạm vi chưa có lịch cản. |
| `btnXemAnhHuong` | `Button` | — | Bật | Chạy lại bản xem trước. |
| `btnXacNhanDong` | `Button` | — | Bật khi phương án và lý do hợp lệ | Ghi đóng phạm vi đã xem. |

| Event | Ý nghĩa |
| --- | --- |
| `btnChonCa.Click` | Chọn cả ca và yêu cầu chạy lại xem ảnh hưởng. |
| `txtLyDo.Validating` | Kiểm tra lý do bắt buộc theo luồng đóng. |
| `btnXemAnhHuong.Click` | Hiện số khung và kết quả kiểm tra lịch đang chiếm. |
| `btnXacNhanDong.Click` | Kiểm tra lại quyền, thời điểm và lịch mới phát sinh. Áp dụng nguyên tử cho cả ca nếu còn hợp lệ. |

## Tài khoản và danh mục quản trị

### 34. Danh sách tài khoản

UC22, UC23, UC24 · [Ảnh giao diện](ui-ux-screens/34-danh-sach-tai-khoan.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `txtTim` | `TextBox` | `String` | Rỗng | Tìm tên đăng nhập, tên hiển thị hoặc mã tài khoản. |
| `cboLocVaiTro` | `ComboBox` | `VaiTro?` | Tất cả | Lọc theo vai trò. |
| `cboLocTrangThai` | `ComboBox` | `Boolean?` | Tất cả | Lọc theo trạng thái hoạt động. |
| `dgvTaiKhoan` | `DataGridView` | `List<TaiKhoan>` | Danh sách trong phạm vi quản trị | Hiện tên đăng nhập, tên hiển thị, vai trò và trạng thái. |
| `pnlChiTiet` | `Panel` | `ThongTinQuanLyTaiKhoan?` | Chưa chọn dòng | Hiện dữ liệu quản trị được phép xem. |
| `btnCapTaiKhoan` | `Button` | — | Bật khi có quyền cấp | Mở biểu mẫu cấp tài khoản. |
| `btnSuaTaiKhoan` | `Button` | — | Tắt khi chưa chọn | Mở biểu mẫu cập nhật của dòng chọn. |
| `btnPhanQuyen` | `Button` | — | Tắt khi chưa chọn hoặc thiếu quyền | Mở biểu mẫu phân quyền riêng. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Nạp danh sách và quyền thao tác của quản trị viên. |
| `txtTim.TextChanged / cboLocVaiTro.SelectedIndexChanged / cboLocTrangThai.SelectedIndexChanged` | Lọc danh sách và xóa chi tiết nếu dòng chọn không còn phù hợp. |
| `dgvTaiKhoan.SelectionChanged` | Đọc bản hiện hành của tài khoản và cập nhật các hành động có quyền. |
| `btnCapTaiKhoan.Click / btnSuaTaiKhoan.Click / btnPhanQuyen.Click` | Mở đúng biểu mẫu theo thao tác đã chọn. |

### 35. Cấp tài khoản

UC22 · [Ảnh giao diện](ui-ux-screens/35-cap-tai-khoan.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `txtTenDangNhap` | `TextBox` | `String` | Rỗng | Nhập tên đăng nhập duy nhất. |
| `txtTenHienThi` | `TextBox` | `String` | Rỗng | Nhập tên người dùng. |
| `txtMatKhauKhoiTao` | `TextBox` | `String` | Rỗng, che ký tự | Nhập mật khẩu khởi tạo. |
| `cboVaiTro` | `ComboBox` | `VaiTro?` | Chưa chọn | Chọn vai trò nội bộ. |
| `cboLienKetBacSi` | `ComboBox` | `MaBacSi?` | Ẩn đến khi chọn vai trò Bác sĩ | Chọn hồ sơ phù hợp và chưa liên kết. |
| `txtDienThoai` | `TextBox` | `String?` | Rỗng | Nhập số liên hệ nếu có. |
| `btnXacNhanCap` | `Button` | — | Tắt khi thiếu dữ liệu | Xem lại và cấp tài khoản. |
| `btnBoQua` | `Button` | — | Bật | Đóng biểu mẫu, quay về danh sách. |

| Event | Ý nghĩa |
| --- | --- |
| `cboVaiTro.SelectedIndexChanged` | Hiện trường liên kết khi vai trò là Bác sĩ và tải hồ sơ phù hợp. |
| `Validating trên các trường nhập` | Kiểm tra trường bắt buộc, định dạng và tính đầy đủ của liên kết. |
| `btnXacNhanCap.Click` | Kiểm tra tên trùng, quyền cấp và hồ sơ bác sĩ. Xác nhận rồi kiểm tra lại trước khi ghi, hiển thị vai trò vừa cấp. |
| `btnBoQua.Click` | Quay về danh sách khi chưa lưu. |

### 36. Cập nhật tài khoản

UC23 · [Ảnh giao diện](ui-ux-screens/36-cap-nhat-tai-khoan.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `lblMaTaiKhoan` | `Label` | `MaTaiKhoan` | Mã của dòng đã chọn | Xác định tài khoản đang sửa. |
| `txtTenDangNhap` | `TextBox` | `String` | Tên đang lưu | Nhập tên đăng nhập đề xuất. |
| `txtTenHienThi` | `TextBox` | `String` | Tên đang lưu | Sửa tên hiển thị. |
| `txtEmail` | `TextBox` | `String?` | Email hiện tại hoặc rỗng | Sửa email liên hệ. |
| `txtDienThoai` | `TextBox` | `String?` | Số hiện tại hoặc rỗng | Sửa số liên hệ. |
| `chkDangHoatDong` | `CheckBox` | `Boolean` | Theo trạng thái đang lưu | Thay đổi khả năng sử dụng tài khoản. |
| `btnLuu` | `Button` | — | Bật khi dữ liệu hợp lệ | Kiểm tra và lưu đề xuất. |
| `btnBoQua` | `Button` | — | Bật | Bỏ thay đổi chưa lưu. |
| `lblKetQua` | `Label` | `String` | Ẩn | Báo kết quả hoặc yêu cầu làm mới. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Nạp dữ liệu mới nhất và giữ bản đã xem để đối chiếu. |
| `Validating trên các trường nhập / chkDangHoatDong.CheckedChanged` | Rà dữ liệu đề xuất và điều kiện giữ quản trị viên cuối cùng khi ngừng hoạt động. |
| `btnLuu.Click` | Kiểm tra tên trùng, quyền và trạng thái hiện hành. Nếu có người vừa sửa, giữ nội dung đã nhập để đối chiếu lại. |
| `btnBoQua.Click` | Quay về tài khoản đang lưu. |

### 37. Phân quyền tài khoản

UC24 · [Ảnh giao diện](ui-ux-screens/37-phan-quyen-tai-khoan.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `lblTaiKhoan` | `Label` | `String` | Tên và mã tài khoản đang chọn | Xác định người sẽ được phân quyền. |
| `lblVaiTroHienTai` | `Label` | `VaiTro` | Vai trò đang lưu | Hiện quyền trước khi thay đổi. |
| `cboVaiTroMoi` | `ComboBox` | `VaiTro?` | Chưa chọn vai trò mới | Chọn vai trò đề xuất. |
| `cboLienKetBacSi` | `ComboBox` | `MaBacSi?` | Ẩn đến khi chọn Bác sĩ | Chọn hồ sơ phù hợp nếu cần liên kết. |
| `btnXacNhan` | `Button` | — | Tắt khi chưa đủ điều kiện | Gửi thay đổi quyền. |
| `btnBoQua` | `Button` | — | Bật | Đóng biểu mẫu và giữ quyền hiện hành. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Đọc quyền và hồ sơ liên kết hiện tại. |
| `cboVaiTroMoi.SelectedIndexChanged` | Hiện hoặc ẩn trường hồ sơ bác sĩ theo vai trò đề xuất. |
| `btnXacNhan.Click` | Kiểm tra phiên, quyền phân quyền, hồ sơ liên kết và quản trị viên cuối cùng. Lưu vai trò và dấu vết thay đổi trong cùng giao dịch. |
| `btnBoQua.Click` | Đóng biểu mẫu, giữ quyền hiện tại. |

### 38. Danh mục bác sĩ

UC25, UC26 · [Ảnh giao diện](ui-ux-screens/38-danh-muc-bac-si.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `txtTimBacSi` | `TextBox` | `String` | Rỗng | Tìm bác sĩ theo mã hoặc họ tên. |
| `cboLocKhoa` | `ComboBox` | `MaChuyenKhoa?` | Tất cả | Lọc danh sách theo chuyên khoa. |
| `cboLocTrangThai` | `ComboBox` | `Boolean?` | Tất cả | Lọc trạng thái. |
| `dgvBacSi` | `DataGridView` | `List<BacSi>` | Danh sách có quyền xem | Hiện mã, họ tên, khoa và trạng thái. |
| `pnlChiTiet` | `Panel` | `ThongTinBacSi?` | Chưa chọn dòng | Hiện thông tin bác sĩ được chọn. |
| `btnThem` | `Button` | — | Bật khi có quyền tạo | Mở biểu mẫu thêm bác sĩ. |
| `btnSua` | `Button` | — | Tắt khi chưa chọn | Mở biểu mẫu sửa bác sĩ. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Đọc danh sách bác sĩ và danh mục bác sĩ có thể được quản lý theo quyền. |
| `txtTimBacSi.TextChanged / cboLocKhoa.SelectedIndexChanged / cboLocTrangThai.SelectedIndexChanged` | Lọc và cập nhật dòng đang chọn. |
| `dgvBacSi.SelectionChanged` | Đọc chi tiết hồ sơ hiện tại. |
| `btnThem.Click / btnSua.Click` | Mở biểu mẫu tạo mới hoặc chỉnh sửa. |

### 39. Thêm bác sĩ

UC25 · [Ảnh giao diện](ui-ux-screens/39-them-bac-si.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `txtMaBacSi` | `TextBox` | `String` | Rỗng | Nhập mã nghiệp vụ duy nhất. |
| `txtHoTen` | `TextBox` | `String` | Rỗng | Nhập họ tên bác sĩ. |
| `cboKhoa` | `ComboBox` | `MaChuyenKhoa?` | Chưa chọn | Chọn chuyên khoa còn hoạt động. |
| `txtGioiThieu` | `TextBox` | `String?` | Rỗng | Nhập phần giới thiệu công khai nếu có. |
| `btnXacNhanThem` | `Button` | — | Tắt đến khi đủ dữ liệu | Gửi yêu cầu tạo hồ sơ bác sĩ. |
| `btnBoQua` | `Button` | — | Bật | Quay lại danh mục. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Nạp danh sách chuyên khoa đang hoạt động để chọn. |
| `Validating trên các trường nhập` | Kiểm tra mã, họ tên và khoa bắt buộc. |
| `btnXacNhanThem.Click` | Kiểm tra lại mã chưa dùng và khoa còn hoạt động. Tạo hồ sơ, ghi dấu vết và đưa dòng mới vào danh mục. |
| `btnBoQua.Click` | Đóng biểu mẫu trống hoặc đang nhập. |

### 40. Cập nhật bác sĩ

UC26 · [Ảnh giao diện](ui-ux-screens/40-cap-nhat-bac-si.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `lblMaBacSi` | `Label` | `MaBacSi` | Mã hồ sơ đã chọn | Xác định đúng bác sĩ cần cập nhật. |
| `txtHoTen` | `TextBox` | `String` | Họ tên đang lưu | Sửa thông tin hiển thị. |
| `cboKhoa` | `ComboBox` | `MaChuyenKhoa` | Khoa hiện hành | Đề xuất chuyển chuyên khoa. |
| `txtGioiThieu` | `TextBox` | `String?` | Giới thiệu hiện tại hoặc rỗng | Sửa nội dung công khai. |
| `chkDangHoatDong` | `CheckBox` | `Boolean` | Trạng thái đang lưu | Đề xuất ngừng hoặc cho phép hoạt động. |
| `dgvAnhHuong` | `DataGridView` | `List<AnhHuongLichHen>` | Chưa kiểm tra | Hiện ca, quy tắc và lịch hẹn chịu tác động. |
| `btnXemAnhHuong` | `Button` | — | Bật khi có đề xuất cần kiểm tra | Xem ảnh hưởng trước khi lưu. |
| `btnLuu` | `Button` | — | Tắt nếu phương án bị chặn | Lưu phần thay đổi đã xác nhận. |
| `btnBoQua` | `Button` | — | Bật | Đóng và giữ hồ sơ hiện hành. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Nạp hồ sơ mới nhất và ghi nhận bản đã xem. |
| `cboKhoa.SelectedIndexChanged / chkDangHoatDong.CheckedChanged` | Đánh dấu cần xem lại tác động. |
| `btnXemAnhHuong.Click` | Trình bày ca và lịch bị ảnh hưởng, yêu cầu xử lý lịch cản trở hoặc chọn phương án khác. |
| `btnLuu.Click` | Kiểm tra lại hiệu lực khoa, hồ sơ và lịch. Nếu dữ liệu vừa thay đổi, giữ phần nhập và thông báo làm mới. |
| `btnBoQua.Click` | Đóng biểu mẫu, giữ dữ liệu đã lưu. |

### 41. Danh mục chuyên khoa

UC27, UC28 · [Ảnh giao diện](ui-ux-screens/41-danh-muc-chuyen-khoa.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `txtTimKhoa` | `TextBox` | `String` | Rỗng | Tìm theo tên hoặc mã chuyên khoa. |
| `cboLocTrangThai` | `ComboBox` | `Boolean?` | Tất cả | Lọc theo trạng thái hoạt động. |
| `dgvChuyenKhoa` | `DataGridView` | `List<ChuyenKhoa>` | Danh sách trong phạm vi quản trị | Hiện mã, tên, số bác sĩ và trạng thái. |
| `pnlChiTiet` | `Panel` | `ThongTinChuyenKhoa?` | Chưa chọn hoặc khoa đang xem | Hiện chi tiết chuyên khoa. |
| `btnThem` | `Button` | — | Bật khi có quyền | Mở biểu mẫu tạo chuyên khoa. |
| `btnSua` | `Button` | — | Tắt khi chưa chọn dòng | Mở biểu mẫu cập nhật. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Tải danh mục và trạng thái của từng khoa. |
| `txtTimKhoa.TextChanged / cboLocTrangThai.SelectedIndexChanged` | Lọc dữ liệu, hiển thị trạng thái rỗng nếu cần. |
| `dgvChuyenKhoa.SelectionChanged` | Mở chi tiết khoa đang chọn. |
| `btnThem.Click / btnSua.Click` | Mở biểu mẫu thêm mới hoặc sửa. |

### 42. Thêm chuyên khoa

UC27 · [Ảnh giao diện](ui-ux-screens/42-them-chuyen-khoa.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `txtMaKhoa` | `TextBox` | `String` | Rỗng | Nhập mã duy nhất của chuyên khoa. |
| `txtTenKhoa` | `TextBox` | `String` | Rỗng | Nhập tên hiển thị. |
| `txtMoTa` | `TextBox` | `String?` | Rỗng | Nhập mô tả công khai nếu có. |
| `btnXacNhanThem` | `Button` | — | Tắt khi dữ liệu chưa đủ | Gửi yêu cầu tạo chuyên khoa. |
| `btnBoQua` | `Button` | — | Bật | Quay về danh sách. |
| `lblKetQua` | `Label` | `String` | Ẩn | Hiện mã trùng, lỗi hoặc kết quả tạo. |

| Event | Ý nghĩa |
| --- | --- |
| `Validating trên các trường nhập` | Kiểm tra mã và tên chuyên khoa bắt buộc. |
| `btnXacNhanThem.Click` | Kiểm tra mã chưa dùng trước khi lưu. Thành công hiển thị khoa mới và cập nhật danh mục. |
| `btnBoQua.Click` | Đóng biểu mẫu khi chưa lưu. |

### 43. Cập nhật chuyên khoa

UC28 · [Ảnh giao diện](ui-ux-screens/43-cap-nhat-chuyen-khoa.png)

| Item | Control | Data type | Default value | Ý nghĩa |
| --- | --- | --- | --- | --- |
| `lblMaKhoa` | `Label` | `MaChuyenKhoa` | Mã khoa đang chọn | Xác định khoa đang sửa. |
| `txtTenKhoa` | `TextBox` | `String` | Tên hiện tại | Cập nhật tên hiển thị. |
| `txtMoTa` | `TextBox` | `String?` | Mô tả đang lưu hoặc rỗng | Cập nhật thông tin công khai. |
| `chkDangHoatDong` | `CheckBox` | `Boolean` | Trạng thái hiện hành | Đề xuất trạng thái mới. |
| `dgvAnhHuong` | `DataGridView` | `List<AnhHuongLichHen>` | Chưa kiểm tra | Hiện bác sĩ, ca và lịch hẹn bị ảnh hưởng. |
| `btnXemAnhHuong` | `Button` | — | Bật khi có thay đổi cần kiểm tra | Đọc các tác động trước khi lưu. |
| `btnLuu` | `Button` | — | Tắt khi có xung đột | Áp dụng cập nhật sau khi xác nhận. |
| `btnBoQua` | `Button` | — | Bật | Đóng và giữ dữ liệu đã lưu. |

| Event | Ý nghĩa |
| --- | --- |
| `Form.Shown` | Đọc khoa hiện tại và thông tin cần đối chiếu khi lưu. |
| `chkDangHoatDong.CheckedChanged` | Thay đổi đề xuất và yêu cầu kiểm tra lại tác động. |
| `btnXemAnhHuong.Click` | Đọc ca và lịch liên quan, nêu mã lịch, giờ và điều kiện cản thao tác. |
| `btnLuu.Click` | Kiểm tra lại quyền, dữ liệu vừa sửa và lịch bị ảnh hưởng. Giữ dữ liệu đã lưu khi phương án bị từ chối. |
| `btnBoQua.Click` | Đóng biểu mẫu, giữ chuyên khoa hiện tại. |
