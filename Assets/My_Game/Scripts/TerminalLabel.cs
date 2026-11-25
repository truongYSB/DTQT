using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class TerminalLabel : MonoBehaviour
{
    [Header("Tùy chỉnh Dữ liệu & Kích thước")]
    public float fontSize = 14f;
    public Vector3 offset = new Vector3(0, 0.05f, 0); 
    public float scale = 0.01f;

    [Header("Tùy chỉnh Lề (Padding)")]
    public int paddingLeft = 10;
    public int paddingRight = 10;
    public int paddingTop = 5;
    public int paddingBottom = 5;

    [Header("Màu sắc & Hình nền")]
    public Color textColor = Color.white;
    public Color backgroundColor = new Color(0f, 0f, 0f, 0.8f);
    
    [Tooltip("Kéo hình bo góc vào đây (tùy chọn)")]
    public Sprite backgroundSprite; 

    private GameObject labelCanvas;
    private static List<TerminalLabel> allLabels = new List<TerminalLabel>();
    private Camera mainCamera;

    void Awake()
    {
        mainCamera = Camera.main;
        if (!allLabels.Contains(this)) allLabels.Add(this);
        
        CreateUIAutomatically();
    }

    private void CreateUIAutomatically()
    {
        // 1. Tạo Canvas 3D
        labelCanvas = new GameObject("AutoCanvas_" + gameObject.name);
        labelCanvas.transform.SetParent(this.transform);
        labelCanvas.transform.localPosition = offset;
        labelCanvas.transform.localScale = new Vector3(scale, scale, scale);

        Canvas canvas = labelCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        
        // 2. Tạo Background
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(labelCanvas.transform, false);
        Image bgImage = bgObj.AddComponent<Image>();
        
        bgImage.color = backgroundColor;
        
        if (backgroundSprite != null)
        {
            bgImage.sprite = backgroundSprite;
            bgImage.type = Image.Type.Sliced;
        }
        bgImage.raycastTarget = false; 

        HorizontalLayoutGroup layout = bgObj.AddComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(paddingLeft, paddingRight, paddingTop, paddingBottom); 
        layout.childAlignment = TextAnchor.MiddleCenter;

        ContentSizeFitter fitter = bgObj.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // 3. Tạo chữ TextMeshPro
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(bgObj.transform, false);
        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        
        tmp.text = gameObject.name; 
        tmp.fontSize = fontSize;
        tmp.color = textColor;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
    }

    void Update()
    {
        if (mainCamera != null && labelCanvas != null && labelCanvas.activeSelf)
        {
            labelCanvas.transform.LookAt(labelCanvas.transform.position + mainCamera.transform.rotation * Vector3.forward,
                             mainCamera.transform.rotation * Vector3.up);
        }
    }

    void OnDestroy()
    {
        allLabels.Remove(this);
    }

    public void ToggleSingleLabel(bool isVisible)
    {
        if (labelCanvas != null) labelCanvas.SetActive(isVisible);
    }

    public static void ToggleAllLabels(bool isVisible)
    {
        foreach (TerminalLabel label in allLabels)
        {
            if (label != null) label.ToggleSingleLabel(isVisible);
        }
    }
}