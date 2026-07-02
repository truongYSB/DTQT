using System.Collections.Generic;
using System.Text;
using UnityEngine;
using uPLibrary.Networking.M2Mqtt;
using uPLibrary.Networking.M2Mqtt.Messages;

public class PLCManager : MonoBehaviour
{
    public static PLCManager Instance; // Để các script khác gọi dễ dàng

    private MqttClient client;
    public Dictionary<string, bool> switchStates = new Dictionary<string, bool>();

    void Awake() { Instance = this; }

    void Start()
    {
        client = new MqttClient("172.18.52.110", 1884, false, null, null, MqttSslProtocols.None);
        client.Connect(System.Guid.NewGuid().ToString());
        client.Subscribe(new string[] { "iot/plc/status" }, new byte[] { MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE });
        client.MqttMsgPublishReceived += OnMessageReceived;
    }

    public void SendCommand(string command) // VD: "M2_ON"
    {
        client.Publish("iot/plc/control", Encoding.UTF8.GetBytes(command), MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE, false);
    }

    void OnMessageReceived(object sender, MqttMsgPublishEventArgs e)
    {
        string msg = Encoding.UTF8.GetString(e.Message); // "M2_ON"
        string[] parts = msg.Split('_');
        string name = parts[0];
        bool isOn = (parts[1] == "ON");

        switchStates[name] = isOn; // Cập nhật trạng thái vào bộ nhớ
        Debug.Log($"Trạng thái {name} đã cập nhật: {isOn}");
    }
}