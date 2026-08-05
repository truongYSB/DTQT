using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices; // Thư viện bắt buộc để dùng DllImport
using System; // Thư viện bắt buộc để dùng Action

public class PLCManager : MonoBehaviour
{
    public static PLCManager Instance;
    public Action<string> OnRawMessageReceived;
    public Dictionary<string, bool> switchStates = new Dictionary<string, bool>();

    // Khai báo các hàm ngoại từ file MQTTBridge.jslib
    [DllImport("__Internal")]
    private static extern void ConnectMQTT(string brokerUrl, string topic);

    [DllImport("__Internal")]
    private static extern void PublishMQTT(string topic, string message);

    //Tạo thông báo khi nhận được tin nhắn từ PLC
    public Action OnStateUpdated;
    void Awake() { Instance = this; }

    void Start()
    {
        // VỚI WEBGL, PHẢI DÙNG GIAO THỨC WS (WebSockets)
        string brokerUrl = "ws://103.238.69.131:8080/plc2";
        string listenTopic = "iot/lab602/dieu_khien_plc/status";

        // Lệnh này báo cho Unity: Chỉ chạy hàm ConnectMQTT khi đã Build ra WebGL
#if UNITY_WEBGL && !UNITY_EDITOR
            ConnectMQTT(brokerUrl, listenTopic);
#else
        Debug.LogWarning("Tính năng MQTT WebSockets chỉ hoạt động khi Build ra trình duyệt Web!");
#endif

    }

    public void SendCommand(string command)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
            PublishMQTT("iot/lab602/dieu_khien_plc/control", command);
#else
        // Giả lập log khi test trong Editor
        Debug.Log($"[Giả lập Web] Đã gửi lệnh: {command}");
#endif
    }

    // Hàm này sẽ được JavaScript tự động gọi tới khi có tin nhắn từ PLC
    public void OnMessageReceivedWebGL(string msg)
    {
        // 1. Cắt chuỗi tổng thành các lệnh nhỏ bằng dấu phẩy
        string[] commands = msg.Split(',');

        foreach (string cmd in commands)
        {
            string cleanCmd = cmd.Trim();

            // 2. Phóng event từng lệnh lẻ ra cho PLCTestEvaluator nghe thấy
            OnRawMessageReceived?.Invoke(cleanCmd);

            // Bỏ qua nếu là lệnh hệ thống, không lưu vào Dictionary
            if (cleanCmd.StartsWith("TEST_") || cleanCmd == "ACTION_DONE") continue;

            // 3. Cập nhật trạng thái từng bóng đèn/công tắc
            string[] parts = cleanCmd.Split('_');
            if (parts.Length >= 2)
            {
                string name = parts[0];
                bool isOn = (parts[1] == "ON");
                switchStates[name] = isOn;
            }
        }

        // 4. Gọi báo hiệu UI và đèn cập nhật (Chỉ gọi 1 lần sau khi đã xử lý xong cả gói)
        OnStateUpdated?.Invoke();
    }
}