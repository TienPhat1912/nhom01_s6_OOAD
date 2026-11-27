# Ngữ cảnh dự án

**Hệ thống quản lý đặt lịch khám** của Nhóm 01, đồ án Phân tích thiết kế hướng đối tượng. WinForms target .NET 9, dùng SQL Server chạy trong Docker Compose. Bệnh nhân chọn thời gian khám, nhân viên hỗ trợ đặt và tiếp nhận, bác sĩ theo dõi lịch, quản trị viên duy trì dữ liệu và lịch làm việc.

## Nguồn và cách đối chiếu

| Nguồn | Phạm vi áp dụng |
| --- | --- |
| [261_BaoCaoCuoiKi.docx](references/261_BaoCaoCuoiKi.docx) | 3 điểm demo gồm 1 điểm nghiệp vụ chính chạy đúng, đủ và 2 điểm cho một nhóm quản lý được chọn. Trong 2 điểm đó, 0,5 cho chạy đúng và 1,5 cho đúng thiết kế. Giảng viên chỉ định thao tác cụ thể trong nhóm. 7 điểm còn lại thuộc quyển báo cáo. |
| [S6_Nhom01_Lan04.docx](references/S6_Nhom01_Lan04.docx), §2.2–2.3 | Phạm vi nghiệp vụ và yêu cầu phi chức năng. |
| Báo cáo nhóm §3.1.1, Bảng 3.2 và §3.3 | BR01–BR12, UC01–UC28, tác nhân, điều kiện, luồng chính/thay thế, hậu điều kiện. |
| Báo cáo nhóm §4.2, §5.2–5.4, §6.2–6.5 | Sequence Diagram, lớp/quan hệ, mô hình dữ liệu vật lý cần hiện thực và các ràng buộc. |
| Bộ hướng dẫn | Các mặc định kỹ thuật, thiết kế UI đề xuất, thứ tự task, cách kiểm thử và kịch bản demo. |

Chỉ dẫn mới từ người dùng quyết định phạm vi được giao và stack bắt buộc. Tài liệu chấm quyết định tiêu chí demo. Báo cáo nhóm quyết định hành vi và thiết kế nghiệp vụ. Nếu chương 3–6 mâu thuẫn về một hành vi, ghi cả hai vị trí, tác động và phương án trong `DECISIONS.md` để nhóm chốt trước khi công nhận luồng phù hợp thiết kế.

## Vai trò

| Vai trò | Phạm vi |
| --- | --- |
| Bệnh nhân | Tự đăng ký. Đăng nhập, quản lý hồ sơ cá nhân, tra cứu, quản lý lịch và xem thông báo của chính mình. |
| Nhân viên | Tra cứu và xác định đúng bệnh nhân/lịch; hỗ trợ đặt, đổi, hủy; tiếp nhận hoặc ghi nhận Không đến. Tra cứu giờ trống qua UC08. |
| Bác sĩ | Đăng nhập, quản lý thông tin cá nhân; xem lịch làm việc và lịch hẹn gắn với chính mình. |
| Quản trị viên | Điều phối lịch làm việc, cấp và cập nhật tài khoản, phân quyền, quản lý bác sĩ và chuyên khoa. Quyền đọc lịch bị ảnh hưởng chỉ phục vụ quản lý lịch làm việc/dữ liệu nền theo đặc tả. |

“Người dùng” trong sơ đồ là tác nhân khái quát của bốn vai trò. Nhắc lịch là xử lý nội bộ. Chẩn đoán, bệnh án, kê đơn, xét nghiệm, thanh toán và gửi SMS/email nằm ngoài phạm vi.

## Khái niệm cần giữ

- **Quy tắc lịch** chứa bác sĩ và khoảng ngày áp dụng. **Mẫu lặp tuần** chỉ thứ và ca. **Ca theo ngày** là lần làm việc có ngày cụ thể, thuộc quy tắc hoặc bổ sung riêng. **Khung giờ** là khoảng 20 phút trong ca. **Lịch hẹn** gắn bệnh nhân với khung giờ đã chọn.
- Ca sáng 07:00–11:00, ca chiều 13:00–17:00. Mỗi ca chuẩn có 12 lượt. Giữ cả lịch hẹn, lịch sử thay đổi và dữ liệu được tham chiếu khi hủy hoặc ngừng hoạt động.
- Trạng thái lịch hẹn gồm **Đã xác nhận**, **Đã hủy**, **Đã tiếp nhận** và **Không đến**. Slot khả dụng phụ thuộc giờ, trạng thái mở của ca/khung, hoạt động của bác sĩ/chuyên khoa và lịch đang chiếm chỗ.

## Phạm vi bàn giao

| Mốc | Yêu cầu |
| --- | --- |
| M1 · Demo ưu tiên | UC02, UC05–UC18 qua các entry point cần thiết, trong đó **UC13 + UC14** là nghiệp vụ chính, **UC09–UC12** là nhóm quản lý đề xuất. Có hồ sơ, tài khoản, lịch và DB demo trên SQL Server từ Compose. Nhánh hỗ trợ đổi/hủy cho phép trình diễn cách xử lý lịch đang cản thao tác quản lý. |
| M2 · Đủ phạm vi kế hoạch | Hoàn thành UC01–UC28, giải quyết các nhánh ngoại lệ, cập nhật bản đối chiếu code–thiết kế và tài liệu control/event cho mọi màn hình. Có build/publish Windows, Docker Compose đã kiểm tra, hướng dẫn chạy, seed, kiểm thử và kết quả đo mục tiêu phi chức năng. |

Nhóm quản lý dự phòng khi cần gồm **tài khoản và phân quyền** (UC22–UC24), **bác sĩ** (UC25–UC26) hoặc **chuyên khoa** (UC27–UC28). Khi nhóm chọn hoặc giảng viên yêu cầu chức năng khác, thay phần trình diễn qua luồng tương ứng trong [DEMO.md](DEMO.md). 
