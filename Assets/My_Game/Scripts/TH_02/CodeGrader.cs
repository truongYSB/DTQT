using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class CodeGrader : MonoBehaviour
{
    public static CodeGrader Instance;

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

    [Header("--- NỘI DUNG HƯỚNG DẪN BƯỚC 2 ---")]
    [TextArea(3, 6)]
    public string step2GuideContent = "Bạn đã hoàn thành Bước 1 (Đấu nối mạch).\nTiếp theo ở Bước 2: Hãy nạp chương trình điều khiển đèn xuống PLC và nhấn nút Kiểm tra để hệ thống đánh giá.";

    private int wiringScore = 0;
    private int logicScore = 0;
    private float bestWebScore = 0f;
    private bool hasShownStep2Guide = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (loadingPanel != null) loadingPanel.SetActive(false);
        if (warningPanel != null) warningPanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(false);
        if (feedbackText != null) feedbackText.text = "";

        UpdateScoreDisplay();
    }

    public void UpdateScoreDisplay()
    {
        bool isStep1Done = (CircuitManager.Instance != null && CircuitManager.Instance.isStep1Done);
        wiringScore = isStep1Done ? 50 : 0;
        int totalScore = wiringScore + logicScore;

        if (scoreText != null)
        {
            scoreText.text = $"<color=#2eb556><size=90>{totalScore}</size></color>/100";
        }

        // Hiện panel hướng dẫn Bước 2 đúng 1 lần khi hoàn thành Bước 1
        if (isStep1Done && !hasShownStep2Guide)
        {
            hasShownStep2Guide = true;
            if (LabPopupUI.Instance != null)
            {
                LabPopupUI.Instance.ShowStep2Guide(step2GuideContent);
            }
        }
    }

    public void OnKiemTraButtonClicked()
    {
        if (CircuitManager.Instance != null && !CircuitManager.Instance.isStep1Done)
        {
            StartCoroutine(ShowWarningRoutine());
            return;
        }

        if (PLCManager.Instance != null && PLCTestEvaluator.Instance != null)
        {
            if (kiemTraButton != null) kiemTraButton.interactable = false;
            if (nopCodeButton != null) nopCodeButton.interactable = false;
            if (loadingPanel != null) loadingPanel.SetActive(true);

            PLCTestEvaluator.Instance.StartEvaluation();
        }
    }

    // Bấm nút "Nộp bài" -> hiện Panel xác nhận dùng chung
    public void OnNopCodeButtonClicked()
    {
        wiringScore = (CircuitManager.Instance != null && CircuitManager.Instance.isStep1Done) ? 50 : 0;
        int currentTotalScore = wiringScore + logicScore;
        float currentWebScore = currentTotalScore / 10f;
        float finalScoreToSend = Mathf.Max(bestWebScore, currentWebScore);

        if (LabPopupUI.Instance != null)
        {
            LabPopupUI.Instance.ShowConfirmSubmit(finalScoreToSend, ExecuteSubmit);
        }
        else
        {
            ExecuteSubmit();
        }
    }

    private void ExecuteSubmit()
    {
        wiringScore = (CircuitManager.Instance != null && CircuitManager.Instance.isStep1Done) ? 50 : 0;
        int currentTotalScore = wiringScore + logicScore;
        float currentWebScore = currentTotalScore / 10f;

        if (currentWebScore > bestWebScore)
        {
            bestWebScore = currentWebScore;
        }

        if (ScoreReporter.Instance != null)
        {
            ScoreReporter.Instance.ReportScore(bestWebScore, "Sinh viên chủ động nộp bài.");
            // Debug.Log($"[NỘP BÀI] Đã chốt sổ điểm CHÍNH THỨC: {bestWebScore}/10. Khóa bài!");
        }

        if (resultScoreText != null)
        {
            resultScoreText.text = $"<size=40>{bestWebScore:0.#}</size> / 10\nĐiểm số đã được lưu vào hệ thống.";
        }

        if (resultPanel != null) resultPanel.SetActive(true);
        else if (loadingPanel != null) loadingPanel.SetActive(true);

        if (kiemTraButton != null) kiemTraButton.interactable = false;
        if (nopCodeButton != null) nopCodeButton.interactable = false;
    }

    public void StopHardwareTest()
    {
        if (loadingPanel != null) loadingPanel.SetActive(false);
        if (kiemTraButton != null) kiemTraButton.interactable = true;
        if (nopCodeButton != null) nopCodeButton.interactable = true;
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
        }

        UpdateScoreDisplay();
        if (loadingPanel != null) loadingPanel.SetActive(false);

        wiringScore = (CircuitManager.Instance != null && CircuitManager.Instance.isStep1Done) ? 50 : 0;
        int currentTotalScore = wiringScore + logicScore;
        float currentWebScore = currentTotalScore / 10f;

        if (currentWebScore > bestWebScore)
        {
            bestWebScore = currentWebScore;
        }

        if (ScoreReporter.Instance != null)
        {
            ScoreReporter.Instance.ReportProgress(bestWebScore);
            // Debug.Log($"[KIỂM TRA] Điểm lần test này: {currentWebScore}/10. Điểm KỶ LỤC bảo lưu: {bestWebScore}/10");
        }

        if (kiemTraButton != null) kiemTraButton.interactable = true;
        if (nopCodeButton != null) nopCodeButton.interactable = true;
    }
}