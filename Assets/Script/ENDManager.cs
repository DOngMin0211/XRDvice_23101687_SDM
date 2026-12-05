
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("분석 UI")]
    public AnalysisUI analysisUI;

    [Header("CLEAR 텍스트 2개")]
    public TextMeshPro clearTMP1;
    public TextMeshPro clearTMP2;

    [Header("CLEAR 시 비활성화할 스크립트 5개")]
    public Behaviour[] scriptsToDisable = new Behaviour[5];

    private bool isClear = false;

    private void Start()
    {
        if (clearTMP1 != null)
            clearTMP1.text = "";

        if (clearTMP2 != null)
            clearTMP2.text = "";
    }

    private void Update()
    {
        if (isClear || analysisUI == null)
            return;

        if (analysisUI.IsAnalysisComplete())
        {
            ClearGame();
        }
    }

    private void ClearGame()
    {
        if (isClear)
            return;

        isClear = true;

        if (clearTMP1 != null)
        {
            clearTMP1.text = "CLEAR!";
            clearTMP1.color = Color.green;
        }

        if (clearTMP2 != null)
        {
            clearTMP2.text = "CLEAR!";
            clearTMP2.color = Color.green;
        }

        // 지정한 스크립트만 비활성화
        foreach (Behaviour script in scriptsToDisable)
        {
            if (script != null)
                script.enabled = false;
        }

        Debug.Log("분석 완료! CLEAR! 지정한 스크립트 정지");
    }
}
