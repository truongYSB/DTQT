using System.Collections;
using UnityEngine;

// Enum xác định 2 đầu dây
public enum WireEnd { A, B }

[RequireComponent(typeof(LineRenderer))]
public class Wire : MonoBehaviour
{
    [Header("--- TERMINALS ---")]
    public Terminal currentTerminal_A; // Cọc đang gắn ở đầu A
    public Terminal currentTerminal_B; // Cọc đang gắn ở đầu B

    [Header("--- COLORS ---")]
    public Material greenMaterial; // Material xanh cho trạng thái đúng
    public Material redMaterial;   // Material đỏ cho trạng thái sai/chưa đủ

    // Biến trạng thái để Manager kiểm tra
    [HideInInspector] public bool isConnectedValid = false;

    private LineRenderer cable;

    // Vị trí thế giới của đầu tự do (khi không cắm vào cọc)
    private Vector3 freeWorldA;
    private Vector3 freeWorldB;

    // Lưu trữ tiến trình đếm ngược tự hủy
    private Coroutine destroyCoroutine;

    void Awake()
    {
        cable = GetComponent<LineRenderer>();
        cable.positionCount = 2; // Dây cứng như đường thẳng nối thẳng 2 đầu

        freeWorldA = transform.position;
        freeWorldB = transform.position;
    }

    void OnDestroy()
    {
        // Tự gỡ khỏi chồng của 2 cọc khi bị xoá để các dây khác tụt tầng
        if (currentTerminal_A != null) currentTerminal_A.DetachWire(this);
        if (currentTerminal_B != null) currentTerminal_B.DetachWire(this);
    }

    // Gắn một đầu vào cọc 
    public void AttachEndToTerminal(WireEnd end, Terminal terminal)
    {
        if (terminal == null) return;

        SetTerminal(end, terminal);
        RefreshGeometry(); // Cập nhật hình học cable
        CheckConnection(); // So khớp Tag
    }

    // Tháo một đầu khỏi cọc (đầu đó thành tự do)
    public void DetachEnd(WireEnd end)
    {
        Vector3 current = GetEndWorldLocation(end);
        SetTerminal(end, null);

        if (end == WireEnd.A) freeWorldA = current;
        else freeWorldB = current;

        RefreshGeometry();
        CheckConnection(); // Cập nhật lại màu
    }

    // Đặt vị trí khi đang kéo dây lơ lửng bằng chuột
    public void SetFreeEndWorldLocation(WireEnd end, Vector3 worldLocation)
    {
        if (end == WireEnd.A) freeWorldA = worldLocation;
        else freeWorldB = worldLocation;
        RefreshGeometry();
    }

    private void SetTerminal(WireEnd end, Terminal t)
    {
        Terminal slot = (end == WireEnd.A) ? currentTerminal_A : currentTerminal_B;
        if (slot == t) return;

        if (slot != null) slot.DetachWire(this); // Gỡ cọc cũ

        if (end == WireEnd.A) currentTerminal_A = t;
        else currentTerminal_B = t;

        if (t != null) t.AttachWire(this); // Thêm vào cọc mới để nhận tầng
    }

    public void RefreshGeometry()
    {
        // Lấy vị trí theo tầng của dây trên cọc, hoặc vị trí tự do
        Vector3 startW = currentTerminal_A != null ? currentTerminal_A.GetPlugLocation(currentTerminal_A.GetLayer(this)) : freeWorldA;
        Vector3 endW = currentTerminal_B != null ? currentTerminal_B.GetPlugLocation(currentTerminal_B.GetLayer(this)) : freeWorldB;

        cable.SetPosition(0, startW);
        cable.SetPosition(1, endW);
    }

    // ==========================================
    // LOGIC KIỂM TRA ĐÚNG/SAI, TỰ HỦY VÀ BÁO CÁO
    // ==========================================

public bool CheckConnection()
    {
        // Nếu chưa cắm đủ 2 đầu (đang lơ lửng)
        if (currentTerminal_A == null || currentTerminal_B == null)
        {
            ApplyColor(false);
            isConnectedValid = false;

            if (destroyCoroutine != null)
            {
                StopCoroutine(destroyCoroutine);
                destroyCoroutine = null;
            }

            // BẮT BUỘC THÊM: Ép Manager kiểm tra lại mạch vì dây vừa bị rút ra
            if (CircuitManager.Instance != null)
            {
                CircuitManager.Instance.ValidateEntireCircuit();
            }

            return false;
        }

        string tagA = currentTerminal_A.terminalTag;
        string targetTagA = currentTerminal_A.targetPartnerTag;
        string tagB = currentTerminal_B.terminalTag;
        string targetTagB = currentTerminal_B.targetPartnerTag;

        bool isValidFromA = string.IsNullOrEmpty(targetTagA) || targetTagA == tagB;
        bool isValidFromB = string.IsNullOrEmpty(targetTagB) || targetTagB == tagA;
        bool isConnected = isValidFromA || isValidFromB;

        isConnectedValid = isConnected;
        ApplyColor(isConnected);

        if (!isConnected)
        {
            if (destroyCoroutine == null)
            {
                destroyCoroutine = StartCoroutine(DestroyWireAfterDelay(4f));
            }
        }
        else
        {
            if (destroyCoroutine != null)
            {
                StopCoroutine(destroyCoroutine);
                destroyCoroutine = null;
            }
        }

        // BẮT BUỘC SỬA: Luôn báo cho Manager kiểm tra mạch dù dây đúng hay sai
        if (CircuitManager.Instance != null)
        {
            CircuitManager.Instance.ValidateEntireCircuit();
        }

        return isConnected;
    }
    
    // Tiến trình đếm ngược tự hủy
    private IEnumerator DestroyWireAfterDelay(float delaySeconds)
    {
        yield return new WaitForSeconds(delaySeconds);
        Destroy(gameObject); // Xóa sổ sợi dây khỏi Hierarchy
    }

    private void ApplyColor(bool isConnected)
    {
        // Đổi material theo trạng thái nối
        if (cable != null)
        {
            Material mat = isConnected ? greenMaterial : redMaterial;
            if (mat != null)
            {
                cable.material = mat;
            }
        }
    }

    private Vector3 GetEndWorldLocation(WireEnd end)
    {
        if (end == WireEnd.A)
            return currentTerminal_A != null ? currentTerminal_A.GetPlugLocation(currentTerminal_A.GetLayer(this)) : freeWorldA;

        return currentTerminal_B != null ? currentTerminal_B.GetPlugLocation(currentTerminal_B.GetLayer(this)) : freeWorldB;
    }
}