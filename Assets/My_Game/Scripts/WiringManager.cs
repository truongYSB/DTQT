using System.Collections.Generic;
using System.Linq; // Bắt buộc thêm thư viện này để dùng thuật toán sắp xếp OrderByDescending
using UnityEngine;
using UnityEngine.Events;

// ==========================================
// CẤU TRÚC DỮ LIỆU MỚI: QUẢN LÝ MODEL 3D TĨNH
// ==========================================
[System.Serializable]
public class Wire3DModelGroup
{
    [Tooltip("Tên để bạn dễ quản lý, VD: Nguồn 24V -> M0 và M1")]
    public string groupName;
    
    [Tooltip("Danh sách TÊN CÁC BƯỚC (stepName) trong Recipe cần được nối xong để hiện model này")]
    public List<string> requiredStepNames; 
    
    [Tooltip("Kéo Model 3D tương ứng từ Hierarchy vào đây")]
    public GameObject preMade3DModel;
}

[System.Serializable]
public class WiringRecipeStep
{
    public string stepName; 
    public Terminal terminalA;
    public Terminal terminalB;

    [Header("Trạng thái (Không tick)")]
    public bool isCompleted = false; 
    [HideInInspector] public Wire connectedWire; 
}

public class WiringManager : MonoBehaviour
{
    public static WiringManager Instance;

    [Header("--- CÔNG THỨC ĐẤU NỐI (RECIPES) ---")]
    public List<WiringRecipeStep> recipeSteps;

    [Header("--- KHO MODEL 3D TĨNH ---")]
    [Tooltip("Tạo danh sách các Model 3D đại diện cho các cụm dây")]
    public List<Wire3DModelGroup> modelGroups;

    [Header("--- CÀI ĐẶT MÀU SẮC ---")]
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;

    [Header("--- SỰ KIỆN KHI XONG BÀI ---")]
    public UnityEvent OnAllWiringCompleted;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        SyncUIText();

        // Ẩn tất cả các Model 3D khi vừa bắt đầu game
        foreach (var group in modelGroups)
        {
            if (group.preMade3DModel != null)
            {
                group.preMade3DModel.SetActive(false);
            }
        }
    }

    public void ValidateNewWire(Wire newWire)
    {
        Terminal t1 = newWire.startTerminal;
        Terminal t2 = newWire.endTerminal;
        bool isMatchedWithRecipe = false;

        foreach (WiringRecipeStep step in recipeSteps)
        {
            if ((step.terminalA == t1 && step.terminalB == t2) ||
                (step.terminalA == t2 && step.terminalB == t1))
            {
                isMatchedWithRecipe = true;
                
                if (step.isCompleted)
                {
                    // Debug.Log("Dây này đã được nối rồi! Hủy dây kéo tay mới.");
                    Destroy(newWire.gameObject); 
                    return;
                }
                else
                {
                    // Debug.Log($"Nối thành công bước: {step.stepName}");
                    step.isCompleted = true;
                    WebLog.Action($"Đấu dây thành công: {step.stepName}", "WIRE_CONNECT_SUCCESS");
                    
                    // 1. Kích hoạt thuật toán hiển thị Model 3D tĩnh (Ẩn A-B, hiện A-B-C)
                    UpdateStatic3DModels(); 

                    // 2. NGAY LẬP TỨC XÓA LINE RENDERER!
                    // Vì bây giờ hình ảnh dây đã được thay bằng Model 3D đẹp mắt
                    Destroy(newWire.gameObject);

                    CheckOverallProgress(); 
                    SyncUIText(); 
                    break;
                }
            }
        }

        // ====================================================
        // TRƯỜNG HỢP: NỐI SAI CÔNG THỨC
        // ====================================================
        if (!isMatchedWithRecipe)
        {
            // Debug.Log("Nối sai công thức! Dây sẽ đổi màu đỏ và biến mất sau 10s.");
            WebLog.Error("Đấu dây sai công thức!", "WIRE_CONNECT_FAIL");
            newWire.SetWireState(wrongColor, false); 
        }
    }

    // ====================================================
    // THUẬT TOÁN ƯU TIÊN MODEL GỘP
    // ====================================================
    public void UpdateStatic3DModels()
    {
        var sortedGroups = modelGroups.OrderByDescending(g => g.requiredStepNames.Count).ToList();
        List<string> claimedSteps = new List<string>();
        foreach (var group in sortedGroups)
        {
            bool allRecipesMet = true;
            bool isAlreadyClaimed = false;
            foreach (var reqStepName in group.requiredStepNames)
            {
                if (!IsRecipeCompleted(reqStepName)) 
                {
                    allRecipesMet = false;
                }
                if (claimedSteps.Contains(reqStepName))
                {
                    isAlreadyClaimed = true;
                    break;
                }
            }
            if (allRecipesMet && !isAlreadyClaimed)
            {
                if (group.preMade3DModel != null) group.preMade3DModel.SetActive(true);
                claimedSteps.AddRange(group.requiredStepNames);
            }
            else
            {
                if (group.preMade3DModel != null) group.preMade3DModel.SetActive(false);
            }
        }
    }

    // Hàm hỗ trợ dò tìm trạng thái của Recipe thông qua tên
    private bool IsRecipeCompleted(string name)
    {
        foreach (var step in recipeSteps)
        {
            if (step.stepName == name) return step.isCompleted;
        }
        return false;
    }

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
            // Debug.Log("CHUẨN XÁC! ĐÃ HOÀN THÀNH TOÀN BỘ CÁC BƯỚC NỐI DÂY.");
            OnAllWiringCompleted?.Invoke();
        }
    }

    public void SyncUIText()
    {
        List<string> names = new List<string>();
        List<bool> statuses = new List<bool>();

        foreach (var recipe in recipeSteps)
        {
            names.Add(recipe.stepName);
            statuses.Add(recipe.isCompleted);
        }

        if (CircuitManager.Instance != null)
        {
            CircuitManager.Instance.UpdateInstructionUI(names, statuses);
        }
    }
}