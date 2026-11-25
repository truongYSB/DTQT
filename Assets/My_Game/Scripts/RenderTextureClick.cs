using UnityEngine;
using UnityEngine.EventSystems;

public class RenderTextureClick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("--- CAMERAS & PREFAB ---")]
    public Camera renderCamera; 
    public GameObject wirePrefab; 
    public LayerMask terminalLayer; 

    // --- THÊM MỚI: LAYER CHO CÔNG TẮC 3D ---
    [Header("--- TƯƠNG TÁC NÚT BẤM ---")]
    public LayerMask switchLayer; 
    // ---------------------------------------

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
        
        // LUỒNG 1: KIỂM TRA CÚ CLICK VÀO CÔNG TẮC (Ưu tiên)
        if (Physics.Raycast(ray, out RaycastHit switchHit, 100f, switchLayer))
        {
            IoTStick3D clickedStick = switchHit.collider.GetComponent<IoTStick3D>();
            if (clickedStick != null)
            {
                clickedStick.ProcessClick(); 
                return; // Nếu đã click trúng công tắc thì dừng, không xét việc vẽ dây nữa
            }
        }

        // LUỒNG 2: KIỂM TRA CÚ CLICK VÀO CỌC ĐỂ VẼ DÂY
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, terminalLayer))
        {
            Terminal hitTerminal = hit.collider.GetComponent<Terminal>();
            
            if (hitTerminal != null)
            {
                startingTerminal = hitTerminal;
                GameObject wireObj = Instantiate(wirePrefab, startingTerminal.transform.position, Quaternion.identity);
                currentDrawingWire = wireObj.GetComponent<Wire>();
                currentDrawingWire.SetPositions(startingTerminal.transform.position, startingTerminal.transform.position);
            }
        }
    }

    // 2. KHI KÉO CHUỘT (Giữ nguyên)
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

    // 3. KHI NHẢ CHUỘT (Giữ nguyên)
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
                    currentDrawingWire.SetupWire(startingTerminal, endingTerminal);
                    currentDrawingWire = null;
                    startingTerminal = null;
                    return;
                }
            }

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