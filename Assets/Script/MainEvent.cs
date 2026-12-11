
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

    [Header("발전기 작동 사운드")]
    public AudioClip generatorStartSound;

    [Range(0f, 1f)]
    public float soundVolume = 1f;

    private AudioSource audioSource;

    private float decreaseTimer = 0f;
    private float maxPowerTimer = 0f;

    private bool isGeneratorActive = false;
    private bool isStarting = false;
    private bool isGameOver = false;
    private bool isMaxPowerHolding = false;

    public bool IsGeneratorActive => isGeneratorActive;

    public bool IsGameOver()
    {
        return isGameOver;
    }

    private void Start()
    {
        generatorPower = Mathf.Clamp(
            generatorPower, minPower, maxPower
        );

        if (overTMP != null)
        {
            overTMP.text = "";
            overTMP.gameObject.SetActive(false);
        }

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;

        UpdatePowerUI();
    }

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

        if (generatorStartSound != null)
        {
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();

                if (audioSource == null)
                    audioSource = gameObject.AddComponent<AudioSource>();
            }

            audioSource.PlayOneShot(
                generatorStartSound, soundVolume
            );

            Debug.Log("발전기 작동 사운드 재생");
        }
        else
        {
            Debug.LogWarning(
                "발전기 작동 사운드가 지정되지 않았습니다."
            );
        }

        Debug.Log("발전기 작동 시작!");
    }

    private void Update()
    {
        if (!isGeneratorActive || isGameOver)
            return;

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

        decreaseTimer += Time.deltaTime;

        if (decreaseTimer >= decreaseInterval)
        {
            decreaseTimer -= decreaseInterval;

            generatorPower -= decreaseAmount;
            generatorPower = Mathf.Clamp(
                generatorPower, minPower, maxPower
            );

            UpdatePowerUI();

            if (generatorPower <= minPower)
                ShowOver();
        }
    }

    public void RepairGenerator(float amount)
    {
        if (!isGeneratorActive || isGameOver)
            return;

        if (amount <= 0f)
            return;

        generatorPower = Mathf.Clamp(
            generatorPower + amount, minPower, maxPower
        );

        if (generatorPower >= maxPower && !isMaxPowerHolding)
        {
            generatorPower = maxPower;
            isMaxPowerHolding = true;
            maxPowerTimer = 0f;
            decreaseTimer = 0f;

            Debug.Log("발전기 전력 100%! 최대 전력 유지 시작");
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

        // powerTMP1만 숨김. powerTMP2는 계속 표시.
        if (powerTMP1 != null)
            powerTMP1.gameObject.SetActive(false);

        // OVER! 표시
        if (overTMP != null)
        {
            overTMP.gameObject.SetActive(true);
            overTMP.text = "OVER!";
            overTMP.color = Color.red;
        }

        Debug.Log("발전기 전력 부족! OVER!");
    }

    private void UpdatePowerUI()
    {
        if (isGameOver)
            return;

        string powerText = generatorPower.ToString("F0") + "%";

        if (powerTMP1 != null)
            powerTMP1.text = powerText;

        if (powerTMP2 != null)
            powerTMP2.text = powerText;
    }
}
