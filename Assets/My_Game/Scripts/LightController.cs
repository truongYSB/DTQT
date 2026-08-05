using UnityEngine;

public class LightController : MonoBehaviour
{
    [Header("Cấu hình Tên Tín hiệu Y từ PLC")]
    // Tên này phải khớp với chuỗi (string) mà MQTT gửi về, ví dụ: "Y1_ON" -> key là "Y1"
    public string lightName_01 = "Y1"; 
    public string lightName_02 = "Y2"; 

    [Header("Tham chiếu 2 Đèn (Material)")]
    public Renderer light1Renderer; //[cite: 6]
    public Renderer light2Renderer; //[cite: 6]

    [Header("Vật liệu màu sắc")]
    public Material onMat; //[cite: 6]
    public Material offMat; //[cite: 6]

    [Header("Tham chiếu 2 Đèn (Ánh sáng Đỏ)")]
    public Light light1Point; //[cite: 6]
    public Light light2Point; //[cite: 6]

    private void OnEnable()
    {
        Invoke(nameof(SubscribeToEvent), 0.1f); //[cite: 6]
    }

    private void SubscribeToEvent()
    {
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.OnStateUpdated += UpdateLights; //[cite: 6, 7]
            UpdateLights();  //[cite: 6]
        }
    }

    private void OnDisable()
    {
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.OnStateUpdated -= UpdateLights; //[cite: 6, 7]
        }
    }

    private void UpdateLights()
    {
        // Đọc trực tiếp trạng thái Y từ PLC, không tự tính toán logic nữa
        bool isLight1On = GetStateSafe(lightName_01);
        bool isLight2On = GetStateSafe(lightName_02);

        // CẬP NHẬT VẬT LIỆU
        if (light1Renderer != null) light1Renderer.material = isLight1On ? onMat : offMat; //[cite: 6]
        if (light2Renderer != null) light2Renderer.material = isLight2On ? onMat : offMat; //[cite: 6]

        // CẬP NHẬT POINT LIGHT ĐỎ
        if (light1Point != null) light1Point.enabled = isLight1On; //[cite: 6]
        if (light2Point != null) light2Point.enabled = isLight2On; //[cite: 6]
    }

    private bool GetStateSafe(string switchName)
    {
        if (string.IsNullOrEmpty(switchName)) return false; //[cite: 6]
        
        // Đọc từ Dictionary switchStates do PLCManager cập nhật thông qua OnMessageReceivedWebGL[cite: 6, 7]
        if (PLCManager.Instance.switchStates.TryGetValue(switchName, out bool state)) //[cite: 6]
        {
            return state; //[cite: 6]
        }
        return false; //[cite: 6]
    }
}