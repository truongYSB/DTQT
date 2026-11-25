# URL
string brokerUrl = "ws://103.238.69.131:8080/plc2";
# GameStep.cs 
Đây là lớp cha xử lý việc đổi màu Button. Mọi script của các bước (1, 2, 3...) đều sẽ kế thừa từ script này để tự động có tính năng UI.
# StepManager.cs
Script này chịu trách nhiệm duyệt qua các bước theo thứ tự. Nếu Bước 1 sai, nó sẽ tự động chặn và Reset Bước 2.
# Step1_Wiring.cs
Script này chỉ chuyên lo việc hỏi CircuitManager xem dây nối đúng chưa.
# Step2_PLC.cs
Script này hiển thị thông báo ở Panel 3 và kiểm tra biến trạng thái (tạm thời luôn true).
## Triển khai cơ chế trong hàm TurnOffAllLights()
Bây giờ, tại bất kỳ script nào đang chứa hàm TurnOffAllLights() (ví dụ như CircuitManager hoặc LightManager), bạn chỉ cần tìm toàn bộ các nút bấm và gọi hàm ForceTurnOff() của chúng.

public void TurnOffAllLights()
{
    // 1. Logic tắt các đèn LED hiển thị trên môi trường 3D của bạn (nếu có)
    // LightManager.Instance.TurnOffAllLights();
    
    // 2. TÌM VÀ ÉP TẮT TOÀN BỘ CÔNG TẮC UI
    // FindObjectsOfType sẽ quét toàn bộ Scene để tìm tất cả các script UnityIoTControl
    UnityIoTControl[] allSwitches = FindObjectsOfType<UnityIoTControl>();
    
    foreach (UnityIoTControl sw in allSwitches)
    {
        sw.ForceTurnOff();
    }

    Debug.Log("ĐÃ NGẮT TOÀN BỘ ĐÈN VÀ RESET TẤT CẢ CÔNG TẮC VỀ OFF!");
}

# RenderTextureWiring
Để bắn được raycast qua panel (UI)

# Ladder xoay motor
// =========================================================================
// NETWORK 0: KHỞI TẠO THÔNG SỐ BAN ĐẦU (Chạy 1 lần khi PLC bật RUN)
// =========================================================================
   M8002
---| |-----------------------------------------------------[ MOV K3200 D100 ]
   (Initial Pulse)                                         (Gán D100 = 3200 xung)
 |
 |---------------------------------------------------------[ MOV K1600 D102 ]
 |                                                         (Gán D102 = 1600 Hz)
 |
 |---------------------------------------------------------[ MOV K-3200 D104 ]
                                                           (Gán D104 = -3200 xung)

// =========================================================================
// NETWORK 10: ĐIỀU KHIỂN CHẠY THUẬN
// =========================================================================
    M1
---| |----------------------------------------------[ DRVI D100 D102 Y002 Y003 ]
 (Từ WebGL)

// =========================================================================
// NETWORK 20: ĐIỀU KHIỂN CHẠY NGHỊCH
// =========================================================================
    M2
---| |----------------------------------------------[ DRVI D104 D102 Y002 Y003 ]
 (Từ WebGL)















## Kiến trúc phần đấu nối dây
- Tạo một recipe các bước đấu nối dây (A-B; B-C)
- Tạo các empty obj là các cổng cắm
- Tạo một empty obj lấy danh sách các recipe tạo một biến bool cho mỗi công thức (các bước đấu dây)
- Khi các dây được nối với nhau thì kiểm tra xem có khớp với recipe không, nếu có thì biến bool tương ứng với công thức đó thành true, dây để màu xanh, nếu false thì dây sẽ để màu đỏ và biến mất sau 10s.
- Nếu tiếp tục đấu nối dây trùng với bước đã làm thì xóa phần vừa nối đi, chỉ giữ lại 1 dây nối.
- Chạy hàm kiểm tra mỗi khi đấu nối thêm một dây bất kỳ.

##
