# Ràng buộc nghiệp vụ

Đối chiếu từng mục với §3.1.1, use case tương ứng và §6.4–6.5 của [báo cáo nhóm](references/S6_Nhom01_Lan04.docx).

| Mã | Điều bắt buộc khi triển khai |
| --- | --- |
| BR01 | Bệnh nhân tự đăng ký và tạo hồ sơ liên kết trong cùng giao dịch. Quản trị viên cấp tài khoản nội bộ. Kiểm tra vai trò và phạm vi hồ sơ ở cả danh sách, chi tiết và ghi. Nhân viên xác định hồ sơ đích trước khi hỗ trợ; bác sĩ chỉ xem lịch gắn với mình. |
| BR02 | Lịch định kỳ có thứ, ca và ngày đầu/cuối tính cả hai biên. Ngày bắt đầu không trước hôm nay, ca được tạo/thay đổi chưa bắt đầu. Mẫu thứ Hai = 1 đến Chủ nhật = 7. Ca sáng 07:00–11:00, ca chiều 13:00–17:00, 20 phút mỗi lượt, 12 khung mỗi ca chuẩn. Ca bổ sung có thể ngoài khoảng định kỳ. Gia hạn chỉ thêm ca thiếu sau ngày kết thúc cũ. |
| BR03 | Chỉ đặt khung chưa bắt đầu, còn trống, đang mở, thuộc ca đang mở và bác sĩ/chuyên khoa còn hoạt động. Ca của cùng bác sĩ không trùng khóa kể cả ca đã đóng và không chồng lấn. Khung đủ 20 phút, nằm trọn ca và không chồng lấn. Xem giờ trống chỉ đọc. |
| BR04 | Lịch bệnh nhân còn hiệu lực không được giao nhau, kể cả khác bác sĩ. Với khoảng `[start, end)`, giao nhau khi `existingStart < newEnd && newStart < existingEnd`. Đổi lịch loại trừ chính lịch đang đổi. |
| BR05 | Sau commit thành công, một lịch đặt mới có trạng thái Đã xác nhận. Chỉ Đã xác nhận và Đã tiếp nhận chiếm khung. Đã tiếp nhận dùng cho nghiệp vụ tiếp nhận. |
| BR06 | Chỉ đổi/hủy lịch Đã xác nhận. Bệnh nhân được thao tác khi thời điểm bắt đầu cách hiện tại ít nhất 2 giờ. Nhân viên hỗ trợ trước giờ bắt đầu và bắt buộc có lý do. Kiểm tra trên giờ của lịch hiện tại và kiểm tra lại khi lưu. |
| BR07 | Đặt/đổi/hủy ghi lịch, trạng thái chiếm khung suy ra từ lịch, sự kiện và thay đổi lần nhắc theo cùng giao dịch. Đổi giữ mã, mở lại khả năng đặt khung cũ nếu đủ điều kiện. Hủy giữ bản ghi, tham chiếu khung cuối và lịch sử. Gửi lại cùng yêu cầu đã thành công không tạo bản ghi nghiệp vụ mới. |
| BR08 | Nhân viên đối chiếu đúng bệnh nhân và lịch. Nhận lịch Đã xác nhận vào đúng ngày khám và trước giờ kết thúc khung. Ghi Không đến khi `now >= end` nếu lịch vẫn Đã xác nhận và chưa tiếp nhận. Hai kết quả loại trừ nhau, lặp lại trả trạng thái đã có theo đặc tả. |
| BR09 | Sửa một ngày chỉ tác động ca đã chọn và đánh dấu chỉnh riêng. Đóng riêng khung cũng đánh dấu ca chỉnh riêng. Sửa định kỳ từ ngày hiệu lực giữ ca trước mốc, ca đóng, ca chỉnh riêng và ca bổ sung. Kiểm tra cả ca giữ lại, bác sĩ/chuyên khoa, chồng lấn và lịch sử. Có lịch Đã xác nhận bị tác động thì ngừng và để nhân viên xử lý UC17/18 theo BR06. Không tác động lịch Đã tiếp nhận hoặc sửa/xóa thời gian khung đã được tham chiếu bởi lịch/sự kiện. Mọi xung đột từ chối toàn bộ. UC11 mở lại đúng phạm vi chưa bắt đầu, giữ mã/giờ/lịch sử và cờ chỉnh riêng. |
| BR10 | Thông báo nội bộ khi đặt, đổi, hủy thành công. Lịch còn đủ thời gian được nhắc trước 1 giờ. Tham chiếu đúng sự kiện đặt/đổi gần nhất. Đổi/hủy ngừng lần nhắc chưa xử lý; khi chạy worker kiểm tra lại trạng thái và thời điểm trước khi tạo thông báo. Mỗi sự kiện/loại chỉ một thông báo. |
| BR11 | Giữ mã tài khoản/bác sĩ/chuyên khoa và đăng nhập duy nhất theo nguồn. Cập nhật và phân quyền lưu người/thời điểm. Ngừng hoạt động giữ liên kết lịch sử, từ chối nếu ảnh hưởng lịch theo BR09. Duy trì ít nhất một quản trị viên đang hoạt động. |
| BR12 | Từ chối khi phiên hoặc quyền không hợp lệ. Mật khẩu băm có salt. Lỗi ghi rollback và phản hồi rõ, không báo thành công trước commit. Khi chưa rõ kết quả sau mất kết nối, tra cứu lại bằng mã yêu cầu. |

## Chuyển trạng thái lịch hẹn

| Thao tác | Trước | Sau | Ảnh hưởng |
| --- | --- | --- | --- |
| Đặt UC13 | Chưa có | Đã xác nhận | Chiếm khung được chọn sau commit. |
| Đổi UC17 | Đã xác nhận | Đã xác nhận | Cùng mã, chuyển chỗ. Sự kiện lưu cả khung cũ và mới. |
| Hủy UC18 | Đã xác nhận | Đã hủy | Giải phóng. Giữ khung cuối trên lịch; khung sau trong sự kiện để trống. |
| Tiếp nhận UC19 | Đã xác nhận | Đã tiếp nhận | Giữ chiếm chỗ và thời điểm/người thực hiện. |
| Không đến UC20 | Đã xác nhận | Không đến | Không còn chiếm chỗ; giờ đã kết thúc nên không đặt vào giờ đó. |

## Chi tiết về phương án lịch làm việc

- UC10 tạo mới theo quy tắc hoặc ca bổ sung. UC11 gồm sửa một ngày, sửa định kỳ, gia hạn, mở lại. UC12 đóng một khung hoặc cả ca theo ngày. Hiển thị phương án trước xác nhận và chạy kiểm tra lại lúc lưu. Giữ trạng thái và dữ liệu cũ nếu người dùng dừng hoặc toàn phương án bị từ chối.
- Khi sửa định kỳ, tạo quy tắc kế tiếp từ ngày hiệu lực và kết thúc quy tắc cũ ngày trước đó. Nếu thay toàn bộ, giữ khoảng cũ và chuyển cờ đang áp dụng thành sai. Giữ tham chiếu quy tắc nguồn của ca được bảo toàn. Gia hạn từ sau ngày kết thúc cũ, bỏ qua ca đã có kể cả ca đóng.
- Chỉ đóng toàn bộ ca khi phạm vi được chọn hợp lệ. Kết quả đóng một ngày giữ các tuần sau. Mở đúng ca/khung được xác nhận, giữ trạng thái đóng của khung ngoài phạm vi và giữ lịch hẹn đã hủy. Thiết kế thao tác và xác nhận theo nhánh UC11/12.
