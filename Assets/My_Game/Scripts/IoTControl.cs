using UnityEngine;
using UnityEngine.UI;

public class UnityIoTControl : MonoBehaviour
{
    [Header("Cấu Hình Công Tắc")]
    [Tooltip("Tên của công tắc này (vd: M0, M1)")]
    public string switchName;

    private Image buttonImage;

    private void Awake()
    {
        buttonImage = GetComponent<Image>();
    }

    private void OnEnable()
    {
        // Đăng ký lắng nghe phản hồi từ PLCManager giống như LightController
        Invoke(nameof(SubscribeToEvent), 0.1f);
    }

    private void SubscribeToEvent()
    {
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.OnStateUpdated += UpdateUIState;
            UpdateUIState(); // Cập nhật giao diện ngay khi bật
        }
    }

    private void OnDisable()
    {
        // Hủy đăng ký khi Object bị ẩn/hủy
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.OnStateUpdated -= UpdateUIState;
        }
    }

    /// <summary>
    /// Đồng bộ màu sắc nút bấm dựa theo trạng thái THỰC TẾ từ PLC trả về
    /// </summary>
    public void UpdateUIState()
    {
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
        // Kiểm tra điều kiện tiến trình trước khi cho phép bấm
        if (StepManager.Instance != null && !StepManager.Instance.CanInteractWithButtons())
        {
            if (CircuitManager.Instance != null)
            {
                CircuitManager.Instance.ShowWarningTemporary("Từ chối thao tác: Vui lòng hoàn thành tất cả các bước trước!", 4f);
            }
            return; 
        }

        bool currentState = false;
        if (PLCManager.Instance != null && PLCManager.Instance.switchStates.ContainsKey(switchName))
        {
            currentState = PLCManager.Instance.switchStates[switchName];
        }

        bool targetState = !currentState;
        string command = targetState ? $"{switchName}_ON" : $"{switchName}_OFF";

        // Gửi lệnh xuống Gateway
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.SendCommand(command);
        }

        Debug.Log($"Đang gửi lệnh điều khiển: {command}");

        // LƯU Ý: Không gán buttonImage.color ở đây nữa!
        // Màu sắc nút bấm sẽ tự động nhảy theo kết quả thực tế từ PLC trả về thông qua hàm UpdateUIState().
        // Nếu PLC bị Timeout (bật thất bại), màu nút sẽ tự động giữ nguyên hoặc trả về màu Đỏ (OFF).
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