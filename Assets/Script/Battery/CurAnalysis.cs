
using UnityEngine;
using TMPro;
using System.Collections;

public class AnalysisUI : MonoBehaviour
{
    [Header("분석 UI 전체 오브젝트")]
    public GameObject uiRoot;

    [Header("분석량 3D 텍스트")]
    public TextMeshPro analysisText;

    [Header("분석량 3D Quad")]
    public Transform analysisBar;

    [Header("로딩 및 CLEAR 공용 텍스트")]
    public TextMeshPro statusText;

    [Header("100%일 때 바의 너비")]
    public float fullBarWidth = 1f;

    [Header("분석 설정")]
    public float increasePerSecond = 2f;
    public float maxAmount = 100f;

    [Header("CLEAR 표시 대기 시간")]
    public float clearDelay = 2f;

    private float currentAmount = 0f;
    private bool isAnalyzing = false;
    private bool isComplete = false;

    private Vector3 initialScale;
    private Vector3 initialPosition;

    private void Awake()
    {
        if (analysisBar != null)
        {
            initialScale = analysisBar.localScale;
            initialPosition = analysisBar.localPosition;
        }

        currentAmount = 0f;
        isAnalyzing = false;
        isComplete = false;

        if (uiRoot != null)
            uiRoot.SetActive(true);

        if (analysisText != null)
            analysisText.gameObject.SetActive(true);

        if (analysisBar != null)
            analysisBar.gameObject.SetActive(true);

        if (statusText != null)
        {
            statusText.gameObject.SetActive(true);
            statusText.text = "";
            statusText.color = Color.white;
        }

        UpdateDisplay();
    }

    private void Update()
    {
        if (!isAnalyzing)
            return;

        currentAmount += increasePerSecond * Time.deltaTime;
        currentAmount = Mathf.Min(currentAmount, maxAmount);

        UpdateDisplay();

        if (currentAmount >= maxAmount)
        {
            isAnalyzing = false;
            isComplete = true;

            Debug.Log("디스크 분석 완료: 100%");

            StartCoroutine(ShowClearAfterDelay());
        }
    }

    public void StartAnalysis()
    {
        if (isAnalyzing || isComplete)
            return;

        currentAmount = 0f;
        isAnalyzing = true;

        if (statusText != null)
        {
            statusText.gameObject.SetActive(true);
            statusText.text = "Loading...";
            statusText.color = Color.white;
        }

        UpdateDisplay();

        Debug.Log("디스크 분석 시작");
    }

    private IEnumerator ShowClearAfterDelay()
    {
        yield return new WaitForSeconds(clearDelay);

        if (statusText != null)
        {
            statusText.text = "CLEAR!";
            statusText.color = Color.green;
        }

        Debug.Log("CLEAR!");
    }

    public bool IsAnalysisComplete()
    {
        return currentAmount >= maxAmount;
    }

    private void UpdateDisplay()
    {
        float ratio = maxAmount > 0f
            ? Mathf.Clamp01(currentAmount / maxAmount)
            : 0f;

        if (analysisText != null)
        {
            analysisText.text =
                Mathf.RoundToInt(ratio * 100f) + "%";
        }


        if (analysisBar != null)
        {
            Vector3 scale = initialScale;
            scale.x = fullBarWidth * ratio;
            analysisBar.localScale = scale;

            Vector3 position = initialPosition;

            // 왼쪽 끝을 고정하고 오른쪽으로 채우기
            position.x -= (initialScale.x - scale.x) * 0.5f;

            analysisBar.localPosition = position;
        }

    }
}
