# URL
string brokerUrl = "ws://103.238.69.131:8080/plc2";
















## Kiến trúc phần đấu nối dây
- Tạo một recipe các bước đấu nối dây (A-B; B-C)
- Tạo các empty obj là các cổng cắm
- Tạo một empty obj lấy danh sách các recipe tạo một biến bool cho mỗi công thức (các bước đấu dây)
- Khi các dây được nối với nhau thì kiểm tra xem có khớp với recipe không, nếu có thì biến bool tương ứng với công thức đó thành true, dây để màu xanh, nếu false thì dây sẽ để màu đỏ và biến mất sau 10s.
- Nếu tiếp tục đấu nối dây trùng với bước đã làm thì xóa phần vừa nối đi, chỉ giữ lại 1 dây nối.
- Chạy hàm kiểm tra mỗi khi đấu nối thêm một dây bất kỳ.

##
