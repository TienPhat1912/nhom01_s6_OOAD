# Kịch bản demo trên Windows

## Chuẩn bị dữ liệu demo

Trên máy Windows, khởi động SQL Server và tạo database theo [DEPLOYMENT.md](DEPLOYMENT.md). Nạp seed qua công cụ dự án. Mở hai cửa sổ WinForms kết nối cùng database demo. Dữ liệu mẫu có ID dễ tìm, tên giả, tài khoản phân biệt theo vai trò và lịch không phụ thuộc ngày cố định.

| Dữ liệu | Mục đích |
| --- | --- |
| 1 quản trị viên, 1 nhân viên, 2 bệnh nhân, ít nhất 2 tài khoản bác sĩ liên kết hồ sơ | Kiểm tra đăng nhập, đặt đồng thời, phạm vi xem và thao tác hỗ trợ. Tài khoản và mật khẩu demo ghi trong README demo hoặc cấu hình local. |
| Chuyên khoa hoạt động và ít nhất 2 bác sĩ hoạt động có ca cùng giờ | Đặt từ ngày đã có lịch và thử chồng lịch bệnh nhân qua hai bác sĩ. |
| `BS-DEMO-A` có slot tương lai đủ xa, `BS-DEMO-B` có ngày D chưa có ca, cách hiện tại ít nhất 2 ngày | Luồng đặt dùng A. Nhóm quản lý tạo và thay đổi ca cho B. Seed in rõ D, thứ, ngày/giờ mẫu theo giờ Việt Nam. |
| Các fixture riêng cho ca đóng, ca chỉnh riêng, ca bổ sung, lịch Đã xác nhận, Đã hủy, Đã tiếp nhận | Trình diễn nhánh ngoại lệ, bảo toàn lịch và lịch sử. Fixture tiếp nhận/Không đến có giờ thích hợp hoặc dùng DB kiểm thử với clock tiêm được. |

Rà lần chạy từ DB sạch, để bản DB demo ban đầu có thể khởi tạo lại. Lệnh tạo/reset chỉ trỏ đến môi trường demo. Ghi rõ hệ điều hành, cổng, tên database, trạng thái Compose, runtime và cách mở hai cửa sổ.

## M1 · Kịch bản chấm điểm

### Nghiệp vụ chính Đặt lịch khám

| Bước | Thao tác | Bằng chứng trên chương trình |
| --- | --- | --- |
| 1 | Đăng nhập bệnh nhân 1; tra chuyên khoa, chọn `BS-DEMO-A`, ngày và khung tương lai. Mở cùng slot ở cửa sổ bệnh nhân 2. | Hai phiên thấy cùng slot rảnh, tra cứu không giữ chỗ. |
| 2 | Bệnh nhân 1 xác nhận. | Hiện đúng mã lịch, người đặt, giờ và trạng thái Đã xác nhận. Mở lại UC15 thấy cùng mã. |
| 3 | Bệnh nhân 2 xác nhận lựa chọn cũ hoặc tải lại trước khi chọn. | Xác nhận cũ bị từ chối, có thể chọn giờ khác. Làm mới thấy giờ cũ đã hết chỗ. |
| 4 | Nếu được yêu cầu, mở vai trò nhân viên, tra đúng hồ sơ và đặt hộ ở slot khác. | Lịch gắn đúng bệnh nhân và sự kiện ghi đúng tài khoản nhân viên. |

### Nhóm Quản lý lịch làm việc của bác sĩ

Thực hành cả bốn use case để sẵn sàng chạy thao tác cụ thể do giảng viên chỉ định.

| Bước | Thao tác và cách đối chiếu |
| --- | --- |
| 1 · UC09 | Quản trị viên chọn bác sĩ B và phạm vi. Mở cửa sổ bác sĩ để xem đúng lịch của mình. Chỉ ra `ManHinhLichLamViec` và Control theo sơ đồ. |
| 2 · UC10 | Tạo ca sáng định kỳ vào thứ của D, phạm vi D đến D+7 ngày, nếu cả hai ngày chưa có ca. Preview 2 ca, mỗi ca 12 khung. Xác nhận và tải lại. Thử tạo trùng, chỉ ra lỗi và xác minh số bản ghi giữ nguyên. Trình diễn ca bổ sung trên ngày trống khi giảng viên yêu cầu. |
| 3 · UC12 | Đóng riêng một khung của D có lý do. Chứng minh khung đó mất khỏi UC08, các khung còn lại và tuần sau vẫn mở. Nếu được yêu cầu đóng cả ca, dùng ca trống khác để xác nhận cập nhật cả ca. |
| 4 · UC11 | Mở lại khung đã đóng với lý do. Kiểm tra cùng mã/giờ và ca vẫn đánh dấu chỉnh riêng. Với nhánh sửa định kỳ, chuẩn bị ca đã chỉnh riêng/đóng/bổ sung trong phạm vi, chỉ ra chúng giữ nguyên trong preview. Với nhánh gia hạn, kéo thêm một tuần và kiểm tra chỉ thêm ca còn thiếu. |
| 5 · BR09 | Đặt một lịch tương lai vào khung còn mở của B. Admin thử đóng đúng khung, hệ thống từ chối và giữ ca/khung. Nếu cần, nhân viên đổi/hủy trước giờ bắt đầu với lý do, rồi quản trị viên preview và thử lại. |
| 6 · Đúng thiết kế | Mở đúng bảng 3.11–3.14, sequence UC09–UC12 và lớp/bảng liên quan. Dùng `docs/design-to-code.md` để đi từ event gọi Control, dựng phương án, kiểm tra lại, ghi giao dịch đến dữ liệu và hậu điều kiện. |

Trình diễn ưu tiên đường thành công và một ngoại lệ rõ. Chuẩn bị DB fixture hoặc khởi tạo lại giữa các nhánh có xung đột dữ liệu. Đóng rồi mở lại app để xác minh dữ liệu đã lưu.

## M2 · Kịch bản bổ sung

| Nhóm | Luồng trình diễn |
| --- | --- |
| Hồ sơ | Đăng ký bệnh nhân, cập nhật thông tin, đổi mật khẩu và đăng nhập lại. |
| Quản trị tài khoản · UC22–UC24 | Cấp tài khoản bác sĩ có hồ sơ, sửa thông tin, đổi quyền hợp lệ, thử vô hiệu hóa hoặc thu hồi quyền quản trị viên cuối cùng. |
| Quản trị bác sĩ · UC25–UC26 | Thêm bác sĩ vào chuyên khoa hoạt động, cập nhật, thử ngừng hoạt động khi còn lịch bị ảnh hưởng. |
| Quản trị chuyên khoa · UC27–UC28 | Thêm, sửa, ngừng hoạt động hợp lệ và xem lại liên kết lịch sử. Thử mã trùng hoặc ngừng có xung đột. |
| Tiếp nhận · UC19–UC20 | Từ UC16 mở một lịch đúng ngày còn trong giờ tiếp nhận và một lịch đã hết giờ, ghi hai kết quả theo điều kiện. Bác sĩ mở UC15 để xem trạng thái mới. |
| Thông báo · UC21 | Mở thông báo đặt/đổi/hủy. Đối chiếu nội dung lịch sử và trạng thái lịch hiện tại. Trình diễn nhắc bằng lịch mẫu phù hợp hoặc bằng bằng chứng kiểm thử thời gian. |

## Lệnh mẫu cho solution mới

Các đường dẫn dưới đây theo cấu trúc mặc định `src/` và `tests/`. Cập nhật theo tên solution/project thực tế ở T00. Chạy trên Windows có .NET 9 SDK sau khi SQL Server khỏe, migration và seed đã chạy. Cấu hình chuỗi kết nối như trong [DEPLOYMENT.md](DEPLOYMENT.md).

```powershell
dotnet restore
dotnet build -c Release
dotnet test -c Release
dotnet run --project src/ClinicBooking.WinForms -c Release
dotnet publish src/ClinicBooking.WinForms -c Release -r win-x64 --self-contained true -o artifacts/win-x64
```

Mở `ClinicBooking.WinForms.exe` trong thư mục publish, dùng cấu hình demo đã ghi. Chọn RID tương ứng nếu máy trình diễn dùng kiến trúc khác. Đóng gói bản publish, Compose, tài liệu chạy và mẫu env theo cấu trúc nộp của assignment.
