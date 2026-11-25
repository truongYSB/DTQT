using System.Collections;
using UnityEngine;

public class PLCTestEvaluator_Motor : MonoBehaviour
{
    public static PLCTestEvaluator_Motor Instance;

    [Header("--- THÔNG SỐ ĐỢI (Giây) ---")]
    public float timeoutLimit = 5.0f; // Timeout cho gửi lệnh mạng
    
    private bool isActionCompleted = false;
    private bool hasFailed = false; // Cờ theo dõi trạng thái test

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
        if (msg.Trim() == "ACTION_DONE")
        {
            isActionCompleted = true;
        }
    }

    public void StartEvaluation()
    {
        StopAllCoroutines();
        hasFailed = false;
        StartCoroutine(RunTestCasesRoutine());
    }

    // ==========================================
    // 1. KỊCH BẢN CHẠY TEST (CẤU TRÚC SẠCH HƠN)
    // ==========================================
    private IEnumerator RunTestCasesRoutine()
    {
        if (CodeGrader_Motor.Instance != null) CodeGrader_Motor.Instance.ProcessLocalTestResult("TEST_START");
        // Debug.Log("🚀 BẮT ĐẦU CHẠY TEST CASE ĐÁNH GIÁ MOTOR...");

        WaitForSeconds stepDelay = new WaitForSeconds(0.5f);

        // BƯỚC 0: DỌN DẸP HỆ THỐNG
        yield return SendBatchAndWait("CLEAR_QUEUE,M1_OFF,M3_OFF,M4_OFF");
        if (hasFailed) yield break;

        // BƯỚC 1: BÀI TEST QUAY XUÔI
        Debug.Log("⚙️ Test 1: Đang nạp M3 và chạy M1...");
        yield return SendBatchAndWait("M3_ON");
        yield return SendBatchAndWait("M3_OFF");
        yield return SendBatchAndWait("M1_ON");

        // Gọi hàm kiểm tra toàn trình (khởi động -> tham số -> chờ dừng)
        yield return VerifyMotorExecution(8000, 1600, 15f, "Quay Xuôi (M3 -> M1)");
        if (hasFailed) yield break;
        
        yield return SendBatchAndWait("M1_OFF");
        yield return stepDelay;

        // BƯỚC 2: BÀI TEST QUAY NGƯỢC
        Debug.Log("⚙️ Test 2: Đang nạp M4 và chạy M1...");
        yield return SendBatchAndWait("M4_ON");
        yield return SendBatchAndWait("M4_OFF");
        yield return SendBatchAndWait("M1_ON");

        // Gọi hàm kiểm tra toàn trình cho quay ngược (-3200 xung)
        yield return VerifyMotorExecution(-8000, 1600, 5f, "Quay Ngược (M4 -> M1)");
        if (hasFailed) yield break;

        yield return SendBatchAndWait("M1_OFF");

        // HOÀN THÀNH TOÀN BỘ BÀI TEST
        WebLog.Action("Đã vượt qua bài kiểm tra Động cơ Bước", "TEST_PASSED");
        if (CodeGrader_Motor.Instance != null) CodeGrader_Motor.Instance.ProcessLocalTestResult("TEST_PASSED");
    }

    // ==========================================
    // 2. HÀM CHUYỂN PHÁT LỆNH GỘP (Y hệt bài 2)
    // ==========================================
    private IEnumerator SendBatchAndWait(string batchCommand)
    {
        isActionCompleted = false;

        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.SendCommand(batchCommand);
        }

        float timer = 0f;
        while (!isActionCompleted && timer < timeoutLimit)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        if (!isActionCompleted)
        {
            FailTest($"Lỗi kết nối phần cứng: Lệnh '{batchCommand}' không phản hồi.", "HARDWARE_TIMEOUT");
        }
    }

    // ==========================================
    // 3. HÀM KIỂM TRA ĐỘNG CƠ (Đặc thù bài Motor)
    // ==========================================
    private IEnumerator VerifyMotorExecution(int expectedPulses, int expectedFreq, float runTimeout, string stepName)
    {
        // 3.1 Chờ cờ khởi động (Bù trừ độ trễ cáp Serial)
        float waitStart = 0f;
        while (!DigitalTwinMotor.Instance.isMotorBusy && waitStart < 6f)
        {
            waitStart += Time.deltaTime;
            yield return null;
        }

        if (!DigitalTwinMotor.Instance.isMotorBusy)
        {
            FailTest($"Bước {stepName}: Không phát xung. (Bạn đã dùng DRVI cho M1 chưa?)", "NO_PULSE");
            yield break;
        }

        // 3.2 Bắt quả tang thông số
        int actualPulses = DigitalTwinMotor.Instance.targetPulses;
        int actualFreq = DigitalTwinMotor.Instance.frequency;

        if (actualPulses != expectedPulses || actualFreq != expectedFreq)
        {
            FailTest($"Bước {stepName}: Nạp cấu hình sai! Mong đợi (D100={expectedPulses}, D102={expectedFreq}). Thực tế (D100={actualPulses}, D102={actualFreq})", "WRONG_PARAM");
            yield break;
        }

        // 3.3 Chờ hoàn thành hành trình băm xung
        float timeout = 0f;
        while (DigitalTwinMotor.Instance.isMotorBusy && timeout < runTimeout)
        {
            timeout += Time.deltaTime;
            yield return null;
        }
    }

    // ==========================================
    // 4. XỬ LÝ KHI TRƯỢT TEST (GHI LOG & BÁO LỖI)
    // ==========================================
    private void FailTest(string reason, string logCode)
    {
        hasFailed = true;
        Debug.LogWarning($"❌ FAILED: {reason}");
        
        // Dọn dẹp PLC để bảo vệ phần cứng
        if (PLCManager.Instance != null) PLCManager.Instance.SendCommand("CLEAR_QUEUE,M1_OFF,M3_OFF,M4_OFF");
        
        // Gửi Log cho Giảng viên
        WebLog.Error($"Chấm điểm lỗi: {reason}", logCode);
        
        // Báo điểm lên UI
        if (CodeGrader_Motor.Instance != null) CodeGrader_Motor.Instance.ProcessLocalTestResult($"TEST_FAILED_{reason}");
    }
}