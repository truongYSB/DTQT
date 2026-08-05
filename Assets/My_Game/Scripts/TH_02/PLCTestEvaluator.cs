using System.Collections;
using UnityEngine;

public class PLCTestEvaluator : MonoBehaviour
{
    public static PLCTestEvaluator Instance;

    [Header("--- THÔNG SỐ ĐỢI (Giây) ---")]
    public float timeoutLimit = 5.0f;
    // THÊM BIẾN NÀY: Cờ báo hiệu Gateway đã làm xong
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

    // Lắng nghe trạng thái Y từ Gateway gửi về để cập nhật biến nội bộ
    private void UpdateHardwareState(string msg)
    {
        // 1. Dọn dẹp khoảng trắng và ký tự ẩn
        string cleanMsg = msg.Trim();

        // 2. In ra Console để theo dõi Unity có thực sự nhận được MQTT không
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
        // 1. Dừng ngay lập tức mọi luồng Test cũ đang chạy dở (nếu bạn lỡ bấm nút Test nhiều lần liên tiếp)
        StopAllCoroutines();

        // 2. Gửi lệnh yêu cầu Node.js xóa sạch các lệnh đang kẹt trong hàng đợi
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.SendCommand("CLEAR_QUEUE");
        }

        // 3. Bắt đầu luồng Test mới một cách sạch sẽ
        StartCoroutine(RunTestCasesRoutine());
    }

    // ==========================================
    // 1. KỊCH BẢN CHẠY TEST MỚI (CỰC KỲ GỌN NHẸ)
    // ==========================================
    private IEnumerator RunTestCasesRoutine()
    {
        CodeGrader.Instance.ProcessLocalTestResult("TEST_START");
        Debug.Log("🚀 BẮT ĐẦU CHẠY TEST CASE ĐÁNH GIÁ LADDER...");

        // BƯỚC 1: Reset Hệ thống
        yield return SendBatchAndWait("M0_OFF,M1_OFF,M2_ON");
        if (!CheckExpected(false, false, "Reset Hệ thống")) yield break;

        // BƯỚC 2: Nhấn M0 -> Bật Y1
        yield return SendBatchAndWait("M2_OFF,M0_ON");
        if (!CheckExpected(true, false, "Nhấn M0 -> Bật Y1")) yield break;

        // BƯỚC 3: Nhả M0 -> Y1 Tự giữ
        yield return SendBatchAndWait("M0_OFF");
        if (!CheckExpected(true, false, "Nhả M0 -> Y1 Tự giữ")) yield break;

        // BƯỚC 4: Khóa chéo (Bật M1) -> Y2 không sáng
        yield return SendBatchAndWait("M1_ON");
        if (!CheckExpected(true, false, "Khóa chéo (Bật M1) -> Y2 không sáng")) yield break;

        // BƯỚC 5: Nhấn Stop M2 -> Tắt Y1
        yield return SendBatchAndWait("M1_OFF,M2_ON");
        if (!CheckExpected(false, false, "Nhấn Stop M2 -> Tắt Y1")) yield break;

        // BƯỚC 6: Nhấn M1 -> Bật Y2
        yield return SendBatchAndWait("M2_OFF,M1_ON");
        if (!CheckExpected(false, true, "Nhấn M1 -> Bật Y2")) yield break;

        // BƯỚC 7: Nhả M1 -> Y2 Tự giữ
        yield return SendBatchAndWait("M1_OFF");
        if (!CheckExpected(false, true, "Nhả M1 -> Y2 Tự giữ")) yield break;

        // BƯỚC 8: Khóa chéo (Bật M0) -> Y1 không sáng
        yield return SendBatchAndWait("M0_ON");
        if (!CheckExpected(false, true, "Khóa chéo (Bật M0) -> Y1 không sáng")) yield break;

        // BƯỚC 9: Nhấn Stop M2 -> Kết thúc
        yield return SendBatchAndWait("M0_OFF,M2_ON");
        if (!CheckExpected(false, false, "Nhấn Stop M2 -> Kết thúc")) yield break;

        Debug.Log("🎉 CHÚC MỪNG! HỌC SINH ĐẠT ĐIỂM TỐI ĐA.");
        CodeGrader.Instance.ProcessLocalTestResult("TEST_PASSED");
    }

    // ==========================================
    // 2. HÀM CHUYỂN PHÁT LỆNH GỘP
    // ==========================================
    private IEnumerator SendBatchAndWait(string batchCommand)
    {
        isActionCompleted = false;

        // Gửi thẳng 1 chuỗi dài (vd: "M0_OFF,M1_OFF,M2_ON") lên mạng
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
            Debug.LogWarning($"⚠️ [TIMEOUT] Cụm lệnh {batchCommand} không nhận được phản hồi!");
        }
    }

    private bool CheckExpected(bool expectY1, bool expectY2, string stepName)
    {
        if (isY1On == expectY1 && isY2On == expectY2)
        {
            Debug.Log($"   ✅ PASS: {stepName}");
            return true;
        }
        else
        {
            Debug.LogWarning($"   ❌ FAILED: {stepName}. Mong đợi: (Y1={expectY1}, Y2={expectY2}). Thực tế: (Y1={isY1On}, Y2={isY2On})");
            CodeGrader.Instance.ProcessLocalTestResult($"TEST_FAILED_Lỗi ở kịch bản: {stepName}");
            return false;
        }
    }
}