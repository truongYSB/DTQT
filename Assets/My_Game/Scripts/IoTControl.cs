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
        // Tự động lấy component Image ngay khi bắt đầu game để lưu lại
        buttonImage = GetComponent<Image>();

        // ===============================================
        // CODE THÊM MỚI: KIỂM TRA VÀ GÁN MÀU NGAY KHI LOAD GAME
        // ===============================================
        bool initialState = false; 
        
        // Cần đảm bảo PLCManager.Instance đã tồn tại để tránh lỗi NullReference
        if (PLCManager.Instance != null && PLCManager.Instance.switchStates.ContainsKey(switchName))
        {
            initialState = PLCManager.Instance.switchStates[switchName];
        }

        if (buttonImage != null)
        {
            // Trạng thái true (ON) -> Xanh, false (OFF) -> Đỏ
            buttonImage.color = initialState ? Color.green : Color.red; 
        }
    }

    // Gắn hàm này vào sự kiện OnClick() của Button
    public void ToggleSwitch()
    {
        // 1. Hỏi trạng thái từ PLCManager
        bool currentState = false; 
        if (PLCManager.Instance.switchStates.ContainsKey(switchName))
        {
            currentState = PLCManager.Instance.switchStates[switchName];
        }

        // 2. Lật trạng thái và tạo lệnh
        bool targetState = !currentState;
        string command = targetState ? $"{switchName}_ON" : $"{switchName}_OFF";
        
        // 3. Đổi màu
        if (buttonImage != null)
        {
            buttonImage.color = targetState ? Color.green : Color.red;
        }

        // 4. Gửi lệnh
        PLCManager.Instance.SendCommand(command);
        Debug.Log($"Đang gửi lệnh: {command}");
    }

    // ===============================================
    // HÀM MỚI: DÙNG ĐỂ ÉP TẮT TỪ XA KHI RESET BƯỚC
    // ===============================================
    public void ForceTurnOff()
    {
        // Đổi màu giao diện về Đỏ
        if (buttonImage != null)
        {
            buttonImage.color = Color.red;
        }

        // Gửi lệnh tắt xuống hệ thống
        string command = $"{switchName}_OFF";
        
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.SendCommand(command);
        }
        
        Debug.Log($"[Hệ thống] Ép tắt công tắc: {command}");
    }
}