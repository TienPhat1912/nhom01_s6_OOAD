# Quy tắc triển khai

## Bám tài liệu nguồn

- Dùng **C# WinForms trên .NET 9**, truy cập **SQL Server** bằng `Microsoft.Data.SqlClient`. Chạy SQL Server qua `compose.yaml` và thực thi WinForms trên Windows. Đọc đặc tả chương 3, ảnh biểu đồ tuần tự chương 4, các lớp dữ liệu chương 5, mô hình quan hệ và ràng buộc chương 6 trước khi viết phần liên quan. Ảnh trong Word là một phần của thiết kế.
- Giữ nguyên ID UC01–UC28, BR01–BR12, tác nhân, điều kiện và hậu điều kiện. Mỗi task ghi được đường đi từ event đến Control, Entity và phần lưu dữ liệu. UC14 là xử lý dùng chung trong UC13/UC17.
- Xem [CONTEXT.md](CONTEXT.md) để xác định nguồn có thẩm quyền. Khi phát hiện khác biệt có tác động nghiệp vụ, ghi mục/luồng bị ảnh hưởng và bằng chứng vào `DECISIONS.md`. Tiếp tục các task độc lập khi một điểm cần xác nhận.
- Đối chiếu **Use Case Diagram → đặc tả → Sequence Diagram → Class Diagram → code** cho toàn bộ phạm vi task. Thực hiện theo [DESIGN_CONFORMANCE.md](DESIGN_CONFORMANCE.md). Mỗi lớp, thuộc tính, phương thức và quan hệ trong sơ đồ lớp phải có hiện thực tương ứng. Mỗi thông điệp nghiệp vụ và mỗi nhánh trong sơ đồ tuần tự phải truy được tới code và bằng chứng. **Bắt buộc giữ nguyên tên thực thể và tên phương thức ghi trong sơ đồ, kể cả hoa/thường.** Dùng đúng tên ở khai báo và lời gọi thực tế.
- **Sơ đồ đi trước code.** Nếu cần thêm phương thức hoặc thuộc tính vào lớp đã được mô hình hóa, tạo file Markdown đề nghị sửa biểu đồ trong `docs/diagram-change-requests/` theo [mẫu](DIAGRAM_CHANGE_REQUEST_TEMPLATE.md). Dẫn file này trong tiến độ để nhóm rà soát. Chỉ thêm vào code sau khi sơ đồ liên quan đã được sửa và nhóm xác nhận bản cập nhật. Làm theo [quy trình thay đổi thiết kế](DESIGN_CONFORMANCE.md#thay-đổi-thiết-kế-trước-khi-thêm-code).
- Báo cáo hiện có chương 1–6. Dùng [UI_MAP.md](UI_MAP.md) để bổ sung bản thiết kế giao diện theo đề chấm, với control và event của mọi luồng. Trình bày các mô tả đó trong tài liệu giao diện của dự án. Giữ báo cáo nhóm làm tài liệu nguồn.

## Quy tắc code và dữ liệu

- **Ưu tiên đúng nghiệp vụ và logic.** Chọn cách triển khai đơn giản nhất đáp ứng đầy đủ đặc tả, sơ đồ và quy tắc nghiệp vụ. Khi rút gọn code, giữ đủ điều kiện kiểm tra, thứ tự xử lý, luồng thành công, luồng thay thế, ngoại lệ và hậu điều kiện. Giữ phân quyền, tính toàn vẹn dữ liệu và ranh giới giao dịch.
- Viết phương thức có trách nhiệm rõ ràng và dùng lại logic hiện có. Giữ đường gọi dễ lần theo sơ đồ. Chỉ thêm lớp, interface hoặc tầng trung gian khi chúng có trách nhiệm cụ thể. Đặt tên rõ ý nghĩa cho điều kiện phức tạp và trình bày các nhánh theo thứ tự xử lý nghiệp vụ.

- Duy trì luồng Boundary → Control → Entity và lưu dữ liệu theo [ARCHITECTURE.md](ARCHITECTURE.md). Event handler chỉ đọc/hiển thị dữ liệu, quản lý trạng thái form và gọi use case. Nghiệp vụ, phân quyền và giao dịch tập trung ở tầng điều khiển.
- Mọi đường vào đọc/ghi kiểm tra phiên, vai trò và phạm vi bản ghi. Đọc lại quyền hiện hành khi thực thi, đặc biệt sau khi vai trò hoặc trạng thái tài khoản vừa thay đổi.
- Dùng tham số SQL, tên có nghĩa, kiểu dữ liệu rõ ràng, migrations có phiên bản và tài nguyên được giải phóng đúng vòng đời. Tách mã cấu hình và bí mật khỏi mã nguồn. Băm mật khẩu bằng cơ chế có salt chuẩn và kiểm chứng qua API tương ứng.
- Các nghiệp vụ nhiều bản ghi có một giao dịch; đọc và kiểm tra lại trong giao dịch trước khi thay đổi. Thông báo nghiệp vụ thành công sau khi commit. Toàn vẹn dữ liệu phải giữ được khi mở hai phiên bản app hoặc có thao tác đồng thời trên cùng DB.
- Kiểm tra khoảng thời gian theo một nguồn giờ chung. Giữ lịch sử, khóa ngoại, trạng thái và tính chống gửi lặp theo chương 6. Tách lỗi gửi thông báo sau commit khỏi kết quả đặt/đổi/hủy đã thành công.
- Dùng dữ liệu demo giả lập, database demo riêng tạo lại được trong SQL Server, với seed chạy lại an toàn và ngày tương đối. Tính năng demo đọc và ghi theo cùng đường chạy thật. Tool reset yêu cầu DB demo riêng và xác nhận trước khi ghi đè.
- Giữ code đang có và mẫu kiến trúc tương thích. Tận dụng logic chung. Chỉ thay đổi những gì phục vụ task. Giữ tiếng Việt nhất quán trong giao diện.

## Chu trình hoàn thành một task

1. Đọc nguồn. Liệt kê thành phần lớp, thông điệp, guard, luồng chính/thay thế, hậu điều kiện và quyền theo ID đối chiếu. Dùng [CLASS_MAP.md](CLASS_MAP.md) và [SEQUENCE_COVERAGE.md](SEQUENCE_COVERAGE.md) để rà phạm vi.
2. Kiểm tra cấu trúc hiện tại, xác định file và entry point thật. Triển khai đủ luồng, gồm trạng thái trống, lỗi và làm mới sau xung đột.
3. Chạy build và kiểm tra phù hợp. Với ràng buộc dữ liệu, dùng SQL Server thật từ Compose với database kiểm thử riêng. Với UI, chạy ứng dụng trên Windows và thao tác qua form thật.
4. Ghi vị trí code và kết quả theo từng phần tử/nhánh vào `docs/design-to-code.md`. Ghi lệnh, kết quả, đường dẫn bằng chứng và quyết định vào `PROGRESS.md`/`DECISIONS.md`. Ghi `Done` khi mọi tiêu chí của task đã đạt. Dùng `Needs Windows` cho phần hoàn tất code nhưng còn thiếu bằng chứng chạy UI. Dùng `Blocked` kèm lý do có thể kiểm chứng và tiếp tục task độc lập.
5. Trước bàn giao, rà ma trận đủ 28 UC, mở bản publish trên Windows, chạy lại kịch bản từ DB sạch và kiểm tra các thao tác có chấm thiết kế.

## commit để lưu tiến trình

Sau khi build và kiểm thử đạt, cập nhật `PROGRESS.md` thành `Done`,
rồi tạo một Git commit cục bộ trước khi chuyển sang task tiếp theo.
Commit chỉ gồm thay đổi thuộc task đó. Đặt message theo mẫu
`T05: Hoàn thành đặt lịch khám`. Chỉ push khi người dùng yêu cầu.
