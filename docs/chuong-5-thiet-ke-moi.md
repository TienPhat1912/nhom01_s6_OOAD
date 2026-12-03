# Chương 5. Thiết kế lớp theo biểu đồ tuần tự

Biểu đồ tuần tự UC01–UC28 xác định tám lớp nhận thông điệp. Chương này giữ tên phương thức và trách nhiệm của các lời gọi đó. Năm lớp nghiệp vụ bổ sung được sử dụng bên trong các phương thức hiện có. [Biểu đồ tuần tự Chương 4](../rules/references/S6_Nhom01_Lan04.docx) · [Đối chiếu từng thông điệp](chuong-4-doi-chieu-thiet-ke-moi.md)

## 5.1. Phạm vi và ký hiệu

Tám lớp tương ứng với lifeline `«entity»` gồm `TaiKhoan`, `BenhNhan`, `PhienDangNhap`, `ChuyenKhoa`, `BacSi`, `LichLamViec`, `LichHen` và `ThongBao`. `BenhNhan` là tên triển khai của lifeline `HoSoBenhNhan` ở Hình 11. Lớp này vừa biểu diễn hồ sơ vừa đảm nhiệm thao tác tạo hồ sơ trong UC01. Tên biến `benhNhan` trong UC14 có kiểu `BenhNhan`.

`Ma` là định danh nghiệp vụ. `Ngay`, `Gio` và `ThoiDiem` lần lượt biểu diễn ngày lịch, giờ trong ngày và mốc thời gian. `?` tương đương `[0..1]`. `[0..*]` là danh sách có thể rỗng. `KetQuaKiemTra` chứa kết quả đạt hoặc lý do từ chối. `KetQua<T>` chứa dữ liệu kiểu `T` khi thành công hoặc lý do từ chối khi thất bại. Các chữ ký làm rõ tham số và kiểu dữ liệu cho những lời gọi mà sơ đồ trình bày ở dạng rút gọn.

## 5.2. Sơ đồ lớp

```mermaid
classDiagram
    class TaiKhoan
    class BenhNhan
    class PhienDangNhap
    class ChuyenKhoa
    class BacSi
    class LichLamViec
    class LichHen
    class ThongBao
    class QuyTacLich
    class CaTheoNgay
    class KhungGio
    class SuKienLichHen
    class LichNhac

    TaiKhoan "1" -- "0..1" BenhNhan : hồ sơ ngay khi đăng ký
    TaiKhoan "0..1" -- "0..1" BacSi : tài khoản bác sĩ
    TaiKhoan "1" -- "0..*" PhienDangNhap : phiên
    ChuyenKhoa "1" -- "0..*" BacSi : chuyên khoa
    BacSi "1" -- "1" LichLamViec : phạm vi lịch
    LichLamViec "1" *-- "0..*" QuyTacLich : quy tắc
    LichLamViec "1" *-- "0..*" CaTheoNgay : ca thực tế
    QuyTacLich "0..1" -- "0..*" CaTheoNgay : quy tắc nguồn
    CaTheoNgay "1" *-- "1..*" KhungGio : khung khám
    BenhNhan "1" -- "0..*" LichHen : người khám
    KhungGio "1" -- "0..*" LichHen : khung hiện tại hoặc cuối
    LichHen "1" *-- "1..*" SuKienLichHen : lịch sử
    TaiKhoan "1" -- "0..*" SuKienLichHen : người thực hiện
    KhungGio "0..1" -- "0..*" SuKienLichHen : khung trước
    KhungGio "0..1" -- "0..*" SuKienLichHen : khung sau
    SuKienLichHen "1" -- "0..1" LichNhac : lần nhắc
    SuKienLichHen "1" -- "0..*" ThongBao : thông báo
```

Một bác sĩ có một phạm vi lịch với danh sách quy tắc và ca có thể rỗng. Mỗi quy tắc và ca thuộc một lịch. Ca bổ sung có thể để trống quy tắc nguồn. Ca sở hữu các khung của nó. Một khung có thể có nhiều lịch hẹn trong lịch sử, với tối đa một lịch ở trạng thái chiếm chỗ. Khi ngừng hoạt động hoặc hủy lịch, giữ các tham chiếu lịch sử theo BR07, BR09 và BR11. [Quy tắc nghiệp vụ](../rules/BUSINESS_RULES.md)

## 5.3. Đặc tả các lớp từ biểu đồ tuần tự

### 5.3.1. TaiKhoan

Chịu trách nhiệm về danh tính đăng nhập, thông tin liên hệ, vai trò hiện hành và trạng thái sử dụng tài khoản.

| Thuộc tính | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `maTaiKhoan` | `Ma` | Mã ổn định của tài khoản. |
| `tenDangNhap` | `Chuoi` | Tên đăng nhập duy nhất sau chuẩn hóa. |
| `matKhauBam`, `muoiBam` | `Chuoi`, `Chuoi` | Dữ liệu dùng để xác thực theo BR12. |
| `tenHienThi` | `Chuoi` | Tên hiển thị của người dùng. |
| `email`, `soDienThoai` | `Chuoi?`, `Chuoi?` | Thông tin liên hệ tùy chọn. |
| `vaiTro` | `VaiTro` | Vai trò hiện hành. |
| `dangHoatDong` | `Boolean` | Trạng thái cho phép sử dụng tài khoản. |
| `lichSuQuanTri` | `ThayDoiQuanTriTaiKhoan[0..*]` | Các lần cấp, cập nhật hoặc đổi quyền của tài khoản. |

| Phương thức | Trách nhiệm và kết quả |
| --- | --- |
| `kiemTraTonTai(tenDangNhap: Chuoi): Boolean` | Xác định tên đăng nhập đã tồn tại. |
| `taoTaiKhoan(duLieu: DuLieuDangKyTaiKhoan): KetQua<Ma>` | Tạo tài khoản bệnh nhân với mật khẩu đã băm và trả mã tài khoản mới. UC01 xác nhận thành công khi cả tài khoản và hồ sơ được lưu. |
| `xacThucVaKiemTraTrangThai(tenDangNhap: Chuoi, matKhau: Chuoi): KetQua<TaiKhoan>` | Phân biệt thông tin đăng nhập không khớp, tài khoản ngừng hoạt động và xác thực thành công. Khi thành công trả tài khoản và vai trò để thiết lập phiên. |
| `layHoSoCaNhan(nguoiThucHien: Ma): KetQua<ThongTinCaNhan>` | Lấy dữ liệu của chính tài khoản. |
| `capNhatThongTinCaNhan(nguoiThucHien: Ma, thongTin: ThongTinCaNhan): KetQua<ThongTinCaNhan>` | Cập nhật thông tin cá nhân trong phạm vi sở hữu. |
| `kiemTraMatKhauHienTai(nguoiThucHien: Ma, matKhauHienTai: Chuoi): Boolean` | Xác nhận mật khẩu hiện tại. |
| `doiThongTinXacThucAnToan(nguoiThucHien: Ma, matKhauHienTai: Chuoi, matKhauMoi: Chuoi): KetQuaKiemTra` | Kiểm tra lại mật khẩu hiện tại và lưu giá trị băm của mật khẩu mới nếu hợp lệ. |
| `xacDinhPhamViTheoVaiTro(nguoiThucHien: Ma, nghiepVu: Chuoi): KetQua<PhamViTruyCap>` | Xác định tập dữ liệu được truy cập theo vai trò, danh tính và UC đang gọi. |
| `kiemTraDangNhapDuyNhat(tenDangNhap: Chuoi, maTaiKhoanBoQua: Ma?): KetQuaKiemTra` | Kiểm tra tên đăng nhập có thể sử dụng. |
| `capTaiKhoanVaGanVaiTro(duLieu: DuLieuCapTaiKhoan, nguoiThucHien: Ma): KetQua<ThongTinQuanLyTaiKhoan>` | Kiểm tra quyền, tính duy nhất, vai trò và hồ sơ bác sĩ nếu cần. Ghi người cấp, thời điểm và trả tài khoản đã cấp, vai trò cùng hồ sơ liên kết. |
| `layThongTinQuanLyTaiKhoan(maTaiKhoan: Ma, nguoiThucHien: Ma): KetQua<ThongTinQuanLyTaiKhoan>` | Đọc bản hiện hành phục vụ quản trị. |
| `kiemTraTrungPhamViVaQuanTriCuoiCung(maTaiKhoan: Ma, deXuat: DuLieuCapNhatTaiKhoan, nguoiThucHien: Ma): KetQuaKiemTra` | Kiểm tra trùng tên, quyền thao tác và điều kiện giữ quản trị viên cuối cùng. |
| `capNhatNeuDuLieuVanHienHanh(maTaiKhoan: Ma, daXem: ThongTinQuanLyTaiKhoan, deXuat: DuLieuCapNhatTaiKhoan, nguoiThucHien: Ma): KetQua<ThongTinQuanLyTaiKhoan>` | Đối chiếu bản đã xem, kiểm tra lại trước ghi và lưu dấu vết thay đổi. |
| `layTaiKhoanVaVaiTro(maTaiKhoan: Ma, nguoiThucHien: Ma): KetQua<ThongTinQuanLyTaiKhoan>` | Lấy vai trò hiện hành cùng dữ liệu cần để xác nhận phân quyền. |
| `kiemTraQuanTriCuoiCungVaVaiTro(maTaiKhoan: Ma, vaiTroMoi: VaiTro, nguoiThucHien: Ma): KetQuaKiemTra` | Kiểm tra vai trò đích, phạm vi quản trị và quản trị viên cuối cùng. |
| `ganVaiTroVaGhiLichSu(daXem: ThongTinQuanLyTaiKhoan, vaiTroMoi: VaiTro, maBacSiLienKet: Ma?, nguoiThucHien: Ma): KetQua<ThongTinQuanLyTaiKhoan>` | Kiểm tra lại quyền và liên kết bác sĩ, sau đó lưu vai trò và lịch sử trong cùng lần ghi. |

### 5.3.2. BenhNhan

Đại diện hồ sơ bệnh nhân dùng để đặt lịch và xác định quyền sở hữu lịch hẹn.

| Thuộc tính | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `maBenhNhan` | `Ma` | Mã hồ sơ bệnh nhân. |
| `maTaiKhoan` | `Ma` | Tài khoản duy nhất gắn với hồ sơ. |
| `hoTen` | `Chuoi` | Họ tên người khám. |
| `ngaySinh` | `Ngay?` | Ngày sinh nếu được cung cấp. |

| Phương thức | Trách nhiệm và kết quả |
| --- | --- |
| `{static} taoHoSoBenhNhan(maTaiKhoan: Ma, thongTin: ThongTinBenhNhan): KetQua<Ma>` | Tạo hồ sơ liên kết với tài khoản vừa lập và trả mã hồ sơ. Thành công của đăng ký bao gồm cả hai bản ghi theo BR01. |

### 5.3.3. PhienDangNhap

Biểu diễn ngữ cảnh đăng nhập sau khi tài khoản được xác thực. Vai trò và trạng thái tài khoản hiện hành được kiểm tra lại khi thao tác nghiệp vụ yêu cầu quyền.

| Thuộc tính | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `maPhien` | `Ma` | Định danh của phiên. |
| `maTaiKhoan` | `Ma` | Tài khoản đã xác thực. |
| `vaiTro` | `VaiTro` | Vai trò ghi nhận tại thời điểm thiết lập. |
| `phamVi` | `PhamViTruyCap` | Phạm vi ban đầu trả cùng phiên sau khi đăng nhập. |
| `batDau`, `hetHan` | `ThoiDiem`, `ThoiDiem` | Mốc thiết lập và hết hiệu lực. |

| Phương thức | Trách nhiệm và kết quả |
| --- | --- |
| `{static} thietLapPhien(taiKhoan: TaiKhoan): KetQua<PhienDangNhap>` | Thiết lập phiên có thời hạn và phạm vi ban đầu từ tài khoản đã xác thực và còn hoạt động. |

### 5.3.4. ChuyenKhoa

Quản lý thông tin chuyên khoa và tác động của việc cập nhật chuyên khoa đến lịch làm việc.

| Thuộc tính | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `maChuyenKhoa`, `tenChuyenKhoa` | `Ma`, `Chuoi` | Mã duy nhất và tên hiển thị của chuyên khoa. |
| `moTa` | `Chuoi?` | Nội dung giới thiệu. |
| `dangHoatDong` | `Boolean` | Trạng thái cho phép chọn cho nghiệp vụ khám. |
| `lichSuCapNhat` | `DauVetCapNhat[0..*]` | Các lần tạo hoặc cập nhật và người thực hiện. |

| Phương thức | Trách nhiệm và kết quả |
| --- | --- |
| `layChuyenKhoaHoatDong(): ChuyenKhoa[0..*]` | Liệt kê chuyên khoa đang hoạt động. |
| `timChuyenKhoaHoatDong(tuKhoa: Chuoi): ChuyenKhoa[0..*]` | Lọc các chuyên khoa hoạt động theo điều kiện tìm. |
| `kiemTraTrangThaiHienTai(maChuyenKhoa: Ma): KetQuaKiemTra` | Đọc lại trạng thái khi chọn. |
| `kiemTraHoatDong(maChuyenKhoa: Ma): KetQuaKiemTra` | Xác nhận khoa của bác sĩ còn hoạt động. |
| `layThongTinChuyenKhoa(maChuyenKhoa: Ma): KetQua<ThongTinChuyenKhoa>` | Trả dữ liệu công khai của khoa. |
| `kiemTraChuyenKhoaHoatDong(maChuyenKhoa: Ma): KetQuaKiemTra` | Kiểm tra khoa hợp lệ trước khi tạo hồ sơ bác sĩ. |
| `kiemTraMaChuyenKhoaDuyNhat(maChuyenKhoa: Ma): KetQuaKiemTra` | Kiểm tra mã chưa được sử dụng. |
| `taoChuyenKhoa(maChuyenKhoa: Ma, thongTin: DuLieuChuyenKhoa, nguoiThucHien: Ma): KetQua<ChuyenKhoa>` | Kiểm tra lại mã và quyền, tạo khoa và ghi dấu vết. |
| `layThongTinHienTai(maChuyenKhoa: Ma, nguoiThucHien: Ma): KetQua<ThongTinChuyenKhoa>` | Trả bản đang lưu phục vụ cập nhật. |
| `xacDinhQuyTacVaCaTheoNgayTheoKhoa(maChuyenKhoa: Ma, thoiDiem: ThoiDiem): LichLamViec[0..*]` | Trả phần quy tắc và ca có liên quan đến đánh giá tác động. |
| `xacDinhBacSiLienQuan(maChuyenKhoa: Ma): BacSi[0..*]` | Liệt kê các bác sĩ có liên kết với khoa. |
| `capNhatVaNgungSinhCaNeuNgungHoatDong(daXem: ThongTinChuyenKhoa, deXuat: DuLieuChuyenKhoa, nguoiThucHien: Ma): KetQua<ChuyenKhoa>` | Kiểm tra lại bản đã xem và lịch bị ảnh hưởng. Lưu thay đổi và ngừng sinh ca liên quan nếu khoa ngừng hoạt động, theo BR09 và BR11. |

### 5.3.5. BacSi

Đại diện hồ sơ bác sĩ, chuyên khoa, liên kết tài khoản và thông tin công khai.

| Thuộc tính | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `maBacSi`, `hoTen` | `Ma`, `Chuoi` | Mã duy nhất và tên bác sĩ. |
| `maChuyenKhoa` | `Ma` | Chuyên khoa hiện hành. |
| `maTaiKhoan` | `Ma?` | Tài khoản nội bộ tương ứng nếu đã liên kết. |
| `gioiThieu` | `Chuoi?` | Nội dung giới thiệu công khai nếu có. |
| `dangHoatDong` | `Boolean` | Trạng thái tham gia khám. |
| `lichSuCapNhat` | `DauVetCapNhat[0..*]` | Người và thời điểm thực hiện thay đổi. |

| Phương thức | Trách nhiệm và kết quả |
| --- | --- |
| `layBacSiHoatDong(): BacSi[0..*]` | Liệt kê bác sĩ đang hoạt động thuộc khoa đang hoạt động. |
| `timBacSiTheoChuyenKhoa(maChuyenKhoa: Ma?, tuKhoa: Chuoi?): BacSi[0..*]` | Lọc danh sách tra cứu. |
| `layTrangThaiHienTai(maBacSi: Ma): KetQua<Boolean>` | Trả trạng thái mới nhất của hồ sơ đã chọn. |
| `layThongTinCongKhai(maBacSi: Ma): KetQua<ThongTinBacSiCongKhai>` | Trả họ tên, khoa và phần giới thiệu được công bố nếu có. |
| `kiemTraBacSiVaChuyenKhoaHoatDong(maBacSi: Ma): KetQuaKiemTra` | Kiểm tra trạng thái bác sĩ và khoa khi tạo lịch làm việc. |
| `kiemTraHoatDongBacSiVaKhoa(maBacSi: Ma): KetQua<TrangThaiBacSiVaKhoa>` | Trả trạng thái của bác sĩ và chuyên khoa để xét điều kiện đặt. |
| `kiemTraHoSoBacSiVaLienKetTaiKhoan(maBacSi: Ma): KetQuaKiemTra` | Xác nhận hồ sơ tồn tại và còn khả dụng để cấp tài khoản bác sĩ. |
| `kiemTraHoSoBacSiTuongUng(maBacSi: Ma, maTaiKhoan: Ma): KetQuaKiemTra` | Xác nhận hồ sơ có thể liên kết với tài khoản đang phân quyền. |
| `kiemTraMaBacSiDuyNhat(maBacSi: Ma): KetQuaKiemTra` | Kiểm tra mã chưa được sử dụng. |
| `taoHoSoBacSi(maBacSi: Ma, thongTin: DuLieuBacSi, nguoiThucHien: Ma): KetQua<BacSi>` | Kiểm tra lại mã, khoa và quyền, sau đó tạo hồ sơ. |
| `layThongTinHoSoHienTai(maBacSi: Ma, nguoiThucHien: Ma): KetQua<ThongTinBacSi>` | Trả bản đang lưu phục vụ cập nhật. |
| `kiemTraThongTinVaChuyenKhoa(thongTin: DuLieuBacSi): KetQuaKiemTra` | Kiểm tra hồ sơ đề xuất và hiệu lực của khoa được chọn. |
| `xacDinhQuyTacVaCaTheoNgayLienQuan(maBacSi: Ma, thoiDiem: ThoiDiem): KetQua<LichLamViec>` | Trả phần quy tắc và ca liên quan đến đánh giá tác động. |
| `capNhatVaNgungSinhCaNeuNgungHoatDong(daXem: ThongTinBacSi, deXuat: DuLieuBacSi, nguoiThucHien: Ma): KetQua<BacSi>` | Kiểm tra lại bản đã xem và lịch bị ảnh hưởng. Lưu thay đổi và ngừng sinh ca nếu bác sĩ ngừng hoạt động, theo BR09 và BR11. |

### 5.3.6. LichLamViec

Quản lý quy tắc định kỳ, ca theo ngày và khung giờ trong phạm vi một bác sĩ. Ca bổ sung có thể tồn tại ngoài kỳ định kỳ. Mở lại giữ mã, thời gian và lịch sử. Đóng một khung hoặc sửa một ngày đánh dấu ca chỉnh riêng.

| Thuộc tính | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `maBacSi` | `Ma` | Xác định phạm vi lịch làm việc. |
| `quyTacLich` | `QuyTacLich[0..*]` | Quy tắc, ngày áp dụng và mẫu lặp theo thứ/ca. |
| `caTheoNgay` | `CaTheoNgay[0..*]` | Ca thực tế theo từng ngày và các khung giờ của ca. |
| `lichSuApDung` | `LanApDungLich[0..*]` | Mã yêu cầu, người thực hiện, thời điểm và kết quả đã ghi nhận. |

| Phương thức | Trách nhiệm và kết quả |
| --- | --- |
| `layCaVaTrangThaiTheoNgay(maBacSi: Ma, ngay: Ngay): DuLieuCa[0..*]` | Trả các ca và trạng thái theo ngày. Lịch đang chiếm khung được truy vấn qua `LichHen`. |
| `layQuyTacVaCaTheoNgay(maBacSi: Ma, tuNgay: Ngay, denNgay: Ngay): KetQua<DuLieuLichTheoKhoang>` | Trả quy tắc giao với khoảng chọn và các ca trong khoảng, kể cả ca bổ sung. Phân biệt kết quả rỗng theo các nhánh xem lịch. |
| `timKetQuaYeuCau(nguoiThucHien: Ma, maYeuCau: Ma): LichDaApDung?` | Tìm kết quả của yêu cầu đã thực hiện thành công. |
| `lapPhuongAnTheoQuyUoc(maBacSi: Ma, yeuCau: YeuCauLapLich): KetQua<PhuongAnLich>` | Lập phương án định kỳ hoặc bổ sung ca theo BR02 để xem trước. |
| `kiemTraToanBoPhuongAn(phuongAn: PhuongAnLich, hienTai: ThoiDiem): KetQuaKiemTra` | Kiểm tra phạm vi, mốc thời gian, ca trùng, ca đóng và chồng lấn. |
| `taoToanBoNeuConHopLe(phuongAn: PhuongAnLich, nguoiThucHien: Ma, maYeuCau: Ma): KetQua<LichDaApDung>` | Kiểm tra lại khi xác nhận và lưu toàn bộ nếu hợp lệ. Cùng yêu cầu đã thành công trả lại kết quả đã lưu. |
| `lapPhuongAnDinhKy(maQuyTac: Ma, ngayHieuLuc: Ngay, ketThucMoi: Ngay, mauLapMoi: MauLap[1..*]): KetQua<PhuongAnLich>` | Lập phần thay đổi từ ngày hiệu lực, giữ các ca được bảo toàn theo BR09. |
| `lapPhuongAnMotNgay(maCaNgay: Ma, gioMoi: KhoangGio): KetQua<PhuongAnLich>` | Lập thay đổi giờ ca và khung của ngày được chọn. Kiểm tra lịch chiếm chỗ và tham chiếu lịch sử trước khi áp dụng. Đánh dấu chỉnh riêng khi ghi. |
| `lapPhuongAnGiaHan(maQuyTac: Ma, denNgayMoi: Ngay): KetQua<PhuongAnLich>` | Chỉ sinh các ca thiếu từ sau ngày kết thúc cũ tới ngày kết thúc mới. |
| `lapPhuongAnMoLai(phamVi: PhamViCa, lyDo: Chuoi): KetQua<PhuongAnLich>` | Chuẩn bị mở lại đúng ca hoặc khung đã chọn, giữ mã, giờ và cờ chỉnh riêng. |
| `kiemTraPhamViTrangThaiVaChongLan(phuongAn: PhuongAnLich, hienTai: ThoiDiem): KetQuaKiemTra` | Xác định điều kiện thời điểm, phạm vi và trạng thái có cho phép áp dụng hay không. |
| `apDungToanBoNeuConHopLe(phuongAn: PhuongAnLich, nguoiThucHien: Ma, maYeuCau: Ma): KetQua<LichDaApDung>` | Đọc lại dữ liệu và lịch hẹn bị tác động ngay khi xác nhận. Lưu trọn phương án hợp lệ hoặc giữ dữ liệu hiện hành. |
| `layCaKhungGioVaTrangThai(maBacSi: Ma, ngay: Ngay): DuLieuCa[0..*]` | Trả ca và khung kèm trạng thái phục vụ chọn phạm vi đóng. |
| `kiemTraPhamViThoiDiemVaTrangThai(phamVi: PhamViCa, hienTai: ThoiDiem): KetQuaKiemTra` | Kiểm tra khung thuộc đúng ca, trạng thái hiện tại và thời điểm bắt đầu. |
| `dongToanBoNeuConHopLeVaGhiNhanCaChinhRieng(phamVi: PhamViCa, lyDo: Chuoi, nguoiThucHien: Ma, maYeuCau: Ma): KetQua<LichDaApDung>` | Kiểm tra lại dữ liệu và lịch đang chiếm chỗ, đóng toàn phạm vi nếu hợp lệ và đánh dấu ca chỉnh riêng. |
| `kiemTraCaTheoNgayVaTrangThaiKhungGio(maKhungGio: Ma): ThongTinKhungDat?` | Trả ca chứa khung, trạng thái mở của ca và khung cùng giờ bắt đầu để Control xét điều kiện. Trả trống khi khung không tồn tại hoặc không thuộc ca hợp lệ. |

### 5.3.7. LichHen

Đại diện một lần khám của bệnh nhân ở khung giờ đã chọn. Quản lý trạng thái hiện hành, lịch sử và điều kiện chiếm chỗ.

| Thuộc tính | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `maLichHen` | `Ma` | Mã giữ nguyên khi đổi hoặc hủy lịch. |
| `maBenhNhan` | `Ma` | Bệnh nhân sở hữu lịch hẹn. |
| `maKhungGio` | `Ma` | Khung hiện tại. Lịch đã hủy vẫn giữ mã khung cuối. |
| `trangThai` | `TrangThaiLichHen` | Trạng thái hiện hành. Đã xác nhận và Đã tiếp nhận chiếm khung. |
| `lichSuThayDoi` | `SuKienLichHen[1..*]` | Các lần đặt, đổi, hủy, tiếp nhận và ghi nhận Không đến. |
| `lichSuNhac` | `LichNhac[0..*]` | Lịch sử các lần nhắc đã lên lịch, kể cả lần đã ngừng hoặc đã tạo thông báo. |
| `/nhacLichHienTai` | `LichNhac?` | Thuộc tính suy ra từ lần nhắc chưa xử lý gắn với lần đặt hoặc đổi gần nhất. |

| Phương thức | Trách nhiệm và kết quả |
| --- | --- |
| `layLichHenConHieuLuc(maKhungGio: Ma[0..*]): ThongTinLichHen[0..*]` | Trả lịch đang chiếm các khung được xem. |
| `layLichHenLienQuan(maKhungGio: Ma[0..*]): AnhHuongLichHen[0..*]` | Đọc lịch hiện hành và các tham chiếu lịch sử trong phạm vi điều chỉnh. |
| `xacDinhLichBiAnhHuong(phuongAn: PhuongAnLich): AnhHuongLichHen[0..*]` | Phân biệt lịch đang chiếm chỗ và tham chiếu lịch sử bị tác động khi sửa hoặc xóa khung. |
| `layLichDangChiemTrongPhamVi(phamVi: PhamViCa): ThongTinLichHen[0..*]` | Tìm các lịch Đã xác nhận hoặc Đã tiếp nhận sẽ cản thao tác đóng. |
| `timKetQuaYeuCauDat(nguoiThucHien: Ma, maYeuCau: Ma): ThayDoiLichDaGhi?` | Tìm kết quả đặt đã ghi của cùng yêu cầu trước khi thử chiếm chỗ. |
| `datLichVaChiemChoNeuConHopLe(maBenhNhan: Ma, maKhungGio: Ma, nguoiThucHien: Ma, maYeuCau: Ma): KetQua<ThayDoiLichDaGhi>` | Kiểm tra lại UC14 và quyền. Tạo một lịch Đã xác nhận và ghi lần đặt khi hợp lệ. |
| `kiemTraLichDangChiemKhungGio(maKhungGio: Ma, maLichLoaiTru: Ma?): Boolean` | Trả đúng nếu khung đang bị một lịch có hiệu lực khác chiếm. |
| `kiemTraGiaoNhau(benhNhan: BenhNhan, khungGio: KhungGio, maLichLoaiTru: Ma?): Boolean` | Trả đúng nếu bệnh nhân có lịch còn hiệu lực giao giờ, kể cả khác bác sĩ. Đổi lịch loại trừ chính lịch đang đổi. |
| `timLichTheoPhamViVaTieuChi(phamVi: PhamViTruyCap, tieuChi: TieuChiLichHen): KetQua<DanhSachLichHen>` | Lọc theo phạm vi tài khoản và điều kiện tìm kiếm. |
| `layChiTietVaTrangThaiHienTai(maLichHen: Ma, phamVi: PhamViTruyCap): KetQua<ThongTinLichHen>` | Trả dữ liệu hiện hành nếu người gọi có quyền xem. |
| `timLichTrongPhamViCongViec(nguoiThucHien: Ma, tieuChi: TieuChiLichHen): KetQua<DanhSachLichHen>` | Trả các lịch nhân viên có quyền tra cứu để đối chiếu và chọn đúng bệnh nhân, bác sĩ, giờ khám. |
| `layLichDeKiemTraQuyen(maLichHen: Ma, nguoiThucHien: Ma): KetQua<ThongTinLichHen>` | Lấy thông tin hiện tại để kiểm tra quyền, trạng thái và mốc giờ của lịch. |
| `doiLichChuyenChoVaGhiLichSuNeuHopLe(maLichHen: Ma, maKhungGioMoi: Ma, lyDo: Chuoi?, nguoiThucHien: Ma, maYeuCau: Ma): KetQua<ThayDoiLichDaGhi>` | Kiểm tra BR06 và UC14 khi ghi. Giữ mã lịch, chuyển chỗ và ghi cả khung cũ lẫn khung mới. Chọn lại khung hiện tại trả kết quả giữ nguyên. |
| `huyNeuDuQuyenVaBR06(maLichHen: Ma, lyDo: Chuoi?, nguoiThucHien: Ma, maYeuCau: Ma): KetQua<ThayDoiLichDaGhi>` | Hủy khi đủ điều kiện, giữ lịch sử và trả kết quả hiện có khi lịch đã hủy. Nhân viên hỗ trợ phải cung cấp lý do. |
| `layLichVaTrangThaiHienTai(maLichHen: Ma, nguoiThucHien: Ma): KetQua<ThongTinLichHen>` | Đọc dữ liệu phục vụ đối chiếu tiếp nhận. |
| `tiepNhanNeuVanDuDieuKien(maLichHen: Ma, maBenhNhanDoiChieu: Ma, nguoiThucHien: Ma, hienTai: ThoiDiem): KetQua<ThayDoiLichDaGhi>` | Kiểm tra lại danh tính, quyền, ngày khám, giờ kết thúc và trạng thái. Trả kết quả hiện có nếu đã tiếp nhận. |
| `layTrangThaiVaGioKetThuc(maLichHen: Ma, nguoiThucHien: Ma): KetQua<TrangThaiVaGioKetThuc>` | Trả trạng thái và mốc kết thúc để đối chiếu trước khi ghi Không đến. |
| `ghiKhongDenNeuVanDuDieuKien(maLichHen: Ma, nguoiThucHien: Ma, hienTai: ThoiDiem): KetQua<ThayDoiLichDaGhi>` | Ghi Không đến khi đã tới giờ kết thúc và lịch vẫn Đã xác nhận. Trả kết quả hiện có nếu đã ghi Không đến. |
| `xacDinhLichBiAnhHuongBoiBacSi(maBacSi: Ma, thoiDiem: ThoiDiem): AnhHuongLichHen[0..*]` | Tìm các lịch hoặc tham chiếu lịch sử liên quan khi thay đổi hồ sơ bác sĩ. |
| `xacDinhLichBiAnhHuongBoiChuyenKhoa(maChuyenKhoa: Ma, thoiDiem: ThoiDiem): AnhHuongLichHen[0..*]` | Tìm các lịch hoặc tham chiếu lịch sử liên quan khi thay đổi chuyên khoa. |

### 5.3.8. ThongBao

Đại diện nội dung thông báo nội bộ. Nội dung phản ánh lần phát sinh tương ứng. Khi mở lịch từ thông báo, trạng thái hiện tại được lấy từ `LichHen`.

| Thuộc tính | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `maThongBao` | `Ma` | Mã của thông báo đã tạo. |
| `maLichHen` | `Ma` | Lịch hẹn liên quan. |
| `maThayDoi` | `Ma` | Mục trong `lichSuThayDoi` làm căn cứ tạo thông báo. Thông báo nhắc trỏ tới lần đặt hoặc đổi tương ứng. |
| `loaiThongBao` | `LoaiThongBao` | Loại xác nhận, đổi, hủy hoặc nhắc. |
| `noiDung` | `Chuoi` | Nội dung tại thời điểm phát sinh. |
| `thoiDiemTao` | `ThoiDiem` | Mốc tạo thông báo. |

| Phương thức | Trách nhiệm và kết quả |
| --- | --- |
| `taoXacNhanVaLapNhacTheoBR10(thayDoi: ThayDoiLichDaGhi): KetQua<ThongBaoVaLichNhac>` | Tạo thông báo xác nhận gắn với sự kiện đặt và lập lần nhắc nếu còn đủ thời gian. Trả thông báo và dữ liệu lần nhắc đã xử lý. |
| `taoThongBaoDoiVaCapNhatNhac(thayDoi: ThayDoiLichDaGhi): KetQua<ThongBaoVaLichNhac>` | Tạo thông báo đổi lịch, ngừng lần nhắc cũ còn chờ và lập lần nhắc mới nếu đủ điều kiện. |
| `taoThongBaoHuyVaBoNhacChuaGui(thayDoi: ThayDoiLichDaGhi): KetQua<ThongBaoVaLichNhac>` | Tạo thông báo hủy và ngừng lần nhắc chưa xử lý. |
| `layThongBaoTheoChuSoHuuVaThoiGian(maTaiKhoan: Ma, tuNgay: Ngay?, denNgay: Ngay?): KetQua<DanhSachThongBao>` | Lọc hộp thư của bệnh nhân theo khoảng thời gian tùy chọn. |
| `layThongTinChuSoHuu(maThongBao: Ma): Ma?` | Xác định tài khoản sở hữu thông báo để thực hiện bước kiểm tra quyền nội bộ. |
| `layNoiDungVaThoiDiemTao(maThongBao: Ma, maTaiKhoan: Ma): KetQua<ChiTietThongBao>` | Kiểm tra quyền sở hữu và trả nội dung, thời điểm tạo cùng mã lịch liên quan. |

## 5.4. Các lớp nghiệp vụ bổ sung

Các lớp này có định danh hoặc trạng thái cần quản lý riêng. Những phương thức trong mục 5.3 giữ trách nhiệm nhận lời gọi từ Chương 4 và sử dụng các lớp thành phần trong lúc xử lý.

### 5.4.1. QuyTacLich

- **Thuộc tính.** `maQuyTac: Ma`, `tuNgay: Ngay`, `denNgay: Ngay`, `dangApDung: Boolean`, `mauLap: MauLap[1..*]`.
- **Phương thức.** `lietKeNgayVaCa(tuNgay: Ngay, denNgay: Ngay): NgayVaCa[0..*]` xác định các ngày và ca khớp mẫu. `giaHan(denNgayMoi: Ngay): KetQuaKiemTra` mở rộng ngày cuối. `ketThucTu(ngayHieuLuc: Ngay): KetQuaKiemTra` kết thúc kỳ cũ vào ngày trước mốc mới hoặc đánh dấu ngừng áp dụng khi thay toàn bộ. `ngungApDung(): KetQuaKiemTra` dừng sinh ca mới khi bác sĩ hoặc khoa ngừng hoạt động.
- **Nơi sử dụng.** `LichLamViec` dùng quy tắc khi tạo, điều chỉnh, gia hạn và giữ tham chiếu nguồn cho các ca đã sinh.

### 5.4.2. CaTheoNgay

- **Thuộc tính.** `maCaNgay: Ma`, `maQuyTacNguon: Ma?`, `ngayLamViec: Ngay`, `ca: Chuoi`, `gioCa: KhoangGio`, `dangMo: Boolean`, `daChinhRieng: Boolean`, `khungGio: KhungGio[1..*]`.
- **Phương thức.** `taoCa(ngayVaCa: NgayVaCa, maQuyTacNguon: Ma?): KetQua<CaTheoNgay>` tạo ca chuẩn cùng 12 khung. `apDungThayDoiKhung(gioMoi: KhoangGio, thayDoiKhung: ThayDoiDuKien<DuLieuKhung>[0..*]): KetQuaKiemTra` cập nhật giờ và các khung theo phương án đã được kiểm tra toàn bộ. `doiTrangThai(dangMo: Boolean): KetQuaKiemTra` đổi trạng thái ca. `ghiNhanChinhRieng(): KetQuaKiemTra` ghi nhận dấu bảo toàn khi sửa riêng hoặc đóng khung.
- **Nơi sử dụng.** `LichLamViec` cập nhật đúng ca đã xác nhận và giữ ca được bảo toàn khi sửa định kỳ.

### 5.4.3. KhungGio

- **Thuộc tính.** `maKhungGio: Ma`, `gioKhung: KhoangGio`, `dangMo: Boolean`.
- **Phương thức.** `kiemTraMoVaChuaBatDau(hienTai: ThoiDiem): KetQuaKiemTra` đọc điều kiện riêng của khung. `doiTrangThai(dangMo: Boolean): KetQuaKiemTra` đổi trạng thái sau khi phạm vi và lịch bị ảnh hưởng đã được kiểm tra. Khi mở lại, giữ mã, giờ và lịch sử.
- **Nơi sử dụng.** `LichLamViec` quản lý khung trong ca. `LichHen` dùng khung để kiểm tra chiếm chỗ và giao giờ. Trạng thái chiếm chỗ suy từ lịch hẹn hiện hành.

### 5.4.4. SuKienLichHen

- **Thuộc tính.** `maThayDoi: Ma`, `maLichHen: Ma`, `duLieu: ThayDoiLichHen`. Dữ liệu ghi người thực hiện, loại thao tác, thời điểm, trạng thái và khung trước/sau.
- **Phương thức.** `ghiNhan(maLichHen: Ma, thayDoi: ThayDoiLichHen): KetQua<SuKienLichHen>` ghi nhận một sự kiện bất biến theo đúng loại thay đổi. Lần đặt chưa có trạng thái trước, lần hủy giữ khung trước và để trống khung sau.
- **Nơi sử dụng.** `LichHen` ghi sự kiện theo thao tác đã thực hiện. `ThongBao` và `LichNhac` liên kết đúng sự kiện qua `maThayDoi`.

### 5.4.5. LichNhac

- **Thuộc tính.** `maThayDoiDatHoacDoi: Ma`, `thoiDiemNhac: ThoiDiem`, `trangThai: TrangThaiNhac`.
- **Phương thức.** `lapNeuConDuThoiGian(thayDoi: SuKienLichHen, batDauKham: ThoiDiem, hienTai: ThoiDiem): LichNhac?` lập một lần nhắc nếu đủ thời gian. `ngungNeuDangCho(): Boolean` ngừng lần nhắc chưa xử lý. `kiemTraDenHan(hienTai: ThoiDiem): KetQuaKiemTra` kiểm tra lần nhắc đang chờ và đã đến mốc. `danhDauDaTaoThongBao(): KetQuaKiemTra` cập nhật cùng lần ghi thông báo nhắc.
- **Nơi sử dụng.** Các phương thức `ThongBao` hiện có cập nhật lần nhắc khi đặt, đổi hoặc hủy. Xử lý nền đối chiếu thêm lịch hẹn và sự kiện đặt hoặc đổi mới nhất khi nhắc đến hạn.

## 5.5. Cấu trúc dữ liệu của thuộc tính và phương thức

Các kiểu sau đặc tả dữ liệu trao đổi, giá trị và bản đọc dùng trong các phương thức.

### Kiểu liệt kê

| Kiểu | Giá trị |
| --- | --- |
| `VaiTro` | Bệnh nhân, Bác sĩ, Nhân viên, Quản trị viên. |
| `TrangThaiLichHen` | Đã xác nhận, Đã tiếp nhận, Đã hủy, Không đến. |
| `LoaiThayDoiLich` | Đặt, Đổi, Hủy, Tiếp nhận, Ghi Không đến. |
| `TrangThaiNhac` | Chờ, Đã tạo thông báo, Đã ngừng. |
| `LoaiThongBao` | Xác nhận, Đổi lịch, Hủy lịch, Nhắc khám. |

### Dữ liệu tài khoản, hồ sơ và danh mục

| Kiểu | Thành phần |
| --- | --- |
| `ThongTinCaNhan` | `tenHienThi: Chuoi`, `email: Chuoi?`, `soDienThoai: Chuoi?`. |
| `ThongTinBenhNhan` | `hoTen: Chuoi`, `ngaySinh: Ngay?`. |
| `DuLieuDangKyTaiKhoan` | `tenDangNhap: Chuoi`, `matKhau: Chuoi`, `thongTinCaNhan: ThongTinCaNhan`. Mật khẩu đầu vào chỉ dùng để xác thực hoặc băm. |
| `DuLieuCapTaiKhoan` | `thongTinDangKy: DuLieuDangKyTaiKhoan`, `vaiTro: VaiTro`, `maBacSiLienKet: Ma?`. |
| `ThongTinQuanLyTaiKhoan` | `maTaiKhoan: Ma`, `tenDangNhap: Chuoi`, `thongTinCaNhan: ThongTinCaNhan`, `vaiTro: VaiTro`, `dangHoatDong: Boolean`, `maBacSiLienKet: Ma?`. Dùng làm bản đã xem khi xác nhận cập nhật. |
| `DuLieuCapNhatTaiKhoan` | `tenDangNhap: Chuoi`, `thongTinCaNhan: ThongTinCaNhan`, `dangHoatDong: Boolean`. Quyền được đổi qua UC24. |
| `PhamViTruyCap` | `maTaiKhoan: Ma`, `vaiTro: VaiTro`, `maBenhNhan: Ma?`, `maBacSi: Ma?`. Quyền đọc và ghi được suy theo UC và liên kết tài khoản. |
| `DauVetCapNhat` | `nguoiThucHien: Ma`, `thoiDiem: ThoiDiem`, `thaoTac: Chuoi`. |
| `ThayDoiQuanTriTaiKhoan` | `dauVet: DauVetCapNhat`, `vaiTroTruoc: VaiTro?`, `vaiTroSau: VaiTro?`. Hai trường vai trò áp dụng khi cấp hoặc phân quyền. |
| `DuLieuChuyenKhoa` | `tenChuyenKhoa: Chuoi`, `moTa: Chuoi?`, `dangHoatDong: Boolean`. |
| `ThongTinChuyenKhoa` | `maChuyenKhoa: Ma`, `duLieu: DuLieuChuyenKhoa`. |
| `DuLieuBacSi` | `hoTen: Chuoi`, `maChuyenKhoa: Ma`, `gioiThieu: Chuoi?`, `dangHoatDong: Boolean`. |
| `ThongTinBacSi` | `maBacSi: Ma`, `duLieu: DuLieuBacSi`, `maTaiKhoan: Ma?`. |
| `TrangThaiBacSiVaKhoa` | `bacSiHoatDong: Boolean`, `chuyenKhoaHoatDong: Boolean`. |
| `ThongTinBacSiCongKhai` | `maBacSi: Ma`, `hoTen: Chuoi`, `maChuyenKhoa: Ma`, `gioiThieu: Chuoi?`. |

### Dữ liệu lịch làm việc

| Kiểu | Thành phần |
| --- | --- |
| `KhoangGio` | `batDau: Gio`, `ketThuc: Gio`. |
| `NgayVaCa` | `ngay: Ngay`, `ca: Chuoi`. |
| `MauLap` | `thuTrongTuan: SoNguyen` từ 1 tới 7, `ca: Chuoi` với giá trị Sáng hoặc Chiều. |
| `DuLieuQuyTac` | `maQuyTac: Ma`, `tuNgay: Ngay`, `denNgay: Ngay`, `dangApDung: Boolean`, `mauLap: MauLap[1..*]`. Mẫu lặp là thành phần của quy tắc. |
| `DuLieuCa` | `maCaNgay: Ma`, `maQuyTacNguon: Ma?`, `ngayLamViec: Ngay`, `ca: Chuoi`, `gioCa: KhoangGio`, `dangMo: Boolean`, `daChinhRieng: Boolean`, `khungGio: DuLieuKhung[1..*]`. Mỗi khung là thành phần của một ca. |
| `DuLieuKhung` | `maKhungGio: Ma`, `gioKhung: KhoangGio`, `dangMo: Boolean`. Mỗi khung dài 20 phút và nằm trọn trong ca. |
| `DuLieuLichTheoKhoang` | `quyTac: DuLieuQuyTac[0..*]`, `ca: DuLieuCa[0..*]`, `lyDoTrong: Chuoi?`. |
| `YeuCauLapLich` | Một trong hai dạng `DinhKy(tuNgay: Ngay, denNgay: Ngay, mauLap: MauLap[1..*])` hoặc `BoSung(ngay: Ngay, ca: Chuoi)`. |
| `PhamViCa` | `maCaNgay: Ma`, `maKhungGio: Ma?`. Nếu chỉ xác định ca, phạm vi là cả ca. |
| `PhuongAnLich` | `maBacSi: Ma`, `loaiThaoTac: Chuoi`, `duLieuDaXem: DuLieuLichTheoKhoang`, `thayDoiQuyTac: ThayDoiDuKien<DuLieuQuyTac>[0..*]`, `thayDoiCa: ThayDoiDuKien<DuLieuCa>[0..*]`, `maCaGiuNguyen: Ma[0..*]`, `maKhungBiTacDong: Ma[0..*]`, `lyDo: Chuoi?`. |
| `ThayDoiDuKien<T>` | `loai: Chuoi`, `truoc: T?`, `sau: T?`. Khi tạo mới, dữ liệu dự kiến có thể thiếu mã của phần tử sẽ được cấp lúc ghi. Khi bỏ phần tử, dữ liệu sau để trống. |
| `LichDaApDung` | `maBacSi: Ma`, `quyTacDaXuLy: Ma[0..*]`, `caDaXuLy: Ma[0..*]`, `khungDaXuLy: Ma[0..*]`, `coThayDoi: Boolean`. |
| `LanApDungLich` | `maYeuCau: Ma`, `dauVet: DauVetCapNhat`, `ketQua: LichDaApDung`. |
| `ThongTinKhungDat` | `maBacSi: Ma`, `maCaNgay: Ma`, `maKhungGio: Ma`, `batDau: ThoiDiem`, `ketThuc: ThoiDiem`, `caDangMo: Boolean`, `khungDangMo: Boolean`. |

### Dữ liệu lịch hẹn và thông báo

| Kiểu | Thành phần |
| --- | --- |
| `ThongTinLichHen` | `maLichHen: Ma`, `maBenhNhan: Ma`, `hoTenBenhNhan: Chuoi`, `khungDat: ThongTinKhungDat`, `hoTenBacSi: Chuoi`, `trangThai: TrangThaiLichHen`. |
| `TrangThaiVaGioKetThuc` | `trangThai: TrangThaiLichHen`, `ketThuc: ThoiDiem`. |
| `TieuChiLichHen` | `maLichHen: Ma?`, `maBenhNhan: Ma?`, `tuKhoaBenhNhan: Chuoi?`, `maBacSi: Ma?`, `tuNgay: Ngay?`, `denNgay: Ngay?`, `trangThai: TrangThaiLichHen?`. |
| `DanhSachLichHen` | Danh sách `ThongTinLichHen[0..*]`. |
| `AnhHuongLichHen` | `maLichHen: Ma`, `maKhungGio: Ma`, `trangThai: TrangThaiLichHen`, `lyDo: Chuoi`. |
| `ThayDoiLichHen` | `maYeuCau: Ma?`, `loai: LoaiThayDoiLich`, `nguoiThucHien: Ma`, `thoiDiem: ThoiDiem`, `trangThaiTruoc: TrangThaiLichHen?`, `trangThaiSau: TrangThaiLichHen`, `maKhungTruoc: Ma?`, `maKhungSau: Ma?`, `lyDo: Chuoi?`. |
| `ThayDoiLichDaGhi` | `lichHen: ThongTinLichHen`, `thayDoi: SuKienLichHen?`, `coThayDoi: Boolean`. Giá trị `coThayDoi` phân biệt lần ghi mới với trường hợp giữ nguyên hoặc trả lại kết quả đã có. |
| `DuLieuNhacLich` | `maThayDoiDatHoacDoi: Ma`, `thoiDiemNhac: ThoiDiem`, `trangThai: TrangThaiNhac`. |
| `ThongBaoVaLichNhac` | `thongBao: ThongBao`, `cacLanNhacDaXuLy: DuLieuNhacLich[0..*]`. Danh sách có thể chứa lần nhắc mới và các lần đã ngừng. |
| `ChiTietThongBao` | `maThongBao: Ma`, `maLichHen: Ma`, `loai: LoaiThongBao`, `noiDung: Chuoi`, `thoiDiemTao: ThoiDiem`. |
| `DanhSachThongBao` | Danh sách `ChiTietThongBao[0..*]`. |

## 5.6. Ràng buộc cần giữ khi triển khai

- **Quyền và dữ liệu cá nhân.** Kiểm tra phạm vi ở cả danh sách, chi tiết và lúc ghi. Dữ liệu trả về giao diện chỉ gồm các trường phục vụ UC. Mật khẩu băm và muối băm thuộc dữ liệu xác thực nội bộ.
- **Lịch làm việc.** Ca sáng chuẩn 07:00–11:00 và ca chiều chuẩn 13:00–17:00, mỗi ca có 12 khung. Kiểm tra cả hai biên ngày, ca trùng và chồng lấn. Giữ ca đã đóng, ca chỉnh riêng và ca bổ sung khi sửa định kỳ. Phương án được đọc lại trước xác nhận và áp dụng toàn bộ nếu hợp lệ. Quy tắc kế tiếp bắt đầu từ ngày hiệu lực và ca được giữ vẫn tham chiếu đúng quy tắc nguồn.
- **Chiếm chỗ và lịch sử.** Khi đặt hoặc đổi, kiểm tra lại bác sĩ, khoa, ca, khung, quyền và giao giờ. Hai khoảng `[batDau, ketThuc)` giao nhau khi giờ bắt đầu của mỗi khoảng nhỏ hơn giờ kết thúc của khoảng còn lại. Yêu cầu lặp trả kết quả đã có. Đổi hoặc hủy áp dụng cho lịch Đã xác nhận. Bệnh nhân cần thao tác trước giờ khám ít nhất hai giờ. Nhân viên hỗ trợ cần thao tác trước giờ khám và có lý do. Tiếp nhận trước giờ kết thúc vào đúng ngày khám. Ghi Không đến từ mốc kết thúc khi lịch còn Đã xác nhận.
- **Thông báo và nhắc lịch.** Trong lần ghi đặt, đổi hoặc hủy, lưu thay đổi của lịch hẹn, mục lịch sử và thay đổi lần nhắc như một đơn vị. Các thao tác của `ThongBao` dùng sự kiện mới của cùng lần ghi để tạo thông báo và cập nhật lần nhắc. Khi trả lại kết quả của yêu cầu đã thực hiện hoặc kết quả giữ nguyên, dùng dữ liệu hiện có. Kết quả thành công và thông báo chỉ được hiển thị sau khi giao dịch hoàn tất. Mỗi cặp `maThayDoi` và `loaiThongBao` chỉ tạo một thông báo. Khi còn đủ thời gian, lần nhắc được lên lịch trước giờ khám một giờ. Khi đến hạn, kiểm tra lại trạng thái lịch và lần nhắc trước khi tạo thông báo nhắc.
- **Bảo toàn dữ liệu khi quản trị.** Cấp, cập nhật và phân quyền ghi người thực hiện, thời điểm và loại thao tác. Duy trì ít nhất một quản trị viên hoạt động. Kiểm tra lại lịch bị tác động trước khi sửa bác sĩ hoặc chuyên khoa và giữ các tham chiếu lịch sử.
