using System.Collections.Generic;
using UnityEngine;

public class StepManager : MonoBehaviour
{
    public static StepManager Instance;

    [Tooltip("Kéo các script Step vào đây theo đúng thứ tự 1, 2, 3...")]
    public List<GameStep> steps;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Hàm này sẽ được gọi liên tục hoặc gọi mỗi khi có sự thay đổi (như rút/cắm dây)
    public void CheckAllSteps()
    {
        bool isPreviousComplete = true; // Điều kiện dây chuyền

        foreach (var step in steps)
        {
            // Nếu các bước trước đó đã xong, cho phép kiểm tra bước hiện tại
            if (isPreviousComplete)
            {
                step.EvaluateStep();
                isPreviousComplete = step.IsCompleted; 
            }
            else
            {
                // Nếu có 1 bước bị sai, toàn bộ các bước sau nó bị Reset về màu gốc
                step.ResetStep();
            }
        }
    }
}