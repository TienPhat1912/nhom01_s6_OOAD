# Danh mục lớp dữ liệu theo báo cáo

Đối chiếu từng mục với Hình 5.1–5.4, §5.3–5.4 của [báo cáo nhóm](references/S6_Nhom01_Lan04.docx). Xem §6.3–6.5 cho kiểu SQL, khả năng null và ràng buộc. Tên lớp và tên phương thức dưới đây là định danh bắt buộc trong C#. Đối chiếu cả chữ hoa và chữ thường theo [DESIGN_CONFORMANCE.md](DESIGN_CONFORMANCE.md).

| Mục nguồn | Lớp | Thuộc tính | Phương thức và kiểu trả về |
| --- | --- | --- | --- |
| §5.3.1 | `VaiTro` | `maVaiTro`, `tenVaiTro` | `khopMa(ma: String): Boolean` |
| §5.3.2 | `TaiKhoan` | `maTaiKhoan`, `maVaiTro`, `tenDangNhap`, `matKhauBam`, `tenHienThi`, `email`, `soDienThoai`, `dangHoatDong` | `capNhatLienHe(email: String, sdt: String): void`, `doiMatKhau(bamMoi: String): void`, `ganVaiTro(vaiTro: VaiTro): void`, `ngungHoatDong(): void` |
| §5.3.3 | `BenhNhan` | `maBenhNhan`, `maTaiKhoan`, `hoTen`, `ngaySinh` | `capNhatHoTen(hoTen: String): void`, `capNhatNgaySinh(ngaySinh: Date): void` |
| §5.3.4 | `ChuyenKhoa` | `maChuyenKhoa`, `tenChuyenKhoa`, `moTa`, `dangHoatDong` | `capNhatThongTin(ten: String, moTa: String): void`, `ngungHoatDong(): void` |
| §5.3.5 | `BacSi` | `maBacSi`, `maChuyenKhoa`, `maTaiKhoan`, `hoTen`, `gioiThieu`, `dangHoatDong` | `capNhatGioiThieu(noiDung: String): void`, `chuyenChuyenKhoa(ck: ChuyenKhoa): void`, `ngungHoatDong(): void` |
| §5.3.6 | `QuyTacLich` | `maQuyTac`, `maBacSi`, `tuNgay`, `denNgay`, `dangApDung` | `khopNgay(ngay: Date): Boolean`, `themMauLap(mau: MauLapTuan): void`, `giaHan(denNgayMoi: Date): void`, `ngungApDung(): void` |
| §5.3.7 | `MauLapTuan` | `maQuyTac`, `thuTrongTuan`, `maCa` | `khop(thu: Integer, ca: String): Boolean` |
| §5.3.8 | `CaTheoNgay` | `maCaNgay`, `maBacSi`, `maQuyTacNguon`, `ngayLamViec`, `maCa`, `batDau`, `ketThuc`, `dangMo`, `daChinhRieng` | `themKhungGio(khung: KhungGio): void`, `dong(): void`, `moLai(): void`, `danhDauChinhRieng(): void` |
| §5.3.9 | `KhungGio` | `maKhungGio`, `maCaNgay`, `batDau`, `ketThuc`, `dangMo` | `chuaBatDau(luc: DateTime): Boolean`, `dong(): void`, `moLai(): void` |
| §5.3.10 | `LichHen` | `maLichHen`, `maBenhNhan`, `maKhungGio`, `trangThai` | `coTheDoiHuy(luc: DateTime, nhanVien: Boolean): Boolean`, `doiKhungGio(moi: KhungGio): void`, `huy(): void`, `tiepNhan(luc: DateTime): void`, `ghiNhanKhongDen(luc: DateTime): void` |
| §5.3.11 | `SuKienLichHen` | `maSuKien`, `maLichHen`, `maTaiKhoan`, `loaiSuKien`, `thoiDiem`, `trangThaiTruoc`, `trangThaiSau`, `maKhungGioTruoc`, `maKhungGioSau`, `lyDo` | `«static» tao(lh: LichHen, nguoi: TaiKhoan, loai: String, truoc: KhungGio[0..1]): SuKienLichHen`, `laThayDoiKhungGio(): Boolean` |
| §5.3.12 | `LichNhac` | `maSuKien`, `thoiDiemNhac`, `trangThaiNhac` | `denHan(luc: DateTime): Boolean`, `ngungNhac(): void`, `danhDauDaTaoThongBao(): void` |
| §5.3.13 | `ThongBao` | `maThongBao`, `maSuKien`, `loaiThongBao`, `noiDung`, `thoiDiemTao` | `«static» tao(sk: SuKienLichHen, loai: String, noiDung: String): ThongBao` |
| §5.3.14 | `NhatKyThaoTac` | `maNhatKy`, `maTaiKhoan`, `thaoTac`, `thoiDiem`, `loaiDoiTuong`, `maDoiTuong`, `chiTiet`, `maYeuCau` | `«static» tao(nguoi: TaiKhoan, thaoTac: String, maDoiTuong: String): NhatKyThaoTac`, `khopYeuCau(ma: String): Boolean` |

## Quan hệ và bội số

Đối chiếu đầu mút, loại quan hệ trong Hình 5.1 và bội số trong §5.4. Chứng minh bằng kiểu, liên kết lớp, FK, unique index hoặc kiểm tra nghiệp vụ, tùy điều kiện. Áp dụng bảo toàn lịch sử theo chương 6.

| Quan hệ | Bội số theo thứ tự hai lớp |
| --- | --- |
| VaiTro – TaiKhoan | `1 : 0..*` |
| TaiKhoan – BenhNhan | `1 : 0..1` |
| TaiKhoan – BacSi | `0..1 : 0..1` |
| ChuyenKhoa – BacSi | `1 : 0..*` |
| BacSi – QuyTacLich | `1 : 0..*` |
| QuyTacLich – MauLapTuan | `1 : 1..*` |
| BacSi – CaTheoNgay | `1 : 0..*` |
| QuyTacLich – CaTheoNgay | `0..1 : 0..*` |
| CaTheoNgay – KhungGio | `1 : 1..*` |
| BenhNhan – LichHen | `1 : 0..*` |
| KhungGio – LichHen | `1 : 0..*` |
| LichHen – SuKienLichHen | `1 : 1..*` |
| SuKienLichHen – LichNhac | `1 : 0..1` |
| SuKienLichHen – ThongBao | `1 : 0..*` |
| TaiKhoan – NhatKyThaoTac | `1 : 0..*` |
| TaiKhoan – SuKienLichHen | `1 : 0..*` |
| KhungGio – SuKienLichHen | `0..1 : 0..*` |
