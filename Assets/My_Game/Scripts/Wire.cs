using System.Collections;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Wire : MonoBehaviour
{
    public Terminal startTerminal;
    public Terminal endTerminal;
    
    private LineRenderer lineRenderer;

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        // Thiết lập dây luôn có 2 điểm (điểm đầu và điểm cuối)
        lineRenderer.positionCount = 2; 
    }

    // Cập nhật vị trí của 2 đầu dây
    public void SetPositions(Vector3 startPos, Vector3 endPos)
    {
        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, endPos);
    }

    // Khi thả chuột đúng cổng, hàm này sẽ được gọi
    public void SetupWire(Terminal start, Terminal end)
    {
        startTerminal = start;
        endTerminal = end;
        
        // Chốt vị trí dây nối giữa 2 cổng
        SetPositions(start.transform.position, end.transform.position);
        
        // Gọi Manager để chấm điểm (như code ở phiên bản trước)
        WiringManager.Instance.ValidateNewWire(this);
    }

    public void SetWireState(Color wireColor, bool isCorrect)
    {
        // Đổi màu dây trên LineRenderer
        lineRenderer.startColor = wireColor;
        lineRenderer.endColor = wireColor;
        lineRenderer.material.color = wireColor;

        if (!isCorrect)
        {
            StartCoroutine(DestroyAfterTime(10f));
        }
    }

    private IEnumerator DestroyAfterTime(float time)
    {
        yield return new WaitForSeconds(time);
        Destroy(gameObject);
    }
}