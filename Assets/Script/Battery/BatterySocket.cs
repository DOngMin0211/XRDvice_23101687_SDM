
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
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

    [Header("배터리 삽입 오디오 클립")]
    public AudioClip insertAudioClip;

    [Range(0f, 1f)]
    public float soundVolume = 1f;

    private AudioSource audioSource;
    private bool isInserted = false;
    private Transform insertedBattery;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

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
        insertedBattery = batteryTransform;

        // 배터리를 꽂을 때마다 삽입 사운드 재생
        if (insertAudioClip != null)
        {
            audioSource.PlayOneShot(insertAudioClip, soundVolume);
            Debug.Log("배터리 삽입 사운드 재생");
        }
        else
        {
            Debug.LogWarning(
                "배터리 삽입 오디오 클립이 지정되지 않았습니다.", this
            );
        }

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

        if (script1 != null)
            script1.enabled = true;

        if (script2 != null)
            script2.enabled = true;

        if (batteryUI != null)
        {
            batteryUI.enabled = true;
            batteryUI.UpdateDisplay(100f, 100f);
        }

        Debug.Log("배터리 삽입 완료!");
    }

    // 배터리가 소켓에서 분리되었을 때 다시 삽입할 수 있도록 처리
    private void OnTriggerExit(Collider other)
    {
        if (!isInserted || insertedBattery == null)
            return;

        Transform otherRoot = other.transform;

        while (otherRoot != null &&
               otherRoot != insertedBattery)
        {
            otherRoot = otherRoot.parent;
        }

        if (otherRoot != insertedBattery)
            return;

        isInserted = false;
        insertedBattery = null;

        Debug.Log("배터리 분리 감지: 다시 삽입할 수 있습니다.");
    }
}
