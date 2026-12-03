# CHƯƠNG 7. TRIỂN KHAI VÀ KIỂM THỬ

## 7.1. Triển khai

### 7.1.1. Môi trường cần thiết

Ứng dụng An Tâm chạy trên Windows. Bệnh nhân, bác sĩ, nhân viên và quản trị viên sử dụng cùng một ứng dụng Windows Forms. Ứng dụng kết nối trực tiếp đến SQL Server chạy trong Docker.

**Bảng 7.1. Môi trường phần mềm cần thiết**

| Thành phần | Yêu cầu sử dụng | Mục đích |
| --- | --- | --- |
| Hệ điều hành | Windows x64 trên máy chạy ứng dụng. | Hiển thị giao diện Windows Forms và tiếp nhận thao tác của người dùng. |
| Nền tảng .NET | .NET SDK 9 khi biên dịch từ mã nguồn. Ứng dụng giao diện dùng Windows Forms trên .NET 9 cho Windows. | Biên dịch các thành phần viết bằng C# và chạy ứng dụng trên máy người dùng. |
| Docker | Docker Desktop ở chế độ Linux containers, có Docker Compose và hỗ trợ nền tảng `linux/amd64`. | Khởi động SQL Server với cấu hình thống nhất và giữ dữ liệu trong volume khi dừng container. |
| Cơ sở dữ liệu | Microsoft SQL Server 2022 Developer. Cơ sở dữ liệu dùng để chạy thử là `AnTam_Demo`. | Lưu tài khoản, hồ sơ bệnh nhân, bác sĩ, chuyên khoa, lịch làm việc, lịch hẹn và thông báo. |
| Cấu hình kết nối | ADO.NET với thư viện `Microsoft.Data.SqlClient`. Địa chỉ kết nối từ Windows là `127.0.0.1,14332`, ánh xạ đến cổng `1433` trong container. | Cho phép ứng dụng truy vấn dữ liệu và ghi các thay đổi liên quan trong cùng một giao dịch. |
| Công cụ triển khai | PowerShell trên Windows để chạy `Start-AnTam.ps1`. | Chuẩn bị cơ sở dữ liệu mẫu, mở ứng dụng hoặc chạy bộ kiểm thử tự động. |

### 7.1.2. Cấu trúc dự án

```text
├── AnTam.sln
├── global.json
├── Directory.Build.props
├── Start-AnTam.ps1
├── compose.yaml
├── src/
│   ├── AnTam.Desktop/
│   └── AnTam.Core/
│       ├── Database.cs
│       └── Schema.sql
├── tools/
│   └── AnTam.Tools/
├── tests/
│   ├── AnTam.IntegrationTests/
│   └── AnTam.UiChecks/
├── docs/
└── README.md
```

**Bảng 7.2. Vai trò và chức năng của các thành phần trong dự án**

| Thành phần | Vai trò và chức năng |
| --- | --- |
| `AnTam.sln` | Tập hợp năm dự án C# để có thể mở và biên dịch toàn bộ hệ thống. |
| `global.json` | Xác định phiên bản .NET SDK mà dự án sử dụng khi biên dịch. |
| `Directory.Build.props` | Khai báo các thiết lập biên dịch dùng chung, gồm nền tảng .NET mặc định và kiểm tra tham chiếu có thể nhận giá trị null. |
| `Start-AnTam.ps1` | Biên dịch dự án, khởi động SQL Server, khởi tạo dữ liệu và mở ứng dụng hoặc chạy kiểm thử theo tham số đã chọn. |
| `compose.yaml` | Khai báo phiên bản SQL Server, cổng kết nối, volume lưu dữ liệu và điều kiện xác định dịch vụ đã sẵn sàng. |
| `src/` | Chứa mã nguồn của ứng dụng và phần xử lý nghiệp vụ. |
| `src/AnTam.Desktop/` | Chứa cửa sổ chính, các màn hình và hộp thoại Windows Forms. Tiếp nhận thao tác và hiển thị kết quả cho từng vai trò. |
| `src/AnTam.Core/` | Xử lý quy tắc về tài khoản, lịch làm việc, khung giờ, lịch hẹn và nhắc lịch. Thực hiện các thao tác đọc, ghi dữ liệu. |
| `src/AnTam.Core/Database.cs` | Mở kết nối SQL Server, khởi tạo cơ sở dữ liệu và quản lý giao dịch. |
| `src/AnTam.Core/Schema.sql` | Định nghĩa 14 bảng, các khóa, ràng buộc và chỉ mục dùng để lưu dữ liệu. |
| `tools/` | Chứa công cụ dòng lệnh dùng khi triển khai và vận hành. |
| `tools/AnTam.Tools/` | Khởi tạo dữ liệu mẫu, cấp tài khoản kết nối SQL cho ứng dụng và xử lý các lời nhắc đến hạn. |
| `tests/` | Chứa hai dự án kiểm thử tự động, có thể chạy cùng một lần qua PowerShell. |
| `tests/AnTam.IntegrationTests/` | Kiểm tra kết quả xử lý nghiệp vụ và dữ liệu ghi nhận trên SQL Server. |
| `tests/AnTam.UiChecks/` | Thao tác trên cửa sổ WinForms để kiểm tra luồng tạo ca, đặt lịch và xem lại lịch. |
| `docs/` | Lưu tài liệu thiết kế, mô tả giao diện và hướng dẫn kỹ thuật. |
| `README.md` | Hướng dẫn chuẩn bị môi trường, khởi chạy ứng dụng và sử dụng tài khoản mẫu. |

## 7.2. Kiểm thử

Bảng 7.3 trình bày các ca kiểm thử theo yêu cầu nghiệp vụ, chức năng và phi chức năng. Các mã BR và UC tham chiếu đến quy tắc nghiệp vụ và đặc tả ca sử dụng trong báo cáo. Với ca đặt, đổi hoặc hủy thông thường, sử dụng lịch ngày mai của một bác sĩ đang hoạt động. Các mốc giờ trong bảng dùng giờ Việt Nam (UTC+7). Cột cuối ghi điều kiện để đánh giá từng ca. Kết quả chạy bộ kiểm thử tự động được trình bày ở mục 7.3.

**Bảng 7.3. Danh sách ca kiểm thử**

| Mã ca kiểm thử | Nội dung kiểm thử | Yêu cầu | Điều kiện và thao tác | Kết quả mong đợi |
| --- | --- | --- | --- | --- |
| TC01 | Đăng ký tài khoản bệnh nhân | UC01, BR01 | Tại màn hình đăng nhập, chọn **Đăng ký tài khoản bệnh nhân**, nhập họ tên, tên đăng nhập mới và mật khẩu hợp lệ. Tạo tài khoản, đăng nhập rồi mở **Hồ sơ cá nhân**. | Ứng dụng báo tạo tài khoản thành công. Người dùng đăng nhập được với vai trò bệnh nhân và thấy đúng họ tên đã đăng ký. |
| TC02 | Đăng ký trùng tên | UC01, BR11 | Đăng ký lần nữa bằng tên đăng nhập đã dùng ở TC01. | Hệ thống báo tên đăng nhập đã tồn tại. Tài khoản ban đầu vẫn đăng nhập được. |
| TC03 | Đăng nhập và đăng xuất | UC02, BR01, BR12 | Nhập đúng tên tài khoản nhưng sai mật khẩu. Thử lại bằng mật khẩu đúng, sau đó chọn **Đăng xuất**. | Lần đầu có thông báo lỗi. Lần sau hiển thị tên và vai trò tương ứng. Khi đăng xuất, ứng dụng trở về màn hình đăng nhập. |
| TC04 | Cập nhật thông tin cá nhân | UC03 | Trong **Hồ sơ cá nhân**, chọn **Sửa thông tin**, đổi email rồi xác nhận lưu. Mở lại hồ sơ. | Địa chỉ email hiển thị đúng giá trị mới sau khi mở lại. |
| TC05 | Đổi mật khẩu | UC04, BR12 | Đổi mật khẩu trong **Hồ sơ cá nhân**, đăng xuất rồi thử đăng nhập bằng mật khẩu cũ và mật khẩu mới. | Mật khẩu cũ bị từ chối. Mật khẩu mới mở đúng tài khoản. |
| TC06 | Tra cứu chuyên khoa và bác sĩ | UC05, UC06, UC07 | Trong **Đặt lịch khám**, tìm chuyên khoa Nội tổng quát, chọn khoa rồi tìm và chọn bác sĩ Trần Minh An. | Danh sách bác sĩ được lọc theo khoa và từ khóa. Khi chọn bác sĩ, màn hình hiển thị đúng tên và phần giới thiệu. |
| TC07 | Xem giờ khám còn trống | UC08, BR03 | Chuẩn bị một ngày có khung trống, khung đã đóng và khung đã đặt. Bệnh nhân chọn bác sĩ và ngày đó. Sau đó chọn một ngày chưa lập ca. | Chỉ khung còn trống và đang mở xuất hiện để đặt. Ngày chưa lập ca hiển thị thông báo hết giờ trống và cho phép chọn ngày khác. |
| TC08 | Xem lịch làm việc của bác sĩ | UC09, BR01 | Bác sĩ mở **Lịch làm việc** và chọn ngày đã có một ca. Sau đó đăng nhập bằng tài khoản quản trị viên và mở cùng màn hình. | Màn hình hiển thị các khung giờ và trạng thái trong ca của bác sĩ đăng nhập. Các nút tạo, sửa và đóng ca chỉ xuất hiện ở giao diện quản trị viên. |
| TC09 | Xem trước rồi tạo một ca sáng | UC10, BR02 | Quản trị viên chọn ngày chưa lập ca, tạo ca sáng, bấm **Xem trước và tạo ca** rồi chọn **Quay lại**. Kiểm tra lịch ngày, sau đó thực hiện lại và xác nhận. | Khi quay lại, lịch ngày vẫn trống. Sau khi xác nhận, ca 07:00–11:00 có 12 khung liên tiếp, mỗi khung 20 phút. |
| TC10 | Lập lịch định kỳ và kiểm tra ca trùng | UC10, BR02, BR03 | Chọn **Định kỳ theo tuần**, đánh dấu thứ Hai và ca sáng. Chọn khoảng từ một thứ Hai tương lai đến thứ Hai kế tiếp. Lưu rồi thử tạo ca sáng bổ sung vào một trong hai ngày. | Hai ngày thứ Hai mỗi ngày có một ca sáng. Yêu cầu tạo ca bổ sung trùng bị từ chối và số khung giữ nguyên. |
| TC11 | Gia hạn lịch làm việc | UC11, BR02, BR09 | Với quy tắc ca sáng thứ Hai, chọn **Điều chỉnh lịch tuần**, chọn **Gia hạn** và kéo dài thêm bảy ngày. | Thứ Hai của tuần mới có thêm 12 khung. Các ngày đã lập trước đó giữ nguyên số ca và số khung. |
| TC12 | Điều chỉnh giờ một ca | UC11, BR09 | Chọn ca sáng chưa có lịch hẹn, bấm **Sửa giờ một ca**, đổi giờ thành 08:00–10:00 và xác nhận. Xem lại ngày đó và một ngày khác cùng quy tắc. | Ngày được sửa có 6 khung, bắt đầu lúc 08:00. Ca của ngày còn lại giữ giờ cũ. |
| TC13 | Đóng và mở lại một khung trống | UC11, UC12, BR03 | Quản trị viên chọn phạm vi **Một khung**, nhập lý do và đóng một khung còn trống. Kiểm tra màn hình đặt lịch, sau đó mở lại đúng khung đó. | Khung đã đóng biến mất khỏi các giờ có thể chọn. Sau khi mở lại, đúng khung giờ đó xuất hiện trở lại. |
| TC14 | Đóng ca có lịch hẹn | UC12, BR09 | Trong một ca có cả khung trống và khung đã đặt, chọn **Cả ca**, nhập lý do và yêu cầu đóng. Tải lại lịch ngày. | Hệ thống từ chối toàn bộ yêu cầu. Lịch đã đặt còn hiệu lực, các khung trống của ca vẫn mở. |
| TC15 | Đặt lịch và xem lại sau khi đăng nhập | UC13, UC14, UC15, BR05 | Bệnh nhân chọn khung trống và xác nhận. Ghi mã lịch hiển thị, đăng xuất, đăng nhập lại rồi mở **Lịch hẹn**. | Hiển thị đúng mã lịch, bác sĩ, giờ khám và trạng thái **Đã xác nhận**. |
| TC16 | Kiểm tra trùng giờ khám | UC13, UC14, BR04 | Bệnh nhân đã có lịch 08:00–08:20. Với bác sĩ khác, thử đặt khung 08:00–08:20 rồi thử khung trống 08:20–08:40. | Khung trùng bị từ chối. Khung bắt đầu đúng lúc lịch trước kết thúc được chấp nhận. |
| TC17 | Hai người cùng chọn một khung | UC13, UC14, BR03, BR07 | Hai bệnh nhân đăng nhập ở hai cửa sổ, mỗi người chọn cùng một khung cho lịch của mình trước khi một trong hai xác nhận. Cả hai xác nhận rồi tải lại lịch. | Chỉ một người nhận mã lịch thành công. Người còn lại được báo khung đã có lịch và có thể chọn khung khác. |
| TC18 | Tra cứu lịch hẹn tại quầy | UC16 | Nhân viên mở **Tra cứu lịch hẹn**, tìm theo mã lịch đã biết, sau đó lọc theo ngày và trạng thái **Đã xác nhận**. | Kết quả có đúng mã lịch, người khám, bác sĩ, giờ khám và trạng thái phù hợp với bộ lọc. |
| TC19 | Đổi giờ khám | UC17, BR06, BR07 | Bệnh nhân chọn lịch Đã xác nhận còn hơn hai giờ, bấm **Đổi giờ**, chọn khung trống mới và xác nhận. Mở lại lịch và danh sách giờ trống. | Lịch giữ nguyên mã và chuyển sang giờ mới. Khung cũ có thể đặt lại, khung mới đã được giữ cho lịch vừa đổi. |
| TC20 | Hủy lịch hẹn | UC18, BR05, BR07 | Bệnh nhân chọn lịch Đã xác nhận còn hơn hai giờ, bấm **Hủy lịch** và xác nhận. Lọc danh sách theo **Đã hủy** rồi tra lại giờ trống. | Lịch vẫn tra được theo mã cũ với trạng thái Đã hủy. Khung vừa hủy xuất hiện lại trong danh sách giờ trống. |
| TC21 | Giới hạn thời gian đổi và hủy | UC17, UC18, BR06 | Với lịch Đã xác nhận lúc 10:00, bệnh nhân mở **Lịch hẹn** và chọn lịch lúc 07:59. Lúc 08:01, tải lại màn hình rồi chọn lại cùng lịch. | Lúc 07:59, có thể chọn **Đổi giờ** hoặc **Hủy lịch**. Lúc 08:01, cả hai nút bị vô hiệu hóa. |
| TC22 | Tiếp nhận bệnh nhân đến khám | UC19, BR05, BR08 | Trong ngày khám và trước giờ kết thúc khung, nhân viên mở **Tiếp nhận hôm nay**, chọn lịch Đã xác nhận, đối chiếu mã lịch rồi bấm **Tiếp nhận** và xác nhận. | Lịch chuyển sang **Đã tiếp nhận**. Khi chọn lại lịch, nhân viên không thể tiếp nhận lần thứ hai. |
| TC23 | Ghi nhận bệnh nhân không đến | UC20, BR08 | Trong **Tiếp nhận hôm nay**, chọn một lịch Đã xác nhận trước giờ kết thúc. Sau khi khung kết thúc, tải lại danh sách, chọn lịch và bấm **Ghi không đến**. | Trước giờ kết thúc, nút bị vô hiệu hóa. Sau giờ kết thúc, nhân viên xác nhận được và lịch chuyển sang **Không đến**. |
| TC24 | Xem thông báo thay đổi lịch | UC21, BR10 | Bệnh nhân đặt, đổi rồi hủy cùng một lịch. Mở **Thông báo**, lọc theo ngày thực hiện và chọn **Xem lịch** trên thông báo hủy. | Có thông báo tương ứng với cả ba thao tác. Nút xem lịch mở đúng mã lịch vừa hủy. |
| TC25 | Nhận lời nhắc trước giờ khám | UC21, BR10 | Đặt lịch trước giờ khám hơn một giờ. Khi đến mốc trước giờ khám một giờ, mở **Thông báo**, sau đó đóng và mở lại màn hình. | Bệnh nhân nhận một lời nhắc cho lịch sắp tới. Mở lại hộp thư không tạo lời nhắc thứ hai. |
| TC26 | Cấp, cập nhật và phân quyền tài khoản | UC22, UC23, UC24, BR01 | Quản trị viên cấp tài khoản nhân viên, cập nhật tên hiển thị rồi đăng nhập kiểm tra. Sau đó phân quyền bác sĩ, gắn với một bác sĩ chưa liên kết tài khoản và đăng nhập lại. | Lần đầu thấy tên đã cập nhật và chức năng tiếp nhận. Lần sau hiển thị vai trò bác sĩ với chức năng xem lịch làm việc. |
| TC27 | Bảo vệ tài khoản quản trị cuối cùng | UC23, BR11 | Khi chỉ còn một quản trị viên hoạt động, mở **Tài khoản**, chọn tài khoản này, bỏ chọn **Đang hoạt động** và xác nhận lưu. | Hệ thống từ chối thay đổi. Tài khoản quản trị vẫn hoạt động. |
| TC28 | Quản lý danh mục bác sĩ | UC25, UC26, BR11 | Thêm bác sĩ với mã mới vào một chuyên khoa, cập nhật phần giới thiệu rồi thử thêm bác sĩ khác cùng mã. | Danh mục lưu đúng chuyên khoa và nội dung giới thiệu mới. Yêu cầu thêm trùng mã bị từ chối. |
| TC29 | Quản lý danh mục chuyên khoa | UC27, UC28, BR11 | Thêm một chuyên khoa với mã mới, cập nhật tên hoặc mô tả rồi tìm lại theo mã. | Chỉ có một chuyên khoa mang mã đó và thông tin hiển thị đúng giá trị vừa lưu. |
| TC30 | Thời gian đăng nhập, tra cứu và xem lịch | Hiệu năng | Chuẩn bị ít nhất 5.000 lịch hẹn, duy trì 20 phiên đồng thời. Đo riêng thời gian từ lúc gửi đến lúc nhận kết quả cho đăng nhập, tra bác sĩ và xem lịch. | Với từng thao tác, ít nhất 95% tổng số yêu cầu trả kết quả thành công trong 3 giây trở xuống. |
| TC31 | Thời gian đặt, đổi và hủy lịch | Hiệu năng | Với cùng dữ liệu và tải như TC30, dùng các lịch và khung độc lập. Đo riêng thời gian hoàn thành yêu cầu đặt, đổi và hủy. | Với từng thao tác, ít nhất 95% tổng số yêu cầu trả kết quả thành công trong 5 giây trở xuống. |
| TC32 | Thời gian lập lịch tám tuần | Hiệu năng | Tạo lịch cho một bác sĩ, mỗi tuần một ca sáng trong tám tuần. Đo từ khi xác nhận đến khi nhận kết quả và kiểm tra số khung đã tạo. | Hoàn tất trong 10 giây trở xuống, tạo đúng 8 ca và 96 khung. |
| TC33 | Bảo vệ thông tin đăng nhập | Bảo mật, BR12 | Dùng mật khẩu thử đã biết khi đăng nhập. Kiểm tra ô nhập, giá trị lưu trong bảng tài khoản, nhật ký và trạng thái mã hóa của phiên kết nối SQL. | Ô nhập che ký tự, mật khẩu lưu dưới dạng băm, nhật ký không chứa mật khẩu rõ và kết nối SQL được mã hóa. |
| TC34 | Phản hồi khi mất kết nối | Độ tin cậy, BR12 | Trên môi trường thử riêng, bệnh nhân chọn khung trống. Tạm ngắt kết nối SQL trước khi xác nhận, sau đó khôi phục và tra lại lịch. | Ứng dụng báo lỗi lưu. Khung vẫn trống và những lịch đã lưu trước đó vẫn tra được. |
| TC35 | Sao lưu và phục hồi | Sao lưu và phục hồi | Sao lưu cơ sở dữ liệu thử đã có tài khoản, ca và lịch hẹn. Phục hồi vào cơ sở dữ liệu riêng rồi đối chiếu số bản ghi và lịch mẫu theo mã. | Số bản ghi khớp với thời điểm sao lưu. Lịch mẫu giữ đúng bệnh nhân, bác sĩ, khung giờ và trạng thái. |
| TC36 | Truy vết thay đổi | Khả năng truy vết, BR07, BR11 | Ghi mã lịch và thời gian trước khi bệnh nhân đổi hoặc hủy lịch. Ghi tài khoản và thời gian khi quản trị viên sửa ca, đổi quyền. Đối chiếu với sự kiện lịch hẹn và nhật ký thao tác. | Xác định được người thực hiện, thời điểm và đối tượng bị thay đổi cho từng thao tác. |
| TC37 | Khả năng sử dụng màn hình đặt lịch | Khả năng sử dụng | Mời người lần đầu sử dụng tìm bác sĩ, chọn giờ, đặt lịch rồi tìm lại mã vừa nhận. Ghi nhận các bước cần người hướng dẫn hỗ trợ. | Người dùng nhận biết được khung đã chọn, biết khi nào đặt thành công và tìm lại được mã lịch trong **Lịch hẹn**. |
| TC38 | Bảo trì giao diện | Khả năng bảo trì và mở rộng | Trên bản sao mã nguồn, đổi một nhãn hiển thị của màn hình đặt lịch, biên dịch và chạy bộ kiểm thử ở mục 7.3. | Chỉ cần sửa mã giao diện. Ứng dụng biên dịch được, các phép kiểm tra nghiệp vụ và luồng đặt lịch vẫn đạt. |

## 7.3. Kiểm thử tự động

Hai dự án trong thư mục `tests/` kiểm tra hệ thống ở hai mức. `AnTam.IntegrationTests` gọi các chức năng nghiệp vụ và đọc lại kết quả từ SQL Server. `AnTam.UiChecks` thực hiện một luồng đặt lịch qua cửa sổ WinForms và các hộp thoại xác nhận.

**Bảng 7.4. Phạm vi kiểm thử tự động**

| Tệp trong thư mục `tests/` | Nội dung thực hiện |
| --- | --- |
| `AnTam.IntegrationTests/Program.cs` | Tạo cơ sở dữ liệu và dữ liệu mẫu. Kiểm tra tạo ca, đặt, đổi, hủy lịch và tình huống hai kết nối cùng đặt một khung. Gọi các phép kiểm tra bổ sung bên dưới. |
| `AnTam.IntegrationTests/MoreChecks.cs` | Kiểm tra cập nhật thông tin cá nhân, đổi mật khẩu, phân quyền, danh mục bác sĩ và chuyên khoa, gia hạn quy tắc và sửa ca làm việc. |
| `AnTam.IntegrationTests/ReceptionChecks.cs` | Chuẩn bị lịch trong ngày và lịch đã qua giờ. Kiểm tra tiếp nhận, ghi nhận không đến và xử lý lời nhắc đến hạn. |
| `AnTam.UiChecks/Program.cs` | Mở WinForms, đăng nhập quản trị viên để tạo ca, chuyển sang tài khoản bệnh nhân để đặt lịch, sau đó đăng xuất và đăng nhập lại để đối chiếu mã lịch. |

**Quy trình chạy**

1. Mở Docker Desktop ở chế độ Linux containers. Tại thư mục chứa `AnTam.sln`, mở PowerShell và chạy `.\Start-AnTam.ps1 -Test`.
2. Script biên dịch năm dự án ở cấu hình Release, chờ SQL Server sẵn sàng và khởi tạo dữ liệu mẫu. Script chạy bộ tích hợp trước, sau đó chạy bộ giao diện. Mỗi bộ tạo một cơ sở dữ liệu thử riêng mang tiền tố `AnTam_Test_`.
3. Theo dõi kết quả trong PowerShell. Bộ tích hợp ghi `PASS` sau từng phép kiểm tra đạt. Bộ giao diện ghi `PASS WinForms` sau khi đối chiếu mã lịch đọc lại. Nếu một bộ trả mã lỗi, script dừng và báo tên bộ gặp lỗi.

**Bảng 7.5. Kết quả chạy ngày 03/12/2026**

| Hạng mục | Kết quả ghi nhận |
| --- | --- |
| Biên dịch Release | Năm dự án biên dịch thành công, 0 lỗi và 0 cảnh báo. |
| Kiểm thử tích hợp SQL Server | 38 phép kiểm tra đạt. Trong đó, khi hai kết nối cùng đặt một khung, chỉ một yêu cầu thành công. Khi hủy lịch, khung được giải phóng. |
| Kiểm thử giao diện WinForms | Một kịch bản đầu cuối đạt. Quản trị viên tạo ca có 12 khung. Bệnh nhân đặt lịch rồi đăng nhập lại và đọc được đúng mã `LH1`. |

Con số 38 là số phép kiểm tra do bộ tích hợp ghi nhận. Bảng 7.3 liệt kê các ca theo yêu cầu của đồ án, trong đó có những ca cần quan sát giao diện, đo tải hoặc phục hồi dữ liệu riêng. Lần chạy trên chưa cung cấp số đo hiệu năng, kết quả phục hồi hay kết quả thử với người dùng lần đầu.
