using UnityEngine;
using UnityEngine.EventSystems;

public class RenderTextureWiring : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("--- CAMERAS & PREFAB ---")]
    public Camera renderCamera; 
    [Tooltip("Kéo Prefab sợi dây mới vào đây")]
    public GameObject wirePrefab; 
    [Tooltip("Chọn Layer TerminalLayer mà bạn đã tạo cho các cọc cắm")]
    public LayerMask terminalLayer; 

    private RectTransform rectTransform;
    private Terminal startingTerminal;
    private Wire currentDrawingWire;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    // 1. KHI BẤM CHUỘT
    public void OnPointerDown(PointerEventData eventData)
    {
        Ray ray = GetRayFromRenderTexture(eventData);
        
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, terminalLayer))
        {
            Terminal hitTerminal = hit.collider.GetComponent<Terminal>();
            
            if (hitTerminal != null)
            {
                startingTerminal = hitTerminal;
                
                // Sinh ra dây và đặt tạm tại cọc xuất phát
                GameObject wireObj = Instantiate(wirePrefab, startingTerminal.transform.position, Quaternion.identity);
                currentDrawingWire = wireObj.GetComponent<Wire>();
                currentDrawingWire.SetPositions(startingTerminal.transform.position, startingTerminal.transform.position);
            }
        }
    }

    // 2. KHI KÉO CHUỘT
    public void OnDrag(PointerEventData eventData)
    {
        if (currentDrawingWire != null && startingTerminal != null)
        {
            Ray ray = GetRayFromRenderTexture(eventData);
            Plane plane = new Plane(-renderCamera.transform.forward, startingTerminal.transform.position);
            
            if (plane.Raycast(ray, out float distance))
            {
                Vector3 endPos = ray.GetPoint(distance);
                currentDrawingWire.SetPositions(startingTerminal.transform.position, endPos);
            }
        }
    }

    // 3. KHI NHẢ CHUỘT
    public void OnPointerUp(PointerEventData eventData)
    {
        if (currentDrawingWire != null)
        {
            Ray ray = GetRayFromRenderTexture(eventData);
            
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, terminalLayer))
            {
                Terminal endingTerminal = hit.collider.GetComponent<Terminal>();

                if (endingTerminal != null && endingTerminal != startingTerminal)
                {
                    // Chốt dây và tự động gọi Manager chấm điểm
                    currentDrawingWire.SetupWire(startingTerminal, endingTerminal);
                    currentDrawingWire = null;
                    startingTerminal = null;
                    return;
                }
            }

            // Nếu thả trượt, tự xóa dây đang vẽ dở
            Destroy(currentDrawingWire.gameObject);
            currentDrawingWire = null;
            startingTerminal = null;
        }
    }

    private Ray GetRayFromRenderTexture(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform, eventData.position, eventData.pressEventCamera, out Vector2 localCursor);

        Rect rect = rectTransform.rect;
        float normalizedX = (localCursor.x - rect.x) / rect.width;
        float normalizedY = (localCursor.y - rect.y) / rect.height;

        return renderCamera.ViewportPointToRay(new Vector3(normalizedX, normalizedY, 0));
    }
}