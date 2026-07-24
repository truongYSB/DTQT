using UnityEngine;

public class COMController : MonoBehaviour
{
    // Hàm này gắn vào sự kiện OnClick của nút "Nhả Cổng COM"
    public void ReleaseCOMPort()
    {
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.SendCommand("COM_RELEASE");
            Debug.Log("Đang yêu cầu Gateway nhả cổng COM...");
        }
    }

    // Hàm này gắn vào sự kiện OnClick của nút "Chiếm Cổng COM"
    public void ClaimCOMPort()
    {
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.SendCommand("COM_CLAIM");
            Debug.Log("Đang yêu cầu Gateway chiếm lại cổng COM...");
        }
    }
}