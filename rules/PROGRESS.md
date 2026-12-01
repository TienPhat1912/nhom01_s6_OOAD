# Tiến độ triển khai

Cập nhật file này cùng mỗi task. Các dòng khởi tạo chờ kiểm tra repo ở T00.

## Nghiệm thu ngày 01/12/2026 · Bản thiết kế chuong5.docx

Đã đọc trực tiếp mục 5.3 từ bản DOCX mới. [Bảng chi tiết 17 lớp](../docs/chuong-5.md) gồm trách nhiệm, các thuộc tính, ý nghĩa từng phương thức, chữ ký thiết kế, chữ ký C#, đường dẫn khai báo và các kiểu kết quả.

- Build solution cùng hai công cụ kiểm tra đạt, 0 lỗi và 0 cảnh báo ở lượt nghiệm thu.
- DesignChecks đối chiếu 123/123 chữ ký trên 17 lớp với DOCX. Với bảng Chương 4 trong repo, công cụ lần được 91/91 bước gọi Entity từ controller tương ứng.
- SQL Server trên database thử mới đạt 22/22, 0 bỏ qua. Có kiểm tra kết quả rỗng khi đọc sai mã hoặc ngoài phạm vi, và kết quả áp dụng lịch đã lưu khi tra lại mã yêu cầu.
- WinForms trên database thử riêng đạt M1, Peer, T07, T08, T09, T10 và T11. Chưa chạy tay toàn bộ các nhánh của 28 UC.
- Nhật ký áp dụng lịch của phiên bản cũ chỉ lưu mã và nội dung yêu cầu. Với bản ghi cũ, ứng dụng trả lại mã đã lưu và danh sách ca rỗng. Với yêu cầu mới, nhật ký còn lưu ca và khung sau khi áp dụng.

## Nghiệm thu ngày 30/11/2026 · Chữ ký Chương 5 trên toàn dự án

Đã hoàn thành kế hoạch ngày 28/11 với bản `Chuong_5_Bieu_do_lop_OOAD (2).docx` và bộ skill `align-clinic-booking-ooad`. Bảng thông điệp trong skill, bảng đối chiếu trong repo và DOCX trùng nhau ở cả 91 bộ ba (UC, bước, lớp.phương thức).

| Phép kiểm tra trên bản làm việc | Kết quả thực tế |
| --- | --- |
| Build solution, DesignChecks và WindowsChecks bằng .NET 9 | Cả ba lệnh build thành công, mỗi lệnh có 0 lỗi và 0 cảnh báo. |
| DesignChecks đọc trực tiếp DOCX | Khớp 123/123 chữ ký trên 17 lớp. Roslyn lần được 91/91 bước gọi Entity từ controller tương ứng trong UC01–UC28. |
| `scripts/Start-Demo.ps1 -IntegrationTest` | 22/22 đạt trên database SQL Server thử mới, 0 bỏ qua. Gồm tranh khung, gửi lại cùng mã yêu cầu, rollback, kiểm tra phạm vi và giữ lịch sử khi đổi bác sĩ hoặc khung giờ. Kiểm thử lịch sử kiểm tra thêm mã bệnh nhân, khung hiện tại và mốc BR06 của đối tượng trả về. |
| WinForms, trên database thử khác | M1, Peer, T07, T08, T09, T10, T11 đều trả mã thoát 0 trong cùng lượt nghiệm thu. Hai tiến trình thấy cùng kết quả hủy lịch. Khi chạy thử ban đầu, T10 hết hạn chờ phản hồi. Bộ kiểm thử nay chờ đúng mã lịch hiển thị trước khi xác nhận tiếp nhận. |

[Bảng từng chữ ký UML và C#](../docs/design-symbols.md#chữ-ký-mục-53-của-chương-5) · [Bước Chương 4 và đường gọi](../docs/design-flows.md) · [Tệp đã sửa và lựa chọn kiểu dữ liệu](../docs/design-to-code.md).

Bảy kịch bản WinForms kiểm tra các luồng được ghi trong bộ kiểm thử. Việc chạy tay từng nhánh của 28 UC, đo tải và phục hồi bản sao lưu trên bản viết lại chưa được kiểm chứng trong lượt này.

## Kế hoạch đã lưu ngày 28/11/2026 · Viết lại chữ ký theo Chương 5

**Phạm vi đã thống nhất ngày 28/11/2026:** toàn bộ 17 lớp ở mục 5.3.1–5.3.17 của `Chuong_5_Bieu_do_lop_OOAD (2).docx`, cùng các controller, màn hình, worker và truy vấn dùng những lớp đó. Dùng bảng phương thức chi tiết làm chuẩn cho tên, thứ tự và kiểu tham số, tính tùy chọn, kiểu kết quả và bội số. Với tham số hoặc kết quả chỉ có mô tả nghiệp vụ, ghi rõ kiểu C# được chọn trong [bảng đối chiếu](../docs/design-to-code.md).

**Trạng thái lúc dừng.** Bản làm việc chưa commit đã sửa một phần `LichHen`, `HoSoBenhNhan`, `PhienDangNhap`, các nơi gọi và truy vấn liên quan. Ví dụ, `layChiTietVaTrangThaiHienTai(LichHen lichHen)` đã nhận một tham số nghiệp vụ. UC01 còn lệch kiểu: `TaiKhoan.taoTaiKhoan` trả `int` trong khi `HoSoBenhNhan.taoHoSoBenhNhan` đã nhận `TaiKhoan`. Hai kiểu hỗ trợ mới `StoredEntity` và `EntityRows<T>` trong `ClinicData.cs` đang là bản nháp. Chưa build hoặc chạy test cho đợt đổi chữ ký này. Kết quả 91/91 bước, 22/22 test và 7/7 kịch bản WinForms trong nhật ký bên dưới thuộc bản trước khi viết lại.

1. **Khôi phục một bản build được.** Xem `git diff`, chạy `dotnet build ClinicBooking.sln --no-restore -m:1` và xử lý các chỗ đã chuyển đổi dở. Bắt đầu từ UC01: tạo tài khoản trả về `TaiKhoan`, dùng chính tài khoản đó tạo `BenhNhan` trong cùng giao dịch. Kiểm tra tiếp UC02 và các nơi gọi `LichHen`.
2. **Lập bảng chữ ký cho cả 17 lớp.** Mỗi dòng ghi phương thức trong DOCX, chữ ký C# đích và nơi gọi. Ánh xạ `[0..1]` sang kiểu có thể null và `[0..*]` sang tập hợp có kiểu phần tử tương ứng. Rà soát hai kiểu hỗ trợ đang thử trước khi áp dụng rộng. Giữ kết nối SQL, phiên đăng nhập và dữ liệu phục vụ hiển thị ngoài danh sách tham số nghiệp vụ. Ghi lý do cho mỗi kiểu hỗ trợ cần xuất hiện trong API công khai.
3. **Chuyển từng nhóm xuyên suốt tới nơi gọi.** Hoàn thiện tài khoản, vai trò, bệnh nhân và phiên (UC01–04, UC22–24). Tiếp theo là bác sĩ, chuyên khoa, quy tắc, ca và khung giờ (UC05–12, UC25–28). Hoàn thiện lịch hẹn, sự kiện, tiếp nhận, nhắc, thông báo và nhật ký (UC13–21 cùng các bước ghi liên quan). Sau mỗi nhóm, build và chạy các test của nhóm. Dùng cùng một giao dịch cho kiểm tra quyền, đọc lại dữ liệu và ghi thay đổi.
4. **Kiểm tra hợp đồng và hành vi.** Mở rộng `ClinicBooking.DesignChecks` để so số lượng, thứ tự, kiểu tham số, kiểu trả về và bội số với DOCX; tiếp tục lần đủ 91 bước từ controller đến đúng Entity. Chạy `scripts/Start-Demo.ps1 -IntegrationTest` trên database thử mới và các kịch bản WinForms M1, Peer, T07–T11. Kiểm tra kỹ quyền xem lịch của người khác, hai người đặt cùng khung, gửi lại cùng mã yêu cầu, rollback và bảo toàn lịch sử.
5. **Ghi kết quả bàn giao.** Cập nhật [đối chiếu theo UC và bước](../docs/design-flows.md), [khai báo và nơi gọi](../docs/design-symbols.md) và nhật ký này. Ghi số chữ ký đã kiểm tra trên tổng số chữ ký trích từ DOCX, các khác biệt còn lại, tệp đã sửa và kết quả chạy thực tế.

| Task | Trạng thái | Bằng chứng và ghi chú |
| --- | --- | --- |
| T00 | Done | Windows x64, SDK 9.0.102. Restore, build 6 project (0 lỗi/cảnh báo), xUnit 1/1 đạt. EXE WinForms khởi động có main window handle. Compose `clinicbooking-ooad` healthy tại 127.0.0.1:14331, init.sql đã chạy. |
| T01 | Done | 14 entity, migration 001, login runtime, seed tương đối và fixture. Build đạt, kiểm thử 5/5 trên database test mới, migrate/seed lặp thành công. [Vị trí code](../docs/design-to-code.md). |
| T02 | Done | Build 0 lỗi/cảnh báo, SQL/xUnit 6/6, UI Automation trên Windows đạt đăng nhập và đăng xuất cho admin, benhnhan1, nhanvien, bacsi1. |
| T03 | Done | Build đạt, SQL/xUnit 8/8, UI Windows đi từ UC05 đến UC08. Đã thử dữ liệu ngừng hoạt động ngay sau khi tải và bác sĩ thiếu giới thiệu. |
| T04 | Done | Build, SQL/xUnit 10/10. Windows tạo 2 ca, đọc lại 24 khung, đóng/mở một khung, từ chối đóng khi có lịch và đóng thành công sau khi xử lý lịch. |
| T05 | Done | SQL/xUnit 11/11, Windows tự đặt và đặt hộ thành công. Kiểm thử hai phiên tranh một khung, replay và giao nhau giữa hai bác sĩ. |
| T06 | Done | Build 0 cảnh báo, SQL/xUnit 13/13. Windows thật chạy UC15/16/17/18, đọc lại lịch Đã hủy rồi quản trị viên đóng lại khung thành công. |
| T07 | Done | Build, SQL/xUnit 14/14. Windows đăng ký, thử trùng, sửa hồ sơ, thử mật khẩu cũ sai, đổi thành công và đăng nhập lại. |
| T08 | Done | UC25–28. Build, SQL 15/15 và Windows T08 đạt. |
| T09 | Done | UC22–24, 16/16 SQL, Windows T09 đạt. Đã sửa kiểm tra phương án lịch để bỏ qua thay đổi quy tắc ngoài khoảng liên quan. |
| T10 | Done | UC19/20, 17/17 SQL, Windows T10 đạt. |
| T11 | Done | 18/18 SQL, Windows UC21 đạt. Hai worker khôi phục thông báo và chống lặp. |
| T12 | Done | M1 và M2 chạy trên Windows x64 từ bản publish. 21/21 test, 14 lớp, 76 thuộc tính, 37 phương thức chương 5, 42 phần ảnh. 20 phiên × 5.012 lịch đạt ngưỡng. Down/up, backup/restore và CHECKDB đạt. [Bằng chứng](../docs/release-verification.md). |

## Nhật ký phiên

- **28/11/2026 · Đối chiếu UC01–UC28 với Chương 5 đính kèm.** `dotnet build ClinicBooking.sln --no-restore -m:1` đạt 0 cảnh báo, 0 lỗi. `ClinicBooking.DesignChecks` đọc trực tiếp DOCX và lần được 91/91 bước Entity từ controller tương ứng, gồm 86 phương thức khác nhau. [Bước, kết quả nghiệp vụ và tệp đã sửa](../docs/design-to-code.md).
- **SQL Server.** Trước khi sửa, `scripts/Start-Demo.ps1 -IntegrationTest` đạt 20/21, có một deadlock khi đọc lịch để mở lại khung. Với mã cuối, hai lần chạy trên hai database mới đều đạt 22/22, không bỏ qua test. Đã thử đặt cạnh tranh, trả lại kết quả của cùng yêu cầu, rollback khi ghi nhắc thất bại, lọc thông báo qua nửa đêm giờ Việt Nam và bảo vệ khung cũ của lịch đã chuyển sang bác sĩ khác.
- **WinForms.** Bản Debug trên Windows chạy đạt M1, Peer, T07, T08, T09, T10 và T11 trên database thử riêng. Phiên Peer đọc được lịch vừa hủy ở phiên M1. T11 thử lọc ra danh sách rỗng rồi bỏ lọc để đọc thông báo và lịch liên quan. Chưa chạy thử tải kéo dài hoặc ngắt kết nối vật lý đúng thời điểm commit.

- Đã tách `HoSoBenhNhan` và `PhienDangNhap` thành hai file riêng trong Domain. Cùng với `LichLamViec`, cả ba entity bổ sung từ Chương 4 đều tra được theo tên file. Build 0 cảnh báo, 0 lỗi, đối chiếu 213 phương thức có nơi dùng, SQL 21/21 đạt. Kịch bản WinForms T07 đạt đăng ký, thử trùng, cập nhật hồ sơ, đổi mật khẩu và đăng nhập lại. [Bảng đối chiếu cho Chương 5](../docs/design-to-code.md).

- Đã gom 14 lớp dữ liệu Chương 5 và lớp tổng hợp `LichLamViec` vào các file cùng tên. Đối chiếu sau khi gom đạt 76 thuộc tính, 37 phương thức Chương 5 và 213 phương thức có nơi dùng trong ứng dụng. Build 0 cảnh báo, 0 lỗi. xUnit đạt 21/21 với SQL Server Compose. [Vị trí khai báo và nơi gọi](../docs/design-to-code.md).

- Task đang làm và phạm vi.
- UC/BR, tên chính xác của lớp/phương thức và message/nhánh trong ảnh đã có vị trí code và test ở `docs/design-to-code.md`. Ghi phần còn thiếu hoặc đang chờ nhóm xác nhận.
- File và entry point đã thay đổi.
- Lệnh build/test, OS, kết quả, ảnh chụp hoặc tệp log liên quan.
- Trạng thái M1/M2 và phần cần chạy trên Windows.
- Điểm chặn nếu có, gồm liên kết đến file `.md` đề nghị sửa biểu đồ, phần code đang chờ và task độc lập tiếp theo.

Trạng thái dùng `Todo`, `In progress`, `Needs Windows`, `Blocked` hoặc `Done`. Ghi rõ kiểm tra kỹ thuật nào đã đạt để task phụ thuộc có thể tiếp tục khi chỉ còn kiểm tra UI Windows.
