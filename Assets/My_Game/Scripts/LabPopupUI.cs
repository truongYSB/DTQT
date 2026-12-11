using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LabPopupUI : MonoBehaviour
{
    public static LabPopupUI Instance;

    [Header("--- PANEL HƯỚNG DẪN BƯỚC 2 ---")]
    public GameObject step2GuidePanel;
    public TextMeshProUGUI step2GuideText;
    public Button step2OkButton;

    [Header("--- PANEL XÁC NHẬN NỘP BÀI ---")]
    public GameObject confirmSubmitPanel;
    public TextMeshProUGUI confirmSubmitText;
    public Button cancelSubmitButton;
    public Button confirmSubmitButton;

    private Action onConfirmSubmitCallback;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        // Ẩn mặc định khi bắt đầu
        if (step2GuidePanel != null) step2GuidePanel.SetActive(false);
        if (confirmSubmitPanel != null) confirmSubmitPanel.SetActive(false);

        // Tự động gắn sự kiện cho các nút, không cần kéo tay OnClick() trong Inspector
        if (step2OkButton != null)
            step2OkButton.onClick.AddListener(HideStep2Guide);

        if (cancelSubmitButton != null)
            cancelSubmitButton.onClick.AddListener(HideConfirmSubmit);

        if (confirmSubmitButton != null)
            confirmSubmitButton.onClick.AddListener(HandleConfirmSubmit);
    }

    public void ShowStep2Guide(string message)
    {
        if (step2GuideText != null && !string.IsNullOrEmpty(message))
            step2GuideText.text = message;

        if (step2GuidePanel != null)
            step2GuidePanel.SetActive(true);
    }

    public void HideStep2Guide()
    {
        if (step2GuidePanel != null)
            step2GuidePanel.SetActive(false);
    }

    public void ShowConfirmSubmit(float scoreOutOf10, Action onConfirm)
    {
        onConfirmSubmitCallback = onConfirm;

        if (confirmSubmitText != null)
        {
            confirmSubmitText.text = $"Khi bấm nút <color=#b91c1c>Xác nhận</color> bài thực hành sẽ kết thúc và điểm số hiện tại là : <color=#35CF1F>{scoreOutOf10:0.#}/10</color> sẽ được gửi";
        }

        if (confirmSubmitPanel != null)
            confirmSubmitPanel.SetActive(true);
    }

    public void HideConfirmSubmit()
    {
        onConfirmSubmitCallback = null;
        if (confirmSubmitPanel != null)
            confirmSubmitPanel.SetActive(false);
    }

    private void HandleConfirmSubmit()
    {
        if (confirmSubmitPanel != null)
            confirmSubmitPanel.SetActive(false);

        Action callback = onConfirmSubmitCallback;
        onConfirmSubmitCallback = null;
        callback?.Invoke();
    }
}