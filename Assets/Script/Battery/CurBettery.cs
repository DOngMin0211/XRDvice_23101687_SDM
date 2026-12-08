
using UnityEngine;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class BatteryStatusUI : MonoBehaviour
{
    [Header("배터리 소켓")]
    public XRSocketInteractor batterySocket;

    [Header("UI 전체 오브젝트")]
    public GameObject uiRoot;

    [Header("3D 퍼센트 텍스트")]
    public TextMeshPro batteryText;

    [Header("3D Quad 잔량 바")]
    public Transform batteryBar;

    [Header("배터리 잔량 0% 시 정지할 스크립트 4개")]
    public Behaviour[] scriptsToDisable = new Behaviour[4];

    private BatteryPowerSystem batteryPowerSystem;

    private Vector3 initialScale;
    private Vector3 initialPosition;

    private bool depletedHandled;

    private void Awake()
    {
        if (batteryBar != null)
        {
            initialScale = batteryBar.localScale;
            initialPosition = batteryBar.localPosition;
        }

        if (uiRoot != null)
            uiRoot.SetActive(true);

        if (batteryText != null)
            batteryText.text = "배터리 없음";
    }

    private void OnEnable()
    {
        if (batterySocket != null)
        {
            batterySocket.selectEntered.AddListener(OnBatteryInserted);
            batterySocket.selectExited.AddListener(OnBatteryRemoved);
        }
    }

    private void OnDisable()
    {
        if (batterySocket != null)
        {
            batterySocket.selectEntered.RemoveListener(OnBatteryInserted);
            batterySocket.selectExited.RemoveListener(OnBatteryRemoved);
        }
    }

    private void Update()
    {
        if (batteryPowerSystem == null)
            return;

        RefreshBatteryUI();

        if (batteryPowerSystem.currentBattery <= 0f
            && !depletedHandled)
        {
            depletedHandled = true;

            batteryPowerSystem.StopBattery();

            foreach (Behaviour script in scriptsToDisable)
            {
                if (script != null && script != this)
                    script.enabled = false;
            }

            Debug.Log("배터리 잔량 0%: 지정한 스크립트를 정지했습니다.");
        }
    }

    // 소켓에 배터리가 삽입되면 자동 실행
    private void OnBatteryInserted(SelectEnterEventArgs args)
    {
        BatteryPowerSystem battery =
            args.interactableObject.transform
                .GetComponentInParent<BatteryPowerSystem>();

        if (battery == null)
        {
            Debug.LogWarning(
                "삽입된 오브젝트에서 BatteryPowerSystem을 찾을 수 없습니다."
            );
            return;
        }

        // 이전 배터리 연결 정리
        if (batteryPowerSystem != null &&
            batteryPowerSystem != battery)
        {
            batteryPowerSystem.StopBattery();
        }

        batteryPowerSystem = battery;
        depletedHandled = false;

        if (uiRoot != null)
            uiRoot.SetActive(true);

        RefreshBatteryUI();

        if (battery.currentBattery > 0f)
            battery.StartBattery();

        Debug.Log("배터리 삽입 감지: 잔량 소모를 시작합니다.");
    }

    // 소켓에서 배터리가 빠지면 자동 실행
    private void OnBatteryRemoved(SelectExitEventArgs args)
    {
        if (batteryPowerSystem == null)
            return;

        BatteryPowerSystem removedBattery =
            args.interactableObject.transform
                .GetComponentInParent<BatteryPowerSystem>();

        if (removedBattery != batteryPowerSystem)
            return;

        batteryPowerSystem.StopBattery();
        batteryPowerSystem = null;
        depletedHandled = false;

        if (batteryText != null)
            batteryText.text = "배터리 없음";

        Debug.Log("배터리 제거 감지: 잔량 소모를 정지합니다.");
    }

    // 현재 배터리 잔량으로 UI 갱신
    private void RefreshBatteryUI()
    {
        if (batteryPowerSystem == null)
            return;

        UpdateDisplay(
            batteryPowerSystem.currentBattery,
            batteryPowerSystem.maxBattery
        );
    }

    // 퍼센트 텍스트 및 잔량 바 갱신
    public void UpdateDisplay(float current, float maximum)
    {
        float ratio = maximum > 0f
            ? Mathf.Clamp01(current / maximum)
            : 0f;

        if (batteryText != null)
        {
            batteryText.text =
                Mathf.CeilToInt(ratio * 100f) + "%";
        }

        if (batteryBar != null)
        {
            Vector3 scale = initialScale;
            scale.x = initialScale.x * ratio;
            batteryBar.localScale = scale;

            Vector3 position = initialPosition;
            position.x -=
                (initialScale.x - scale.x) * 0.5f;

            batteryBar.localPosition = position;
        }
    }
}
