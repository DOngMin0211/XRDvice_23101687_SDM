
using UnityEngine;
using TMPro;
using System.Collections;

public class GeneratorRepair : MonoBehaviour
{
    [Header("현재 발전기 수치")]
    [Range(20f, 100f)]
    public float generatorPower = 100f;

    [Header("기본 발전기 설정")]
    public float minPower = 20f;
    public float maxPower = 100f;

    [Header("전력 감소 설정")]
    public float decreaseAmount = 5f;
    public float decreaseInterval = 3f;

    [Header("시작 설정")]
    public float startDelay = 3f;

    [Header("드릴 수리 설정")]
    public float repairAmount = 10f;

    [Header("최대 전력 유지 설정")]
    public float maxPowerHoldTime = 5f;

    [Header("3D 텍스트 설정")]
    public TextMeshPro powerTMP1;
    public TextMeshPro powerTMP2;
    public TextMeshPro overTMP;

    private float decreaseTimer = 0f;
    private float maxPowerTimer = 0f;

    private bool isGeneratorActive = false;
    private bool isStarting = false;
    private bool isGameOver = false;
    private bool isMaxPowerHolding = false;

    public bool IsGeneratorActive => isGeneratorActive;
    public bool IsGameOver => isGameOver;

    private void Start()
    {
        generatorPower = Mathf.Clamp(
            generatorPower, minPower, maxPower);

        if (overTMP != null)
            overTMP.text = "";

        UpdatePowerUI();
    }

    // 문 열기 버튼에서 호출
    public void StartGenerator()
    {
        if (isGeneratorActive || isStarting || isGameOver)
            return;

        StartCoroutine(StartGeneratorDelay());
    }

    private IEnumerator StartGeneratorDelay()
    {
        isStarting = true;

        yield return new WaitForSeconds(startDelay);

        if (isGameOver)
        {
            isStarting = false;
            yield break;
        }

        isGeneratorActive = true;
        isStarting = false;

        Debug.Log("발전기 작동 시작!");
    }

    private void Update()
    {
        if (!isGeneratorActive || isGameOver)
            return;

        // 전력이 100%라면 5초 동안 유지
        if (isMaxPowerHolding)
        {
            maxPowerTimer += Time.deltaTime;

            if (maxPowerTimer >= maxPowerHoldTime)
            {
                isMaxPowerHolding = false;
                maxPowerTimer = 0f;
                decreaseTimer = 0f;

                Debug.Log("최대 전력 유지 완료! 전력 감소 재개");
            }

            return;
        }

        // 전력 감소
        decreaseTimer += Time.deltaTime;

        if (decreaseTimer >= decreaseInterval)
        {
            decreaseTimer -= decreaseInterval;

            generatorPower -= decreaseAmount;

            generatorPower = Mathf.Clamp(
                generatorPower, minPower, maxPower);

            UpdatePowerUI();

            if (generatorPower <= minPower)
            {
                ShowOver();
            }
        }
    }

    // 드릴 수리 코드에서 호출
    public void RepairGenerator(float amount)
    {
        if (!isGeneratorActive || isGameOver)
            return;

        if (amount <= 0f)
            return;

        generatorPower = Mathf.Clamp(
            generatorPower + amount,
            minPower, maxPower);

        // 100%에 도달하면 5초 유지 시작
        if (generatorPower >= maxPower && !isMaxPowerHolding)
        {
            generatorPower = maxPower;
            isMaxPowerHolding = true;
            maxPowerTimer = 0f;
            decreaseTimer = 0f;

            Debug.Log("발전기 전력 100%! 5초 유지 시작");
        }

        UpdatePowerUI();
    }

    private void ShowOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;
        isGeneratorActive = false;
        isMaxPowerHolding = false;

        if (overTMP != null)
        {
            overTMP.text = "OVER!";
            overTMP.color = Color.red;
        }

        Debug.Log("발전기 전력 부족! OVER!");
    }

    private void UpdatePowerUI()
    {
        string powerText =
            generatorPower.ToString("F0") + "%";

        if (powerTMP1 != null)
            powerTMP1.text = powerText;

        if (powerTMP2 != null)
            powerTMP2.text = powerText;
    }
}
