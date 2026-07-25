using UnityEngine;

public class Step1_Wiring : GameStep
{
    public override void EvaluateStep()
    {
        // Lấy trực tiếp trạng thái hoàn thành từ biến mới isStep1Done thay vì tên cũ
        bool isWiredCorrectly = CircuitManager.Instance.isStep1Done;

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