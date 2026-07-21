using UnityEngine;

public class LightController : MonoBehaviour
{
    [Header("Cấu hình Tên Công Tắc")]
    public string switchName_00 = "M0"; 
    public string switchName_01 = "M1"; 
    public string switchName_02 = "M2"; 

    [Header("Tham chiếu 2 Đèn (Material)")]
    public Renderer light1Renderer; 
    public Renderer light2Renderer; 

    [Header("Vật liệu màu sắc")]
    public Material onMat;
    public Material offMat;

    [Header("Tham chiếu 2 Đèn (Ánh sáng Đỏ)")]
    public Light light1Point; 
    public Light light2Point; 

    // ĐƯA BIẾN RA NGOÀI ĐỂ LƯU TRẠNG THÁI (TỰ GIỮ - LATCHING)
    private bool isLight1On = false;
    private bool isLight2On = false;

    private void OnEnable()
    {
        Invoke(nameof(SubscribeToEvent), 0.1f);
    }

    private void SubscribeToEvent()
    {
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.OnStateUpdated += UpdateLights;
            UpdateLights(); 
        }
    }

    private void OnDisable()
    {
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.OnStateUpdated -= UpdateLights;
        }
    }

    private void UpdateLights()
    {
        bool m0_on = GetStateSafe(switchName_00);
        bool m1_on = GetStateSafe(switchName_01);
        bool m2_on = GetStateSafe(switchName_02);

        // LOGIC LADDER MÔ PHỎNG CHÍNH XÁC Y001 VÀ Y002
        // Rung 0: Y001 = (M0 OR Y001) AND (NOT M2) AND (NOT Y002)
        isLight1On = (m0_on || isLight1On) && !m2_on && !isLight2On;

        // Rung 5: Y002 = (M1 OR Y002) AND (NOT M2) AND (NOT Y001)
        isLight2On = (m1_on || isLight2On) && !m2_on && !isLight1On;

        // CẬP NHẬT VẬT LIỆU
        if (light1Renderer != null) light1Renderer.material = isLight1On ? onMat : offMat;
        if (light2Renderer != null) light2Renderer.material = isLight2On ? onMat : offMat;

        // CẬP NHẬT POINT LIGHT ĐỎ
        if (light1Point != null) light1Point.enabled = isLight1On;
        if (light2Point != null) light2Point.enabled = isLight2On;
    }

    private bool GetStateSafe(string switchName)
    {
        if (string.IsNullOrEmpty(switchName)) return false;
        
        if (PLCManager.Instance.switchStates.TryGetValue(switchName, out bool state))
        {
            return state;
        }
        return false; 
    }
}