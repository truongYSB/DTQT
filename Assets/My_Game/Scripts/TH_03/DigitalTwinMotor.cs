using UnityEngine;
using System.Collections;

public class DigitalTwinMotor : MonoBehaviour
{
    public static DigitalTwinMotor Instance;

    [Header("--- CẤU HÌNH VẬT LÝ ---")]
    public Transform motorTransform;
    public Vector3 rotationAxis = Vector3.forward; // Đổi thành Vector3.up nếu model xoay quanh trục Y
    public int pulsesPerRevolution = 1600;

    [Header("--- DỮ LIỆU TỪ GATEWAY ---")]
    public bool isMotorBusy = false;
    public int targetPulses = 3200; // D100
    public int frequency = 1600;    // D102
    
    public int cumulativePulses = 0; 
    private float currentAngle = 0f;
    private Coroutine spinCoroutine; // Quản lý tiến trình đếm giờ tự động

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.currentMode = "MODE_MOTOR";
            StartCoroutine(PLCManager.Instance.ColdStartRoutine());
            PLCManager.Instance.OnRawMessageReceived += ParsePLCData;
        }
    }

    void OnDisable()
    {
        if (PLCManager.Instance != null)
            PLCManager.Instance.OnRawMessageReceived -= ParsePLCData;
    }

    private void ParsePLCData(string msg)
    {
        string cleanMsg = msg.Trim();

        if (cleanMsg.StartsWith("D100:"))
        {
            if (int.TryParse(cleanMsg.Replace("D100:", ""), out int readPulse)) targetPulses = readPulse;
            return;
        }

        if (cleanMsg.StartsWith("D102:"))
        {
            if (int.TryParse(cleanMsg.Replace("D102:", ""), out int readFreq)) frequency = readFreq;
            return;
        }

        if (cleanMsg == "M100_ON")
        {
            // Bắt đầu trình đếm ngược quay tự động của Unity
            if (spinCoroutine != null) StopCoroutine(spinCoroutine);
            spinCoroutine = StartCoroutine(AutoSpinRoutine());
        }
        else if (cleanMsg == "M100_OFF")
        {
            // Chỉ can thiệp nếu sinh viên chủ động GẠT TẮT nút bấm giữa chừng
            if (isMotorBusy && spinCoroutine != null)
            {
                StopCoroutine(spinCoroutine);
                isMotorBusy = false;
                cumulativePulses += targetPulses;
                targetPulses = 0;
            }
        }
    }

    // TỰ ĐỘNG TÍNH THỜI GIAN VÀ QUAY
    private IEnumerator AutoSpinRoutine()
    {
        isMotorBusy = true;

        float timeToSpin = 0f;
        if (frequency > 0)
        {
            // Tính số giây cần quay = Tổng số xung / Tần số
            timeToSpin = (float)Mathf.Abs(targetPulses) / frequency;
        }

        if (timeToSpin > 0)
        {
            float angleDelta = ((float)targetPulses / pulsesPerRevolution) * 360f;
            float speed = angleDelta / timeToSpin; // Độ/giây
            float elapsed = 0f;

            float targetAngle = currentAngle + angleDelta;

            // Xoay chuẩn xác từng khung hình theo đúng số giây đã tính
            while (elapsed < timeToSpin)
            {
                elapsed += Time.deltaTime;
                currentAngle += speed * Time.deltaTime;
                
                if (motorTransform != null)
                    motorTransform.localRotation = Quaternion.Euler(rotationAxis * currentAngle);
                
                yield return null;
            }

            // Ép dính góc quay chính xác ở khung hình cuối
            currentAngle = targetAngle;
            if (motorTransform != null)
                motorTransform.localRotation = Quaternion.Euler(rotationAxis * currentAngle);
        }

        // TỰ ĐỘNG DỪNG KHI HẾT GIỜ (Bất chấp độ trễ của Gateway)
        isMotorBusy = false;
        cumulativePulses += targetPulses;
        targetPulses = 0;
        
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.SendCommand("SYNC_Y");
        }
    }
}