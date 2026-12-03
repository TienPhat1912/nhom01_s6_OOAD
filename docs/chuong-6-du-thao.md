# Chương 6. Thiết kế cơ sở dữ liệu

**Bản dự thảo để duyệt.** Mô hình quan hệ trên SQL Server lưu tài khoản, hồ sơ bệnh nhân, lịch làm việc, lịch hẹn và thông báo của hệ thống An Tâm. Lược đồ đề xuất có 14 bảng, xuất phát từ 13 lớp nghiệp vụ đã thiết kế theo biểu đồ tuần tự. [Thiết kế lớp Chương 5](chuong-5-thiet-ke-moi.md) · [Quy tắc nghiệp vụ](../rules/BUSINESS_RULES.md)

## 6.1. Chuyển từ mô hình lớp sang mô hình quan hệ

| Lớp ở Chương 5 | Cách lưu hoặc dựng dữ liệu |
| --- | --- |
| `TaiKhoan` | `TAIKHOAN` lưu tài khoản và mã vai trò. `MatKhauBam` chứa thuật toán, muối và giá trị băm. `NHATKYTHAOTAC` lưu các lần cấp, cập nhật và phân quyền. |
| `BenhNhan` | `BENHNHAN` lưu mã hồ sơ, mã tài khoản, họ tên và ngày sinh nếu có. `BenhNhan.taoHoSoBenhNhan()` trả mã hồ sơ. Đăng ký ghi cả tài khoản và hồ sơ trong một giao dịch. |
| `PhienDangNhap` | Giữ trong bộ nhớ khi ứng dụng chạy. Phiên chứa mã tài khoản, vai trò, phạm vi truy cập và thời hạn. Quyền được đối chiếu với trạng thái tài khoản hiện hành khi thực hiện nghiệp vụ. |
| `ChuyenKhoa` | `CHUYENKHOA` lưu danh mục và trạng thái hoạt động. Nhật ký ghi dấu vết tạo và cập nhật. |
| `BacSi` | `BACSI` lưu thông tin bác sĩ, chuyên khoa và tài khoản liên kết nếu có. Nhật ký ghi dấu vết tạo và cập nhật. |
| `LichLamViec` | Dựng theo mã bác sĩ từ `QUYTACLICH`, `MAULAPTUAN`, `CATHEONGAY` và `KHUNGGIO`. Lịch có thể rỗng khi bác sĩ chưa có quy tắc hoặc ca. Kết quả áp dụng phương án có mã yêu cầu được ghi vào `NHATKYTHAOTAC`. |
| `QuyTacLich` | `QUYTACLICH` lưu khoảng hiệu lực. `MAULAPTUAN` lưu danh sách cặp thứ và ca của quy tắc. |
| `CaTheoNgay` | `CATHEONGAY` lưu ca thực tế, quy tắc nguồn nếu có, trạng thái mở và dấu chỉnh riêng. |
| `KhungGio` | `KHUNGGIO` lưu từng lượt 20 phút trong ca. Mã khung được lịch hẹn và sự kiện lịch sử tham chiếu. |
| `LichHen` | `LICHHEN` lưu bệnh nhân, khung hiện tại hoặc cuối cùng và trạng thái. Lịch sử lấy theo mã lịch hẹn từ `SUKIENLICHHEN`. |
| `SuKienLichHen` | `SUKIENLICHHEN` lưu từng lần đặt, đổi, hủy, tiếp nhận hoặc ghi Không đến. Mã yêu cầu của lần thay đổi có thể truy qua liên kết với `NHATKYTHAOTAC`. |
| `LichNhac` | `LICHNHAC` lưu thời điểm và trạng thái nhắc của một lần đặt hoặc đổi. Lần nhắc hiện tại được suy từ sự kiện gần nhất còn hợp lệ. |
| `ThongBao` | `THONGBAO` lưu nội dung theo sự kiện. Tài khoản người nhận được xác định qua sự kiện, lịch hẹn và hồ sơ bệnh nhân. |

Mười một lớp có bảng chính. `LichLamViec` là phạm vi tổng hợp theo bác sĩ và `PhienDangNhap` là dữ liệu khi chạy. Ba bảng còn lại phục vụ dữ liệu danh mục vai trò (`VAITRO`), danh sách mẫu lặp (`MAULAPTUAN`) và truy vết (`NHATKYTHAOTAC`).

Tách ca thực tế khỏi quy tắc định kỳ giúp hệ thống điều chỉnh hoặc đóng một ca cụ thể mà vẫn giữ mẫu lặp dùng cho các tuần sau. Tách lịch hẹn hiện tại khỏi lịch sử giúp truy vấn khung đang bị chiếm nhanh, đồng thời giữ được khung trước và sau mỗi lần đổi. [Quy tắc BR02, BR07 và BR09](../rules/BUSINESS_RULES.md)

## 6.2. Sơ đồ mô hình quan hệ

```mermaid
erDiagram
    VAITRO ||..o{ TAIKHOAN : "được gán"
    TAIKHOAN ||..o| BENHNHAN : "sở hữu hồ sơ"
    TAIKHOAN |o..o| BACSI : "liên kết hồ sơ"
    CHUYENKHOA ||..o{ BACSI : "có bác sĩ"
    BACSI ||..o{ QUYTACLICH : "áp dụng quy tắc"
    QUYTACLICH ||--o{ MAULAPTUAN : "chứa mẫu lặp"
    BACSI ||..o{ CATHEONGAY : "có ca làm"
    QUYTACLICH |o..o{ CATHEONGAY : "là nguồn tạo ca"
    CATHEONGAY ||..o{ KHUNGGIO : "chia thành khung"
    BENHNHAN ||..o{ LICHHEN : "có lịch hẹn"
    KHUNGGIO ||..o{ LICHHEN : "là khung hiện hành"
    LICHHEN ||..o{ SUKIENLICHHEN : "ghi lịch sử"
    TAIKHOAN ||..o{ SUKIENLICHHEN : "thực hiện"
    KHUNGGIO |o..o{ SUKIENLICHHEN : "là khung trước"
    KHUNGGIO |o..o{ SUKIENLICHHEN : "là khung sau"
    SUKIENLICHHEN ||--o| LICHNHAC : "phát sinh lần nhắc"
    SUKIENLICHHEN ||..o{ THONGBAO : "phát sinh thông báo"
    TAIKHOAN ||..o{ NHATKYTHAOTAC : "thực hiện thao tác"
    SUKIENLICHHEN |o..o| NHATKYTHAOTAC : "kết quả yêu cầu"
```

- Sơ đồ ghi bội số theo ràng buộc của các bảng. Trong nghiệp vụ, một quy tắc được tạo cùng ít nhất một mẫu lặp, một ca chuẩn được tạo cùng 12 khung và lịch hẹn mới được ghi cùng sự kiện đặt đầu tiên.
- Một ca theo ngày có thể không có quy tắc nguồn. Nếu có, khóa ngoại ghép buộc quy tắc và ca thuộc cùng bác sĩ.
- Một khung có thể được nhiều lịch hẹn tham chiếu qua thời gian. Ràng buộc chiếm chỗ chỉ tính lịch có trạng thái Đã xác nhận hoặc Đã tiếp nhận.
- Nhật ký có thể liên kết với một sự kiện để dựng lại kết quả của yêu cầu đặt, đổi hoặc hủy. Giá trị để trống với các thao tác quản trị, tạo lịch làm việc hoặc yêu cầu chỉ trả trạng thái hiện có.

## 6.3. Đặc tả các bảng dữ liệu

`PK` là khóa chính, `FK` là khóa ngoại. Cột có thuộc tính `IDENTITY` được SQL Server cấp giá trị. Các cột mặc định bắt buộc có giá trị, trừ các cột ghi `NULL`. Các mốc `datetime2(7)` được diễn giải theo UTC. Ngày làm việc và giờ ca hiển thị theo giờ Việt Nam (UTC+07:00).

### 6.3.1. VAITRO

| Cột | Kiểu và khóa | Ý nghĩa |
| --- | --- | --- |
| `MaVaiTro` | `nvarchar(20)` · PK | `BN` là bệnh nhân, `BS` là bác sĩ, `NV` là nhân viên, `QTV` là quản trị viên. |
| `TenVaiTro` | `nvarchar(60)` | Tên vai trò hiển thị. |

### 6.3.2. TAIKHOAN

| Cột | Kiểu và khóa | Ý nghĩa |
| --- | --- | --- |
| `MaTaiKhoan` | `int IDENTITY` · PK | Định danh tài khoản. |
| `MaVaiTro` | `nvarchar(20)` · FK → `VAITRO` | Vai trò hiện hành. |
| `TenDangNhap` | `nvarchar(100)` · duy nhất | Tên đăng nhập khác rỗng, được cắt khoảng trắng hai đầu và chuẩn hóa về chữ thường. |
| `MatKhauBam` | `nvarchar(255)` | Chuỗi lưu thuật toán, số vòng lặp, muối và giá trị băm dùng để kiểm tra mật khẩu. |
| `TenHienThi` | `nvarchar(120)` | Tên hiển thị của người dùng. |
| `Email` | `nvarchar(254)` · NULL | Email liên hệ. |
| `SoDienThoai` | `nvarchar(20)` · NULL | Số điện thoại liên hệ. |
| `DangHoatDong` | `bit` | Cho phép đăng nhập và sử dụng tài khoản. |

### 6.3.3. BENHNHAN

| Cột | Kiểu và khóa | Ý nghĩa |
| --- | --- | --- |
| `MaBenhNhan` | `int IDENTITY` · PK | Định danh của `BenhNhan`. |
| `MaTaiKhoan` | `int` · FK → `TAIKHOAN` · duy nhất | Tài khoản sở hữu hồ sơ. |
| `HoTen` | `nvarchar(120)` | Họ tên người khám. |
| `NgaySinh` | `date` · NULL | Ngày sinh nếu đã cung cấp. |

### 6.3.4. CHUYENKHOA

| Cột | Kiểu và khóa | Ý nghĩa |
| --- | --- | --- |
| `MaChuyenKhoa` | `nvarchar(20)` · PK | Mã nghiệp vụ của chuyên khoa. |
| `TenChuyenKhoa` | `nvarchar(120)` | Tên dùng để hiển thị và tra cứu. |
| `MoTa` | `nvarchar(max)` · NULL | Nội dung giới thiệu. |
| `DangHoatDong` | `bit` | Trạng thái của chuyên khoa khi tra cứu và xét điều kiện lập lịch hoặc đặt lịch. |

### 6.3.5. BACSI

| Cột | Kiểu và khóa | Ý nghĩa |
| --- | --- | --- |
| `MaBacSi` | `nvarchar(20)` · PK | Mã nghiệp vụ của bác sĩ. |
| `MaChuyenKhoa` | `nvarchar(20)` · FK → `CHUYENKHOA` | Chuyên khoa hiện hành của bác sĩ. |
| `MaTaiKhoan` | `int` · FK → `TAIKHOAN` · NULL | Tài khoản liên kết. Chỉ mục duy nhất có lọc áp dụng cho mã đã liên kết. |
| `HoTen` | `nvarchar(120)` | Họ tên bác sĩ. |
| `GioiThieu` | `nvarchar(max)` · NULL | Thông tin công khai nếu có. |
| `DangHoatDong` | `bit` | Trạng thái tham gia khám. |

### 6.3.6. QUYTACLICH

| Cột | Kiểu và khóa | Ý nghĩa |
| --- | --- | --- |
| `MaQuyTac` | `int IDENTITY` · PK | Định danh quy tắc định kỳ. |
| `MaBacSi` | `nvarchar(20)` · FK → `BACSI` | Bác sĩ áp dụng quy tắc. |
| `TuNgay`, `DenNgay` | `date` | Khoảng hiệu lực tính cả hai biên. `DenNgay ≥ TuNgay`. |
| `DangApDung` | `bit` | Trạng thái sử dụng của quy tắc khi sinh ca. |

Cặp `(MaQuyTac, MaBacSi)` có ràng buộc duy nhất để làm đích cho khóa ngoại ghép từ `CATHEONGAY`.

### 6.3.7. MAULAPTUAN

| Cột | Kiểu và khóa | Ý nghĩa |
| --- | --- | --- |
| `MaQuyTac` | `int` · thuộc PK · FK → `QUYTACLICH` | Quy tắc chứa mẫu lặp. |
| `ThuTrongTuan` | `int` · thuộc PK | Giá trị từ 1 đến 7, từ thứ Hai đến Chủ nhật. |
| `MaCa` | `nvarchar(8)` · thuộc PK | `SANG` hoặc `CHIEU`. |

Khóa chính ghép `(MaQuyTac, ThuTrongTuan, MaCa)` giữ một dòng cho mỗi cặp thứ và ca trong cùng quy tắc.

### 6.3.8. CATHEONGAY

| Cột | Kiểu và khóa | Ý nghĩa |
| --- | --- | --- |
| `MaCaNgay` | `int IDENTITY` · PK | Định danh ca thực tế. |
| `MaBacSi` | `nvarchar(20)` · FK → `BACSI` | Bác sĩ làm việc trong ca. |
| `MaQuyTacNguon` | `int` · NULL | Cùng `MaBacSi` tạo FK ghép → `QUYTACLICH`. Ca bổ sung trực tiếp để trống mã quy tắc nguồn. |
| `NgayLamViec` | `date` | Ngày làm việc theo giờ Việt Nam. |
| `MaCa` | `nvarchar(8)` | `SANG` hoặc `CHIEU`. |
| `BatDau`, `KetThuc` | `datetime2(7)` | Giờ bắt đầu và kết thúc thực tế. Giờ kết thúc sau giờ bắt đầu và cả hai thuộc ngày làm việc khi đổi sang giờ Việt Nam. |
| `DangMo` | `bit` | Trạng thái mở của ca. |
| `DaChinhRieng` | `bit` | Dấu nhận biết ca được xử lý riêng khi sửa lịch định kỳ. |

`(MaBacSi, NgayLamViec, MaCa)` duy nhất kể cả khi ca đã đóng.

### 6.3.9. KHUNGGIO

| Cột | Kiểu và khóa | Ý nghĩa |
| --- | --- | --- |
| `MaKhungGio` | `int IDENTITY` · PK | Định danh khung giờ đặt lịch. |
| `MaCaNgay` | `int` · FK → `CATHEONGAY` | Ca chứa khung. |
| `BatDau`, `KetThuc` | `datetime2(7)` | Hai mốc của khung. Giờ kết thúc cách giờ bắt đầu đúng 20 phút. |
| `DangMo` | `bit` | Trạng thái mở riêng của khung. |

`(MaCaNgay, BatDau)` duy nhất. Khi tạo hoặc sửa khung, giao dịch kiểm tra thêm việc khung nằm trọn ca và không chồng giờ.

### 6.3.10. LICHHEN

| Cột | Kiểu và khóa | Ý nghĩa |
| --- | --- | --- |
| `MaLichHen` | `int IDENTITY` · PK | Định danh giữ nguyên khi đổi hoặc hủy. |
| `MaBenhNhan` | `int` · FK → `BENHNHAN` | Bệnh nhân được đặt khám. |
| `MaKhungGio` | `int` · FK → `KHUNGGIO` | Khung đang tham chiếu. Lịch đã hủy giữ khung cuối cùng. |
| `TrangThai` | `nvarchar(20)` | Đã xác nhận, Đã tiếp nhận, Đã hủy hoặc Không đến. |

Chỉ mục duy nhất có lọc trên `MaKhungGio` giới hạn mỗi khung có tối đa một lịch ở hai trạng thái chiếm chỗ. Mã bác sĩ được xác định từ khung và ca.

### 6.3.11. SUKIENLICHHEN

| Cột | Kiểu và khóa | Ý nghĩa |
| --- | --- | --- |
| `MaSuKien` | `int IDENTITY` · PK | Định danh lần thao tác. Tương ứng `maThayDoi` trong Chương 5. |
| `MaLichHen` | `int` · FK → `LICHHEN` | Lịch hẹn chịu tác động. |
| `MaTaiKhoan` | `int` · FK → `TAIKHOAN` | Người thực hiện. Có thể là bệnh nhân đặt cho mình hoặc nhân viên hỗ trợ, tùy thao tác. |
| `LoaiSuKien` | `nvarchar(20)` | `DAT`, `DOI`, `HUY`, `TIEPNHAN` hoặc `KHONGDEN`. |
| `ThoiDiem` | `datetime2(7)` | Thời điểm thay đổi. |
| `TrangThaiTruoc` | `nvarchar(20)` · NULL | Trạng thái cũ. Lần đặt đầu tiên chưa có trạng thái cũ. |
| `TrangThaiSau` | `nvarchar(20)` | Trạng thái ở thời điểm hoàn tất thao tác. |
| `MaKhungGioTruoc`, `MaKhungGioSau` | `int` · hai FK → `KHUNGGIO` · NULL | Khung trước và sau nếu có. Lần đặt đầu tiên chưa có khung trước. Sự kiện hủy không có khung sau. |
| `LyDo` | `nvarchar(max)` · NULL | Lý do hoặc ghi chú. Nhân viên hỗ trợ đổi hoặc hủy phải ghi lý do. |

### 6.3.12. LICHNHAC

| Cột | Kiểu và khóa | Ý nghĩa |
| --- | --- | --- |
| `MaSuKien` | `int` · PK và FK → `SUKIENLICHHEN` | Sự kiện đặt hoặc đổi làm căn cứ nhắc. Mỗi sự kiện có tối đa một lần nhắc. |
| `ThoiDiemNhac` | `datetime2(7)` | Thời điểm dự kiến nhắc. |
| `TrangThaiNhac` | `nvarchar(20)` | `CHO`, `DA_TAO` hoặc `DA_NGUNG`. |

Lần nhắc hiện tại của lịch hẹn được xác định qua lần đặt hoặc đổi gần nhất và trạng thái nhắc đang chờ. Các lần đã ngừng hoặc đã tạo thông báo được giữ để tra lịch sử.

### 6.3.13. THONGBAO

| Cột | Kiểu và khóa | Ý nghĩa |
| --- | --- | --- |
| `MaThongBao` | `int IDENTITY` · PK | Định danh thông báo nội bộ. |
| `MaSuKien` | `int` · FK → `SUKIENLICHHEN` | Sự kiện làm căn cứ tạo thông báo. |
| `LoaiThongBao` | `nvarchar(20)` | `XACNHAN`, `DOI`, `HUY` hoặc `NHAC`. |
| `NoiDung` | `nvarchar(max)` | Nội dung ở thời điểm phát sinh. |
| `ThoiDiemTao` | `datetime2(7)` | Thời điểm tạo. |

`(MaSuKien, LoaiThongBao)` duy nhất. Khi mở lịch từ thông báo, nội dung thông báo vẫn theo sự kiện gốc, còn trạng thái lịch được đọc từ `LICHHEN`.

### 6.3.14. NHATKYTHAOTAC

| Cột | Kiểu và khóa | Ý nghĩa |
| --- | --- | --- |
| `MaNhatKy` | `int IDENTITY` · PK | Định danh bản ghi nhật ký. |
| `MaTaiKhoan` | `int` · FK → `TAIKHOAN` | Người thực hiện thao tác. |
| `ThaoTac` | `nvarchar(30)` | Mã thao tác, chẳng hạn cấp tài khoản, phân quyền, tạo lịch hoặc đổi lịch. |
| `ThoiDiem` | `datetime2(7)` | Thời điểm ghi nhật ký. |
| `LoaiDoiTuong` | `nvarchar(30)` | Loại đối tượng chịu tác động. |
| `MaDoiTuong` | `nvarchar(40)` | Mã của đối tượng chịu tác động, được đọc theo `LoaiDoiTuong`. |
| `ChiTiet` | `nvarchar(max)` · NULL | Nội dung thay đổi của thao tác quản trị. Với thao tác có mã yêu cầu, lưu dữ liệu yêu cầu đã chuẩn hóa và kết quả cần trả lại. |
| `MaYeuCau` | `nvarchar(64)` · NULL | Mã yêu cầu do bên gọi cung cấp để tra lại khi gửi lại hoặc chưa biết giao dịch đã thành công. |
| `MaSuKien` | `int` · NULL · FK → `SUKIENLICHHEN` | Sự kiện chính xác do yêu cầu đặt, đổi hoặc hủy lịch sinh ra. |

Chỉ mục duy nhất có lọc trên `(MaTaiKhoan, ThaoTac, MaYeuCau)` áp dụng cho bản ghi có mã yêu cầu. Chỉ mục duy nhất có lọc trên `MaSuKien` bảo đảm một sự kiện gắn với tối đa một bản ghi yêu cầu.

## 6.4. Ràng buộc dữ liệu và quy tắc nghiệp vụ

| Nghiệp vụ | SQL Server bảo đảm | Kiểm tra khi thực hiện nghiệp vụ |
| --- | --- | --- |
| Đăng ký, cấp tài khoản và phân quyền · BR01, BR11, BR12 | Tên đăng nhập duy nhất, vai trò hợp lệ, mỗi tài khoản có tối đa một hồ sơ bệnh nhân và tối đa một hồ sơ bác sĩ liên kết. | Xác thực phiên và vai trò, xác định đúng đối tượng, lưu hồ sơ cùng tài khoản khi đăng ký, duy trì ít nhất một quản trị viên đang hoạt động và lưu dấu vết cập nhật. |
| Lập và sửa lịch · BR02, BR03, BR09 | Mẫu tuần, ca và giờ bắt đầu của khung có khóa duy nhất trong phạm vi tương ứng. Khung dài 20 phút. Quy tắc nguồn cùng bác sĩ với ca. | Kiểm tra ngày bắt đầu, ca và khung chưa bắt đầu, khung nằm trong ca và các khoảng giờ không chồng lấn. Khi sửa định kỳ, giữ ca trước mốc hiệu lực, ca đóng, ca chỉnh riêng và ca bổ sung. |
| Đặt lịch · BR03–BR05 | Mỗi khung có tối đa một lịch chiếm chỗ. Trạng thái lịch và các khóa ngoại đều hợp lệ. | Kiểm tra giờ, trạng thái mở của ca và khung, trạng thái hoạt động của bác sĩ và khoa, lịch giao giờ của bệnh nhân, kể cả lịch ở bác sĩ khác. Kiểm tra lại khi xác nhận đặt. |
| Đổi và hủy lịch · BR06, BR07 | Lịch và sự kiện tham chiếu được các khung cũ, mới qua khóa ngoại. Chỉ mục chiếm chỗ áp dụng theo trạng thái sau ghi. | Kiểm tra quyền và thời hạn trên lịch hiện tại. Bệnh nhân cần ít nhất hai giờ trước giờ khám. Nhân viên hỗ trợ thao tác trước giờ khám và nhập lý do. Khi đổi, loại trừ lịch đang đổi khi so giao giờ và giữ nguyên mã lịch. |
| Tiếp nhận và ghi Không đến · BR08 | Trạng thái phải nằm trong tập giá trị hợp lệ. | Kiểm tra đúng bệnh nhân và quyền nhân viên. Tiếp nhận lịch Đã xác nhận trong ngày khám, trước giờ kết thúc. Ghi Không đến từ giờ kết thúc khi lịch vẫn Đã xác nhận. Kiểm tra lại trạng thái khi ghi để hai kết quả loại trừ nhau. |
| Đóng khung hoặc thay đổi danh mục · BR09, BR11 | Khóa ngoại giữ được liên kết tới các khung đã được lịch hoặc sự kiện tham chiếu. | Từ chối nếu ảnh hưởng đến lịch Đã tiếp nhận. Nếu ảnh hưởng lịch Đã xác nhận, nhân viên cần xử lý đổi hoặc hủy trước. Khi dịch giờ hoặc xóa khung, kiểm tra cả tham chiếu lịch sử. Cập nhật thành công theo toàn bộ phạm vi đã xác nhận. |
| Thông báo và nhắc lịch · BR07, BR10 | Mỗi sự kiện có tối đa một dòng nhắc và mỗi cặp sự kiện–loại thông báo là duy nhất. | Xác định đúng chủ hộp thư. Khi đổi hoặc hủy, ngừng các lần nhắc cũ còn chờ trong cùng lần ghi lịch. Khi đến hạn, chỉ tạo lời nhắc theo sự kiện đặt hoặc đổi gần nhất nếu lịch và khung vẫn hợp lệ. |
| Thử lại yêu cầu · BR07, BR12 | Mỗi cặp người thực hiện và loại thao tác chỉ có một bản ghi với cùng mã yêu cầu. | Dùng lại mã yêu cầu sau lỗi kết nối chưa rõ kết quả. Đối chiếu nội dung và trả kết quả đã ghi nếu khớp. Từ chối khi mã đã dùng cho nội dung khác. |

Chỉ mục chiếm chỗ xử lý tranh chấp trên **cùng khung**. Tranh chấp trên **hai khung khác nhau nhưng giao giờ của cùng bệnh nhân** cần thêm truy vấn khoảng thời gian và kiểm soát đồng thời trong giao dịch ghi. Hai khoảng `[batDau, ketThuc)` giao nhau khi giờ bắt đầu của mỗi khoảng nhỏ hơn giờ kết thúc của khoảng còn lại. Hai lượt liền kề có thể dùng chung mốc kết thúc và bắt đầu. [BR03–BR05](../rules/BUSINESS_RULES.md)

## 6.5. Giao dịch cập nhật và truy vết

### 6.5.1. Đặt, đổi, hủy và xử lý lịch hẹn

1. Xác định người thực hiện, phạm vi truy cập và yêu cầu dự định ghi. Với thao tác có mã yêu cầu, tra nhật ký trước khi thực hiện lại.
2. Trong giao dịch ghi, kiểm tra dữ liệu mới nhất. Với đặt và đổi, kiểm tra cả khả năng đặt khung và lịch giao giờ. Với hủy, tiếp nhận và ghi Không đến, kiểm tra trạng thái hiện hành và mốc thời gian áp dụng.
3. Lưu `LICHHEN` và `SUKIENLICHHEN`. Với đặt, đổi hoặc hủy, ghi thông báo và cập nhật lần nhắc theo sự kiện trong cùng giao dịch. Lưu nhật ký yêu cầu khi thao tác có mã yêu cầu.
4. Trả thành công và đưa thông báo vào hộp thư sau khi giao dịch hoàn tất. Khi đến mốc nhắc, xử lý nền đọc lại lịch hẹn và sự kiện nguồn, ghi thông báo nhắc cùng trạng thái lần nhắc trong một giao dịch riêng.

Phương án cho đồ án dùng một khóa ghi chung có phạm vi giao dịch cho các thao tác tác động đến lịch, khung hoặc khả năng đặt của bác sĩ và khoa. Khóa được giữ từ lúc đọc lại điều kiện tới khi hoàn tất ghi. Cách này bao quát cả trường hợp hai người đặt cùng lúc và trường hợp một người đặt trong khi người khác đóng khung.

### 6.5.2. Tạo, điều chỉnh và đóng lịch làm việc

Phương án được lập từ quy tắc, ca và các khung liên quan để quản trị viên xem trước. Khi xác nhận, giao dịch đọc lại dữ liệu, kiểm tra ca trùng, chồng giờ và lịch hẹn bị ảnh hưởng. Nếu phương án hợp lệ, lưu các thay đổi của quy tắc, mẫu lặp, ca, khung và nhật ký trong cùng giao dịch. Khi có xung đột, phương án bị từ chối toàn bộ. [BR02, BR03 và BR09](../rules/BUSINESS_RULES.md)

Ví dụ, đóng riêng khung 08:00–08:20 của một ca sáng cập nhật trạng thái mở của khung và đánh dấu ca đã chỉnh riêng. Ca của ngày khác tiếp tục theo quy tắc định kỳ. Hành vi đó được biểu diễn bằng `KHUNGGIO.DangMo` và `CATHEONGAY.DaChinhRieng`.

## 6.6. Liên kết mã yêu cầu với sự kiện

Một lịch hẹn có thể được đổi nhiều lần. Mã lịch hẹn xác định lịch bị tác động, còn mã sự kiện xác định lần thay đổi. Ví dụ, nếu cùng lịch hẹn được chuyển từ 08:00 sang 09:00 rồi sang 10:00, yêu cầu đổi lần đầu cần truy được sự kiện 08:00 → 09:00.

| Nội dung | Cách xử lý |
| --- | --- |
| Dữ liệu liên kết | `NHATKYTHAOTAC.MaSuKien` tham chiếu đến `SUKIENLICHHEN.MaSuKien`. Dùng chỉ mục duy nhất có lọc cho các giá trị đã gán. |
| Cách ghi | Với yêu cầu đặt, đổi hoặc hủy thực sự tạo thay đổi, lưu mã sự kiện do lần ghi đó tạo ra trong cùng giao dịch. Người thực hiện, mã lịch hẹn và loại thao tác của nhật ký phải khớp với sự kiện được liên kết. |
| Cách đọc | Tra theo người thực hiện, loại thao tác và mã yêu cầu. Qua `MaSuKien`, đọc khung trước và sau, trạng thái tại thời điểm thao tác và thời điểm ghi. Chương 5 lấy `ThayDoiLichHen.maYeuCau` qua liên kết này. |
| Trường hợp giữ nguyên | Với yêu cầu hợp lệ chỉ trả trạng thái đã có, lưu kết quả trong `ChiTiet` và để trống `MaSuKien`. |
