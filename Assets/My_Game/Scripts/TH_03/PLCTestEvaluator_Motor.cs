using System.Collections;
using UnityEngine;

public class PLCTestEvaluator_Motor : MonoBehaviour
{
    public static PLCTestEvaluator_Motor Instance;

    public float motorRunTimeout = 10.0f; 
    
    private bool isGatewayConfirmed = false;
    private bool isY3On = false; // Chỉ cần theo dõi chân Hướng (Direction)

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void OnEnable()
    {
        if (PLCManager.Instance != null)
            PLCManager.Instance.OnRawMessageReceived += UpdateHardwareState;
    }

    void OnDisable()
    {
        if (PLCManager.Instance != null)
            PLCManager.Instance.OnRawMessageReceived -= UpdateHardwareState;
    }

    private void UpdateHardwareState(string msg)
    {
        string cleanMsg = msg.Trim();

        // Theo dõi chân Y3 (Chân Direction quyết định chiều quay)
        if (cleanMsg == "Y3_ON") isY3On = true;
        if (cleanMsg == "Y3_OFF") isY3On = false;

        if (cleanMsg == "ACTION_DONE") isGatewayConfirmed = true;
    }

    public void StartEvaluation()
    {
        StopAllCoroutines();
        if (PLCManager.Instance != null) PLCManager.Instance.SendCommand("CLEAR_QUEUE");
        StartCoroutine(RunStepperMotorTestRoutine());
    }

    private IEnumerator RunStepperMotorTestRoutine()
    {
        if (CodeGrader_Motor.Instance != null)
            CodeGrader_Motor.Instance.ProcessLocalTestResult("TEST_START");
            
        Debug.Log("🚀 BẮT ĐẦU KIỂM TRA ĐỘNG CƠ BƯỚC (DRVI)...");

        // ==========================================
        // BƯỚC 0: RESET TRẠNG THÁI
        // ==========================================
        yield return SendBatchAndWait("M1_OFF,M2_OFF");
        if (!isGatewayConfirmed) yield break;
        yield return new WaitForSeconds(0.5f);

        // ==========================================
        // TEST CASE 1: KIỂM TRA CHẠY THUẬN (M1)
        // Lệnh: DRVI K3200 K1600 Y002 Y003
        // ==========================================
        Debug.Log("⏳ Đang test M1 (Chạy thuận 3200 xung)...");
        
        // Bật M1 và giữ nguyên (Lệnh DRVI yêu cầu tín hiệu đầu vào phải duy trì)
        yield return SendBatchAndWait("M1_ON");
        if (!isGatewayConfirmed) yield break;

        // Đợi 0.5s để PLC kịp xử lý lệnh và xuất tín hiệu ra Y3
        yield return new WaitForSeconds(0.5f);

        // Kiểm tra chiều quay: Số dương K3200 thì chân Y3 phải OFF
        if (isY3On)
        {
            FailTest("Lỗi chiều thuận: Khi kích M1, chân hướng Y3 bị bật ON (Sai logic).");
            yield break;
        }

        // Đợi động cơ quay xong (3200 xung / 1600Hz = 2 giây, cho dư 0.5s)
        yield return new WaitForSeconds(2.5f);

        // ==========================================
        // TEST CASE 2: KIỂM TRA CHẠY NGƯỢC (M2)
        // Lệnh: DRVI K-3200 K1600 Y002 Y003
        // ==========================================
        Debug.Log("⏳ Đang test M2 (Chạy ngược -3200 xung)...");
        
        // Tắt M1, Bật M2 để chạy ngược
        yield return SendBatchAndWait("M1_OFF,M2_ON");
        if (!isGatewayConfirmed) yield break;

        // Đợi 0.5s để PLC xuất tín hiệu đảo chiều ra Y3
        yield return new WaitForSeconds(0.5f);

        // Kiểm tra chiều quay: Số âm K-3200 bắt buộc PLC phải tự động bật chân Y3 lên ON
        if (!isY3On)
        {
            FailTest("Lỗi chiều ngược: Khi kích M2, chân hướng Y3 không được bật ON (Mất đảo chiều).");
            yield break;
        }

        // Đợi động cơ quay xong 2 giây
        yield return new WaitForSeconds(2.5f);

        // ==========================================
        // BƯỚC CUỐI: KẾT THÚC VÀ TẮT
        // ==========================================
        yield return SendBatchAndWait("M2_OFF");

        Debug.Log("🎉 HOÀN HẢO! Lệnh phát xung và đảo chiều hoạt động chính xác.");
        if (CodeGrader_Motor.Instance != null)
            CodeGrader_Motor.Instance.ProcessLocalTestResult("TEST_PASSED");
    }

    private void FailTest(string reason)
    {
        Debug.LogWarning($"❌ FAILED: {reason}");
        // Tắt hết M để an toàn
        if (PLCManager.Instance != null) PLCManager.Instance.SendCommand("M1_OFF,M2_OFF");
        
        if (CodeGrader_Motor.Instance != null)
            CodeGrader_Motor.Instance.ProcessLocalTestResult($"TEST_FAILED_{reason}");
    }

    private IEnumerator SendBatchAndWait(string batchCommand)
    {
        isGatewayConfirmed = false;
        if (PLCManager.Instance != null) PLCManager.Instance.SendCommand(batchCommand);

        float timer = 0f;
        while (!isGatewayConfirmed && timer < 5.0f) // Đợi phản hồi mạng tối đa 5s
        {
            timer += Time.deltaTime;
            yield return null;
        }

        if (!isGatewayConfirmed)
        {
            FailTest("Mất kết nối mạng tới Gateway Node.js trong lúc test.");
        }
    }
}