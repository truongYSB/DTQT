using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class CodeGrader : MonoBehaviour
{
    public static CodeGrader Instance;

    [Header("--- GIAO DIỆN ĐIỂM SỐ & NÚT BẤM ---")]
    public Button checkButton;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI feedbackText;

    [Header("--- GIAO DIỆN PANELS ---")]
    public GameObject loadingPanel;
    public GameObject warningPanel;

    private int wiringScore = 0;
    private int logicScore = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (loadingPanel != null) loadingPanel.SetActive(false);
        if (warningPanel != null) warningPanel.SetActive(false);
        if (feedbackText != null) feedbackText.text = "";

        UpdateScoreDisplay();
    }

    public void UpdateScoreDisplay()
    {
        wiringScore = (CircuitManager.Instance != null && CircuitManager.Instance.isStep1Done) ? 50 : 0;
        int totalScore = wiringScore + logicScore;

        if (scoreText != null)
        {
            scoreText.text = $"<color=#2eb556><size=90>{totalScore}</size></color>/100";
        }
    }

    public void StartHardwareTest()
    {
        if (CircuitManager.Instance != null && !CircuitManager.Instance.isStep1Done)
        {
            StartCoroutine(ShowWarningRoutine());
            return;
        }

        if (PLCManager.Instance != null && PLCTestEvaluator.Instance != null)
        {
            checkButton.interactable = false;

            if (loadingPanel != null) loadingPanel.SetActive(true);
            if (feedbackText != null) feedbackText.text = "";

            // Gọi script đánh giá nội bộ thay vì gửi lệnh MQTT
            PLCTestEvaluator.Instance.StartEvaluation();
        }
        else
        {
            if (feedbackText != null)
                feedbackText.text = "<color=red>Lỗi: Không tìm thấy hệ thống Gateway hoặc Evaluator.</color>";
        }
    }

    // NÚT STOP SẼ GỌI HÀM NÀY
    public void StopHardwareTest()
    {
        // 1. Tắt Panel Loading
        if (loadingPanel != null) loadingPanel.SetActive(false);

        // 2. Mở khóa lại nút "Nộp và chấm điểm"
        if (checkButton != null) checkButton.interactable = true;

        // 3. Hiển thị thông báo đã hủy
        if (feedbackText != null) feedbackText.text = "<color=yellow>Đã hủy quá trình kiểm tra.</color>";

        // 4. (Tùy chọn) Nếu Gateway Node.js của bạn có hỗ trợ lệnh dừng test case, hãy mở comment dòng dưới:
        // if (PLCManager.Instance != null) PLCManager.Instance.SendCommand("STOP_EVALUATE");
    }

    private IEnumerator ShowWarningRoutine()
    {
        if (warningPanel != null)
        {
            warningPanel.SetActive(true);
            yield return new WaitForSeconds(3f);
            warningPanel.SetActive(false);
        }
    }

    public void ProcessLocalTestResult(string msg)
    {
        if (!msg.StartsWith("TEST_")) return;
        if (msg == "TEST_START") return;

        if (loadingPanel != null && !loadingPanel.activeSelf) return;

        if (msg == "TEST_PASSED")
        {
            logicScore = 50;
            if (feedbackText != null) feedbackText.text = "<color=green>Logic PLC hoạt động chính xác!</color>";

            if (StepManager.Instance != null)
            {
                StepManager.Instance.real_isStep2Completed = true;
                StepManager.Instance.CheckAllSteps();
            }
            if (CircuitManager.Instance != null) CircuitManager.Instance.HideWarning();
        }
        else if (msg.StartsWith("TEST_FAILED"))
        {
            logicScore = 0;
            string errorReason = msg.Replace("TEST_FAILED_", "");
            if (feedbackText != null) feedbackText.text = $"<color=red>Mạch sai logic: {errorReason}</color>";
        }

        UpdateScoreDisplay();

        if (loadingPanel != null) loadingPanel.SetActive(false);
        if (checkButton != null) checkButton.interactable = true;

        // ==========================================
        // THÊM ĐOẠN CODE NÀY ĐỂ GỬI ĐIỂM VỀ WEB
        // ==========================================

        // Cập nhật lại wiringScore để đảm bảo tính đúng tổng điểm hiện tại
        wiringScore = (CircuitManager.Instance != null && CircuitManager.Instance.isStep1Done) ? 50 : 0;
        int totalScore = wiringScore + logicScore;

        // Yêu cầu của web là thang điểm 10, nên chia totalScore cho 10
        float webScore = totalScore / 10f;

        if (ScoreReporter.Instance != null)
        {
            // Gửi điểm (1 lần duy nhất khi có kết quả) kèm theo thông điệp chi tiết
            ScoreReporter.Instance.ReportScore(webScore, msg);
            Debug.Log($"Đã báo điểm về Web: {webScore}/10");
        }
        else
        {
            Debug.LogWarning("Không tìm thấy ScoreReporter trong Scene để gửi điểm!");
        }
    }
}