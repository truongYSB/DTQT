using UnityEngine;

public class Step1_Wiring : GameStep
{
    public override void EvaluateStep()
    {
        // Hỏi CircuitManager xem mạch đã cắm đủ và chuẩn chưa
        // (Bạn cần viết thêm hàm IsCircuitValid() trả về bool trong CircuitManager)
        bool isWiredCorrectly = CircuitManager.Instance.IsCircuitValid();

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