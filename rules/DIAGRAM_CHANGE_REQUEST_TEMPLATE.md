# Đề nghị sửa biểu đồ

Sao chép mẫu này vào `docs/diagram-change-requests/<so>-<mo-ta>.md` khi một task cần bổ sung phương thức, thuộc tính hoặc lời gọi nghiệp vụ chưa có trong thiết kế. Gộp các thay đổi cùng nguyên nhân vào một file.

| Mục | Nội dung |
| --- | --- |
| Task và UC/BR | `T__`, `UC__`, `BR__` liên quan |
| Trạng thái | Chờ cập nhật biểu đồ |
| Tài liệu hiện hành | Tên file, phiên bản, chương, hình và bảng liên quan |

## Thiết kế hiện tại và lý do cần sửa

Ghi lớp hoặc lifeline hiện tại và phần còn thiếu. Mô tả hành vi cần triển khai và vì sao các phương thức hoặc thuộc tính đã khai báo chưa đáp ứng hành vi đó.

## Thay đổi đề nghị

| Biểu đồ hoặc mục cần sửa | Vị trí chính xác | Nội dung cần cập nhật |
| --- | --- | --- |
| Biểu đồ lớp | Lớp, hình và mục | Tên phương thức, chữ ký, kết quả, hoặc tên và kiểu thuộc tính cần bổ sung |
| Biểu đồ tuần tự nếu luồng thay đổi | UC, lifeline, bước hoặc nhánh | Thông điệp, thứ tự gọi, điều kiện và kết quả cần bổ sung |
| Mục dữ liệu nếu thay đổi lưu trữ | Bảng, cột hoặc ràng buộc | Kiểu, null, khóa và quy tắc lưu dữ liệu cần cập nhật |

Giữ các dòng áp dụng. Ghi rõ tên đề xuất để nhóm có thể đưa vào báo cáo và Agent dùng nguyên văn sau khi cập nhật.

## Phạm vi code và kiểm thử đang chờ

Ghi lớp, lời gọi hoặc nhánh code phụ thuộc thay đổi. Nêu các kiểm thử cần chạy khi thiết kế cập nhật.

## Kết quả rà soát

Điền khi có bản cập nhật. Ghi tài liệu, phiên bản hoặc liên kết tới biểu đồ đã sửa, phần đã chốt và ngày xác nhận.
