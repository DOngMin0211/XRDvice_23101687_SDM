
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

    [Header("3D 텍스트 설정")]
    public TextMeshPro powerTMP1;
    public TextMeshPro powerTMP2;
    public TextMeshPro overTMP;


    // 게임 오버 확인 여부
    private float decreaseTimer = 0f;
    private bool isGeneratorActive = false;
    private bool isStarting = false;
    private bool isGameOver = false;

    private void Start()
    {
        generatorPower = Mathf.Clamp(
            generatorPower, minPower, maxPower);

        if (overTMP != null)
        {
            overTMP.text = "";
        }

        UpdatePowerUI();
    }

    // 문 열기 버튼을 눌렀을 때 호출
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
            yield break;

        isGeneratorActive = true;
        isStarting = false;
    }

    private void Update()
    {
        if (!isGeneratorActive || isGameOver)
            return;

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

    // 나중에 드릴 코드에서 호출할 수리 함수
    public void RepairGenerator(float amount)
    {
        if (!isGeneratorActive || isGameOver)
            return;

        generatorPower += amount;

        generatorPower = Mathf.Clamp(
            generatorPower, minPower, maxPower);

        UpdatePowerUI();
    }

    private void ShowOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;
        isGeneratorActive = false;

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
