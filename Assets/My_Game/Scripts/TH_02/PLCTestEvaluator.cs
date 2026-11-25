using System.Collections;
using UnityEngine;

public class PLCTestEvaluator : MonoBehaviour
{
    public static PLCTestEvaluator Instance;

    [Header("--- THÔNG SỐ ĐỢI (Giây) ---")]
    // 1. [QUAN TRỌNG] Tăng timeout lên 15 giây để chờ cáp RS-422
    public float timeoutLimit = 15.0f; 
    
    private bool isActionCompleted = false;
    private bool isY1On = false;
    private bool isY2On = false;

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
        Debug.Log($"[MQTT NHẬN ĐƯỢC]: '{cleanMsg}'");

        if (cleanMsg == "Y1_ON") isY1On = true;
        if (cleanMsg == "Y1_OFF") isY1On = false;
        if (cleanMsg == "Y2_ON") isY2On = true;
        if (cleanMsg == "Y2_OFF") isY2On = false;

        if (cleanMsg == "ACTION_DONE")
        {
            isActionCompleted = true;
        }
    }

    public void StartEvaluation()
    {
        StopAllCoroutines();

        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.SendCommand("CLEAR_QUEUE");
        }

        StartCoroutine(RunTestCasesRoutine());
    }

    // ==========================================
    // 1. KỊCH BẢN CHẠY TEST ĐÃ BỔ SUNG CHỐT CHẶN AN TOÀN
    // ==========================================
    private IEnumerator RunTestCasesRoutine()
    {
        CodeGrader.Instance.ProcessLocalTestResult("TEST_START");
        // Debug.Log("🚀 BẮT ĐẦU CHẠY TEST CASE ĐÁNH GIÁ LADDER...");

        WaitForSeconds stepDelay = new WaitForSeconds(1.0f);

        // BƯỚC 1: Reset Hệ thống
        yield return SendBatchAndWait("M0_OFF,M1_OFF,M2_ON");
        if (!isActionCompleted) yield break; // 2. [QUAN TRỌNG] Hủy test ngay lập tức nếu bị Timeout
        if (!CheckExpected(false, false, "Reset Hệ thống")) yield break;
        yield return stepDelay; 

        // BƯỚC 2: Nhấn M0 -> Bật Y1
        yield return SendBatchAndWait("M2_OFF,M0_ON");
        if (!isActionCompleted) yield break;
        if (!CheckExpected(true, false, "Nhấn M0 -> Bật Y1")) yield break;
        yield return stepDelay; 

        // BƯỚC 3: Nhả M0 -> Y1 Tự giữ
        yield return SendBatchAndWait("M0_OFF");
        if (!isActionCompleted) yield break;
        if (!CheckExpected(true, false, "Nhả M0 -> Y1 Tự giữ")) yield break;
        yield return stepDelay;

        // BƯỚC 4: Khóa chéo (Bật M1) -> Y2 không sáng
        yield return SendBatchAndWait("M1_ON");
        if (!isActionCompleted) yield break;
        if (!CheckExpected(true, false, "Khóa chéo (Bật M1) -> Y2 không sáng")) yield break;
        yield return stepDelay;

        // BƯỚC 5: Nhấn Stop M2 -> Tắt Y1
        yield return SendBatchAndWait("M1_OFF,M2_ON");
        if (!isActionCompleted) yield break;
        if (!CheckExpected(false, false, "Nhấn Stop M2 -> Tắt Y1")) yield break;
        yield return stepDelay;

        // BƯỚC 6: Nhấn M1 -> Bật Y2
        yield return SendBatchAndWait("M2_OFF,M1_ON");
        if (!isActionCompleted) yield break;
        if (!CheckExpected(false, true, "Nhấn M1 -> Bật Y2")) yield break;
        yield return stepDelay;

        // BƯỚC 7: Nhả M1 -> Y2 Tự giữ
        yield return SendBatchAndWait("M1_OFF");
        if (!isActionCompleted) yield break;
        if (!CheckExpected(false, true, "Nhả M1 -> Y2 Tự giữ")) yield break;
        yield return stepDelay;

        // BƯỚC 8: Khóa chéo (Bật M0) -> Y1 không sáng
        yield return SendBatchAndWait("M0_ON");
        if (!isActionCompleted) yield break;
        if (!CheckExpected(false, true, "Khóa chéo (Bật M0) -> Y1 không sáng")) yield break;
        yield return stepDelay;

        // BƯỚC 9: Nhấn Stop M2 -> Kết thúc
        yield return SendBatchAndWait("M0_OFF,M2_ON");
        if (!isActionCompleted) yield break;
        if (!CheckExpected(false, false, "Nhấn Stop M2 -> Kết thúc")) yield break;
        yield return stepDelay;

        // Debug.Log("🎉 CHÚC MỪNG! HỌC SINH ĐẠT ĐIỂM TỐI ĐA.");
        WebLog.Action("Đã vượt qua bài kiểm tra Điều khiển đèn", "TEST_PASSED");
        CodeGrader.Instance.ProcessLocalTestResult("TEST_PASSED");
    }

    // ==========================================
    // 2. HÀM CHUYỂN PHÁT LỆNH GỘP ĐƯỢC CẢI TIẾN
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

        // 3. Nếu Timeout, báo lỗi và đánh rớt ngay lập tức
        if (!isActionCompleted)
        {
            // Debug.LogWarning($"⚠️ [TIMEOUT] Cụm lệnh {batchCommand} không nhận được phản hồi sau {timeoutLimit}s!");
            CodeGrader.Instance.ProcessLocalTestResult($"TEST_FAILED_Lỗi kết nối phần cứng (Đã quá {timeoutLimit}s)");
        }
    }

    private bool CheckExpected(bool expectY1, bool expectY2, string stepName)
    {
        if (isY1On == expectY1 && isY2On == expectY2)
        {
            // Debug.Log($"   ✅ PASS: {stepName}");
            return true;
        }
        else
        {
            // Debug.LogWarning($"   ❌ FAILED: {stepName}. Mong đợi: (Y1={expectY1}, Y2={expectY2}). Thực tế: (Y1={isY1On}, Y2={isY2On})");
            WebLog.Error($"Chấm điểm lỗi: {stepName}. Mong đợi: (Y1={expectY1}, Y2={expectY2}). Thực tế: (Y1={isY1On}, Y2={isY2On})", "TEST_FAILED");
            CodeGrader.Instance.ProcessLocalTestResult($"TEST_FAILED_Lỗi ở kịch bản: {stepName}");
            return false;
        }
    }
}