using UnityEngine;

public class LightController : MonoBehaviour
{
    public string switchName_00; // Nhập "M0" vào đây trong Inspector
    public string switchName_01; // Nhập "M1" vào đây trong Inspector
    public string switchName_02; // Nhập "M2" vào đây trong Inspector
    public Material onMat, offMat;
    private Renderer rend;

    void Start() { rend = GetComponent<Renderer>(); }

    void Update()
    {
        // // Liên tục kiểm tra trạng thái từ PLCManager
        // if (PLCManager.Instance.switchStates.ContainsKey(switchName_01))
        // {
        //     bool isOn = PLCManager.Instance.switchStates[switchName_01];
        //     rend.material = isOn ? onMat : offMat;
        // }

        // if (PLCManager.Instance.switchStates.ContainsKey(switchName_02))
        // {
        //     bool isOn = PLCManager.Instance.switchStates[switchName_02];
        //     rend.material = isOn ? onMat : offMat;
        // }
        if (PLCManager.Instance.switchStates[switchName_02])
        {
            if(PLCManager.Instance.switchStates[switchName_00] && PLCManager.Instance.switchStates[switchName_01])
            {
                // đèn 1 bật.
            }
            else if (PLCManager.Instance.switchStates[switchName_00] && !PLCManager.Instance.switchStates[switchName_01])
            {
                // đèn 2 bật
            }
            else
            {
                
            }
        }
        else
        {
            bool isOn = false;
            rend.material = isOn ? onMat : offMat;
        }
    }
}