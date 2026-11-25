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
        if (resultPanel != null) resultPanel.SetActive(false);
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

    public void OnKiemTraButtonClicked()
    {
        if (CircuitManager.Instance != null && !CircuitManager.Instance.isStep1Done)
        {
            StartCoroutine(ShowWarningRoutine());
            return;
        }

        if (PLCManager.Instance != null && PLCTestEvaluator_Motor.Instance != null)
        {
            if (kiemTraButton != null) kiemTraButton.interactable = false;
            if (nopCodeButton != null) nopCodeButton.interactable = false;
            if (loadingPanel != null) loadingPanel.SetActive(true);
            
            // if (feedbackText != null) feedbackText.text = "Đang chạy thực nghiệm động cơ...";

            PLCTestEvaluator_Motor.Instance.StartEvaluation();
        }
    }

    public void OnNopCodeButtonClicked()
    {
        wiringScore = (CircuitManager.Instance != null && CircuitManager.Instance.isStep1Done) ? 50 : 0;
        int currentTotalScore = wiringScore + logicScore;
        float currentWebScore = currentTotalScore / 10f;

        if (currentWebScore > bestWebScore) bestWebScore = currentWebScore;

        if (ScoreReporter.Instance != null)
        {
            ScoreReporter.Instance.ReportScore(bestWebScore, "Sinh viên chủ động nộp bài.");
        }

        if (feedbackText != null) 
            // feedbackText.text = $"<color=green>Đã nộp bài! Điểm cao nhất của bạn là: {bestWebScore}/10</color>";

        if (resultScoreText != null)
            // resultScoreText.text = $"<size=80>{bestWebScore}</size> / 10\nĐiểm số đã được lưu vào hệ thống.";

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
        // if (feedbackText != null) feedbackText.text = "<color=yellow>Đã hủy quá trình kiểm tra.</color>";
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
            // if (feedbackText != null) feedbackText.text = "<color=green>Hoàn hảo! Động cơ chạy chính xác 3200 xung.</color>";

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
            // if (feedbackText != null) feedbackText.text = $"<color=red>{errorReason}</color>";
        }

        UpdateScoreDisplay();
        if (loadingPanel != null) loadingPanel.SetActive(false);

        wiringScore = (CircuitManager.Instance != null && CircuitManager.Instance.isStep1Done) ? 50 : 0;
        int currentTotalScore = wiringScore + logicScore;
        float currentWebScore = currentTotalScore / 10f;

        if (currentWebScore > bestWebScore) bestWebScore = currentWebScore;

        if (ScoreReporter.Instance != null)
            ScoreReporter.Instance.ReportProgress(bestWebScore);

        if (kiemTraButton != null) kiemTraButton.interactable = true;
        if (nopCodeButton != null) nopCodeButton.interactable = true;
    }
}