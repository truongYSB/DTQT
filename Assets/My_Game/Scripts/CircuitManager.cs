using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class CircuitManager : MonoBehaviour
{
    public static CircuitManager Instance;

    [Header("--- GIAO DIỆN & TRẠNG THÁI ---")]
    public TextMeshProUGUI step1Text; 
    public GameObject warningPanel; 
    public TextMeshProUGUI warningText; 
    
    public bool isStep1Completed = false;
    public bool isPLCProgramLoaded = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        HideWarning();
    }

    // ========================================================
    // HÀM MỚI: Tự động render text với màu sắc từng dòng
    // Hàm này sẽ được WiringManager gọi liên tục khi có dây mới
    // ========================================================
    public void UpdateInstructionUI(List<string> stepNames, List<bool> stepStatuses)
    {
        if (step1Text == null) return;

        string fullText = "<b>YÊU CẦU NỐI DÂY:</b>\n\n";

        for (int i = 0; i < stepNames.Count; i++)
        {
            if (stepStatuses[i])
            {
                // Công thức đã nối đúng -> Màu xanh và có dấu tick
                fullText += $"<color=#00FF00>✓ {stepNames[i]}</color>\n";
            }
            else
            {
                // Công thức chưa nối/sai -> Màu trắng
                fullText += $"<color=#FFFFFF>• {stepNames[i]}</color>\n";
            }
        }

        step1Text.text = fullText;
    }

    public void OnAllWiringSuccessfullyDone()
    {
        isStep1Completed = true;
        Debug.Log("Bước 1 hoàn thành! Sẵn sàng nạp Code.");
    }

    public void SimulateLoadPLCProgram()
    {
        if (!isStep1Completed)
        {
            ShowWarning("Từ chối nạp code: Vui lòng hoàn thành nối dây (Bước 1) trước!");
            return;
        }

        isPLCProgramLoaded = true;
        HideWarning();
        Debug.Log("Đã nạp code PLC thành công! TẤT CẢ HOÀN THÀNH.");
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
}