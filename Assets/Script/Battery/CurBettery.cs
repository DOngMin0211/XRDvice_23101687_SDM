
using UnityEngine;
using TMPro;

public class BatteryStatusUI : MonoBehaviour
{
    [Header("UI 전체 오브젝트")]
    public GameObject uiRoot;

    [Header("3D 퍼센트 텍스트")]
    public TextMeshPro batteryText;

    [Header("3D Quad 잔량 바")]
    public Transform batteryBar;

    [Header("잔량 바 전체 너비")]
    public float fullBarWidth = 1f;

    private Vector3 initialScale;
    private Vector3 initialPosition;

    private float currentBattery;
    private float maxBattery = 100f;

    private void Awake()
    {
        if (batteryBar != null)
        {
            initialScale = batteryBar.localScale;
            initialPosition = batteryBar.localPosition;
        }

        // 시작 시 UI를 숨기지 않음
        UpdateDisplay(currentBattery, maxBattery);
    }

    public void SetVisible(bool visible)
    {
        if (uiRoot != null)
            uiRoot.SetActive(visible);
    }

    // 배터리 수치를 전달받아 UI 갱신
    public void UpdateDisplay(float current, float maximum)
    {
        currentBattery = current;
        maxBattery = maximum;

        float ratio = maxBattery > 0f
            ? Mathf.Clamp01(currentBattery / maxBattery)
            : 0f;

        if (batteryText != null)
        {
            batteryText.gameObject.SetActive(true);
            batteryText.text =
                Mathf.CeilToInt(ratio * 100f) + "%";
        }


        if (batteryBar != null)
        {
            batteryBar.gameObject.SetActive(true);

            // 원래 크기를 기준으로 비율만 적용
            Vector3 scale = initialScale;
            scale.x = initialScale.x * ratio;
            batteryBar.localScale = scale;

            // 왼쪽 끝을 고정하고 오른쪽으로 줄어들도록 조정
            Vector3 position = initialPosition;
            position.x -= (initialScale.x - scale.x) * 0.5f;

            batteryBar.localPosition = position;
        }

    }
}
