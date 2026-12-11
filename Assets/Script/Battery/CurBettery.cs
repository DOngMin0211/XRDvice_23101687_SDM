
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

    [Header("배터리 없거나 잔량 0%일 때 정지할 스크립트")]
    public Behaviour[] scriptsToDisable = new Behaviour[4];

    private BatteryPowerSystem batteryPowerSystem;

    private Vector3 initialScale;
    private Vector3 initialPosition;

    private bool depletedHandled;
    private bool noBatteryHandled;

    private void Awake()
    {
        if (batteryBar != null)
        {
            initialScale = batteryBar.localScale;
            initialPosition = batteryBar.localPosition;
        }

        if (uiRoot != null)
            uiRoot.SetActive(true);

        ShowNoBattery();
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

        if (batteryPowerSystem != null)
            batteryPowerSystem.StopBattery();
    }

    private void Update()
    {
        if (batterySocket == null)
            return;

        // 소켓에 배터리가 없는 경우
        if (!batterySocket.hasSelection)
        {
            if (!noBatteryHandled || batteryPowerSystem != null)
            {
                if (batteryPowerSystem != null)
                {
                    batteryPowerSystem.StopBattery();
                    batteryPowerSystem = null;
                }

                depletedHandled = false;
                noBatteryHandled = true;

                // 등록한 스크립트 전부 비활성화
                SetControlledScriptsEnabled(false);

                ShowNoBattery();

                Debug.Log("배터리 없음: 지정한 스크립트를 정지했습니다.");
            }

            return;
        }

        noBatteryHandled = false;

        // 소켓에 이미 배터리가 들어 있는 경우에도 연결
        if (batteryPowerSystem == null)
        {
            TryConnectBatteryFromSocket();
            return;
        }

        // 배터리 잔량 UI 갱신
        RefreshBatteryUI();

        // 배터리 잔량 0% 처리
        if (batteryPowerSystem.currentBattery <= 0f
            && !depletedHandled)
        {
            HandleBatteryDepleted();
        }
    }

    // 배터리가 소켓에 삽입되면 실행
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

        ConnectBattery(battery);
    }

    // 배터리 연결
    private void ConnectBattery(BatteryPowerSystem battery)
    {
        if (battery == null)
            return;

        if (batteryPowerSystem != null &&
            batteryPowerSystem != battery)
        {
            batteryPowerSystem.StopBattery();
        }

        batteryPowerSystem = battery;
        noBatteryHandled = false;
        depletedHandled = false;

        if (uiRoot != null)
            uiRoot.SetActive(true);

        RefreshBatteryUI();

        if (battery.currentBattery > 0f)
        {
            // 배터리가 남아 있으면 스크립트 다시 활성화
            SetControlledScriptsEnabled(true);

            // 배터리 소모 시작
            battery.StartBattery();

            Debug.Log("배터리 삽입: 지정한 스크립트를 다시 활성화했습니다.");
        }
        else
        {
            // 잔량이 이미 0%라면 기존 동작 유지
            HandleBatteryDepleted();
        }
    }

    // 시작 시 이미 소켓에 들어 있는 배터리 연결
    private void TryConnectBatteryFromSocket()
    {
        if (batterySocket == null || !batterySocket.hasSelection)
            return;

        var selected = batterySocket.firstInteractableSelected;

        if (selected == null)
            return;

        BatteryPowerSystem battery =
            selected.transform.GetComponentInParent<BatteryPowerSystem>();

        if (battery != null)
            ConnectBattery(battery);
    }

    // 배터리가 소켓에서 제거되면 실행
    private void OnBatteryRemoved(SelectExitEventArgs args)
    {
        BatteryPowerSystem removedBattery =
            args.interactableObject.transform
                .GetComponentInParent<BatteryPowerSystem>();

        if (removedBattery != batteryPowerSystem)
            return;

        if (batteryPowerSystem != null)
            batteryPowerSystem.StopBattery();

        batteryPowerSystem = null;
        depletedHandled = false;
        noBatteryHandled = true;

        // 배터리가 빠졌으므로 등록한 스크립트 정지
        SetControlledScriptsEnabled(false);

        ShowNoBattery();

        Debug.Log("배터리 제거: 지정한 스크립트를 정지했습니다.");
    }

    // 등록한 스크립트 활성화/비활성화
    private void SetControlledScriptsEnabled(bool state)
    {
        if (scriptsToDisable == null)
            return;

        foreach (Behaviour script in scriptsToDisable)
        {
            if (script == null || script == this)
                continue;

            script.enabled = state;
        }
    }

    // 배터리 없음 UI
    private void ShowNoBattery()
    {
        if (batteryText != null)
            batteryText.text = "No Battery";

        if (batteryBar != null)
        {
            Vector3 scale = initialScale;
            scale.x = 0f;
            batteryBar.localScale = scale;

            Vector3 position = initialPosition;
            position.x -= initialScale.x * 0.5f;
            batteryBar.localPosition = position;
        }
    }

    // 배터리 잔량 UI 갱신
    private void RefreshBatteryUI()
    {
        if (batteryPowerSystem == null)
            return;

        UpdateDisplay(
            batteryPowerSystem.currentBattery,
            batteryPowerSystem.maxBattery
        );
    }

    // 퍼센트 텍스트와 잔량 바 갱신
    public void UpdateDisplay(float current, float maximum)
    {
        float ratio = maximum > 0f
            ? Mathf.Clamp01(current / maximum)
            : 0f;

        if (batteryText != null)
            batteryText.text = Mathf.CeilToInt(ratio * 100f) + "%";

        if (batteryBar != null)
        {
            Vector3 scale = initialScale;
            scale.x = initialScale.x * ratio;
            batteryBar.localScale = scale;

            Vector3 position = initialPosition;
            position.x -= (initialScale.x - scale.x) * 0.5f;
            batteryBar.localPosition = position;
        }
    }

    // 잔량 0% 처리
    private void HandleBatteryDepleted()
    {
        if (depletedHandled)
            return;

        depletedHandled = true;

        if (batteryPowerSystem != null)
            batteryPowerSystem.StopBattery();

        // 등록한 스크립트 정지
        SetControlledScriptsEnabled(false);

        Debug.Log("배터리 잔량 0%: 지정한 스크립트를 정지했습니다.");
    }
}
