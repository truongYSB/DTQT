using System.Collections; // BẮT BUỘC THÊM THƯ VIỆN NÀY ĐỂ DÙNG COROUTINE
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices; 
using System; 

public class PLCManager : MonoBehaviour
{
    public static PLCManager Instance;
    public Action<string> OnRawMessageReceived;
    public Dictionary<string, bool> switchStates = new Dictionary<string, bool>();

    [DllImport("__Internal")]
    private static extern void ConnectMQTT(string brokerUrl, string topic);

    [DllImport("__Internal")]
    private static extern void PublishMQTT(string topic, string message);

    public Action OnStateUpdated;
    void Awake() { Instance = this; }

    void Start()
    {
        string brokerUrl = "ws://103.238.69.131:8080/plc2";
        string listenTopic = "iot/lab602/dieu_khien_plc/status";

#if UNITY_WEBGL && !UNITY_EDITOR
        ConnectMQTT(brokerUrl, listenTopic);
        
        // Bắt đầu gửi nhịp tim liên tục để giữ cổng COM
        StartCoroutine(HeartbeatRoutine());
#else
        Debug.LogWarning("Tính năng MQTT WebSockets chỉ hoạt động khi Build ra trình duyệt Web!");
#endif
    }

    // ========================================================
    // CƠ CHẾ KẾT NỐI: TỰ ĐỘNG GỬI HEARTBEAT MỖI 2 GIÂY
    // ========================================================
    private IEnumerator HeartbeatRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(2f); // Nghỉ 2 giây
            SendCommand("HEARTBEAT"); // Gửi tín hiệu duy trì kết nối
        }
    }

    public void SendCommand(string command)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        PublishMQTT("iot/lab602/dieu_khien_plc/control", command);
#else
        Debug.Log($"[Giả lập Web] Đã gửi lệnh: {command}");
#endif
    }

    public void OnMessageReceivedWebGL(string msg)
    {
        string[] commands = msg.Split(',');

        foreach (string cmd in commands)
        {
            string cleanCmd = cmd.Trim();
            OnRawMessageReceived?.Invoke(cleanCmd);

            if (cleanCmd.StartsWith("TEST_") || cleanCmd == "ACTION_DONE") continue;

            string[] parts = cleanCmd.Split('_');
            if (parts.Length >= 2)
            {
                string name = parts[0];
                bool isOn = (parts[1] == "ON");
                switchStates[name] = isOn;
            }
        }
        OnStateUpdated?.Invoke();
    }
}