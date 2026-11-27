# Quy tắc đối chiếu sơ đồ với mã nguồn

Áp dụng cho tất cả task triển khai. Dùng [báo cáo gốc](references/S6_Nhom01_Lan04.docx), [CLASS_MAP.md](CLASS_MAP.md), [SEQUENCE_COVERAGE.md](SEQUENCE_COVERAGE.md) và [TRACEABILITY.md](TRACEABILITY.md). Mốc M1 kiểm tra toàn bộ lớp, phương thức và nhánh liên quan tới UC trong M1. Mốc M2 kiểm tra cả 14 lớp và UC01–UC28.

## Sơ đồ lớp và khai báo C#

1. **Mỗi lớp dữ liệu trong Chương 5 được khai báo bằng đúng tên trong báo cáo, kể cả chữ hoa và chữ thường.** Dùng `LichHen`, `CaTheoNgay`, `SuKienLichHen` và các tên nguyên văn trong [CLASS_MAP.md](CLASS_MAP.md). Bảng đối chiếu dùng để chỉ vị trí khai báo, phương thức và kiểm thử. Dùng lớp kỹ thuật bổ sung cho các trách nhiệm riêng khi cần.
2. Khai báo đủ thuộc tính, kiểu dữ liệu tương đương, khóa và khả năng null. Giữ bội số, đầu liên kết, quyền sở hữu và các ràng buộc ở chương 5–6. Quan hệ có thể biểu diễn bằng khóa ngoại hoặc thuộc tính tham chiếu. Ghi cơ chế thực thi cụ thể, gồm unique index cho bội số tối đa và kiểm tra giao dịch cho bội số tối thiểu cần nhiều bản ghi. Giữ ban đầu và sau thay đổi theo các quy tắc lưu lịch sử.
3. **Khai báo và gọi từng phương thức §5.3 bằng đúng tên trên lớp tương ứng.** Ví dụ phải có `LichHen.huy()`, `LichHen.doiKhungGio(...)` và `QuyTacLich.giaHan(...)`. Giữ nguyên chính tả và hoa/thường của tên, kể cả khi phương thức async. Cấm dịch, đổi sang PascalCase, thêm hậu tố `Async` hoặc dùng alias để thay tên bắt buộc. Ánh xạ kiểu tham số và kiểu trả về sang C# khi giữ hợp đồng nghiệp vụ. Phương thức tạo được đánh dấu static trong sơ đồ phải có factory tương ứng. Chỉ chuyển trách nhiệm sang kiểu khác khi có phê duyệt thay đổi thiết kế và ghi căn cứ.
4. Đưa hành vi vào đường xử lý thật. Ví dụ `LichHen.huy()` ghi trạng thái Đã hủy và giữ mã khung cuối. Control UC18 kiểm tra quyền, điều kiện giờ rồi gọi phương thức đó, ghi sự kiện và lưu bằng một giao dịch. Các kiểm tra cần quyền, nhiều bản ghi hoặc thao tác DB thuộc Control/Infrastructure theo thiết kế.
5. Cấm dùng `NotImplementedException`, phương thức rỗng, trả hằng để vượt tiêu chí, hoặc cập nhật dữ liệu trực tiếp từ Form để bỏ qua hành vi đã mô hình hóa. Kiểm tra các phương thức trạng thái bằng test đơn vị và qua luồng ứng dụng khi có lời gọi tương ứng trong sơ đồ.

## Sơ đồ tuần tự và luồng chạy

1. Mở mọi phần ảnh của UC tại §4.2, kể cả “tiếp theo”. Liệt kê lifeline của actor, Boundary, Control và Entity. Gắn từng lifeline với Form/event, Control và kiểu C# thật. Giữ nguyên tên của thực thể có ký hiệu `«entity»`. Với thực thể phân tích tổng hợp, thành phần C# cùng tên mang hành vi trên sơ đồ. Ví dụ `LichLamViec` điều phối dữ liệu `QuyTacLich`, `MauLapTuan`, `CaTheoNgay`, `KhungGio`. Các kiểu phân tích bổ trợ dùng mô hình lưu trữ của chương 6. Actor được thể hiện qua người thao tác và phiên/vai trò, theo đúng tài liệu.
2. Liệt kê các lời gọi có ý nghĩa theo số thông điệp trong ảnh, đầu gửi/nhận, dữ liệu truyền và kết quả. Thông điệp ghi dưới dạng tên phương thức, như `xacNhanDatLich()` của UC13 và `kiemTraDieuKienDat(...)` của UC14, phải có khai báo C# cùng tên ở thành phần nhận và được gọi trong đúng luồng chạy. Dùng nguyên tên kể cả hoa/thường. Nhãn thao tác bằng câu mô tả, tên actor và thông điệp trả về được đối chiếu theo event, kết quả hoặc phản hồi tương ứng. Tên của control giao diện và helper hạ tầng nằm ngoài mô hình dùng quy ước C# của repo. Khi cần thêm thành phần vào lớp đã mô hình hóa hoặc thêm lời gọi vào luồng nghiệp vụ, áp dụng quy trình thay đổi thiết kế bên dưới. Giữ thứ tự có ý nghĩa nghiệp vụ, gồm kiểm tra quyền, xác nhận, kiểm tra lại khi ghi, commit và báo kết quả.
3. Triển khai tất cả nhánh chính, các guard của `alt`/`opt`, vòng lặp và `ref` nếu sơ đồ có. Đối chiếu cả với luồng thay thế và ngoại lệ trong Chương 3. Tách các trường hợp cùng mang một mã khi điều kiện hoặc kết quả khác nhau. Ví dụ cùng một nhánh xung đột có thể cần thử riêng ca đóng, slot đã bị chiếm và bệnh nhân có lịch giao nhau. UC14 phải được gọi dùng chung từ UC13 và UC17.
4. Với mỗi nhánh, ghi điều kiện kích hoạt, phản hồi qua UI hoặc Control, dữ liệu trước/sau và ranh giới giao dịch. Kiểm thử cả trường hợp dừng, từ chối, gửi lại, dữ liệu đổi sau preview và ghi đồng thời khi thiết kế có nêu. Nhánh bị từ chối phải chứng minh hậu điều kiện phù hợp, ví dụ giữ nguyên ca và khung đã lưu. Test/mock chỉ hỗ trợ kiểm chứng. Demo chạy qua entry point thật và SQL Server.
5. Sửa khác biệt giữa code và báo cáo ngay ở task phụ trách. Nếu hai mục nguồn mâu thuẫn về tên bắt buộc hoặc nghiệp vụ, ghi vị trí, tác động, phương án và mục cần nhóm xác nhận trong `DECISIONS.md`. Dừng việc công nhận đạt cho UC bị ảnh hưởng đến khi đã xác nhận. Tiếp tục phần độc lập.

## Thay đổi thiết kế trước khi thêm code

1. Nếu phát hiện cần thêm phương thức hoặc thuộc tính chưa có trong thiết kế của lớp đã mô hình hóa, kiểm tra báo cáo và code hiện có để xác định phần thiếu. Quy tắc áp dụng cả thành phần `private`, `static`, overload mới và thành phần khai báo ở phần khác của lớp `partial`. Nếu cần thêm hoặc đổi lời gọi trong luồng nghiệp vụ, xác định sơ đồ tuần tự liên quan.
2. Tạo một file `.md` cho thay đổi trong `docs/diagram-change-requests/`, ví dụ `docs/diagram-change-requests/001-lich-hen.md`. Dùng [mẫu đề nghị sửa biểu đồ](DIAGRAM_CHANGE_REQUEST_TEMPLATE.md) và ghi lớp, tên/chữ ký hoặc kiểu dữ liệu dự kiến, lý do, UC/BR liên quan, vị trí cần đổi và tác động. Chỉ rõ **sơ đồ lớp** cần sửa khi thêm thành phần vào lớp ở Chương 5, **sơ đồ tuần tự** cần sửa khi luồng tương tác đổi và **lược đồ dữ liệu** cần cập nhật nếu thành phần mới làm thay đổi dữ liệu lưu. Với lớp điều khiển chỉ được mô hình hóa trong sơ đồ tuần tự, yêu cầu sửa sơ đồ hoặc đặc tả mô tả lớp đó.
3. Đặt trạng thái chờ cập nhật trong file đề nghị và ghi liên kết cùng phần code bị chặn trong `PROGRESS.md`. Tiếp tục task độc lập. Chờ sơ đồ hoặc tài liệu thiết kế được cập nhật và người dùng hoặc nhóm xác nhận bản đó. Sau đó ghi kết quả vào file đề nghị, đối chiếu nguồn mới, cập nhật danh mục và kiểm thử liên quan rồi mới thêm code.
4. Việc triển khai phương thức hoặc thuộc tính đã có trong thiết kế và giữ đúng hợp đồng áp dụng quy trình task thông thường. Thành phần kỹ thuật ngoài mô hình, như control WinForms do Designer sinh, vẫn dùng theo quy ước của repo. Thành phần đó phải giữ đúng ranh giới trách nhiệm của thiết kế.

## Bằng chứng bắt buộc trong repo

Duy trì `docs/design-to-code.md` với hai bảng. Ghi tên trong nguồn, tên khai báo C# nguyên văn, đường dẫn và kết quả test đã kiểm tra được. Rà theo đúng hoa/thường trên khai báo và vị trí gọi. Hành vi và tên đều phải đạt.

**Bảng lớp**. Mỗi thuộc tính, phương thức và quan hệ có một mục đối chiếu. Có thể gom các trường cùng nhóm vào một dòng nếu ghi rõ từng trường.

| Nguồn và thành phần | Kiểu và thành phần C# | Ràng buộc SQL hoặc kiểm tra | Đường dẫn và bằng chứng |
| --- | --- | --- | --- |
| §5.3.10 · `LichHen.huy()` | `LichHen.huy()` | Đổi trạng thái, giữ khóa khung cuối | Điền đường dẫn, test và trạng thái |

**Bảng luồng**. Mỗi UC có các dòng theo message/nhánh. Có thể gom các message liên tiếp trong một dòng khi vẫn chỉ ra đủ từng message và vị trí code.

| UC, phần ảnh và message hoặc nhánh | Guard và kết quả kỳ vọng | Boundary → Control → Entity hoặc DB | Test và kết quả |
| --- | --- | --- | --- |
| UC13 · ảnh tiếp theo · 6.1.1 · `timKetQuaYeuCauDat()` | Cùng yêu cầu đã thành công trả lại mã lịch cũ trước khi xét khung đang bị chiếm | Điền handler lưu, lookup mã yêu cầu và đường trả mã | Điền test replay và kết quả |
| UC13 · ảnh tiếp theo · 6.1.2 · `datLichVaChiemChoNeuConHopLe()` và nhánh khung vừa bị chiếm | Từ chối và yêu cầu chọn lại giờ. Giữ nguyên dữ liệu lịch và trạng thái chiếm chỗ | Điền chỗ gọi UC14, kiểm tra trong transaction, kết quả chuyển về Form | Điền kiểm thử hai kết nối và kiểm tra DB |
| UC10 · ảnh tiếp theo · 7.1 · `xacNhanTaoLich()` và nhánh điều kiện vừa đổi | Xác nhận rồi kiểm tra lại phương án. Khi có xung đột, giữ nguyên dữ liệu của toàn phạm vi | Điền event xác nhận, Control dựng lại phương án, đoạn kiểm tra và rollback | Điền test thay đổi giữa preview và confirm |

Một task chỉ đạt khi lớp/phương thức có tên chính xác, được hiện thực và có bằng chứng cho mọi nhánh thuộc phạm vi. Thành phần mới phải truy được về sơ đồ hoặc thiết kế cập nhật đã xác nhận trước khi viết code. So sánh tên phân biệt hoa/thường bằng cách rà symbol trong IDE, rà khai báo trực tiếp hoặc dùng kiểm thử tương đương. Đối với phương thức được mô hình hóa là lời gọi, kiểm tra cả nơi gọi trong luồng thật. Trạng thái `Needs Windows` dùng khi đã kiểm tra phần code chạy được nhưng còn thiếu bằng chứng UI trên Windows. Bản bàn giao M1/M2 phải rà bảng theo phạm vi tương ứng và chạy các kịch bản trên bản WinForms publish.
