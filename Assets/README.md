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
Để bắn được raycast qua panel