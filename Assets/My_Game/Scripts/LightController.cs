using UnityEngine;

public class LightController : MonoBehaviour
{
    [Header("Cấu hình Tên Công Tắc")]
    public string switchName_00 = "M0"; 
    public string switchName_01 = "M1"; 
    public string switchName_02 = "M2"; 

    [Header("Tham chiếu 2 Đèn")]
    public Renderer light1Renderer; 
    public Renderer light2Renderer; 

    [Header("Vật liệu màu sắc")]
    public Material onMat;
    public Material offMat;

    // Đăng ký lắng nghe sự kiện khi Script được bật
    private void OnEnable()
    {
        // Chờ 0.1s để đảm bảo PLCManager đã khởi tạo xong Instance
        Invoke(nameof(SubscribeToEvent), 0.1f);
    }

    private void SubscribeToEvent()
    {
        if (PLCManager.Instance != null)
        {
            // Gắn hàm UpdateLights vào cái "loa" của PLCManager
            PLCManager.Instance.OnStateUpdated += UpdateLights;
            
            // Chạy thử 1 lần đầu tiên để cập nhật trạng thái ban đầu
            UpdateLights(); 
        }
    }

    // Hủy lắng nghe khi tắt game hoặc chuyển scene để tránh lỗi rò rỉ bộ nhớ
    private void OnDisable()
    {
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.OnStateUpdated -= UpdateLights;
        }
    }

    // HÀM NÀY THAY THẾ CHO UPDATE - CHỈ CHẠY KHI PLC CÓ TIN NHẮN MỚI
    private void UpdateLights()
    {
        bool m0_on = GetStateSafe(switchName_00);
        bool m1_on = GetStateSafe(switchName_01);
        bool m2_on = GetStateSafe(switchName_02);

        bool isLight1On = false;
        bool isLight2On = false;

        // XỬ LÝ LOGIC KỊCH BẢN
        isLight1On = (m0_on || isLight1On) && !m2_on && !isLight2On;
        isLight2On = (m1_on || isLight2On) && !m2_on && !isLight1On;

        // Áp dụng màu sắc
        if (light1Renderer != null) light1Renderer.material = isLight1On ? onMat : offMat;
        if (light2Renderer != null) light2Renderer.material = isLight2On ? onMat : offMat;
    }

    private bool GetStateSafe(string switchName)
    {
        if (string.IsNullOrEmpty(switchName)) return false;
        
        if (PLCManager.Instance.switchStates.TryGetValue(switchName, out bool state))
        {
            // Đã xóa Debug.Log ở đây để Console của bạn được sạch sẽ gọn gàng!
            return state;
        }
        return false; 
    }
}