using UnityEngine;

public class UnityIoTControl : MonoBehaviour
{
    public void ToggleSwitch(string switchName)
    {
        // 1. Hỏi PLCManager xem trạng thái HIỆN TẠI của công tắc này là gì
        bool currentState = false; // Mặc định là tắt nếu chưa có dữ liệu
        
        if (PLCManager.Instance.switchStates.ContainsKey(switchName))
        {
            currentState = PLCManager.Instance.switchStates[switchName];
        }

        // 2. Lật ngược trạng thái thực tế đó để tạo lệnh mới
        bool targetState = !currentState;
        string command = targetState ? $"{switchName}_ON" : $"{switchName}_OFF";
        
        // 3. Gửi lệnh đi
        PLCManager.Instance.SendCommand(command);
        
        Debug.Log($"Đang gửi lệnh: {command} (Dựa trên trạng thái thực tế từ PLC)");
    }
}