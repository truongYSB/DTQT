using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices;
using System;

public class PLCManager : MonoBehaviour
{
    public static PLCManager Instance;
    public Action<string> OnRawMessageReceived;
    public Dictionary<string, bool> switchStates = new Dictionary<string, bool>();

    [Header("--- GIAO DIỆN KHỞI ĐỘNG ---")]
    [Tooltip("Kéo SyncLoadingPanel từ Canvas vào đây")]
    public GameObject syncLoadingPanel;

    [DllImport("__Internal")]
    private static extern void ConnectMQTT(string brokerUrl, string topic);

    [DllImport("__Internal")]
    private static extern void PublishMQTT(string topic, string message);

    public Action OnStateUpdated;
    public Action<string> OnDeviceUpdated;

    public string currentMode = "MODE_BASIC"; // Thêm biến lưu chế độ bài thực hành

    void Awake() { Instance = this; }

    void Start()
    {
        if (syncLoadingPanel != null) syncLoadingPanel.SetActive(true);

        string brokerUrl = "ws://103.238.69.131:8080/plc2";
        string listenTopic = "iot/lab602/dieu_khien_plc/status";

#if UNITY_WEBGL && !UNITY_EDITOR
        ConnectMQTT(brokerUrl, listenTopic);
        // Bắt đầu khởi tạo lạnh mặc định (Cơ bản)
        StartCoroutine(ColdStartRoutine());
#else
        Debug.LogWarning("Tính năng MQTT WebSockets chỉ hoạt động khi Build ra trình duyệt Web!");
        StartCoroutine(SimulateSyncInEditor());
#endif
    }

    private IEnumerator SimulateSyncInEditor()
    {
        yield return new WaitForSeconds(2f);
        if (syncLoadingPanel != null) syncLoadingPanel.SetActive(false);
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

            if (cleanCmd == "ACTION_FAILED")
            {
                // Debug.LogWarning("Gateway báo lỗi. Khôi phục giao diện ngay lập tức!");
                WebLog.Plc(false, "Mất kết nối tín hiệu điều khiển với PLC", "PLC_LOST");
                foreach (string key in new List<string>(switchStates.Keys))
                {
                    OnDeviceUpdated?.Invoke(key);
                }
                continue;
            }

            if (cleanCmd == "GATEWAY_READY")
            {
                // Debug.Log("🔌 Gateway đã sẵn sàng (Reconnect). Yêu cầu đồng bộ lại...");
                WebLog.Plc(true, "Đã kết nối tới PLC FX3U thành công", "PLC_CONNECTED");
                if (syncLoadingPanel != null) syncLoadingPanel.SetActive(true);
                SendCommand(currentMode); // Ép Gateway vào đúng chế độ
                SendCommand("CLEAR_QUEUE");
                SendCommand("SYNC_STATE");
                continue;
            }

            if (cleanCmd == "SYNC_DONE" || cleanCmd == "ACTION_DONE")
            {
                if (cleanCmd == "SYNC_DONE")
                {
                    Debug.Log("✅ Đã đồng bộ xong! Mở khóa giao diện.");
                    if (syncLoadingPanel != null) syncLoadingPanel.SetActive(false);
                }
                continue;
            }

            if (cleanCmd.StartsWith("TEST_")) continue;

            // Xử lý biến M và Y
            string[] parts = cleanCmd.Split('_');
            if (parts.Length >= 2 && (cleanCmd.StartsWith("M") || cleanCmd.StartsWith("Y")))
            {
                string name = parts[0];
                bool isOn = (parts[1] == "ON");

                // Lưu trạng thái vào Dictionary (loại bỏ M100 vì M100 không phải là nút bấm trên UI)
                if (name != "M100") 
                {
                    switchStates[name] = isOn;
                    OnDeviceUpdated?.Invoke(name);
                }
            }
        }

        OnStateUpdated?.Invoke();
    }

    public void RequestSyncFromWeb()
    {
        Debug.Log("🌐 Web vừa đóng GX Works 2. Đang yêu cầu đồng bộ lại PLC...");
        if (syncLoadingPanel != null) syncLoadingPanel.SetActive(true);
        SendCommand("SYNC_STATE");
    }

    // Đổi thành public để DigitalTwinMotor có thể gọi lại và đổi mode
    public IEnumerator ColdStartRoutine()
    {
        yield return new WaitForSeconds(1f);
        Debug.Log($"🚀 Khởi động lạnh với chế độ: {currentMode}");
        
        SendCommand(currentMode); // "MODE_BASIC" hoặc "MODE_MOTOR"
        SendCommand("CLEAR_QUEUE");
        SendCommand("INIT_PLC");
        SendCommand("SYNC_STATE");
    }
}