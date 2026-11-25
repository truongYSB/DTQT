using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider))]
public class IoTStick3D : MonoBehaviour
{
    [Header("Cấu Hình IoT")]
    public string switchName = "M0";
    public Animator stickAnimator;

    [Header("Cấu Hình Âm Thanh")]
    public AudioClip clickSound;
    private AudioSource audioSource;

    private bool isWaitingForResponse = false;
    private bool currentState = false;
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
    }

    private void OnEnable() { Invoke(nameof(SubscribeToEvent), 0.1f); }

    private void SubscribeToEvent()
    {
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.OnDeviceUpdated += HandleDeviceUpdate;
            if (PLCManager.Instance.switchStates.TryGetValue(switchName, out bool state)) currentState = state;
            UpdateStickState();
        }
    }

    private void OnDisable()
    {
        if (PLCManager.Instance != null) PLCManager.Instance.OnDeviceUpdated -= HandleDeviceUpdate;
    }

    private void HandleDeviceUpdate(string updatedDeviceName)
    {
        if (updatedDeviceName == switchName)
        {
            // 1. Chỉ mở khóa thao tác khi Gateway phản hồi đúng biến này
            isWaitingForResponse = false;

            // 2. Chốt trạng thái mới từ PLC
            if (PLCManager.Instance.switchStates.TryGetValue(switchName, out bool state)) currentState = state;

            // 3. Thoát khỏi màu vàng LOAD, cập nhật về màu xanh/đỏ
            UpdateStickState();
        }
    }

    public void UpdateStickState()
    {
        if (stickAnimator != null && !isWaitingForResponse)
            stickAnimator.SetInteger("State", currentState ? 1 : 0);
    }

    public void ProcessClick()
    {
        // 1. KHÔI PHỤC: Cảnh báo nếu chưa làm xong Bước 1/Bước 2
        if (StepManager.Instance != null && !StepManager.Instance.CanInteractWithButtons())
        {
            if (CircuitManager.Instance != null)
            {
                CircuitManager.Instance.ShowWarningTemporary("Từ chối thao tác: Vui lòng hoàn thành tất cả các bước trước!", 4f);
            }
            return;
        }

        // Xác định trạng thái người dùng đang muốn gạt (Bật hoặc Tắt)
        bool targetState = !currentState;

        // ========================================================
        // 2. [SỬA LỖI]: CHẶN THAO TÁC KHI MOTOR ĐANG QUAY
        // ========================================================
        if (DigitalTwinMotor.Instance != null && DigitalTwinMotor.Instance.isMotorBusy)
        {
            // Chỉ chặn khi người dùng cố gắng gạt TẮT (targetState == false)
            if (!targetState)
            {
                return; // Thoát hàm ngay lập tức, hủy bỏ thao tác click
            }
        }

        // 3. Chặn click spam nếu đang đợi phản hồi từ Gateway
        if (isWaitingForResponse) return;

        if (clickSound != null && audioSource != null) audioSource.PlayOneShot(clickSound);

        string command = targetState ? $"{switchName}_ON" : $"{switchName}_OFF";

        if (PLCManager.Instance != null) PLCManager.Instance.SendCommand(command);

        // 4. Khóa nút và ép Animator sang trạng thái LOAD (2 là Chờ Bật, 3 là Chờ Tắt)
        isWaitingForResponse = true;
        if (stickAnimator != null) stickAnimator.SetInteger("State", targetState ? 2 : 3);
        WebLog.Action($"Đã {(targetState ? "bật" : "tắt")} công tắc {switchName}", "SWITCH_TOGGLE");
    }
}