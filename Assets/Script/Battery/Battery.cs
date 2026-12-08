
using UnityEngine;

public class BatteryPowerSystem : MonoBehaviour
{
    [Header("배터리 설정")]
    public float maxBattery = 100f;
    public float currentBattery = 100f;

    [Header("감소 설정")]
    public float decreaseAmount = 5f;
    public float decreaseInterval = 2f;

    private float timer;
    private bool isRunning;

    private void Awake()
    {
        currentBattery = maxBattery;
        timer = 0f;
        isRunning = false;
    }

    private void Update()
    {
        if (!isRunning || currentBattery <= 0f)
            return;

        timer += Time.deltaTime;

        while (timer >= decreaseInterval && currentBattery > 0f)
        {
            timer -= decreaseInterval;

            currentBattery = Mathf.Max(
                0f,
                currentBattery - decreaseAmount
            );
        }

        if (currentBattery <= 0f)
        {
            isRunning = false;
            timer = 0f;

            Debug.Log("배터리 잔량 0%");
        }
    }

    // 배터리 소모 시작
    public void StartBattery()
    {
        if (isRunning || currentBattery <= 0f)
            return;

        isRunning = true;
        timer = 0f;

        Debug.Log("배터리 소모 시작");
    }

    // 배터리 소모 정지
    public void StopBattery()
    {
        isRunning = false;
        timer = 0f;
    }
}
