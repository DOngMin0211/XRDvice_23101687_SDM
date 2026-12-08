
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ButtonSpawner : MonoBehaviour
{
    [Header("배터리 프리팹")]
    public GameObject batteryPrefab;

    [Header("생성 위치")]
    public Vector3 spawnPosition = new Vector3(4.35f, 3.0f, -1.25f);

    [Header("생성 대기 시간")]
    public float spawnCooldown = 5f;

    [Header("문 닫기")]
    public DoorCtrl doorCtrl;

    private XRBaseInteractable buttonInteractable;
    private float nextSpawnTime = 0f;

    private void Awake()
    {
        buttonInteractable = GetComponent<XRBaseInteractable>();

        if (buttonInteractable == null)
        {
            Debug.LogError("버튼에 XR Interactable 컴포넌트가 없습니다.", this);
            enabled = false;
            return;
        }

        buttonInteractable.selectEntered.AddListener(OnButtonPressed);
    }

    private void OnButtonPressed(SelectEnterEventArgs args)
    {
        // 문 닫기
        if (doorCtrl != null)
        {
            doorCtrl.CloseDoor();
        }
        else
        {
            Debug.LogWarning("Door Ctrl이 연결되지 않았습니다.", this);
        }

        // 재생성 대기시간 확인
        if (Time.time < nextSpawnTime)
        {
            Debug.Log("배터리 생성 대기 중입니다.");
            return;
        }

        // 배터리 프리팹 확인
        if (batteryPrefab == null)
        {
            Debug.LogWarning("Battery Prefab이 지정되지 않았습니다.", this);
            return;
        }

        // 배터리 생성
        Instantiate(
            batteryPrefab,
            spawnPosition,
            Quaternion.identity
        );

        // 다음 생성 가능 시간 설정
        nextSpawnTime = Time.time + spawnCooldown;

        Debug.Log("배터리 생성 완료! 다음 생성까지 " + spawnCooldown + "초 대기");
    }

    private void OnDestroy()
    {
        if (buttonInteractable != null)
        {
            buttonInteractable.selectEntered.RemoveListener(OnButtonPressed);
        }
    }
}
