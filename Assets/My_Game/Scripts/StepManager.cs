using System.Collections.Generic;
using UnityEngine;

public class StepManager : MonoBehaviour
{
    public static StepManager Instance;

    [Header("--- DEBUG / CHEAT (Dành cho Test) ---")]
    [Tooltip("Tích vào đây để bỏ qua logic kiểm tra, cho phép test nhanh nút bấm")]
    public bool cheat_SkipStep1 = false; 
    public bool cheat_SkipStep2 = false; 

    [Header("--- TRẠNG THÁI THỰC TẾ ---")]
    // Bước 1 thực tế được kiểm tra bằng danh sách 'steps', nên ở đây ta chỉ cần biến lưu thực tế của Bước 2
    public bool real_isStep2Completed = false; 

    [Header("--- CẤU HÌNH BƯỚC NỐI DÂY (BƯỚC 1) ---")]
    [Tooltip("Kéo các script Step vào đây theo đúng thứ tự 1, 2, 3...")]
    public List<GameStep> steps; //

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // ===============================================
    // HÀM KIỂM TRA ĐIỀU KIỆN TƯƠNG TÁC PHẦN CỨNG
    // ===============================================
    public bool CanInteractWithButtons()
    {
        // Bước 1 coi là xong nếu: Đã nối dây xong THẬT SỰ HOẶC đang bật Cheat Bước 1
        bool isStep1Done = AreAllStepsCompleted() || cheat_SkipStep1;
        
        // Bước 2 coi là xong nếu: Đã nạp code THẬT SỰ HOẶC đang bật Cheat Bước 2
        bool isStep2Done = real_isStep2Completed || cheat_SkipStep2;

        return isStep1Done && isStep2Done;
    }

    // ===============================================
    // LOGIC THỰC TẾ KIỂM TRA DÂY CHUYỀN (GIỮ NGUYÊN)
    // ===============================================
    public void CheckAllSteps() 
    {
        bool isPreviousComplete = true; 

        foreach (var step in steps) 
        {
            if (isPreviousComplete) 
            {
                step.EvaluateStep(); 
                isPreviousComplete = step.IsCompleted;  
            }
            else 
            {
                step.ResetStep();
            }
        }
    }

    public bool AreAllStepsCompleted()
    {
        if (steps == null || steps.Count == 0) return false;

        foreach (var step in steps)
        {
            if (!step.IsCompleted)
            {
                return false;
            }
        }
        return true;
    }
}