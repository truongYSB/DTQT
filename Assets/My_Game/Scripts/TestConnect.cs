using System;
using System.Text;
using UnityEngine;
using uPLibrary.Networking.M2Mqtt;
using uPLibrary.Networking.M2Mqtt.Messages;

public class TestConnect : MonoBehaviour
{
    [Header("Light Controller References")]
    public LightController lightH2; // Kéo component LightController vào đây trong Inspector

    [Header("MQTT Broker Settings")]
    public string brokerIP = "172.18.21.84"; // IP của máy chạy Mosquitto
    public int brokerPort = 1884;
    public string topicControl = "iot/plc/light";

    private MqttClient client;
    private bool isM2On = false;
    private bool isM3On = false;


    void Start()
    {
        ConnectToBroker();

        // Đăng ký nghe tin nhắn từ topic 'iot/plc/status'
        client.Subscribe(new string[] { "iot/plc/status" }, new byte[] { MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE });
        client.MqttMsgPublishReceived += OnMessageReceived;
    }

    void ConnectToBroker()
    {
        try
        {
            // Khởi tạo MQTT Client
            // Sử dụng hàm khởi tạo đầy đủ để truyền được brokerPort vào
            client = new MqttClient(brokerIP, brokerPort, false, null, null, MqttSslProtocols.None);

            // Tạo Client ID ngẫu nhiên
            string clientId = Guid.NewGuid().ToString();
            client.Connect(clientId);

            Debug.Log("Unity đã kết nối tới MQTT Broker!");
        }
        catch (Exception e)
        {
            Debug.LogError("Lỗi kết nối Broker: " + brokerIP + ":" + brokerPort + " - " + e.Message);
        }
    }

    public void M2()
    {
        isM2On = !isM2On;
        string command = isM2On ? "M2_ON" : "M2_OFF";
        client.Publish("iot/plc/control", Encoding.UTF8.GetBytes(command), MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE, false);
        Debug.Log("Đã gửi lệnh: " + command);
    }

    public void M3()
    {
        isM3On = !isM3On; // Đảo trạng thái sau khi gửi lệnh
        string command = isM3On ? "M3_ON" : "M3_OFF";
        // Gửi lệnh ON để ngắt mạch
        client.Publish("iot/plc/control", Encoding.UTF8.GetBytes(command), MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE, false);

        Debug.Log("Đã gửi lệnh: " + command);
    }

    // Hàm này sẽ tự động chạy khi nhận được tin nhắn phản hồi
    void OnMessageReceived(object sender, MqttMsgPublishEventArgs e)
    {
        string msg = Encoding.UTF8.GetString(e.Message); // Nhận chuỗi "M2_ON"
        // Tách chuỗi để lấy tên công tắc và trạng thái
        string[] parts = msg.Split('_');
        string switchName = parts[0]; // "M2"
        string state = parts[1];     // "ON" hoặc "OFF"
        // if (switchName == "M2")
        // {
        //     bool isOn = (state == "ON");
        //     lightH2.SetLightState(isOn); // Gọi hàm đổi màu
        // }

        
        // if(switchName == "M2")
        // {
        //     isM2On = (state == "ON");
        // }
        // else if(switchName == "M3")
        // {
        //     isM3On = (state == "ON");
        // }
        Debug.Log("Đã nhận phản hồi từ PLC: " + msg);
    }

    void OnApplicationQuit()
    {
        if (client != null && client.IsConnected)
        {
            client.Disconnect();
        }
    }
}