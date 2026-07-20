using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices; // Thư viện bắt buộc để dùng DllImport
using System; // Thư viện bắt buộc để dùng Action

public class PLCManager : MonoBehaviour
{
    public static PLCManager Instance; 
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
        string brokerUrl = "wss://broker.emqx.io:8084/mqtt"; 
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
        string[] parts = msg.Split('_');
        if (parts.Length < 2) return;

        string name = parts[0];
        bool isOn = (parts[1] == "ON");

        switchStates[name] = isOn; 
        Debug.Log($"Trạng thái {name} đã cập nhật: {isOn}");
        // Gọi thông báo cho các script khác biết là đã có trạng thái mới
        OnStateUpdated?.Invoke();
    }
}