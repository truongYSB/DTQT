using UnityEngine;
using UnityEngine.EventSystems; // Bắt buộc cho UI
using UnityEngine.InputSystem;

public class RenderTextureWiring : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("--- CAMERAS ---")]
    [Tooltip("Camera đang quay không gian chứa PLC và Terminals")]
    public Camera renderCamera; 

    private RectTransform rectTransform;
    
    // Lưu trữ thông tin tương tự như cách bạn làm trong Terminal
    private Terminal currentSourceTerminal;
    private Wire currentDraggingWire;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    // 1. KHI VỪA BẤM CHUỘT XUỐNG RAW IMAGE
    public void OnPointerDown(PointerEventData eventData)
    {
        Ray ray = GetRayFromRenderTexture(eventData);
        
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Terminal hitTerminal = hit.collider.GetComponent<Terminal>();
            
            // Nếu bấm trúng cục nguồn và cục nguồn đó có chứa WirePrefab
            if (hitTerminal != null && hitTerminal.wirePrefab != null)
            {
                currentSourceTerminal = hitTerminal;
                
                // Sinh ra dây và gắn đầu A vào cọc
                currentDraggingWire = Instantiate(hitTerminal.wirePrefab, hitTerminal.transform.position, Quaternion.identity);
                currentDraggingWire.AttachEndToTerminal(WireEnd.A, currentSourceTerminal);
            }
        }
    }

    // 2. KHI GIỮ VÀ KÉO CHUỘT TRÊN RAW IMAGE
    public void OnDrag(PointerEventData eventData)
    {
        if (currentDraggingWire != null)
        {
            Ray ray = GetRayFromRenderTexture(eventData);
            
            // Tạo một mặt phẳng ảo tại vị trí cọc A để dây bám theo (tránh dây bị bay lung tung trong 3D)
            Plane plane = new Plane(renderCamera.transform.forward, currentSourceTerminal.transform.position);
            
            if (plane.Raycast(ray, out float distance))
            {
                Vector3 endPos = ray.GetPoint(distance);
                currentDraggingWire.SetFreeEndWorldLocation(WireEnd.B, endPos);
            }
        }
    }

    // 3. KHI NHẢ CHUỘT RA
    public void OnPointerUp(PointerEventData eventData)
    {
        if (currentDraggingWire != null)
        {
            Ray ray = GetRayFromRenderTexture(eventData);
            
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Terminal targetTerminal = hit.collider.GetComponent<Terminal>();

                // Nếu nhả chuột trúng cọc đích hợp lệ
                if (targetTerminal != null && targetTerminal != currentSourceTerminal)
                {
                    currentDraggingWire.AttachEndToTerminal(WireEnd.B, targetTerminal);
                    currentDraggingWire = null;
                    currentSourceTerminal = null;
                    return;
                }
            }

            // Nếu nhả trượt ra ngoài -> Xóa dây
            Destroy(currentDraggingWire.gameObject);
            currentDraggingWire = null;
            currentSourceTerminal = null;
        }
    }

    // ==========================================
    // HÀM TOÁN HỌC: ĐỔI TỌA ĐỘ CHUỘT THÀNH TIA RAY
    // ==========================================
    private Ray GetRayFromRenderTexture(PointerEventData eventData)
    {
        // 1. Lấy tọa độ local của chuột trên cái RawImage
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform, 
            eventData.position, 
            eventData.pressEventCamera, 
            out Vector2 localCursor
        );

        // 2. Đổi tọa độ local thành dạng chuẩn hóa từ 0.0 đến 1.0 (UV Coordinates)
        Rect rect = rectTransform.rect;
        float normalizedX = (localCursor.x - rect.x) / rect.width;
        float normalizedY = (localCursor.y - rect.y) / rect.height;

        // 3. Yêu cầu Camera phụ bắn tia từ tọa độ chuẩn hóa đó
        return renderCamera.ViewportPointToRay(new Vector3(normalizedX, normalizedY, 0));
    }
}