mergeInto(LibraryManager.library, {
    
    ConnectMQTT: function (brokerUrlStr, topicStr) {
        var brokerUrl = UTF8ToString(brokerUrlStr);
        var topic = UTF8ToString(topicStr);

        console.log("🛠 Đang thử kết nối MQTT tới URL: " + brokerUrl);

        if (typeof window.mqtt === 'undefined') {
            console.error("❌ Lỗi: Không tìm thấy thư viện window.mqtt. Hãy kiểm tra lại file index.html!");
            return;
        }

        try {
            window.mqttClient = window.mqtt.connect(brokerUrl);

            window.mqttClient.on('connect', function () {
                console.log("✅ Đã kết nối MQTT qua WebSockets thành công!");
                window.mqttClient.subscribe(topic);
            });

            // Bắt sự kiện lỗi từ MQTT client
            window.mqttClient.on('error', function (error) {
                console.error("❌ Lỗi kết nối MQTT: ", error);
            });

            window.mqttClient.on('message', function (topic, message) {
                SendMessage('PLCManager', 'OnMessageReceivedWebGL', message.toString());
            });
        } catch (err) {
            console.error("❌ Exception khi khởi tạo MQTT: ", err);
        }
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
        
        window.top.postMessage({
            type: "PDTWIN_SUBMIT",
            score: score,
            details: details
        }, "*");
    },

    // ==========================================
    // BÁO ĐIỂM TẠM THỜI (GỌI NHIỀU LẦN)
    // ==========================================
    SendProgressToWeb: function (score) {
        window.top.postMessage({
            type: "PDTWIN_PROGRESS",
            score: score
        }, "*");
    },

    // ==========================================
    // GỬI LOG GIÁM SÁT
    // ==========================================
    SendLogToWeb: function (kindPtr, messagePtr, codePtr, dataJsonPtr, plcConnected) {
        var msg = {
            type: "PDTWIN_LOG",
            kind: UTF8ToString(kindPtr),
            message: UTF8ToString(messagePtr)
        };
        var code = UTF8ToString(codePtr);
        if (code) msg.code = code;
        
        var dataJson = UTF8ToString(dataJsonPtr);
        if (dataJson) { 
            try { msg.data = JSON.parse(dataJson); } catch (e) {} 
        }
        
        // plcConnected: 1 = đã kết nối, 0 = mất kết nối, -1 = không áp dụng
        if (plcConnected >= 0) msg.connected = plcConnected === 1;
        
        window.parent.postMessage(msg, window.location.origin);
    }
});