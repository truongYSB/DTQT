using UnityEngine;

public class LightController : MonoBehaviour
{
    [Header("Cấu hình Tên Công Tắc")]
    public string switchName_00 = "M0"; // Nút chạy đèn 1
    public string switchName_01 = "M1"; // Nút chạy đèn 2
    public string switchName_02 = "M2"; // Nút Stop (Tắt hết)

    [Header("Tham chiếu 2 Đèn (Kéo thả từ Hierarchy vào)")]
    public Renderer light1Renderer; // Đèn 1
    public Renderer light2Renderer; // Đèn 2

    [Header("Vật liệu màu sắc")]
    public Material onMat;
    public Material offMat;

    void Update()
    {
        // 1. Kiểm tra an toàn: Đảm bảo Dictionary đã sẵn sàng
        if (PLCManager.Instance == null || PLCManager.Instance.switchStates == null) return;

        // 2. Lấy trạng thái của M0, M1, M2 một cách an toàn (không bị lỗi nếu chưa có dữ liệu)
        bool m0_on = GetStateSafe(switchName_00);
        bool m1_on = GetStateSafe(switchName_01);
        bool m2_on = GetStateSafe(switchName_02);

        // Biến lưu trạng thái cuối cùng của 2 đèn
        bool isLight1On = false;
        bool isLight2On = false;

        // 3. XỬ LÝ LOGIC KỊCH BẢN
        isLight1On = (m0_on || isLight1On) && !m2_on && !isLight2On;
        isLight2On = (m1_on || isLight2On) && !m2_on && !isLight1On;

        // 4. Áp dụng màu sắc cho Đèn 1
        if (light1Renderer != null)
        {
            light1Renderer.material = isLight1On ? onMat : offMat;
        }

        // 5. Áp dụng màu sắc cho Đèn 2
        if (light2Renderer != null)
        {
            light2Renderer.material = isLight2On ? onMat : offMat;
        }
    }

    // Hàm hỗ trợ "trích xuất" trạng thái từ Từ điển mà không gây lỗi văng game
    private bool GetStateSafe(string switchName)
    {
        if (string.IsNullOrEmpty(switchName)) return false;
        
        // TryGetValue sẽ tự động kiểm tra xem có chìa khóa này chưa, nếu có thì trả về value
        if (PLCManager.Instance.switchStates.TryGetValue(switchName, out bool state))
        {
            Debug.Log($" Đã có trạng thái {switchName} đã nhận: {state}");
            return state;
        }
        return false; // Mặc định là Tắt nếu chưa nhận được lệnh nào từ PLC
    }
}