using System.Collections.Generic;
using UnityEngine;

public class Terminal : MonoBehaviour
{
    [Header("--- WIRING TAGS ---")]
    [Tooltip("Định danh của cọc (vd: Nguon_A, Dich_1)")]
    public string terminalTag;

    [Tooltip("Tag của cọc đối tác ĐÚNG. Để trống nếu không cần kiểm tra.")]
    public string targetPartnerTag;

    [Header("--- STACK SETTINGS (Xếp tầng) ---")]
    public Vector3 stackAxisLocal = new Vector3(0, 0, 1);
    public float layerStep = 0.4f;
    public float baseLift = 0.2f;

    [Header("--- TƯƠNG TÁC CHUỘT ---")]
    [Tooltip("Kéo Prefab Dây (WirePrefab) từ Project vào đây. Các cọc là Đích thì cứ để trống.")]
    public Wire wirePrefab;

    public List<Wire> wireStack = new List<Wire>();
    // ==========================================
    //LOGIC XẾP TẦNG
    // ==========================================

    public int AttachWire(Wire wire)
    {
        if (wire == null) return 0;
        if (!wireStack.Contains(wire)) wireStack.Add(wire);
        return wireStack.IndexOf(wire);
    }

    public void DetachWire(Wire wire)
    {
        if (wireStack.Remove(wire))
        {
            foreach (Wire other in wireStack)
            {
                if (other != null) other.RefreshGeometry();
            }
        }
    }

    public int GetLayer(Wire wire)
    {
        int idx = wireStack.IndexOf(wire);
        return idx == -1 ? 0 : idx;
    }

    public Vector3 GetPlugLocation(int layer)
    {
        Vector3 baseLoc = transform.position;
        Vector3 dir = transform.TransformDirection(stackAxisLocal).normalized;
        if (dir == Vector3.zero) dir = Vector3.up;

        return baseLoc + dir * (baseLift + layerStep * layer);
    }
}