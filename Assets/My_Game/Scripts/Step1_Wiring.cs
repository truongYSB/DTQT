using UnityEngine;

public class Step1_Wiring : GameStep
{
    public override void EvaluateStep()
    {
        // Lấy trực tiếp trạng thái hoàn thành đã được WiringManager xác nhận
        bool isWiredCorrectly = CircuitManager.Instance.isStep1Completed;

        if (isWiredCorrectly)
        {
            IsCompleted = true;
        }
        else
        {
            IsCompleted = false;
        }
        
        UpdateUI(); // Cập nhật màu xanh/gốc cho Button Bước 1
    }
}