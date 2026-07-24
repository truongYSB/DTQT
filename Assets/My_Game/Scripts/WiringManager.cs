using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// Class định nghĩa một bước nối dây (Công thức)
[System.Serializable]
public class WiringRecipeStep
{
    public string stepName; // Tên bước cho dễ nhìn (VD: Nguồn -> H1)
    public Terminal terminalA;
    public Terminal terminalB;

    [Header("Trạng thái (Không tick)")]
    public bool isCompleted = false; // Biến bool xác nhận bước này đã xong chưa
    [HideInInspector] public Wire connectedWire; // Lưu trữ sợi dây đang nối thành công bước này
}

public class WiringManager : MonoBehaviour
{
    public static WiringManager Instance;

    [Header("--- CÔNG THỨC ĐẤU NỐI (RECIPES) ---")]
    public List<WiringRecipeStep> recipeSteps;

    [Header("--- CÀI ĐẶT MÀU SẮC ---")]
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;

    [Header("--- SỰ KIỆN KHI XONG BÀI ---")]
    public UnityEvent OnAllWiringCompleted; // Gọi hàm bật đèn/nạp code khi nối đúng hết

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Đồng bộ UI ngay khi bắt đầu
        SyncUIText();
    }

    // Hàm kiểm tra mỗi khi có dây mới được nối
    public void ValidateNewWire(Wire newWire)
    {
        Terminal t1 = newWire.startTerminal;
        Terminal t2 = newWire.endTerminal;
        bool isMatchedWithRecipe = false;

        foreach (WiringRecipeStep step in recipeSteps)
        {
            // Kiểm tra xem dây có khớp với công thức không (A nối B, hoặc B nối A đều đúng)
            if ((step.terminalA == t1 && step.terminalB == t2) ||
                (step.terminalA == t2 && step.terminalB == t1))
            {
                isMatchedWithRecipe = true;
                // CircuitManager.Instance.HideWarning(); // tam thời ẩn cảnh báo khi nối đúng công thức
                // TRƯỜNG HỢP: Đã nối dây này rồi (trùng lặp)
                if (step.isCompleted)
                {
                    Debug.Log("Dây này đã được nối rồi! Hủy dây mới.");
                    Destroy(newWire.gameObject); // Xóa dây thừa ngay lập tức
                    return;
                }
                // TRƯỜNG HỢP: Nối đúng công thức
                else
                {
                    Debug.Log($"Nối thành công bước: {step.stepName}");
                    step.isCompleted = true;
                    step.connectedWire = newWire; // Ghi nhớ dây này vào công thức

                    newWire.SetWireState(correctColor, true); // Đổi màu xanh

                    CheckOverallProgress(); // Kiểm tra xem đã hoàn thành toàn bộ bài chưa
                    SyncUIText(); // Đồng bộ UI ngay khi có thay đổi
                    break;
                }
            }
        }

        // TRƯỜNG HỢP: Nối sai (Không có trong bất kỳ công thức nào)
        if (!isMatchedWithRecipe)
        {
            Debug.Log("Nối sai công thức! Dây sẽ biến mất sau 10s.");
            newWire.SetWireState(wrongColor, false); // Đổi màu đỏ và chạy đếm ngược hủy

            // === CODE THÊM MỚI BẮT ĐẦU TỪ ĐÂY ===
            // Gọi hàm hiển thị Warning trên màn hình UI
            // if (CircuitManager.Instance != null)
            // {
            //     CircuitManager.Instance.ShowWarning("CẢNH BÁO: Nối sai công thức! Dây sẽ tự hủy.");
            // }
            // ====================================
        }
    }

    // Kiểm tra xem tất cả các biến bool (isCompleted) đã true hết chưa
    private void CheckOverallProgress()
    {
        bool isAllDone = true;
        foreach (WiringRecipeStep step in recipeSteps)
        {
            if (step.isCompleted == false)
            {
                isAllDone = false;
                break;
            }
        }

        if (isAllDone)
        {
            Debug.Log("CHUẨN XÁC! ĐÃ HOÀN THÀNH TOÀN BỘ CÁC BƯỚC NỐI DÂY.");
            OnAllWiringCompleted?.Invoke(); // Kích hoạt các script khác (Mở khóa nút nạp code PLC)
        }
    }

    // Thêm hàm này vào trong class WiringManager
    public void SyncUIText()
    {
        List<string> names = new List<string>();
        List<bool> statuses = new List<bool>();

        // Lặp qua danh sách công thức của bạn. 
        // Đổi tên 'recipeSteps' thành tên List thực tế trong script của bạn
        foreach (var recipe in recipeSteps)
        {
            // LƯU Ý QUAN TRỌNG: 
            // Bạn cần thay đổi '.stepName' và '.isCompleted' thành tên biến mô tả chữ 
            // và biến lưu trạng thái đúng/sai thực tế bên trong class Recipe của bạn.

            // Ví dụ, giả sử tên công thức là recipe.recipeName
            names.Add(recipe.stepName);
            statuses.Add(recipe.isCompleted);
        }

        if (CircuitManager.Instance != null)
        {
            CircuitManager.Instance.UpdateInstructionUI(names, statuses);
        }
    }
}