using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CircuitManager : MonoBehaviour
{
    public static CircuitManager Instance;

    [Header("--- BƯỚC 1: ĐIỀU KIỆN NỐI DÂY ---")]
    public List<Terminal> requiredTerminals;
    public int totalRequiredWires;
    public TextMeshProUGUI step1Text; 
    public Color textIncompleteColor = Color.white;
    public Color textCompleteColor = Color.green;

    [Header("--- BƯỚC 2: NẠP CODE PLC ---")]
    public bool isPLCProgramLoaded = false;

    [Header("--- GIAO DIỆN CẢNH BÁO ---")]
    public GameObject warningPanel; 
    public TextMeshProUGUI warningText; 

    [HideInInspector] public bool isStep1Completed = false;
    [HideInInspector] public bool isAllStepsCompleted = false;

    [Header("--- NỘI DUNG HƯỚNG DẪN ---")]
    [TextArea] 
    public string instructionString = "Yêu cầu: Nối dây từ nguồn 24V sang chân H1";

    [Header("--- DEBUG / TESTING ---")]
    [Tooltip("Tích vào đây để ép hệ thống hiểu là đã nối dây đúng, dùng để test đèn.")]
    public bool isWiringCorrect = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (step1Text != null)
        {
            step1Text.text = instructionString;
            step1Text.color = textIncompleteColor; 
        }
        HideWarning(); // Tự động ẩn Panel cảnh báo khi bắt đầu game
    }

    public void ValidateEntireCircuit()
    {
        // Áp dụng biến Debug để bỏ qua các bước kiểm tra vật lý
        if (isWiringCorrect)
        {
            SetStep1State(true, "");
            return;
        }

        Wire[] allWires = FindObjectsByType<Wire>(FindObjectsSortMode.None);

        if (allWires.Length < totalRequiredWires)
        {
            SetStep1State(false, "Thiếu dây kết nối hoặc dây đã bị rút!");
            return;
        }

        bool isCircuitComplete = true;

        foreach (Terminal t in requiredTerminals)
        {
            if (t.wireStack.Count == 0)
            {
                isCircuitComplete = false;
                break;
            }
        }

        foreach (Wire w in allWires)
        {
            if (!w.isConnectedValid)
            {
                isCircuitComplete = false;
                break;
            }
        }

        if (isCircuitComplete)
        {
            SetStep1State(true, "");
        }
        else
        {
            SetStep1State(false, "Mạch nối sai hoặc có dây bị lỏng!");
        }
    }

    private void SetStep1State(bool isNowComplete, string errorMsg)
    {
        if (isStep1Completed == isNowComplete) return; 

        isStep1Completed = isNowComplete;
        UpdateStep1UI();

        if (isStep1Completed)
        {
            Debug.Log("Bước 1 hoàn thành! Sẵn sàng nạp Code.");
            HideWarning();
            CheckFinalCompletion(); 
        }
        else
        {
            isAllStepsCompleted = false;
            TurnOffAllLights(); 
            ShowWarning($"LỖI BƯỚC 1: {errorMsg}\nHệ thống đã ngắt điện an toàn.");
        }
    }

    public void SimulateLoadPLCProgram()
    {
        if (!isStep1Completed)
        {
            ShowWarning("Từ chối nạp code: Vui lòng hoàn thành nối dây (Bước 1) trước!");
            return;
        }

        isPLCProgramLoaded = true;
        Debug.Log("Đã nạp code PLC thành công!");
        CheckFinalCompletion();
    }

    private void CheckFinalCompletion()
    {
        if (isStep1Completed && isPLCProgramLoaded)
        {
            isAllStepsCompleted = true;
            HideWarning();
            Debug.Log("TẤT CẢ CÁC BƯỚC HOÀN THÀNH. ĐÈN ĐÃ SÁNG.");
        }
    }

    private void UpdateStep1UI()
    {
        if (step1Text != null)
        {
            step1Text.color = isStep1Completed ? textCompleteColor : textIncompleteColor;
        }
    }

    private void ShowWarning(string message)
    {
        if (warningPanel != null)
        {
            warningPanel.SetActive(true);
            if (warningText != null) warningText.text = message;
        }
    }

    private void HideWarning()
    {
        if (warningPanel != null) warningPanel.SetActive(false);
    }

    private void TurnOffAllLights()
    {
        Debug.Log("ĐÃ NGẮT TOÀN BỘ ĐÈN!");
    }

    public bool IsCircuitValid()
    {
        // Áp dụng biến Debug cho hàm truy xuất độc lập
        if (isWiringCorrect) return true;

        Wire[] allWires = FindObjectsByType<Wire>(FindObjectsSortMode.None);
        
        if (allWires.Length < totalRequiredWires) return false;

        foreach (Terminal t in requiredTerminals)
        {
            if (t.wireStack.Count == 0) return false;
        }

        foreach (Wire w in allWires)
        {
            if (!w.isConnectedValid) return false;
        }

        return true;
    }
}