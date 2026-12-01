
using UnityEngine;

public class DrillRepairTool : MonoBehaviour
{
    [Header("드릴 설정")]
    public bool isDrilling = false;

    // XR 입력이 들어오면 호출
    public void StartDrilling()
    {
        isDrilling = true;
        Debug.Log("드릴 작동 시작");
    }

    // XR 입력을 놓으면 호출
    public void StopDrilling()
    {
        isDrilling = false;
        Debug.Log("드릴 작동 중지");
    }
}
