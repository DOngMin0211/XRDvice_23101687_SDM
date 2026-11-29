
using System.Collections;
using UnityEngine;
using TMPro;

public class HeatControlSystem : MonoBehaviour
{
    [Header("열기 설정")]
    //시작 열기
    public float heat = 150f;
    //최소, 최대 열기
    public float minHeat = 70f;
    public float maxHeat = 300f;
    public float gameOverHeat = 270f;
    //열기 오른 셋팅
    public float heatIncrease = 20f;
    public float increaseInterval = 2f;
    public float startDelay = 3f;

    [Header("VR 3D 슬라이더")]
    public Transform heatSlider;
    public float coolingSpeed = 10f;

    [Header("3D TMP 텍스트")]
    public TextMeshPro heatText;
    public TextMeshPro heatText2;
    public TextMeshPro overTMP;

    [Header("이동 오브젝트")]
    public Transform movingObject;
    public Transform leftPosition;
    public Transform rightPosition;

    public HeatControlSystem heatControlSystem;


    private bool isStarting = false;
    private bool isRunning = false;
    private bool isGameOver = false;
    private bool isClear = false;

    // 시작 시 초기 설정
    void Start()
    {
        heat = Mathf.Clamp(heat, minHeat, maxHeat);

        if (overTMP != null)
            overTMP.text = "";

        UpdateUI();
        UpdateObjectPosition();
    }

    // 문을 열 때 호출
    public void StartHeatSystem()
    {
        if (isStarting || isRunning || isClear)
            return;

        StartCoroutine(StartAfterDelay());
    }

    // 문을 연 뒤 3초 대기
    IEnumerator StartAfterDelay()
    {
        isStarting = true;

        yield return new WaitForSeconds(startDelay);

        if (isClear)
            yield break;

        isStarting = false;
        isRunning = true;

        StartCoroutine(IncreaseHeat());

        Debug.Log("열기 시스템 시작!");
    }

    // 일정 시간마다 열기 증가
    IEnumerator IncreaseHeat()
    {
        while (isRunning && !isClear)
        {
            yield return new WaitForSeconds(increaseInterval);

            if (!isRunning || isClear)
                yield break;

            heat += heatIncrease;
            heat = Mathf.Min(heat, maxHeat);

            UpdateUI();
            UpdateObjectPosition();
            CheckOverHeat();
        }
    }

    void Update()
    {
        if (isRunning && !isClear)
        {
            UpdateCooling();
            CheckOverHeat();
        }

        UpdateUI();
        UpdateObjectPosition();
    }

    // 3D 슬라이더를 왼쪽으로 움직이면 냉각
    void UpdateCooling()
    {
        if (heatSlider == null ||
            leftPosition == null ||
            rightPosition == null)
            return;

        float leftX = leftPosition.position.x;
        float rightX = rightPosition.position.x;

        if (Mathf.Approximately(leftX, rightX))
            return;

        float sliderValue = Mathf.InverseLerp(
            leftX,
            rightX,
            heatSlider.position.x
        );

        float cooling = (1f - sliderValue) * coolingSpeed;

        heat -= cooling * Time.deltaTime;
        heat = Mathf.Max(heat, minHeat);
    }

    // 두 개의 3D TMP 텍스트 갱신
    void UpdateUI()
    {
        string value = Mathf.RoundToInt(heat) + "%";

        if (heatText != null)
            heatText.text = value;

        if (heatText2 != null)
            heatText2.text = value;
    }

    // 열기에 따라 오브젝트 이동
    void UpdateObjectPosition()
    {
        if (movingObject == null ||
            leftPosition == null ||
            rightPosition == null)
            return;

        float t = Mathf.InverseLerp(minHeat, maxHeat, heat);

        movingObject.position = Vector3.Lerp(
            leftPosition.position,
            rightPosition.position,
            t
        );
    }

    // 270% 초과 시 OVER 표시만 하고 시스템은 계속 실행
    void CheckOverHeat()
    {
        if (heat > gameOverHeat && !isGameOver)
        {
            isGameOver = true;

            if (overTMP != null)
            {
                overTMP.text = "OVER!";
                overTMP.color = Color.red;
            }

            Debug.Log("OVER! 열기 증가를 계속합니다.");
        }
    }

    // Clear가 완료됐을 때 외부 오브젝트에서 호출
    public void ClearHeatSystem()
    {
        isClear = true;
        isRunning = false;
        isStarting = false;

        StopAllCoroutines();
        heatControlSystem.ClearHeatSystem();

        Debug.Log("Clear 완료! 열기 시스템 종료.");
    }
}
