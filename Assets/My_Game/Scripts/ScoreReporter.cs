using UnityEngine;
using System.Runtime.InteropServices;

public class ScoreReporter : MonoBehaviour
{
    public static ScoreReporter Instance;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void SendScoreToWeb(float score, string details);
    
    [DllImport("__Internal")]
    private static extern void SendProgressToWeb(float score);
#endif

    // HÀM NÀY CHỈ GỌI 1 LẦN KHI MUỐN KẾT THÚC BÀI
    public void ReportScore(float score, string details = "")
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        SendScoreToWeb(score, details);
#else
        Debug.Log($"[Môi trường Editor] Giả lập NỘP ĐIỂM CHÍNH THỨC: Điểm = {score}, Chi tiết = {details}");
#endif
    }

    // HÀM NÀY GỌI LIÊN TỤC MỖI KHI BẤM NÚT "KIỂM TRA"
    public void ReportProgress(float score)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        SendProgressToWeb(score);
#else
        Debug.Log($"[Môi trường Editor] Giả lập BÁO ĐIỂM TẠM THỜI: Điểm = {score}");
#endif
    }
}