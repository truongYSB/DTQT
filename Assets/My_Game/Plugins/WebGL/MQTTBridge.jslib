mergeInto(LibraryManager.library, {
    
    ConnectMQTT: function (brokerUrlStr, topicStr) {
        // Chuyển đổi chuỗi từ C# sang JavaScript
        var brokerUrl = UTF8ToString(brokerUrlStr);
        var topic = UTF8ToString(topicStr);

        // Khởi tạo kết nối qua WebSockets bằng thư viện mqtt.js
        window.mqttClient = window.mqtt.connect(brokerUrl);

        window.mqttClient.on('connect', function () {
            console.log("Đã kết nối MQTT qua WebSockets thành công!");
            window.mqttClient.subscribe(topic);
        });

        window.mqttClient.on('message', function (topic, message) {
            // Gửi tin nhắn ngược về C#
            // Cú pháp: SendMessage('Tên_GameObject_Trong_Hierarchy', 'Tên_Hàm_C#', 'Dữ_liệu')
            SendMessage('PLCManager', 'OnMessageReceivedWebGL', message.toString());
        });
    },

    PublishMQTT: function (topicStr, messageStr) {
        var topic = UTF8ToString(topicStr);
        var message = UTF8ToString(messageStr);
        
        if (window.mqttClient && window.mqttClient.connected) {
            window.mqttClient.publish(topic, message);
        }
    }, // <-- THÊM DẤU PHẨY Ở ĐÂY ĐỂ NGĂN CÁCH HÀM

    // ==========================================
    // THÊM MỚI: HÀM GỬI ĐIỂM VỀ TRANG WEB P-DTWIN
    // ==========================================
    SendScoreToWeb: function (score, detailsPtr) {
        var details = UTF8ToString(detailsPtr);
        
        // Gửi message chuẩn theo hợp đồng (contract) của P-DTwin
        window.parent.postMessage({
            type: "PDTWIN_SUBMIT",
            score: score,
            details: details
        }, window.location.origin);
    }
});