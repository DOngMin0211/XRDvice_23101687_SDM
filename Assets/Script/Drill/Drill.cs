using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DrillRepairTool : MonoBehaviour
{
    [Header("드릴 설정")]
    public bool isDrilling = false;

    [Header("드릴 오디오 클립")]
    public AudioClip drillClip;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        // Inspector에서 선택한 오디오 클립 연결
        audioSource.clip = drillClip;

        // 시작할 때 자동 재생 방지
        audioSource.playOnAwake = false;

        // 드릴 작동 중 반복 재생
        audioSource.loop = true;
    }

    public void StartDrilling()
    {
        isDrilling = true;

        if (drillClip != null && !audioSource.isPlaying)
        {
            audioSource.clip = drillClip;
            audioSource.Play();
        }

        Debug.Log("드릴 작동 시작");
    }

    public void StopDrilling()
    {
        isDrilling = false;

        audioSource.Stop();

        Debug.Log("드릴 작동 중지");
    }
}