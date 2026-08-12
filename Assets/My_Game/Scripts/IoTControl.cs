using UnityEngine;
using UnityEngine.UI;

public class UnityIoTControl : MonoBehaviour
{
    [Header("Cấu Hình Công Tắc")]
    [Tooltip("Tên của công tắc này (vd: M0, M1)")]
    public string switchName; 

    private Image buttonImage; 
    private bool isWaitingForResponse = false;

    private void Awake()
    {
        buttonImage = GetComponent<Image>(); 
    }

    private void OnEnable()
    {
        Invoke(nameof(SubscribeToEvent), 0.1f); 
    }

    private void SubscribeToEvent()
    {
        if (PLCManager.Instance != null) 
        {
            // SỬA ĐỔI: Đăng ký lắng nghe sự kiện đích danh có kèm tên thiết bị
            PLCManager.Instance.OnDeviceUpdated += HandleDeviceUpdate; 
            UpdateUIState(); 
        }
    }

    private void OnDisable()
    {
        if (PLCManager.Instance != null) 
        {
            PLCManager.Instance.OnDeviceUpdated -= HandleDeviceUpdate; 
        }
    }

    // HÀM MỚI: Bộ lọc kiểm tra xem có đúng tên của nút này đang được cập nhật không
    private void HandleDeviceUpdate(string updatedDeviceName)
    {
        if (updatedDeviceName == switchName)
        {
            UpdateUIState();
        }
    }

    public void UpdateUIState()
    {
        isWaitingForResponse = false;

        bool currentState = false; 
        if (PLCManager.Instance != null && PLCManager.Instance.switchStates.TryGetValue(switchName, out bool state)) 
        {
            currentState = state; 
        }

        if (buttonImage != null) 
        {
            buttonImage.color = currentState ? Color.green : Color.red; 
        }
    }

    public void ToggleSwitch()
    {
        if (StepManager.Instance != null && !StepManager.Instance.CanInteractWithButtons()) 
        {
            if (CircuitManager.Instance != null) 
            {
                CircuitManager.Instance.ShowWarningTemporary("Từ chối thao tác: Vui lòng hoàn thành tất cả các bước trước!", 4f); 
            }
            return; 
        }

        if (isWaitingForResponse) return;

        bool currentState = false; 
        if (PLCManager.Instance != null && PLCManager.Instance.switchStates.ContainsKey(switchName)) 
        {
            currentState = PLCManager.Instance.switchStates[switchName]; 
        }

        bool targetState = !currentState; 
        string command = targetState ? $"{switchName}_ON" : $"{switchName}_OFF"; 

        if (PLCManager.Instance != null) 
        {
            PLCManager.Instance.SendCommand(command); 
        }

        Debug.Log($"Đang gửi lệnh điều khiển: {command}"); 

        isWaitingForResponse = true;
        if (buttonImage != null)
        {
            buttonImage.color = Color.yellow;
        }
    }

    public void ForceTurnOff()
    {
        string command = $"{switchName}_OFF"; 
        if (PLCManager.Instance != null) 
        {
            PLCManager.Instance.SendCommand(command); 
        }
        Debug.Log($"[Hệ thống] Ép tắt công tắc: {command}"); 
    }
}