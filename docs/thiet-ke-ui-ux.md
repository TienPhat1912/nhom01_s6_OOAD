# Thiết kế giao diện và trải nghiệm người dùng An Tâm

An Tâm là ứng dụng đặt lịch khám có bốn vai trò. Bệnh nhân cần chọn được người khám, bác sĩ và giờ. Nhân viên cần đối chiếu đúng hồ sơ trước khi đặt hộ hoặc tiếp nhận. Bác sĩ cần xem lịch của mình. Quản trị viên cần thấy tác động trước khi sửa lịch hoặc danh mục. Thiết kế bao phủ UC01–UC28 và đặc tả control, event, kết quả và trạng thái lỗi của từng màn hình. [Đề chấm cuối kỳ](../rules/references/261_BaoCaoCuoiKi.docx) · [Đối chiếu biểu đồ tuần tự](chuong-4-doi-chieu-thiet-ke-moi.md) · [Thiết kế lớp](chuong-5-thiet-ke-moi.md) · [Quy tắc nghiệp vụ](../rules/BUSINESS_RULES.md)

[Mở prototype tương tác](ui-ux-prototype/index.html) hoặc [xem bộ ảnh giao diện theo use case](ui-ux-screens/index.md). Bộ chọn vai trò của prototype giúp xem nhanh bốn không gian làm việc bằng dữ liệu minh họa. Trên ứng dụng, quyền và menu lấy từ phiên đã đăng nhập. [Mẫu màn hình bổ sung](ui-ux-prototype/report-screens.html) thể hiện các biểu mẫu đăng nhập, quản trị tài khoản, danh mục và phương án lịch làm việc.

## 1. Điều hướng và bố cục

Danh sách từng item, kiểu dữ liệu, giá trị mặc định và event của 43 màn hình được trình bày trong [mô tả giao diện](mo-ta-giao-dien.md).

| Vai trò | Màn hình sau đăng nhập | Điều hướng dành cho vai trò |
| --- | --- | --- |
| Bệnh nhân | Lịch sắp tới, có nút **Đặt lịch khám** | Đặt lịch khám · Lịch hẹn của tôi · Thông báo · Hồ sơ cá nhân |
| Nhân viên | **Tiếp nhận hôm nay** | Tiếp nhận hôm nay · Đặt lịch hộ · Tra cứu lịch hẹn · Hồ sơ cá nhân |
| Bác sĩ | **Lịch làm việc** của chính mình | Lịch làm việc · Lịch khám của tôi · Hồ sơ cá nhân |
| Quản trị viên | **Lịch làm việc** theo bác sĩ | Lịch làm việc · Tài khoản · Bác sĩ · Chuyên khoa · Hồ sơ cá nhân |

Ở cửa sổ máy tính, thanh điều hướng nằm bên trái. Tiêu đề và bộ lọc ở đầu phần nội dung. Màn hình gồm vùng làm việc và vùng tóm tắt hoặc chi tiết ở bên phải. Ví dụ, khi đặt lịch, người dùng chọn giờ bên trái và nhìn thấy người khám, bác sĩ, ngày, giờ bên phải. Khi cửa sổ hẹp, tóm tắt xuống dưới nội dung, nút xác nhận vẫn đi kèm thông tin cần kiểm tra. Khi độ rộng đủ cho một bảng, mỗi dòng có hành động phụ thuộc trạng thái và quyền của chính dòng đó.

Nền xanh xám nhạt `#F4F7F5` dùng cho không gian làm việc, nền trắng cho nội dung, xanh lục đậm `#0C6054` cho hành động chính. Trạng thái có nhãn chữ. Màu hổ phách báo cần kiểm tra, đỏ báo lỗi hoặc hành động hủy, xanh lam dùng cho lịch đã tiếp nhận. Dùng Segoe UI với tiêu đề rõ, cỡ thân bài khoảng 15–16 px ở tỷ lệ mặc định và vùng bấm chính cao khoảng 44 px. Giờ hiển thị theo định dạng 24 giờ, ngày kèm thứ và ngày/tháng. Các số liệu thay đổi theo giờ Việt Nam.

Thứ tự bàn phím đi từ bộ lọc tới kết quả rồi đến hành động. `Esc` đóng hộp thoại và trả focus về nơi mở. `Enter` có thể tìm hoặc gửi biểu mẫu khi dữ liệu hợp lệ. Hành động hủy, phân quyền, ngừng hoạt động và áp dụng lịch có bước xác nhận rõ đối tượng. Khi thao tác đang ghi, nút xác nhận chuyển sang trạng thái đang xử lý để tránh gửi hai lần. Lỗi hiện tại trường bị sai hoặc cạnh vùng kết quả. Khi giờ vừa bị chiếm, giữ bác sĩ và ngày để người dùng chọn lại nhanh.

## 2. Xác thực và hồ sơ cá nhân

### 2.1. Đăng nhập và đăng ký

**Bố cục.** Khối đăng nhập đặt giữa cửa sổ, chiều rộng khoảng 430 px. Tên đăng nhập ở trên mật khẩu. Nút **Đăng nhập** là hành động chính. Liên kết **Đăng ký tài khoản bệnh nhân** mở một biểu mẫu hai phần gồm thông tin đăng nhập và hồ sơ. Khi tài khoản bị ngừng hoạt động, thông báo hướng dẫn liên hệ nhân viên phụ trách.

| Giao diện và UC | Control | Event và kết quả |
| --- | --- | --- |
| `ManHinhDangNhap` · UC02 | `txtTenDangNhap`, `txtMatKhau`, `chkHienMatKhau`, `btnDangNhap`, `lnkDangKy`, `lblLoi` | `CheckedChanged` đổi cách hiển thị mật khẩu. `Click` hoặc `Enter` kiểm tra dữ liệu rồi đăng nhập. Thành công mở đúng không gian theo vai trò. Sai thông tin, tài khoản ngừng hoạt động hoặc lỗi kết nối hiện phản hồi phù hợp và đặt focus vào trường cần sửa. `lnkDangKy.Click` mở biểu mẫu đăng ký. |
| `ManHinhDangKy` · UC01 | `txtTenDangNhap`, `txtMatKhau`, `txtNhapLai`, `txtHoTen`, `dtpNgaySinh` tùy chọn, `txtEmail`, `txtDienThoai`, `btnDangKy`, `btnQuayLai` | `Validating` kiểm tra trường bắt buộc và mật khẩu nhập lại. `btnDangKy.Click` gửi một lần đăng ký. Nếu tên trùng hoặc dữ liệu sai, báo đúng trường và giữ thông tin còn lại. Thành công báo có thể đăng nhập. `btnQuayLai.Click` quay về đăng nhập. |

### 2.2. Hồ sơ và đổi mật khẩu

**Bố cục.** Hồ sơ mở ở chế độ đọc với vai trò và tên đăng nhập trên đầu. Người dùng mở chế độ sửa thông tin liên hệ hoặc mở hộp thoại đổi mật khẩu. Khi đổi mật khẩu, con trỏ bắt đầu ở ô mật khẩu hiện tại.

| Giao diện và UC | Control | Event và kết quả |
| --- | --- | --- |
| `ManHinhHoSoCaNhan` · UC03 | `lblTaiKhoan`, `lblVaiTro`, `txtTenHienThi`, `txtEmail`, `txtDienThoai`, `btnSua`, `btnLuu`, `btnBoQua`, `btnDoiMatKhau` | `Shown` đọc thông tin của tài khoản đang đăng nhập. `btnSua.Click` mở trường được sửa. `Validating` đánh dấu trường thiếu hoặc sai. `btnLuu.Click` lưu và hiện hồ sơ mới nhất. `btnBoQua.Click` phục hồi dữ liệu đã đọc. `btnDoiMatKhau.Click` mở hộp thoại. |
| `ManHinhDoiMatKhau` · UC04 | `txtMatKhauHienTai`, `txtMatKhauMoi`, `txtNhapLai`, `chkHienMatKhau`, `btnCapNhat`, `btnQuayLai` | `CheckedChanged` đổi hiển thị. `Validating` đối chiếu hai ô mật khẩu mới. `btnCapNhat.Click` xác minh mật khẩu hiện tại và kiểm tra quy định mật khẩu mới. Báo lỗi tại trường tương ứng, xóa dữ liệu mật khẩu khi đóng. `btnQuayLai.Click` đóng hộp thoại. |

## 3. Chọn bác sĩ và đặt lịch

### 3.1. Màn hình chọn lịch

**Bố cục.** Phần đầu hiển thị **Chọn lịch → Xác nhận → Hoàn tất**. Bên trái gồm tìm chuyên khoa, bộ chọn bác sĩ, ngày và hai nhóm giờ sáng/chiều. Bên phải hiển thị lịch đang chọn. Chọn khoa làm mới bác sĩ, chọn bác sĩ làm mới giờ, và đổi ngày yêu cầu chọn lại giờ. Bệnh nhân tự đặt nhìn thấy hồ sơ của mình. Nhân viên đặt hộ phải chọn hồ sơ từ kết quả có tên, mã hồ sơ và ngày sinh hoặc số điện thoại. Với người trùng tên, chọn đúng một hồ sơ rồi mới tiếp tục.

| Vùng và UC | Control | Event và kết quả |
| --- | --- | --- |
| Chuyên khoa · UC05 | `txtTimChuyenKhoa`, `lstChuyenKhoa` | `TextChanged` lọc tên hoặc mã. `SelectionChanged` kiểm tra lại khoa còn hoạt động rồi nạp danh sách bác sĩ. Trả danh sách rỗng và cách bỏ lọc khi không có kết quả. |
| Bác sĩ · UC06–UC07 | `txtTimBacSi`, `lstBacSi`, `btnThongTinBacSi`, `pnlThongTinBacSi` | `TextChanged` lọc trong khoa đang chọn. `SelectionChanged` đối chiếu lại trạng thái bác sĩ và khoa. `btnThongTinBacSi.Click` mở tên, chuyên khoa và giới thiệu nếu có. Nếu bác sĩ vừa ngừng hoạt động, giữ lựa chọn khoa và mời chọn bác sĩ khác. |
| Ngày và khung giờ · UC08 | `calNgayKham`, `grpSang`, `grpChieu`, các `btnKhungGio` | `ValueChanged` tải khung theo ngày và bác sĩ. Từng `Click` cập nhật phần tóm tắt và trạng thái giờ đã chọn. Ca không có giờ trống hiển thị lý do hoặc cho chọn ngày khác. Khung hết chỗ, đã đóng hoặc đã qua giờ ở trạng thái không chọn được. |
| Hồ sơ và xem lại · UC13 | `txtTimBenhNhan`, `dgvBenhNhan`, `lblBenhNhanDaChon`, `pnlTomTat`, `btnXemLai` | `TextChanged` tìm hồ sơ theo tên, mã hoặc số điện thoại. `SelectionChanged` cập nhật tên và mã hồ sơ trong tóm tắt. `btnXemLai.Click` yêu cầu đủ người khám, bác sĩ và khung hợp lệ rồi mở bước xác nhận. |
| Xác nhận · UC13–UC14 | `pnlThongTinXacNhan`, `btnChonLai`, `btnXacNhan`, `lblKetQua`, `btnXemLich` | `btnChonLai.Click` quay về và giữ bộ lọc. `btnXacNhan.Click` kiểm tra lại điều kiện UC14 khi ghi. Nếu vừa bị chiếm hoặc bệnh nhân có lịch giao giờ, đưa người dùng về danh sách giờ, giữ người khám, bác sĩ và ngày. Thành công hiển thị mã lịch và nút mở chi tiết. |

UC14 dùng chung cho đặt và đổi. Màn hình nhận được lý do tương ứng khi bác sĩ/khoa ngừng hoạt động, khung không còn mở, khung bị chiếm hoặc người khám có lịch giao giờ. Khi đổi, hệ thống loại trừ chính lịch đang sửa khỏi kiểm tra giao nhau.

## 4. Lịch hẹn, tiếp nhận và thông báo

### 4.1. Danh sách, chi tiết, đổi và hủy lịch

**Bố cục.** Danh sách thường hiển thị giờ, ngày, bác sĩ, mã lịch và trạng thái. Nhân viên thấy thêm người khám và dùng ô tìm ở đầu. Khi chọn dòng, chi tiết mở bên phải. Màn hình đổi giờ dùng lại bộ chọn của mục 3, hiển thị thêm giờ hiện tại và giờ mới cạnh nhau trước xác nhận. Hộp thoại hủy ghi tên bệnh nhân, mã lịch và giờ sẽ hủy.

| Giao diện và UC | Control | Event và kết quả |
| --- | --- | --- |
| `ManHinhLichHen` · UC15 | `tabSapToiLichSu`, `dtpTuNgay`, `dtpDenNgay`, `cboTrangThai`, `dgvLichHen`, `pnlChiTiet`, `btnLamMoi` | `Shown` mở danh sách theo phạm vi. `SelectedIndexChanged` hoặc `ValueChanged` áp dụng bộ lọc, `SelectionChanged` đọc chi tiết hiện hành. `btnLamMoi.Click` cập nhật trạng thái và thao tác. Bác sĩ chỉ có quyền xem lịch của mình. |
| `ManHinhTraCuuLichHen` · UC16 | `txtTuKhoa`, `btnTim`, `dgvKetQua`, `pnlChiTiet` | `Click` hoặc `Enter` tra theo mã, tên hoặc số điện thoại. Khi nhiều kết quả, `SelectionChanged` chọn đúng lịch dựa trên người khám, bác sĩ và giờ. Khi chi tiết ngoài phạm vi, hiển thị từ chối và giữ danh sách cho phép. |
| Đổi lịch · UC17 | `btnDoiLich`, vùng chọn ngày/giờ, `txtLyDoHoTro`, `btnXacNhanDoi`, `btnQuayLai` | `btnDoiLich.Click` đọc lại quyền và hạn, mở bộ chọn. `txtLyDoHoTro.Validating` bắt buộc với nhân viên. `btnXacNhanDoi.Click` kiểm tra lại, giữ mã lịch và cập nhật giờ nếu thành công. Trả thông báo giữ nguyên khi chọn giờ cũ. Khi khung mới bị chiếm, giữ lựa chọn liên quan để chọn lại. |
| Hủy lịch · UC18 | `btnHuyLich`, `lblLichSeHuy`, `txtLyDoHoTro`, `btnXacNhanHuy`, `btnGiuLich` | `btnHuyLich.Click` mở hộp thoại và kiểm tra hạn hủy. `btnXacNhanHuy.Click` kiểm tra lại quyền, hạn và lý do với nhân viên. `btnGiuLich.Click` đóng hộp thoại. Hủy thành công hoặc hủy từ trước hiển thị trạng thái hiện hành. |

Chỉ cung cấp thao tác đổi hoặc hủy với lịch còn Đã xác nhận và đủ điều kiện. Khi lịch gần giờ khám, hiện mốc hạn và lý do thao tác bị khóa. Nhân viên có thể hỗ trợ trước giờ bắt đầu với lý do, còn bệnh nhân cần đủ hai giờ theo BR06.

### 4.2. Tiếp nhận hôm nay

**Bố cục.** Liệt kê theo giờ tăng dần, với các bộ lọc **Tất cả**, **Chờ tiếp nhận** và **Đã quá giờ**. Bảng chi tiết hiển thị người khám, ngày sinh, mã lịch, bác sĩ và khung cho nhân viên đối chiếu. Có đúng một hành động chính theo điều kiện của lịch.

| Giao diện và UC | Control | Event và kết quả |
| --- | --- | --- |
| `ManHinhTiepNhan` · UC19 | `txtTim`, `tabTrangThai`, `dgvLichTiepNhan`, `chkDaDoiChieu`, `btnTiepNhan`, `btnLamMoi` | `TextChanged` hoặc `Enter` tìm trong lịch phù hợp. `SelectionChanged` tải chi tiết và bỏ dấu xác nhận của lịch trước. `CheckedChanged` cho phép xác nhận đúng hồ sơ. `btnTiepNhan.Click` kiểm tra đúng ngày, chưa hết giờ và còn Đã xác nhận. Lặp lại hiển thị Đã tiếp nhận và giữ một lần ghi. `btnLamMoi.Click` đọc lại danh sách. |
| Ghi nhận không đến · UC20 | `tabDaQuaGio`, `lblGioKetThuc`, `chkDaDoiChieu`, `btnGhiKhongDen`, `dlgXacNhan` | `SelectedIndexChanged` lọc lịch quá giờ. `btnGhiKhongDen.Click` mở xác nhận. Nút xác nhận kiểm tra lại giờ kết thúc và trạng thái. Nếu vừa có người tiếp nhận, hiển thị dữ liệu mới nhất và giữ Đã tiếp nhận. |

### 4.3. Hộp thư thông báo

**Bố cục.** Danh sách bên trái xếp thông báo mới trước. Chi tiết bên phải hiển thị loại, nội dung, thời điểm và nút **Xem lịch liên quan**.

| Giao diện và UC | Control | Event và kết quả |
| --- | --- | --- |
| `ManHinhThongBao` · UC21 | `dtpTuNgay`, `dtpDenNgay`, `btnLoc`, `lstThongBao`, `txtNoiDung`, `btnXemLichLienQuan` | `Shown` đọc hộp thư của tài khoản. `btnLoc.Click` cập nhật khoảng thời gian. `SelectionChanged` kiểm tra chủ sở hữu rồi mở nội dung gốc. `btnXemLichLienQuan.Click` mở lịch theo quyền và hiện trạng thái mới nhất. Hộp thư trống hiển thị **Chưa có thông báo**. |

## 5. Lịch làm việc và danh mục quản trị

### 5.1. Xem, tạo, điều chỉnh và đóng lịch

**Bố cục.** Điều hướng theo bác sĩ và ngày ở đầu, bác sĩ đăng nhập chỉ thấy lịch của mình. Ca sáng và chiều có danh sách khung, mỗi khung có giờ và trạng thái. Quản trị viên chuyển sang **Tạo lịch**, **Điều chỉnh** hoặc **Đóng giờ**. Bên phải là phương án với đối tượng, ngày, phạm vi, lý do, số ca/khung bị tác động và danh sách lịch cản trở nếu có. Dùng bảng xem trước để so giờ cũ và giờ mới. Nút **Xác nhận áp dụng** chỉ có khi phương án qua kiểm tra.

| Vùng và UC | Control | Event và kết quả |
| --- | --- | --- |
| `ManHinhLichLamViec` · UC09 | `cboBacSi`, `dtpTuNgay`, `dtpDenNgay`, `lstCa`, `grpKhungGio`, `btnLamMoi` | `SelectedIndexChanged` và `ValueChanged` đọc lại theo phạm vi. `SelectionChanged` hiển thị quy tắc nguồn và các khung của ca. Khi chưa thiết lập ca, hiển thị trạng thái và điều hướng chọn ngày khác. |
| Tạo lịch · UC10 | `radDinhKy`, `radBoSung`, `dtpTuNgay`, `dtpDenNgay`, `chkThuTrongTuan`, `chkCaSang`, `chkCaChieu`, `dtpNgayBoSung`, `btnXemTruoc`, `btnXacNhanTao` | `CheckedChanged` bật đúng trường theo loại lịch. `btnXemTruoc.Click` hiển thị ca/khung dự kiến và chỉ rõ ngày/ca bị trùng hoặc đã qua. `btnXacNhanTao.Click` đọc lại tình trạng bác sĩ, khoa, ca và các lịch hẹn trước khi ghi. Gửi lại cùng yêu cầu đã thành công trả kết quả cũ. |
| Điều chỉnh lịch · UC11 | `cboKieuDieuChinh`, `lstQuyTacCa`, `dtpNgayHieuLuc`, `dtpDenNgayMoi`, `grpGioMoi`, `txtLyDo`, `dgvPhuongAn`, `btnXemAnhHuong`, `btnApDung`, `btnBoQua` | `SelectedIndexChanged` hiển thị đúng trường cho sửa định kỳ, sửa một ngày, gia hạn hoặc mở lại. `btnXemAnhHuong.Click` lập phương án, trình bày ca giữ nguyên và lịch bị ảnh hưởng. `btnApDung.Click` kiểm tra lại toàn bộ. `btnBoQua.Click` quay về lịch hiện tại. |
| Đóng khung · UC12 | `radCa`, `radKhung`, `lstCa`, `lstKhung`, `txtLyDo`, `dgvLichBiAnhHuong`, `btnXemAnhHuong`, `btnXacNhanDong` | `CheckedChanged` chọn đóng cả ca hoặc một khung. Đổi phạm vi yêu cầu xem lại tác động. `btnXemAnhHuong.Click` hiện các lịch đang chiếm và nguyên nhân chặn. `btnXacNhanDong.Click` đọc lại thời điểm, trạng thái và lịch phát sinh trước khi đóng toàn bộ phạm vi. |

Nếu vướng lịch Đã xác nhận, phương án nêu mã và giờ để nhân viên xử lý đổi hoặc hủy theo quyền. Nếu vướng lịch Đã tiếp nhận hoặc khung đã được tham chiếu và đề xuất sửa giờ/xóa, hiển thị lý do cụ thể và yêu cầu chọn phạm vi khác. Thông tin lịch bị ảnh hưởng trên màn hình quản trị giới hạn ở dữ liệu cần để điều phối.

### 5.2. Tài khoản và phân quyền

**Bố cục.** Trên cùng là tìm kiếm và lọc theo vai trò, trạng thái. Bảng tài khoản chứa tên đăng nhập, tên hiển thị, vai trò và trạng thái. Nút **Cấp tài khoản** mở biểu mẫu riêng. Chỉnh thông tin và phân quyền mở hai hộp thoại độc lập. Hộp thoại quyền thể hiện vai trò hiện tại và vai trò mới cạnh nhau. Trường chọn bác sĩ chỉ xuất hiện ở vai trò bác sĩ.

| Giao diện và UC | Control | Event và kết quả |
| --- | --- | --- |
| `ManHinhTaiKhoan` · UC22 | `txtTim`, `cboLocVaiTro`, `cboLocTrangThai`, `dgvTaiKhoan`, `btnCapTaiKhoan`, `txtTenDangNhap`, `txtMatKhauKhoiTao`, `cboVaiTro`, `cboLienKetBacSi`, `btnXemLai`, `btnXacNhanCap` | `TextChanged` và `SelectedIndexChanged` lọc danh sách. `cboVaiTro.SelectedIndexChanged` cấu hình trường liên kết. `btnXemLai.Click` kiểm tra thông tin bắt buộc, trùng tên và bác sĩ đã liên kết. `btnXacNhanCap.Click` kiểm tra lại trước ghi. Hiển thị kết quả cùng vai trò đã cấp. |
| Cập nhật tài khoản · UC23 | `btnSuaTaiKhoan`, trường tên đăng nhập và liên hệ, `chkDangHoatDong`, `btnXemLai`, `btnLuu`, `btnLamMoi`, `btnBoQua` | `btnSuaTaiKhoan.Click` đọc bản hiện hành của dòng chọn. `Validating` báo trường trống hoặc không hợp lệ. `btnXemLai.Click` kiểm tra trùng tên, phạm vi và quản trị viên cuối cùng. `btnLuu.Click` kiểm tra bản đã xem. Khi có thay đổi đồng thời, báo tải lại, giữ phần nhập để đối chiếu. `btnBoQua.Click` đóng biểu mẫu. |
| Phân quyền · UC24 | `btnPhanQuyen`, `lblVaiTroHienTai`, `cboVaiTroMoi`, `cboLienKetBacSi`, `btnXemLai`, `btnXacNhan`, `btnBoQua` | `btnPhanQuyen.Click` đọc quyền hiện hành. `cboVaiTroMoi.SelectedIndexChanged` cập nhật yêu cầu liên kết. `btnXemLai.Click` kiểm tra quyền, hồ sơ và quản trị viên cuối cùng. `btnXacNhan.Click` kiểm tra lại phiên và dữ liệu chốt trước khi áp dụng. `btnBoQua.Click` giữ quyền hiện tại. |

### 5.3. Danh mục bác sĩ và chuyên khoa

**Bố cục.** Mỗi danh mục có bộ lọc, bảng và nút **Thêm**. Dòng được chọn mở thông tin chi tiết bên phải. Khi chọn sửa, biểu mẫu hiển thị trạng thái đang lưu. Với đổi khoa hoặc ngừng hoạt động, thêm vùng **Ảnh hưởng đến lịch** gồm ngày, ca, số lịch và mã lịch cần theo dõi. Phần nhập và phần tác động xuất hiện cùng lúc trước khi xác nhận.

| Giao diện và UC | Control | Event và kết quả |
| --- | --- | --- |
| `ManHinhBacSi` · UC25 | `txtTimBacSi`, `cboLocKhoa`, `cboLocTrangThai`, `dgvBacSi`, `btnThem`, `txtMaBacSi`, `txtHoTen`, `cboKhoa`, `txtGioiThieu`, `btnXemLai`, `btnXacNhanThem` | `TextChanged` và `SelectedIndexChanged` lọc. `btnThem.Click` mở biểu mẫu trống. `Validating` kiểm tra mã và họ tên. `btnXemLai.Click` kiểm tra mã duy nhất, khoa hoạt động. `btnXacNhanThem.Click` lưu sau khi kiểm tra lại và chọn hồ sơ vừa tạo. |
| Cập nhật bác sĩ · UC26 | `btnSua`, `txtHoTen`, `cboKhoa`, `txtGioiThieu`, `chkDangHoatDong`, `dgvAnhHuong`, `btnXemAnhHuong`, `btnLuu`, `btnBoQua` | `btnSua.Click` mở hồ sơ đã chọn. Đổi khoa hoặc trạng thái làm phương án cũ hết hiệu lực. `btnXemAnhHuong.Click` đọc quy tắc, ca và lịch bị tác động. `btnLuu.Click` kiểm tra lại dữ liệu và phạm vi. Khi có xung đột, hiển thị lịch cần xử lý và giữ thông tin đã nhập. |
| `ManHinhChuyenKhoa` · UC27 | `txtTimKhoa`, `cboTrangThai`, `dgvChuyenKhoa`, `btnThem`, `txtMaKhoa`, `txtTenKhoa`, `txtMoTa`, `btnXemLai`, `btnXacNhanThem` | `TextChanged` và `SelectedIndexChanged` lọc bảng. `btnThem.Click` mở biểu mẫu. `btnXemLai.Click` kiểm tra dữ liệu, mã trùng. `btnXacNhanThem.Click` kiểm tra lại, lưu và chọn khoa vừa tạo. |
| Cập nhật chuyên khoa · UC28 | `btnSua`, `txtTenKhoa`, `txtMoTa`, `chkDangHoatDong`, `dgvBacSiVaLichBiAnhHuong`, `btnXemAnhHuong`, `btnLuu`, `btnBoQua` | `btnSua.Click` đọc khoa đã chọn. `CheckedChanged` yêu cầu lập lại phương án khi đổi trạng thái. `btnXemAnhHuong.Click` hiện bác sĩ, ca và lịch liên quan. `btnLuu.Click` kiểm tra lại dữ liệu. Khi có lịch cản trở hoặc dữ liệu mới thay đổi, trả lý do và hướng làm mới. `btnBoQua.Click` đóng biểu mẫu. |

## 6. Kịch bản kiểm tra trải nghiệm

| Vai trò và tình huống | Kết quả quan sát được |
| --- | --- |
| Bệnh nhân đặt lịch lần đầu | Chọn được bác sĩ, ngày, giờ. Màn hình xác nhận nhắc lại đủ thông tin. Sau khi ghi, mở được chi tiết từ mã lịch. |
| Hai người cùng chọn một khung | Người tới sau thấy lý do và chọn được giờ khác ngay trong cùng ngày, với người khám và bác sĩ vẫn giữ nguyên. |
| Nhân viên chọn giữa hai người trùng tên | Ngày sinh và mã hồ sơ hiển thị cạnh tên. Sau khi chọn, tên và mã vẫn hiện ở màn hình xác nhận đặt hộ. |
| Nhân viên tiếp nhận và ghi không đến | Chọn hồ sơ, đối chiếu rồi xác nhận. Việc vượt giờ kết thúc đổi đúng hành động sang ghi Không đến. |
| Bác sĩ xem lịch | Chỉ thấy ngày, ca và lịch khám thuộc phạm vi của mình. |
| Quản trị viên đóng khung có lịch | Bản xem trước hiện lịch cản trở, lý do và trạng thái. Xác nhận chỉ xuất hiện khi phương án qua kiểm tra. |
| Quản trị viên sửa dữ liệu vừa thay đổi | Giao diện báo rõ cần làm mới và cho đối chiếu phần nhập, tránh ghi đè kết quả của người khác. |
| Thao tác bằng bàn phím | Có thể chọn điều hướng, nhập bộ lọc, chọn giờ, xem lại và xác nhận bằng bàn phím. Focus nhìn thấy và quay về đúng ngữ cảnh sau khi đóng xác nhận. |

Trong buổi demo đồ án, hai luồng có thể trình diễn liền mạch là **đặt lịch khám** và **quản lý lịch làm việc**. Luồng quản lý cần chạy nhánh tạo, điều chỉnh hoặc đóng/mở theo thao tác giảng viên chọn. Prototype dùng để duyệt bố cục và tương tác. Điểm demo chương trình dựa trên hành vi của ứng dụng kết nối dữ liệu khi triển khai. [Đề chấm cuối kỳ](../rules/references/261_BaoCaoCuoiKi.docx)
