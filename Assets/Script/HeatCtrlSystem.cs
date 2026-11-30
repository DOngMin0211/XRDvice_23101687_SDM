
using System.Collections;
using UnityEngine;
using TMPro;

public class HeatCtrlSystem : MonoBehaviour
{
    [Header("열기 설정")]
    public float heat = 100f;
    public float minHeat = 70f;
    public float maxHeat = 300f;
    public float gameOverHeat = 270f;

    [Header("열기 증가 설정")]
    public float heatIncrease = 20f;
    public float increaseInterval = 2f;
    public float startDelay = 3f;

    [Header("버튼 냉각 설정")]
    public float coolingSpeed = 30f;

    [Header("3D TMP 텍스트")]
    public TextMeshPro heatText;
    public TextMeshPro heatText2;
    public TextMeshPro overTMP;

    private bool isStarting = false;
    private bool isRunning = false;
    private bool isGameOver = false;
    private bool isClear = false;
    private bool isCooling = false;

    private float increaseTimer = 0f;
    private Coroutine startCoroutine;

    void Start()
    {
        heat = Mathf.Clamp(heat, minHeat, maxHeat);

        if (overTMP != null)
            overTMP.text = "";

        UpdateUI();
    }

    // 문이 열릴 때 호출
    public void StartHeatSystem()
    {
        Debug.Log("StartHeatSystem 호출됨");

        if (isStarting || isRunning || isClear)
            return;

        startCoroutine = StartCoroutine(StartAfterDelay());
    }

    // 대기 시간 후 열기 시스템 시작
    IEnumerator StartAfterDelay()
    {
        isStarting = true;

        Debug.Log("열기 시스템 시작 대기 중");

        yield return new WaitForSeconds(startDelay);

        if (isClear)
            yield break;

        isStarting = false;
        isRunning = true;
        increaseTimer = 0f;

        Debug.Log("열기 시스템 시작 완료");
    }

    void Update()
    {
        if (isRunning && !isClear)
        {
            if (isCooling)
            {
                // 버튼을 누르고 있는 동안 초당 30씩 감소
                heat -= coolingSpeed * Time.deltaTime;
                heat = Mathf.Max(heat, minHeat);
            }
            else
            {
                // 버튼을 놓았을 때만 열기 증가
                increaseTimer += Time.deltaTime;

                if (increaseTimer >= increaseInterval)
                {
                    increaseTimer -= increaseInterval;

                    heat += heatIncrease;
                    heat = Mathf.Min(heat, maxHeat);
                }
            }
        }

        // 매 프레임 TMP 텍스트 갱신
        UpdateUI();
    }

    // 버튼을 누르기 시작했을 때
    public void CoolingButtonPressed()
    {
        Debug.Log("버튼 눌림!");

        if (!isRunning || isClear)
        {
            Debug.Log("냉각 실패: isRunning=" + isRunning);
            return;
        }

        isCooling = true;
        Debug.Log("냉각 상태: " + isCooling);
    }

    public void CoolingButtonReleased()
    {
        isCooling = false;
        Debug.Log("버튼 놓음! 냉각 상태: " + isCooling);
    }

    // TMP 텍스트 갱신
    void UpdateUI()
    {
        // 온도가 300 이상이면 OVER! 표시
        if (heat >= 300f)
        {
            if (heatText != null)
                heatText.gameObject.SetActive(false);

            if (overTMP != null)
            {
                overTMP.gameObject.SetActive(true);
                overTMP.text = "OVER!";
                overTMP.color = Color.red;
            }
        }
        else
        {
            // 온도가 300 미만이면 온도 표시
            string value = Mathf.RoundToInt(heat) + "%";

            if (heatText != null)
            {
                heatText.gameObject.SetActive(true);
                heatText.text = value;
            }

            if (heatText2 != null)
            {
                heatText2.gameObject.SetActive(true);
                heatText2.text = value;
            }

            if (overTMP != null)
            {
                overTMP.text = "";
                overTMP.gameObject.SetActive(false);
            }
        }
    }

    // 열기 시스템 종료
    public void ClearHeatSystem()
    {
        isClear = true;
        isRunning = false;
        isStarting = false;
        isCooling = false;

        if (startCoroutine != null)
        {
            StopCoroutine(startCoroutine);
            startCoroutine = null;
        }

        Debug.Log("Clear 완료! 열기 시스템 종료.");
    }
}
