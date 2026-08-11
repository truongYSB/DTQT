using UnityEngine;
using UnityEngine.UI;

public abstract class GameStep : MonoBehaviour
{
    [Header("UI Settings")]
    public Button stepButton;
    public Color completeColor = Color.green;

    private Image buttonImage;
    private Color originalColor;

    // Trạng thái hoàn thành của bước này
    public bool IsCompleted { get; protected set; }

    protected virtual void Start()
    {
        if (stepButton != null)
        {
            buttonImage = stepButton.GetComponent<Image>();

            // BỔ SUNG CHECK NULL Ở ĐÂY
            if (buttonImage != null)
            {
                originalColor = buttonImage.color; // Lưu lại màu gốc của Button
            }
        }
    }

    // Hàm trừu tượng: Mỗi bước sẽ tự định nghĩa logic kiểm tra Đúng/Sai riêng
    public abstract void EvaluateStep();

    // Reset lại bước này nếu bước trước đó bị làm sai
    public virtual void ResetStep()
    {
        IsCompleted = false;
        UpdateUI();
    }

    // Đổi màu Button dựa trên trạng thái
    protected void UpdateUI()
    {
        // Đã có check null, rất an toàn
        if (buttonImage != null)
        {
            buttonImage.color = IsCompleted ? completeColor : originalColor;
        }
    }
}