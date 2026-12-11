using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class CircuitManager : MonoBehaviour
{
    public static CircuitManager Instance;

    [Header("--- GIAO DIỆN ---")]
    public TextMeshProUGUI step1Text;
    public GameObject warningPanel;
    public TextMeshProUGUI warningText;

    [Header("--- TRẠNG THÁI ---")]
    // Biến này giờ chỉ đóng vai trò là "cờ nội bộ" để script Step1_Wiring đọc,
    // hoàn toàn không can thiệp vào logic của StepManager nữa.
    public bool isStep1Done = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        HideWarning();
    }

    public void UpdateInstructionUI(List<string> stepNames, List<bool> stepStatuses)
    {
        if (step1Text == null) return;

        string uiText = "";

        for (int i = 0; i < stepNames.Count; i++)
        {
            if (stepStatuses[i])
            {
                uiText += $"<color=#22C55E><sprite=2></color> {stepNames[i]}\n";
            }
            else
            {
                uiText += $"<sprite=3> {stepNames[i]}\n";
            }
        }

        step1Text.text = uiText;
    }

    // ===============================================
    // HÀM ĐÃ ĐƯỢC SỬA LẠI ĐỂ TRÁNH TRÙNG LẶP LOGIC
    // ===============================================
    public void OnAllWiringSuccessfullyDone()
    {
        bool wasStep1Done = isStep1Done;

        // 1. Cập nhật cờ nội bộ
        isStep1Done = true;

        if (!wasStep1Done && ScoreReporter.Instance != null)
        {
            ScoreReporter.Instance.ReportProgress(5f);
        }

        // 2. Cập nhật điểm ngay lập tức cho UI (hỗ trợ cả bài Đèn và bài Motor)
        if (CodeGrader.Instance != null)
        {
            CodeGrader.Instance.UpdateScoreDisplay();
        }
        if (CodeGrader_Motor.Instance != null)
        {
            CodeGrader_Motor.Instance.UpdateScoreDisplay();
        }

        // 3. Yêu cầu StepManager tự động duyệt lại danh sách 'steps'
        if (StepManager.Instance != null)
        {
            StepManager.Instance.CheckAllSteps();
        }

        // Debug.Log("Nối dây hoàn tất! Đã kích hoạt StepManager tự kiểm tra tiến độ.");
    }

    public void SimulateLoadPLCProgram()
    {
        // Kiểm tra xem Bước 1 đã hoàn thành (Thật HOẶC Cheat) chưa thông qua StepManager
        bool step1Check = false;
        if (StepManager.Instance != null)
        {
            step1Check = StepManager.Instance.AreAllStepsCompleted() || StepManager.Instance.cheat_SkipStep1;
        }

        if (!step1Check)
        {
            ShowWarningTemporary("Từ chối nạp code: Vui lòng hoàn thành nối dây (Bước 1) trước!", 4f);
            return;
        }

        // Cập nhật trạng thái THẬT của Bước 2
        if (StepManager.Instance != null)
        {
            StepManager.Instance.real_isStep2Completed = true;
            StepManager.Instance.CheckAllSteps();
        }

        HideWarning();
        Debug.Log("Đã nạp code PLC thành công (Bước 2)! TẤT CẢ HOÀN THÀNH.");
    }

    public void ShowWarning(string message)
    {
        if (warningPanel != null)
        {
            warningPanel.SetActive(true);
            if (warningText != null) warningText.text = message;
        }
    }

    public void HideWarning()
    {
        if (warningPanel != null) warningPanel.SetActive(false);
    }

    public void ShowWarningTemporary(string message, float duration = 3f)
    {
        if (warningPanel != null)
        {
            warningPanel.SetActive(true);
            if (warningText != null) warningText.text = message;

            StopAllCoroutines();
            StartCoroutine(HideWarningAfter(duration));
        }
    }

    private IEnumerator HideWarningAfter(float duration)
    {
        yield return new WaitForSeconds(duration);
        HideWarning();
    }
}