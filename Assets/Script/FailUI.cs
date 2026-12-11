
using UnityEngine;

public class FailUI : MonoBehaviour
{
    [Header("실패 조건을 확인할 시스템")]
    public GeneratorRepair generator;
    public HeatCtrlSystem heatSystem;

    [Header("표시할 Quad UI 전체")]
    public GameObject failureUI;

    private bool failureShown = false;

    private void Start()
    {
        // 시작할 때 UI 숨기기
        if (failureUI != null)
            failureUI.SetActive(false);
    }

    private void Update()
    {
        if (failureShown)
            return;

        // 발전기 실패 여부
        bool generatorFailed =
            generator != null && generator.IsGameOver();

        // 냉각기 실패 여부
        bool heatFailed =
            heatSystem != null && heatSystem.IsGameOver();

        // 두 시스템 모두 실패했을 때만 UI 표시
        if (generatorFailed && heatFailed)
        {
            failureShown = true;

            if (failureUI != null)
                failureUI.SetActive(true);

            Debug.Log("발전기와 냉각기 모두 실패! 실패 UI 표시");
        }
    }
}
