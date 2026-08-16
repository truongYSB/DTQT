using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class CodeGrader_Motor : MonoBehaviour
{
    public static CodeGrader_Motor Instance;

    [Header("--- GIAO DIỆN ĐIỂM SỐ & NÚT BẤM ---")]
    public Button kiemTraButton;
    public Button nopCodeButton;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI feedbackText;
    public TextMeshProUGUI resultScoreText;

    [Header("--- GIAO DIỆN PANELS ---")]
    public GameObject loadingPanel;
    public GameObject warningPanel;
    public GameObject resultPanel;

    private int wiringScore = 0;
    private int logicScore = 0;

    // BIẾN LƯU TRỮ KỶ LỤC ĐIỂM SỐ (Tự động reset về 0 mỗi phiên làm việc mới)
    private float bestWebScore = 0f;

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

    // ==========================================
    // NÚT 1: KIỂM TRA
    // ==========================================
    public void OnKiemTraButtonClicked()
    {
        // 1. Chặn lại nếu chưa nối dây xong
        if (CircuitManager.Instance != null && !CircuitManager.Instance.isStep1Done)
        {
            StartCoroutine(ShowWarningRoutine());
            return;
        }

        if (PLCManager.Instance != null && PLCTestEvaluator_Motor.Instance != null)
        {
            // 2. Khóa giao diện để tránh click đúp
            if (kiemTraButton != null) kiemTraButton.interactable = false;
            if (nopCodeButton != null) nopCodeButton.interactable = false;
            if (loadingPanel != null) loadingPanel.SetActive(true);
            if (feedbackText != null) feedbackText.text = "Đang kiểm tra kịch bản phần cứng...";

            // 3. Gọi kịch bản test
            PLCTestEvaluator_Motor.Instance.StartEvaluation();
        }
    }

    // ==========================================
    // NÚT 2: NỘP CODE
    // ==========================================
    public void OnNopCodeButtonClicked()
    {
        // =====================================
        // VÁ LỖI: TÍNH ĐIỂM NGAY LÚC BẤM NÚT NỘP
        // =====================================
        wiringScore = (CircuitManager.Instance != null && CircuitManager.Instance.isStep1Done) ? 50 : 0;
        int currentTotalScore = wiringScore + logicScore;
        float currentWebScore = currentTotalScore / 10f;

        // Nếu điểm hiện tại lớn hơn kỷ lục cũ thì lấy điểm hiện tại
        if (currentWebScore > bestWebScore)
        {
            bestWebScore = currentWebScore;
        }

        // =====================================
        // GỬI ĐIỂM VỀ WEB
        // =====================================
        if (ScoreReporter.Instance != null)
        {
            ScoreReporter.Instance.ReportScore(bestWebScore, "Sinh viên chủ động nộp bài.");
            Debug.Log($"[NỘP BÀI] Đã chốt sổ điểm CHÍNH THỨC: {bestWebScore}/10. Khóa bài!");
        }

        if (feedbackText != null)
        {
            feedbackText.text = $"<color=green>Đã nộp bài! Điểm cao nhất của bạn là: {bestWebScore}/10</color>";
        }

        // =====================================
        // TRUYỀN ĐIỂM VÀ BẬT PANEL KẾT QUẢ
        // =====================================
        if (resultScoreText != null)
        {
            resultScoreText.text = $"<size=80>{bestWebScore}</size> / 10\nĐiểm số đã được lưu vào hệ thống.";
        }

        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
        }
        else if (loadingPanel != null)
        {
            loadingPanel.SetActive(true);
        }

        // Khóa vĩnh viễn cả 2 nút
        if (kiemTraButton != null) kiemTraButton.interactable = false;
        if (nopCodeButton != null) nopCodeButton.interactable = false;
    }

    // ==========================================
    // HÀM DỪNG TEST KHẨN CẤP
    // ==========================================
    public void StopHardwareTest()
    {
        if (loadingPanel != null) loadingPanel.SetActive(false);
        if (kiemTraButton != null) kiemTraButton.interactable = true;
        if (nopCodeButton != null) nopCodeButton.interactable = true;
        if (feedbackText != null) feedbackText.text = "<color=yellow>Đã hủy quá trình kiểm tra.</color>";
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

    // ==========================================
    // XỬ LÝ KẾT QUẢ VÀ BẢO LƯU KỶ LỤC (Cho Pannel)
    // ==========================================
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

        // TÍNH ĐIỂM CHO LẦN BẤM KIỂM TRA NÀY
        wiringScore = (CircuitManager.Instance != null && CircuitManager.Instance.isStep1Done) ? 50 : 0;
        int currentTotalScore = wiringScore + logicScore;
        float currentWebScore = currentTotalScore / 10f;

        // TÌM VÀ LƯU LẠI KỶ LỤC CAO NHẤT
        if (currentWebScore > bestWebScore)
        {
            bestWebScore = currentWebScore;
        }

        // BÁO ĐIỂM TẠM THỜI LÊN WEB
        if (ScoreReporter.Instance != null)
        {
            // Web luôn nhận tiến độ là số điểm kỷ lục mà học sinh từng đạt được
            ScoreReporter.Instance.ReportProgress(bestWebScore);
            Debug.Log($"[KIỂM TRA] Điểm lần test này: {currentWebScore}/10. Điểm KỶ LỤC bảo lưu: {bestWebScore}/10");
        }

        // Mở khóa lại nút để học sinh có thể tiếp tục sửa mạch nếu muốn
        if (kiemTraButton != null) kiemTraButton.interactable = true;
        if (nopCodeButton != null) nopCodeButton.interactable = true;
    }
}