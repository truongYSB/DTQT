using UnityEngine;

public class WireDragController : MonoBehaviour
{
    [Header("--- CÀI ĐẶT PREFAB ---")]
    public GameObject wirePrefab; // Kéo Wire_Prefab của bạn vào đây
    public LayerMask terminalLayer; // Chọn TerminalLayer bạn vừa tạo ở Bước 2

    private Wire currentDrawingWire;
    private Terminal startingTerminal;
    private bool isDragging = false;

    void Update()
    {
        // 1. KHI NHẤN CHUỘT TRÁI (Bắt đầu vẽ dây)
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, terminalLayer))
            {
                Terminal clickedTerminal = hit.collider.GetComponent<Terminal>();
                if (clickedTerminal != null)
                {
                    StartDrawingWire(clickedTerminal);
                }
            }
        }

        // 2. KHI ĐANG GIỮ VÀ KÉO CHUỘT (Cập nhật điểm cuối của dây theo chuột)
        if (Input.GetMouseButton(0) && isDragging && currentDrawingWire != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            
            // Tạo một mặt phẳng ảo (Plane) đối diện với camera để lấy tọa độ 3D của chuột
            Plane dragPlane = new Plane(-Camera.main.transform.forward, startingTerminal.transform.position);
            
            if (dragPlane.Raycast(ray, out float distance))
            {
                Vector3 mouseWorldPosition = ray.GetPoint(distance);
                currentDrawingWire.SetPositions(startingTerminal.transform.position, mouseWorldPosition);
            }
        }

        // 3. KHI NHẢ CHUỘT (Hoàn thành hoặc Hủy)
        if (Input.GetMouseButtonUp(0) && isDragging)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            // Kiểm tra xem lúc nhả chuột có trúng một cổng cắm nào không
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, terminalLayer))
            {
                Terminal endingTerminal = hit.collider.GetComponent<Terminal>();
                
                // Nếu thả trúng cổng cắm hợp lệ và không phải là cổng xuất phát ban đầu
                if (endingTerminal != null && endingTerminal != startingTerminal)
                {
                    FinishDrawingWire(endingTerminal);
                    return; 
                }
            }

            // Nếu nhả chuột ra ngoài không khí hoặc nhả lại vào cổng cũ -> Hủy dây đang vẽ
            Destroy(currentDrawingWire.gameObject);
            ResetDrawingState();
        }
    }

    private void StartDrawingWire(Terminal startTerm)
    {
        startingTerminal = startTerm;
        isDragging = true;
        
        // Sinh ra sợi dây từ Prefab
        GameObject wireObj = Instantiate(wirePrefab, Vector3.zero, Quaternion.identity);
        currentDrawingWire = wireObj.GetComponent<Wire>();
        
        // Đặt tạm điểm đầu và cuối cùng nằm ở cổng xuất phát
        currentDrawingWire.SetPositions(startingTerminal.transform.position, startingTerminal.transform.position);
    }

    private void FinishDrawingWire(Terminal endTerm)
    {
        // Gắn cổng đầu và cuối cho dây, hàm này sẽ tự gọi Manager để check đúng sai
        currentDrawingWire.SetupWire(startingTerminal, endTerm); 
        ResetDrawingState();
    }

    private void ResetDrawingState()
    {
        isDragging = false;
        currentDrawingWire = null;
        startingTerminal = null;
    }
}