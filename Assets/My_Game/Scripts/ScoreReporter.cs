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
#endif

    public void ReportScore(float score, string details = "")
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        SendScoreToWeb(score, details);
#else
        Debug.Log($"[Môi trường Editor] Giả lập gửi điểm về Web: Điểm = {score}, Chi tiết = {details}");
#endif
    }
}