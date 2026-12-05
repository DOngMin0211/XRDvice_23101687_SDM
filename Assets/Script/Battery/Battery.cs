
using UnityEngine;

public class BatteryPowerSystem : MonoBehaviour
{
    [Header("배터리 설정")]
    public float maxBattery = 100f;
    public float currentBattery = 100f;

    [Header("감소 설정")]
    public float decreaseAmount = 5f;
    public float decreaseInterval = 2f;

    [Header("배터리 UI")]
    public BatteryStatusUI batteryUI;

    private float timer;
    private bool isRunning;

    private void Awake()
    {
        currentBattery = maxBattery;
        timer = 0f;
        isRunning = false;

        // 시작할 때 현재 배터리 잔량을 UI에 표시
        RefreshBatteryUI();
    }

    private void Update()
    {
        if (!isRunning || currentBattery <= 0f)
            return;

        timer += Time.deltaTime;

        while (timer >= decreaseInterval && currentBattery > 0f)
        {
            timer -= decreaseInterval;

            // 배터리 잔량 감소
            currentBattery = Mathf.Max(
                0f,
                currentBattery - decreaseAmount
            );

            // 감소 직후 UI 갱신
            RefreshBatteryUI();
        }

        // 배터리가 모두 소모되면 정지
        if (currentBattery <= 0f)
        {
            isRunning = false;
            timer = 0f;

            Debug.Log("배터리 잔량 0%");
        }
    }

    // 배터리가 소켓에 삽입되면 호출
    public void StartBattery()
    {
        if (isRunning || currentBattery <= 0f)
            return;

        isRunning = true;
        timer = 0f;

        if (batteryUI != null)
            batteryUI.SetVisible(true);

        RefreshBatteryUI();

        Debug.Log("배터리 소모 시작");
    }

    // 배터리 소모 정지
    public void StopBattery()
    {
        isRunning = false;
        timer = 0f;
    }

    // 배터리 UI 갱신
    private void RefreshBatteryUI()
    {
        if (batteryUI == null)
        {
            Debug.LogWarning(
                "BatteryPowerSystem에 BatteryStatusUI가 연결되지 않았습니다.",
                this
            );

            return;
        }

        batteryUI.UpdateDisplay(currentBattery, maxBattery);
    }
}
