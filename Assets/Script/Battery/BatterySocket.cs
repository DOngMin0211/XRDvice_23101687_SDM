
using UnityEngine;

public class BatterySocket : MonoBehaviour
{
    [Header("인식할 배터리 프리팹")]
    public GameObject batteryPrefab;

    [Header("배터리가 꽂힐 위치")]
    public Transform socketPosition;

    [Header("활성화할 스크립트 2개")]
    public Behaviour script1;
    public Behaviour script2;

    [Header("활성화할 배터리 UI")]
    public BatteryStatusUI batteryUI;

    private bool isInserted = false;

    private void Start()
    {
        Debug.Log("BatterySocket 실행됨: " + gameObject.name);

        if (script1 != null)
            script1.enabled = false;

        if (script2 != null)
            script2.enabled = false;

        if (batteryPrefab == null)
            Debug.LogError("Battery Prefab이 지정되지 않았습니다.", this);

        if (socketPosition == null)
            Debug.LogError("Socket Position이 지정되지 않았습니다.", this);

        if (batteryUI != null)
            batteryUI.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger 발생: " + other.name);

        if (isInserted)
            return;

        if (batteryPrefab == null || socketPosition == null)
            return;

        Transform batteryTransform = other.transform;

        while (batteryTransform != null &&
               batteryTransform.name != batteryPrefab.name &&
               batteryTransform.name != batteryPrefab.name + "(Clone)")
        {
            batteryTransform = batteryTransform.parent;
        }

        if (batteryTransform == null)
        {
            Debug.Log("등록한 배터리가 아님: " + other.name);
            return;
        }

        Debug.Log("배터리 인식 성공: " + batteryTransform.name);

        isInserted = true;

        Rigidbody batteryRb =
            batteryTransform.GetComponent<Rigidbody>();

        if (batteryRb == null)
            batteryRb = batteryTransform.GetComponentInParent<Rigidbody>();

        if (batteryRb != null)
        {
            batteryRb.linearVelocity = Vector3.zero;
            batteryRb.angularVelocity = Vector3.zero;
            batteryRb.isKinematic = true;
        }

        batteryTransform.SetPositionAndRotation(
            socketPosition.position,
            socketPosition.rotation
        );

        batteryTransform.SetParent(socketPosition, true);

        // 기존 스크립트 2개 활성화
        if (script1 != null)
            script1.enabled = true;

        if (script2 != null)
            script2.enabled = true;

        // 배터리가 꽂히면 배터리 UI 스크립트 활성화
        if (batteryUI != null)
        {
            batteryUI.enabled = true;
            batteryUI.UpdateDisplay(100f, 100f);
        }

        Debug.Log("배터리 삽입 완료! 기존 스크립트 2개와 배터리 UI 활성화");
    }
}
