mergeInto(LibraryManager.library, {
    
    ConnectMQTT: function (brokerUrlStr, topicStr) {
        var brokerUrl = UTF8ToString(brokerUrlStr);
        var topic = UTF8ToString(topicStr);

        window.mqttClient = window.mqtt.connect(brokerUrl);

        window.mqttClient.on('connect', function () {
            console.log("Đã kết nối MQTT qua WebSockets thành công!");
            window.mqttClient.subscribe(topic);
        });

        window.mqttClient.on('message', function (topic, message) {
            SendMessage('PLCManager', 'OnMessageReceivedWebGL', message.toString());
        });
    },

    PublishMQTT: function (topicStr, messageStr) {
        var topic = UTF8ToString(topicStr);
        var message = UTF8ToString(messageStr);
        
        if (window.mqttClient && window.mqttClient.connected) {
            window.mqttClient.publish(topic, message);
        }
    },

    // ==========================================
    // NỘP ĐIỂM CHÍNH THỨC (CHỈ GỌI 1 LẦN)
    // ==========================================
    SendScoreToWeb: function (score, detailsPtr) {
        var details = UTF8ToString(detailsPtr);
        
        window.parent.postMessage({
            type: "PDTWIN_SUBMIT",
            score: score,
            details: details
        }, window.location.origin);
    },

    // ==========================================
    // BÁO ĐIỂM TẠM THỜI (GỌI NHIỀU LẦN THOẢI MÁI)
    // ==========================================
    SendProgressToWeb: function (score) {
        window.parent.postMessage({
            type: "PDTWIN_PROGRESS",
            score: score
        }, window.location.origin);
    }
});