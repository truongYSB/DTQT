using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem; // Bắt buộc để dùng New Input System

public class Switch3DController : MonoBehaviour
{
    [Header("Cấu hình IoT")]
    public string switchName = "M0"; 

    [Header("Cấu hình Góc xoay (Animation)")]
    public Vector3 offRotation = new Vector3(0, 0, 0);   
    public Vector3 onRotation = new Vector3(45, 0, 0);  
    public float animationSpeed = 10f; 

    private bool isAnimating = false; 

    void Update()
    {
        // 1. Kiểm tra xem chuột có đang tồn tại không
        if (Mouse.current == null) return;

        // 2. Chỉ thực thi lệnh đúng vào khung hình (frame) mà người chơi click chuột trái
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        // 3. Phóng tia laser từ Camera tới vị trí con trỏ chuột
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        // 4. Kiểm tra xem tia laser có chạm vào vật thể nào không
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            // Nếu vật thể chạm phải chính là cái công tắc đang chứa script này
            if (hit.collider.gameObject == gameObject)
            {
                Debug.Log($"[3D Switch] Đã click trúng công tắc: {gameObject.name}");
                HandleClick();
            }
        }
    }

    private void HandleClick()
    {
        // Ngăn chặn việc bấm liên tục khi công tắc đang trong quá trình gạt
        if (isAnimating) return; 

        // 1. Hỏi PLCManager xem trạng thái HIỆN TẠI
        bool currentState = false;
        if (PLCManager.Instance != null && PLCManager.Instance.switchStates.ContainsKey(switchName))
        {
            currentState = PLCManager.Instance.switchStates[switchName];
        }

        // 2. Lật ngược trạng thái để tạo lệnh mới
        bool targetState = !currentState;
        string command = targetState ? $"{switchName}_ON" : $"{switchName}_OFF";
        
        // 3. Gửi lệnh đi
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.SendCommand(command);
        }

        // 4. Kích hoạt hiệu ứng gạt công tắc
        StartCoroutine(AnimateSwitch(targetState));
    }

    // Coroutine tạo hiệu ứng xoay mượt mà
    private IEnumerator AnimateSwitch(bool targetState)
    {
        isAnimating = true;
        
        Vector3 targetEuler = targetState ? onRotation : offRotation;
        Quaternion targetRotation = Quaternion.Euler(targetEuler);

        while (Quaternion.Angle(transform.localRotation, targetRotation) > 0.1f)
        {
            transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, Time.deltaTime * animationSpeed);
            yield return null; 
        }

        transform.localRotation = targetRotation; 
        isAnimating = false;
    }
}