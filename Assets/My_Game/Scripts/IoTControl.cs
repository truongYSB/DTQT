using UnityEngine;
using UnityEngine.UI;

public class UnityIoTControl : MonoBehaviour
{
    [Header("Cấu Hình Công Tắc")]
    [Tooltip("Tên của công tắc này (vd: M0, M1)")]
    public string switchName; //

    private Image buttonImage; //
    
    // THÊM MỚI: Biến kiểm tra xem nút có đang chờ PLC phản hồi không
    private bool isWaitingForResponse = false;

    private void Awake()
    {
        buttonImage = GetComponent<Image>(); //
    }

    private void OnEnable()
    {
        // Đăng ký lắng nghe phản hồi từ PLCManager giống như LightController
        Invoke(nameof(SubscribeToEvent), 0.1f); //[cite: 20]
    }

    private void SubscribeToEvent()
    {
        if (PLCManager.Instance != null) //[cite: 20]
        {
            PLCManager.Instance.OnStateUpdated += UpdateUIState; //[cite: 20]
            UpdateUIState(); // Cập nhật giao diện ngay khi bật[cite: 20]
        }
    }

    private void OnDisable()
    {
        // Hủy đăng ký khi Object bị ẩn/hủy
        if (PLCManager.Instance != null) //[cite: 20]
        {
            PLCManager.Instance.OnStateUpdated -= UpdateUIState; //[cite: 20]
        }
    }

    /// <summary>
    /// Đồng bộ màu sắc nút bấm dựa theo trạng thái THỰC TẾ từ PLC trả về
    /// </summary>
    public void UpdateUIState()
    {
        // THÊM MỚI: Đã nhận được cập nhật từ PLC, tắt cờ chờ
        isWaitingForResponse = false;

        bool currentState = false; //[cite: 20]
        if (PLCManager.Instance != null && PLCManager.Instance.switchStates.TryGetValue(switchName, out bool state)) //[cite: 20]
        {
            currentState = state; //[cite: 20]
        }

        if (buttonImage != null) //[cite: 20]
        {
            buttonImage.color = currentState ? Color.green : Color.red; //[cite: 20]
        }
    }

    public void ToggleSwitch()
    {
        // Kiểm tra điều kiện tiến trình trước khi cho phép bấm
        if (StepManager.Instance != null && !StepManager.Instance.CanInteractWithButtons()) //[cite: 20]
        {
            if (CircuitManager.Instance != null) //[cite: 20]
            {
                CircuitManager.Instance.ShowWarningTemporary("Từ chối thao tác: Vui lòng hoàn thành tất cả các bước trước!", 4f); //[cite: 20]
            }
            return; //[cite: 20]
        }

        // THÊM MỚI: Nếu đang chờ phản hồi từ lệnh trước đó thì bỏ qua cú click mới để tránh spam lệnh
        if (isWaitingForResponse) return;

        bool currentState = false; //[cite: 20]
        if (PLCManager.Instance != null && PLCManager.Instance.switchStates.ContainsKey(switchName)) //[cite: 20]
        {
            currentState = PLCManager.Instance.switchStates[switchName]; //[cite: 20]
        }

        bool targetState = !currentState; //[cite: 20]
        string command = targetState ? $"{switchName}_ON" : $"{switchName}_OFF"; //[cite: 20]

        // Gửi lệnh xuống Gateway
        if (PLCManager.Instance != null) //[cite: 20]
        {
            PLCManager.Instance.SendCommand(command); //[cite: 20]
        }

        Debug.Log($"Đang gửi lệnh điều khiển: {command}"); //[cite: 20]

        // SỬA ĐỔI: Chuyển màu nút thành màu vàng và bật cờ chờ ngay sau khi gửi lệnh
        isWaitingForResponse = true;
        if (buttonImage != null)
        {
            buttonImage.color = Color.yellow;
        }
    }

    public void ForceTurnOff()
    {
        string command = $"{switchName}_OFF"; //[cite: 20]

        if (PLCManager.Instance != null) //[cite: 20]
        {
            PLCManager.Instance.SendCommand(command); //[cite: 20]
        }

        Debug.Log($"[Hệ thống] Ép tắt công tắc: {command}"); //[cite: 20]
    }
}