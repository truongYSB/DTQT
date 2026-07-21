using UnityEngine;
using TMPro;

public class Step2_PLC : GameStep
{
    [Header("Panel 3 References")]
    public TextMeshProUGUI panel3Text;
    public string successMessage = "Đã nạp code PLC thành công";
    public string defaultMessage = "Chờ nạp code PLC...";

    // Tạm thời hardcode là true như bạn yêu cầu. 
    // Sau này có thể public ra để script Gateway/Node.js sửa đổi.
    public bool isPLCLoaded = true; 

    public override void EvaluateStep()
    {
        if (isPLCLoaded)
        {
            IsCompleted = true;
            if (panel3Text != null) 
            {
                panel3Text.text = successMessage;
                panel3Text.color = Color.green;
            }
        }
        else
        {
            IsCompleted = false;
            if (panel3Text != null) 
            {
                panel3Text.text = defaultMessage;
                panel3Text.color = Color.white;
            }
        }
        
        UpdateUI(); // Cập nhật màu xanh/gốc cho Button Bước 2
    }

    public override void ResetStep()
    {
        base.ResetStep(); // Trả Button về màu gốc
        // Khi lùi bước, dọn dẹp text ở Panel 3
        if (panel3Text != null) 
        {
            panel3Text.text = defaultMessage;
            panel3Text.color = Color.white;
        }
    }
}