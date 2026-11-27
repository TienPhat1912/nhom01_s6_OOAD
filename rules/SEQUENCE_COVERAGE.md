# Chỉ mục kiểm tra luồng theo use case

Dùng cùng [TRACEABILITY.md](TRACEABILITY.md) và [quy tắc đối chiếu](DESIGN_CONFORMANCE.md). Số phần ảnh trỏ tới §4.2 trong báo cáo. Mã nhánh là số bước của đặc tả chương 3. Đọc điều kiện đầy đủ trong đặc tả. Một mã có thể bao gồm nhiều trường hợp cần thử riêng.

Tạo đối chiếu thêm cho từng guard, message, kết quả trả về và nhánh lồng trong ảnh khi triển khai. Giữ nguyên tên của mọi lời gọi có tên phương thức ở ảnh, cả tại khai báo và nơi gọi. Ví dụ UC13 có nhánh gửi lại của sequence; ghi và kiểm thử nhánh đó dù đặc tả UC13 không gắn cho nó một mã riêng.

| UC | Phần ảnh sequence cần mở | Bước luồng chính trong đặc tả | Mã luồng thay thế hoặc ngoại lệ |
| --- | --- | --- | --- |
| UC01 | 1 | 1–5 | 3a, 3b |
| UC02 | 1 | 1–5 | 3a, 3b |
| UC03 | 1 | 1–5 | 3a, 2a |
| UC04 | 1 | 1–5 | 3a, 3b |
| UC05 | 1 | 1–5 | 3a, 4a |
| UC06 | 1 | 1–5 | 3a, 4a |
| UC07 | 1 | 1–4 | 2a, 3a |
| UC08 | 1 | 1–5 | 3a, 4a |
| UC09 | 1 | 1–4 | 3a, 3b |
| UC10 | 2 | 1–7 | 1a, 4a, 4b, 4c, 4d, 4e, 5a, 6a, 6b |
| UC11 | 2 | 1–8 | 2a, 2b, 2c, 3a, 4a, 4b, 4c, 4d, 4e, 4f, 5a, 6a, 7a |
| UC12 | 2 | 1–6 | 3a, 3b, 3c, 4a, 5a |
| UC13 | 2 | 1–7 | 1a, 5a, 6a, 4a, 6b |
| UC14 | 1 | 1–6 | 2a, 3a, 4a, 5a |
| UC15 | 1 | 1–5 | 3a, 4a, 5a |
| UC16 | 1 | 1–5 | 2a, 3a, 5a |
| UC17 | 2 | 1–7 | 1a hoặc 5a, 2a, 2b, 4a, 3a |
| UC18 | 2 | 1–6 | 1a hoặc 4a, 2a, 3a, 1b hoặc 4b |
| UC19 | 2 | 1–6 | 1a, 4a, 4b, 4c, 4d |
| UC20 | 1 | 1–6 | 4a, 4b, 4c, 5a |
| UC21 | 2 | 1–5 | 2a, 4a, 4b |
| UC22 | 2 | 1–6 | 3a, 3b, 3c, 4a |
| UC23 | 2 | 1–5 | 3a, 3b, 3c, 5a |
| UC24 | 2 | 1–6 | 3a, 3b, 3c, 4a |
| UC25 | 2 | 1–5 | 3a, 3b, 3c, 4a |
| UC26 | 2 | 1–6 | 3a, 3b, 3c, 3d, 4a, 5a |
| UC27 | 1 | 1–5 | 3a, 3b, 4a |
| UC28 | 2 | 1–6 | 3a, 3b, 3c, 4a, 5a |
