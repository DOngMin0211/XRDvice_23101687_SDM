
using UnityEngine;

public class DiskTag : MonoBehaviour
{
    [Header("인식할 디스크 프리팹")]
    public GameObject diskPrefab;

    [Header("활성화할 기존 스크립트")]
    public Behaviour script;

    [Header("분석 UI")]
    public AnalysisUI analysisUI;

    private bool isActivated = false;

    private void Start()
    {
        // 기존 스크립트 비활성화
        if (script != null)
            script.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isActivated)
            return;

        if (diskPrefab == null)
        {
            Debug.LogWarning("Disk Prefab이 등록되지 않았습니다.");
            return;
        }

        // 충돌한 오브젝트가 등록한 디스크인지 확인
        GameObject hitObject = other.gameObject;

        if (hitObject.name != diskPrefab.name &&
            hitObject.transform.root.name != diskPrefab.name)
        {
            return;
        }

        isActivated = true;

        // 분석 시작 요청
        if (analysisUI != null)
        {
            analysisUI.StartAnalysis();
        }
        else
        {
            Debug.LogWarning("DiskTag에 AnalysisUI가 연결되지 않았습니다.");
        }

        // 기존 디스크 파괴 기능 유지
        Destroy(hitObject.transform.root == transform.root
            ? hitObject
            : hitObject.transform.root.gameObject);

        // 기존 스크립트 활성화 기능 유지
        if (script != null)
            script.enabled = true;

        Debug.Log("디스크 인식 완료! 분석 시작");
    }
}
