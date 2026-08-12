using UnityEngine;

public class LightController : MonoBehaviour
{
    [Header("Cấu hình Tên Tín hiệu Y từ PLC")]
    public string lightName_01 = "Y1"; 
    public string lightName_02 = "Y2"; 

    [Header("Tham chiếu 2 Đèn (Material)")]
    public Renderer light1Renderer; 
    public Renderer light2Renderer; 

    [Header("Vật liệu màu sắc")]
    public Material onMat; 
    public Material offMat; 

    [Header("Tham chiếu 2 Đèn (Ánh sáng Đỏ)")]
    public Light light1Point; 
    public Light light2Point; 

    private void OnEnable()
    {
        Invoke(nameof(SubscribeToEvent), 0.1f); 
    }

    private void SubscribeToEvent()
    {
        if (PLCManager.Instance != null)
        {
            // SỬA ĐỔI: Dùng OnDeviceUpdated thay cho OnStateUpdated
            PLCManager.Instance.OnDeviceUpdated += HandleDeviceUpdate; 
            UpdateLights();  
        }
    }

    private void OnDisable()
    {
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.OnDeviceUpdated -= HandleDeviceUpdate; 
        }
    }

    // HÀM MỚI: Chỉ cập nhật khi Y1 hoặc Y2 có sự thay đổi
    private void HandleDeviceUpdate(string updatedDeviceName)
    {
        if (updatedDeviceName == lightName_01 || updatedDeviceName == lightName_02)
        {
            UpdateLights();
        }
    }

    private void UpdateLights()
    {
        bool isLight1On = GetStateSafe(lightName_01);
        bool isLight2On = GetStateSafe(lightName_02);

        if (light1Renderer != null) light1Renderer.material = isLight1On ? onMat : offMat; 
        if (light2Renderer != null) light2Renderer.material = isLight2On ? onMat : offMat; 

        if (light1Point != null) light1Point.enabled = isLight1On; 
        if (light2Point != null) light2Point.enabled = isLight2On; 
    }

    private bool GetStateSafe(string switchName)
    {
        if (string.IsNullOrEmpty(switchName)) return false; 
        
        if (PLCManager.Instance.switchStates.TryGetValue(switchName, out bool state)) 
        {
            return state; 
        }
        return false; 
    }
}