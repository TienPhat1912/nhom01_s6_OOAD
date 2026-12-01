# Đối chiếu chi tiết Chương 5

Nguồn thiết kế: `chuong5.docx`. Các chữ ký C# bên dưới được đọc bằng Roslyn từ mã nguồn. [Tra bước theo use case](design-flows.md).


## 5.3.1. Lớp VaiTro

Lưu bốn vai trò sử dụng hệ thống và cung cấp mã vai trò để đối chiếu khi phân quyền.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| maVaiTro: String | string maVaiTro | Mã định danh duy nhất của vai trò (bệnh nhân, bác sĩ, nhân viên hoặc quản trị viên). |
| tenVaiTro: String | string tenVaiTro | Tên vai trò hiển thị trong hệ thống. |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `khopMa(ma: String): Boolean` | `bool khopMa(string ma)` · [VaiTro.cs L8](../src/ClinicBooking.Domain/VaiTro.cs#L8) | Kiểm tra mã được truyền vào có trùng mã của vai trò hiện tại hay không. |

## 5.3.2. Lớp TaiKhoan

Lưu thông tin đăng nhập, liên hệ, vai trò hiện hành và tình trạng sử dụng của người dùng.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| maTaiKhoan: Integer | int maTaiKhoan | Mã định danh duy nhất của tài khoản. |
| maVaiTro: String | string maVaiTro | Mã vai trò hiện hành. Liên kết đến lớp VaiTro. |
| tenDangNhap: String | string tenDangNhap | Tên đăng nhập duy nhất sau khi chuẩn hóa. |
| matKhauBam: String | string matKhauBam | Giá trị băm dùng để xác thực. Không lưu mật khẩu ở dạng đọc được. |
| tenHienThi: String | string tenHienThi | Tên hiển thị của người dùng trong tài khoản. |
| email: String [0..1] | string? email | Địa chỉ thư điện tử để liên hệ. Có thể chưa cung cấp. |
| soDienThoai: String [0..1] | string? soDienThoai | Số điện thoại liên hệ. Có thể chưa cung cấp. |
| dangHoatDong: Boolean | bool dangHoatDong | Cho biết tài khoản còn được phép sử dụng hay đã ngừng hoạt động. |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `capNhatLienHe(email: String [0..1], sdt: String [0..1]): void` | `void capNhatLienHe(string? email, string? sdt)` · [TaiKhoan.cs L17](../src/ClinicBooking.Domain/TaiKhoan.cs#L17) | Cập nhật thông tin thư điện tử và số điện thoại của tài khoản. |
| `doiMatKhau(bamMoi: String): void` | `void doiMatKhau(string bamMoi)` · [TaiKhoan.cs L23](../src/ClinicBooking.Domain/TaiKhoan.cs#L23) | Thay giá trị băm mật khẩu bằng giá trị đã được xử lý an toàn. |
| `ganVaiTro(vaiTro: VaiTro): void` | `void ganVaiTro(VaiTro vaiTro)` · [TaiKhoan.cs L25](../src/ClinicBooking.Domain/TaiKhoan.cs#L25) | Gán vai trò hiện hành cho tài khoản sau khi các điều kiện phân quyền được kiểm tra. |
| `ngungHoatDong(): void` | `void ngungHoatDong()` · [TaiKhoan.cs L27](../src/ClinicBooking.Domain/TaiKhoan.cs#L27) | Chuyển tài khoản sang trạng thái ngừng hoạt động mà không xóa dữ liệu lịch sử. |
| `kiemTraTonTai(tenDangNhap: String): Boolean` | `bool kiemTraTonTai(string tenDangNhap)` · [TaiKhoan.cs L111](../src/ClinicBooking.Domain/TaiKhoan.cs#L111) | Cho biết tên đăng nhập đã tồn tại sau khi chuẩn hóa hay chưa. |
| `taoTaiKhoan(tenDangNhap: String, matKhau: String, vaiTro: VaiTro, thongTinCaNhan: ThongTinLienHe): TaiKhoan` | `TaiKhoan taoTaiKhoan(string tenDangNhap, string matKhau, VaiTro vaiTro, ThongTinLienHe thongTinCaNhan)` · [TaiKhoan.cs L113](../src/ClinicBooking.Domain/TaiKhoan.cs#L113) | Tạo tài khoản với tên duy nhất và vai trò phù hợp. Trả tài khoản mới để liên kết hồ sơ bệnh nhân trong cùng giao dịch đăng ký. |
| `xacThucVaKiemTraTrangThai(tenDangNhap: String, matKhau: String): KetQuaXacThuc` | `KetQuaXacThuc xacThucVaKiemTraTrangThai(string tenDangNhap, string matKhau)` · [TaiKhoan.cs L94](../src/ClinicBooking.Domain/TaiKhoan.cs#L94) | Kiểm tra thông tin đăng nhập và trạng thái hoạt động. Khi xác thực thành công, cung cấp tài khoản cho bên gọi nội bộ. Phân biệt thông tin đăng nhập không hợp lệ và tài khoản đã ngừng hoạt động. Phản hồi theo BR12. |
| `layHoSoCaNhan(taiKhoan: TaiKhoan): HoSoCaNhan` | `HoSoCaNhan layHoSoCaNhan(TaiKhoan taiKhoan)` · [TaiKhoan.cs L127](../src/ClinicBooking.Domain/TaiKhoan.cs#L127) | Sau khi kiểm tra quyền xem, cung cấp mã tài khoản, tên hiển thị và thông tin liên hệ. Nếu có hồ sơ bệnh nhân, cung cấp thêm họ tên và ngày sinh đã khai báo. |
| `capNhatThongTinCaNhan(taiKhoan: TaiKhoan, thongTinMoi: DuLieuSuaCaNhan): KetQuaThaoTac` | `KetQuaThaoTac capNhatThongTinCaNhan(TaiKhoan taiKhoan, DuLieuSuaCaNhan thongTinMoi)` · [TaiKhoan.cs L132](../src/ClinicBooking.Domain/TaiKhoan.cs#L132) | Kiểm tra quyền và dữ liệu rồi lưu thông tin cá nhân. Xóa thông tin liên hệ khi người dùng yêu cầu. Ghi người thực hiện và thời điểm theo BR11. Cung cấp mã hồ sơ nếu bên gọi cần. Báo lý do nếu không lưu được. |
| `kiemTraMatKhauHienTai(taiKhoan: TaiKhoan, matKhauHienTai: String): Boolean` | `bool kiemTraMatKhauHienTai(TaiKhoan taiKhoan, string matKhauHienTai)` · [TaiKhoan.cs L140](../src/ClinicBooking.Domain/TaiKhoan.cs#L140) | Cho biết mật khẩu hiện tại có hợp lệ hay không. |
| `doiThongTinXacThucAnToan(taiKhoan: TaiKhoan, matKhauMoi: String): KetQuaThaoTac` | `KetQuaThaoTac doiThongTinXacThucAnToan(TaiKhoan taiKhoan, string matKhauMoi)` · [TaiKhoan.cs L143](../src/ClinicBooking.Domain/TaiKhoan.cs#L143) | Sau khi kiểm tra mật khẩu hiện tại, lưu giá trị băm của mật khẩu mới nếu đạt chính sách. Trả mã Đã cập nhật hoặc Thông tin không hợp lệ. Nếu không đủ quyền hoặc lưu lỗi, giữ thông tin xác thực cũ. |
| `xacDinhPhamViTheoVaiTro(taiKhoan: TaiKhoan, nghiepVu: NghiepVuXem): PhamViTruyCap` | `PhamViTruyCap xacDinhPhamViTheoVaiTro(TaiKhoan taiKhoan, NghiepVuXem nghiepVu)` · [TaiKhoan.cs L150](../src/ClinicBooking.Domain/TaiKhoan.cs#L150) | Xác định phạm vi từ phiên hợp lệ. Bệnh nhân xem lịch của mình. Bác sĩ xem lịch gắn với mình. Nhân viên có quyền xem lịch của cơ sở để hỗ trợ hoặc tiếp nhận. Quản trị viên xem lịch làm việc của bác sĩ đã chọn. Nếu thiếu quyền hoặc thiếu hồ sơ tương ứng, phạm vi rỗng. Bên gọi dùng phạm vi để lọc và kiểm tra quyền xem chi tiết. |
| `kiemTraDangNhapDuyNhat(tenDangNhap: String): Boolean` | `bool kiemTraDangNhapDuyNhat(string tenDangNhap)` · [TaiKhoan.cs L29](../src/ClinicBooking.Domain/TaiKhoan.cs#L29) | Cho biết tên đăng nhập dự kiến có thể sử dụng để cấp tài khoản hay không. |
| `capTaiKhoanVaGanVaiTro(thongTinTaiKhoan: ThongTinTaiKhoanMoi, vaiTro: VaiTro, hoSoBacSi: BacSi [0..1], nguoiThucHien: TaiKhoan): KetQuaThaoTac` | `KetQuaThaoTac capTaiKhoanVaGanVaiTro(ThongTinTaiKhoanMoi thongTinTaiKhoan, VaiTro vaiTro, BacSi? hoSoBacSi, TaiKhoan nguoiThucHien)` · [TaiKhoan.cs L31](../src/ClinicBooking.Domain/TaiKhoan.cs#L31) | Tạo tài khoản với tên đăng nhập duy nhất, gán vai trò, liên kết hồ sơ bác sĩ nếu có và ghi nhật ký. Băm mật khẩu trước khi lưu. Trả mã tài khoản đã tạo hoặc lý do từ chối. |
| `layThongTinQuanLyTaiKhoan(taiKhoan: TaiKhoan): ThongTinQuanLyTaiKhoan` | `ThongTinQuanLyTaiKhoan layThongTinQuanLyTaiKhoan(TaiKhoan taiKhoan)` · [TaiKhoan.cs L39](../src/ClinicBooking.Domain/TaiKhoan.cs#L39) | Kiểm tra quyền quản lý và cung cấp mã tài khoản, tên đăng nhập, tên hiển thị, thông tin liên hệ, trạng thái hoạt động và vai trò để quản trị viên xem và đối chiếu khi lưu. |
| `kiemTraTrungPhamViVaQuanTriCuoiCung(taiKhoan: TaiKhoan, thayDoi: DuLieuSuaTaiKhoan, nguoiThucHien: TaiKhoan): KetQuaThaoTac` | `KetQuaThaoTac kiemTraTrungPhamViVaQuanTriCuoiCung(TaiKhoan taiKhoan, DuLieuSuaTaiKhoan thayDoi, TaiKhoan nguoiThucHien)` · [TaiKhoan.cs L43](../src/ClinicBooking.Domain/TaiKhoan.cs#L43) | Trả mã Hợp lệ hoặc mã Tên đăng nhập bị trùng, Sai phạm vi cập nhật, Quản trị viên cuối cùng. Đề xuất đổi vai trò được xử lý qua chức năng phân quyền. |
| `capNhatNeuDuLieuVanHienHanh(taiKhoan: TaiKhoan, duLieuLucMo: ThongTinQuanLyTaiKhoan, thayDoi: DuLieuSuaTaiKhoan, nguoiThucHien: TaiKhoan): KetQuaThaoTac` | `KetQuaThaoTac capNhatNeuDuLieuVanHienHanh(TaiKhoan taiKhoan, ThongTinQuanLyTaiKhoan duLieuLucMo, DuLieuSuaTaiKhoan thayDoi, TaiKhoan nguoiThucHien)` · [TaiKhoan.cs L62](../src/ClinicBooking.Domain/TaiKhoan.cs#L62) | Kiểm tra quyền và chỉ lưu nếu dữ liệu vẫn giống lúc mở màn hình. Nếu dữ liệu đã đổi, yêu cầu tải lại. Nếu lưu thành công, ghi nhật ký người thực hiện. Việc đổi vai trò thực hiện qua thao tác phân quyền. |
| `layTaiKhoanVaVaiTro(taiKhoan: TaiKhoan): ThongTinQuanLyTaiKhoan` | `ThongTinQuanLyTaiKhoan layTaiKhoanVaVaiTro(TaiKhoan taiKhoan)` · [TaiKhoan.cs L41](../src/ClinicBooking.Domain/TaiKhoan.cs#L41) | Cung cấp mã tài khoản, tên đăng nhập, tên hiển thị, thông tin liên hệ, trạng thái hoạt động và vai trò hiện hành để quản trị viên đối chiếu trước khi phân quyền. |
| `kiemTraQuanTriCuoiCungVaVaiTro(taiKhoan: TaiKhoan, vaiTroMoi: VaiTro): KetQuaThaoTac` | `KetQuaThaoTac kiemTraQuanTriCuoiCungVaVaiTro(TaiKhoan taiKhoan, VaiTro vaiTroMoi)` · [TaiKhoan.cs L74](../src/ClinicBooking.Domain/TaiKhoan.cs#L74) | Trả mã Hợp lệ, Vai trò không hợp lệ hoặc Quản trị viên cuối cùng. Kiểm tra hồ sơ tương ứng với vai trò bác sĩ qua thao tác kiểm tra hồ sơ khi phân quyền. |
| `ganVaiTroVaGhiLichSu(taiKhoan: TaiKhoan, vaiTroMoi: VaiTro, hoSoBacSi: BacSi [0..1], nguoiThucHien: TaiKhoan): KetQuaThaoTac` | `KetQuaThaoTac ganVaiTroVaGhiLichSu(TaiKhoan taiKhoan, VaiTro vaiTroMoi, BacSi? hoSoBacSi, TaiKhoan nguoiThucHien)` · [TaiKhoan.cs L83](../src/ClinicBooking.Domain/TaiKhoan.cs#L83) | Trả mã Đã cập nhật sau khi ghi vai trò, liên kết hồ sơ khi cần và nhật ký. Kiểm tra lại điều kiện phân quyền, hồ sơ bác sĩ và quản trị viên đang hoạt động cuối cùng khi lưu. |

## 5.3.3. Lớp BenhNhan

Lưu hồ sơ người được đặt khám. Mỗi hồ sơ liên kết với một tài khoản bệnh nhân.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| maBenhNhan: Integer | int maBenhNhan | Mã định danh duy nhất của hồ sơ bệnh nhân. |
| maTaiKhoan: Integer | int maTaiKhoan | Mã tài khoản sở hữu hồ sơ. Liên kết duy nhất với TaiKhoan. |
| hoTen: String | string hoTen | Họ và tên người được đăng ký khám. |
| ngaySinh: Date [0..1] | DateOnly? ngaySinh | Ngày sinh phục vụ xác định và đối chiếu hồ sơ. Có thể chưa cung cấp. |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `capNhatHoTen(hoTen: String): void` | `void capNhatHoTen(string hoTen)` · [BenhNhan.cs L10](../src/ClinicBooking.Domain/BenhNhan.cs#L10) | Điều chỉnh họ tên lưu trong hồ sơ bệnh nhân. |
| `capNhatNgaySinh(ngaySinh: Date [0..1]): void` | `void capNhatNgaySinh(DateOnly? ngaySinh)` · [BenhNhan.cs L12](../src/ClinicBooking.Domain/BenhNhan.cs#L12) | Cập nhật ngày sinh của bệnh nhân. |

## 5.3.4. Lớp ChuyenKhoa

Quản lý danh mục chuyên khoa được phép hiển thị và lựa chọn khi tra cứu, đặt lịch.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| maChuyenKhoa: String | string maChuyenKhoa | Mã định danh duy nhất của chuyên khoa. |
| tenChuyenKhoa: String | string tenChuyenKhoa | Tên chuyên khoa hiển thị khi tra cứu. |
| moTa: String [0..1] | string? moTa | Thông tin giới thiệu chuyên khoa. Có thể để trống. |
| dangHoatDong: Boolean | bool dangHoatDong | Xác định chuyên khoa còn được sử dụng để nhận lịch khám mới hay không. |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `capNhatThongTin(ten: String, moTa: String [0..1]): void` | `void capNhatThongTin(string ten, string? moTa)` · [ChuyenKhoa.cs L12](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L12) | Điều chỉnh tên và nội dung mô tả của chuyên khoa. |
| `ngungHoatDong(): void` | `void ngungHoatDong()` · [ChuyenKhoa.cs L14](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L14) | Ngừng cho phép dùng chuyên khoa cho các lịch đặt mới, đồng thời giữ liên kết lịch sử. |
| `layChuyenKhoaHoatDong(): ChuyenKhoa [0..*]` | `EntityRows<ChuyenKhoa> layChuyenKhoaHoatDong()` · [ChuyenKhoa.cs L45](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L45) | Lấy các chuyên khoa đang hoạt động. |
| `timChuyenKhoaHoatDong(tuKhoa: String): ChuyenKhoa [0..*]` | `EntityRows<ChuyenKhoa> timChuyenKhoaHoatDong(string tuKhoa)` · [ChuyenKhoa.cs L47](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L47) | Lọc chuyên khoa đang hoạt động theo từ khóa. |
| `kiemTraTrangThaiHienTai(chuyenKhoa: ChuyenKhoa): Boolean` | `bool kiemTraTrangThaiHienTai(ChuyenKhoa chuyenKhoa)` · [ChuyenKhoa.cs L56](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L56) | Đọc lại cờ hoạt động của chuyên khoa đã chọn. |
| `kiemTraHoatDong(chuyenKhoa: ChuyenKhoa): Boolean` | `bool kiemTraHoatDong(ChuyenKhoa chuyenKhoa)` · [ChuyenKhoa.cs L58](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L58) | Xác nhận chuyên khoa của bác sĩ còn hoạt động trước khi xem hoặc tiếp tục tra cứu. |
| `layThongTinChuyenKhoa(chuyenKhoa: ChuyenKhoa): ChuyenKhoa` | `ChuyenKhoa layThongTinChuyenKhoa(ChuyenKhoa chuyenKhoa)` · [ChuyenKhoa.cs L60](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L60) | Cung cấp mã, tên, mô tả nếu có và trạng thái của chuyên khoa liên kết với bác sĩ đã chọn. |
| `kiemTraChuyenKhoaHoatDong(chuyenKhoa: ChuyenKhoa): Boolean` | `bool kiemTraChuyenKhoaHoatDong(ChuyenKhoa chuyenKhoa)` · [ChuyenKhoa.cs L16](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L16) | Kiểm tra chuyên khoa đích đang hoạt động khi thêm bác sĩ. |
| `kiemTraMaChuyenKhoaDuyNhat(maChuyenKhoa: String): Boolean` | `bool kiemTraMaChuyenKhoaDuyNhat(string maChuyenKhoa)` · [ChuyenKhoa.cs L18](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L18) | Cho biết mã chuyên khoa dự kiến chưa được sử dụng. |
| `taoChuyenKhoa(maChuyenKhoa: String, tenChuyenKhoa: String, moTa: String [0..1]): KetQuaThaoTac` | `KetQuaThaoTac taoChuyenKhoa(string maChuyenKhoa, string tenChuyenKhoa, string? moTa)` · [ChuyenKhoa.cs L20](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L20) | Trả mã Đã tạo kèm mã chuyên khoa hoặc mã Trùng mã, Thông tin không hợp lệ, Không đủ quyền hay Lỗi lưu. |
| `layThongTinHienTai(chuyenKhoa: ChuyenKhoa): ChuyenKhoa` | `ChuyenKhoa layThongTinHienTai(ChuyenKhoa chuyenKhoa)` · [ChuyenKhoa.cs L26](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L26) | Đọc bản hiện hành làm căn cứ đối chiếu khi sửa. |
| `xacDinhQuyTacVaCaTheoNgayTheoKhoa(chuyenKhoa: ChuyenKhoa): QuyTacVaCa` | `QuyTacVaCa xacDinhQuyTacVaCaTheoNgayTheoKhoa(ChuyenKhoa chuyenKhoa)` · [ChuyenKhoa.cs L28](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L28) | Trả các quy tắc và ca của bác sĩ thuộc chuyên khoa để xác định phần lịch có thể bị ảnh hưởng. |
| `xacDinhBacSiLienQuan(chuyenKhoa: ChuyenKhoa): BacSi [0..*]` | `EntityRows<BacSi> xacDinhBacSiLienQuan(ChuyenKhoa chuyenKhoa)` · [ChuyenKhoa.cs L30](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L30) | Xác định bác sĩ thuộc chuyên khoa đang xem xét. |
| `capNhatVaNgungSinhCaNeuNgungHoatDong(chuyenKhoa: ChuyenKhoa, thayDoi: DuLieuSuaChuyenKhoa, nguoiThucHien: TaiKhoan): KetQuaThaoTac` | `KetQuaThaoTac capNhatVaNgungSinhCaNeuNgungHoatDong(ChuyenKhoa chuyenKhoa, DuLieuSuaChuyenKhoa thayDoi, TaiKhoan nguoiThucHien)` · [ChuyenKhoa.cs L32](../src/ClinicBooking.Domain/ChuyenKhoa.cs#L32) | Kiểm tra tác động rồi cập nhật thông tin chuyên khoa. Giữ nguyên mã và lịch sử. Khi ngừng hoạt động, ngừng sinh ca mới. Báo lý do nếu không thể cập nhật. |

## 5.3.5. Lớp BacSi

Lưu hồ sơ bác sĩ, thông tin công khai, chuyên khoa phụ trách và liên kết tài khoản đăng nhập.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| maBacSi: String | string maBacSi | Mã định danh duy nhất của hồ sơ bác sĩ. |
| maChuyenKhoa: String | string maChuyenKhoa | Mã chuyên khoa mà bác sĩ trực thuộc. Liên kết đến ChuyenKhoa. |
| maTaiKhoan: Integer [0..1] | int? maTaiKhoan | Mã tài khoản đăng nhập của bác sĩ. Có thể chưa có khi mới tạo hồ sơ. |
| hoTen: String | string hoTen | Họ tên bác sĩ hiển thị công khai. |
| gioiThieu: String [0..1] | string? gioiThieu | Thông tin giới thiệu bác sĩ. Có thể để trống. |
| dangHoatDong: Boolean | bool dangHoatDong | Cho biết bác sĩ còn được phép nhận lịch hẹn mới hay không. |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `capNhatGioiThieu(noiDung: String [0..1]): void` | `void capNhatGioiThieu(string? noiDung)` · [BacSi.cs L14](../src/ClinicBooking.Domain/BacSi.cs#L14) | Cập nhật nội dung giới thiệu công khai của bác sĩ. |
| `chuyenChuyenKhoa(ck: ChuyenKhoa): void` | `void chuyenChuyenKhoa(ChuyenKhoa ck)` · [BacSi.cs L16](../src/ClinicBooking.Domain/BacSi.cs#L16) | Thay đổi chuyên khoa trực thuộc khi các điều kiện nghiệp vụ liên quan đã được đáp ứng. |
| `ngungHoatDong(): void` | `void ngungHoatDong()` · [BacSi.cs L18](../src/ClinicBooking.Domain/BacSi.cs#L18) | Ngừng nhận lịch mới cho bác sĩ, không xóa hồ sơ và lịch đã phát sinh. |
| `layBacSiHoatDong(): BacSi [0..*]` | `EntityRows<BacSi> layBacSiHoatDong()` · [BacSi.cs L74](../src/ClinicBooking.Domain/BacSi.cs#L74) | Lấy danh sách bác sĩ đang hoạt động. |
| `timBacSiTheoChuyenKhoa(chuyenKhoa: ChuyenKhoa [0..1], tuKhoa: String [0..1]): BacSi [0..*]` | `EntityRows<BacSi> timBacSiTheoChuyenKhoa(ChuyenKhoa? chuyenKhoa, string? tuKhoa)` · [BacSi.cs L76](../src/ClinicBooking.Domain/BacSi.cs#L76) | Lọc bác sĩ theo chuyên khoa và từ khóa đã chọn. |
| `layTrangThaiHienTai(bacSi: BacSi): Boolean` | `bool layTrangThaiHienTai(BacSi bacSi)` · [BacSi.cs L78](../src/ClinicBooking.Domain/BacSi.cs#L78) | Đọc lại cờ hoạt động của bác sĩ đã chọn. |
| `layThongTinCongKhai(bacSi: BacSi): ThongTinCongKhaiBacSi` | `ThongTinCongKhaiBacSi layThongTinCongKhai(BacSi bacSi)` · [BacSi.cs L80](../src/ClinicBooking.Domain/BacSi.cs#L80) | Trả họ tên và giới thiệu nếu có của bác sĩ được phép xem cùng mã để bên gọi đối chiếu. |
| `kiemTraBacSiVaChuyenKhoaHoatDong(bacSi: BacSi): Boolean` | `bool kiemTraBacSiVaChuyenKhoaHoatDong(BacSi bacSi)` · [BacSi.cs L85](../src/ClinicBooking.Domain/BacSi.cs#L85) | Trả đúng nếu cả bác sĩ và chuyên khoa đang hoạt động, phục vụ kiểm tra trước khi lập lịch làm việc. |
| `kiemTraHoatDongBacSiVaKhoa(khungGio: KhungGio): Boolean` | `bool kiemTraHoatDongBacSiVaKhoa(KhungGio khungGio)` · [BacSi.cs L32](../src/ClinicBooking.Domain/BacSi.cs#L32) | Trả đúng nếu tìm được bác sĩ, chuyên khoa của khung và cả hai còn hoạt động. Nếu trả sai, bên gọi từ chối đặt lịch. |
| `kiemTraHoSoBacSiVaLienKetTaiKhoan(hoSoBacSi: BacSi): KetQuaThaoTac` | `KetQuaThaoTac kiemTraHoSoBacSiVaLienKetTaiKhoan(BacSi hoSoBacSi)` · [BacSi.cs L20](../src/ClinicBooking.Domain/BacSi.cs#L20) | Trả Hợp lệ, Hồ sơ bác sĩ chưa xác định hoặc Hồ sơ đã liên kết tài khoản khác. Bên gọi dùng mã từ chối để yêu cầu chọn lại hồ sơ. |
| `kiemTraHoSoBacSiTuongUng(taiKhoan: TaiKhoan, hoSoBacSi: BacSi): Boolean` | `bool kiemTraHoSoBacSiTuongUng(TaiKhoan taiKhoan, BacSi hoSoBacSi)` · [BacSi.cs L27](../src/ClinicBooking.Domain/BacSi.cs#L27) | Trả đúng nếu hồ sơ bác sĩ tương ứng với tài khoản và có thể gắn với tài khoản đó khi phân quyền. |
| `kiemTraMaBacSiDuyNhat(maBacSi: String): Boolean` | `bool kiemTraMaBacSiDuyNhat(string maBacSi)` · [BacSi.cs L37](../src/ClinicBooking.Domain/BacSi.cs#L37) | Cho biết mã bác sĩ dự kiến chưa được sử dụng. |
| `taoHoSoBacSi(maBacSi: String, hoTen: String, chuyenKhoa: ChuyenKhoa, gioiThieu: String [0..1]): KetQuaThaoTac` | `KetQuaThaoTac taoHoSoBacSi(string maBacSi, string hoTen, ChuyenKhoa chuyenKhoa, string? gioiThieu)` · [BacSi.cs L54](../src/ClinicBooking.Domain/BacSi.cs#L54) | Trả Đã tạo kèm mã bác sĩ hoặc mã Trùng mã, Chuyên khoa không hợp lệ, Thông tin không hợp lệ, Không đủ quyền hay Lỗi lưu. |
| `layThongTinHoSoHienTai(bacSi: BacSi): BacSi` | `BacSi layThongTinHoSoHienTai(BacSi bacSi)` · [BacSi.cs L39](../src/ClinicBooking.Domain/BacSi.cs#L39) | Đọc hồ sơ bác sĩ hiện hành để quản trị viên đối chiếu trước khi sửa. |
| `kiemTraThongTinVaChuyenKhoa(thongTinBacSi: ThongTinBacSi, chuyenKhoa: ChuyenKhoa): KetQuaThaoTac` | `KetQuaThaoTac kiemTraThongTinVaChuyenKhoa(ThongTinBacSi thongTinBacSi, ChuyenKhoa chuyenKhoa)` · [BacSi.cs L45](../src/ClinicBooking.Domain/BacSi.cs#L45) | Kiểm tra thông tin bác sĩ và chuyên khoa được chọn. Trả kết quả hợp lệ hoặc chỉ rõ thông tin không hợp lệ. |
| `xacDinhQuyTacVaCaTheoNgayLienQuan(bacSi: BacSi): QuyTacVaCa` | `QuyTacVaCa xacDinhQuyTacVaCaTheoNgayLienQuan(BacSi bacSi)` · [BacSi.cs L52](../src/ClinicBooking.Domain/BacSi.cs#L52) | Trả các quy tắc và ca của bác sĩ để đánh giá tác động theo BR09. |
| `capNhatVaNgungSinhCaNeuNgungHoatDong(bacSi: BacSi, thayDoi: DuLieuSuaBacSi, nguoiThucHien: TaiKhoan): KetQuaThaoTac` | `KetQuaThaoTac capNhatVaNgungSinhCaNeuNgungHoatDong(BacSi bacSi, DuLieuSuaBacSi thayDoi, TaiKhoan nguoiThucHien)` · [BacSi.cs L60](../src/ClinicBooking.Domain/BacSi.cs#L60) | Kiểm tra quyền và tác động rồi cập nhật hồ sơ bác sĩ. Giữ nguyên mã và lịch sử. Khi ngừng hoạt động, ngừng sinh ca mới. Báo lý do nếu không thể cập nhật. |

## 5.3.6. Lớp QuyTacLich

Lưu khoảng áp dụng và tình trạng của quy tắc lập lịch định kỳ theo bác sĩ.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| maQuyTac: Integer | int maQuyTac | Mã định danh duy nhất của quy tắc lịch. |
| maBacSi: String | string maBacSi | Mã bác sĩ được lập lịch. Liên kết với BacSi. |
| tuNgay: Date | DateOnly tuNgay | Ngày bắt đầu áp dụng quy tắc, tính cả ngày này. |
| denNgay: Date | DateOnly denNgay | Ngày kết thúc áp dụng quy tắc, tính cả ngày này. |
| dangApDung: Boolean | bool dangApDung | Xác định quy tắc còn được phép sinh ca làm việc mới hay không. |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `khopNgay(ngay: Date): Boolean` | `bool khopNgay(DateOnly ngay)` · [QuyTacLich.cs L11](../src/ClinicBooking.Domain/QuyTacLich.cs#L11) | Kiểm tra ngày có thuộc khoảng áp dụng của quy tắc hay không. |
| `themMauLap(mau: MauLapTuan): void` | `void themMauLap(MauLapTuan mau)` · [QuyTacLich.cs L13](../src/ClinicBooking.Domain/QuyTacLich.cs#L13) | Bổ sung cặp thứ trong tuần và ca vào mẫu lặp của quy tắc. |
| `giaHan(denNgayMoi: Date): void` | `void giaHan(DateOnly denNgayMoi)` · [QuyTacLich.cs L20](../src/ClinicBooking.Domain/QuyTacLich.cs#L20) | Cập nhật ngày kết thúc để gia hạn quy tắc. Chỉ các ca còn thiếu mới được sinh thêm. |
| `ngungApDung(): void` | `void ngungApDung()` · [QuyTacLich.cs L26](../src/ClinicBooking.Domain/QuyTacLich.cs#L26) | Đánh dấu quy tắc không tiếp tục được dùng để sinh ca mới. |

## 5.3.7. Lớp MauLapTuan

Lưu từng cặp thứ trong tuần và ca sáng/chiều của một quy tắc định kỳ.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| maQuyTac: Integer | int maQuyTac | Mã quy tắc lịch chứa mẫu. Tham gia khóa ghép. |
| thuTrongTuan: Integer | int thuTrongTuan | Ngày trong tuần, quy ước Thứ Hai = 1 đến Chủ nhật = 7. Tham gia khóa ghép. |
| maCa: String | string maCa | Mã ca SANG hoặc CHIEU. Tham gia khóa ghép. |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `khop(thu: Integer, ca: String): Boolean` | `bool khop(int thu, string ca)` · [MauLapTuan.cs L9](../src/ClinicBooking.Domain/MauLapTuan.cs#L9) | Xác định mẫu lặp có trùng cặp thứ và ca được cung cấp hay không. |

## 5.3.8. Lớp CaTheoNgay

Lưu một ca làm việc thực tế của bác sĩ tại một ngày cụ thể, kể cả ca phát sinh riêng.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| maCaNgay: Integer | int maCaNgay | Mã định danh duy nhất của ca làm việc theo ngày. |
| maBacSi: String | string maBacSi | Mã bác sĩ được phân công ca. Liên kết đến BacSi. |
| maQuyTacNguon: Integer [0..1] | int? maQuyTacNguon | Quy tắc sinh ra ca. Để trống nếu đây là ca bổ sung riêng. |
| ngayLamViec: Date | DateOnly ngayLamViec | Ngày thực tế bác sĩ làm việc. |
| maCa: String | string maCa | Mã ca SANG hoặc CHIEU. |
| batDau: DateTime | DateTime batDau | Thời điểm bắt đầu thực tế của ca. |
| ketThuc: DateTime | DateTime ketThuc | Thời điểm kết thúc thực tế của ca. |
| dangMo: Boolean | bool dangMo | Cho biết ca còn mở để nhận lịch hay đã đóng. |
| daChinhRieng: Boolean | bool daChinhRieng | Đánh dấu ca đã được sửa riêng, cần giữ nguyên khi điều chỉnh lịch định kỳ. |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `themKhungGio(khung: KhungGio): void` | `void themKhungGio(KhungGio khung)` · [CaTheoNgay.cs L15](../src/ClinicBooking.Domain/CaTheoNgay.cs#L15) | Liên kết thêm khung giờ hợp lệ vào ca làm việc theo ngày. |
| `dong(): void` | `void dong()` · [CaTheoNgay.cs L22](../src/ClinicBooking.Domain/CaTheoNgay.cs#L22) | Đóng ca theo ngày, ngừng nhận đặt mới ở các khung thuộc ca theo quy tắc nghiệp vụ. |
| `moLai(): void` | `void moLai()` · [CaTheoNgay.cs L24](../src/ClinicBooking.Domain/CaTheoNgay.cs#L24) | Mở lại ca hợp lệ chưa bắt đầu, không tạo lại ca hay phục hồi lịch hẹn đã hủy. |
| `danhDauChinhRieng(): void` | `void danhDauChinhRieng()` · [CaTheoNgay.cs L26](../src/ClinicBooking.Domain/CaTheoNgay.cs#L26) | Ghi nhận ca đã được điều chỉnh riêng để tránh bị ghi đè khi sửa quy tắc định kỳ. |

## 5.3.9. Lớp KhungGio

Lưu một khoảng thời gian đặt khám thuộc ca theo ngày, với trạng thái mở hoặc đóng riêng.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| maKhungGio: Integer | int maKhungGio | Mã định danh duy nhất của khung giờ. |
| maCaNgay: Integer | int maCaNgay | Mã ca theo ngày chứa khung giờ. Liên kết đến CaTheoNgay. |
| batDau: DateTime | DateTime batDau | Thời điểm bắt đầu lượt khám. |
| ketThuc: DateTime | DateTime ketThuc | Thời điểm kết thúc lượt khám. Khung có thời lượng 20 phút. |
| dangMo: Boolean | bool dangMo | Trạng thái cho phép nhận lịch của riêng khung giờ. |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `chuaBatDau(luc: DateTime): Boolean` | `bool chuaBatDau(DateTime luc)` · [KhungGio.cs L11](../src/ClinicBooking.Domain/KhungGio.cs#L11) | Kiểm tra tại thời điểm được truyền vào, khung giờ có còn chưa bắt đầu hay không. |
| `dong(): void` | `void dong()` · [KhungGio.cs L13](../src/ClinicBooking.Domain/KhungGio.cs#L13) | Đóng khung giờ để không tiếp nhận lịch mới, không tự hủy lịch có hiệu lực. |
| `moLai(): void` | `void moLai()` · [KhungGio.cs L15](../src/ClinicBooking.Domain/KhungGio.cs#L15) | Mở lại khung giờ khi ca và các điều kiện nhận khám cho phép. |

## 5.3.10. Lớp LichHen

Liên kết bệnh nhân với khung giờ khám hiện tại và lưu trạng thái xử lý của lịch.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| maLichHen: Integer | int maLichHen | Mã định danh duy nhất của lịch hẹn. |
| maBenhNhan: Integer | int maBenhNhan | Mã bệnh nhân được đặt khám. Liên kết đến BenhNhan. |
| maKhungGio: Integer | int maKhungGio | Mã khung giờ hiện tại. Lịch đã hủy vẫn giữ tham chiếu cuối cùng. |
| trangThai: TrangThaiLichHen | TrangThaiLichHen trangThai | Gồm DaXacNhan (Đã xác nhận), DaTiepNhan (Đã tiếp nhận), DaHuy (Đã hủy) hoặc KhongDen (Không đến). Chỉ hai trạng thái DaXacNhan và DaTiepNhan chiếm khung giờ. |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `coTheDoiHuy(luc: DateTime, nhanVien: Boolean): Boolean` | `bool coTheDoiHuy(DateTime luc, bool nhanVien)` · [LichHen.cs L12](../src/ClinicBooking.Domain/LichHen.cs#L12) | Trả đúng nếu lịch đang Đã xác nhận và còn đủ thời hạn theo BR06. Bệnh nhân được đổi hoặc hủy khi giờ bắt đầu còn cách ít nhất 2 giờ. Nhân viên được hỗ trợ khi chưa đến giờ bắt đầu. Quyền và lý do do thao tác đổi hoặc hủy kiểm tra. |
| `doiKhungGio(moi: KhungGio): void` | `void doiKhungGio(KhungGio moi)` · [LichHen.cs L15](../src/ClinicBooking.Domain/LichHen.cs#L15) | Cập nhật liên kết đến khung giờ mới sau khi kiểm tra điều kiện đặt và xung đột. |
| `huy(): void` | `void huy()` · [LichHen.cs L21](../src/ClinicBooking.Domain/LichHen.cs#L21) | Chuyển lịch sang trạng thái Đã hủy, giữ bản ghi để truy vết. |
| `tiepNhan(luc: DateTime): void` | `void tiepNhan(DateTime luc)` · [LichHen.cs L27](../src/ClinicBooking.Domain/LichHen.cs#L27) | Ghi nhận trạng thái Đã tiếp nhận vào thời điểm nhân viên xác nhận hợp lệ. |
| `ghiNhanKhongDen(luc: DateTime): void` | `void ghiNhanKhongDen(DateTime luc)` · [LichHen.cs L34](../src/ClinicBooking.Domain/LichHen.cs#L34) | Ghi trạng thái Không đến khi đã đủ điều kiện theo thời điểm kết thúc khung giờ. |
| `layLichHenConHieuLuc(bacSi: BacSi, ngay: Date): LichHen [0..*]` | `IReadOnlyList<LichHen> layLichHenConHieuLuc(BacSi bacSi, DateOnly ngay)` · [LichHen.cs L117](../src/ClinicBooking.Domain/LichHen.cs#L117) | Lấy các lịch còn hiệu lực trong phạm vi xem khung trống. Chỗ chiếm được xác định theo BR05. |
| `layLichHenLienQuan(bacSi: BacSi, tuNgay: Date, denNgay: Date): LichHen [0..*]` | `EntityRows<LichHen> layLichHenLienQuan(BacSi bacSi, DateOnly tuNgay, DateOnly denNgay)` · [LichHen.cs L152](../src/ClinicBooking.Domain/LichHen.cs#L152) | Trả các lịch liên quan tới bác sĩ và khoảng ngày đang xem xét, tính cả hai ngày biên. Giữ lịch sử trong kết quả để đánh giá tác động theo BR09. |
| `xacDinhLichBiAnhHuong(phuongAn: PhuongAnLich): LichHen [0..*]` | `EntityRows<LichHen> xacDinhLichBiAnhHuong(PhuongAnLich phuongAn)` · [LichHen.cs L146](../src/ClinicBooking.Domain/LichHen.cs#L146) | Xác định lịch có thể bị tác động bởi phương án điều chỉnh ca hoặc khung. |
| `layLichDangChiemTrongPhamVi(phamViDong: PhamViDong): LichHen [0..*]` | `EntityRows<LichHen> layLichDangChiemTrongPhamVi(PhamViDong phamViDong)` · [LichHen.cs L149](../src/ClinicBooking.Domain/LichHen.cs#L149) | Xác định lịch có hiệu lực đang chiếm khung trong phạm vi đóng. |
| `timKetQuaYeuCauDat(nguoiThucHien: TaiKhoan, maYeuCau: String): Integer [0..1]` | `int? timKetQuaYeuCauDat(TaiKhoan nguoiThucHien, string maYeuCau)` · [LichHen.cs L86](../src/ClinicBooking.Domain/LichHen.cs#L86) | Trả mã lịch đã ghi cho cặp người thực hiện và mã yêu cầu. Giá trị vắng mặt nghĩa là chưa tìm thấy kết quả thành công. |
| `datLichVaChiemChoNeuConHopLe(benhNhan: BenhNhan, khungGio: KhungGio, nguoiThucHien: TaiKhoan, maYeuCau: String): KetQuaDatLich` | `KetQuaDatLich datLichVaChiemChoNeuConHopLe(BenhNhan benhNhan, KhungGio khungGio, TaiKhoan nguoiThucHien, string maYeuCau)` · [LichHen.cs L89](../src/ClinicBooking.Domain/LichHen.cs#L89) | Kiểm tra lại quyền và điều kiện đặt. Ghi lịch, chiếm chỗ và sự kiện trong cùng giao dịch theo BR03–BR07. Chỉ báo thành công sau khi lưu. Khi đặt mới thành công, cung cấp mã lịch và sự kiện để tạo thông báo, lập nhắc. Yêu cầu gửi lại trả mã lịch cũ và không tạo sự kiện mới.Nếu từ chối, nêu rõ nguyên nhân như khung đã bị chiếm, bệnh nhân trùng lịch, khung không còn hợp lệ, thiếu quyền hoặc lỗi lưu. Nếu mất kết nối và chưa biết kết quả, tra cứu lại bằng cùng mã yêu cầu. Hai yêu cầu đồng thời chỉ có thể tạo tối đa một lịch chiếm cùng một khung. |
| `kiemTraLichDangChiemKhungGio(khungGio: KhungGio, maLichLoaiTru: Integer [0..1]): Boolean` | `bool kiemTraLichDangChiemKhungGio(KhungGio khungGio, int? maLichLoaiTru)` · [LichHen.cs L78](../src/ClinicBooking.Domain/LichHen.cs#L78) | Trả đúng nếu khung có lịch Đã xác nhận hoặc Đã tiếp nhận. Bỏ qua lịch mang mã loại trừ khi đổi lịch. |
| `kiemTraGiaoNhau(benhNhan: BenhNhan, khungGio: KhungGio, maLichLoaiTru: Integer [0..1]): Boolean` | `bool kiemTraGiaoNhau(BenhNhan benhNhan, KhungGio khungGio, int? maLichLoaiTru)` · [LichHen.cs L82](../src/ClinicBooking.Domain/LichHen.cs#L82) | Cho biết bệnh nhân có lịch hiệu lực giao với khung được chọn hay không. Khi đổi lịch, bỏ qua lịch mang mã cần loại trừ.Hai khoảng giao nhau khi giờ bắt đầu của mỗi khoảng nhỏ hơn giờ kết thúc của khoảng kia. Hai khoảng chỉ tiếp giáp được phép. |
| `timLichTheoPhamViVaTieuChi(phamVi: PhamViTruyCap, tieuChi: TieuChiXemLich): LichHen [0..*]` | `EntityRows<LichHen> timLichTheoPhamViVaTieuChi(PhamViTruyCap phamVi, TieuChiXemLich tieuChi)` · [LichHen.cs L41](../src/ClinicBooking.Domain/LichHen.cs#L41) | Lấy lịch trong phạm vi được phép. Lọc theo trạng thái và khoảng ngày nếu được chọn, tính cả hai ngày biên. |
| `layChiTietVaTrangThaiHienTai(lichHen: LichHen, phamVi: PhamViTruyCap): ChiTietLichHen [0..1]` | `ChiTietLichHen? layChiTietVaTrangThaiHienTai(LichHen lichHen, PhamViTruyCap phamVi)` · [LichHen.cs L47](../src/ClinicBooking.Domain/LichHen.cs#L47) | Sau khi xác định phạm vi, đọc bệnh nhân, bác sĩ, khung giờ và trạng thái hiện hành để hiển thị. Bên gọi nhận giá trị vắng mặt khi lịch không còn truy cập được hoặc không tồn tại. |
| `timLichTrongPhamViCongViec(phamVi: PhamViTruyCap, tuKhoa: String, khoangNgay: KhoangNgay [0..1]): LichHen [0..*]` | `EntityRows<LichHen> timLichTrongPhamViCongViec(PhamViTruyCap phamVi, string tuKhoa, KhoangNgay? khoangNgay)` · [LichHen.cs L44](../src/ClinicBooking.Domain/LichHen.cs#L44) | Trả lịch trong phạm vi được phép. Nếu từ khóa là mã lịch, so khớp mã lịch. Nếu tra theo thông tin bệnh nhân, kết hợp với ngày khám. Trả đầy đủ kết quả phù hợp để nhân viên đối chiếu. |
| `layLichDeKiemTraQuyen(lichHen: LichHen, phamVi: PhamViTruyCap): ChiTietLichHen [0..1]` | `ChiTietLichHen? layLichDeKiemTraQuyen(LichHen lichHen, PhamViTruyCap phamVi)` · [LichHen.cs L49](../src/ClinicBooking.Domain/LichHen.cs#L49) | Trả lịch hiện hành cùng bệnh nhân, bác sĩ và thời gian để bên gọi kiểm tra quyền, trạng thái và hạn đổi hoặc hủy. Chỉ trả dữ liệu sau khi đã kiểm tra quyền xem. |
| `doiLichChuyenChoVaGhiLichSuNeuHopLe(lichHen: LichHen, khungMoi: KhungGio, nguoiThucHien: TaiKhoan, lyDo: String [0..1]): KetQuaCapNhatLich` | `KetQuaCapNhatLich doiLichChuyenChoVaGhiLichSuNeuHopLe(LichHen lichHen, KhungGio khungMoi, TaiKhoan nguoiThucHien, string? lyDo)` · [LichHen.cs L51](../src/ClinicBooking.Domain/LichHen.cs#L51) | Kiểm tra lại quyền, thời hạn, trạng thái, lý do hỗ trợ và điều kiện của khung mới. Ghi lịch, chuyển chỗ và ghi sự kiện trong cùng giao dịch. Khi thành công, cung cấp lịch giữ nguyên mã và sự kiện ghi cả hai khung. Nếu chọn khung hiện tại, trả lịch hiện tại và không tạo sự kiện mới.Nếu bị từ chối, nêu nguyên nhân như thiếu quyền hoặc lý do, lịch không còn hợp lệ, quá hạn, khung mới bị chiếm hoặc bệnh nhân trùng lịch. Giữ nguyên khung cũ. |
| `huyNeuDuQuyenVaBR06(lichHen: LichHen, nguoiThucHien: TaiKhoan, lyDo: String [0..1]): KetQuaCapNhatLich` | `KetQuaCapNhatLich huyNeuDuQuyenVaBR06(LichHen lichHen, TaiKhoan nguoiThucHien, string? lyDo)` · [LichHen.cs L66](../src/ClinicBooking.Domain/LichHen.cs#L66) | Kiểm tra lại quyền, thời hạn, trạng thái theo BR06 và lý do khi nhân viên hỗ trợ. Ghi trạng thái hủy, giải phóng chỗ và ghi sự kiện trong cùng giao dịch. Khi thành công, cung cấp lịch đã hủy và sự kiện. Nếu lịch đã hủy trước đó, trả trạng thái hiện tại và không tạo sự kiện mới. Nếu bị từ chối hoặc lưu lỗi, nêu nguyên nhân và giữ lịch hiện có. |
| `layLichVaTrangThaiHienTai(lichHen: LichHen, phamVi: PhamViTruyCap): ChiTietLichHen [0..1]` | `ChiTietLichHen? layLichVaTrangThaiHienTai(LichHen lichHen, PhamViTruyCap phamVi)` · [LichHen.cs L120](../src/ClinicBooking.Domain/LichHen.cs#L120) | Trả dữ liệu hiện hành để nhân viên có quyền đối chiếu bệnh nhân, bác sĩ, ngày, giờ và trạng thái trước khi tiếp nhận. |
| `tiepNhanNeuVanDuDieuKien(lichHen: LichHen, nguoiThucHien: TaiKhoan, thoiDiem: DateTime): KetQuaCapNhatLich` | `KetQuaCapNhatLich tiepNhanNeuVanDuDieuKien(LichHen lichHen, TaiKhoan nguoiThucHien, DateTime thoiDiem)` · [LichHen.cs L124](../src/ClinicBooking.Domain/LichHen.cs#L124) | Nhân viên có quyền tiếp nhận lịch Đã xác nhận vào đúng ngày và trước giờ kết thúc khung. Nếu thành công, cung cấp lịch Đã tiếp nhận và sự kiện đã ghi. Nếu đã tiếp nhận, trả lịch hiện tại và không tạo sự kiện mới. Nếu từ chối, nêu lý do về quyền, trạng thái, thời điểm hoặc lỗi lưu.Kiểm tra lại trạng thái lúc lưu để thao tác tiếp nhận và ghi Không đến không ghi đè kết quả hợp lệ của nhau. |
| `layTrangThaiVaGioKetThuc(lichHen: LichHen, phamVi: PhamViTruyCap): TrangThaiVaGioKetThuc [0..1]` | `TrangThaiVaGioKetThuc? layTrangThaiVaGioKetThuc(LichHen lichHen, PhamViTruyCap phamVi)` · [LichHen.cs L122](../src/ClinicBooking.Domain/LichHen.cs#L122) | Trả trạng thái và giờ kết thúc khung hiện tại để kiểm tra thời điểm ghi Không đến. Chỉ cung cấp dữ liệu trong phạm vi đã xác định. |
| `ghiKhongDenNeuVanDuDieuKien(lichHen: LichHen, nguoiThucHien: TaiKhoan, thoiDiem: DateTime): KetQuaCapNhatLich` | `KetQuaCapNhatLich ghiKhongDenNeuVanDuDieuKien(LichHen lichHen, TaiKhoan nguoiThucHien, DateTime thoiDiem)` · [LichHen.cs L135](../src/ClinicBooking.Domain/LichHen.cs#L135) | Nhân viên có quyền ghi Không đến khi đã đến hoặc qua giờ kết thúc và lịch vẫn Đã xác nhận. Nếu thành công, cung cấp lịch đã cập nhật và sự kiện đã ghi. Nếu đã ghi trước đó, trả lịch hiện tại và không tạo sự kiện mới. Nếu tiếp nhận đồng thời đã được lưu, giữ kết quả tiếp nhận và yêu cầu tải lại. Nếu bị từ chối, nêu nguyên nhân. |
| `xacDinhLichBiAnhHuongBoiBacSi(bacSi: BacSi): LichHen [0..*]` | `EntityRows<LichHen> xacDinhLichBiAnhHuongBoiBacSi(BacSi bacSi)` · [LichHen.cs L111](../src/ClinicBooking.Domain/LichHen.cs#L111) | Xác định lịch có thể bị tác động khi chỉnh sửa hoặc ngừng hoạt động bác sĩ. |
| `xacDinhLichBiAnhHuongBoiChuyenKhoa(chuyenKhoa: ChuyenKhoa): LichHen [0..*]` | `EntityRows<LichHen> xacDinhLichBiAnhHuongBoiChuyenKhoa(ChuyenKhoa chuyenKhoa)` · [LichHen.cs L114](../src/ClinicBooking.Domain/LichHen.cs#L114) | Xác định lịch có thể bị tác động khi thay đổi trạng thái chuyên khoa. |

## 5.3.11. Lớp SuKienLichHen

Lưu lịch sử đặt, đổi, hủy, tiếp nhận hoặc không đến của một lịch hẹn.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| maSuKien: Integer | int maSuKien | Mã định danh duy nhất của sự kiện. |
| maLichHen: Integer | int maLichHen | Mã lịch hẹn phát sinh sự kiện. Liên kết đến LichHen. |
| maTaiKhoan: Integer | int maTaiKhoan | Mã tài khoản thực hiện thao tác. Liên kết đến TaiKhoan. |
| loaiSuKien: String | string loaiSuKien | Loại sự kiện: đặt, đổi, hủy, tiếp nhận hoặc không đến. |
| thoiDiem: DateTime | DateTime thoiDiem | Thời điểm thao tác được ghi nhận thành công. |
| trangThaiTruoc: TrangThaiLichHen [0..1] | TrangThaiLichHen? trangThaiTruoc | Trạng thái trước thao tác. Để trống đối với sự kiện đặt đầu tiên. |
| trangThaiSau: TrangThaiLichHen | TrangThaiLichHen trangThaiSau | Trạng thái của lịch hẹn sau thao tác. |
| maKhungGioTruoc: Integer [0..1] | int? maKhungGioTruoc | Khung giờ trước thao tác. Có thể để trống khi đặt mới. |
| maKhungGioSau: Integer [0..1] | int? maKhungGioSau | Khung giờ sau thao tác. Có thể để trống khi hủy. |
| lyDo: String [0..1] | string? lyDo | Lý do hỗ trợ đổi/hủy hoặc lý do nghiệp vụ khi cần ghi nhận. |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `tao(lh: LichHen, nguoi: TaiKhoan, loai: String, truoc: KhungGio [0..1]): SuKienLichHen` | `SuKienLichHen tao(LichHen lh, TaiKhoan nguoi, string loai, KhungGio? truoc)` · [SuKienLichHen.cs L16](../src/ClinicBooking.Domain/SuKienLichHen.cs#L16) | Tạo bản ghi sự kiện gắn với lịch hẹn, tài khoản thực hiện, loại thao tác và khung giờ trước (nếu có). |
| `laThayDoiKhungGio(): Boolean` | `bool laThayDoiKhungGio()` · [SuKienLichHen.cs L21](../src/ClinicBooking.Domain/SuKienLichHen.cs#L21) | Xác định sự kiện có liên quan đến việc thay đổi khung giờ của lịch hẹn hay không. |

## 5.3.12. Lớp LichNhac

Lưu công việc nhắc lịch được lên kế hoạch từ sự kiện đặt hoặc đổi lịch.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| maSuKien: Integer | int maSuKien | Mã sự kiện đặt/đổi tạo lần nhắc. Đồng thời là khóa chính và liên kết sự kiện. |
| thoiDiemNhac: DateTime | DateTime thoiDiemNhac | Thời điểm dự kiến nhắc, thông thường trước giờ khám 1 giờ. |
| trangThaiNhac: String | string trangThaiNhac | Trạng thái xử lý: chờ, đã tạo thông báo hoặc đã ngừng. |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `denHan(luc: DateTime): Boolean` | `bool denHan(DateTime luc)` · [LichNhac.cs L9](../src/ClinicBooking.Domain/LichNhac.cs#L9) | Kiểm tra lần nhắc đã tới thời điểm dự kiến xử lý hay chưa. |
| `ngungNhac(): void` | `void ngungNhac()` · [LichNhac.cs L11](../src/ClinicBooking.Domain/LichNhac.cs#L11) | Đánh dấu ngừng lần nhắc cũ khi lịch được đổi hoặc hủy. |
| `danhDauDaTaoThongBao(): void` | `void danhDauDaTaoThongBao()` · [LichNhac.cs L13](../src/ClinicBooking.Domain/LichNhac.cs#L13) | Ghi nhận lần nhắc đã phát sinh thông báo tương ứng. |

## 5.3.13. Lớp ThongBao

Lưu thông báo trong ứng dụng phát sinh từ sự kiện đặt, đổi, hủy hoặc nhắc lịch.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| maThongBao: Integer | int maThongBao | Mã định danh duy nhất của thông báo. |
| maSuKien: Integer | int maSuKien | Mã sự kiện lịch hẹn tạo ra thông báo. Từ đó xác định người nhận. |
| loaiThongBao: String | string loaiThongBao | Loại thông báo: xác nhận, đổi, hủy hoặc nhắc. |
| noiDung: String | string noiDung | Nội dung thông báo lưu lại để người dùng xem lịch sử. |
| thoiDiemTao: DateTime | DateTime thoiDiemTao | Thời điểm thông báo được tạo trong hệ thống. |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `tao(sk: SuKienLichHen, loai: String, noiDung: String): ThongBao` | `ThongBao tao(SuKienLichHen sk, string loai, string noiDung)` · [ThongBao.cs L16](../src/ClinicBooking.Domain/ThongBao.cs#L16) | Tạo thông báo từ sự kiện lịch hẹn với loại và nội dung tương ứng, không tự thay đổi lịch hẹn. |
| `taoXacNhanVaLapNhacTheoBR10(suKienDat: SuKienLichHen): void` | `void taoXacNhanVaLapNhacTheoBR10(SuKienLichHen suKienDat)` · [ThongBao.cs L23](../src/ClinicBooking.Domain/ThongBao.cs#L23) | Tạo thông báo xác nhận và lập nhắc trước giờ khám theo BR10 nếu còn đủ thời gian. Cùng mã sự kiện và loại chỉ tạo một thông báo. |
| `taoThongBaoDoiVaCapNhatNhac(suKienDoi: SuKienLichHen): void` | `void taoThongBaoDoiVaCapNhatNhac(SuKienLichHen suKienDoi)` · [ThongBao.cs L19](../src/ClinicBooking.Domain/ThongBao.cs#L19) | Tạo thông báo đổi, ngừng lần nhắc cũ chưa xử lý và lập nhắc mới nếu đủ điều kiện BR10. |
| `taoThongBaoHuyVaBoNhacChuaGui(suKienHuy: SuKienLichHen): void` | `void taoThongBaoHuyVaBoNhacChuaGui(SuKienLichHen suKienHuy)` · [ThongBao.cs L21](../src/ClinicBooking.Domain/ThongBao.cs#L21) | Tạo thông báo hủy và ngừng lần nhắc chưa xử lý của lịch. |
| `layThongBaoTheoChuSoHuuVaThoiGian(chuSoHuu: TaiKhoan, khoangThoiGian: KhoangThoiGian [0..1]): ThongBao [0..*]` | `EntityRows<ThongBao> layThongBaoTheoChuSoHuuVaThoiGian(TaiKhoan chuSoHuu, KhoangThoiGian? khoangThoiGian)` · [ThongBao.cs L25](../src/ClinicBooking.Domain/ThongBao.cs#L25) | Lấy thông báo của tài khoản được chọn. Lọc theo các mốc thời gian được cung cấp. |
| `layThongTinChuSoHuu(thongBao: ThongBao): TaiKhoan` | `TaiKhoan layThongTinChuSoHuu(ThongBao thongBao)` · [ThongBao.cs L39](../src/ClinicBooking.Domain/ThongBao.cs#L39) | Trả tài khoản bệnh nhân sở hữu lịch liên kết với thông báo để bên gọi kiểm tra quyền đọc. |
| `layNoiDungVaThoiDiemTao(thongBao: ThongBao): NoiDungThongBao` | `NoiDungThongBao layNoiDungVaThoiDiemTao(ThongBao thongBao)` · [ThongBao.cs L44](../src/ClinicBooking.Domain/ThongBao.cs#L44) | Trả nội dung và thời điểm tạo sau khi quyền xem đã được xác minh. |

## 5.3.14. Lớp NhatKyThaoTac

Lưu dấu vết của các thao tác quản trị và thay đổi quan trọng trên dữ liệu.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| maNhatKy: Integer | int maNhatKy | Mã định danh duy nhất của bản ghi nhật ký. |
| maTaiKhoan: Integer | int maTaiKhoan | Mã tài khoản thực hiện thao tác. Liên kết đến TaiKhoan. |
| thaoTac: String | string thaoTac | Tên thao tác quản trị hoặc cập nhật đã thực hiện. |
| thoiDiem: DateTime | DateTime thoiDiem | Thời điểm thao tác được ghi nhận. |
| loaiDoiTuong: String | string loaiDoiTuong | Loại bản ghi dữ liệu chịu tác động. |
| maDoiTuong: String | string maDoiTuong | Mã bản ghi bị tác động hoặc mã kết quả cần truy vết. |
| chiTiet: String [0..1] | string? chiTiet | Thông tin cần thiết để đối chiếu thay đổi. Không chứa dữ liệu xác thực bí mật. |
| maYeuCau: String [0..1] | string? maYeuCau | Mã nhận diện yêu cầu khi cần chống việc ghi lặp thao tác. |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `tao(nguoi: TaiKhoan, thaoTac: String, maDoiTuong: String): NhatKyThaoTac` | `NhatKyThaoTac tao(TaiKhoan nguoi, string thaoTac, string maDoiTuong)` · [NhatKyThaoTac.cs L14](../src/ClinicBooking.Domain/NhatKyThaoTac.cs#L14) | Tạo bản ghi nhật ký với người thực hiện, loại thao tác và mã đối tượng được tác động. |
| `khopYeuCau(ma: String): Boolean` | `bool khopYeuCau(string ma)` · [NhatKyThaoTac.cs L17](../src/ClinicBooking.Domain/NhatKyThaoTac.cs#L17) | Kiểm tra một mã yêu cầu có trùng mã yêu cầu đã được nhật ký ghi nhận hay không. |

## 5.3.15. Lớp HoSoBenhNhan

Thể hiện thao tác lập hồ sơ trong luồng đăng ký. Hồ sơ tạo ra được lưu theo cấu trúc dữ liệu của BenhNhan.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| Thông tin hồ sơ được lưu qua các thuộc tính của BenhNhan. | — |  |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `taoHoSoBenhNhan(taiKhoan: TaiKhoan, thongTinBenhNhan: ThongTinBenhNhan): BenhNhan` | `BenhNhan taoHoSoBenhNhan(TaiKhoan taiKhoan, ThongTinBenhNhan thongTinBenhNhan)` · [HoSoBenhNhan.cs L7](../src/ClinicBooking.Domain/HoSoBenhNhan.cs#L7) | Tạo hồ sơ liên kết với tài khoản mới trong cùng giao dịch đăng ký. |

## 5.3.16. Lớp PhienDangNhap

Thiết lập ngữ cảnh tài khoản và vai trò sau khi xác thực. Phiên có vòng đời gắn với lần đăng nhập.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| taiKhoan: TaiKhoan | TaiKhoan taiKhoan | Tài khoản đã xác thực gắn với phiên hiện tại. |
| vaiTro: VaiTro | VaiTro vaiTro | Vai trò dùng để mở chức năng phù hợp. Khi sử dụng chức năng, quyền được kiểm tra lại theo phiên và vai trò còn hiệu lực. |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `thietLapPhien(taiKhoan: TaiKhoan): PhienDangNhap` | `PhienDangNhap thietLapPhien(TaiKhoan taiKhoan)` · [PhienDangNhap.cs L8](../src/ClinicBooking.Domain/PhienDangNhap.cs#L8) | Trả phiên hợp lệ có ngữ cảnh tài khoản và vai trò để mở các chức năng phù hợp. |

## 5.3.17. Lớp LichLamViec

Tổng hợp quy tắc định kỳ, ca theo ngày và khung giờ để tra cứu, lập và điều chỉnh lịch làm việc của bác sĩ.

### Thuộc tính

| Thiết kế | Khai báo C# | Ý nghĩa |
| --- | --- | --- |
| Dữ liệu lịch được biểu diễn bởi QuyTacLich, MauLapTuan, CaTheoNgay và KhungGio. | — |  |

### Phương thức

| Thiết kế | Chữ ký C# | Ý nghĩa |
| --- | --- | --- |
| `layCaVaTrangThaiTheoNgay(bacSi: BacSi, ngay: Date): CaTheoNgay [0..*]` | `EntityRows<CaTheoNgay> layCaVaTrangThaiTheoNgay(BacSi bacSi, DateOnly ngay)` · [LichLamViec.cs L8](../src/ClinicBooking.Domain/LichLamViec.cs#L8) | Lấy các ca và trạng thái liên quan của bác sĩ trong ngày được chọn. |
| `layQuyTacVaCaTheoNgay(bacSi: BacSi, tuNgay: Date, denNgay: Date): QuyTacVaCa` | `QuyTacVaCa layQuyTacVaCaTheoNgay(BacSi bacSi, DateOnly tuNgay, DateOnly denNgay)` · [LichLamViec.cs L19](../src/ClinicBooking.Domain/LichLamViec.cs#L19) | Trả quy tắc lịch và các ca trong khoảng ngày. Mỗi ca cho biết trạng thái, quy tắc nguồn nếu có, cờ chỉnh riêng và các khung. Danh sách ca rỗng nếu khoảng ngày đã chọn chưa có ca. |
| `timKetQuaYeuCau(nguoiThucHien: TaiKhoan, maYeuCau: String): KetQuaApDungLich [0..1]` | `KetQuaApDungLich? timKetQuaYeuCau(TaiKhoan nguoiThucHien, string maYeuCau)` · [LichLamViec.cs L36](../src/ClinicBooking.Domain/LichLamViec.cs#L36) | Trả kết quả đã lưu theo người thực hiện và mã yêu cầu. Giá trị vắng mặt nghĩa là chưa tìm thấy kết quả thành công. |
| `lapPhuongAnTheoQuyUoc(bacSi: BacSi, duLieuLapLich: DuLieuLapLich): PhuongAnLich` | `PhuongAnLich lapPhuongAnTheoQuyUoc(BacSi bacSi, DuLieuLapLich duLieuLapLich)` · [LichLamViec.cs L38](../src/ClinicBooking.Domain/LichLamViec.cs#L38) | Lập phương án định kỳ hoặc bổ sung ca theo ngày theo BR02. Liệt kê quy tắc, ca, khung giờ và thay đổi dự kiến. Xác định khung bị ảnh hưởng để kiểm tra lịch hẹn theo BR09. |
| `kiemTraToanBoPhuongAn(phuongAn: PhuongAnLich): KetQuaThaoTac` | `KetQuaThaoTac kiemTraToanBoPhuongAn(PhuongAnLich phuongAn)` · [LichLamViec.cs L43](../src/ClinicBooking.Domain/LichLamViec.cs#L43) | Trả Hợp lệ hoặc nguyên nhân từ chối như ngày hoặc ca không hợp lệ, không có ca khớp, ca đã bắt đầu, trùng hoặc chồng lấn. Kèm ngày, ca hay khung xung đột khi xác định được. |
| `taoToanBoNeuConHopLe(phuongAn: PhuongAnLich, nguoiThucHien: TaiKhoan, maYeuCau: String): KetQuaApDungLich` | `KetQuaApDungLich taoToanBoNeuConHopLe(PhuongAnLich phuongAn, TaiKhoan nguoiThucHien, string maYeuCau)` · [LichLamViec.cs L45](../src/ClinicBooking.Domain/LichLamViec.cs#L45) | Kiểm tra lại toàn bộ phương án khi lưu. Khi thành công, cung cấp quy tắc, ca và khung đã lưu. Nếu cùng yêu cầu đã được lưu, trả lại kết quả trước đó. Nếu điều kiện đã thay đổi, nêu lý do và không lưu một phần. |
| `lapPhuongAnDinhKy(quyTac: QuyTacLich, ngayHieuLuc: Date, thayDoi: DuLieuSuaDinhKy): PhuongAnLich` | `PhuongAnLich lapPhuongAnDinhKy(QuyTacLich quyTac, DateOnly ngayHieuLuc, DuLieuSuaDinhKy thayDoi)` · [LichLamViec.cs L51](../src/ClinicBooking.Domain/LichLamViec.cs#L51) | Lập phương án thay đổi ca lặp và ngày kết thúc từ ngày hiệu lực. Giữ các ca trước mốc, ca đã đóng, ca chỉnh riêng và ca bổ sung theo BR09. |
| `lapPhuongAnMotNgay(ca: CaTheoNgay, thayDoi: DuLieuSuaCa): PhuongAnLich` | `PhuongAnLich lapPhuongAnMotNgay(CaTheoNgay ca, DuLieuSuaCa thayDoi)` · [LichLamViec.cs L53](../src/ClinicBooking.Domain/LichLamViec.cs#L53) | Lập phương án điều chỉnh riêng ca và khung giờ của ngày được chọn. Ca hoặc khung đã đóng được mở lại qua thao tác mở lại. |
| `lapPhuongAnGiaHan(quyTac: QuyTacLich, denNgayMoi: Date): PhuongAnLich` | `PhuongAnLich lapPhuongAnGiaHan(QuyTacLich quyTac, DateOnly denNgayMoi)` · [LichLamViec.cs L55](../src/ClinicBooking.Domain/LichLamViec.cs#L55) | Lập danh sách các ca còn thiếu sau ngày kết thúc cũ đến hết ngày mới. Giữ nguyên các ca đã có. |
| `lapPhuongAnMoLai(phamViMoLai: PhamViMoLai): PhuongAnLich` | `PhuongAnLich lapPhuongAnMoLai(PhamViMoLai phamViMoLai)` · [LichLamViec.cs L62](../src/ClinicBooking.Domain/LichLamViec.cs#L62) | Lập phương án mở lại ca hoặc khung được chọn. Nếu chọn một khung, khung phải thuộc ca đó. Giữ mã, giờ và lịch sử theo BR09. |
| `kiemTraPhamViTrangThaiVaChongLan(phuongAn: PhuongAnLich): KetQuaThaoTac` | `KetQuaThaoTac kiemTraPhamViTrangThaiVaChongLan(PhuongAnLich phuongAn)` · [LichLamViec.cs L64](../src/ClinicBooking.Domain/LichLamViec.cs#L64) | Trả Hợp lệ hoặc mã từ chối theo phạm vi, trạng thái và chồng lấn. Kèm ngày, ca hay khung liên quan khi xác định được. |
| `apDungToanBoNeuConHopLe(phuongAn: PhuongAnLich, nguoiThucHien: TaiKhoan): KetQuaApDungLich` | `KetQuaApDungLich apDungToanBoNeuConHopLe(PhuongAnLich phuongAn, TaiKhoan nguoiThucHien)` · [LichLamViec.cs L66](../src/ClinicBooking.Domain/LichLamViec.cs#L66) | Kiểm tra lại điều kiện và lưu toàn bộ phương án hợp lệ. Cung cấp lịch đã lưu hoặc lịch hiện tại nếu không có thay đổi. Nếu điều kiện thay đổi hoặc còn xung đột, nêu lý do và không lưu một phần. |
| `layCaKhungGioVaTrangThai(bacSi: BacSi, ngay: Date): CaVaKhung [0..*]` | `EntityRows<CaVaKhung> layCaKhungGioVaTrangThai(BacSi bacSi, DateOnly ngay)` · [LichLamViec.cs L31](../src/ClinicBooking.Domain/LichLamViec.cs#L31) | Trả từng ca có trong ngày cùng các khung và trạng thái hiện hành để người dùng chọn phạm vi đóng. |
| `kiemTraPhamViThoiDiemVaTrangThai(phamViDong: PhamViDong, thoiDiem: DateTime): KetQuaThaoTac` | `KetQuaThaoTac kiemTraPhamViThoiDiemVaTrangThai(PhamViDong phamViDong, DateTime thoiDiem)` · [LichLamViec.cs L68](../src/ClinicBooking.Domain/LichLamViec.cs#L68) | Kiểm tra ca hoặc khung trước khi đóng. Nếu chọn một khung, khung phải thuộc ca đã chọn. Trả kết quả hợp lệ hoặc lý do từ chối nếu phạm vi sai, ca hoặc khung đã đóng hay đã bắt đầu. |
| `dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng(phamViDong: PhamViDong, nguoiThucHien: TaiKhoan): KetQuaApDungLich` | `KetQuaApDungLich dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng(PhamViDong phamViDong, TaiKhoan nguoiThucHien)` · [LichLamViec.cs L73](../src/ClinicBooking.Domain/LichLamViec.cs#L73) | Kiểm tra lại điều kiện đóng, bao gồm lịch hẹn bị ảnh hưởng. Khi hợp lệ, đóng toàn bộ phạm vi và đánh dấu ca chỉnh riêng theo BR09. Cung cấp ca và khung sau khi đóng hoặc nêu lý do từ chối. |
| `kiemTraCaTheoNgayVaTrangThaiKhungGio(khungGio: KhungGio): TinhTrangKhungGio` | `TinhTrangKhungGio kiemTraCaTheoNgayVaTrangThaiKhungGio(KhungGio khungGio)` · [LichLamViec.cs L75](../src/ClinicBooking.Domain/LichLamViec.cs#L75) | Cung cấp ca chứa khung nếu có, trạng thái mở của ca và khung, cùng giờ bắt đầu của khung. Khung không khả dụng nếu thiếu ca, ca hoặc khung đã đóng, hoặc đã đến giờ bắt đầu. |

## Kiểu dữ liệu dùng trong chữ ký

| Kiểu | Dữ liệu C# |
| --- | --- |
| `CatalogEntry` | `string Id`, `string Name`, `string Text`, `bool Active`, `string Specialty` |
| `CatalogProposal` | `CatalogEntry Entry`, `string Snapshot`, `bool Create` |
| `CaVaKhung` | `CaTheoNgay Ca`, `IReadOnlyList<KhungGio> Khung` |
| `ChiTietLichHen` | `int Id`, `int Patient`, `string PatientName`, `string Doctor`, `KhungGio Slot`, `string Status`, `bool CanChange` |
| `DuLieuLapLich` | `string Doctor`, `ScheduleMode Mode`, `DateOnly Start`, `DateOnly End`, `string Shift`, `int Weekdays`, `int RuleId`, `int ShiftId`, `int? SlotId`, `string Reason`, `Guid RequestId`, `bool BothShifts` |
| `DuLieuSuaBacSi` | `CatalogProposal Proposal` |
| `DuLieuSuaCa` | `DuLieuLapLich Request` |
| `DuLieuSuaCaNhan` | `ThongTinLienHe Contact` |
| `DuLieuSuaChuyenKhoa` | `CatalogProposal Proposal` |
| `DuLieuSuaDinhKy` | `DuLieuLapLich Request` |
| `DuLieuSuaTaiKhoan` | `ThongTinQuanLyTaiKhoan Original`, `ThongTinQuanLyTaiKhoan Updated` |
| `HoSoCaNhan` | `int MaTaiKhoan`, `string TenHienThi`, `string? Email`, `string? SoDienThoai`, `string MaVaiTro`, `string? HoTen`, `DateTime? NgaySinh` |
| `KetQuaApDungLich` | `int Id`, `DuLieuLapLich Request`, `int? MaQuyTac`, `IReadOnlyList<CaVaKhung> CacCa`, `IReadOnlyList<int> CaDaBo` |
| `KetQuaCapNhatLich` | `int Appointment`, `int? Event`, `string Status` |
| `KetQuaDatLich` | `int Appointment`, `int? Event` |
| `KetQuaThaoTac` | `string Ma`, `string? MaDoiTuong`, `string? LyDo` |
| `KetQuaXacThuc` | `TaiKhoan? TaiKhoan`, `string? LyDo` |
| `KhoangNgay` | `DateOnly Start`, `DateOnly End` |
| `KhoangThoiGian` | `DateOnly? Start`, `DateOnly? End` |
| `NghiepVuXem` | `string? MaBacSi` |
| `NoiDungThongBao` | `string NoiDung`, `DateTime ThoiDiemTao`, `int MaLichHen` |
| `PhamViDong` | `DuLieuLapLich Request`, `PhuongAnLich? Plan` |
| `PhamViMoLai` | `DuLieuLapLich Request` |
| `PhamViTruyCap` | `string Role`, `int? Patient`, `string? Doctor` |
| `PhuongAnLich` | `DuLieuLapLich Request`, `string Stamp`, `string Description`, `int? PreviousResult`, `IReadOnlyList<PlannedShift> Additions` |
| `PlannedShift` | `DateOnly Day`, `string Shift`, `DateTime Start`, `DateTime End` |
| `QuyTacVaCa` | `DataTable Rules`, `DataTable Slots`, `string EmptyText` |
| `ScheduleMode` | Supplement, Recurring, ReplaceRule, Extend, Move, Reopen, Close |
| `ThongTinBacSi` | `CatalogEntry Entry` |
| `ThongTinBenhNhan` | `string Name`, `DateOnly? Birth` |
| `ThongTinCongKhaiBacSi` | `string MaBacSi`, `string HoTen`, `string MaChuyenKhoa`, `string? GioiThieu`, `bool DangHoatDong` |
| `ThongTinLienHe` | `string Name`, `string? Email`, `string? Phone`, `DateOnly? Birth` |
| `ThongTinQuanLyTaiKhoan` | `int Id`, `string Login`, `string Name`, `string Role`, `bool Active`, `string? Email`, `string? Phone`, `int? Patient`, `string? Doctor` |
| `ThongTinTaiKhoanMoi` | `string TenDangNhap`, `string MatKhau`, `ThongTinLienHe LienHe` |
| `TieuChiXemLich` | `DateOnly Start`, `DateOnly End`, `string Status` |
| `TinhTrangKhungGio` | `KhungGio? Khung`, `int? MaCa`, `bool CaMo`, `bool KhaDung`, `string? TenBacSi` |
| `TrangThaiLichHen` | DaXacNhan, DaHuy, DaTiepNhan, KhongDen |
| `TrangThaiVaGioKetThuc` | `ChiTietLichHen ChiTiet`, `string TrangThai`, `DateTime GioKetThuc` |
