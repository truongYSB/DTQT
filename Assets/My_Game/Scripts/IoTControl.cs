using UnityEngine;
using UnityEngine.UI;

public class UnityIoTControl : MonoBehaviour
{
    [Header("Cấu Hình Công Tắc")]
    [Tooltip("Tên của công tắc này (vd: M0, M1)")]
    public string switchName;

    private Image buttonImage;

    void Start()
    {
        buttonImage = GetComponent<Image>();

        bool initialState = false;

        if (PLCManager.Instance != null && PLCManager.Instance.switchStates.ContainsKey(switchName))
        {
            initialState = PLCManager.Instance.switchStates[switchName];
        }

        if (buttonImage != null)
        {
            buttonImage.color = initialState ? Color.green : Color.red;
        }
    }

    public void ToggleSwitch()
    {
        // ===============================================
        // ĐÃ SỬA: Gọi hàm CanInteractWithButtons() thay vì AreAllStepsCompleted()
        // ===============================================
        if (StepManager.Instance != null && !StepManager.Instance.CanInteractWithButtons())
        {
            // Báo lỗi và tự tắt sau 4 giây thông qua CircuitManager
            if (CircuitManager.Instance != null)
            {
                CircuitManager.Instance.ShowWarningTemporary("Từ chối thao tác: Vui lòng hoàn thành tất cả các bước trước!", 4f);
            }

            return; // Khóa lệnh lật công tắc, không chạy code bên dưới
        }

        // ===============================================
        // MÃ XỬ LÝ LẬT CÔNG TẮC CŨ (Giữ nguyên)
        // ===============================================
        bool currentState = false;
        if (PLCManager.Instance.switchStates.ContainsKey(switchName))
        {
            currentState = PLCManager.Instance.switchStates[switchName];
        }

        bool targetState = !currentState;
        string command = targetState ? $"{switchName}_ON" : $"{switchName}_OFF";

        if (buttonImage != null)
        {
            buttonImage.color = targetState ? Color.green : Color.red;
        }

        PLCManager.Instance.SendCommand(command);
        Debug.Log($"Đang gửi lệnh: {command}");
    }

    public void ForceTurnOff()
    {
        if (buttonImage != null)
        {
            buttonImage.color = Color.red;
        }

        string command = $"{switchName}_OFF";

        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.SendCommand(command);
        }

        Debug.Log($"[Hệ thống] Ép tắt công tắc: {command}");
    }
}