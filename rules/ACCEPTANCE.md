# Tiêu chí nghiệm thu

Chạy kiểm thử tự động cho điều kiện biên và dữ liệu đồng thời. Chạy kịch bản UI bằng bản Windows thực tế. Mỗi kết quả ghi môi trường, dữ liệu, thao tác, kỳ vọng, kết quả, trạng thái và bằng chứng. Với kiểm tra lỗi ghi, chụp hoặc truy vấn ảnh trước/sau của các bảng liên quan.

| ID | Phạm vi | Kỳ vọng cần kiểm tra |
| --- | --- | --- |
| A01 | UC02 · phiên và quyền | Bốn vai trò đến đúng menu, quyền và hồ sơ. Sai tên/mật khẩu có lỗi chung. Tài khoản ngừng hoạt động và phiên hết hiệu lực bị chặn; đăng xuất/đổi người dùng xóa phiên cũ. Gọi Control sai vai trò cũng bị chặn. |
| A02 | UC01, UC03, UC04 | Đăng ký tạo đúng một tài khoản bệnh nhân/hồ sơ. Tên trùng sau chuẩn hóa hoặc lỗi nửa chừng không tạo bản ghi dở. Tự chỉnh hồ sơ được phép, hủy chỉnh giữ nguyên. Mật khẩu cũ sai/chính sách sai giữ hash cũ; mật khẩu mới đăng nhập được sau cập nhật. |
| A03 | UC05–UC08 | Lọc chuyên khoa, bác sĩ, hồ sơ công khai và khung theo ngày. Loại ca/khung đóng, đã bắt đầu, có lịch chiếm hoặc bác sĩ/chuyên khoa ngừng. Lịch Không đến/Đã hủy không chiếm; vẫn áp giờ bắt đầu và cờ mở. Đọc danh sách không giữ chỗ. |
| A04 | UC09 | Bác sĩ chỉ xem của mình, quản trị viên chọn bác sĩ, nhân viên bị từ chối. Hiển thị ca bổ sung ngoài kỳ, ca đóng/chỉnh riêng, nguồn và trạng thái rỗng khi ngày ngoài phạm vi. |
| A05 | UC10 | Chọn ca/tuần và khoảng ngày có đủ hai biên, 12 lượt mỗi ca chuẩn. Thêm ca ngoài kỳ. Trùng ca đóng, ca đã bắt đầu, ngày không khớp, bỏ xác nhận và gửi lại cùng nội dung. Khi một ngày xung đột, không tạo ca nào của toàn yêu cầu. |
| A06 | UC11 | Sửa một ngày giữ quy tắc gốc. Khi sửa định kỳ, giữ phần trước ngày hiệu lực, ca đóng/chỉnh riêng/bổ sung, kể cả ca đã mở lại nhưng vẫn chỉnh riêng. Tạo quy tắc kế tiếp và lưu đúng biên. Gia hạn chỉ thêm ca thiếu và không mở lại ca đóng. Mở lại đúng phạm vi giữ mã/giờ/lịch sử. |
| A07 | UC12 | Đóng một khung chưa bắt đầu, đánh dấu ca chỉnh riêng. Đóng cả ca hợp lệ đổi trạng thái đúng ngày. Đóng ca đã bắt đầu, thiếu lý do, bỏ xác nhận hoặc đã đóng có phản hồi phù hợp. Quy tắc và tuần sau được giữ nguyên. |
| A08 | UC11–UC12, BR09 | Từ chối nếu phương án chồng ca được giữ lại, ảnh hưởng lịch Đã xác nhận/Đã tiếp nhận hoặc sửa/xóa giờ có tham chiếu từ lịch/sự kiện. Đặt lịch sau preview khiến confirm phải từ chối toàn phạm vi. Xử lý lịch Đã xác nhận bằng UC17/18 theo BR06 rồi preview lại. |
| A09 | UC13–UC14 | Đặt cho bản thân và đặt hộ sau đối chiếu bệnh nhân. Lịch Đã xác nhận, mã, sự kiện và trạng thái chiếm tồn tại khi mở lại. Từ chối khi bỏ xác nhận, hồ sơ không hợp lệ hoặc ca/khung vừa được đóng. Từ chối lịch giao nhau giữa hai bác sĩ, cho phép hai khoảng chạm đầu mút. |
| A10 | UC13–UC14 · tranh chấp | Chạy hai kết nối đồng thời giành cùng slot và chạy hai slot giao nhau cho cùng bệnh nhân. Mỗi thử nghiệm chỉ có một thành công và không có bản ghi lệch. Cùng mã/cùng nội dung trả mã lịch gốc, cùng mã/khác nội dung bị từ chối. |
| A11 | UC15–UC16 | Lọc/xem chi tiết đúng phạm vi. Bệnh nhân không xem được lịch người khác; bác sĩ xem lịch gắn với mình và không sửa; nhân viên tra mã hoặc hồ sơ/ngày và tự đối chiếu. Trạng thái mới được tải khi mở lại. |
| A12 | UC17–UC18 | Mốc bệnh nhân đúng 2 giờ được, dưới 2 giờ bị từ chối. Nhân viên cần lý do và trước giờ bắt đầu. Đổi giữ mã lịch, giải phóng khung cũ, lưu trước/sau, chọn chính khung cũ không sinh sự kiện. Khi slot mới bị giữ, lịch cũ giữ nguyên. Hủy giải phóng khung và giữ lịch/sự kiện, lặp lại không ghi thêm. Thử đổi hoặc hủy lịch đã tiếp nhận/không đến. |
| A13 | UC19–UC20 | Đúng ngày và trước giờ kết thúc cho tiếp nhận đã đối chiếu. Sai ngày hoặc đúng giờ kết thúc bị từ chối tiếp nhận. Ghi Không đến tại giờ kết thúc hoặc sau đó, trước đó bị từ chối. Thử trùng thao tác, sai vai trò, hủy lịch và hai phiên cạnh tranh. Chỉ một trạng thái cuối và một sự kiện tương ứng. |
| A14 | UC21 và BR10 | Thông báo đặt/đổi/hủy đúng chủ sở hữu; một thông báo cho mỗi sự kiện/loại. Lịch đặt đủ sớm có nhắc theo mốc trước 1 giờ, đúng biên theo D04. Đổi/hủy/tiếp nhận làm nhắc cũ vô hiệu. Quét bù hợp lệ khi mở lại, không nhắc khi đã qua giờ khám. Lỗi tạo thông báo không làm mất lịch. |
| A15 | UC25–UC28 | Tạo/sửa danh mục thật, kiểm tra mã trùng, chuyên khoa không hoạt động và quyền. Ngừng hoạt động khi lịch còn bị ảnh hưởng thì từ chối. Ngừng hợp lệ giữ tham chiếu/lịch sử. Thay đổi không tự tạo tài khoản, ca mới hoặc hủy lịch. |
| A16 | UC22–UC24 | Cấp tài khoản, sửa dữ liệu và cấp quyền qua ba luồng. Từ chối tên trùng và hồ sơ bác sĩ không tồn tại/đã gắn. Quyền mới có hiệu lực ở lần truy cập sau. Hai phiên cập nhật đồng thời không loại được quản trị viên hoạt động cuối cùng. Nhật ký có tác nhân/thời điểm. |
| A17 | T01, T04–T06, NFR | Khởi tạo/nâng cấp DB, thử fault giữa các lần ghi, không báo thành công trước commit. Xung đột khóa có timeout hữu hạn. Kiểm tra lại theo mã yêu cầu khi chưa rõ kết quả. Không duplicate sau gia hạn/replay, giữ FK và khôi phục DB demo từ bản sao. |
| A18 | T12 · Compose, Windows và đo tải | Chạy SQL Server qua Compose, kiểm tra healthcheck và dữ liệu qua down/up. Chạy bản publish, mở tất cả menu theo vai trò, chạy kịch bản M1/M2, rà control/event và ảnh minh họa. Đo chỉ tiêu bên dưới, ghi dữ liệu đo và kết quả thực tế. |

## Kiểm tra phù hợp thiết kế

- M1 rà từng lớp, thuộc tính, phương thức và quan hệ được dùng trong nhóm demo. Đối chiếu từng lời gọi và nhánh của các UC thuộc M1. M2 rà đủ 14 lớp và 28 use case.
- Xác nhận lớp và phương thức giữ đúng tên từ sơ đồ, phân biệt hoa/thường ở khai báo và nơi gọi. Rà phương thức/thuộc tính thêm vào các lớp đã mô hình hóa để xác nhận có file `.md` đề nghị sửa biểu đồ và sơ đồ liên quan đã được cập nhật, xác nhận trước khi viết code. `docs/design-to-code.md` ghi tên, đường dẫn code thật và kết quả test cho từng nhánh. Danh sách A01–A18 là nhóm kiểm tra. Mở rộng mỗi nhóm bằng các trường hợp trong ảnh và đặc tả theo [DESIGN_CONFORMANCE.md](DESIGN_CONFORMANCE.md).

## Kiểm thử đồng thời và lỗi ghi

- Dùng một database kiểm thử riêng trên SQL Server thật từ Compose, ít nhất hai connection riêng và đồng bộ điểm bắt đầu thao tác ở A10. Chạy A08 bằng hai phiên WinForms hoặc một phiên UI và một lời gọi Application hợp lệ dùng cùng DB. Kiểm tra số lịch có hiệu lực, sự kiện và dữ liệu trước/sau; dùng đồng hồ kiểm thử để cố định thời gian.
- Lặp lại kiểm thử với SQL Server Compose trên máy demo. Xác minh connection runtime đọc/ghi theo quyền, migrations/seed chạy bằng cấu hình riêng, volume giữ dữ liệu sau down/up và file .bak khôi phục được.
- Tạo lỗi có kiểm soát trong DB/test harness sau một thay đổi nhưng trước commit. Xác minh rollback của lịch hẹn, sự kiện, lịch nhắc, nhật ký và ca/khung liên quan. Kiểm tra lại đường retry với cùng mã yêu cầu.
- Kiểm tra quyền ở Application bằng input ngoài phạm vi và ở WinForms qua menu/đường vào. Kiểm tra mốc giờ, xung đột và thao tác hủy trên DB thật.

## Chỉ tiêu phi chức năng từ §2.2.3

| Chỉ tiêu | Cách ghi nhận |
| --- | --- |
| Ít nhất 95% yêu cầu đăng nhập, tra cứu và xem lịch trong 3 giây | Đo từ lúc gửi đến lúc nhận kết quả, với 20 phiên truy cập đồng thời và ít nhất 5.000 lịch hẹn thử nghiệm. Ghi kích cỡ dữ liệu, loại request, cấu hình và tỷ lệ trong ngưỡng. |
| Ít nhất 95% yêu cầu đặt, đổi hoặc hủy trong 5 giây | Dùng cùng quy mô. Đo theo từng loại thao tác, ghi lượng lỗi/xung đột và xác minh toàn vẹn sau tải. |
| Lập lịch 8 tuần cho một bác sĩ trong 10 giây | Đo request tạo lịch thực tế với phạm vi và số ca/khung được ghi rõ. |
| An toàn, độ tin cậy, sao lưu và truy vết | Băm mật khẩu, kiểm tra phiên/phạm vi, bảo vệ dữ liệu khi có truyền qua mạng theo triển khai, rollback và nhật ký. Thử backup rồi restore và mở DB kiểm tra toàn vẹn. |

Ghi cấu hình và điều kiện đo. Hiệu năng và GUI chỉ được xác nhận sau lần chạy tương ứng. Khi đang ở môi trường ngoài Windows, vẫn chạy kiểm thử tầng dùng chung và build đích Windows nếu SDK/toolchain hỗ trợ, sau đó ghi `Needs Windows` cho lần chạy giao diện.
