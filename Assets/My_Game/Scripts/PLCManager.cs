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

    void Awake() { Instance = this; }

    void Start()
    {
        // 1. Luôn bật màn hình khóa chờ đồng bộ ngay khi vừa vào game
        if (syncLoadingPanel != null) syncLoadingPanel.SetActive(true);

        string brokerUrl = "ws://103.238.69.131:8080/plc2";
        string listenTopic = "iot/lab602/dieu_khien_plc/status";

#if UNITY_WEBGL && !UNITY_EDITOR
        ConnectMQTT(brokerUrl, listenTopic);
        // Bắt đầu gửi nhịp tim liên tục để giữ cổng COM
        StartCoroutine(HeartbeatRoutine());
#else
        Debug.LogWarning("Tính năng MQTT WebSockets chỉ hoạt động khi Build ra trình duyệt Web!");

        // GIẢ LẬP: Nếu chạy trên Editor, tự động tắt màn hình chờ sau 2 giây để bạn dễ test UI
        StartCoroutine(SimulateSyncInEditor());
#endif
    }

    private IEnumerator SimulateSyncInEditor()
    {
        yield return new WaitForSeconds(2f);
        if (syncLoadingPanel != null) syncLoadingPanel.SetActive(false);
    }

    // ========================================================
    // CƠ CHẾ KẾT NỐI: TỰ ĐỘNG GỬI HEARTBEAT MỖI 2 GIÂY
    // ========================================================
    private IEnumerator HeartbeatRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(2f);
            SendCommand("HEARTBEAT");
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

            // Xử lý tức thì khi Gateway báo lỗi
            if (cleanCmd == "ACTION_FAILED")
            {
                Debug.LogWarning("Gateway báo lỗi. Khôi phục giao diện ngay lập tức!");
                foreach (string key in new List<string>(switchStates.Keys))
                {
                    OnDeviceUpdated?.Invoke(key);
                }
                continue;
            }

            // ==================================================
            // CƠ CHẾ HANDSHAKE (BẮT TAY) VÀ MỞ KHÓA GIAO DIỆN
            // ==================================================

            // 2. Gateway vừa mở xong COM và báo sẵn sàng
            if (cleanCmd == "GATEWAY_READY")
            {
                Debug.Log("🔌 Gateway đã sẵn sàng! Yêu cầu đồng bộ trạng thái...");

                // BỔ SUNG Ở ĐÂY: Hiển thị lại màn hình mờ mỗi khi Gateway yêu cầu đồng bộ lại!
                if (syncLoadingPanel != null) syncLoadingPanel.SetActive(true);

                SendCommand("SYNC_STATE"); // Chủ động ra lệnh đọc PLC
                continue;
            }

            // 3. Đã nhận đủ dữ liệu Đồng bộ -> MỞ KHÓA GIAO DIỆN
            if (cleanCmd == "SYNC_DONE")
            {
                Debug.Log("✅ Đã đồng bộ xong! Mở khóa giao diện.");
                if (syncLoadingPanel != null) syncLoadingPanel.SetActive(false);
                continue;
            }

            // Bỏ qua các cờ hiệu rác không phải trạng thái M/Y
            if (cleanCmd.StartsWith("TEST_") || cleanCmd == "ACTION_DONE") continue;

            // ==================================================
            // CẬP NHẬT TRẠNG THÁI THIẾT BỊ LÊN UI
            // ==================================================
            string[] parts = cleanCmd.Split('_');
            if (parts.Length >= 2)
            {
                string name = parts[0];
                bool isOn = (parts[1] == "ON");
                switchStates[name] = isOn;

                OnDeviceUpdated?.Invoke(name);
            }
        }

        OnStateUpdated?.Invoke();
    }
}