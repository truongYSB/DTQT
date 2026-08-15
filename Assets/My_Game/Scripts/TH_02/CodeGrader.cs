using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class CodeGrader : MonoBehaviour
{
    public static CodeGrader Instance;

    [Header("--- GIAO DIỆN ĐIỂM SỐ & NÚT BẤM ---")]
    public Button kiemTraButton; // Nút 1: Chỉ chạy thử và báo điểm tạm thời
    public Button nopCodeButton; // Nút 2: Chốt sổ điểm cuối cùng
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI feedbackText;

    [Header("--- GIAO DIỆN PANELS ---")]
    public GameObject loadingPanel;
    public GameObject warningPanel;

    private int wiringScore = 0;
    private int logicScore = 0;
    
    // Biến cờ ghi nhớ hành động của sinh viên
    private bool isSubmitting = false; 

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
    // CÁC HÀM GẮN VÀO SỰ KIỆN CLICK CỦA NÚT
    // ==========================================

    // Gắn hàm này vào sự kiện OnClick() của nút KIỂM TRA
    public void OnKiemTraButtonClicked()
    {
        StartHardwareTest(false);
    }

    // Gắn hàm này vào sự kiện OnClick() của nút NỘP CODE
    public void OnNopCodeButtonClicked()
    {
        StartHardwareTest(true);
    }

    // ==========================================

    private void StartHardwareTest(bool submitMode)
    {
        // Ghi nhớ xem học sinh đang test hay nộp bài
        isSubmitting = submitMode; 

        if (CircuitManager.Instance != null && !CircuitManager.Instance.isStep1Done)
        {
            StartCoroutine(ShowWarningRoutine());
            return;
        }

        if (PLCManager.Instance != null && PLCTestEvaluator.Instance != null)
        {
            // Khóa cả 2 nút lại để tránh bấm spam trong lúc PLC đang chạy
            if (kiemTraButton != null) kiemTraButton.interactable = false;
            if (nopCodeButton != null) nopCodeButton.interactable = false;

            if (loadingPanel != null) loadingPanel.SetActive(true);
            if (feedbackText != null) feedbackText.text = "";

            PLCTestEvaluator.Instance.StartEvaluation();
        }
        else
        {
            if (feedbackText != null)
                feedbackText.text = "<color=red>Lỗi: Không tìm thấy hệ thống Gateway hoặc Evaluator.</color>";
        }
    }

    public void StopHardwareTest()
    {
        if (loadingPanel != null) loadingPanel.SetActive(false);

        // Mở khóa lại cả 2 nút nếu nhấn dừng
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

        // ==========================================
        // XỬ LÝ GỬI ĐIỂM DỰA TRÊN LOẠI NÚT ĐƯỢC BẤM
        // ==========================================
        wiringScore = (CircuitManager.Instance != null && CircuitManager.Instance.isStep1Done) ? 50 : 0;
        int totalScore = wiringScore + logicScore;
        float webScore = totalScore / 10f;

        if (ScoreReporter.Instance != null)
        {
            if (isSubmitting)
            {
                // HỌC SINH ĐÃ BẤM "NỘP CODE"
                ScoreReporter.Instance.ReportScore(webScore, msg);
                Debug.Log($"[NỘP BÀI] Đã chốt sổ điểm CHÍNH THỨC: {webScore}/10. Khóa bài!");
                
                // Cố tình không mở khóa 2 nút để học sinh không thao tác được nữa
            }
            else
            {
                // HỌC SINH ĐÃ BẤM "KIỂM TRA"
                ScoreReporter.Instance.ReportProgress(webScore);
                Debug.Log($"[KIỂM TRA] Đã báo điểm TẠM THỜI: {webScore}/10. Có thể làm lại.");
                
                // Mở khóa lại 2 nút để học sinh tiếp tục sửa và thử
                if (kiemTraButton != null) kiemTraButton.interactable = true;
                if (nopCodeButton != null) nopCodeButton.interactable = true;
            }
        }
        else
        {
            Debug.LogWarning("Không tìm thấy ScoreReporter trong Scene để gửi điểm!");
            if (kiemTraButton != null) kiemTraButton.interactable = true;
            if (nopCodeButton != null) nopCodeButton.interactable = true;
        }
    }
}