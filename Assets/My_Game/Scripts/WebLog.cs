using System.Runtime.InteropServices;
using UnityEngine;

public static class WebLog
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void SendLogToWeb(string kind, string message, string code, string dataJson, int plcConnected);
#endif

    /// Thao tác của sinh viên
    public static void Action(string message, string code = "", string dataJson = "")
        => Send("ACTION", message, code, dataJson, -1);

    /// Lỗi sai / cảnh báo
    public static void Error(string message, string code = "", string dataJson = "")
        => Send("ERROR", message, code, dataJson, -1);

    /// Trạng thái kết nối PLC
    public static void Plc(bool connected, string message, string code = "")
        => Send("PLC", message, code, "", connected ? 1 : 0);

    private static void Send(string kind, string message, string code, string dataJson, int plc)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        SendLogToWeb(kind, message, code ?? "", dataJson ?? "", plc);
#else
        // Debug.Log($"[WebLog] {kind} {code}: {message} {dataJson}");
#endif
    }
}